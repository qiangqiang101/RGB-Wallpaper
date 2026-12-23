using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Avalonia.Media;

namespace Wallpaper_UI;

/// <summary>
/// Source-generated System.Text.Json metadata for the files the app reads and writes
/// (usersave_*.json, config.json). No runtime reflection, so it is trimming/NativeAOT friendly.
/// The settings stay compatible with files written by the previous Newtonsoft.Json version.
/// </summary>
[JsonSourceGenerationOptions(
    WriteIndented = true,
    IncludeFields = true,                 // UserSave stores its settings in public fields
    PropertyNameCaseInsensitive = true,
    ReadCommentHandling = JsonCommentHandling.Skip,
    AllowTrailingCommas = true,
    NumberHandling = JsonNumberHandling.AllowReadingFromString,
    Converters = new[] { typeof(ColorJsonConverter) })]
[JsonSerializable(typeof(UserSave))]
[JsonSerializable(typeof(Dictionary<string, int>))]
internal partial class AppJsonContext : JsonSerializerContext
{
}

/// <summary>
/// Reads/writes Avalonia <see cref="Color"/> as {"A":255,"R":0,"G":0,"B":0}, the format Newtonsoft.Json used.
/// </summary>
internal sealed class ColorJsonConverter : JsonConverter<Color>
{
    public override Color Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.String)
        {
            // Also accept "#AARRGGBB" / "#RRGGBB" strings.
            return Color.TryParse(reader.GetString(), out var parsed) ? parsed : Colors.Black;
        }

        if (reader.TokenType != JsonTokenType.StartObject)
        {
            throw new JsonException($"Unexpected token {reader.TokenType} for Color.");
        }

        byte a = 255, r = 0, g = 0, b = 0;
        while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
        {
            if (reader.TokenType != JsonTokenType.PropertyName)
            {
                continue;
            }

            string name = reader.GetString() ?? string.Empty;
            reader.Read();
            if (reader.TokenType != JsonTokenType.Number)
            {
                reader.Skip();
                continue;
            }

            byte value = (byte)Math.Clamp(reader.GetInt32(), 0, 255);
            switch (name.ToUpperInvariant())
            {
                case "A": a = value; break;
                case "R": r = value; break;
                case "G": g = value; break;
                case "B": b = value; break;
            }
        }

        return Color.FromArgb(a, r, g, b);
    }

    public override void Write(Utf8JsonWriter writer, Color value, JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        writer.WriteNumber("A", value.A);
        writer.WriteNumber("R", value.R);
        writer.WriteNumber("G", value.G);
        writer.WriteNumber("B", value.B);
        writer.WriteEndObject();
    }
}
