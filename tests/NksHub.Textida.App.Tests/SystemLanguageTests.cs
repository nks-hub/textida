using System.Globalization;
using NksHub.Textida.App.Text;
using NksHub.Textida.Install;

namespace NksHub.Textida.App.Tests;

/// <summary>The language the program starts in when the user chose none.</summary>
public class SystemLanguageTests
{
    [Theory]
    [InlineData("cs-CZ", "cs"), InlineData("sk-SK", "sk"), InlineData("de-AT", "de"), InlineData("en-GB", "en")]
    [InlineData("zh-CN", "zh-CN"), InlineData("zh-SG", "zh-CN"), InlineData("zh-Hans", "zh-CN"), InlineData("zh-Hans-HK", "zh-CN"), InlineData("zh", "zh-CN")]
    [InlineData("zh-TW", "en"), InlineData("zh-HK", "en"), InlineData("zh-Hant", "en"), InlineData("zh-Hant-MO", "en")]
    [InlineData("fr-FR", "en"), InlineData("pl-PL", "en"), InlineData("ja-JP", "en"), InlineData("", "en")]
    public void The_system_gets_its_own_language_simplified_chinese_only_for_the_simplified_script_and_english_otherwise(string system, string expected) =>
        Assert.Equal(expected, SystemLanguage.Pick(CultureInfo.GetCultureInfo(system), Loc.Languages));
}
