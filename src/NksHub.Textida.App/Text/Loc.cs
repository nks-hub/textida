using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using NksHub.Textida.Install;
using NksHub.Textida.Workbench.Commands;

namespace NksHub.Textida.App.Text;

[JsonSerializable(typeof(Dictionary<string, string>))]
internal sealed partial class StringsJson : JsonSerializerContext;

/// <summary>
/// UI text catalogue. One embedded JSON file per language of <see cref="StringTable.UiLanguages"/> (<c>Strings/{tag}.json</c>, flat key to text).
/// Placeholders are named, <c>{name}</c>; <c>{{</c> and <c>}}</c> are literal braces.
/// Plural forms are separate keys <c>key.one</c>, <c>key.few</c>, <c>key.many</c>, <c>key.other</c> chosen by <see cref="PluralRules"/>.
/// A missing key falls back to English, then to the key itself, so a label is never empty.
/// </summary>
public static class Loc
{
    /// <summary>The language the texts are written in first; a system in a language the program does not have gets <see cref="SystemLanguage.Fallback"/> instead.</summary>
    public const string DefaultLanguage = "cs";

    private static readonly Dictionary<string, IReadOnlyDictionary<string, string>> Catalogs = LoadAll();
    private static IReadOnlyDictionary<string, string> _current = Catalogs[DefaultLanguage];
    private static bool _transformed;

    public static string Language { get; private set; } = DefaultLanguage;

    /// <summary>Raised after <see cref="SetLanguage"/> changed the active language.</summary>
    public static event Action? Changed;

    public static IReadOnlyList<string> Languages => StringTable.UiLanguages;

    internal static IReadOnlyDictionary<string, string> Catalog(string language) => Catalogs[language];

    /// <summary>Switches the language; an unknown tag gives English. Returns the tag actually in use.</summary>
    public static string SetLanguage(string tag)
    {
        var use = Catalogs.ContainsKey(tag) ? tag : SystemLanguage.Fallback;
        if (use == Language && !_transformed) return use;
        _transformed = false;
        Language = use;
        _current = Catalogs[use];
        Changed?.Invoke();
        return use;
    }

    /// <summary>
    /// Uses the texts of <paramref name="language"/> run through <paramref name="transform"/> until the next <see cref="SetLanguage"/>, which restores the real ones.
    /// The layout checks lengthen the texts with it to find labels that a longer translation would clip. The plural rules stay those of the language.
    /// </summary>
    internal static void UseTransformed(string language, Func<string, string> transform)
    {
        _current = Catalogs[language].ToDictionary(kv => kv.Key, kv => transform(kv.Value), StringComparer.Ordinal);
        Language = language;
        _transformed = true;
        Changed?.Invoke();
    }

    public static string Get(string key, params (string Name, object Value)[] args) => Format(Lookup(key), args);

    /// <summary>Text for a count: picks the plural form of the active language; <c>{count}</c> is filled in automatically.</summary>
    public static string Plural(string key, long count, params (string Name, object Value)[] args)
    {
        var category = PluralRules.Select(Language, count);
        var text = Lookup($"{key}.{category}", fallbackKey: $"{key}.other");
        return Format(text, [("count", count), .. args]);
    }

    private static string Lookup(string key, string? fallbackKey = null) => Resolve(_current, Catalogs[SystemLanguage.Fallback], key, fallbackKey);

    /// <summary>Active language first, then the fallback language, then the key itself. <paramref name="fallbackKey"/> is tried within each language (plural "other").</summary>
    internal static string Resolve(IReadOnlyDictionary<string, string> current, IReadOnlyDictionary<string, string> defaults, string key, string? fallbackKey = null) =>
        Find(current, key, fallbackKey) ?? Find(defaults, key, fallbackKey) ?? key; // no array of the two: this runs for every text of every status update

    private static string? Find(IReadOnlyDictionary<string, string> catalog, string key, string? fallbackKey) =>
        catalog.TryGetValue(key, out var text) || fallbackKey is not null && catalog.TryGetValue(fallbackKey, out text) ? text : null;

    internal static string Format(string template, (string Name, object Value)[] args)
    {
        if (template.IndexOf('{') < 0 && template.IndexOf('}') < 0) return template;
        var sb = new StringBuilder(template.Length + 16);
        for (int i = 0; i < template.Length; i++)
        {
            char c = template[i];
            if ((c == '{' || c == '}') && i + 1 < template.Length && template[i + 1] == c) { sb.Append(c); i++; }
            else if (c == '{')
            {
                int end = template.IndexOf('}', i);
                if (end < 0) { sb.Append(template, i, template.Length - i); break; }
                var name = template.AsSpan(i + 1, end - i - 1);
                string? value = null;
                foreach (var a in args) if (name.SequenceEqual(a.Name)) { value = Convert.ToString(a.Value, System.Globalization.CultureInfo.InvariantCulture); break; }
                sb.Append(value ?? template.Substring(i, end - i + 1));
                i = end;
            }
            else sb.Append(c);
        }
        return sb.ToString();
    }

    /// <summary>Names of the placeholders in a template, for the consistency tests.</summary>
    internal static IReadOnlySet<string> Placeholders(string template)
    {
        var set = new HashSet<string>();
        for (int i = 0; i < template.Length; i++)
        {
            if ((template[i] == '{' || template[i] == '}') && i + 1 < template.Length && template[i + 1] == template[i]) { i++; continue; }
            if (template[i] != '{') continue;
            int end = template.IndexOf('}', i);
            if (end < 0) break;
            set.Add(template.Substring(i + 1, end - i - 1));
            i = end;
        }
        return set;
    }

    private static Dictionary<string, IReadOnlyDictionary<string, string>> LoadAll()
    {
        var asm = typeof(Loc).Assembly;
        const string prefix = "NksHub.Textida.App.Strings.", suffix = ".json";
        var result = new Dictionary<string, IReadOnlyDictionary<string, string>>(StringComparer.Ordinal);
        var resources = asm.GetManifestResourceNames();
        foreach (var tag in StringTable.UiLanguages)
        {
            var name = prefix + tag + suffix;
            using var stream = asm.GetManifestResourceStream(name) ?? throw new InvalidDataException($"string catalogue {name} is not embedded");
            var catalogue = JsonSerializer.Deserialize(stream, StringsJson.Default.DictionaryStringString)
                ?? throw new InvalidDataException($"empty string catalogue {name}");
            foreach (var part in resources.Where(n => n.StartsWith(prefix, StringComparison.Ordinal) && n != name && n.EndsWith("." + tag + suffix, StringComparison.Ordinal)).Order(StringComparer.Ordinal))
            {
                using var extra = asm.GetManifestResourceStream(part)!;
                var entries = JsonSerializer.Deserialize(extra, StringsJson.Default.DictionaryStringString)
                    ?? throw new InvalidDataException($"empty string catalogue {part}");
                foreach (var entry in entries)
                    if (!catalogue.TryAdd(entry.Key, entry.Value)) throw new InvalidDataException($"duplicate string key {entry.Key} in {part}");
            }
            result[tag] = catalogue;
        }
        return result;
    }
}

/// <summary>CLDR plural categories for whole numbers. Add a language by adding a case.</summary>
public static class PluralRules
{
    /// <summary>Categories a catalogue must provide for the language (always includes "other").</summary>
    public static IReadOnlyList<string> Categories(string language) => language switch
    {
        "cs" or "sk" => ["one", "few", "other"],
        "zh-CN" => ["other"],
        _ => ["one", "other"], // en, de and the default rule
    };

    public static string Select(string language, long n)
    {
        n = Math.Abs(n);
        return language switch
        {
            "cs" or "sk" => n == 1 ? "one" : n is >= 2 and <= 4 ? "few" : "other",
            "zh-CN" => "other",
            _ => n == 1 ? "one" : "other",
        };
    }
}
