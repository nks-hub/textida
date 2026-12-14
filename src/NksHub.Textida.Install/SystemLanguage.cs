using System.Globalization;

namespace NksHub.Textida.Install;

/// <summary>The interface language of the editor and of the installer when the user chose none.</summary>
public static class SystemLanguage
{
    /// <summary>The language of a system whose own language the program does not have.</summary>
    public const string Fallback = "en";

    /// <summary>The fonts of Windows, macOS and Linux with the simplified forms of Chinese characters. Asked for such a character, a system that is not Chinese may answer with a Japanese or Taiwanese font.</summary>
    public static readonly IReadOnlyList<string> SimplifiedChineseFonts = ["Microsoft YaHei UI", "PingFang SC", "Noto Sans CJK SC", "Noto Sans SC", "Source Han Sans SC", "WenQuanYi Micro Hei"];

    /// <summary>
    /// The language of <paramref name="shipped"/> that <paramref name="system"/> or one of its parents names. Chinese ships in the simplified script only, so zh-CN, zh-SG and
    /// zh-Hans get it, and zh-TW, zh-HK and zh-Hant get <see cref="Fallback"/> like every language that is not shipped.
    /// </summary>
    public static string Pick(CultureInfo system, IReadOnlyList<string> shipped)
    {
        for (var culture = system; culture.Name.Length > 0 && culture.Name != "zh-Hant"; culture = culture.Parent)
        {
            string tag = culture.Name is "zh-Hans" or "zh" ? "zh-CN" : culture.Name;
            if (shipped.Contains(tag)) return tag;
        }
        return Fallback;
    }
}
