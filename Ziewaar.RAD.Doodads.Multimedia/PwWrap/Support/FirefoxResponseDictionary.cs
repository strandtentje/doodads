using System.Collections;
using System.Diagnostics.CodeAnalysis;
using Microsoft.Playwright;

namespace Ziewaar.RAD.Doodads.Multimedia.PwWrap.Support;

public class FirefoxResponseDictionary(IResponse response) : IReadOnlyDictionary<string, object>
{
    public IEnumerator<KeyValuePair<string, object>> GetEnumerator() =>
        Keys.Select(x => KeyValuePair.Create(x, this[x])).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    public int Count => this.Keys.Count();
    public bool ContainsKey(string key) => TryGetValue(key, out var _);

    public bool TryGetValue(string key, [MaybeNullWhen(false)] out object value)
    {
        value = key switch
        {
            "status" => response.Status,
            "statustext" => response.StatusText,
            "responseurl" => response.Url,
            _ => int.MinValue,
        };
        return value != (object)int.MinValue;
    }

    public object this[string key] => TryGetValue(key, out var value) ? value : throw new KeyNotFoundException();
    public IEnumerable<string> Keys { get; } = ["status", "statustext", "responseurl"];
    public IEnumerable<object> Values => [.. Keys.Select(x => this[x])];
}