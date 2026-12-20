# Textida

[![Release build](https://github.com/nks-hub/textida/actions/workflows/release.yml/badge.svg)](https://github.com/nks-hub/textida/actions/workflows/release.yml)
[![Release](https://img.shields.io/github/v/release/nks-hub/textida)](https://textida.nks-hub.cz/wiki/download)
[![.NET](https://img.shields.io/badge/.NET-10.0-512BD4)](https://dotnet.microsoft.com/)
[![Platform](https://img.shields.io/badge/platform-Windows%2010%2B%20%7C%20macOS%2014%2B%20%7C%20Linux-lightgrey)](#požiadavky)
[![License](https://img.shields.io/badge/license-MIT-green)](LICENSE)

> Textida na Windows, macOS a Linuxe číta dokument po stránkach, takže otvorí aj súbor väčší ako dostupná pamäť RAM.

**Jazyky:** [English](README.md) · [Čeština](README.cs.md) · Slovenčina · [Deutsch](README.de.md)

![Zdroj Markdownu a náhľad v Textide](assets/screenshots/markdown-editor.png)

[Úzke okno](assets/screenshots/markdown-narrow.png) · [Výsledky hľadania](assets/screenshots/search-results.png) · [Zmeny Gitu](assets/screenshots/git-changes.png) · [Symboly](assets/screenshots/symbols.png)

*Vývojové zostavenie pre Windows · 803b1638*

[Web Textidy](https://textida.nks-hub.cz/) · [Návody](https://textida.nks-hub.cz/wiki/guides) · [Snímky obrazovky](https://textida.nks-hub.cz/wiki/screenshots) · [Textida na NKS Hub](https://nks-hub.cz/reference/repo-textida)

Editor je nový program inšpirovaný PSPadom. Nepoužíva kód, dáta ani zdroje PSPadu.

## Funkcie

- 📄 **Dokumenty po stránkach** - z disku číta len viditeľné úseky a úpravy drží zvlášť, s funkciou späť a ukladaním, ktoré nezmení nedotknuté bajty.
- 📌 **Karty a súbory** - Kliknutím na súbor otvoríte náhľad. Kartu pripnete z jej ponuky. Cez cestu dole prejdete na ďalšie súbory v priečinku.
- 🔍 **Hľadanie a navigácia** - Zhody zoskupíte podľa priečinka alebo súboru. Po výbere zhody uvidíte okolité riadky a súbor môžete otvoriť vedľa výsledkov. Hľadanie aj nahrádzanie vynechá skryté cesty projektu.
- 🔤 **Text a hex** - rozpoznanie kódovania, prevod do zvoleného kódovania, úpravy textu a hexadecimálny pohľad na ten istý dokument.
- 📝 **Markdown** - Na prázdnom riadku Markdownu napíšte `/` a vyberte blok. Pri čítaní upravíte zdroj bloku klávesom F2. V úzkom paneli sa náhľad presunie pod text.
- 🎨 **Farebné motívy** - desať motívov editora, farba, tučné písmo a kurzíva pre každý druh tokenu, import motívov TextMate a VS Code.
- 🗂️ **Veľký JSON** - formátovaný pohľad, ktorý číta súbor po blokoch na pozadí a upravuje hodnoty priamo.
- 🌳 **Štruktúrované dokumenty** - režimy `Zdroj`, `Strom`, `Tabuľka`, `Graf` a `Zdroj a strom` pre JSON, JSONC, XML, YAML a NEON. Hľadanie uzlov, kopírovanie ciest alebo zdroja, úpravy hodnôt a skok na ich miesto v zdroji.
- 🧮 **CSV a TSV** - prepínanie medzi zdrojom a upraviteľnou tabuľkou nad tým istým dokumentom.
- 🌿 **Git** - Na jednej karte uvidíte zmeny pripravené na commit aj ostatné úpravy. Jednotlivé zmeny vyberiete na paneli Gitu.
- 🧩 **Pribalené nástroje** - samostatné procesy pluginov na formátovanie, štatistiku textu, hashe a jazykové nástroje a k tomu server MCP.
- 📦 **Balíky pre desktop** - inštalátor a prenosný ZIP pre Windows, DMG a ZIP pre macOS a balíky pre Linux. Vydané zostavenia NativeAOT majú runtime v sebe.

## Požiadavky

- Windows 10 22H2 alebo novší (x64), alebo macOS 14 alebo novší (Apple silicon aj Intel)
- Linux (skúšobne): Debian 12 alebo novší, alebo Ubuntu 22.04 alebo novší, na x64 alebo ARM64
- .NET SDK 10.0.403 (pevne v `global.json`) na zostavenie zo zdrojov; stiahnuté balíky NativeAOT nainštalovaný runtime .NET nepotrebujú
- [ripgrep](https://github.com/BurntSushi/ripgrep) len na porovnávacie meranie hľadania

## Inštalácia

[Vyberte balík pre svoj systém](https://textida.nks-hub.cz/wiki/download). Balíky pre Windows nemajú podpis vydavateľa, preto môže SmartScreen zobraziť varovanie. Od [verzie 0.1.15](https://github.com/nks-hub/textida/releases/tag/v0.1.15) má aplikácia pre macOS podpis Developer ID a overenie od spoločnosti Apple.

- **Windows:** `TextidaSetup-<version>-win-x64.exe` inštaluje pre aktuálneho používateľa bez práv správcu; ZIP je prenosná verzia.
- **macOS:** `Textida-<version>-osx-arm64.dmg` (Apple silicon) alebo `-osx-x64.dmg` (Intel). Presuňte Textidu do priečinka Aplikácie.
- **Linux (skúšobne):** `textida_<version>_amd64.deb` pre x64 alebo `textida_<version>_arm64.deb` pre ARM64. Zodpovedajúci archív tar `linux-x64` alebo `linux-arm64` obsahuje `install.sh`, ktorý inštaluje do `~/.local` a potrebuje OpenSSL 3 a ICU z distribúcie.

### Debian a Ubuntu (apt)

Balíky z vydaní sú aj v apt repozitári NKS Hub, takže nové verzie prinesie `apt upgrade`. Repozitár má balíky pre x64 (`amd64`) a ARM64 (`arm64`):

```bash
curl -fsSL https://repo.nks-hub.cz/public-key.gpg | sudo gpg --dearmor -o /usr/share/keyrings/nks-dev.gpg

sudo tee /etc/apt/sources.list.d/textida.sources > /dev/null <<'EOF'
Types: deb
URIs: https://repo.nks-hub.cz/textida/
Suites: stable
Components: main
Architectures: amd64 arm64
Signed-By: /usr/share/keyrings/nks-dev.gpg
EOF

sudo apt update
sudo apt install textida
```

Metadáta repozitára podpisuje `NKS Dev <dev@nks-hub.cz>`. Odinštaluje sa príkazom `sudo apt remove textida`; nastavenia v `~/.config` zostanú.

Zostavenie zo zdrojov:

```bash
git clone https://github.com/nks-hub/textida.git
cd textida
dotnet build
dotnet test --filter "Category!=Perf"
```

Testy `Perf` merajú čas a potrebujú zostavenie Release opísané v časti [Vývoj](#vývoj).

## Použitie

Na Windows spustite `Textida.exe`, na macOS otvorte Textidu z priečinka Aplikácie a na Linuxe spustite `textida`. Súbor otvorte z menu, presunutím do okna alebo cestou na príkazovom riadku. Dokumenty Markdown majú režim čítania, úprav a zdroja.

Tlačidlami nad dokumentom prepínajte medzi pohľadmi. Strom ukazuje kľúče a hodnoty na jednom riadku, tabuľka zobrazuje riadky po stránkach. Graf môžete posúvať a približovať. CSV a TSV majú režimy `Zdroj` a `Tabuľka`. Prepnutie pohľadu zachová ten istý dokument aj históriu krokov `Späť`. V režime `Zdroj a strom` prejdete klávesmi `F6` a `Shift+F6` medzi zdrojom, stromom a ďalšími otvorenými panelmi. Odkazy v YAML a NEON zostávajú symbolické a nerozbaľujú sa do kópií dát.

V ponuke `Zobraziť` otvorte `Register nadpisov`. Panel zostáva vedľa Markdownu pri čítaní, úpravách aj zobrazení zdroja. Kliknutím na nadpis alebo klávesom `Enter` prejdete na jeho miesto v dokumente.

Na karte [zostavy .NET](https://textida.nks-hub.cz/wiki/dll) vyberte **C# (dekompilované)** na čítanie kódu. **Text** zobrazí pôvodné bajty ako znaky a **Hex** ako šestnástkové hodnoty. Všetky tri zobrazenia sú len na čítanie.

V [prehľade pluginov](https://textida.nks-hub.cz/wiki/plugins) nájdete všetkých deväť pribalených pluginov a ich príkazy. Podľa [návodu pre vývojárov](https://textida.nks-hub.cz/wiki/plugin-development) napíšete v C# počítadlo bajtov vo výbere a nainštalujete ho zo ZIPu. Pozrite si aj [časté otázky](https://textida.nks-hub.cz/wiki/faq).

### Meranie výkonu

Vygenerujte sadu testovacích súborov a spustite scenár:

```bash
dotnet run -c Release --project bench/NksHub.Textida.Bench -- corpus --corpus ./bench-data/corpus --results ./bench-data/results
dotnet run -c Release --project bench/NksHub.Textida.Bench -- a3 text-1GiB.log --corpus ./bench-data/corpus --results ./bench-data/results
```

Sada so súbormi s veľkosťou 10 GiB a 50 GiB zaberie asi 130 GB voľného miesta na disku. `bench/run-mac.sh` spustí veľkostný profil pre macOS.

## Vývoj

```bash
dotnet build NksHub.Textida.sln
dotnet test NksHub.Textida.sln --filter "Category!=Perf"
DOTNET_TieredCompilation=0 dotnet test tests/NksHub.Textida.App.Tests -c Release --filter "Category=Perf"
```

Testy označené `Perf` bežia v Release s vypnutou vrstvenou kompiláciou a vždy len jedno testovacie zostavenie naraz (p95 písania 33 ms). V PowerShelli nastavte `$env:DOTNET_TieredCompilation = "0"` a predponu s priradením z Bashu vynechajte. Testy `Large` pracujú s riedkym súborom s veľkosťou 4,5 GiB a trvajú asi minútu.

Distribúciu NativeAOT vytvorí jeden príkaz. Obsahuje editor, vstavané pluginy v `plugins/<name>/` a `textida-mcp` v `mcp/`, bez symbolov (`-p:PublishSymbols=true` súbory `.pdb` ponechá). Kontrola AOT overí rozloženie súborov a spustí každý program:

```bash
dotnet publish src/NksHub.Textida.App -c Release -r win-x64 -o ./dist
dotnet publish tools/NksHub.Textida.AotCheck -c Release -r win-x64 -o ./aotcheck
./aotcheck/NksHub.Textida.AotCheck --publish ./dist
```

Z tohto výstupu vzniká balík pre Windows v dvoch podobách.

- `Textida-<version>-win-x64.zip` je prenosná podoba (rozbaliť, spustiť `Textida.exe`). `Install.cmd` v ňom spustí `Setup.ps1`, skriptový inštalátor pre jedného používateľa bez volieb.
- `TextidaSetup-<version>-win-x64.exe` je inštalátor s voľbami: jeden súbor NativeAOT, ktorý nesie ZIP a natívne knižnice svojho okna. Vie päť jazykov (najprv jazyk Windows, dá sa prepnúť), ukáže licenciu MIT a opýta sa na priečinok inštalácie, odkaz v ponuke Štart, odkaz na ploche, položku „Otvoriť v Textide“ v menu Prieskumníka, typy súborov ponúkané v Otvoriť pomocou a na to, či má Textidu na konci spustiť. Nepotrebuje práva správcu a PSPadu sa nedotkne.

Inštalátor v predvolenom stave inštaluje do `%LOCALAPPDATA%\Programs\Textida` a nechá tam svoju kópiu ako odinštalátor (`TextidaSetup.exe --uninstall`, príkaz, ktorý spúšťa Aplikácie a funkcie). Odinštalátor odstráni súbory, odkazy, položku menu, priradenia a záznam v Aplikácie a funkcie. Nastavenia v `%APPDATA%\Textida` ponechá, ak nie je začiarknuté „Zmazať aj nastavenia“. Inštalátor spustený nad nainštalovanou Textidou ju aktualizuje, predchádzajúcu verziu uloží do `Textida.previous` a ponúkne voľby v aktuálnom stave. Pre skripty má tichý režim:

```bat
TextidaSetup.exe --silent --dir "D:\Apps\Textida" --no-menu --desktop --assoc .txt,.md --lang en
TextidaSetup.exe --uninstall --silent --delete-settings
TextidaSetup.exe --help
```

Návratový kód je 0 pri úspechu, 1 pri chybe (vypíše dôvod) a 2 pri chybnom príkazovom riadku. Zostavenie spustí kontrolu AOT nad výstupom publikácie, nad ZIPom aj nad inštalátorom a vypíše SHA-256 oboch súborov:

```bash
dotnet run tools/BuildWindowsPackage.cs -- --version <version> --output ./artifacts
```

Rovnaké prepínače sú v nastaveniach v časti Integrácia so systémom (dá sa vyhľadať): položka menu Prieskumníka, typy súborov, odkazy v ponuke Štart a na ploche a tlačidlo, ktoré otvorí stránku predvolených aplikácií vo Windows, kde sa volí predvolený program pre typ súboru. Prepínače čítajú register a zapisujú doň hneď; menu Nástroje má tie isté príkazy pre položku menu a priradenia. Všetko zapisuje program sám pod `HKCU\Software\Classes`.

Pri miestnom zostavení sa balík pre macOS (`Textida.app` ako ZIP a DMG, jeden pre každú architektúru, podpísaný ad hoc a bez notarizácie) vytvára na Macu, balíky pre Linux (`.deb` a `.tar.gz` s `install.sh` a `uninstall.sh`) na Linuxe:

```bash
dotnet run tools/BuildMacPackage.cs -- --version <version> --rid osx-arm64 --output ./artifacts
dotnet run tools/BuildLinuxPackage.cs -- --version <version> --output ./artifacts
dotnet run tools/BuildLinuxPackage.cs -- --version <version> --rid linux-arm64 --output ./artifacts
```

Push tagu `v*` spustí [`.github/workflows/release.yml`](.github/workflows/release.yml). Workflow zostaví balíky pre Windows, macOS a Linux, každý program raz spustí s `--smoke` a priloží ich spolu so `SHA256SUMS.txt` a podpísaným `feed.json` ku konceptu vydania. Každé zostavenie pre platformu navyše overí ukážkový plugin a skontroluje, že balíky neobsahujú súbory PSPadu. Koncept vznikne, len keď prejde kontrola čistého pôvodu kódu a všetkých päť zostavení pre platformy. Koncept zverejnite po kontrole inštalátora a jeho `feed.json` potom commitnite do vetvy `update-feed`. Podpísaný feed platí 90 dní. Keď dovtedy nevyjde nové vydanie, spustite ručne [`resign-feed.yml`](.github/workflows/resign-feed.yml) a vytvorený `feed.json` commitnite rovnako. Linux zostáva skúšobný; jeho automatické kontroly GUI bežia pod Xvfb.

Pred zverejnením overte skutočné balíky pre Windows x64, macOS arm64 a x64 a Linux x64 a arm64. Po vydaní skontrolujte verejné stiahnutie a podpísaný feed. [Automatická aktualizácia webov](.github/workflows/website.yml) skontroluje posledné verejné vydanie a kontrolné súčty, nastaví verziu na [webe Textidy](https://textida.nks-hub.cz/) a [stránke NKS Hub](https://nks-hub.cz/reference/repo-textida) a overí odkazy v oboch jazykoch. Návrhy a predbežné vydania preskočí. Pri zmene podporovaných platforiem upravte oba weby, README a popis repozitára. Snímky vytvárajte v spustenom editore s ukážkovými dokumentmi.

Textida hľadá aktualizácie niekoľko sekúnd po spustení a potom raz denne a tiež keď zvolíte Pomocník, Zistiť aktualizácie; nastavenie `updates.checkOnStart` na false automatické hľadanie vypne. Novšia verzia ukáže odznak v stavovom riadku. Hľadanie je jedna požiadavka GET na [podpísaný feed](https://raw.githubusercontent.com/nks-hub/textida/update-feed/feed.json), ktorý zahŕňa aj testovacie vydania. Každý balík musí sedieť s podpísaným SHA-256 a veľkosťou. Windows prepne priečinky inštalátorom po zatvorení Textidy; macOS a rozbalené inštalácie na Linuxe atomicky vymenia adresáre. Stará verzia zostane v `Textida.previous` na návrat späť. Inštalácie na Linuxe spravované cez apt sa aktualizujú cez apt.

Projekty a menné priestory majú predponu `NksHub.Textida`. Zoznam úloh pre všetky etapy je v [TODO.md](TODO.md) (po česky).

## Prispievanie

1. Urobte fork repozitára
2. Vytvorte vetvu (`git checkout -b feature/my-change`)
3. Commitnite zmeny (`git commit -m "feat: add my change"`)
4. Pushnite vetvu (`git push origin feature/my-change`)
5. Otvorte Pull Request

## Podpora

- 📧 **E-mail:** dev@nks-hub.cz
- 🐛 **Hlásenie chýb:** [GitHub Issues](https://github.com/nks-hub/textida/issues)
- ⭐ **Hviezdička:** ak Textidu používate, hviezdička na GitHube pomôže ďalším ľuďom ju nájsť.

## Licencia

Licencia MIT – podrobnosti v [LICENSE](LICENSE).

## História hviezdičiek

[![Graf histórie hviezdičiek](https://api.star-history.com/svg?repos=nks-hub/textida&type=Date)](https://www.star-history.com/?repos=nks-hub%2Ftextida&type=date)

---

<p align="center">Made with ❤️ by <a href="https://github.com/nks-hub">NKS Hub</a></p>
