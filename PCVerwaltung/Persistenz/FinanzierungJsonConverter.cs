using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using PCVerwaltung.Classes;

namespace PCVerwaltung.Persistenz
{
    /// <summary>
    /// Konverter für die Serialisierung und Deserialisierung von Finanzierungsdaten.
    /// Unterstützt sowohl neue als auch alte (legacy) Werte.
    /// </summary>
    public sealed class FinanzierungJsonConverter : JsonConverter<Finanzierung>
    {
        // Mapping für String-Token (case-insensitive)
        private static readonly Dictionary<string, Finanzierung> StringMap = new Dictionary<string, Finanzierung>(StringComparer.OrdinalIgnoreCase)
        {
            { "barkauf", Finanzierung.Barkauf },
            { "rechnung", Finanzierung.Barkauf }, // Legacy
            { "bar", Finanzierung.Barkauf },      // Legacy
            { "finanzierung", Finanzierung.Finanzierung },
            { "ratenzahlung", Finanzierung.Finanzierung }, // Legacy
            { "leasing", Finanzierung.Finanzierung }       // Legacy
        };

        // Mapping für Zahlentoken (Legacy-Werte)
        private static readonly Dictionary<int, Finanzierung> NumberMap = new Dictionary<int, Finanzierung>
        {
            { 0, Finanzierung.Barkauf },
            { 1, Finanzierung.Barkauf },
            { 2, Finanzierung.Finanzierung }, // Legacy: Ratenzahlung
            { 3, Finanzierung.Finanzierung }  // Legacy: Leasing
        };

        /// <summary>
        /// Liest einen Finanzierungs-Wert aus dem JSON-Stream.
        /// </summary>
        public override Finanzierung Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.String)
            {
                string? value = reader.GetString();
                if (value != null && StringMap.TryGetValue(value, out Finanzierung result))
                {
                    return result;
                }
                throw new JsonException("Ungültiges Finanzierungsformat: Unbekannter String-Wert.");
            }
            else if (reader.TokenType == JsonTokenType.Number)
            {
                int value = reader.GetInt32();
                if (NumberMap.TryGetValue(value, out Finanzierung result))
                {
                    return result;
                }
                throw new JsonException("Ungültiges Finanzierungsformat: Unbekannter Zahlenwert.");
            }

            throw new JsonException("Ungültiges Finanzierungsformat: Erwartet String oder Zahl.");
        }

        /// <summary>
        /// Schreibt einen Finanzierungs-Wert in den JSON-Stream.
        /// </summary>
        public override void Write(Utf8JsonWriter writer, Finanzierung value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.ToString());
        }
    }
}
