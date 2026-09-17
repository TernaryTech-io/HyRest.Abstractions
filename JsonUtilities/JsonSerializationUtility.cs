using System.Text.Json;
using System.Text.Json.Serialization;

namespace HyRest.Utilities
{
    /// <summary>
    /// For converting HyRest Types to JSON for out APIs that might consume this library.
    /// </summary>
    public static class JsonUtility
    {
        public static JsonSerializerOptions Options => new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            ReferenceHandler = ReferenceHandler.IgnoreCycles
        };
        public static string? Serialize<TObject>(TObject item)
            where TObject : class, IOnBaseRestService
            => JsonSerializer.Serialize(item, Options);
        public static string? Serialize(object item)
            => JsonSerializer.Serialize(item, Options);
        public static string? Serialize(object item, Type type)
            => JsonSerializer.Serialize(item, type, Options);
        public static object? Deserialize(string json, Type type)
            => JsonSerializer.Deserialize(json, type, Options);
        public static T? Deserialize<T>(string json)
            => JsonSerializer.Deserialize<T>(json, Options);
    }
}
