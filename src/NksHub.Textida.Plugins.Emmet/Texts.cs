namespace NksHub.Textida.Plugins.Emmet;

/// <summary>Texts the plugin shows, in the languages of the editor; the editor passes the language with each command. Placeholders are written <c>{name}</c>.</summary>
public static class Texts
{
    // columns: cs, en, sk, de, zh-CN
    private static readonly Dictionary<string, string[]> Table = new()
    {
        ["none"] = ["Před kurzorem není žádná zkratka Emmet.", "There is no Emmet abbreviation in front of the caret.", "Pred kurzorom nie je žiadna skratka Emmet.", "Vor dem Cursor steht keine Emmet-Abkürzung.", "光标前没有 Emmet 缩写。"],
        ["stale"] = ["Dokument se mezitím změnil, zkratka se nerozbalila.", "The document changed meanwhile; the abbreviation was not expanded.", "Dokument sa medzitým zmenil, skratka sa nerozbalila.", "Das Dokument hat sich inzwischen geändert; die Abkürzung wurde nicht erweitert.", "文档在此期间已更改，未展开缩写。"],
        ["tooLarge"] = ["Rozbalení by bylo delší než {max} znaků.", "The expansion would be longer than {max} characters.", "Rozbalenie by bolo dlhšie než {max} znakov.", "Die Erweiterung wäre länger als {max} Zeichen.", "展开后的内容将超过 {max} 个字符。"],
        ["invalid"] = ["Zkratka není platná.", "The abbreviation is not valid.", "Skratka nie je platná.", "Die Abkürzung ist ungültig.", "缩写无效。"],
        ["failed"] = ["Zkratku se nepodařilo rozbalit.", "The abbreviation could not be expanded.", "Skratku sa nepodarilo rozbaliť.", "Die Abkürzung konnte nicht erweitert werden.", "无法展开缩写。"],
        ["preview.title"] = ["Náhled zkratky Emmet", "Emmet abbreviation preview", "Náhľad skratky Emmet", "Vorschau der Emmet-Abkürzung", "Emmet 缩写预览"],
        ["preview.message"] = ["{abbreviation}\n\n{text}\n\nRozbalit?", "{abbreviation}\n\n{text}\n\nExpand it?", "{abbreviation}\n\n{text}\n\nRozbaliť?", "{abbreviation}\n\n{text}\n\nErweitern?", "{abbreviation}\\n\\n{text}\\n\\n是否展开？"],
        ["wrap.title"] = ["Obalit zkratkou Emmet", "Wrap with an Emmet abbreviation", "Obaliť skratkou Emmet", "Mit Emmet-Abkürzung umschließen", "使用 Emmet 缩写包裹文本"],
        ["wrap.label"] = ["Zkratka (například div.box nebo ul>li*):", "Abbreviation (for example div.box or ul>li*):", "Skratka (napríklad div.box alebo ul>li*):", "Abkürzung (zum Beispiel div.box oder ul>li*):", "缩写（例如 div.box 或 ul>li*）："],
        ["wrap.empty"] = ["Nejdřív označte text, který se má obalit.", "Select the text to wrap first.", "Najprv označte text, ktorý sa má obaliť.", "Markieren Sie zuerst den Text, der umschlossen werden soll.", "请先选择要包裹的文本。"],
        ["wrap.html"] = ["Obalení zkratkou funguje jen v HTML.", "Wrapping with an abbreviation works in HTML only.", "Obalenie skratkou funguje len v HTML.", "Das Umschließen mit einer Abkürzung funktioniert nur in HTML.", "仅在 HTML 中才能使用缩写包裹文本。"],
        ["wrap.tooBig"] = ["Označený text je větší než {max} bajtů.", "The selected text is larger than {max} bytes.", "Označený text je väčší než {max} bajtov.", "Der markierte Text ist größer als {max} Bytes.", "所选文本大小超过 {max} 字节。"],
    };

    private static int Column(string language) => language switch { "cs" => 0, "sk" => 2, "de" => 3, "zh-CN" => 4, _ => 1 };

    public static string Get(string language, string key, params (string Name, string Value)[] arguments)
    {
        var text = Table[key][Column(language)];
        foreach (var (name, value) in arguments) text = text.Replace("{" + name + "}", value);
        return text;
    }
}
