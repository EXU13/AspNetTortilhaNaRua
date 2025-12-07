using System.Text.Json;

namespace TortilhaNaRua.Web.Extensions
{
    public static class SessionExtensions
    {
        private static readonly JsonSerializerOptions _options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

        public static void Set<T>(this ISession session, string key, T value)
        {
            if (session == null) throw new ArgumentNullException(nameof(session));
            session.SetString(key, JsonSerializer.Serialize(value, _options));
        }

        public static T? Get<T>(this ISession session, string key)
        {
            if (session == null) throw new ArgumentNullException(nameof(session));
            var value = session.GetString(key);
            return value == null ? default : JsonSerializer.Deserialize<T>(value, _options);
        }
    }
}
