namespace NksHub.Textida.Plugins.TextTools;

/// <summary>Texts the plugin shows, in the languages of the editor; the editor passes the language with each command. Placeholders are written <c>{name}</c>.</summary>
public static class Texts
{
    // columns: cs, en, sk, de, zh-CN
    private static readonly Dictionary<string, string[]> Table = new()
    {
        ["stale"] = ["Dokument se mezitím změnil. Spusťte příkaz znovu.", "The document changed in the meantime. Run the command again.", "Dokument sa medzitým zmenil. Spustite príkaz znova.", "Das Dokument hat sich inzwischen geändert. Führen Sie den Befehl erneut aus.", "文档在此期间已更改。请重新运行命令。"],
        ["stats.task"] = ["Statistika dokumentu", "Document statistics", "Štatistika dokumentu", "Dokumentstatistik", "文档统计信息"],
        ["stats.result"] = ["Bajty: {bytes}, znaky: {characters}, slova: {words}, řádky: {lines}, nejdelší řádek: {longest} znaků.", "Bytes: {bytes}, characters: {characters}, words: {words}, lines: {lines}, longest line: {longest} characters.", "Bajty: {bytes}, znaky: {characters}, slová: {words}, riadky: {lines}, najdlhší riadok: {longest} znakov.", "Bytes: {bytes}, Zeichen: {characters}, Wörter: {words}, Zeilen: {lines}, längste Zeile: {longest} Zeichen.", "共 {bytes} 字节，{characters} 个字符，{words} 个单词，{lines} 行。最长的一行有 {longest} 个字符。"],
        ["stats.partial"] = ["Neúplná statistika, zpracováno {done} z {total} B. ", "Incomplete statistics, {done} of {total} bytes processed. ", "Neúplná štatistika, spracované {done} z {total} B. ", "Unvollständige Statistik, {done} von {total} Bytes verarbeitet. ", "统计信息不完整，已处理 {done} 字节，共 {total} 字节。"],
        ["stats.selection"] = ["Výběr: ", "Selection: ", "Výber: ", "Auswahl: ", "选区："],
        ["stats.topCharacters"] = [" Nejčastější znaky: {list}.", " Most frequent characters: {list}.", " Najčastejšie znaky: {list}.", " Häufigste Zeichen: {list}.", "出现次数最多的字符：{list}。"],
        ["stats.topWords"] = [" Nejčastější slova: {list}.", " Most frequent words: {list}.", " Najčastejšie slová: {list}.", " Häufigste Wörter: {list}.", "出现次数最多的单词：{list}。"],
        ["stats.wordsCapped"] = [" Tabulka slov je plná, další různá slova se nezapočítala.", " The word table is full; further distinct words were not counted.", " Tabuľka slov je plná, ďalšie rôzne slová sa nezapočítali.", " Die Worttabelle ist voll; weitere verschiedene Wörter wurden nicht gezählt.", "单词表已满，未统计此后首次出现的单词。"],
        ["hash.task"] = ["Hash {algorithm}", "Hash {algorithm}", "Hash {algorithm}", "Hash {algorithm}", "计算 {algorithm} 哈希值"],
        ["hash.pickTitle"] = ["Hash", "Hash", "Hash", "Hash", "哈希值"],
        ["hash.pickPlaceholder"] = ["Vyberte algoritmus", "Choose an algorithm", "Vyberte algoritmus", "Algorithmus wählen", "选择算法"],
        ["hash.result"] = ["{algorithm} ({bytes} B): {hash}", "{algorithm} ({bytes} bytes): {hash}", "{algorithm} ({bytes} B): {hash}", "{algorithm} ({bytes} Bytes): {hash}", "{algorithm}（{bytes} 字节）：{hash}"],
        ["hash.cancelled"] = ["Výpočet hashe byl zrušen po {done} z {total} B, výsledek není.", "The hash was cancelled after {done} of {total} bytes; there is no result.", "Výpočet hashu bol zrušený po {done} z {total} B, výsledok nie je.", "Die Hash-Berechnung wurde nach {done} von {total} Bytes abgebrochen; es gibt kein Ergebnis.", "哈希值计算已取消，未生成结果。共 {total} 字节，已处理 {done} 字节。"],
        ["hash.severalRanges"] = ["Označte jen jednu část, nebo nic pro celý dokument.", "Select one part only, or nothing for the whole document.", "Označte len jednu časť, alebo nič pre celý dokument.", "Markieren Sie nur einen Bereich oder nichts für das ganze Dokument.", "请只选择一段文本。要计算整个文档的哈希值，请取消选择。"],
        ["hash.unknown"] = ["Neznámý algoritmus '{algorithm}'.", "Unknown algorithm '{algorithm}'.", "Neznámy algoritmus '{algorithm}'.", "Unbekannter Algorithmus '{algorithm}'.", "未知算法“{algorithm}”。"],
        ["hash.block"] = ["Část {number}: ", "Part {number}: ", "Časť {number}: ", "Teil {number}: ", "第 {number} 部分："],
        ["hash.copied"] = [" Zkopírováno do schránky.", " Copied to the clipboard.", " Skopírované do schránky.", " In die Zwischenablage kopiert.", " 已复制到剪贴板。"],
        ["hash.match"] = [" Shoduje se s vloženým hashem.", " Matches the pasted hash.", " Zhoduje sa s vloženým hashom.", " Stimmt mit dem eingefügten Hash überein.", " 与粘贴的哈希值匹配。"],
        ["hash.differ"] = [" NESHODUJE se s vloženým hashem.", " Does NOT match the pasted hash.", " NEZHODUJE sa s vloženým hashom.", " Stimmt NICHT mit dem eingefügten Hash überein.", " 与粘贴的哈希值不匹配。"],
        ["hash.compareTitle"] = ["Porovnat hash", "Compare Hash", "Porovnať hash", "Hash vergleichen", "比较哈希值"],
        ["hash.compareLabel"] = ["Vložte hash šestnáctkově. CRC-32, MD5, SHA-1, SHA-256, SHA-384 a SHA-512 se poznají podle délky; u jiného algoritmus vyberete hned potom.", "Paste the hash in hex. CRC-32, MD5, SHA-1, SHA-256, SHA-384 and SHA-512 are told by their length; for any other you choose the algorithm next.", "Vložte hash šestnástkovo. CRC-32, MD5, SHA-1, SHA-256, SHA-384 a SHA-512 sa poznajú podľa dĺžky; pri inom algoritmus vyberiete hneď potom.", "Hash hexadezimal einfügen. CRC-32, MD5, SHA-1, SHA-256, SHA-384 und SHA-512 erkennt man an der Länge; bei jedem anderen wählen Sie den Algorithmus anschließend.", "请粘贴十六进制哈希值。可根据长度自动识别 CRC-32、MD5、SHA-1、SHA-256、SHA-384 和 SHA-512。其他算法需在下一步选择。"],
        ["calc.result"] = ["Počet: {count}, součet: {sum}, nejmenší: {min}, největší: {max}, průměr: {average}.", "Count: {count}, sum: {sum}, smallest: {min}, largest: {max}, average: {average}.", "Počet: {count}, súčet: {sum}, najmenšie: {min}, najväčšie: {max}, priemer: {average}.", "Anzahl: {count}, Summe: {sum}, kleinster: {min}, größter: {max}, Durchschnitt: {average}.", "共 {count} 个数，总和：{sum}，最小值：{min}，最大值：{max}，平均值：{average}。"],
        ["calc.ignored"] = [" Přeskočeno položek, které nejsou čísla: {ignored}.", " Skipped items that are not numbers: {ignored}.", " Preskočené položky, ktoré nie sú čísla: {ignored}.", " Übersprungene Einträge, die keine Zahlen sind: {ignored}.", "已跳过 {ignored} 个非数字项。"],
        ["calc.none"] = ["V označeném textu nejsou žádná čísla.", "There are no numbers in the selected text.", "V označenom texte nie sú žiadne čísla.", "Im markierten Text stehen keine Zahlen.", "所选文本中没有数字。"],
        ["calc.noSelection"] = ["Označte čísla, která se mají sečíst.", "Select the numbers to add up.", "Označte čísla, ktoré sa majú sčítať.", "Markieren Sie die Zahlen, die addiert werden sollen.", "请选择要求和的数字。"],
        ["calc.overflow"] = ["Součet je mimo rozsah čísel.", "The sum is outside the range of numbers.", "Súčet je mimo rozsahu čísel.", "Die Summe liegt außerhalb des Zahlenbereichs.", "总和超出了可表示的数值范围。"],
        ["calc.tooLarge"] = ["Označený text má {size} B, limit je {max} B. Označte menší část.", "The selected text is {size} bytes; the limit is {max} bytes. Select a smaller part.", "Označený text má {size} B, limit je {max} B. Označte menšiu časť.", "Der markierte Text hat {size} Bytes, das Limit ist {max} Bytes. Markieren Sie einen kleineren Teil.", "所选文本大小为 {size} 字节，上限为 {max} 字节。请缩小选区。"],
        ["expr.title"] = ["Vyhodnocení výrazu", "Evaluate Expression", "Vyhodnotenie výrazu", "Ausdruck auswerten", "计算表达式"],
        ["expr.label"] = ["Výraz (čísla s tečkou)", "Expression (numbers with a dot)", "Výraz (čísla s bodkou)", "Ausdruck (Zahlen mit Punkt)", "表达式（用半角句点“.”作小数点）"],
        ["expr.result"] = ["{expression} = {result}", "{expression} = {result}", "{expression} = {result}", "{expression} = {result}", "{expression} = {result}"],
        ["expr.noSource"] = ["Označte výraz, nebo dejte kurzor na řádek s výrazem.", "Select an expression, or put the caret on the line that holds it.", "Označte výraz, alebo dajte kurzor na riadok s výrazom.", "Markieren Sie einen Ausdruck oder setzen Sie den Cursor in seine Zeile.", "请选择表达式，或将光标置于表达式所在的行。"],
        ["expr.syntax"] = ["Chyba ve výrazu na pozici {position}: {detail}", "Syntax error in the expression at position {position}: {detail}", "Chyba vo výraze na pozícii {position}: {detail}", "Syntaxfehler im Ausdruck an Position {position}: {detail}", "表达式中位置 {position} 处有语法错误：{detail}"],
        ["expr.unknownName"] = ["Neznámý název '{detail}'. Povoleny jsou jen ABS, ATAN, COS, EXP, LN, ROUND, SIN, SQRT, SQR a TRUNC.", "Unknown name '{detail}'. Only ABS, ATAN, COS, EXP, LN, ROUND, SIN, SQRT, SQR and TRUNC are allowed.", "Neznámy názov '{detail}'. Povolené sú len ABS, ATAN, COS, EXP, LN, ROUND, SIN, SQRT, SQR a TRUNC.", "Unbekannter Name '{detail}'. Erlaubt sind nur ABS, ATAN, COS, EXP, LN, ROUND, SIN, SQRT, SQR und TRUNC.", "未知名称“{detail}”。仅允许使用 ABS、ATAN、COS、EXP、LN、ROUND、SIN、SQRT、SQR 和 TRUNC。"],
        ["expr.domain"] = ["Neplatný argument u {detail} (pozice {position}).", "Invalid argument for {detail} (position {position}).", "Neplatný argument pri {detail} (pozícia {position}).", "Ungültiges Argument bei {detail} (Position {position}).", "{detail} 的参数无效（位置 {position}）。"],
        ["expr.range"] = ["Číslo nebo výsledek je mimo rozsah {detail} (pozice {position}).", "A number or result is out of range {detail} (position {position}).", "Číslo alebo výsledok je mimo rozsahu {detail} (pozícia {position}).", "Eine Zahl oder das Ergebnis liegt außerhalb des Bereichs {detail} (Position {position}).", "数字或结果超出范围 {detail}（位置 {position}）。"],
        ["expr.divisionByZero"] = ["Dělení nulou (pozice {position}).", "Division by zero (position {position}).", "Delenie nulou (pozícia {position}).", "Division durch null (Position {position}).", "除数为零（位置 {position}）。"],
        ["base.title"] = ["Převod soustav", "Convert Number Base", "Prevod sústav", "Zahlensystem umrechnen", "转换进制"],
        ["base.label"] = ["Číslo (desítkově, s 0x, 0b, 0o, nebo římsky)", "Number (decimal, with 0x, 0b, 0o, or Roman)", "Číslo (desiatkovo, s 0x, 0b, 0o, alebo rímsky)", "Zahl (dezimal, mit 0x, 0b, 0o, oder römisch)", "数字（十进制数、以 0x、0b 或 0o 开头的数，或罗马数字）"],
        ["base.result"] = ["Desítkově: {dec}, šestnáctkově: {hex}, osmičkově: {oct}, dvojkově: {bin}", "Decimal: {dec}, hexadecimal: {hex}, octal: {oct}, binary: {bin}", "Desiatkovo: {dec}, šestnástkovo: {hex}, osmičkovo: {oct}, dvojkovo: {bin}", "Dezimal: {dec}, hexadezimal: {hex}, oktal: {oct}, binär: {bin}", "十进制：{dec}，十六进制：{hex}，八进制：{oct}，二进制：{bin}"],
        ["base.roman"] = [" Římsky: {roman}.", " Roman: {roman}.", " Rímsky: {roman}.", " Römisch: {roman}.", " 罗马数字：{roman}。"],
        ["base.date"] = [" Jako milisekundy od 1. 1. 1970: {date} UTC.", " As milliseconds since 1 Jan 1970: {date} UTC.", " Ako milisekundy od 1. 1. 1970: {date} UTC.", " Als Millisekunden seit 1.1.1970: {date} UTC.", " 按自 1970 年 1 月 1 日起经过的毫秒数换算：{date} UTC。"],
        ["base.invalid"] = ["'{text}' není celé ani římské číslo (desítkové, nebo s předponou 0x, 0b, 0o).", "'{text}' is not a whole or Roman number (decimal, or with the prefix 0x, 0b, 0o).", "'{text}' nie je celé ani rímske číslo (desiatkové, alebo s predponou 0x, 0b, 0o).", "'{text}' ist keine ganze oder römische Zahl (dezimal oder mit dem Präfix 0x, 0b, 0o).", "“{text}”不是有效的整数或罗马数字。整数可用十进制表示，也可加上 0x、0b 或 0o 前缀。"],
        ["table.none"] = ["Dokument není zobrazen jako tabulka.", "The document is not shown as a table.", "Dokument nie je zobrazený ako tabuľka.", "Das Dokument wird nicht als Tabelle angezeigt.", "文档未以表格形式显示。"],
        ["table.copied"] = ["Zkopírováno jako {format}: řádků {rows}, sloupců {columns}.", "Copied as {format}: {rows} rows, {columns} columns.", "Skopírované ako {format}: riadkov {rows}, stĺpcov {columns}.", "Kopiert als {format}: {rows} Zeilen, {columns} Spalten.", "已将 {rows} 行 {columns} 列的数据复制为 {format}。"],
        ["table.sqlTitle"] = ["Kopírovat jako SQL INSERT", "Copy as SQL INSERT", "Kopírovať ako SQL INSERT", "Als SQL INSERT kopieren", "复制为 SQL INSERT 语句"],
        ["table.sqlLabel"] = ["Název tabulky", "Table name", "Názov tabuľky", "Tabellenname", "表名"],
    };

    private static int Column(string language) => language switch { "cs" => 0, "sk" => 2, "de" => 3, "zh-CN" => 4, _ => 1 };

    public static string Get(string language, string key, params (string Name, string Value)[] arguments)
    {
        var text = Table[key][Column(language)];
        foreach (var (name, value) in arguments) text = text.Replace("{" + name + "}", value);
        return text;
    }
}
