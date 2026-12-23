using System;
using NAudio.Dsp;

namespace Wallpaper_UI;

public static class AudioEngine
{
#if WINDOWS
    private static LoopbackCapture? capture;
#endif
    public static float[] AudioBins { get; set; } = new float[200];
    public static bool IsActive { get; set; } = false;

    private const int FFT_SIZE = 1024;
    private static Complex[] fftBuffer = new Complex[FFT_SIZE];
    private static int fftPos = 0;

    public static void Start()
    {
        if (IsActive) return; // Already running
#if WINDOWS
        try
        {
            capture = new LoopbackCapture();
            capture.DataAvailable += ProcessAudio;
            capture.Start();
            IsActive = true;
        }
        catch (Exception ex)
        {
            Logger.Log("Audio Engine Error: " + ex.Message);
            capture = null;
            IsActive = false;
        }
#endif
    }

    public static void Stop()
    {
        IsActive = false;
#if WINDOWS
        if (capture != null)
        {
            capture.DataAvailable -= ProcessAudio;
            capture.Dispose();
            capture = null;
        }
#endif
        // Clear bins so lights don't get stuck on
        Array.Clear(AudioBins, 0, AudioBins.Length);
    }

    // Runs on the capture thread (not the UI thread), one packet at a time.
    private static void ProcessAudio(float[] samples, int samplesCount)
    {
        if (!IsActive) return;

        for (int i = 0; i < samplesCount - 1; i++)
        {
            float sample = samples[i];
            double windowed = sample * FastFourierTransform.HammingWindow(fftPos, FFT_SIZE);

            fftBuffer[fftPos].X = (float)windowed;
            fftBuffer[fftPos].Y = 0;
            fftPos++;

            if (fftPos >= FFT_SIZE)
            {
                FastFourierTransform.FFT(true, 10, fftBuffer);

                int halfSize = FFT_SIZE / 2;
                double binsPerIndex = halfSize / 200.0;

                for (int j = 0; j < 200; j++)
                {
                    int startIdx = (int)(j * binsPerIndex);
                    int endIdx = Math.Min((int)((j + 1) * binsPerIndex), halfSize - 1);
                    float maxMag = 0;

                    for (int k = startIdx; k <= endIdx; k++)
                    {
                        float mag = (float)Math.Sqrt(fftBuffer[k].X * fftBuffer[k].X + fftBuffer[k].Y * fftBuffer[k].Y);
                        if (mag > maxMag) maxMag = mag;
                    }

                    // Update the public bins
                    AudioBins[j] = Math.Max(maxMag, AudioBins[j] * 0.8f);
                }
                fftPos = 0;
            }
        }
    }
}
