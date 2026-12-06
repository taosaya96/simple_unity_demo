using System;
using System.Globalization;
using Newtonsoft.Json;

namespace GameDemo
{
    /// <summary>Project-wide JSON entry point. Settings are private to prevent global mutation.</summary>
    public static class JsonCore
    {
        private static readonly JsonSerializerSettings Settings = new JsonSerializerSettings
        {
            Culture = CultureInfo.InvariantCulture,
            TypeNameHandling = TypeNameHandling.None,
            MissingMemberHandling = MissingMemberHandling.Ignore,
            DateParseHandling = DateParseHandling.None,
            Converters = { new VectorConverter() }
        };

        public static string Serialize<T>(T value, bool prettyPrint = false) =>
            JsonConvert.SerializeObject(value, prettyPrint ? Formatting.Indented : Formatting.None, Settings);

        /// <summary>Malformed/empty JSON throws. JSON null is supported for nullable/reference types.</summary>
        public static T Deserialize<T>(string json)
        {
            if (string.IsNullOrWhiteSpace(json)) throw new ArgumentException("JSON cannot be empty.", nameof(json));
            return JsonConvert.DeserializeObject<T>(json, Settings);
        }

        public static bool TryDeserialize<T>(string json, out T value)
        {
            value = default;
            if (string.IsNullOrWhiteSpace(json)) return false;
            try
            {
                value = Deserialize<T>(json);
                return true;
            }
            catch (JsonException) { return false; }
            catch (FormatException) { return false; }
            catch (OverflowException) { return false; }
        }
    }
}

