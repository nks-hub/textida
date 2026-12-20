# Textida

[![Release build](https://github.com/nks-hub/textida/actions/workflows/release.yml/badge.svg)](https://github.com/nks-hub/textida/actions/workflows/release.yml)
[![Release](https://img.shields.io/github/v/release/nks-hub/textida)](https://textida.nks-hub.cz/en/wiki/download)
[![.NET](https://img.shields.io/badge/.NET-10.0-512BD4)](https://dotnet.microsoft.com/)
[![Platform](https://img.shields.io/badge/platform-Windows%2010%2B%20%7C%20macOS%2014%2B%20%7C%20Linux-lightgrey)](#voraussetzungen)
[![License](https://img.shields.io/badge/license-MIT-green)](LICENSE)

> Textida liest Dokumente unter Windows, macOS und Linux seitenweise und öffnet so auch Dateien, die größer als der verfügbare Arbeitsspeicher sind.

**Sprachen:** [English](README.md) · [Čeština](README.cs.md) · [Slovenčina](README.sk.md) · Deutsch

![Markdown-Quelltext und Vorschau in Textida](assets/screenshots/markdown-editor.png)

[Schmales Fenster](assets/screenshots/markdown-narrow.png) · [Suchergebnisse](assets/screenshots/search-results.png) · [Git-Änderungen](assets/screenshots/git-changes.png) · [Symbole](assets/screenshots/symbols.png)

*Windows-Entwicklungsversion · 803b1638*

[Produktseite](https://textida.nks-hub.cz/en/) · [Anleitungen](https://textida.nks-hub.cz/en/wiki/guides) · [Screenshots](https://textida.nks-hub.cz/en/wiki/screenshots) · [Textida bei NKS Hub](https://nks-hub.cz/en/reference/repo-textida)

Der Editor ist ein neues Programm nach dem Vorbild von PSPad. Er verwendet keinen Code, keine Daten und keine Ressourcen von PSPad.

## Funktionen

- 📄 **Seitenweise Dokumente** - liest nur die sichtbaren Bereiche von der Festplatte und hält Änderungen getrennt, mit Rückgängig und Speichern, das unveränderte Bytes erhält.
- 📌 **Tabs und Dateien** - Ein Klick auf eine Datei öffnet die Vorschau. Über das Tab-Menü können Sie den Tab anheften. Der Pfad in der Statusleiste führt zu weiteren Dateien im Ordner.
- 🔍 **Suche und Navigation** - Gruppieren Sie Treffer nach Datei oder Ordner. Wählen Sie einen Treffer, um die umgebenden Zeilen zu sehen und die Datei daneben zu öffnen. Im Projekt ausgeblendete Pfade bleiben beim Suchen und Ersetzen unberücksichtigt.
- 🔤 **Text und Hex** - Erkennung der Kodierung, Umwandlung in eine gewählte Kodierung, Textbearbeitung und eine Hex-Ansicht desselben Dokuments.
- 📝 **Markdown** - Geben Sie in einer leeren Markdown-Zeile `/` ein, um einen Block einzufügen. F2 öffnet im Lesemodus den Quelltext eines Blocks. Bei wenig Platz erscheint die Vorschau unter dem Text.
- 🎨 **Farbschemata** - zehn Editor-Schemata, Farbe, Fett und Kursiv je Tokenart, Import von TextMate- und VS-Code-Schemata.
- 🗂️ **Großes JSON** - eine formatierte Ansicht, die die Datei blockweise im Hintergrund liest und Werte direkt bearbeitet.
- 🌳 **Strukturierte Dokumente** - die Ansichten `Quelltext`, `Baum`, `Tabelle`, `Graph` und `Quelltext und Baum` für JSON, JSONC, XML, YAML und NEON. Knoten suchen, Pfade oder Quelltext kopieren, Werte bearbeiten und zu ihrer Stelle im Quelltext springen.
- 🧮 **CSV und TSV** - zwischen Quelltext und bearbeitbarer Tabelle desselben Dokuments wechseln.
- 🌿 **Git** - Ein schreibgeschützter Tab zeigt Änderungen im Index und im Arbeitsverzeichnis. Im Commit-Panel wählen Sie einzelne Änderungen aus.
- 🧩 **Mitgelieferte Werkzeuge** - eigene Plugin-Prozesse für Formatierung, Textstatistik, Hashes und Sprachwerkzeuge, dazu ein MCP-Server.
- 📦 **Desktop-Pakete** - Installer und portables ZIP für Windows, DMG und ZIP für macOS sowie Pakete für Linux. Veröffentlichte NativeAOT-Builds bringen ihre Laufzeit mit.

## Voraussetzungen

- Windows 10 22H2 oder neuer (x64) oder macOS 14 oder neuer (Apple Silicon und Intel)
- Linux als Vorschau: Debian 12 oder neuer oder Ubuntu 22.04 oder neuer, auf x64 oder ARM64
- .NET SDK 10.0.403 (festgelegt in `global.json`) zum Bauen aus dem Quellcode; heruntergeladene NativeAOT-Pakete brauchen keine installierte .NET-Laufzeit
- [ripgrep](https://github.com/BurntSushi/ripgrep) nur für den Benchmark, der die Suche vergleicht

## Installation

[Paket für Ihr System auswählen](https://textida.nks-hub.cz/en/wiki/download). Die Windows-Pakete sind nicht signiert. SmartScreen kann deshalb vor einem unbekannten Herausgeber warnen. Seit [Version 0.1.15](https://github.com/nks-hub/textida/releases/tag/v0.1.15) ist die macOS-App mit einer Developer ID signiert und von Apple notarisiert.

- **Windows:** `TextidaSetup-<version>-win-x64.exe` installiert für den aktuellen Benutzer ohne Administratorrechte; das ZIP ist die portable Version.
- **macOS:** `Textida-<version>-osx-arm64.dmg` (Apple Silicon) oder `-osx-x64.dmg` (Intel). Ziehen Sie Textida in den Ordner Programme.
- **Linux (Vorschau):** `textida_<version>_amd64.deb` für x64 oder `textida_<version>_arm64.deb` für ARM64. Das passende tar-Archiv `linux-x64` oder `linux-arm64` enthält `install.sh`, das nach `~/.local` installiert und OpenSSL 3 und ICU aus der Distribution braucht.

### Debian und Ubuntu (apt)

Die Release-Pakete stehen auch im apt-Repository von NKS Hub, sodass `apt upgrade` neue Versionen bringt. Das Repository enthält Pakete für x64 (`amd64`) und ARM64 (`arm64`):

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

Die Metadaten des Repositorys signiert `NKS Dev <dev@nks-hub.cz>`. `sudo apt remove textida` deinstalliert das Paket; die Einstellungen unter `~/.config` bleiben erhalten.

Aus dem Quellcode bauen:

```bash
git clone https://github.com/nks-hub/textida.git
cd textida
dotnet build
dotnet test --filter "Category!=Perf"
```

Die `Perf`-Tests messen Zeiten und brauchen die Release-Konfiguration, die unter [Entwicklung](#entwicklung) beschrieben ist.

## Verwendung

Starten Sie unter Windows `Textida.exe`, öffnen Sie unter macOS Textida aus dem Ordner Programme und starten Sie unter Linux `textida`. Eine Datei öffnen Sie über das Menü, indem Sie sie ins Fenster ziehen, oder mit ihrem Pfad auf der Befehlszeile. Markdown-Dokumente haben einen Lese-, Bearbeitungs- und Quelltextmodus.

Mit den Schaltflächen oberhalb des Dokuments wechseln Sie die Ansicht. Der Baum zeigt Schlüssel und Werte in einer Zeile, die Tabelle zeigt Datensätze seitenweise. Den Graphen können Sie verschieben und zoomen. Für CSV und TSV gibt es `Quelltext` und `Tabelle`. Alle Ansichten greifen auf dasselbe Dokument zu. Der Verlauf für `Rückgängig` bleibt beim Wechsel erhalten. In `Quelltext und Baum` wechseln Sie mit `F6` und `Umschalt+F6` zwischen Quelltext, Baum und weiteren offenen Panels. Verweise in YAML und NEON bleiben symbolisch und werden nicht zu Datenkopien aufgelöst.

Öffnen Sie in `Ansicht` das `Überschriftenverzeichnis`. Das Panel bleibt beim Lesen, Bearbeiten und Anzeigen des Markdown-Quelltexts neben dem Dokument. Klicken Sie auf eine Überschrift oder drücken Sie `Enter`, um zu ihrer Stelle im Dokument zu springen.

Öffnen Sie eine [.NET-DLL oder EXE](https://textida.nks-hub.cz/en/wiki/dll) und wählen Sie **C# (dekompiliert)**, um den Code zu lesen. **Text** zeigt die ursprünglichen Bytes als Zeichen an, **Hex** als Hexadezimalwerte. Alle drei Ansichten sind schreibgeschützt.

Die [Plugin-Übersicht](https://textida.nks-hub.cz/en/wiki/plugins) beschreibt die neun mitgelieferten Plugins und ihre Befehle. Die [Anleitung für Entwickler](https://textida.nks-hub.cz/en/wiki/plugin-development) zeigt, wie Sie in C# die Bytes einer Auswahl zählen und das Plugin als ZIP installieren. Weitere Antworten stehen in den [FAQ](https://textida.nks-hub.cz/en/wiki/faq).

### Benchmarks

Erzeugen Sie den Benchmark-Korpus und starten Sie ein Szenario:

```bash
dotnet run -c Release --project bench/NksHub.Textida.Bench -- corpus --corpus ./bench-data/corpus --results ./bench-data/results
dotnet run -c Release --project bench/NksHub.Textida.Bench -- a3 text-1GiB.log --corpus ./bench-data/corpus --results ./bench-data/results
```

Der Korpus mit den Dateien von 10 GiB und 50 GiB braucht etwa 130 GB freien Speicherplatz. `bench/run-mac.sh` startet das Größenprofil für macOS.

## Entwicklung

```bash
dotnet build NksHub.Textida.sln
dotnet test NksHub.Textida.sln --filter "Category!=Perf"
DOTNET_TieredCompilation=0 dotnet test tests/NksHub.Textida.App.Tests -c Release --filter "Category=Perf"
```

Mit `Perf` markierte Tests laufen in Release mit abgeschalteter mehrstufiger Kompilierung und immer nur eine Testassembly auf einmal (p95 beim Tippen 33 ms). In PowerShell setzen Sie `$env:DOTNET_TieredCompilation = "0"` und lassen das Bash-Präfix mit der Zuweisung weg. `Large`-Tests verwenden eine Sparse-Datei mit 4,5 GiB und dauern etwa eine Minute.

Eine NativeAOT-Distribution entsteht mit einem Befehl. Sie enthält den Editor, die eingebauten Plugins in `plugins/<name>/` und `textida-mcp` in `mcp/`, ohne Symbole (`-p:PublishSymbols=true` behält die `.pdb`-Dateien). Die AOT-Prüfung kontrolliert die Dateistruktur und startet jedes Programm:

```bash
dotnet publish src/NksHub.Textida.App -c Release -r win-x64 -o ./dist
dotnet publish tools/NksHub.Textida.AotCheck -c Release -r win-x64 -o ./aotcheck
./aotcheck/NksHub.Textida.AotCheck --publish ./dist
```

Aus dieser Ausgabe entsteht das Windows-Paket in zwei Formen.

- `Textida-<version>-win-x64.zip` ist die portable Form (entpacken, `Textida.exe` starten). `Install.cmd` darin startet `Setup.ps1`, einen Skript-Installer für einen Benutzer ohne Optionen.
- `TextidaSetup-<version>-win-x64.exe` ist der Installer mit Optionen: eine NativeAOT-Datei, die das ZIP und die nativen Bibliotheken ihres Fensters enthält. Er hat fünf Sprachen (zuerst die Sprache von Windows, umschaltbar), zeigt die MIT-Lizenz und fragt nach dem Installationsordner, einer Verknüpfung im Startmenü, einer Verknüpfung auf dem Desktop, dem Eintrag „Mit Textida öffnen“ im Explorer-Menü, den Dateitypen unter Öffnen mit und danach, ob Textida am Ende starten soll. Er braucht keine Administratorrechte und lässt PSPad unberührt.

Der Installer installiert standardmäßig nach `%LOCALAPPDATA%\Programs\Textida` und legt dort eine Kopie von sich als Deinstallationsprogramm ab (`TextidaSetup.exe --uninstall`, der Befehl hinter Apps & Features). Das Deinstallationsprogramm entfernt die Dateien, Verknüpfungen, den Menüeintrag, die Dateizuordnungen und den Eintrag in Apps & Features. Die Einstellungen in `%APPDATA%\Textida` bleiben, wenn „Einstellungen ebenfalls löschen“ nicht angehakt ist. Läuft der Installer über einer vorhandenen Installation, aktualisiert er sie, behält die vorige Version in `Textida.previous` und zeigt die Optionen im aktuellen Zustand. Für Skripte gibt es einen stillen Modus:

```bat
TextidaSetup.exe --silent --dir "D:\Apps\Textida" --no-menu --desktop --assoc .txt,.md --lang en
TextidaSetup.exe --uninstall --silent --delete-settings
TextidaSetup.exe --help
```

Der Exit-Code ist 0 bei Erfolg, 1 bei einem Fehler (der Grund wird ausgegeben) und 2 bei einer falschen Befehlszeile. Der Build führt die AOT-Prüfung über die Publish-Ausgabe, das ZIP und den Installer aus und gibt den SHA-256 beider Dateien aus:

```bash
dotnet run tools/BuildWindowsPackage.cs -- --version <version> --output ./artifacts
```

Dieselben Schalter stehen in den Einstellungen unter Systemintegration (durchsuchbar): der Eintrag im Explorer-Menü, die Dateitypen, die Verknüpfungen im Startmenü und auf dem Desktop und eine Schaltfläche, die die Seite für Standard-Apps von Windows öffnet, wo das Standardprogramm eines Dateityps gewählt wird. Die Schalter lesen die Registry und schreiben sofort hinein; das Menü Extras hat dieselben Befehle für den Menüeintrag und die Zuordnungen. Alles schreibt das Programm selbst unter `HKCU\Software\Classes`.

Beim lokalen Build wird das macOS-Paket (`Textida.app` als ZIP und DMG, eines pro Architektur, ad hoc signiert und nicht notarisiert) auf einem Mac erstellt, die Linux-Pakete (ein `.deb` und ein `.tar.gz` mit `install.sh` und `uninstall.sh`) unter Linux:

```bash
dotnet run tools/BuildMacPackage.cs -- --version <version> --rid osx-arm64 --output ./artifacts
dotnet run tools/BuildLinuxPackage.cs -- --version <version> --output ./artifacts
dotnet run tools/BuildLinuxPackage.cs -- --version <version> --rid linux-arm64 --output ./artifacts
```

Ein Push eines `v*`-Tags startet [`.github/workflows/release.yml`](.github/workflows/release.yml). Der Workflow baut die Pakete für Windows, macOS und Linux, startet jedes Programm einmal mit `--smoke` und hängt sie zusammen mit `SHA256SUMS.txt` und dem signierten `feed.json` an einen Release-Entwurf. Jeder Plattform-Build prüft außerdem das Beispiel-Plugin und kontrolliert, dass die Pakete keine Dateien von PSPad enthalten. Der Entwurf entsteht nur, wenn die Clean-Room-Prüfung und alle fünf Plattform-Builds bestehen. Veröffentlichen Sie den Entwurf nach der Prüfung des Installers und committen Sie dann sein `feed.json` in den Branch `update-feed`. Der signierte Feed gilt 90 Tage; erscheint bis dahin kein neues Release, starten Sie [`resign-feed.yml`](.github/workflows/resign-feed.yml) von Hand und committen Sie das erzeugte `feed.json` auf dieselbe Weise. Linux bleibt eine Vorschau; die automatischen GUI-Prüfungen laufen dort unter Xvfb.

Prüfen Sie vor der Veröffentlichung die Pakete für Windows x64, macOS arm64 und x64 sowie Linux x64 und arm64. Prüfen Sie danach den öffentlichen Download und den signierten Feed. Der [Website-Workflow](.github/workflows/website.yml) prüft die jüngste öffentliche Version und die Prüfsummen, aktualisiert die [Textida-Website](https://textida.nks-hub.cz/en/) und die [Projektseite bei NKS Hub](https://nks-hub.cz/en/reference/repo-textida) und prüft die Links in beiden Sprachen. Entwürfe und Vorabversionen überspringt er. Bei Änderungen der unterstützten Plattformen passen Sie beide Websites, die README und die Beschreibung des Repositorys an. Erstellen Sie Screenshots im laufenden Editor mit Beispieldokumenten.

Textida sucht einige Sekunden nach dem Start und danach einmal täglich nach Updates und auch, wenn Sie Hilfe, Nach Updates suchen wählen; `updates.checkOnStart` auf false schaltet die automatische Suche aus. Eine neuere Version zeigt ein Zeichen in der Statusleiste. Die Suche ist ein GET auf den [signierten Feed](https://raw.githubusercontent.com/nks-hub/textida/update-feed/feed.json), der auch Vorabversionen enthält. Jedes Paket muss zum signierten SHA-256 und zur Größe passen. Unter Windows tauscht der Installer die Ordner, nachdem Textida geschlossen ist; macOS und entpackte Linux-Installationen tauschen die Verzeichnisse atomar. Die alte Version bleibt für ein Zurücksetzen in `Textida.previous`. Linux-Installationen, die apt verwaltet, werden über apt aktualisiert.

Projekte und Namespaces tragen das Präfix `NksHub.Textida`. Die Aufgabenliste für alle Etappen steht in [TODO.md](TODO.md) (auf Tschechisch).

## Mitwirken

1. Forken Sie das Repository
2. Legen Sie einen Branch an (`git checkout -b feature/my-change`)
3. Committen Sie Ihre Änderungen (`git commit -m "feat: add my change"`)
4. Pushen Sie den Branch (`git push origin feature/my-change`)
5. Öffnen Sie einen Pull Request

## Support

- 📧 **E-Mail:** dev@nks-hub.cz
- 🐛 **Fehlermeldungen:** [GitHub Issues](https://github.com/nks-hub/textida/issues)
- ⭐ **Stern:** Wenn Sie Textida verwenden, hilft ein Stern auf GitHub anderen, das Projekt zu finden.

## Lizenz

MIT-Lizenz – Details in [LICENSE](LICENSE).

## Sternverlauf

[![Diagramm zum Sternverlauf](https://api.star-history.com/svg?repos=nks-hub/textida&type=Date)](https://www.star-history.com/?repos=nks-hub%2Ftextida&type=date)

---

<p align="center">Made with ❤️ by <a href="https://github.com/nks-hub">NKS Hub</a></p>
