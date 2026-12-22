# Textida

[![Release build](https://github.com/nks-hub/textida/actions/workflows/release.yml/badge.svg)](https://github.com/nks-hub/textida/actions/workflows/release.yml)
[![Release](https://img.shields.io/github/v/release/nks-hub/textida)](https://textida.nks-hub.cz/en/wiki/download)
[![.NET](https://img.shields.io/badge/.NET-10.0-512BD4)](https://dotnet.microsoft.com/)
[![Platform](https://img.shields.io/badge/platform-Windows%2010%2B%20%7C%20macOS%2014%2B%20%7C%20Linux-lightgrey)](#requirements)
[![License](https://img.shields.io/badge/license-MIT-green)](LICENSE)

> Textida opens files larger than RAM by reading them in pages on Windows, macOS and Linux.

**Languages:** English · [Čeština](README.cs.md) · [Slovenčina](README.sk.md) · [Deutsch](README.de.md)

![Markdown source and preview in Textida](assets/screenshots/markdown-editor.png)

[Narrow window](assets/screenshots/markdown-narrow.png) · [Search results](assets/screenshots/search-results.png) · [Git changes](assets/screenshots/git-changes.png) · [Symbols](assets/screenshots/symbols.png)

*Windows development build · 803b1638*

[Product website](https://textida.nks-hub.cz/en/) · [Guides](https://textida.nks-hub.cz/en/wiki/guides) · [Screenshots](https://textida.nks-hub.cz/en/wiki/screenshots) · [NKS Hub project page](https://nks-hub.cz/en/reference/repo-textida)

The editor is a new program inspired by PSPad; it does not use PSPad code, data or resources.

## Features

- 📄 **Paged documents** - reads visible ranges from disk and keeps edits separately, with undo and byte-preserving saves.
- 📌 **Tabs and files** - Preview a file with one click, pin a tab from its menu and use the path in the status bar to browse nearby files.
- 🔍 **Search and navigation** - Group matches by folder or file. Select a match to see the surrounding lines, then choose **Open beside**. Hidden project paths stay out of search and replace.
- 🔤 **Text and hex** - encoding detection, explicit encoding conversion, text editing and a hex view over the same document.
- ✍️ **Touch and pen** - finger scrolling, word selection, selection handles and pen drag selection in the normal and paged text editors.
- 📝 **Markdown** - Type `/` on a blank Markdown line to insert a block. In reading mode, press F2 on a block to edit its source. In narrow panes the preview moves below the text.
- 🎨 **Colour themes** - ten editor themes, per-token colour, bold and italic, import from TextMate and VS Code themes.
- 🗂️ **Large JSON** - a formatted view that reads the file in blocks in the background and edits values in place.
- 🌳 **Structured documents** - source, tree, table, graph and source beside the tree for JSON, JSONC, XML, YAML and NEON. Search nodes, copy paths or source, edit values and jump to their source.
- 🧮 **CSV and TSV** - switch between source and an editable table over the same document.
- 🌿 **Git** - Review staged and unstaged changes together in a read-only tab. Use the commit panel to stage individual changes.
- 🧩 **Bundled tools** - separate plugin processes for formatting, text statistics, hashes and language tools, plus an MCP server.
- 📦 **Desktop packages** - Windows installer and portable ZIP, macOS DMG and ZIP, and Linux packages. Published NativeAOT builds include their runtime.

## Requirements

- Windows 10 22H2 or newer (x64), or macOS 14 or newer (Apple silicon and Intel)
- Linux preview: Debian 12 or newer, or Ubuntu 22.04 or newer, on x64 or ARM64
- .NET SDK 10.0.403 (pinned in `global.json`) to build from source; downloaded NativeAOT packages do not require an installed .NET runtime
- [ripgrep](https://github.com/BurntSushi/ripgrep) only for the search comparison benchmark

## Installation

[Choose a package for your system](https://textida.nks-hub.cz/en/wiki/download). Windows packages are unsigned, so SmartScreen may warn about an unknown publisher. From [0.1.15](https://github.com/nks-hub/textida/releases/tag/v0.1.15) onward, the macOS app is signed with Developer ID and notarized by Apple.

- **Windows:** `TextidaSetup-<version>-win-x64.exe` installs for the current user without administrator rights; the ZIP is the portable version.
- **macOS:** `Textida-<version>-osx-arm64.dmg` (Apple silicon) or `-osx-x64.dmg` (Intel). Drag Textida to Applications.
- **Linux (preview):** `textida_<version>_amd64.deb` for x64 or `textida_<version>_arm64.deb` for ARM64. The matching `linux-x64` or `linux-arm64` tar archive includes `install.sh`, which installs into `~/.local` and needs OpenSSL 3 and ICU from the distribution.

### Debian and Ubuntu (apt)

Release packages are also published in the NKS Hub apt repository, so `apt upgrade` brings new versions. The repository supports x64 (`amd64`) and ARM64 (`arm64`):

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

The repository metadata is signed by `NKS Dev <dev@nks-hub.cz>`. `sudo apt remove textida` uninstalls it; the settings under `~/.config` stay.

Build from source:

```bash
git clone https://github.com/nks-hub/textida.git
cd textida
dotnet build
dotnet test --filter "Category!=Perf"
```

The `Perf` tests measure time and need the Release setup described under [Development](#development).

## Usage

Run `Textida.exe` on Windows, open Textida from Applications on macOS, or run `textida` on Linux. Open a file through the menu, drag it into the window, or pass its path on the command line. Markdown documents have reading, editing and source modes.

Use the buttons above a structured document to choose its view. The tree shows keys and values on one line; the table pages through rows and columns; the graph supports panning and zooming. Switching views keeps the same document and undo history. In source and tree mode, F6 and Shift+F6 move between the source, tree and other open panels. YAML and NEON references remain symbolic rather than expanding into duplicate data.

Open the Markdown headings panel from View to keep its outline beside reading, editing and source modes. Click a heading or press Enter to jump to it.

Open a [.NET DLL or EXE](https://textida.nks-hub.cz/en/wiki/dll) and select **C# (decompiled)** to read the code. **Text** shows the original file bytes as characters and **Hex** shows them in hexadecimal. All three views are read-only.

The [plugin guide](https://textida.nks-hub.cz/en/wiki/plugins) lists the nine bundled plugins and their commands. [Write a plugin in C#](https://textida.nks-hub.cz/en/wiki/plugin-development) walks through a byte counter, from the manifest to installing the ZIP. See the [FAQ](https://textida.nks-hub.cz/en/wiki/faq) for package and editor questions.

### Benchmarks

Generate the benchmark corpus and run a scenario:

```bash
dotnet run -c Release --project bench/NksHub.Textida.Bench -- corpus --corpus ./bench-data/corpus --results ./bench-data/results
dotnet run -c Release --project bench/NksHub.Textida.Bench -- a3 text-1GiB.log --corpus ./bench-data/corpus --results ./bench-data/results
```

The corpus with the 10 GiB and 50 GiB files needs about 130 GB of free disk space. `bench/run-mac.sh` runs the macOS size profile.

### Share a tab with an assistant

Turn on **MCP Server** under **Tools → Agents and AI**. Configure your assistant to run `mcp/textida-mcp` (`mcp\textida-mcp.exe` on Windows) from the Textida installation folder; on macOS it is `Textida.app/Contents/Resources/mcp/textida-mcp`. In the command palette, choose **Share This Tab with MCP**. The assistant can search unsaved text and propose edits. You review the changes and choose which ones to apply. Run the same command again to stop sharing.

To share only an excerpt, select the text and choose **Share Selection with MCP**. This creates a read-only copy. Close its tab to stop sharing it.

## Development

```bash
dotnet build NksHub.Textida.sln
dotnet test NksHub.Textida.sln --filter "Category!=Perf"
DOTNET_TieredCompilation=0 dotnet test tests/NksHub.Textida.App.Tests -c Release --filter "Category=Perf"
```

Tests marked `Perf` use Release with tiered compilation disabled and run one test assembly at a time (typing p95 33 ms). In PowerShell, set `$env:DOTNET_TieredCompilation = "0"` and omit the Bash assignment prefix. `Large` tests use a sparse 4.5 GiB file and take about a minute.

A NativeAOT distribution comes from one command; it holds the editor, the built-in plugins in `plugins/<name>/` and `textida-mcp` in `mcp/`, without symbols (`-p:PublishSymbols=true` keeps the `.pdb` files). The AOT check verifies the layout and starts every program:

```bash
dotnet publish src/NksHub.Textida.App -c Release -r win-x64 -o ./dist
dotnet publish tools/NksHub.Textida.AotCheck -c Release -r win-x64 -o ./aotcheck
./aotcheck/NksHub.Textida.AotCheck --publish ./dist
```

The Windows package is built from that output in two forms.

- `Textida-<version>-win-x64.zip` is the portable form (unpack, start `Textida.exe`). `Install.cmd` in it runs `Setup.ps1`, a per-user script installer without options.
- `TextidaSetup-<version>-win-x64.exe` is the installer with options: one NativeAOT file that carries the ZIP and the native libraries of its window. It has five languages (the language of Windows first, switchable), shows the MIT licence, and asks for the install folder, a Start menu shortcut, a desktop shortcut, the Explorer menu entry "Open with Textida", the file types offered under Open with, and whether to start Textida when it is done. It needs no administrator rights and does not touch PSPad.

The setup installs to `%LOCALAPPDATA%\Programs\Textida` by default and keeps a copy of itself there as the uninstaller (`TextidaSetup.exe --uninstall`, the command behind Apps & features). The uninstaller removes the files, shortcuts, menu entry, associations and the Apps & features entry, and keeps the settings in `%APPDATA%\Textida` unless "Delete my settings as well" is ticked. Running the setup over an installed Textida updates it, keeps the previous version in `Textida.previous` and starts with the options as they are now. For scripts there is a silent mode:

```bat
TextidaSetup.exe --silent --dir "D:\Apps\Textida" --no-menu --desktop --assoc .txt,.md --lang en
TextidaSetup.exe --uninstall --silent --delete-settings
TextidaSetup.exe --help
```

The exit code is 0 when it worked, 1 when it failed (the reason is printed) and 2 for a wrong command line. The build runs the AOT check on the publish output, on the ZIP and on the setup, and prints the SHA-256 of both files:

```bash
dotnet run tools/BuildWindowsPackage.cs -- --version <version> --output ./artifacts
```

The same switches are in the settings under System integration (searchable): the Explorer menu entry, the file types, the Start menu and desktop shortcuts, and a button that opens the default apps page of Windows, where the default program of a file type is chosen. They read the registry and write it at once; the Tools menu has the same commands for the menu entry and the associations. All of it is written by the program itself under `HKCU\Software\Classes`.

For a local build, the macOS package (`Textida.app` as a ZIP and a DMG, one per architecture, signed ad hoc and not notarized) is built on a Mac, and the Linux packages (a `.deb` and a `.tar.gz` with `install.sh` and `uninstall.sh`) on Linux:

```bash
dotnet run tools/BuildMacPackage.cs -- --version <version> --rid osx-arm64 --output ./artifacts
dotnet run tools/BuildLinuxPackage.cs -- --version <version> --output ./artifacts
dotnet run tools/BuildLinuxPackage.cs -- --version <version> --rid linux-arm64 --output ./artifacts
```

Pushing a `v*` tag runs [`.github/workflows/release.yml`](.github/workflows/release.yml). It builds the Windows, macOS and Linux packages, starts each program once with `--smoke`, and attaches them with `SHA256SUMS.txt` and the signed `feed.json` to a draft release. Each platform build also validates the sample plugin and checks that the packages hold no PSPad files. The draft is created only when the clean-room check and all five platform builds pass. Publish the draft after checking the installer, then commit its `feed.json` to the `update-feed` branch. The signed feed is valid for 90 days; when no release comes within that time, run [`resign-feed.yml`](.github/workflows/resign-feed.yml) by hand and commit the `feed.json` it produces the same way. Linux remains a preview; its automated GUI checks run under Xvfb.

Before a release, check the actual packages for Windows x64, macOS arm64 and x64, and Linux x64 and arm64. After publication, check public downloads and the signed feed. The [website workflow](.github/workflows/website.yml) checks the latest public release and its checksums, updates the [Textida website](https://textida.nks-hub.cz/en/) and [NKS Hub project page](https://nks-hub.cz/en/reference/repo-textida), then verifies both languages. It skips drafts and prereleases. When platform support changes, update the sites, this README and the repository description. Take screenshots in the running editor with sample documents.

In release 0.1.8, automated Windows checks passed for mouse and keyboard input and for OS-injected touch and pen gestures in both text editors. The macOS and Linux packages of 0.1.8 passed automated command-line smoke checks. These results describe those packages. Physical touchscreens, pens and touch or pen input over RDP, including phone clients, remain unverified.

Textida checks the feed a few seconds after start and then once a day, and when you choose Help, Check for Updates; `updates.checkOnStart` set to false turns the automatic check off. A newer version shows a badge in the status bar. The check is one GET of the [signed feed](https://raw.githubusercontent.com/nks-hub/textida/update-feed/feed.json), which also covers preview releases. Each package must match the signed SHA-256 and size. Windows uses the installer to switch folders after Textida closes; macOS and unpacked Linux installations use an atomic directory exchange. The old version stays in `Textida.previous` for rollback. Linux installations managed by apt update through apt.

Projects and namespaces use the `NksHub.Textida` prefix. The task list for all stages is in [TODO.md](TODO.md) (Czech).

## Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/my-change`)
3. Commit your changes (`git commit -m "feat: add my change"`)
4. Push to the branch (`git push origin feature/my-change`)
5. Open a Pull Request

## Support

- 📧 **Email:** dev@nks-hub.cz
- 🐛 **Bug reports:** [GitHub Issues](https://github.com/nks-hub/textida/issues)
- ⭐ **Stars:** if you use Textida, a star on GitHub helps other people find it.

## License

MIT License — see [LICENSE](LICENSE) for details.

## Star history

[![Star History Chart](https://api.star-history.com/svg?repos=nks-hub/textida&type=Date)](https://www.star-history.com/?repos=nks-hub%2Ftextida&type=date)

---

<p align="center">Made with ❤️ by <a href="https://github.com/nks-hub">NKS Hub</a></p>
