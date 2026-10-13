using System.Text.Json;

namespace PulsoCia.Helpers;

public static class SessionExtensions
{
    public static void SetObject<T>(this ISession s, string key, T valor) =>
        s.SetString(key, JsonSerializer.Serialize(valor));

    public static T? GetObject<T>(this ISession s, string key)
    {
        var json = s.GetString(key);
        return json == null ? default : JsonSerializer.Deserialize<T>(json);
    }
}
