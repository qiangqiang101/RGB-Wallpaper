#if WINDOWS
using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using System.Threading;

namespace Wallpaper_UI;

/// <summary>
/// Minimal WASAPI loopback capture of the default playback device ("what you hear").
///
/// Replaces NAudio's WasapiLoopbackCapture, which relies on built-in COM interop and fails under
/// NativeAOT. This uses source-generated COM interop ([GeneratedComInterface]) instead.
/// Samples are delivered as interleaved 32-bit floats on a background thread.
/// </summary>
internal sealed partial class LoopbackCapture : IDisposable
{
    public event Action<float[], int>? DataAvailable;

    private Thread? _thread;
    private volatile bool _running;

    public void Start()
    {
        if (_running) return;

        // Initialise on the calling thread so failures (no device, access denied) surface to the caller.
        var session = CaptureSession.Open();
        _running = true;
        _thread = new Thread(() => CaptureLoop(session)) { IsBackground = true, Name = "Loopback capture" };
        _thread.Start();
    }

    public void Stop()
    {
        _running = false;
        _thread?.Join(500);
        _thread = null;
    }

    public void Dispose() => Stop();

    private void CaptureLoop(CaptureSession session)
    {
        try
        {
            session.AudioClient.Start();
            float[] buffer = Array.Empty<float>();

            while (_running)
            {
                Thread.Sleep(10);

                while (_running && session.CaptureClient.GetNextPacketSize(out uint packetFrames) == 0 && packetFrames > 0)
                {
                    if (session.CaptureClient.GetBuffer(out nint data, out uint frames, out uint flags, out _, out _) != 0)
                    {
                        break;
                    }

                    int sampleCount = (int)frames * session.Channels;
                    if (buffer.Length < sampleCount)
                    {
                        buffer = new float[sampleCount];
                    }

                    if ((flags & AUDCLNT_BUFFERFLAGS_SILENT) != 0 || data == 0)
                    {
                        Array.Clear(buffer, 0, sampleCount);
                    }
                    else
                    {
                        session.CopySamples(data, buffer, sampleCount);
                    }

                    session.CaptureClient.ReleaseBuffer(frames);
                    DataAvailable?.Invoke(buffer, sampleCount);
                }
            }

            session.AudioClient.Stop();
        }
        catch (Exception ex)
        {
            Logger.Log($"Audio capture error: {ex.Message}");
        }
        finally
        {
            _running = false;
        }
    }

    /// <summary>The COM objects and format for one capture run.</summary>
    private sealed class CaptureSession
    {
        public required IAudioClient AudioClient { get; init; }
        public required IAudioCaptureClient CaptureClient { get; init; }
        public required int Channels { get; init; }
        public required int BitsPerSample { get; init; }
        public required bool IsFloat { get; init; }

        public static CaptureSession Open()
        {
            var comWrappers = new StrategyBasedComWrappers();

            Guid clsidEnumerator = CLSID_MMDeviceEnumerator;
            Guid iidEnumerator = typeof(IMMDeviceEnumerator).GUID;
            ThrowIfFailed(CoCreateInstance(ref clsidEnumerator, 0, CLSCTX_ALL, ref iidEnumerator, out nint enumeratorPtr));
            var enumerator = (IMMDeviceEnumerator)comWrappers.GetOrCreateObjectForComInstance(enumeratorPtr, CreateObjectFlags.None);
            Marshal.Release(enumeratorPtr);

            ThrowIfFailed(enumerator.GetDefaultAudioEndpoint(EDataFlow_Render, ERole_Multimedia, out nint devicePtr));
            var device = (IMMDevice)comWrappers.GetOrCreateObjectForComInstance(devicePtr, CreateObjectFlags.None);
            Marshal.Release(devicePtr);

            Guid iidAudioClient = typeof(IAudioClient).GUID;
            ThrowIfFailed(device.Activate(ref iidAudioClient, CLSCTX_ALL, 0, out nint audioClientPtr));
            var audioClient = (IAudioClient)comWrappers.GetOrCreateObjectForComInstance(audioClientPtr, CreateObjectFlags.None);
            Marshal.Release(audioClientPtr);

            ThrowIfFailed(audioClient.GetMixFormat(out nint formatPtr));
            try
            {
                // WAVEFORMATEX: wFormatTag(2) nChannels(2) nSamplesPerSec(4) nAvgBytesPerSec(4) nBlockAlign(2) wBitsPerSample(2) cbSize(2)
                ushort formatTag = (ushort)Marshal.ReadInt16(formatPtr, 0);
                int channels = (ushort)Marshal.ReadInt16(formatPtr, 2);
                int bits = (ushort)Marshal.ReadInt16(formatPtr, 14);

                bool isFloat = formatTag == WAVE_FORMAT_IEEE_FLOAT;
                if (formatTag == WAVE_FORMAT_EXTENSIBLE)
                {
                    // WAVEFORMATEXTENSIBLE: Samples(2) ChannelMask(4) then the SubFormat GUID at offset 24.
                    var subFormat = Marshal.PtrToStructure<Guid>(formatPtr + 24);
                    isFloat = subFormat == KSDATAFORMAT_SUBTYPE_IEEE_FLOAT;
                }

                // 1 second buffer (100 ns units); shared-mode loopback of the render endpoint.
                ThrowIfFailed(audioClient.Initialize(AUDCLNT_SHAREMODE_SHARED, AUDCLNT_STREAMFLAGS_LOOPBACK, 10_000_000, 0, formatPtr, 0));

                Guid iidCapture = typeof(IAudioCaptureClient).GUID;
                ThrowIfFailed(audioClient.GetService(ref iidCapture, out nint capturePtr));
                var captureClient = (IAudioCaptureClient)comWrappers.GetOrCreateObjectForComInstance(capturePtr, CreateObjectFlags.None);
                Marshal.Release(capturePtr);

                return new CaptureSession
                {
                    AudioClient = audioClient,
                    CaptureClient = captureClient,
                    Channels = Math.Max(1, channels),
                    BitsPerSample = bits,
                    IsFloat = isFloat,
                };
            }
            finally
            {
                Marshal.FreeCoTaskMem(formatPtr);
            }
        }

        public unsafe void CopySamples(nint data, float[] destination, int sampleCount)
        {
            if (IsFloat && BitsPerSample == 32)
            {
                new ReadOnlySpan<float>((void*)data, sampleCount).CopyTo(destination);
            }
            else if (!IsFloat && BitsPerSample == 16)
            {
                var src = new ReadOnlySpan<short>((void*)data, sampleCount);
                for (int i = 0; i < sampleCount; i++) destination[i] = src[i] / 32768f;
            }
            else if (!IsFloat && BitsPerSample == 32)
            {
                var src = new ReadOnlySpan<int>((void*)data, sampleCount);
                for (int i = 0; i < sampleCount; i++) destination[i] = src[i] / 2147483648f;
            }
            else
            {
                Array.Clear(destination, 0, sampleCount);
            }
        }
    }

    private static void ThrowIfFailed(int hr)
    {
        if (hr < 0) Marshal.ThrowExceptionForHR(hr);
    }

    // ---- Native definitions ----

    private const uint CLSCTX_ALL = 0x17;
    private const int EDataFlow_Render = 0;
    private const int ERole_Multimedia = 1;
    private const int AUDCLNT_SHAREMODE_SHARED = 0;
    private const uint AUDCLNT_STREAMFLAGS_LOOPBACK = 0x00020000;
    private const uint AUDCLNT_BUFFERFLAGS_SILENT = 0x2;
    private const ushort WAVE_FORMAT_IEEE_FLOAT = 0x0003;
    private const ushort WAVE_FORMAT_EXTENSIBLE = 0xFFFE;

    private static readonly Guid CLSID_MMDeviceEnumerator = new("BCDE0395-E52F-467C-8E3D-C4579291692E");
    private static readonly Guid KSDATAFORMAT_SUBTYPE_IEEE_FLOAT = new("00000003-0000-0010-8000-00AA00389B71");

    [LibraryImport("ole32.dll")]
    private static partial int CoCreateInstance(ref Guid rclsid, nint pUnkOuter, uint dwClsContext, ref Guid riid, out nint ppv);

    // Vtable order must match the Windows SDK headers (mmdeviceapi.h / audioclient.h) exactly.

    [GeneratedComInterface]
    [Guid("A95664D2-9614-4F35-A746-DE8DB63617E6")]
    internal partial interface IMMDeviceEnumerator
    {
        [PreserveSig] int EnumAudioEndpoints(int dataFlow, uint stateMask, out nint devices);
        [PreserveSig] int GetDefaultAudioEndpoint(int dataFlow, int role, out nint endpoint);
        [PreserveSig] int GetDevice([MarshalAs(UnmanagedType.LPWStr)] string id, out nint device);
        [PreserveSig] int RegisterEndpointNotificationCallback(nint client);
        [PreserveSig] int UnregisterEndpointNotificationCallback(nint client);
    }

    [GeneratedComInterface]
    [Guid("D666063F-1587-4E43-81F1-B948E807363F")]
    internal partial interface IMMDevice
    {
        [PreserveSig] int Activate(ref Guid iid, uint clsCtx, nint activationParams, out nint instance);
        [PreserveSig] int OpenPropertyStore(uint access, out nint properties);
        [PreserveSig] int GetId(out nint id);
        [PreserveSig] int GetState(out uint state);
    }

    [GeneratedComInterface]
    [Guid("1CB9AD4C-DBFA-4C32-B178-C2F568A703B2")]
    internal partial interface IAudioClient
    {
        [PreserveSig] int Initialize(int shareMode, uint streamFlags, long bufferDuration, long periodicity, nint format, nint audioSessionGuid);
        [PreserveSig] int GetBufferSize(out uint bufferFrames);
        [PreserveSig] int GetStreamLatency(out long latency);
        [PreserveSig] int GetCurrentPadding(out uint paddingFrames);
        [PreserveSig] int IsFormatSupported(int shareMode, nint format, out nint closestMatch);
        [PreserveSig] int GetMixFormat(out nint deviceFormat);
        [PreserveSig] int GetDevicePeriod(out long defaultPeriod, out long minimumPeriod);
        [PreserveSig] int Start();
        [PreserveSig] int Stop();
        [PreserveSig] int Reset();
        [PreserveSig] int SetEventHandle(nint eventHandle);
        [PreserveSig] int GetService(ref Guid riid, out nint service);
    }

    [GeneratedComInterface]
    [Guid("C8ADBD64-E71E-48A0-A4DE-185C395CD317")]
    internal partial interface IAudioCaptureClient
    {
        [PreserveSig] int GetBuffer(out nint data, out uint framesToRead, out uint flags, out ulong devicePosition, out ulong qpcPosition);
        [PreserveSig] int ReleaseBuffer(uint framesRead);
        [PreserveSig] int GetNextPacketSize(out uint framesInNextPacket);
    }
}
#endif
