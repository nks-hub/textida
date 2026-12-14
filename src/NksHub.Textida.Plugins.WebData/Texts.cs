namespace NksHub.Textida.Plugins.WebData;

/// <summary>Texts the plugin shows, in the languages of the editor; the editor passes the language with each command. Placeholders are written <c>{name}</c>.</summary>
public static class Texts
{
    // columns: cs, en, sk, de, zh-CN
    private static readonly Dictionary<string, string[]> Table = new()
    {
        ["stale"] = ["Dokument se mezitím změnil. Spusťte příkaz znovu.", "The document changed in the meantime. Run the command again.", "Dokument sa medzitým zmenil. Spustite príkaz znova.", "Das Dokument hat sich inzwischen geändert. Führen Sie den Befehl erneut aus.", "文档在此期间已更改。请重新运行命令。"],
        ["tooLarge"] = ["Dokument má {size} B, limit je {max} B.", "The document is {size} bytes; the limit is {max} bytes.", "Dokument má {size} B, limit je {max} B.", "Das Dokument hat {size} Bytes, das Limit ist {max} Bytes.", "文档大小为 {size} 字节，上限为 {max} 字节。"],
        ["color.none"] = ["V označení ani u kurzoru není žádná barva.", "There is no colour in the selection or at the caret.", "V označení ani pri kurzore nie je žiadna farba.", "In der Markierung oder am Cursor steht keine Farbe.", "选区和光标处均未找到颜色值。"],
        ["color.unchanged"] = ["Barva už je v tomto zápisu.", "The colour is already written this way.", "Farba je už v tomto zápise.", "Die Farbe ist bereits so geschrieben.", "颜色值已采用此格式。"],
        ["color.doneOne"] = ["Barva byla převedena.", "The colour was converted.", "Farba bola prevedená.", "Die Farbe wurde umgewandelt.", "已转换颜色值。"],
        ["color.doneMany"] = ["Převedeno barev: {count}.", "{count} colours converted.", "Prevedených farieb: {count}.", "{count} Farben umgewandelt.", "已转换 {count} 个颜色值。"],
        ["keys.tooMany"] = ["Soubor má víc klíčů, než se vejde do přehledu ({max}). Zobrazí se prvních {max}.", "The file has more keys than the outline holds ({max}). The first {max} are shown.", "Súbor má viac kľúčov, než sa zmestí do prehľadu ({max}). Zobrazí sa prvých {max}.", "Die Datei hat mehr Schlüssel, als die Gliederung fasst ({max}). Die ersten {max} werden gezeigt.", "文件中的键数超过大纲的显示上限（{max} 个）。仅显示前 {max} 个键。"],
        ["keys.syntax"] = ["Chyba syntaxe na řádku {line}: klíče za ní se nezobrazí.", "Syntax error at line {line}: the keys after it are not shown.", "Chyba syntaxe na riadku {line}: kľúče za ňou sa nezobrazia.", "Syntaxfehler in Zeile {line}: Die Schlüssel danach werden nicht gezeigt.", "第 {line} 行有语法错误，未显示该错误之后的键。"],
    };

    private static int Column(string language) => language switch { "cs" => 0, "sk" => 2, "de" => 3, "zh-CN" => 4, _ => 1 };

    public static string Get(string language, string key, params (string Name, string Value)[] arguments)
    {
        var text = Table[key][Column(language)];
        foreach (var (name, value) in arguments) text = text.Replace("{" + name + "}", value);
        return text;
    }
}
