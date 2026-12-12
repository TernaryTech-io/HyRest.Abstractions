using System.Text.Json;
using System.Text.Json.Serialization;

namespace HyRest.Utilities
{
    /// <summary>
    /// JSON settings shared by the whole library, for talking to the Hyland APIs and for turning HyRest objects into JSON.
    /// </summary>
    /// <remarks>
    /// The options instances are created once. System.Text.Json caches type metadata per options instance,
    /// so a fresh instance per call would rebuild that metadata on every request.
    /// </remarks>
    public static class JsonUtility
    {
        /// <summary>Compact options used on the wire: Refit request and response bodies, and the cache.</summary>
        public static JsonSerializerOptions ApiOptions { get; } = Create(writeIndented: false);

        /// <summary>Indented options used by <c>ToJson()</c>, for output a person will read.</summary>
        public static JsonSerializerOptions Options { get; } = Create(writeIndented: true);

        private static JsonSerializerOptions Create(bool writeIndented)
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = writeIndented,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                // Some Administration models (file type identifiers, EVM values) use PascalCase names.
                PropertyNameCaseInsensitive = true,
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
                ReferenceHandler = ReferenceHandler.IgnoreCycles
            };
            options.MakeReadOnly(populateMissingResolver: true);
            return options;
        }

        /// <summary>Serializes a HyRest object with the indented <see cref="Options"/>.</summary>
        public static string? Serialize<TObject>(TObject item)
            where TObject : class, IOnBaseRestService
            => JsonSerializer.Serialize(item, Options);

        /// <summary>Serializes any object with the indented <see cref="Options"/>.</summary>
        public static string? Serialize(object item)
            => JsonSerializer.Serialize(item, Options);

        /// <summary>Serializes <paramref name="item"/> as <paramref name="type"/> with the indented <see cref="Options"/>.</summary>
        public static string? Serialize(object item, Type type)
            => JsonSerializer.Serialize(item, type, Options);

        /// <summary>Deserializes <paramref name="json"/> to <paramref name="type"/>.</summary>
        public static object? Deserialize(string json, Type type)
            => JsonSerializer.Deserialize(json, type, Options);

        /// <summary>Deserializes <paramref name="json"/> to <typeparamref name="T"/>.</summary>
        public static T? Deserialize<T>(string json)
            => JsonSerializer.Deserialize<T>(json, Options);
    }
}
