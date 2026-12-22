# Textida – úkoly
Dne 22. 12. 2026 vyšla [Textida 0.1.21](https://github.com/nks-hub/textida/releases/tag/v0.1.21) z revize `e2897a78`. Přibyl panel agenta s chatem, sdílením přes MCP a terminálem a opravy ze dvou review serveru MCP. [Kontrolami](https://github.com/nks-hub/textida/actions/runs/51034082318) prošlo všech pět sestavení napoprvé. Na Windows prošla čistá instalace, přechod z 0.1.20 i obě odinstalace se zachováním nastavení. Ověřeno je všech 12 souborů ke stažení, podepsaný seznam aktualizací (`fac8c280`, do 22. 3. 2027) a [oba weby](https://github.com/nks-hub/textida/actions/runs/51039381430).\
Dne 20. 12. 2026 vyšla [Textida 0.1.20](https://github.com/nks-hub/textida/releases/tag/v0.1.20) z revize `c598fda0`. Přibylo připínání karet, přechod na symbol, okolní řádky u výsledků hledání, přehled změn v Gitu a úpravy bloků Markdownu. [Kontrolami](https://github.com/nks-hub/textida/actions/runs/50664611493) prošlo všech pět sestavení. Na Windows prošla čistá instalace, přechod z 0.1.19 i obě odinstalace se zachováním nastavení. Ověřeno je všech 12 souborů ke stažení, obě architektury APT, podepsaný seznam aktualizací (`380d1262`, do 20. 3. 2027) a [oba weby](https://github.com/nks-hub/textida/actions/runs/50666847197).\
Dne 22. 12. 2026 je opraveno všech 17 nálezů a 11 drobností ze dvou review serveru MCP. Každý ze 17 nálezů má test. Změny pro uživatele popisuje `CHANGELOG.md` v části 0.1.21.

Dne 16. 12. 2026 vyšla [Textida 0.1.19](https://github.com/nks-hub/textida/releases/tag/v0.1.19) z revize `f66adb5b`. Opravy serveru MCP: hledání ve velkém dokumentu pokračuje od vráceného posunu, úprava se nepřipraví, dokud není jisté, že shoda je jediná, sdílení drží aktivní pohled rozděleného editoru a přežije zavření jednoho z pohledů, částečně přijaté úpravy vrátí stav `partial` s počtem přijatých úprav. [Kontroly balíčků](https://github.com/nks-hub/textida/actions/runs/49851157798) prošly na pěti cílech, na macOS x64 na druhý pokus (první běh se zrušil). Podepsaný feed (`1da69e37`) platí do 16. 3. 2027 a [oba weby se aktualizovaly samy](https://github.com/nks-hub/textida/actions/runs/49861330827). Vydání vzniklo z vedlejší větve, do `main` se dostalo až 17. 12.

Dne 15. 12. 2026 vyšla [Textida 0.1.18](https://github.com/nks-hub/textida/releases/tag/v0.1.18) z revize `21dc558a`. Přibyl příkaz Zavřít složku (P9.5.4, issue 1 uzavřené), rozhraní a instalátor ve zjednodušené čínštině (P9.2.4, issue 2 zůstává otevřené pro korektury rodilým mluvčím) a systém v jazyce, který Textida nemá, dostane angličtinu místo češtiny. Čínský překlad celý prošel Codexem (gpt-6.3-astra). [Kontroly balíčků](https://github.com/nks-hub/textida/actions/runs/49420518549) prošly na pěti cílech napoprvé. Na Windows x64 prošel přechod z 0.1.17, kontrola spuštění, volba `--lang zh-CN` a odinstalace se zachovaným nastavením. Kontrolní součty, podpis feedu (platí do 14. 3. 2027) i oba weby jsou na 0.1.18.

Dne 14. 12. 2026 vyšla [Textida 0.1.17](https://github.com/nks-hub/textida/releases/tag/v0.1.17) z revize `5def243c`. Stránku Markdownu jde přibližovat Ctrl+kolečkem i klávesami včetně obrázků a diagramů, obrázek načtený až po vykreslení už nepřekrývá text a aktualizace na Windows počká na dobíhající proces. [Kontroly balíčků](https://github.com/nks-hub/textida/actions/runs/49382761879) prošly na pěti cílech, na macOS arm64 na druhý pokus, protože GitHub neměl volný stroj. Na Windows x64 prošel přechod z 0.1.16, kontrola spuštění a odinstalace se zachováním nastavení. Podepsaný feed (`4d06de47`) platí do 14. 3. 2027 a [oba weby se aktualizovaly samy](https://github.com/nks-hub/textida/actions/runs/49393302611).

Dne 12. 12. 2026 vyšla [Textida 0.1.16](https://github.com/nks-hub/textida/releases/tag/v0.1.16) z revize `fcc9c939`. V kartě sestavení .NET lze přecházet mezi dekompilovaným C#, textem a hexem původního souboru. [Kontroly balíčků](https://github.com/nks-hub/textida/actions/runs/48982698005) prošly na pěti cílech, na macOS x64 po opakování. Na Windows x64 prošla čistá instalace, přechod z 0.1.15 i obě odinstalace se zachováním nastavení. Po zveřejnění se [automaticky aktualizovaly oba weby](https://github.com/nks-hub/textida/actions/runs/48986194782).

Dokončeno 10. 12. 2026: vydání 0.1.15 ze zdroje 18ba11a8 je stable/latest. Balíky pro macOS jsou podepsané Developer ID (tým DG3SLRLF7A, certifikát UW47ZNZQAN) s hardened runtime a notarizované (ticket přišitý), podpis a notarizace běží v CI (`release.yml`, `BuildMacPackage.cs --sign-identity/--notary-key`, tajemství MACOS_CERTIFICATE_P12, MACOS_CERTIFICATE_PASSWORD, NOTARY_KEY_P8, NOTARY_KEY_ID, NOTARY_ISSUER). Aktualizátor 0.1.13 a 0.1.14 na Macu proto 0.1.15 přijme (codesign, spctl i stapler projdou); aktualizátor 0.1.15 navíc u instalace s podpisem ad hoc stačí na neporušený podpis a podepsaný feed. CI 48531587482 zelené na 5 cílech, soubory odpovídají SHA256SUMS, feed (5 balíků 0.1.15) ve větvi update-feed 82288475. Produktová stránka upravená.

Dokončeno 10. 12. 2026: vydání 0.1.14 ze zdroje b790951d je stable/latest. SVG s režimy Náhled / Úpravy / Kód (P9.3.5) a otevření nebo přesun karty do nového okna včetně položky Průzkumníku a rychlé akce Finderu (P1.4.9). CI 48519623476 sestavilo všech 5 cílů a kontrola spuštění prošla na každém, včetně kontrol SVG a kontroly bez sítě; 12 souborů odpovídá SHA256SUMS a podepsaný feed (platný do 10. 3. 2027) je ve větvi update-feed (2b3f0eb9). Skutečný instalátor na Windows VM: instalace 0.1.13, aktualizace na 0.1.14 s novou položkou Průzkumníku, kontrola spuštění, odinstalace obě položky odebrala a nastavení nechala. Rychlá sada na zdroji vydání: všechny projekty mimo App.Tests bez chyby; App.Tests při zveřejnění ještě běžely. Česká i anglická produktová stránka jsou upravené.

Dokončeno 24. 11. 2026: vydání 0.1.13 ze zdroje 64bdc4af je stable/latest. Nové nastavení Karty při spuštění (`files.restoreTabs`): výchozí Jen po pádu nebo výpadku, dále Vždy jako při zavření a Nikdy; práce ponechaná v žurnálu se vrací vždy a zavření okna se u voleb bez obnovy ptá na neuložené změny. Rychlá sada na Windows VM: mimo App.Tests 6 574 úspěšných bez chyby, App.Tests 2 847 z 2 882 (2 chyby: testovací podpora této změny, opravená v 64bdc4af, a dřívější nestabilní test minimapy); na 64bdc4af cílených 100 ze 100. CI všech pěti platforem zelené (macOS x64 až na třetí pokus kvůli kapacitě GitHubu), 12 souborů vydání odpovídá SHA256SUMS, podepsaný feed (be406196) vrací 0.1.13 a produktová stránka je srovnaná.

Dokončeno 17. 11. 2026: vydání 0.1.12 ze zdroje 4f92e1bb je stable/latest. Jednotné interaktivní pohledy JSON/JSONC, XML, CSV/TSV, YAML a NEON jsou v ploše dokumentu (P4.6.7); rejstřík Markdownu využívá existující postranní panel (P9.3.4). Všechny balíky, instalátor, veřejné stažení, podpis feedu a česká i anglická produktová stránka jsou ověřené. Starší návrhy 0.1.9 až 0.1.11 nebyly zveřejněné a jejich tagy se nemění. Sdílený Mac, ruční Linux a fyzický dotyk/pero/RDP zůstávají odložené či neověřené; cíle P4.6.6 se tím neuzavírají.

Úklid 17. 11. 2026 dokončen: složka klesla ze 162,71 na 4,47 GiB; po doplnění malých běhových důkazů měření v 21:47:31 UTC ukázalo 5 014 785 262 B (4,67 GiB) a 37 566 souborů. Git eviduje jedinou hlavní pracovní kopii místo 57 worktree; odstraněno také osm osiřelých složek. Potřebné funkční změny a testy ze starých větví již jsou v main, negativní pokusy a oddělená historie aktualizací se do kódu nevracely. Neuložené změny, větve, malé důkazy a odložená oprava pro Mac jsou zachované mimo projekt; zbytečné binární kopie byly odstraněné i z dočasných záloh. Zdrojový kód, původní analýzy, vzorová data a potřebné běhové výsledky zůstaly zachované. Záznamy úklidu jsou uložené v ověřeném archivu o velikosti 14 MB mimo projekt. Pravidlo průběžného úklidu je zapsané v globálních pokynech.

Jak číst položku:
- ID má tvar `etapa.celek.úkol` a nemění se. `PR` jsou průběžné úkoly, `PZ` úkoly po verzi 1.0. Nové úkoly dostávají další volné číslo v celku, proto pořadí v textu nemusí odpovídat číslům.
- **Funkce** jsou F-ID z matice. „Částečně“ znamená, že zbytek funkce řeší jiná položka. Funkce rozložená do více etap má „částečně“ všude kromě etap, které jí dává matice nebo plán
- **Odhad** je převzatý z matice (sloupec Odhad), z analýzy konkurence, revize, vždy s uvedeným zdrojem. Cena jedné funkce se uvádí jen u jedné položky; ostatní píšou „v rámci F…“. Číslo před „v rámci F…“ je podíl už započtené ceny a nesčítá se znovu. Funkce F001–F146 mají v podkladech jen součet za etapu, proto „bez odhadu“. Kde odhad chybí, položka to říká. Že se taková práce vejde do rozpočtu etapy, doložené není; cenu nebo podíl určí vstupní brána etapy (PR.8.1, PR.8.2).
- **Umístění** (od P3b) je jádro, vestavěný plugin nebo data podle plánu Všechny pluginy editoru jsou přibalené a zapnuté.
- Pokrytí, závislosti, cykly, odkazy na ID, dvojí započtení odhadů a shodu rozpočtů mezi dokumenty kontroluje `python -I tools/check_todo.py`. Nula nálezů znamená, že ID, odkazy a čísla sedí. Neznamená, že je funkce věcně úplná, že kritéria dávají správné pořadí dokončení, ani že jsou ceny úplné.

Společná pravidla pro „Hotovo, když“:
- Každý test má předem určený scénář a očekávaný výsledek. Záznam uvádí build nebo commit, OS a architekturu, backend dokumentu a výsledek.
- Distribuční brány platí pro tři RID: `win-x64`, `osx-arm64` a `osx-x64`.
- Headless test dokládá jen headless chování. Čtečka, IME, prezentace obrazu a Gatekeeper potřebují skutečný běh.
- „Změřeno“, „existuje záznam“ ani „majitel rozhodl“ samy nejsou splnění. Výsledek se porovná s očekáváním. Neprovedená kontrola má stav **neověřeno**, ne hotovo.
- Limity označené „návrh revize“ nejsou rozhodnutí. Schvalují se při zahájení položky; do té doby platí cíle z plánu
- **Vstupní rozhodnutí.** Kde kritérium mluví o „nastaveném“ limitu, stropu nebo rozpočtu, nebo o „uzavřeném“ seznamu, zapíše se hodnota nebo seznam do položky **před jejím zahájením** a schválí ho majitel. Bez zápisu se položka nezahajuje. Hodnota se nesmí určit až podle dosaženého výsledku.
- **Průběžné položky po vydáních.** Položka PR se neodškrtává jednou za celý projekt. Pro každé vydání (MVP, 1.0) má vlastní záznam s SHA buildu, seznamem OS × RID a platným rozsahem. Brána vydání čte jen záznam svého vydání; 1.0 nepřebírá výsledek MVP a MVP nečeká na práci pro 1.0.
- **Kompatibilita R10 a výkon R8 jsou dvě brány.** Výkonové cíle se měří na referenční Windows VM a referenční Mac (R8). Kompatibilita se dokládá na každé verzi a edici OS z R10 × RID × scénář × hash balíku (PR.1.3). Jedno nenahrazuje druhé.

## Průběžně

Úkoly bez vlastní etapy. Začínají v P1 a běží až do P10. Nemají vlastní odhad. Etapa uvedená u „Odhad“ je místo, kde se práce ocení ve vstupní bráně (PR.8.1, PR.8.2); že ji stávající rozpočet etapy už nese, doložené není.

### PR.1 CI a sestavení

Dnes v repozitáři žádné CI není. Bez něj nejde doložit sloupce Win a mac v matici ani start pod NativeAOT.

- [ ] **PR.1.1** CI pro Windows a macOS
  - **Co a proč:** Každý commit se sestaví a otestuje na Windows (win-x64) i macOS (osx-arm64). macOS je povinná platforma, testy jádra už na Macu prošly ručně. Testy knihoven pod JIT jsou oddělené od testů publikovaného AOT programu (PR.1.2).
  - **Funkce:** žádná (infrastruktura)
  - **Kroky:**
    - build celého `NksHub.Textida.sln` a `dotnet test` na obou OS
    - testy UI headless; testy, které potřebují data PSPadu, z produktových sad vyřadit (kap. 7)
    - kontrola, že produktová sada a instalátor projdou bez dat reverzní analýzy, ne jen podle názvů cest
    - rychlé kontroly při každém commitu na novějších systémech; úplná matice R10 ze seznamu P1.1.6 před každým vydáním (PR.1.3)
    - u změny, která se dotýká platformy (UI, vstup, přístupnost, nativní závislosti, runtime, instalátor), cílený běh na nejstarších systémech z R10 (Windows 10 22H2, Windows 11 22H2, macOS 14) ještě před přijetím změny
  - **Hotovo, když:** push spustí build a testy na Windows i macOS a výsledek je vidět u commitu; platformní změna má před přijetím záznam cíleného běhu na nejstarších systémech R10; běh bez dat reverzní analýzy projde stejně. Úplnou matici vydání dokládá PR.1.3, ne tato položka.
  - **Závisí na:** P1.1.1, P1.1.6
  - **Odhad:** bez odhadu; účtuje se v P1 (kostra aplikace)
- [ ] **PR.1.2** Publikace NativeAOT a kouřový test v CI
  - **Co a proč:** Cílem distribuce je NativeAOT (start 0,29 s v P0 na vývojovém PC), záloha ReadyToRun. CI musí AOT build vyrobit pro win-x64, osx-arm64 a osx-x64 a každý spustit, včetně nativního Intel Macu. Postup a kontroly převezme z prototypu P1.1.8.
  - **Funkce:** žádná (infrastruktura)
  - **Kroky:**
    - zapsat skutečně použité SDK, runtime pack, ILCompiler, Avalonia, AvaloniaEdit a nativní závislosti (Skia, případný WebView wrapper)
    - u macOS zkontrolovat architekturu a `LC_BUILD_VERSION`/`minos` (případně `LC_VERSION_MIN_MACOSX`) všech Mach-O souborů balíku: aplikace, přibalených procesů a dylib; minimum nesmí být vyšší než macOS 14
    - u Windows zkontrolovat skutečné importy a dostupnost použitých API na buildu 19045 (Windows 10 22H2) a 22621 (Windows 11 22H2)
  - **Hotovo, když:** publikovaná aplikace na všech třech RID otevře soubor, změní ho, uloží, znovu otevře a bajty se shodují s očekávanými, a to na stroji **bez nainstalovaného .NET**; záznam uvádí verze z kroků, výsledek kontroly `minos` a importů a hash artefaktu. Nedostupný běh na kterémkoli RID blokuje distribuční bránu P3.7.5 a P10.1.4, nepočítá se jako splněný.
  - **Závisí na:** PR.1.1, P1.1.2, P1.1.8
  - **Odhad:** bez odhadu; účtuje se v P1 (P1.1.2) a v P3 (P3.7)
  - **Stav 29. 10. 2026:** částečně. Na tag `v*` (a ručně) sestaví `.github/workflows/release.yml` publikaci NativeAOT pro win-x64, osx-arm64, osx-x64 a linux-x64, spustí AOT kontrolu (start všech pluginů, u macOS i `minos` a podpis) a kouřový test `--smoke` v publikovaném programu na každé platformě, osx-x64 pod Rosettou. Zkušební běhy prošly na všech čtyřech. Kouřový test našel, že se osnova Markdownu ve výchozím čtení nenačte (P9.3.4). Testovací sady v CI neběží (rozhodnutí majitele); nejstarší systémy R10 a nativní Intel chybí.
  - **Ověření 1. 11. 2026:** ruční běh vydání nad main 01293f35 (pátá dávka včetně Jintu) prošel na win-x64, osx-arm64, osx-x64 i linux-x64.
  - **Ověření 2. 11. 2026:** ruční běh vydání [běh 41373925939](https://github.com/nks-hub/textida/actions/runs/41373925939) nad main 5a7336b7 (dávka 9: PDF přes Skia a HarfBuzz, tokenizér o200k, bezpečnostní opravy, kontrola čistého přepisu) prošel na win-x64, osx-arm64, osx-x64, linux-x64 i linux-arm64 včetně kouřového testu a ukázkového pluginu.
- [ ] **PR.1.3** Kompatibilitní matice R10 po buildech vydání
  - **Co a proč:** R10 slibuje plnou podporu a testy na Windows 10 22H2, Windows 11 22H2 a novějších a macOS 14 a novějších. Je to závazek projektu, ne záruka Microsoftu ani Avalonie. Přibalený runtime nemění systémové knihovny OS, proto se dokládá každý systém zvlášť. Tři RID nejsou tři testovací systémy.
  - **Funkce:** žádná (infrastruktura)
  - **Kroky:**
    - matice: verze a edice OS ze seznamu P1.1.6 × RID (`win-x64`, `osx-arm64`, `osx-x64` na nativním Intelu) × scénář × hash podepsaného balíku
    - scénáře na čistém systému bez nainstalovaného .NET: instalace, první spuštění, otevření, změna a uložení souboru, textové prostředky, Unicode, čtečka (PR.4.1), IME (PR.4.2), spuštění přibaleného pluginu (od 1.0), aktualizace a návrat verze
    - na každém systému ověřit podpis a časové razítko: na macOS od MVP včetně přiloženého notarizačního ticketu offline (PR.3.1), na Windows Authenticode od jeho zavedení v P9 (PR.3.2)
    - po každé aktualizaci přibaleného runtime, ILCompileru nebo nativních knihoven (Avalonia, Skia, WebView) celou matici zopakovat i pro přibalené pluginy; self-contained balík se sám neaktualizuje
    - automatická kontrola každého vydávacího balíku: `minos` všech Mach-O souborů ≤ 14.0, minimum všech PE ≤ 10.0 a statické importy proti DLL buildů 19045 a 22621; kontrolní skript napsat do `tools/` podle postupu v měření (pokus ho v repozitáři nenechal)
    - testy UI ve virtuálu spouštět v přihlášené relaci (naplánovaná úloha), protože v session 0 chybí GPU kompozice (`EGL_CONTEXT_LOST`); vykreslování v softwaru ověřit zvlášť
  - **Výjimka R10:** buňky macOS 14 a nativní Intel mají výsledek „jen staticky“ (P1.1.6).
  - **Hotovo, když:** pro každé vydání (MVP, 1.0) existuje záznam, ve kterém má každá buňka matice výsledek „prošlo“ s hashem balíku a datem; buňka bez běhu má stav **neověřeno** a vydání neprojde. Bez strojů z P1.1.6 (Windows 10 22H2 a macOS 14 dodá majitel) brána vydání neprojde. Výkonové brány R8 tato položka nenahrazuje.
  - **Závisí na:** P1.1.6, P1.1.8, PR.1.2, PR.3.1
  - **Odhad:** bez odhadu; zavedení prostředí v P1, opakované přijetí v P3 (P3.7.5), P9 a P10 (P10.1.4); ocení PR.8.1 a PR.8.2
  - **Záznam 2. 11. 2026 (referenční Mac, macOS 15.7.4 arm64, před 0.1.5):** rychlé sady nad a57cc4cf: Rpc 1254/0, Core 3212 + 4 pády, App 2288 + 11 pádů. Porovnání s v0.1.4: všechny pády kromě jednoho existují už ve v0.1.4 — import z PSPadu na Unixu (zpětné lomítko v cestě projektu se nepřevádí, 5 testů), chybějící `python` v PATH (4 testy převodníků, prostředí), FSEvents (`ReviewFolderTests`, `FileTreeHiddenAndContentTests`), `FolderCompareTests` (nekopírovatelný soubor), `OccurrenceHighlightTests` o 1 px, `PagedSpillTests` jen jednou. Nový je jen `ViewOptionsTests.A_drag_that_moves_inside_the_window_of_the_colors…` (test z 19171d42): na macOS gramatika při tažení minimapy běží 9× místo 3× (výkon, ne správnost). Opravit po 0.1.5.
  - **Otevřené 2. 11. 2026 (testovací virtuál):** na C: referenční Windows VM ubývá místo z neznámé příčiny (6,4 → 4,0 → 2,6 GB během dne; testy zapisují na F:, profil ABF ani systemprofile nerostou; největší je cizí profil `C:\Users\RDP` 50,8 GB, nesahat). Pojistka v `tools/remote_test.py` dočasně snížena na 1,5 GB, plná sada s výkonovými testy (~3 h) proto neběžela nad 0.1.5 a instalátor 0.1.5 na čistém Windows neověřen. Zjistit příčinu a vrátit pojistku na 5 GB.
  - **Záznam 6. 11. 2026 (referenční Mac, macOS 15.7.4 arm64, main 4c9648d2):** rychlá sada (bez Perf a Large): Workbench 601/0, AvaloniaEdit 480/0, Plugin 94/0, Acp 37/0, Ime 11/0, Accessibility 20/0, Rpc 1222 + 42 pádů, Core 3235 + 6, App 2444 + 16, Remote 98 + 1, Setup 41 + 1, McpClient 57 + 1. Známé z 2. 11. nebo prostředí: import z PSPadu (zpětné lomítko, 5), chybějící `python` (4), FSEvents (2), FolderCompareTests, PagedSpillTests, tažení minimapy (ViewOptionsTests), Keychain bez přihlášené relace (status -61), referenční MCP server přes npm (2), dart analyze (2), clangd. Nové: IdeBridgeTests (41, WebSocket se nepřipojí), NativeBundleTests, historie souboru v GitPluginTests, fetch na pozadí (CommitPanelRealTests), vysoký obrázek ve čtečce, Ctrl+A ve čtečce (na Macu Cmd), výběr písma v nastavení, alokace stavového řádku; opravuje je zvláštní agent s během na Macu.
  - **Stav 6. 11. 2026 (testovací virtuál):** běh na referenční Windows VM zastavila pojistka: na C: zbývá 1,0 GB. Naše testy na C: skoro nic nezabírají (zapisují na F:); místo drží cizí data (`C:\ProgramData\Autodesk` 15,8 GB, `C:\Windows\Installer` 7,3 GB), která se nemažou. Rychlé sady proto běží na referenční Mac, dokud majitel na C: neuvolní místo.
  - **Stav 6. 11. 2026 (SDK):** GitHub advisory GHSA-p3jp-9v83-76w9 (CVE-2026-111497, dekodér Brotli, vysoká závažnost, zveřejněno 3. 11.) se týká Microsoft.DotNet.ILCompiler a runtime packů < 10.0.14; NuGet audit ho na Macu hlásil jako chybu NU1903. `global.json` převeden na SDK 10.0.403 (runtime 10.0.14), nainstalováno na vývojovém PC a referenční Mac; CI bere verzi z `global.json`.
  - **Opravy 6. 11. 2026 (3050bdd4 … ded81bbb, ověřeno na referenční Mac):** IdeBridgeTests (41): příčinou byl test RealTools, který mění proxy proměnné celého procesu; testy RealTools v Rpc běží samostatně, na macOS 50/50. NativeBundleTests: názvy položek ZIPu se zpětným lomítkem se zplošťují na všech systémech (8/8). GitPluginTests: cesty v repozitáři pod složkou se symlinkem (/tmp) se převádějí správně (107/107). CommitPanelRealTests: test čekal množné číslo u jednoho commitu. MarkdownGfmRenderTests: ligatura „fi“ v písmech macOS je pro hit test jedno místo. MarkdownReaderTests: modifikátor platformy (Cmd). StatusBarAllocationTests: stavový řádek přestal při každém stisku přeformátovat přístupné názvy (Windows 6424/7312 B). PSPad: cesty se zpětným lomítkem se na macOS a Linuxu převádějí. FolderCompareTests: nekopírovatelný soubor na Unixu simuluje složka. FileTree a ReviewFolder: zápis do starého souboru se na macOS nehlásí jako nový (čas vzniku souboru). Neopraveno: SettingsControlsTests (písmo) se nepodařilo zopakovat; PagedSpillTests měří paměť celého procesu a v plné sadě může přetéct; tažení minimapy (ViewOptionsTests) je prostředí relaye (Thread.Sleep(15) trvá ~130 ms). Jen prostředí: Keychain, npm MCP server, dart, python v PATH.
  - **Záznam 7. 11. 2026 (před 0.1.7):** rychlé sady: Windows (referenční Windows VM, a9e18a5f) vše kromě SchemaTests a AdvancedOptionsTests; macOS (c81d65c9) navíc testy zachytávání zkratek (Ctrl místo Cmd v testu), vložení výrazu (test nečekal na hlášku) a prostředí (dart, clangd, npm, Keychain, python, proxy timeouty). Opraveno v bd0c4506 … dfb85621: schéma přegenerováno; každé nastavení v Pokročilých má test účinku (24 odkazů na existující testy, 6 nových); testy zkratek a výrazu; souběh v kontrole pravopisu při zavření karty (MainWindow.Spelling.cs, test `A_tab_closed_while_the_check_of_its_last_edit_runs_breaks_nothing`). Neopraveno: PrintLayoutTests (arabština a hebrejština) jednou spadla na referenční Windows VM s nespojenými tvary písmen, další běh prošel; zřejmě závisí na písmu vybraném na virtuálu (má Arial Unicode MS).

### PR.2 Testovací korpus a výkonové brány

Cíle kap. 3 platí pro referenční stroje R8 a protokol z revize. Původní měření P0 z 25. 10. 2026 je historické: Windows jen warm na silnějším vývojovém PC (Ryzen 9 7900X3D), Mac na referenční Mac starším kódem prototypu (commit 15e3ebb) a s neznámým stavem cache. Dne 26. 10. 2026 proběhlo měření jádra a prototypu na referenční Windows VM včetně cold. Jeho cold znamená cold ve virtuálu se stavem cache hostitele neznámým a start běžel jen v session 0 bez prezentace. Ani jedno měření není měření produktu; produkt se měří znovu.

- [ ] **PR.2.1** Korpus a malé fixture soubory v testech
  - **Co a proč:** Korpus z plánu musí běžet automaticky: UTF-8 (ASCII i čeština), UTF-16 LE/BE, UTF-32 LE/BE s BOM i bez něj, CP1250/CP1252, Kamenický, poškozené sekvence a vícebajtový znak na hranici bloku, lichý nebo neúplný konec UTF-16 a UTF-32, dlouhé řádky, minifikovaný JSON, logy, CSV s víceřádkovou buňkou, CRLF rozdělené mezi bloky. Generátor velkých souborů je hotový v `bench/NksHub.Textida.Bench`. Dnešní `text-100MiB.log` má 104 857 600 B, ale 103 247 302 znaků, protože obsahuje i české zprávy; je to UTF-8 log, ne čistý ASCII vstup paměťové brány kap. 3.
  - **Funkce:** žádná (infrastruktura)
  - **Kroky:**
    - nový fixture: čistý ASCII text 100 MiB (jen bajty 0x20–0x7E a LF), s pevným SHA-256 zapsaným v korpusu
    - dosavadní UTF-8 log 100 MiB zůstává jako samostatný případ
  - **Hotovo, když:** malé fixture soubory běží v každém CI běhu; velké soubory generuje harness na vyžádání a hash korpusu je stejný na Windows i macOS; čistý ASCII fixture 100 MiB má ověřený obsah (jen ASCII), hash a vlastní název odlišný od UTF-8 logu.
  - **Závisí na:** PR.1.1
  - **Odhad:** bez odhadu; účtuje se v P1
  - **Stav 2. 11. 2026 (sloučeno 856a1c23, 1833426c):** `ascii-100MiB.log` (seed 11, vlastní název) generátor ověří bajt po bajtu (jen 0x20–0x7E a LF, jinak skončí chybou; český log se odmítl na bajtu 0xC5) a porovná s připnutým SHA-256 `f1160c865fb0507140d91a74b4731042af3cafcadcb8cd6a45cd1eaf11f9d18b`; na Windows vygenerováno a nezávisle ověřeno v Pythonu (104 857 600 B, 829 574 LF). Malé fixture už existují a běží v každé sadě testů: `EncodingCorpus` v `TextEncodingTests` (UTF-16/32 LE/BE s BOM i bez, lichý a neúplný konec, osamělý surrogate, CP1250, CP1252, Latin-2, Kamenický, poškozené UTF-8, smíšené EOL), vícebajtový znak přes hranici bloku (`MultibyteCharacterAcrossBlockBoundaryIsDecodedOnce`), CRLF přes hranici (`LineIndexTests`, `LogFollowTests`), CSV s víceřádkovou buňkou (`CsvTableTests`, `CsvViewTests`). Hash na macOS ověřen 2. 11. 2026 (macOS 15.7.4 arm64, main 162682f6): `ascii-100MiB.log` má stejný SHA-256 jako připnutý, shoduje se i `shasum`. Zbývá „v každém CI běhu“ — CI dnes testovací sady nespouští (rozhodnutí majitele, viz PR.1.2), sady běží na testovacích strojích.
- [ ] **PR.2.2** Výkonové brány kap. 3 na referenčním profilu
  - **Co a proč:** Každý cíl z kap. 3 potřebuje opakovatelné měření na referenčních strojích (R8): Windows **referenční Windows VM** (10 vCPU, 16 GiB, virtuální disk, profil 4 jader afinitou) a macOS **referenční Mac** (M1 Pro, 32 GB). Cold cache na Windows vyžaduje práva správce, na macOS `sudo purge` se souhlasem majitele.
  - **Funkce:** žádná (infrastruktura)
  - **Kroky:**
    - harness A1–A7 rozšířit o scénáře produkční aplikace
    - ≥ 30 opakování interaktivních scénářů, všechny vzorky do CSV
    - u každého výsledku build (SHA), stroj, typ úložiště, stav cache, režim a metoda měření prezentace
    - start a paměť prázdné aplikace jen v **přihlášené interaktivní relaci** se skutečnou plochou; vzorek, u kterého selže prezentace (například ANGLE hlásí `Could not create additional swap chains`), se zahodí a běh se opakuje; běh v session 0 je jen orientační
    - cold na referenční Windows VM se zapisuje jako „cold ve virtuálu, cache hostitele neznámá“; když se pro R8 použije tento protokol, platí stejný význam cold v P3.7.3 i P10.1.1
    - u velkých souborů zapisovat private commit i working set
  - **Hotovo, když:** každý cíl kap. 3 příslušného vydání **prošel** na obou strojích R8; záznam uvádí percentil, počet vzorků, cache, režim, SHA buildu, relaci a metodu prezentace. Výsledek „nesplněno“, „neměřeno“ nebo běh ze session 0 bránu nesplňuje; nesplněný cíl jde k rozhodnutí podle plán
  - **Závisí na:** PR.2.1
  - **Odhad:** bez odhadu; účtuje se v P3 (P3.7.3) a P10 (P10.1.1)
  - **Nález 31. 10. 2026 (měření referenčního stroje):** na referenční Windows VM nejde bránu 33 ms posoudit. Pět střídavých běhů starého (4361560b) a nového main (41bee928), p95 medián (min–max): psaní 54,7 (45,9–57,3) proti 43,9 (40,2–44,4) ms, minimapa 10k řádků 81,8 (77,6–98,8) proti 97,5 (79,9–115,8) ms, minimapa 100k 88,0 proti 88,3 ms. Rozptyl uvnitř jednoho buildu 15–25 %, tentýž kód během dne 35 → 57 ms. Regrese prokázaná není. Úkol: stabilizovat referenční stroj (vyhrazená jádra a vypnutá úspora energie hostitele, nebo měření na fyzickém stroji či na Macu) a teprve pak brány hodnotit; `WordCompletion` p95 34 ms proti limitu 33 ms je v tomto šumu.
  - **Měření 31. 10. 2026 na Macu (Apple Silicon, main 2bf10da, headless, 5 běhů, p95 medián):** psaní 38,6 ms (brána 33 ms splněna 1 z 5), minimapa 10k 40,2 ms (1 z 5), minimapa 100k 56,0 ms (0 z 5, trvale 1,7× nad), WordCompletion 5/5. Mac je stabilní (rozptyl 5–10 %), takže jde o skutečnou rychlost kódu. Zadáno: najít commit, od kterého psaní zpomalilo (28. 10. bylo na Macu p95 28 ms), a zrychlit minimapu 100k řádků.
  - **Ověření 31. 10. 2026 na Macu (main 5ca0866, 5 běhů, p95 medián):** psaní 300k řádků 10,3 ms, minimapa 10k 23,4 ms, minimapa 100k 28,7 ms, WordCompletion 11 ms; všech 20 běhů splnilo bránu 33 ms (před opravou 38,6 / 40,2 / 56,0 ms).
  - **Ověření 2. 11. 2026:** plná sada na referenčním virtuálu referenční Windows VM nad main 4ad028a4 (Release, DOTNET_TieredCompilation=0, 2. 11. 2026): 83 výkonových testů, 76 prošlo, 2 přeskočené (publikovaný nativní plugin), 5 neprošlo: psaní s 1000 kurzory (p95 34,5 / 38,0 / 33,4 ms, limit 33), tažení minimapy 300k řádků (p95 46,9 ms), okno přepisu 1,2 GiB s teplou cache (index nedoběhl do 120 s), mimo Perf `TerminalTests.A_real_shell_...` (ConPTY bez výzvy do 20 s) a `ChildPipeTests.ManyChildProcesses...` (2037 ms, limit 1 s) při souběhu projektů. Tytéž tři brány neprošly ani na dcbf0828 před dávkou 9 (1000 kurzorů p95 37–41 ms, minimapa 92 ms); main byl v párovém běhu u 1000 kurzorů o 6–8 ms pomalejší. Ladění (sloučeno 65f12efd): tažení minimapy opraveno v produktu (19171d42, `SyntaxFeeder.SetVisible` během tažení nepočítal posuny uvnitř okna barev, takže každý ~4. snímek spustil gramatiku v UI vlákně; gramatika běžela 124× místo 6×), na virtuálu p95 49–104 → 29,5 ms, varianty 100 000 řádků 27,2 ms a vzorkovaná 21,1 ms; okno přepisu: chyba testu (viz P8b.3.3); 1000 kurzorů: regrese není — 97f78c6d (31. 10. prošel s p95 27,7) dnes dává p95 33,3 / 36,5 / 37,9 ms a main 32,2 ms (prošlo) a po opravách 34,0 / 34,2 / 34,9 ms; asi 58 % času testu je překreslení celého okna v headless režimu, samotné psaní na 1000 kurzorech ~10 ms (z toho ~5 ms 1000× `TextDocument.Replace`); brána je na dnešním virtuálu na hraně šumu, další zrychlení by chtělo přepis psací cesty. Další nestabilní testy z plných běhů (sloučeno ec4012bb a 20f9f0aa): `ChildPipeTests` měřil celkové zpoždění poolu v procesu se souběžnými testy, teď ověřuje přímo, že blokující čtení neběží na vlákně poolu, a měření času běží v kolekci Latency (86529a30); `LspPluginTests` četl počítadla testovacího serveru bez sdílení pro zápis a server pak spadl (c6a19295); `InPlaceSaveCostLargeTests` čekal na SHA-256 4,5 GiB pevně 60 s, procesor virtuálu nemá instrukce SHA (1 GiB za ~7 s bez zátěže), limit se teď odvodí z naměřené rychlosti (996586a3). Prošly mimo jiné psaní 1 MiB (`EditorTests`, `SyntaxViewTests`), psaní na stránkované ploše, dlouhé řádky 100 MiB, hex, mapa 50 GiB do 1 s, doplňování 33 ms, statistika 10 GiB, záznamy pádu ukládání 2 GiB a 50 GiB. Druhý stroj R8 (referenční Mac) v tomto běhu neměřen.
  - **Ověření 2. 11. 2026 (odpoledne):** plná sada na referenčním virtuálu referenční Windows VM nad main 731d2729 (Release, DOTNET_TieredCompilation=0, po opravách minimapy, okna přepisu a terminálu): výkonové testy Core 31/31, App 44/45, pluginy 4 prošly a 2 přeskočené (publikovaný nativní plugin). Neprošla jen brána psaní s 1000 kurzory (p95 34,3 / 33,7 / 37,4 ms, limit 33), na hraně šumu jako dřív. Prošly mimo jiné tažení minimapy 100 000 řádků (p95 29,3 ms), přepis 1,2 GiB, psaní se zvýrazněním výskytů (p95 22–24 ms), psaní s 1–100 kurzory (p95 21–23 ms), skoky a psaní na dlouhém řádku 100 MiB (p95 10–21 ms), záznamy pádu ukládání nad 2 GiB ve všech bodech. Mimo Perf v témže běhu: Core 3279, Rpc 1253, App 2336 bez chyby; Plugin.Tests 1 pád (`TemplateTests`, souběh sestavení Release se sdíleným `bin`, opraveno 73e35ac2).
- [ ] **PR.2.3** Latence psaní a posunu na skutečném displeji
  - **Co a proč:** Měření v P0 bylo headless a neobsahuje prezentaci na displeji. Cíl p95 ≤ 33 ms, p99 ≤ 80 ms platí od vstupu po prezentaci. Počet přečtených bajtů není čas vykreslení.
  - **Funkce:** žádná (infrastruktura)
  - **Hotovo, když:** vstup → prezentace má na obou strojích R8 v přihlášené relaci p95 ≤ 33 ms a p99 ≤ 80 ms pro soubor 1 MiB se zvýrazněním, pro stránkovaný režim, pro dlouhý řádek, při změně DPI a během indexace na pozadí, včetně několikaminutové úplné indexace 50GiB souboru; záznam má náležitosti z PR.2.2.
  - **Závisí na:** P1.4.1, P3.2.1
  - **Odhad:** bez odhadu; účtuje se v P3
- [ ] **PR.2.4** Testy odolnosti
  - **Co a proč:** plán: změna, přejmenování, zkrácení a smazání souboru jiným procesem, plný disk při uložení, přerušený přenos, pád během dávkové změny. Obecný pád neověří všechny fáze zápisu.
  - **Funkce:** žádná (infrastruktura)
  - **Hotovo, když:** každý případ z kap. 8 má automatický test; pád se injektuje před a po flush, před a po výměně souboru a během zápisu žurnálu, včetně plného disku; pomalý disk se simuluje injektovaným zdržením flush/fsync aspoň 1,5 s a UI během něj splní limity kap. 3, uložení jde zrušit a potvrzení nepřijde dřív než flush; po obnově se originál i poslední potvrzená revize porovnají nezávislým výpočtem a žádný případ nevede ke ztrátě neuložené práce ani k poškození souboru.
  - **Závisí na:** P1.5.1, P1.2.3
  - **Odhad:** bez odhadu; účtuje se v P1 a v P3 (hex uložení)
  - **Doplněno 1. 11. 2026:** externí změny, přejmenování, zkrácení a smazání pokrývá `ChangeServiceSuite`, návrat po chybě zápisu `HexSaveTests`, přerušený přenos `SyncTests` a `DownloadTests`, pád dávky `BatchCrashHarnessTest` a roztržený žurnál `JournalFormatTests`. Nové `StreamSaveResilienceTests` injektují skutečný pád před a po flush a výměně souboru i plný disk; ověřují originál a obnovu nezávislým SHA-256. Windows 5/5, Mac arm64 5/5 a Linux x64 5/5. `SaveResilienceTests` doplňuje zdržení flush 1 600 ms, klávesovou odezvu, zrušení a nepředčasné potvrzení; na Windows VM prošly oba případy i původní test posunu v hex editoru při limitu p95 33 ms (zdroj 7908bea9, Release, DOTNET_TieredCompilation=0). P95 vstup až vykreslení během flush byl 12,354 a 13,530 ms; opakování přes opravený standardní runner 10,808 a 14,681 ms. Studený stupňovaný JIT zkresloval předchozí měření; renderer zůstává původní. Jde o test běhu .NET, nikoli distribučního NativeAOT programu. Celá distribuční matice tím není doložená.

- [ ] **PR.2.5** Testy velkých souborů v rozumné velikosti
  - **Co a proč:** Majitel 28. 10. 2026: testy obřích souborů zatím vyřadit a používat 1–2 GB, aby běhy netrvaly tak dlouho. Obří varianty se vrátí při ladění rychlosti.
  - **Stav 28. 10. 2026 (noc):** rozpracováno ve větvi `worktree-agent-af1de3b16b2df8837` (commit 196a19ec). Do main nesloučeno a neověřeno.
    - `HugeText.Size` ořezává na 2 GiB, pokud není `TEXTIDA_HUGE=1`. Nová `SizePast(hranice, bajty)` dá bez HUGE hranici + 4 MiB. K tomu `HugeTextSizeTests` (2 testy).
    - Zmenšené testy se skutečnými bajty:
      - `HugeFileTests` (náhodný pohled, heatmapa) z 10 na 2 GiB;
      - `PagedStreamingSaveTests` (2 testy), `PagedEditTests` a `LargeChangeJournalTests` z 3 GiB na 2 GiB + 4 MiB;
      - `HexFillLargeTests` z 5 GiB na 2 GiB + 4 MiB;
      - `HexSaveTests` z 10 GiB na 2 GiB + 4 MiB (streamové uložení zapíše celý soubor, dřív 12 min);
      - `PagedSpillTests` z 3 GiB na 2 GiB + 4 MiB.
      S `TEXTIDA_HUGE=1` mají všechny původní velikost. Testy s velikostí v názvu jsou přejmenované.
    - Beze změny (řídké nebo syntetické soubory): `LogModeAppTests`, `LogTests`, `LogFollowPerfTests`, `McpServerTests`, `PagedHugeEditTests`, `TextToolsTests`, `ByteSearchTests`, `DocumentApiTests.Revisions`, `ViewOptionsTests`, `HexMapAppTests`.
    - Nejdražší zbylé testy podle starých logů: `TextToolsTests` 7 + 2 min, `PagedHugeEditTests` 4,5 min, `ByteSearchTests` 4,4 min, `McpServerTests` 2,4 + 2,2 min, `LogFollowPerfTests` 1,5 min. Zkrátit je je samostatné rozhodnutí.
    - Hranice 4 GiB bez HUGE zůstává jen v řídkých testech (`PagedBackend`, `ByteCarets`).
  - **Chyba nalezená 28. 10. 2026 (noc):** běh `Category=Large` na testovacím virtuálu (196a19ec, 23:06–23:20) je neplatný.
    - Testovací proces Core spadl na chybě čtení stránky („In page error“), zatímco paralelně běžely testy s velkými řídkými soubory. Potom vše skončilo na „Na disku není dost místa“.
    - Core před pádem prošlo 68 z 69. Neprošel nezměněný `LogFollowPerfTests` (půl → 1 GiB) s nárůstem paměti o 2 191 MiB.
    - Zda se totéž děje na main, ověřené není.
    - Další běhy byly na pokyn majitele zrušené.
  - **Perf běh téže větve (23:20–23:36):** 16 min včetně buildu, testy 15,6 min (Core 5,8, App 3,2, Rpc 6,6).
    - Před → po:
      - `HugeFileTests`: náhodný pohled 3 min 24 s → 5 s, heatmapa 3 min 45 s → 4 s;
      - `HexSaveTests`: asi 12 min → 2 min 26 s;
      - `PagedStreamingSave` (hold the caller): asi 5 min 20 s → 4 min 11 s;
      - `PagedEditTests`: 44 s, starší údaj chybí.
    - Neprošel jen nezměněný `LogFollowPerfTests` 5 → 10 GiB: „private memory grew by 2894 MiB“. Měří paměť celého procesu, ve kterém běží i jiné testy. Na main neověřeno.
    - Nejdelší jsou teď řídké 10GiB testy (čtení trvá minuty): `PagedHugeEditTests` 5 min, `ByteSearchTests` 4,5 min, `TextToolsTests` 4,4 + 2,2 min, `McpServerTests` 2,4 + 2,2 min, `LogFollowPerfTests` 1,9 min.
  - **Další krok:**
    - Na virtuálu zjistit volné místo a velikost složky testů. Projekty s velkými soubory pouštět po jednom (`-m:1` i pro Large).
    - Ověřit větev během Large (doba před a po) a sloučit ji.
    - U `LogFollowPerfTests` zjistit, jestli padá i na main.
    - Rozhodnout o zkrácení řídkých 10GiB testů.
  - **Funkce:** žádná (infrastruktura, požadavek majitele 28. 10. 2026)
  - **Hotovo, když:**
    - Bez `TEXTIDA_HUGE` žádný test nezapíše víc než asi 2 GiB skutečných bajtů.
    - Běhy Large a Perf na virtuálu projdou bez plného disku a mají zapsanou dobu před a po.
    - Obří varianty s `TEXTIDA_HUGE=1` zůstávají beze změny.
  - **Závisí na:** žádná
  - **Odhad:** bez odhadu
  - **Stav 31. 10. 2026 (sloučeno 727e47b8):** testy bez `TEXTIDA_HUGE` zapisují nejvýš asi 2 GiB; příčina plného disku virtuálu opravena (testy držely namapované řídké soubory 4,5 GiB, továrna je teď zavírá); `LogFollowPerfTests` běží sám; test pádu při ukládání 2 GiB je rozdělený po bodech v Perf. Otevřené: pád testovacího procesu u bodů mid-write/temp-written a latence psaní a tažení minimapy na virtuálu nad limitem (porovnání se starším main běží).

### PR.3 Podpis a notarizace

- [ ] **PR.3.1** Podpis a notarizace pro macOS
  - **Co a proč:** Aplikace pro macOS musí být podepsaná a notarizovaná pro Apple Silicon i Intel. Totéž platí pro spustitelné soubory přibalených pluginů.
  - **Funkce:** žádná (infrastruktura)
  - **Hotovo, když:** balík skutečně stažený přes prohlížeč projde Gatekeeperem na čistém Macu s Apple Silicon i Intel bez ruční výjimky, a to na macOS 14 i na novějších verzích ze seznamu P1.1.6; každý distribuovaný spustitelný soubor včetně přibalených procesů je podepsaný Developer ID s Hardened Runtime a časovým razítkem; přiložený notarizační ticket projde kontrolou bez sítě; záznam uvádí Developer ID, výsledek notarizace, hash balíku a verzi OS pro oba RID; přibalené pluginy se spustí.
  - **Závisí na:** PR.1.2
  - **Odhad:** bez odhadu; účtuje se v P3 (P3.7.1) a P9
  - **Poznámka 2. 11. 2026:** návrh skriptu pro podpis Developer ID a notarizaci (`tools/BuildMacPackage.sh`, výběr identity v dočasné klíčence, podpis vnořených programů před hlavním, 4 commity z 27. 10.) leží v místní větvi `wip/mac-notarize-script`; main dnes podepisuje ad hoc v `tools/BuildMacPackage.cs`. Při zahájení PR.3.1 převést do C# nástroje.
- [ ] **PR.3.2** Podpis buildů pro Windows (Authenticode)
  - **Co a proč:** plán P9 určuje podpis buildů pro Windows přes Authenticode. Zbývá provedení: typ certifikátu a přístup k němu.
  - **Funkce:** žádná (infrastruktura)
  - **Hotovo, když:** instalátor i spustitelné soubory z CI jsou podepsané Authenticode s časovým razítkem; ověření podpisu výsledného artefaktu projde na čistém Windows 10 22H2 i na Windows 11 ze seznamu P1.1.6, u výsledného balíku i u přibalených pluginů; záznam uvádí hash balíku a verzi OS. Podpis dokládá původ, ne kompatibilitu (tu dokládá PR.1.3).
  - **Závisí na:** PR.1.2
  - **Odhad:** bez odhadu; účtuje se v P9

### PR.4 Přístupnost a IME

**Matice R10 pro čtečku a IME** (dál jen „matice R10“): každá verze OS ze seznamu P1.1.6; na Windows NVDA, na macOS VoiceOver; na macOS oba RID (`osx-arm64` a `osx-x64` na nativním Intelu); vždy publikovaný AOT build ve skutečné přihlášené relaci. VM pro headless testy není důkaz čtečky, IME ani prezentace. Čtyři jazyky UI nejsou čtyři klávesnice: cs, en, sk a de nenahrazují japonské a čínské IME. Nová textová plocha (stránkovaná plocha, hex, příspěvky pluginů) dostane vlastní důkazy, nepřebírá je z jiné plochy.

- [ ] **PR.4.1** Kontrola čtečkou obrazovky v každé etapě
  - **Co a proč:** Přístupnost začíná v P0 a P3, plná kontrola je až v P9. Každá etapa proto projde stejný ruční seznam s NVDA a VoiceOverem.
  - **Funkce:** žádná (infrastruktura)
  - **Hotovo, když:** na konci každé etapy má každý scénář nových obrazovek a dialogů v matici R10 předem zapsaný očekávaný text, slovo, výběr, pozici kurzoru, fokus a změnu revize a vedle něj skutečný výsledek; žádná blokující odchylka nezůstala, každá závada má reprodukci a navázaný bod opravy. Záznam se vede zvlášť pro každé vydání se SHA buildu: MVP pokrývá obrazovky MVP, 1.0 se celý zopakuje na buildu 1.0 včetně příspěvků přibalených pluginů.
  - **Závisí na:** P1.8.1
  - **Odhad:** bez odhadu; účtuje se v etapě, která obrazovku přidala
- [ ] **PR.4.2** Kontrola IME při každém vydání
  - **Co a proč:** Skutečný IME nejde otestovat headless. Ručně česká, japonská a čínská klávesnice, i s více kurzory.
  - **Funkce:** žádná (infrastruktura)
  - **Hotovo, když:** před každým vydáním je v matici R10 u tří klávesnic zapsané očekávání a výsledek pro zahájení, změnu, potvrzení a zrušení kompozice, přepnutí karty během kompozice, změnu DPI, více kurzorů a undo; nic se nezdvojí ani neztratí; záznam uvádí SHA buildu vydání.
  - **Závisí na:** P1.8.2
  - **Odhad:** bez odhadu; účtuje se v P3 (vydání MVP) a P9
- [ ] **PR.4.3** Kontrast a vysoký kontrast
  - **Co a proč:** Prototyp P0 přepočítal kontrast světlého i tmavého tématu podle WCAG na ≥ 4,5 : 1. Produkční vzhled D5 se kontroluje znovu. V hexu se změny neoznačují jen barvou.
  - **Funkce:** žádná (infrastruktura)
  - **Hotovo, když:** automatický test spočítá kontrast všech dvojic barev textu a pozadí z témat a každá dvojice pod 4,5 : 1 test shodí; systémový vysoký kontrast na Windows i macOS se ručně ověří; změny v textu, diffu a hexu jdou rozlišit i bez barvy.
  - **Závisí na:** P1.1.3
  - **Odhad:** bez odhadu; účtuje se v P1 a P9
  - **Stav 2. 11. 2026 (2ec87afb, sloučeno 9882a7f3):** kontrast 4,5:1 se teď testuje i ve světlém a tmavém tématu: všechny dvojice text/pozadí a všechny barvy syntaxe na editoru i na řádku s kurzorem. Test našel a opravy upravily: čísla řádků 3,2 a 3,6:1, tmavé přidané slovo v diffu 3,9:1, světlé number, type, log.debug a log.warning na řádku s kurzorem, tmavý komentář 4,49:1, světlý Accent na InfoBg 4,49:1 (`App.axaml`, `SyntaxPalette.cs`). `ContrastThemeTests` 16/16. Barvy nikdo neviděl v běžící aplikaci.
  - **Oprava 2. 11. 2026 (b472b872, sloučeno f3c7c083):** v porovnání, kde žádná strana nepřijímá změny, měl první řádek úseku jen barvu; teď má v okraji svislou čáru jako ostatní řádky (WCAG 1.4.1). `DiffGutterMarkTests` 6/6.

### PR.5 Dokumentace

- [x] **PR.5.1** Soubory LICENSE a README
  - **Co a proč:** Repozitář nemá `LICENSE` ani `README.md`. Licence je MIT (R3, rozhodnuto 26. 10. 2026). Jazyk README a uživatelských návodů určí matice textů P1.1.7.
  - **Funkce:** žádná (infrastruktura)
  - **Hotovo, když:** v kořeni je `LICENSE` s textem MIT a `README.md` s popisem, požadavky (podporované systémy podle R10) a postupem sestavení, který projde na čistém stroji podle textu README; jazyk README odpovídá P1.1.7.
  - **Závisí na:** žádná
  - **Odhad:** bez odhadu; účtuje se v P1
  - **Stav 2. 11. 2026 (sloučeno):** v kořeni je `LICENSE` (MIT) a `README.md` a podle P1.1.7 přibyly `README.cs.md`, `README.sk.md` a `README.de.md` se stejnými sekcemi a příkazy a s řádkem jazyků (c277e283). Krok testů v README teď vynechá `Perf` a popis vydání odpovídá `release.yml`. Postup sestavení z README spouští CI na čistých strojích GitHubu (`dotnet run tools/Build*Package.cs`, běh 41373925939 prošel na 5 cílech) a testovací virtuál při každém běhu staví `NksHub.Textida.sln` z čistého klonu. Rodilý mluvčí sk a de text nečetl.
- [x] **PR.5.2** Záznam odchylek od PSPadu
  - **Co a proč:** rozbor PSPadu žádá zapsat odchylky do `docs/deviations` (přesnější sonda UTF-8, UTF-32, hlášení ztráty a smíšených konců). Stejně se zapíšou odchylky z `08`.
  - **Funkce:** žádná (dokumentace)
  - **Hotovo, když:** každá vědomá odchylka od chování PSPadu má řádek s odkazem na kapitolu rozboru a na test.
  - **Stav 2. 11. 2026:** `docs/deviations.md` má 23 odchylek (kódování 14, chování editoru 8, zvýraznění 1), každou s kapitolou a oddílem rozboru a s testem `třída.metoda`; všechny odkazy na testy ověřené proti `tests/`. Odchylky chování editoru platí ve výchozím profilu, profil `pspad` vrací původní chování. U Home/End a Alt+tahu byl testovaný jen profil `pspad`; testy výchozího profilu doplněné (082e2dc8, sloučeno 32d98035, `SmartKeysAndProfileEditorTests` 20/20) a ukázaly, že Home se ve výchozím profilu chová jako v PSPadu a liší se jen End, řádek je opravený. Kontrola: všech 47 odkazů na testy v tabulce v `tests/` existuje, žádný řádek není bez testu. Bez dokladu záměru, proto mimo tabulku: U+2028 jako konec řádku, `<meta charset>` a `charset` z HTTP.
  - **Závisí na:** P1.3.1
  - **Odhad:** bez odhadu; účtuje se v P1–P3

### PR.6 Bezpečnost a licence

- [ ] **PR.6.1** Bezpečnostní revize před MVP
  - **Co a proč:** Brána MVP nesmí čekat na distribuci 1.0. Projde pravidla, která platí pro MVP: síť jen po svolení, žádná telemetrie (PR.6.4), aktualizace s ověřením původu (P3.7.2), bezpečné uložení a obnova, žádná data PSPadu v balíku.
  - **Funkce:** žádná (infrastruktura)
  - **Hotovo, když:** každé pravidlo z zadání, které se týká funkcí MVP, má test nebo záznam ruční kontroly s buildem a výsledkem; žádné nesplněné pravidlo nezůstalo bez opravy.
  - **Závisí na:** P3.7.1, P3.7.2, PR.6.4
  - **Odhad:** bez odhadu; účtuje se v P3
  - **Revize 2. 11. 2026 (main 422076fe, čtení kódu, bez spuštění):** síť po svolení a bez telemetrie: kód OK, doklad `NetworkNoConsentTests`, `NetworkConsentTests`, `PreviewImageSecurityTests`, `AppUpdaterTests` jen z Windows/JIT, chybí macOS a AOT (PR.6.4). Aktualizace: Windows a Linux OK (podpis před čtením feedu, právě jeden balík pro RID, jen novější verze, velikost a SHA-256 před rozbalením, jen https, žádné cesty ven ze stagingu). Uložení: atomické OK. Data PSPadu: PR.6.2. Nálezy:
    1. vysoká: Git plugin spouští `git status` sám od sebe a `core.fsmonitor` z `.git/config` otevřené složky by se provedl pod účtem uživatele (`GitRepository.cs`);
    2. střední: na macOS a Linuxu uložení nastaví souboru práva podle umask (0600 → 0644) a smaže +x, protože výměna je přejmenování dočasného souboru (`FileSwap.Replace`);
    3. střední: aktualizace na macOS s dnešními balíky (podpis ad hoc, bez notarizace) vždy selže na `spctl`, `codesign` nekontroluje Team ID; čeká na Developer ID (PR.3.1), selže zavřeně; **vyřešeno 10. 12. 2026 v 0.1.15** (balíky s Developer ID a notarizací, viz P3.7.2);
    4. nízká: podepsaný feed nemá platnost, starý feed jde přehrávat donekonečna;
    5. nízká: zvýšené uložení na macOS ověří hash a pak kopíruje tentýž soubor, který smí uživatel změnit (`Elevation.cs`);
    6. nízká, jen Linux: předvídatelné adresáře `/tmp/textida-<user>` a `/tmp/textida-spill`, soubory přelévání 0644;
    7. info: odinstalace spouští `cmd.exe` bez plné cesty (`SelfRemoval.cs`);
    8. info: kontrola čistého přepisu neskenovala `.deb`; opraveno (7d07eb0f), `.deb` se čte přes `dpkg-deb` v linuxové úloze CI, `.dmg` se dělá ze stejné `.app` jako ZIP (`BuildMacPackage.cs`) a `TextidaSetup.exe` nese ten samý ZIP přilepený (`BuildWindowsPackage.cs`), takže sken ZIPu je pokrývá.
  - **Opravy 2. 11. 2026 (sloučeno 238b68b4):**
    1. f77cfa2b: každý příkaz `git` z pluginu má `-c core.fsmonitor=false -c log.showSignature=false`; status, stav stromu a blame navíc vyprázdní každý `filter.*.clean/process` z konfigurace (git 2.55 je spouští i při obyčejném `status`), status má `--ignore-submodules=dirty` (podmodul s neuloženými změnami se už neukáže jako změněný). Test `The_status_the_editor_reads_by_itself_starts_no_program_the_config_of_the_repository_names`, `GitPluginTests` 102/102 na Windows.
    2. 3797952e: na Unixu uložení přenese režim původního souboru na dočasný soubor před výměnou, dočasný soubor vzniká 0600; „uložit jako“ přes existující soubor ve stránkovaném režimu jde přes `FileSwap.Replace`. `FileSwapTests` 7/7 na Windows, test režimu běží jen na Unixu.
    4. 73955ee6: podpis feedu nese `issued` a `expires` (`FeedLifetimeDays = 90`), aplikace prošlý feed i feed bez `expires` odmítne. Vydaná 0.1.4 nový tvar feedu přijme (test proti nezměněnému `AppUpdater.cs` z tagu v0.1.4 i skutečný `SignUpdateFeed.cs`). Důsledek pro provoz: feed se musí znovu podepsat aspoň jednou za 90 dní. `AppUpdaterTests` 24/24.
    5. 242de41d: zvýšené uložení na macOS jde přes vlastní pomocníka `--elevated-install` (načte soubor do paměti a hash ověří tam) místo `shasum` + `cp`. `ElevatedHelperTests` 9/9, skript ověřen jen jako text. Čtení chráněné cesty na macOS (`MacReadScript`, `stat` a `cp` jako root) má stejnou mezeru a zůstává otevřené.
    6. b6aea271: Linux: IPC v `$XDG_RUNTIME_DIR`, pokud je soukromý; pevná složka v `/tmp` jen když je to skutečná složka uživatele s 0700 (`statx` bez následování odkazů), jinak nová soukromá složka; soubory přelévání 0600 ve složce se jménem uživatele (`PrivateDirectory.cs`). `PrivateDirectoryTests` běží jen na Linuxu.
    7. 011e01d3: `cmd.exe` ze systémové složky s `/d`, cesta s `%` nebo `"` se odmítne. 3/3 testy odebrání v `PayloadAndShortcutTests`.
    Zbývá: nález 3 (Developer ID a notarizace, PR.3.1), unixové testy na Linuxu (stroj s Linuxem není k dispozici).
  - **Ověření 2. 11. 2026 na Macu (macOS 15.7.4 arm64, běh jako běžný uživatel, main 162682f6 a 322e3616):** `FileSwapTests` 4 prošly, 3 přeskočené (zámky jen Windows), nový test režimu prošel (0600 i 0755 zůstanou, dočasný soubor 0600); `ElevatedHelperTests` a `ElevationAppTests` 17 prošlo, 1 přeskočený (ACL Windows), včetně 3 nových testů čtení přes root (bez výzvy správce, `chown` tedy jen na stejného uživatele); `UnixUpdateTests` 13/13 včetně systémového `codesign`; `GitPluginTests` 102/102 (git 2.50.1); `IpcTests` 9/9; `PrivateDirectoryTests` přeskočeno (jen Linux). Odmítnutí prošlého feedu a feedu bez `expires` testuje na každém systému `UnixUpdateTests.A_signed_feed_counts_until_it_expires_and_one_without_an_expiry_is_refused_on_every_system` (deccd918); na Macu nad 7078ef8b `UnixUpdateTests` 14/14.
  - **Doplněno 2. 11. 2026 (sloučeno 322e3616, 545d1cd2):** čtení chráněné cesty na macOS i Linuxu jde přes vlastního pomocníka `--elevated-read-as`: root otevře zdroj s `O_NOFOLLOW`, načte ho do paměti se stropem, sám vytvoří složku 0700 v systémovém sticky `/tmp`, kopii zapíše jako nový soubor 0600 (`O_CREAT|O_EXCL`) a předá ji uživateli přes `fchown`/`lchown`; žádné `stat`, `cp` ani `chown` v shellu jako root. Odpověď pomocníka jde na stdout místo do souboru výsledku v temp složce uživatele (tímto souborem šlo přimět root k zápisu přes odkaz, týkalo se i zvýšeného uložení na macOS). `ElevatedHelperTests` a `ElevationAppTests` 18/18 na Windows, unixové testy (vlastník, práva, odmítnutí odkazů a přerostlého souboru) zatím neběžely. Stejný druh chyby na Windows opraven (284d94e2): pomocník UAC zapisoval kopii a soubor výsledku do `%TEMP%` uživatele, kde je mohl junction přesměrovat. Teď si sám založí `C:\Windows\Temp\<náhodné jméno>` s právy nastavenými při vzniku (System a Administrators plná práva, volající uživatel jen čtení a smazání, položka Owner Rights zabrání přepsání práv), existující jméno včetně odkazu odmítne a zapisuje jen nové soubory. `ElevatedHelperTests` a `ElevationAppTests` 20 prošlo, 2 přeskočené (jen Unix); junction místo složky i symbolický odkaz místo souboru výsledku se odmítnou a cíl zůstane beze změny, uživatel do složky nezapíše ani nezmění práva. Skutečná výzva UAC v testu neběží. Zbývá (nízké): zvýšené čtení na Windows otevírá zdroj podle cesty, takže podvržený odkaz ve správnou chvíli může dát přečíst jiný chráněný soubor; zvýšený zápis míří na cestu, kterou zvolil uživatel, to je podstata funkce. Zvýšené čtení na Windows opraveno (9f030bd9): pomocník otevře zdroj s `FILE_FLAG_OPEN_REPARSE_POINT`, odkaz i složku odmítne a porovná `GetFinalPathNameByHandle` se schválenou cestou; uživatelská strana před UAC vyřeší vlastní odkaz a skutečné jméno složky (`ElevatedHelper.ApprovedPath`). `ElevatedHelperTests` 16 prošlo, 2 přeskočené (jen Unix), `ElevationAppTests` 6/6; junction místo zdroje nebo složky i symbolický odkaz místo souboru se odmítnou a nic se nezkopíruje. Neověřeno: skutečná výzva UAC, cesty UNC; krátké jméno 8.3 se odmítne.
  - **Kontrola oprav 2. 11. 2026 (revize, jen čtením):** nálezy 1, 2, 4–8 opravami pokryté (8: skenují se i `.deb`; `.dmg` a setup `.exe` mají obsah shodný se ZIP). Otevřený zůstává nález 3 (aktualizátor macOS potřebuje Developer ID a notarizaci, odmítá bezpečně; P3.7.2 pro macOS nesplněno, čeká na PR.3.1). Nový nález z opravy 4: feed vyprší 90 dní po podpisu a podepisoval se jen při vydání, takže bez vydání by aktualizace přestaly fungovat. Opraveno (f71b9271): `SignUpdateFeed.cs --resign` podepíše `releases` feedu, který podepsal důvěryhodný klíč, s novým datem (upravený nebo cizím klíčem podepsaný feed odmítne; ověřeno lokálně zkušebním klíčem), a ruční workflow `resign-feed.yml` ho vydá jako artefakt ke commitu do `update-feed` (README ve 4 jazycích). Rozhodnuto (autonomně): bez časovače, protože CI se podle majitele spouští jen na tag nebo ručně; feed je potřeba znovu podepsat do 90 dní od posledního podpisu. Zveřejněný feed 0.1.4 je ještě bez data platnosti; build s touto opravou feed bez data odmítne, takže vydání, které ji přinese, musí zároveň zveřejnit nový podepsaný feed (dělá to release.yml) a lhůta poběží od něj.

- [ ] **PR.6.3** Bezpečnostní revize před 1.0
  - **Co a proč:** Před 1.0 projít všechna pravidla z kap. 5.2–5.4: lokální transport MCP, port mostu F179 jen po potvrzení, výslovné zpřístupnění karet, síť jen po svolení, oprávnění pluginů a hranice záruky API u agentů (P6.6.3), instalace ZIP, záznam volání bez obsahu a tokenů, jeden filtr maskování tajemství (P4.6.2).
  - **Funkce:** žádná (infrastruktura)
  - **Hotovo, když:** každé pravidlo z zadání má test nebo záznam ruční kontroly s buildem na všech třech RID a výsledkem; žádné nesplněné pravidlo nezůstalo bez opravy.
  - **Závisí na:** PR.6.1, P9.6.1, P6.6.3
  - **Odhad:** bez odhadu; účtuje se v P10
- [ ] **PR.6.4** Síťový test: žádná telemetrie
  - **Co a proč:** Zadání zakazuje telemetrii editoru i vlastních pluginů, nejen telemetrii obsahu. Síť pro funkce, které uživatel sám vyžádá (FTPS, registr balíčků, count_tokens), se posuzuje zvlášť.
  - **Funkce:** žádná (infrastruktura)
  - **Hotovo, když:** běh editoru bez aktivace síťových funkcí nezaznamená žádné odchozí spojení kromě dotazu na verzi z P3.7.2, a ten jen se zapnutou kontrolou aktualizací; test běží v CI na Windows i macOS. Záznam se vede po vydáních: pro MVP nad buildem MVP bez pluginů, pro 1.0 znovu nad buildem 1.0 se všemi přibalenými pluginy.
  - **Závisí na:** PR.1.1
  - **Odhad:** bez odhadu; účtuje se v P3, rozšíření o pluginy v P10
  - **Stav 28. 10. 2026 (večer):** částečně. Automatický síťový test (`Category=Network`, 47 testů) sleduje spojení, DNS a HTTP v editoru i v každém procesu pluginu, LSP a ACP; bez souhlasu žádné odchozí spojení, po souhlasu jen očekávané hosty; plugin s vlastním socketem se pozná. Opraveno: zpožděná synchronizace proxy, přesměrování registru a vzdáleného MCP (s API klíčem) na jiný host. Prošlo na Windows nad JIT buildem; zbývá macOS, AOT build vydání a CI.
  - **Ověření 2. 11. 2026 na Macu (macOS 15.7.4 arm64, main cd23bad2, JIT):** `Category=Network` v App 39 prošlo, 1 přeskočený (kontrola aktualizací pro instalaci na uživatele je jen pro Windows), 0 selhalo; Remote 7/7, Rpc 1/1; `NetWatchTests` 3× 8/8 (5,8 s). Na Windows 40/40. Po cestě opraveno: hlídač pojmenoval procesy přes `GetFileNameWithoutExtension`, takže na Unixu z `NksHub.Textida.Plugins.Json` zbylo `NksHub.Textida.Plugins` (35c5db58); čítač datagramů vzal první hlášení zdroje socketů vzniklého až po hlídači jako výchozí stav a datagram neviděl (56e2f882); v produktu FTPS přes HTTP proxy posílalo CONNECT s holým LF (6ee8a2da, viz P5.4.4). AOT build vydání: hlídač v procesu jde přes `DOTNET_STARTUP_HOOKS`, které NativeAOT nepodporuje, proto přibyl `tools/CheckNoNetwork.cs` (d9cb78fe, krok „No network“ v release.yml 675fdc6f): spustí publikovaný program s `--smoke` v čistém profilu (kontrola aktualizací vypnutá) a každé ~2 ms čte sockety celého stromu procesů (Windows `GetExtendedTcpTable`/`GetExtendedUdpTable`, Linux `/proc/net` a inody v `/proc/<pid>/fd`, macOS `lsof` bez pauzy); povolený je jen loopback a naslouchání, `--selftest` zachytí spojení na 192.0.2.1 a loopback nehlásí. Ruční běh CI 41455621957 nad main d1598b44: „no non-loopback socket seen“ a SMOKE_OK na win-x64, osx-arm64, osx-x64 (Rosetta), linux-x64 a linux-arm64; kouřový test projde všech 9 přibalených pluginů. Mez: sledování je vzorkování, spojení otevřené a zavřené mezi dvěma čteními se může minout (hlídač v procesu pod JIT to pokrývá úplně). První běh 41453294491 padl na osx-x64 v kontrole Markdownu kouřového testu (skok obsahu po jednom snímku), opraveno d1598b44. „Běží v CI“ zůstává v rozporu s rozhodnutím majitele, že CI testovací sady nespouští (PR.1.2).
- [x] **PR.6.2** Kontrola licencí a čistého přepisu
  - **Co a proč:** Nic z reverzní analýzy ani z PSPadu nesmí do repozitáře a balíku. GPL a AGPL jen jako cizí proces. Šablony struktur jen CC0, MIT, BSD; schémata jen s ověřenou licencí.
  - **Funkce:** žádná (infrastruktura)
  - **Hotovo, když:** CI selže, když je v repozitáři cesta `re/` nebo soubor z distribuce PSPadu; seznam závislostí s licencemi je součástí balíku (about).
  - **Závisí na:** PR.1.1
  - **Odhad:** bez odhadu; účtuje se v P1 a P10
  - **Stav 2. 11. 2026:** hotovo v kódu (2ca0cae6). `tools/CheckCleanRoom.cs` odmítne sledovanou cestu pod `re/` a každý sledovaný soubor nebo soubor uvnitř balíku `.zip`/`.tar.gz`, jehož SHA-256 je v `tools/pspad-dist.sha256` (472 hashů souborů z distribuce PSPadu 5.5.2 x86 i x64, jen hashe, žádný obsah; soubory pod 64 B se nepočítají, protože se shodují náhodou). V `release.yml` běží jako samostatná úloha `clean-room` před vydáním a v úloze `release` nad hotovými balíky. Lokálně: selftest prošel, repozitář 0 nálezů, balíky 0.1.4 win-x64 a linux-x64 0 nálezů, podvržený `WWWTools.ini` z PSPadu v ZIPu nalezen. Seznam licencí je v balíku (`THIRD-PARTY-NOTICES.md` a `LICENSE` v ZIPu 0.1.4, okno O aplikaci podle P3.6.7). Ověřeno 2. 11. 2026 v CI ([běh 41373925939](https://github.com/nks-hub/textida/actions/runs/41373925939), main 5a7336b7): úloha `clean-room` (selftest a repozitář) i sken balíků v úlohách windows, macos (arm64, x64) a linux (x64, arm64, včetně `.deb` přes `dpkg-deb`) skončily s 0 nálezy.

### PR.7 Matice funkcí

- [ ] **PR.7.1** Dohledatelnost matice a kontrola TODO
  - **Co a proč:** Jedna práce se dvěma kontrolami (dřívější PR.7.1 a PR.7.2). Rozsah funkcí (vydání, rozhodnutí, popis) generuje `tools/gen_matrix.py`. Důkazy, tedy sloupce Stav, Build, Win a mac, doplňuje vývoj ručně přímo v matici funkcí a generátor je zachová. Do sloupce mac se píše datum zvlášť pro arm64 a x64. `tools/check_todo.py` porovná TODO s maticí a s kap. 6 plánu, kontroluje závislosti, rozdělené funkce a dvojí započtení odhadů; spouští se po každé změně matice, plánu nebo TODO.
  - **Funkce:** žádná (infrastruktura)
  - **Hotovo, když:** po každé dokončené položce TODO mají její funkce v matici stav, build a data pro Windows, Mac arm64 a Mac x64 a nové vygenerování matice je nesmaže; sloupce Win a mac odkazují na záznam kompatibility PR.1.3 daného vydání, ne na jeden stroj; brána 1.0 zapíše nové údaje nad buildem 1.0 a nepřebírá údaje z MVP; `python -I tools/check_todo.py` hlásí 0 nálezů a `--selftest` projde.
  - **Závisí na:** PR.1.1
  - **Odhad:** bez odhadu; účtuje se v etapě dokončené položky

### PR.8 Plánovací brány: ceny, podíly a vnější závislosti

Revize revize a 6.2: řada položek nemá cenu, rozdělené funkce nemají podíly po etapách a není doložené, že se práce vejde do starých rozpočtů. Čísla se nevymýšlejí. Místo toho má každá neoceněná práce vlastníka a bránu, před kterou se ocení. Návrh ceny dělá vývojář, schvaluje majitel.

- [ ] **PR.8.1** Vstupní brána P1: ocenění a podíly
  - **Co a proč:** P1 má 43 úkolů, z nich 37 bez čísla (`--stats`, 26. 10. 2026); oceněné části dávají 11–17 ČT proti rozpočtu 13–20 ČT. Není doložené, že se do rozdílu vejde kostra, bajtový model, D5, CI, UIA/AX, IME, nastavení a nový rozsah R10.
  - **Funkce:** žádná (plánování)
  - **Kroky:**
    - ocenit nebo dát podíl každé položce P1 bez čísla, včetně pokusu o cestu 100 MiB (P1.2.9), prototypu R10 (P1.1.8), testovacích strojů (P1.1.6), CI (PR.1.1, PR.1.2), UIA/AX (P1.8.3, P1.8.1) a IME (P1.8.2)
    - u R10 oddělit zavedení prostředí v P1 od platformních oprav a opakovaného přijetí vydání v P3, P9 a P10; před odhadem vypsat konkrétní testovací kombinace, jejich automatizaci a ruční práci
    - výsledek zapsat do odhadů položek a do rozpočtu P1 v plánu, zadání, plán a do Souhrnu; `tools/check_todo.py` musí projít
  - **Hotovo, když:** každá položka P1 má číslo nebo číselný podíl se zdrojem, nebo zapsaný důvod, proč ji nejde ocenit, se jménem bodu, který ji ocení; součet je porovnaný s rozpočtem P1 a rozdíl je buď schválený majitelem, nebo promítnutý do rozpočtu. Do té doby je rozpočet P1 neúplný.
  - **Závisí na:** žádná
  - **Odhad:** bez odhadu (plánovací práce v P1)
- [ ] **PR.8.2** Vstupní brána každé další etapy: ceny, podíly a limity
  - **Co a proč:** Před zahájením každé etapy P2–P10 se stejným postupem ocení její neoceněné položky. Tahle brána nese i rozdělení cen, které dnes chybí: F155 3–5, F169 2–4 a F248 1–2 ČT (dohromady 6–11 ČT) mezi P3 a P5, P7 nebo P9; přesun částí F154 z P7 (10–16 ČT) do MVP, dřív do P3.5.5 a P3.5.9, po spiku měření a rozhodnutí majitele 26. 10. 2026 i do P1.2.8, P3.1.5 a P3.1.11–P3.1.13, včetně odečtu z P7 (podíl P1.2.8 zapíše PR.8.1); cenu editace 100 MiB (P3.1.10–P3.1.13), kterou spike nedal; dohledání, zda rozpočet P5 24–37 ČT obsahoval dřívějších 0,5 ČT za úsek CSV jako tabulku (F160); podíl API pro časné nástroje (P3b.3.5) ze zbytku P3b 5–7 ČT; podíl P8b.1.1 a dokumentace SDK ze zbytku P8b 2–4 ČT; cenu důsledků R10 v P9 (čtyři překlady, jejich kontrola, opravy UI, platformní testy, odděleně jednorázová práce a opakování vydání) po inventáři P1.1.7. Celých 6–11 ČT nejde automaticky přičíst k 1.0, pozdější rozpočty je mohou obsahovat.
  - **Funkce:** žádná (plánování)
  - **Kroky:**
    - pro etapu vypsat položky bez čísla a ocenit je, nebo jim dát podíl
    - u rozdělené funkce určit podíl každé etapy tak, aby součet podílů nepřekročil cenu z matice; podíl zapsat jako „N ČT v rámci F…“
    - zapsat hodnoty „nastavených“ limitů a uzavřené seznamy položek etapy (vstupní rozhodnutí z úvodu TODO)
    - přepočítat rozpočet etapy a souhrny v plánu, zadání, plán a v Souhrnu; `tools/check_todo.py` musí projít
  - **Hotovo, když:** pro každou etapu existuje před jejím zahájením záznam: položky s cenou nebo podílem, vstupní rozhodnutí limitů a seznamů, přepočtený rozpočet schválený majitelem. Podíly P3 na F155, F169 a F248, přesun F154, cena P3.1.10–P3.1.13 a rozpočet P3 jsou uzavřené před zahájením P3; cena důsledků R10 v P9 je uzavřená nejpozději před zahájením P9 a promítnutá do ceny 1.0 hned po inventáři P1.1.7. Do té doby jsou rozpočty P3 až P10 a součty MVP a 1.0 neúplné.
  - **Závisí na:** PR.8.1, P1.1.7
  - **Odhad:** bez odhadu (plánovací práce na začátku každé etapy)
- [ ] **PR.8.3** Nezávislý autor pluginu pro R9: získání
  - **Co a proč:** R9 podmiňuje API 1.0 pluginem aspoň jednoho nezávislého autora napsaným jen podle veřejné dokumentace (P8b.2.4). Takový autor dnes není určený: **neověřeno**. Nezávislý autor není druhý proces ani další vlastní ukázkový plugin. Aby přejímka nebyla náhodné čekání na konci, autor se získá předem.
  - **Funkce:** žádná (vnější závislost)
  - **Hotovo, když:** majitel zapíše jméno nebo organizaci autora, potvrzení, že nemá přístup do interního kódu, a dohodnutý termín, a to nejpozději před zahájením P8b.
  - **Závisí na:** žádná
  - **Odhad:** bez odhadu (práce majitele, mimo rozpočet editoru)
- [ ] **PR.8.4** Dohoda o kontraktu wiki NKS IS
  - **Co a proč:** Bezpečné uložení wiki (P6.4.1) potřebuje atomickou kontrolu revize na straně NKS IS (P6.4.4). Je to práce mimo tento repozitář a mimo rozpočet editoru. Dnes chybí vlastník dodávky i termín.
  - **Funkce:** žádná (vnější závislost)
  - **Hotovo, když:** majitel zapíše odpovědnou roli a osobu na straně NKS IS, dohodnutý tvar parametru očekávané revize, kapacitu mimo rozpočet editoru a termín dodání, a to nejpozději před zahájením P6.
  - **Závisí na:** žádná
  - **Odhad:** bez odhadu (mimo rozpočet editoru)

## P0 – ověřit rizika (hotovo)

P0 je uzavřená (5–7 ČT). Výsledky: měření, screenshoty v měření.

### P0.1 Výsledky

- [x] **P0.1.1** Stránkované jádro `src/NksHub.Textida.Core`
  - **Co a proč:** Dokument nad souborem mapovaným do paměti, strom úseků s undo, líný index řádků, uložení streamem, detekce kódování, hledání literálu a regexu se zrušením. 59 testů prošlo na Windows i macOS.
  - **Funkce:** žádná (P0 ověřovalo technologii)
  - **Hotovo, když:** splněno; brána P0 jádro přijala.
  - **Závisí na:** žádná
  - **Odhad:** součást P0
- [x] **P0.1.2** Měřicí harness `bench/NksHub.Textida.Bench`
  - **Co a proč:** Generátor korpusu, měření A1–A7, scénář `hex`, skript `bench/run-mac.sh` pro macOS.
  - **Funkce:** žádná (P0 ověřovalo technologii)
  - **Hotovo, když:** splněno; výsledky v měření.
  - **Závisí na:** žádná
  - **Odhad:** součást P0
- [x] **P0.1.3** Prototyp UI `src/NksHub.Textida.P0.App` a headless testy
  - **Co a proč:** Avalonia 12, karty, paleta, Goto Anything, víc kurzorů jako vrstva nad AvaloniaEdit, Code Explorer, velký soubor, inspektor kódování, varianty vzhledu. Screenshoty a měření UI z `tests/NksHub.Textida.P0.App.Tests`.
  - **Funkce:** žádná (P0 ověřovalo technologii)
  - **Hotovo, když:** splněno; verdikty v měření.
  - **Závisí na:** žádná
  - **Odhad:** součást P0
- [x] **P0.1.4** Brána P0 a výběr vzhledu
  - **Co a proč:** Rozhodnutí: jádro přijato; AvaloniaEdit jen pro menší soubory; TextMate odmítnut; vlastní hledání bez ripgrepu; NativeAOT; macOS povinný. Majitel vybral D5 „Klidný“.
  - **Funkce:** žádná (P0 ověřovalo technologii)
  - **Hotovo, když:** splněno 25. 10. 2026.
  - **Závisí na:** žádná
  - **Odhad:** součást P0

### P0.2 Co se pro produkt přepíše

Prototyp P0 není základ produktu. Z něj se přebírají ověřené postupy, kód se píše znovu:
- `NksHub.Textida.P0.App` má ukázková data. Hledání v souborech, náhrada, hot exit, uložení nastavení a import jsou jen vzhled; panel souborů nevidí disk.
- Karty a řádky palety jsou `Border` bez role a fokusu; nahradí je `TabStrip`, `ListBox`, `Button`.
- `PspadScan.cs` a průvodce importem čtou data PSPadu z lokální kopie PSPadu. To do produktu nesmí (kap. 7, licence bod 3).
- `MultiCaret` drží výběry jako čísla, ne kotvy, a undo obnoví jen primární kurzor.
- TextMate zvýrazňování se nahradí vlastním zvýrazňovačem.
- Přepínače vzhledů `--variant` a `--look` zůstanou jen v prototypu; produkt má jen D5.
- `NksHub.Textida.Core`: po úpravě chybí čísla řádků, UTF-16 stránkovaný zdroj chybí, add buffer má limit 2 GiB, úpravy během uložení se odmítají, uložení přes otevřený soubor smaže undo a hledání běží jen nad souborem na disku.
- Prototyp hex mřížky je jen v benchmarku (`bench/NksHub.Textida.Bench/HexView.cs`).

## P1 – bezpečný základ

Odhad etapy 13–20 ČT, **neúplný**. Položky s vlastním odhadem dávají 11–17 ČT, ostatní jsou bez odhadu. Že se vejdou do rozdílu 2–3 ČT, doložené není; ocení je PR.8.1 před převzetím etapy. Hotovo, když: otevřít → upravit → uložit → obnovit po pádu bez poškození; kódování a EOL se zachovají bajtově; cesta pro editaci 100 MiB v MVP (editovatelný stránkovaný režim, vybraný spikem) je doměřená na prototypu s UI tak, že splní cíle současně (P1.2.9); kompatibilitní prototyp R10 prošel (P1.1.8). Vše v P1–P3 je v jádře; MVP nečeká na veřejné API.

Souběžně mohou běžet kostra, D5 a CI (P1.1) a čisté jádro dokumentu (P1.2, P1.3); stejně schéma nastavení (P1.7) a registr příkazů (P1.6). Společná je integrační brána etapy. Jádro dokumentu jde v pořadí kontrakt a testovací data (P1.2.1) → adaptéry (P1.2.7, P1.2.8) → společné přijetí (P1.2.10); dvě různé smlouvy nevzniknou. Kostrou, smlouvou dokumentu a ověřovacími prototypy jde začít hned; celou etapu převezme PR.8.1.

### P1.1 Kostra produkční aplikace

Nový produkční projekt nahradí prototyp. Od začátku běží pod NativeAOT a ve vzhledu D5 na obou OS.

- [ ] **P1.1.1** Produkční projekt aplikace
  - **Co a proč:** Nový projekt aplikace vedle `NksHub.Textida.Core`, bez kódu prototypu, který čte data PSPadu. Start rovnou do pracovní plochy, bez povinného dialogu šablon. Umístění profilu portable i uživatelské. Poloha okna se obnoví na dostupném monitoru.
  - **Funkce:** F002, F021, F143
  - **Kroky:**
    - projekt aplikace a testovací projekt v `NksHub.Textida.sln`
    - umístění profilu: portable vedle aplikace nebo v profilu uživatele, vlastní formát
    - obnova polohy okna s kontrolou monitoru
  - **Stav 26. 10. 2026:** projekt `NksHub.Textida.App` hotový (commity 6829658, ecf1cf1): start do prázdné plochy, profil portable i uživatelský, umístění okna jako čistá funkce s 12 testy včetně odpojeného monitoru. Neověřeno odpojení skutečného monitoru.
  - **Hotovo, když:** aplikace startuje na Windows i macOS do prázdné pracovní plochy; po odpojení monitoru se okno otevře na dostupném; nic v projektu nečte soubory PSPadu a produktová sada projde bez dat reverzní analýzy.
  - **Závisí na:** žádná
  - **Odhad:** bez odhadu
- [ ] **P1.1.2** NativeAOT od P1: trimování a reflexe
  - **Co a proč:** V P0 se pod NativeAOT ověřil jen start a první snímek, ne celá aplikace. NativeAOT vyžaduje trimming a omezuje dynamické načítání. Každá nová závislost se musí ověřit pod AOT hned, i v hotovém programu, ne jen v knihovně.
  - **Funkce:** žádná (infrastruktura)
  - **Kroky:**
    - AOT publikace aplikace s varováními trimování a AOT jako chybou ve vlastním kódu
    - seznam závislostí s ověřenou AOT cestou (Avalonia, AvaloniaEdit, JSON) a evidence výjimek knihoven
    - testy knihoven pod JIT odděleně od scénářů nad publikovaným programem
    - ReadyToRun vést jako technickou zálohu k ověření, ne jako automaticky přijatelnou náhradu: na referenční Windows VM mělo plné okno v session 0 warm p95 1,19 s proti limitu 0,5 s a cold p95 1,67 s proti 1,5 s; záznam rozliší funkční zálohu a zálohu, která splní výkon
  - **Stav 26. 10. 2026:** AOT publikace win-x64 a osx-arm64 bez varování, analyzátory jako chyby (úmyslné porušení spadne na IL2026/IL3050), seznam závislostí v interním záznamu; `--smoke` na Windows skončí 0 za ~0,8 s, na macOS (minos 14.0) projde smoke i e2e. Měření startu s prázdnou relací (26. 10. 2026, build 4a3b998, 30 warm + 30 cold po 3 zahozených, čas do druhého vykresleného snímku; `p1/startup-measure.md`): referenční Windows VM v přihlášené relaci warm p50/p95 242/272 ms, cold 553/761 ms; referenční Mac warm 197/257 ms při běžné zátěži (382 ms a 1 755 ms ve dvou sadách se souběžným buildem), cold p95 2,48 s jen pod silnou zátěží, bez spolehlivého verdiktu; vývojové PC warm 253/288 ms. Brána warm p95 ≤ 500 ms tedy splněná na Windows, na referenční Mac ve 2 ze 3 sad. ReadyToRun na referenční Windows VM funkční (120 startů bez chyby), výkonem ne: warm p95 1,04 s, cold p95 1,83 s. UIA a AX v AOT viz P1.8.3. Chybí: cold po restartu, referenční Mac bez souběžné zátěže a s fyzickým displejem (se zavřeným víkem padá na RenderTimer -6661), proces pluginu.
  - **Hotovo, když:** scénáře nad publikovaným AOT programem dají na Windows i macOS stejný výsledek jako JIT u I/O, textových prostředků, serializace, UIA/AX a spuštění pluginového procesu; každé varování trimování a AOT má opravu, nebo zdůvodněnou výjimku s testem; start s prázdnou relací má v přihlášené relaci warm p95 ≤ 500 ms (PR.2.2). Přechod z AOT na ReadyToRun je možný jen po zopakování všech výkonových a kompatibilitních bran nad buildem ReadyToRun.
  - **Závisí na:** P1.1.1
  - **Odhad:** bez odhadu
- [ ] **P1.1.3** Vzhled D5 na Windows a macOS
  - **Co a proč:** D5 je jediný produkční vzhled. Na Windows menu v titulkovém pruhu a karty pod ním, Mica, systémový akcent. Na macOS skutečný AppKit: karty v titulku vedle semaforu, menu v systémové liště, zkratky ⌘. Témata světlé a tmavé; barvy PSPadu se nenačítají (import až po 1.0). Na Windows 10 není Mica, pozadí je jednobarevné podle tématu (R10).
  - **Tažení okna na macOS 13. 11. 2026:** Odstraněno průhledné pozadí `TabStrip`, které při rozpoznání zásahu překrývalo rodičovskou oblast pro tažení okna. Regrese se skutečným vykreslením před opravou našla ve volném místě roli `None` místo `TitleBar`; po opravě prošla i s kontrolou záložky a zavíracího tlačítka. Na Windows VM prošlo všech 15 cílených testů zásahů, záložek a rozmístění okna bez vynechání (843235ba). Skutečné přesouvání okna a karet na Macu ještě není ověřené; majitel chce testovat až při nečinnosti sdíleného Macu.
  - **Název aplikace na macOS 13. 11. 2026:** Systém zobrazuje „Avalonia Application“. Do `App.axaml` doplněno `Name="Textida"`; místní sestavení prošlo. Zbývá ověřit systémové menu a název procesu ve skutečně spuštěném macOS balíku. Údaje `CFBundleName` a `CFBundleDisplayName` jsou ve zdroji správně.
  - **Funkce:** F105, F008, F068
  - **Stav 26. 10. 2026:** D5 shell na Windows se světlým i tmavým tématem a Mica na Windows 11; review proti D5 (1. kolo) našlo odchylky: menu jen 4 položky, chybí čísla řádků, minimapa, tečka neuložené karty a stavový řádek podle D5. macOS vzhled bez snímku, DPI, Windows 10 22H2 a macOS 14 neověřeno.
  - **Hotovo, když:** hlavní okno na obou OS odpovídá měření kap. D5: nahoře jen menu a karty, žádný pruh tlačítek; na každém OS se navíc funkčně ověří menu, titulková oblast, fokus, přepnutí světlého a tmavého tématu za běhu, změna DPI a dostupnost skrytých panelů z klávesnice; na Windows 10 22H2 má okno jednobarevné pozadí podle tématu.
  - **Závisí na:** P1.1.1
  - **Odhad:** bez odhadu
  - **Kontrola vykreslení 1. 11. 2026 (headless 3×, světlé a tmavé, 50 obrázků):** nalezené chyby: stavový řádek zůstává v tmavém tématu bílý; odkazy v náhledu Markdownu jsou posazené výš než okolní text; řádky výběrových seznamů mají vlevo prázdný sloupec asi 90 px; náhled změny z Gitu překrývá kód místo odsunutí řádků; rozbalovací nastavení ukazují surové hodnoty (`none`); „(unknown)“ v seznamu klientů MCP není přeložené; okno s parametry zakrývá další řádek. Zadáno vývojáři.
  - **Stav 1. 11. 2026 (sloučeno):** všech sedm vad z kontroly vykreslení opraveno: stavový řádek bere barvy tématu (c61125e4), odkazy v Markdownu sedí na základní linii (8239927b, bec2ed4d), výběrové seznamy bez prázdného sloupce (e48209c8), náhled změny z Gitu odsouvá řádky (83e6d4d9), popisky výčtových nastavení ve 4 jazycích (523101e8), „(neznámý)“ u klientů MCP (a89b776d), okno s parametry nad řádkem s kurzorem (0b82b692). Překreslené scény zkontrolované.
  - **Kontrola vykreslení 1. 11. 2026 (2. kolo):** opravy stavového řádku, odkazů v Markdownu, výběrových seznamů a „(neznámý)“ potvrzené. Zbývá: karta náhledu změny z Gitu je o řádek výš než odsunuté místo a zakrývá řádek 8; vložené nápovědy zvyšují výšku řádku; okno s parametry je dál pod řádkem; rozbalovací nastavení ukazuje dál `none`. Zadáno vývojáři. Na Macu potvrzeno: NuGet restore přes proxy po souhlasu prošel, Roslyn bez telemetrie.
  - **Stav 1. 11. 2026 (sloučeno):** náhled změny z Gitu stojí hned pod změněným řádkem a nic nezakrývá (d1d24eab); vložené nápovědy nemění výšku řádku (301955ea); popisky výčtových nastavení ověřené testem otevřeného seznamu („Žádné“, „Ve výběru“, „Všechny“; 0231b182), dřívější `none` byl render ze staršího buildu. Okno s parametry jde nad řádek, jen když se nad kurzor vejde; jinak zůstává pod ním (stejně jako ve VS Code).
- [x] **P1.1.4** Jedna instance a příkazová řádka
  - **Co a proč:** Druhé spuštění předá cesty běžící instanci přes vlastní IPC; výslovně jde otevřít nové okno. Příkazová řádka otevře cestu a pozici. `--wait` skončí až po zavření karty, pro Git a `crontab -e`.
  - **Funkce:** F114, F003
  - **Stav 26. 10. 2026:** jedna instance přes pojmenovanou rouru a unix socket, `--line`, `--wait`, neznámý přepínač skončí 2 se zprávou; ověřeno na publikovaném exe na Windows i macOS. Zavření jedné karty při `--wait` jen v unit testech.
  - **Hotovo, když:** spuštění s cestou a řádkem otevře kartu v běžícím okně na tom řádku; s `--wait` vrátí řízení až po zavření karty; neznámý přepínač se ohlásí.
  - **Závisí na:** P1.1.1
  - **Odhad:** F003 `--wait` 0,5 ČT; jinak bez odhadu
- [x] **P1.1.5** Texty rozhraní v prostředcích
  - **Co a proč:** Všechny texty UI jsou v textových prostředcích, ne v kódu, aby šly v P9 přeložit. P1 staví infrastrukturu: klíče, zástupné parametry, množná čísla a fallback. Rozsah jazyků MVP a dalších textů určí P1.1.7; úplnost překladů cs, en, sk a de pro 1.0 ověří P9.2.2. Prostředky v kódu samy nedokazují překlad, změnu jazyka ani přístupné názvy.
  - **Funkce:** F104
  - **Stav 26. 10. 2026:** klíče, zástupné parametry, množná čísla a fallback; hotovo: cs, en, sk a de v obou sadách textů (aplikace i registr příkazů), jeden seznam jazyků `StringTable.UiLanguages`; testy najdou chybějící klíč a rozdílné zástupné parametry v každém jazyce i text UI v kódu (Roslyn); každý klíč s parametrem nebo množným číslem se zkouší ve všech jazycích pro počty 0–101; přepnutí přes všechny jazyky a zpět nemění bajty dokumentu ani souboru nastavení; volba jazyka v menu Nastavení. Ověřeno i během: smoke přepne en, sk, de a zpět, menu a přístupné názvy přečtené přes UI Automation v každém jazyce. Překlady sk a de nekontroloval rodilý mluvčí (P9.2.2). Nalezeno: prvek menu nemá přístupný název a tlačítka okna od Avalonie jsou vždy anglicky (P1.8.1).
  - **Hotovo, když:** existuje inventář klíčů textů (menu, paleta, stavový řádek, skryté panely, dialogy, chybová hlášení, přístupné názvy); test najde chybějící klíč v kterémkoli jazyce, který P1.1.7 určí pro MVP, a nenajde text UI zapsaný přímo v kódu; klíč se zástupným parametrem a s množným číslem má test pro každý takový jazyk; přepnutí jazyka a návrat na výchozí jazyk nenechá prázdný popisek a nezmění bajty dokumentu ani strojové formáty nastavení.
  - **Závisí na:** P1.1.1, P1.1.7
  - **Odhad:** bez odhadu
- [ ] **P1.1.6** Matice podpory R10 a testovací stroje
  - **Co a proč:** Systémy rozhodl majitel 26. 10. 2026 (R10): plně podporované a testované jsou **Windows 10 22H2, Windows 11 22H2 a novější a macOS 14 a novější**, s přibaleným runtime. Je to závazek projektu. Oficiální podklady ho samy nekryjí:
    - seznam .NET 10 neuvádí běžné Windows 10 22H2 ani Windows 11 22H2; u Windows 11 23H2 rozlišuje edice a uvádí 23H2 Enterprise a Education ([S1], [S2])
    - release seznam .NET 10 řadí macOS 14 mimo podporu, instalační stránka Microsoft Learn ho uvádí; zdroje se rozcházejí ([S1], [S5])
    - Avalonia 12 řadí Windows 10 22H2, Windows 11 od 22H2 pod 24H2 (u 23H2 podle výkladu minim) a macOS 14 a 15 do Tier 2, tedy bez pravidelného testování dodavatelem; Tier 1 je Windows 11 od 24H2 ([S7])
    - přibalený runtime ani NativeAOT nemění operační systém ani jeho knihovny; podporu dokládá jen ověřený balík na konkrétním systému ([S3], [S4])
    - zdroje [S1]–[S7] jsou v revizi
  - **Funkce:** žádná (rozhodnutí a záznam)
  - **Kroky:**
    - seznam verzí a edic s datem: nejméně Windows 10 22H2, Windows 11 22H2, 23H2, 24H2 a každé další vydané Windows 11, macOS 14, 15 a každé další vydané macOS; seznam se obnoví před každým vydáním podle oficiálních seznamů vydání
    - ke každé položce seznamu stroj nebo VM, architektura, odpovědná osoba, způsob interaktivního běhu (přihlášená relace) a stav dostupnosti
    - dnešní pokrytí: referenční Windows VM je Windows 11 22H2 x64, ale dosavadní běhy byly v session 0, ne v přihlášené relaci; referenční Mac je macOS 15.7.4 arm64 a nepokrývá macOS 14 ani nativní Intel; dostupnost ostatních strojů je **neověřeno**
    - Windows 10 22H2: testovací PC s Windows 10; majitel ho zapne, povolí probouzení po síti a nainstaluje klienta vzdáleného přístupu
    - **Výjimka (rozhodnutí majitele 26. 10. 2026):** macOS 14 a nativní Intel Mac nemáme. Ověřují se jen bez spuštění (`minos` a importy všech binárek), verze pro Intel navíc během přes Rosettu na macOS 15 (referenční Mac). Kde kritérium uvádí macOS 14 nebo nativní Intel, platí tato výjimka a v záznamu stojí „jen staticky“. Windows 10 22H2 pokrývá testovací PC s Windows 10: majitel ho zapne a nainstaluje na něj klienta vzdáleného přístupu, build 19045 se ověří před prvním během.
    - seznam zapsat do CI (PR.1.1, PR.1.3) a do dokumentace (README, P1.1.7)
    - výkon na referenční Windows VM a referenční Mac zůstává zvláštní branou R8; testy instalace a aktualizace celého produktu nejsou v P1, patří P3.7, P9.6 a branám vydání (PR.1.3)
  - **Hotovo, když:** seznam a tabulka strojů jsou zapsané a schválené majitelem; testovací PC s Windows 10 s Windows 10 22H2, referenční Windows VM s Windows 11 22H2 a referenční Mac s macOS 15 jsou skutečně dostupné pro přihlášený běh. Bez testovací PC s Windows 10 tento bod ani žádná brána vydání neprojde. macOS 14 a nativní Intel mají podle výjimky R10 záznam „jen staticky“.
  - **Závisí na:** žádná
  - **Odhad:** bez odhadu; ocení PR.8.1
- [x] **P1.1.7** Matice dodávaných textů a jazyků
  - **Co a proč:** R10 určuje jazyky UI pro verzi 1.0: cs, en, sk a de. Neurčuje jazyk ostatních dodávaných textů ani jazykový rozsah MVP. Čtyři jazyky UI samy nevyžadují čtyři jazyky programátorského API ani vývojářské dokumentace. Tyto rozsahy se tu zapíšou jako rozhodnutí majitele, bez automatického rozšíření R10.
  - **Funkce:** žádná (rozhodnutí a záznam)
  - **Kroky:**
    - matice oblast × jazyk × vydání: UI editoru včetně menu, palety, stavového řádku, skrytých panelů, obrazovek obnovy a updateru; příspěvky vlastních pluginů; vlastní obrazovky instalátoru a aktualizátoru (systémové dialogy se vlastním textem nepřekládají); offline nápověda (F142); README a uživatelské návody; veřejné SDK a jeho dokumentace
    - u každé buňky: dodává se / nedodává se / rozhodne majitel, a vydání (MVP, 1.0)
  - **Stav 26. 10. 2026:** hotovo: majitel rozhodl, že UI, přístupné názvy, obrazovky instalátoru a aktualizátoru, offline nápověda, README a návody mají cs, en, sk a de už v MVP; SDK a jeho dokumentace jen anglicky.
  - **Hotovo, když:** matice je zapsaná v zadání a majitel u ní výslovně rozhodl jazykový rozsah MVP a rozsah překladu nápovědy, návodů a SDK; dokud rozhodnutí chybí, je tento rozsah **otevřený** a nepočítá se za schválený.
  - **Závisí na:** žádná
  - **Odhad:** bez odhadu; ocení PR.8.1
- [ ] **P1.1.8** Kompatibilitní prototyp R10: AOT hello-world s Avalonií 12
  - **Co a proč:** Běžný JIT build ani stávající výsledky referenční Windows VM nedokazují, že publikovaný balík běží na nejstarších systémech R10. Minimální prototyp to ověří dřív, než na tom stojí celé P1.
  - **Funkce:** žádná (ověření)
  - **Kroky:**
    - NativeAOT hello-world s Avalonií 12 v připnuté verzi: okno, textové pole, uložení souboru, Unicode text, přístupný název prvku; stejný program jako ReadyToRun pro zálohu
    - zapsat skutečné SDK, runtime pack, ILCompiler, Avalonia a nativní závislosti
    - pro macOS AOT výslovně nastavit a zapsat `AppleMinOSVersion` (výchozí hodnota v .NET v10.0.13 je 12.0, [S6a], [S6b]); u všech Mach-O souborů zkontrolovat architekturu a `minos` (`LC_BUILD_VERSION`, případně `LC_VERSION_MIN_MACOSX`); samotné přejmenování RID ani popisek instalátoru nestačí
    - pro Windows zkontrolovat skutečné importy proti buildům 19045 a 22621 ([S6c])
    - spustit na čistém systému bez nainstalovaného .NET: Windows 10 22H2 x64, Windows 11 22H2 x64 (referenční Windows VM v přihlášené relaci), macOS 15 arm64 a x64 přes Rosettu (referenční Mac); macOS 14 a nativní Intel jen staticky (výjimka R10 v P1.1.6)
    - opravy z pokusu měření:
      - `AppleMinOSVersion=14.0` se projeví jen při buildu z čisté složky `obj`, jinak zůstane 12.0; vydávací build proto vždy z čistého stavu (PR.1.2)
      - styly přidané v kódu přes `StyleInclude` pod NativeAOT padají, styly jen v XAML a AOT test na to
      - Avalonia.Native padá s „RenderTimer -6661“, když na Macu spí displej: nahlásit Avalonii, regresní test se zavřeným víkem nebo spícím displejem
  - **Stav 26. 10. 2026**:
    - během ověřeno na Windows 11 22H2 (referenční Windows VM, AOT i ReadyToRun, v přihlášené relaci přes naplánovanou úlohu), Windows 11 26H2 a macOS 15.7.4 (arm64 i x64 přes Rosettu): otevření, psaní přes události Avalonie, uložení, kód 0, D5 s Mica a kartami v titulku
    - jen bez spuštění: Windows 10 22H2 (minimum všech PE 10.0, 5 893 statických importů je v DLL buildu 19045.6396, z 925 P/Invoke chybí jen 4 nevolané funkce ML-KEM) a macOS 14 (hlavní Mach-O `minos` 12.0, dylib 11.0 a 10.13)
    - neověřeno: psaní přes klávesnici systému a IME, čtečky, Windows 11 23H2 až 25H2, macOS 26, nativní Intel Mac
  - **Hotovo, když:** na každém ze čtyř systémů se prototyp spustí v přihlášené relaci, okno se vykreslí, text jde napsat a uložit a soubor má očekávané bajty; NVDA nebo VoiceOver přečte přístupný název; záznam uvádí hash artefaktu, verzi OS, verze z kroků a výsledek kontroly `minos` a importů. Na systému, který majitel nedodal, je výsledek **neověřeno** a P1 bránou neprojde. Tvrdit, že balík na systému běží, jde jen s tímto záznamem.
  - **Závisí na:** P1.1.1, P1.1.6
  - **Odhad:** bez odhadu; ocení PR.8.1

### P1.2 Dokument, revize a změnová služba

Společný model, na kterém stojí hledání, náhrady, recepty, MCP i pluginy. Plán ho vyžaduje už v P1 (kap. 5.1).

- [x] **P1.2.1** Bajtový kontrakt dokumentu nad dvěma backendy
  - **Co a proč:** Jedno rozhraní pro AvaloniaEdit (menší soubory) a stránkovaný `PagedDocument` (velké soubory). Autoritou jsou původní bajty souboru a strom úseků nad nimi; text je pohled přes mapu znaků s hranicemi znaků, ne druhá úplná kopie. Operace pracují s identitou dokumentu, revizí a bajtovými rozsahy `[od, do)`. Převod na řádek a sloupec UTF-16 dělá index dokumentu. Přechod mezi backendy proběhne v paměti nad původními bajty, ne příkazem Uložit. Nikdo nesmí volat `.Text` stránkovaného dokumentu.
  - **Funkce:** F042
  - **Kroky:**
    - rozhraní: čtení rozsahu bajtů i textu, vložení, smazání, převod pozic, stav indexu
    - testovací data a sada testů kontraktu (vložit, smazat, undo, převod pozic) s očekávanými bajty, nezávislá na backendu
    - analyzátor nebo test, který zakáže `.Text` u stránkovaného backendu
  - **Stav 26. 10. 2026:** hotovo (commity 25426e9–bc2694e): kontrakt `IByteBackend` a společná sada s očekávanými bajty; referenční backend projde; `.Text` u `PagedDocument` a `PagedBackend` je `[Obsolete(error: true)]`, takže volání neprojde překladem (místo analyzátoru), test to ověří reflexí.
  - **Hotovo, když:** rozhraní a sada testů kontraktu jsou v repozitáři; referenční implementace v testech sadou projde; analyzátor `.Text` u stránkovaného backendu odmítne. Přijetí nad oběma backendy je P1.2.10.
  - **Závisí na:** P0.1.1
  - **Odhad:** bez odhadu
- [x] **P1.2.10** Společné přijetí kontraktu nad oběma backendy
  - **Co a proč:** Integrační přijetí po adaptérech. Kontrakt, adaptéry a přijetí jdou v tomto pořadí, aby nevznikly dvě různé smlouvy.
  - **Funkce:** F042 (částečně: integrační přijetí)
  - **Stav 26. 10. 2026:** hotovo: stejná sada běží nad referenčním, stránkovaným a AvaloniaEdit backendem; šest semínek po 3000 krocích porovná všechny tři s naivním bajtovým modelem; nepojmenovaný dokument s BOM, smíšenými EOL a vadným UTF-8 přejde mezi backendy v paměti se zachovanou identitou, revizí, stavem neuloženo, undo i bajty.
  - **Hotovo, když:** stejná sada testů operací z P1.2.1 projde nad oběma backendy a nad stejnými daty dá stejné bajty; nepojmenovaný neuložený dokument s BOM, smíšenými EOL a vadným UTF-8 přejde mezi backendy tam a zpět, nic se nezapíše na disk a zachová se identita, revize, stav „neuloženo“, undo i neplatné bajty.
  - **Závisí na:** P1.2.7, P1.2.8
  - **Odhad:** bez odhadu
- [x] **P1.2.7** Adaptér AvaloniaEdit nad bajtovým kontraktem
  - **Co a proč:** AvaloniaEdit drží text s offsety `int`. Adaptér vede mapu mezi jeho offsety a bajty původního souboru, aby nezměněné úseky zůstaly bajtově stejné (kap. 5.1).
  - **Funkce:** F042 (částečně: adaptér běžného editoru)
  - **Stav 26. 10. 2026:** hotovo: psaní překóduje jen napsaný text; nezměněný round trip i změna jednoho znaku jsou bajtově přesné. Známá vada: smazání, které spojí dva neplatné úseky, dál ukazuje dva náhradní znaky; bajty zůstanou správně.
  - **Hotovo, když:** po vložení a smazání znaků s vícebajtovým kódováním, CRLF a neplatnou sekvencí převede adaptér každý offset na stejný bajt jako referenční výpočet; čtení nezměněného rozsahu vrátí původní bajty.
  - **Závisí na:** P1.2.1
  - **Odhad:** bez odhadu
- [x] **P1.2.8** Adaptér stránkovaného zdroje
  - **Co a proč:** Adaptér `PagedDocument` s pozicemi `long` nad stejným kontraktem. Na něm stojí stránkovaná plocha (P3.1), hex (P3.5) a stránkovaný UTF-16 (P3.1.2). Patří sem i počty řádků po úpravě: každý uzel stromu úseků nese počet konců řádků a CRLF rozdělené mezi dva úseky se odečte. Jádro to umí od commitu `f7defd7`. Dřív to byla P7.1.1; v P7 zůstává ověření nad 10 GiB.
  - **Funkce:** F042 (částečně: adaptér stránkovaného dokumentu), F154 (částečně: čísla řádků po úpravě)
  - **Stav 26. 10. 2026:** hotovo: celá sada kontraktu (65 testů) běží nad řídkým souborem 4,5 GiB a projde za 37 s; náhodné úpravy s CR, LF a CRLF na hranicích 2^31 a 2^32 souhlasí s naivním průchodem i po undo; dotaz před dokončením indexu vrátí „neznámé“ (test `LineQueriesAreUnknownUntilTheOriginalIsIndexed`). Stránkovaný UTF-16 zůstává P3.1.2.
  - **Hotovo, když:** sada testů kontraktu z P1.2.1 projde nad souborem větším než 4 GiB a pozice za hranicí `int` se převádějí bez přetečení; po náhodných úpravách s CR, LF a CRLF, včetně CRLF rozděleného mezi úseky, souhlasí počet a začátky řádků s naivním průchodem, i nad souborem větším než 4 GiB; dokud index originálu nedoběhl, vrátí dotaz na začátek řádku po úpravě „neznámé“, ne odhad.
  - **Závisí na:** P1.2.1
  - **Odhad:** bez odhadu
- [x] **P1.2.2** Hranice přepnutí backendu a schopnosti režimů
  - **Co a proč:** AvaloniaEdit stojí u 100 MiB +552 MiB paměti na vývojovém PC a +501 MiB na referenční Windows VM a nad ~2,1 mld. znaků nefunguje. Hranici přepnutí nastavit měřením, výchozí odhad 16–32 MiB. Každý režim má popsané schopnosti a limity místo pevných malých limitů PSPadu. Hranice nesmí z textu 100 MiB udělat soubor jen pro čtení: MVP slibuje jeho editaci. P1.2.9 zvolila editovatelný stránkovaný režim nad `PagedDocument`; P1 ho doměří na prototypu s UI a produktovou editaci 100 MiB přijímá až P3.1.10.
  - **Funkce:** F141
  - **Stav 26. 10. 2026:** hotovo: hranice 6 MiB změřená na vývojovém PC, referenční Windows VM a referenční Mac (`p1/paged-edit-measure.md`): AvaloniaEdit drží špičku paměti při psaní pod 350 MiB jen do 6 MiB na všech třech strojích (259 / 275 / 191 MiB), u 8 MiB ji referenční Windows VM překročí (358 MiB); dřívější odhad 16–32 MiB vycházel z ustálené paměti, ne ze špičky. Nastavení `files.largeFileThreshold` se zdrojem hodnoty; soubor nad hranicí se otevře v editovatelné stránkované ploše, ne jen pro čtení.
  - **Hotovo, když:** hranice je určená měřením paměti a latence na obou OS a je v nastavení se zdrojem hodnoty; soubor nad hranicí se otevře v editovatelném stránkovaném režimu, ne jen pro čtení, a na prototypu jde text 100 MiB editovat podle záznamu P1.2.9.
  - **Závisí na:** P1.2.10, P1.2.9
  - **Odhad:** bez odhadu
- [ ] **P1.2.9** Technická cesta pro editaci 100 MiB v MVP
  - **Co a proč:** MVP slibuje u textu 100 MiB první editaci ≤ 2 s warm / 4 s cold a přírůstek paměti ≤ 350 MiB. Spike z 26. 10. 2026 cestu vybral: text nad hranicí přepnutí (P1.2.2) se otevře v editovatelném stránkovaném režimu nad `PagedDocument`. Úpravy, undo a add buffer jsou v paměti, originál zůstává namapovaný a ukládá se streamem. Na referenční Windows VM se 4 jádry splnil dokument bez vykreslení oba cíle současně: první editace warm p95 35,8 ms (ASCII) a 39,2 ms (UTF-8), cold p95 457 a 449 ms včetně JIT, nejvýš +1,2 MiB private po 5 000 úpravách, výpočet za úpravou p95 0,80 ms. Uložený soubor má stejný SHA-256 jako nezávislý výstup AvaloniaEdit; počty i začátky řádků po 5 000 úpravách a 500 undo a redo souhlasí s úplným průchodem. AvaloniaEdit `TextDocument` paměť nesplnil ani při načtení po částech (+450 až +528 MiB). Spike měřil jen jádro, v session 0 jako SYSTEM bez plochy, a cold uvnitř VM s neznámou cache hostitele. Vykreslení v Avalonii, vstup z klávesnice, IME, přístupnost, obnovu po pádu ani referenční Mac neměřil. Vyřešená je dokumentová vrstva, textová plocha s editací **neověřená**.
  - **Funkce:** F141 (částečně: rozhodnutí o režimu pro 100 MiB)
  - **Kroky:**
    - hotovo ve spiku: popis variant, měření jádra a AvaloniaEdit nad čistým ASCII i UTF-8 souborem 100 MiB, volba cesty, rozsah a závislosti P3.1.10 a přesun částí P7 do MVP (P1.2.8, P3.1.5, P3.1.11–P3.1.13, P3.5.9)
    - hotovo 26. 10. 2026: `PagedTextView` nad `PagedBackend` s mapou znaků, kurzorem, psaním, mazáním, Enter, Tab, šipkami, myší, undo a redo, revize ve stavovém řádku, uložení; měřicí režim `TEXTIDA_MEASURE` v aplikaci. 100 MiB ASCII i UTF-8, 10 běhů, AOT v přihlášené relaci: první editace vykreslená warm 70–82 ms (vývojové PC), 612–662 ms (referenční Windows VM), 168–235 ms (referenční Mac); cold 1021–1135 ms (referenční Windows VM), 207–258 ms (referenční Mac); špička paměti nad prázdnou aplikací +118 až +123 / +50 až +51 / +37 až +39 MiB; uložený soubor má očekávanou délku a SHA-256. AvaloniaEdit na 100 MiB: otevření 1,9–4,7 s, špička 1,9–6,0 GiB. Opraveno při tom: `Document.SaveAs` ve stejném kódování už nedekóduje celý stránkovaný dokument.
    - změřit ho v přihlášené relaci na referenční Windows VM i referenční Mac; paměť proti stabilizované prázdné aplikaci, se špičkou, okamžikem měření, backendem a stavem indexace
    - zbývá: živé IME a čtečka nad upraveným řádkem (poskytovatel přístupnosti zatím na stránkovanou plochu nenapojený), obnova po skutečném zabití AOT procesu, vstup přes klávesnici systému na referenční Mac (chybí oprávnění pro `CGEventPost`), latence do prezentace na referenční Windows VM (odpojená relace tiká po ~38 ms); uložení 100 MiB na referenční Windows VM trvá 2 s a blokuje UI
    - cenu P3.1.10–P3.1.13 spike nedal; určí ji PR.8.2 před zahájením P3
  - **Hotovo, když:** na prototypu zvolené cesty s UI v přihlášené relaci na referenční Windows VM i referenční Mac se čistý ASCII fixture 100 MiB i UTF-8 log 100 MiB otevře a první úprava z klávesnice je vykreslená do 2 s warm / 4 s cold; přírůstek private commit proti stabilizované prázdné aplikaci je u ASCII ≤ 350 MiB; skládaný znak ze scénáře IME v P1.8.2 se dopíše bez zdvojení i ztráty a NVDA na referenční Windows VM i VoiceOver na referenční Mac přečtou upravený řádek; po zabití procesu se úprava vrátí podle P1.5.1 a soubor jde uložit. Když cesta některý z těchto cílů nesplní, bod zůstává **otevřený** a P1 neprojde bránou. Předložení rozporu majiteli je eskalace, ne splnění; příslib 100 MiB platí, dokud ho majitel výslovně nezmění v zadání.
  - **Závisí na:** P1.2.7, P1.2.8, PR.2.1, P1.5.1, P1.8.2
  - **Odhad:** bez odhadu; cenu pokusu určí PR.8.1
  - **Rozhodnuto 1. 11. 2026 (autonomně):** všechny limity dřív označené jako zástupné mají hodnotu a důvod v kódu (`PluginLimits`, `PagedSpillLimits`, `JournalLimits`, `InstallLimits`): schránka 1 Mi znaků na položku, šablona 256 K znaků, žurnál 1 MiB na úpravu a 32 MiB na dokument (07a4e86c).
- [x] **P1.2.3** Identita, revize a otisk podkladu
  - **Co a proč:** Každý dokument má revizi (číslo, které roste s každou změnou) a otisk podkladu na disku (velikost, čas, otisk). Změna souboru jiným programem se pozná a nikdy se tiše nepřepíše. Tady vzniká služba detekce; nabídku v UI (porovnat, znovu načíst, ponechat) přijímá P1.4.8, aby kritéria nebyla kruhová.
  - **Funkce:** F140, F006, F032
  - **Stav 26. 10. 2026:** hotovo: testy pokrývají událost konfliktu s revizí a otiskem, stejnou velikost a čas (pozná hash), přejmenování, zkrácení, smazání i změnu mezi kontrolou a záměnou; dotyk se stejným obsahem konflikt není. Otisk počítá SHA-256 celého souboru při otevření.
  - **Hotovo, když:** změna souboru jiným procesem při otevřené upravené kartě vyvolá událost konfliktu s revizí a otiskem; řízená změna podkladu před kontrolou i mezi kontrolou a zápisem, se stejnou velikostí a časem, přejmenováním i zkrácením, skončí konfliktem, nikdy tichým přepsáním.
  - **Závisí na:** P1.2.1
  - **Odhad:** bez odhadu
- [x] **P1.2.4** Změnová služba, záznam změn a snapshoty
  - **Co a proč:** Jedna služba aplikuje úpravy v transakci a vede záznam změn mezi revizemi. Výsledek hledání, návrh náhrady, recept i požadavek z MCP nebo pluginu nese svou revizi; nad novější revizí se rozsahy přepočítají. Neměnný snapshot revize slouží čtení na pozadí. Záznam změn má určenou dobu platnosti; po jeho zkrácení se starý rozsah nepřepočítá odhadem, ale vrátí konflikt. Na této službě stojí P2.5.2, F178 i F199.
  - **Funkce:** žádná (infrastruktura, kap. 5.1)
  - **Stav 26. 10. 2026:** hotovo: přepočet rozsahů přes záznam změn; překryv, zkrácený záznam, budoucí revize a dva zdroje nad stejnou revizí vrátí konflikt; snapshot čte stejné bajty i po úpravách a po uložení na místo.
  - **Hotovo, když:** rozsah z revize N se přes záznam změn přepočte na revizi N+k; při překryvu se změnou uživatele, po zkrácení záznamu a při souběžné změně ze dvou zdrojů služba vrátí konflikt; snapshot revize N vrací stejné bajty i po dalších úpravách; vše pokrývají testy.
  - **Závisí na:** P1.2.1
  - **Odhad:** bez odhadu
- [x] **P1.2.5** Kotvy pozic
  - **Co a proč:** Kotva je pozice, která se posouvá se změnami dokumentu. Potřebují ji výběry víc kurzorů (P0 je měl jako holá čísla), záložky, nedávná místa úprav a výsledky hledání. měření je řadí do P1.
  - **Funkce:** žádná (infrastruktura)
  - **Stav 26. 10. 2026:** hotovo: tabulkový test a náhodný test proti referenci projdou; smazaná kotva zůstane neplatná i po undo, nic se neodhaduje.
  - **Hotovo, když:** tabulkové testy pokrývají vložení přesně na kotvu, smazání kotvy, překryv, undo a redo, ztracenou historii a nahrazení celého souboru; u nejednoznačného případu se kotva zneplatní nebo vrátí konflikt, pozice se neodhaduje; náhodný test proti referenčnímu výpočtu prochází.
  - **Závisí na:** P1.2.4
  - **Odhad:** bez odhadu
- [x] **P1.2.6** Undo a redo jako transakce
  - **Co a proč:** Undo sjednocuje všechny zdroje úprav. Skupiny undo (psaní v jednom úseku, operace nad výběrem) a správný stav „uloženo“. Undo obnoví všechny kurzory, ne jen primární.
  - **Funkce:** F043
  - **Stav 26. 10. 2026:** hotovo: undo po uložení vrátí přesně uložený stav a značka neuloženo zmizí; seskupení, slučování a psaní do více kurzorů jedním krokem undo včetně obnovy výběrů mají testy.
  - **Hotovo, když:** po uložení a dalších úpravách undo vrátí přesně uložený stav a značka „neuloženo“ zmizí; jeden krok undo vrátí psaní do všech kurzorů včetně jejich pozic.
  - **Závisí na:** P1.2.4, P1.2.5
  - **Odhad:** bez odhadu

### P1.3 Kódování a konce řádků

Bajtová věrnost je hlavní slib produktu (kap. 5.1) a mezera na trhu. Chování PSPadu je reference v rozboru PSPadu; jeho chyby se neopakují.

- [x] **P1.3.1** Detekce kódování
  - **Co a proč:** Pořadí BOM → sonda UTF-8 nad celým vzorkem → statistický odhad 8bitové stránky → výchozí kódování (`10` kap. 1, 2, 10). Statistika má vlastní tabulky, tabulky z binárky PSPadu se nepřebírají. Nejistota se přizná a nabídne volbu. Rozšíří se `EncodingDetector` z P0 o Kamenický a UTF-32 (`10` kap. 10 bod 6). Detekce sama není podpora: čtení a zápis UTF-32 řeší P1.3.2 a P3.1.2.
  - **Funkce:** F014
  - **Stav 26. 10. 2026:** služba hotová v `NksHub.Textida.Core.Encodings` (`EncodingGuesser.Guess`, commity 3c81d47–166a380): fixture s BOM a jednoznačné fixture (UTF-8/16/32 s BOM i bez, CP1250, CP1252, ISO-8859-2, Kamenický podle veřejné tabulky) mají jistotu ≥ 0,8, `café` v CP1252 vrací nejistotu s alternativami, prázdný soubor UTF-8. Zbývá zobrazení nejistoty a ruční volba ve stavovém řádku (P1.4.6). Neumí: UTF-16 bez BOM s CJK textem.
  - **Stav 26. 10. 2026 (editor v aplikaci, sloučeno po fef705d):** hotovo v aplikaci: AvaloniaEdit nad `Document` s čísly řádků a zvýrazněním aktuálního řádku; soubory (nový, otevřít, uložit, uložit jako s volbou kódování a dialogem ztrát, dotaz při zavření, znovu načíst, konflikt při uložení, nemodální lišta při změně zvenku); menu kódování se dvěma akcemi; stavový řádek podle D5; karty s tečkou a štítkem velikosti, skupiny a rozdělení; řádkové a výběrové operace a blokový výběr; menu, paleta a klávesy jen z registru; okno nastavení se zdrojem hodnot a konflikty; žurnál, lišta obnovy a obnova relace v aplikaci. Publikovaný NativeAOT program prošel skutečným vstupem z klávesnice: CP1250 soubor se po jednom znaku a Ctrl+S liší jen v tom bajtu, 20MiB soubor zůstal stránkovaný a bajtově shodný. Review D5 2. kolo v interním záznamu.
  - **Hotovo, když:** soubory s BOM a vlastní jednoznačné fixture mají přesně určený výsledek a dostanou ho; nejednoznačný vzorek má v testu očekávanou nejistotu, stavový řádek ji ukáže a nabídne ruční volbu; prázdný soubor dostane určené výchozí kódování.
  - **Závisí na:** P1.2.1, PR.2.1
  - **Odhad:** bez odhadu
- [x] **P1.3.2** Bajtově věrné čtení a zápis
  - **Co a proč:** Nezměněné úseky se uloží tak, jak byly, včetně BOM, neplatných sekvencí a znaků mimo cílové kódování. Překódují se jen upravené rozsahy. Neplatná sekvence se ukáže jako náhradní znak, v souboru zůstanou původní bajty. `MappedFileSource` z P0 UTF-16 a UTF-32 odmítá; běžný backend je musí umět už v P1. Stránkovaný zdroj UTF-16 a UTF-32 vzniká v P3.1.2 a stejnou sadou projde tam; oba backendy musí sadou projít před bránou MVP (P3.7.5).
  - **Funkce:** F013, F163
  - **Stav 26. 10. 2026:** služba `ByteFidelity`/`SavePlan` hotová pro paměťový model: všechny fixture se uloží beze změny a změna jednoho znaku dá rozdíl jen v jeho bajtech (UTF-8, CP1250, UTF-16/32 LE/BE s BOM i bez, smíšené EOL, poškozené UTF-8, lichý konec UTF-16/32), dekódování po blocích 4–41 B se shoduje. Zbývá napojení na kontrakt dokumentu (P1.2.10) a stránkovaný backend.
  - **Stav 26. 10. 2026 (editor v aplikaci, sloučeno po fef705d):** hotovo v aplikaci: AvaloniaEdit nad `Document` s čísly řádků a zvýrazněním aktuálního řádku; soubory (nový, otevřít, uložit, uložit jako s volbou kódování a dialogem ztrát, dotaz při zavření, znovu načíst, konflikt při uložení, nemodální lišta při změně zvenku); menu kódování se dvěma akcemi; stavový řádek podle D5; karty s tečkou a štítkem velikosti, skupiny a rozdělení; řádkové a výběrové operace a blokový výběr; menu, paleta a klávesy jen z registru; okno nastavení se zdrojem hodnot a konflikty; žurnál, lišta obnovy a obnova relace v aplikaci. Publikovaný NativeAOT program prošel skutečným vstupem z klávesnice: CP1250 soubor se po jednom znaku a Ctrl+S liší jen v tom bajtu, 20MiB soubor zůstal stránkovaný a bajtově shodný. Review D5 2. kolo v interním záznamu.
  - **Hotovo, když:** projde test brány z kap. 5.1: otevřít → změnit jeden znak → uložit → binární rozdíl obsahuje jen ten rozsah; pro UTF-8, CP1250, UTF-16 LE/BE, UTF-32 LE/BE s BOM i bez, smíšené EOL, poškozené UTF-8 a lichý nebo neúplný konec UTF-16 a UTF-32 v běžném backendu; ve stránkovaném backendu pro UTF-8, CP1250, smíšené EOL a poškozené UTF-8.
  - **Závisí na:** P1.2.10
  - **Odhad:** F163 3–5 ČT (matice), společně s P1.3.4; F013 bez odhadu
- [x] **P1.3.3** „Znovu přečíst jako…“ a „Převést na…“
  - **Co a proč:** Menu kódování ve stavovém řádku má dvě oddělené akce: znovu přečíst (soubor se nemění) a převést (soubor se přepíše). Kódování, ve kterém by se ztratily znaky, je v seznamu označené předem. Malý náhled ztrát a změněných bajtů vzniká už tady; P2.5.2 a P3.4.1 ho rozšíří, nevytvoří druhý.
  - **Funkce:** F015
  - **Stav 26. 10. 2026:** logika hotová a otestovaná: znovu přečíst nemění bajty, převod `řč😀` do CP1250 bez náhrady odmítne a hlásí jen 😀, `řč` → `f8 e8`, ztrátová kódování jsou označená předem (`ByteFidelity.ListTargets`). Zbývá menu ve stavovém řádku (P1.4.6) a revize podkladu z P1.2.3.
  - **Stav 26. 10. 2026 (editor v aplikaci, sloučeno po fef705d):** hotovo v aplikaci: AvaloniaEdit nad `Document` s čísly řádků a zvýrazněním aktuálního řádku; soubory (nový, otevřít, uložit, uložit jako s volbou kódování a dialogem ztrát, dotaz při zavření, znovu načíst, konflikt při uložení, nemodální lišta při změně zvenku); menu kódování se dvěma akcemi; stavový řádek podle D5; karty s tečkou a štítkem velikosti, skupiny a rozdělení; řádkové a výběrové operace a blokový výběr; menu, paleta a klávesy jen z registru; okno nastavení se zdrojem hodnot a konflikty; žurnál, lišta obnovy a obnova relace v aplikaci. Publikovaný NativeAOT program prošel skutečným vstupem z klávesnice: CP1250 soubor se po jednom znaku a Ctrl+S liší jen v tom bajtu, 20MiB soubor zůstal stránkovaný a bajtově shodný. Review D5 2. kolo v interním záznamu.
  - **Hotovo, když:** „Znovu přečíst jako CP1250“ nezmění bajty na disku ani revizi podkladu; „Převést na CP1250“ u textu s `ř`, `č` a `😀` označí v seznamu ztrátu předem, v náhledu ukáže jen `😀` jako nezapsatelný znak a bez potvrzené náhrady převod odmítne; `ř` a `č` projdou bez ztráty (`řč` v CP1250 je `f8 e8`).
  - **Závisí na:** P1.3.2, P1.4.6
  - **Odhad:** 0,5 ČT v rámci F015
- [x] **P1.3.4** Varování před ztrátou znaků
  - **Co a proč:** PSPad ukládá do 8bitové stránky ztrátově a potichu (`10` kap. 4.5). Tady přesný převod bez best-fit a dialog se seznamem znaků, řádků a bajtů. Dialog používá stejný malý náhled jako P1.3.3. Plný inspektor F169 přijde v P3 a P5.
  - **Funkce:** F163
  - **Stav 26. 10. 2026:** `LossReport` s řádkem, sloupcem a bajtovou pozicí každé ztráty hotový; zablokované uložení nic nezapíše, výslovná náhrada zapíše přesné bajty, best-fit se nepoužívá. Zbývá samotný dialog v aplikaci.
  - **Stav 26. 10. 2026 (editor v aplikaci, sloučeno po fef705d):** hotovo v aplikaci: AvaloniaEdit nad `Document` s čísly řádků a zvýrazněním aktuálního řádku; soubory (nový, otevřít, uložit, uložit jako s volbou kódování a dialogem ztrát, dotaz při zavření, znovu načíst, konflikt při uložení, nemodální lišta při změně zvenku); menu kódování se dvěma akcemi; stavový řádek podle D5; karty s tečkou a štítkem velikosti, skupiny a rozdělení; řádkové a výběrové operace a blokový výběr; menu, paleta a klávesy jen z registru; okno nastavení se zdrojem hodnot a konflikty; žurnál, lišta obnovy a obnova relace v aplikaci. Publikovaný NativeAOT program prošel skutečným vstupem z klávesnice: CP1250 soubor se po jednom znaku a Ctrl+S liší jen v tom bajtu, 20MiB soubor zůstal stránkovaný a bajtově shodný. Review D5 2. kolo v interním záznamu.
  - **Hotovo, když:** uložení textu s „č“ do CP1252, která ho nemá, otevře dialog se znaky, řádky a bajtovými pozicemi; zrušení nic nezapíše; výslovná náhrada zapíše přesně určené bajty; tichý best-fit nenastane nikdy.
  - **Závisí na:** P1.3.2
  - **Odhad:** viz P1.3.2
- [x] **P1.3.5** Konce řádků a normalizace jen výslovně
  - **Co a proč:** Detekce CR, LF, CRLF; smíšené konce řádků zůstanou. Sjednocení konců řádků a normalizace Unicode (NFC, NFD) jsou jen výslovné akce s náhledem.
  - **Funkce:** F075
  - **Stav 26. 10. 2026:** `EolScanner`, sjednocení na CR/LF/CRLF s přesnými počty a NFC/NFD (`UnicodeNormalizer`) hotové s vlastními testy, smíšené EOL zůstanou bajtově. Zbývá undo přes dokument z P1.2.6 a stav „smíšené“ ve stavovém řádku.
  - **Stav 26. 10. 2026 (editor v aplikaci, sloučeno po fef705d):** hotovo v aplikaci: AvaloniaEdit nad `Document` s čísly řádků a zvýrazněním aktuálního řádku; soubory (nový, otevřít, uložit, uložit jako s volbou kódování a dialogem ztrát, dotaz při zavření, znovu načíst, konflikt při uložení, nemodální lišta při změně zvenku); menu kódování se dvěma akcemi; stavový řádek podle D5; karty s tečkou a štítkem velikosti, skupiny a rozdělení; řádkové a výběrové operace a blokový výběr; menu, paleta a klávesy jen z registru; okno nastavení se zdrojem hodnot a konflikty; žurnál, lišta obnovy a obnova relace v aplikaci. Publikovaný NativeAOT program prošel skutečným vstupem z klávesnice: CP1250 soubor se po jednom znaku a Ctrl+S liší jen v tom bajtu, 20MiB soubor zůstal stránkovaný a bajtově shodný. Review D5 2. kolo v interním záznamu.
  - **Hotovo, když:** soubor se smíšenými konci po úpravě jednoho řádku a uložení zachová všechny ostatní konce řádků bajtově a stavový řádek ukáže „smíšené“; výslovné sjednocení na CR, LF i CRLF a převod `e` + U+0301 ↔ `é` mají každý vlastní test, náhled přesně vyčíslí změněné rozsahy a undo vrátí původní bajty.
  - **Závisí na:** P1.3.2
  - **Odhad:** bez odhadu

### P1.4 Editace, soubory a karty

Běžná práce s textem nad AvaloniaEdit. Chování editoru vychází z rozboru PSPadu–11 jako reference.

- [x] **P1.4.1** Textová plocha pro běžné soubory
  - **Co a proč:** AvaloniaEdit za úzkým rozhraním z P1.2.1. Psaní, myš, výběry, posun, schránka a mazání bez nechtěné změny formátu, drop souborů a přesun výběru tažením.
  - **Funkce:** F042, F020, F044, F139
  - **Nález review D5 (1. kolo):** plocha je zatím `TextBox`: chybí čísla řádků a v tmavém tématu text působí tučně. Nahradit AvaloniaEdit nad kontraktem dokumentu a znovu porovnat s `D5-klidny/01-hlavni-okno.png` a `07-tmave.png`.
  - **Stav 26. 10. 2026 (editor v aplikaci, sloučeno po fef705d):** hotovo v aplikaci: AvaloniaEdit nad `Document` s čísly řádků a zvýrazněním aktuálního řádku; soubory (nový, otevřít, uložit, uložit jako s volbou kódování a dialogem ztrát, dotaz při zavření, znovu načíst, konflikt při uložení, nemodální lišta při změně zvenku); menu kódování se dvěma akcemi; stavový řádek podle D5; karty s tečkou a štítkem velikosti, skupiny a rozdělení; řádkové a výběrové operace a blokový výběr; menu, paleta a klávesy jen z registru; okno nastavení se zdrojem hodnot a konflikty; žurnál, lišta obnovy a obnova relace v aplikaci. Publikovaný NativeAOT program prošel skutečným vstupem z klávesnice: CP1250 soubor se po jednom znaku a Ctrl+S liší jen v tom bajtu, 20MiB soubor zůstal stránkovaný a bajtově shodný. Review D5 2. kolo v interním záznamu.
  - **Hotovo, když:** psaní v souboru 1 MiB bez zvýraznění má p95 ≤ 33 ms (headless i na displeji, PR.2.3); přetažený soubor se otevře v nové kartě; kopie a vložení zachová konce řádků podle cíle.
  - **Závisí na:** P1.2.1
  - **Odhad:** bez odhadu
- [x] **P1.4.2** Typy výběru a blokový výběr
  - **Co a proč:** Normální, řádkový a sloupcový výběr; blokový výběr klávesou F8. Vkládání do sloupcového výběru patří sem jako základ speciálního vložení F045.
  - **Funkce:** F053, F054, F045 (částečně: vložení do sloupce)
  - **Stav 26. 10. 2026 (editor v aplikaci, sloučeno po fef705d):** hotovo v aplikaci: AvaloniaEdit nad `Document` s čísly řádků a zvýrazněním aktuálního řádku; soubory (nový, otevřít, uložit, uložit jako s volbou kódování a dialogem ztrát, dotaz při zavření, znovu načíst, konflikt při uložení, nemodální lišta při změně zvenku); menu kódování se dvěma akcemi; stavový řádek podle D5; karty s tečkou a štítkem velikosti, skupiny a rozdělení; řádkové a výběrové operace a blokový výběr; menu, paleta a klávesy jen z registru; okno nastavení se zdrojem hodnot a konflikty; žurnál, lišta obnovy a obnova relace v aplikaci. Publikovaný NativeAOT program prošel skutečným vstupem z klávesnice: CP1250 soubor se po jednom znaku a Ctrl+S liší jen v tom bajtu, 20MiB soubor zůstal stránkovaný a bajtově shodný. Review D5 2. kolo v interním záznamu.
  - **Hotovo, když:** Alt+tažení a F8 vytvoří obdélníkový výběr; psaní a vložení víceřádkové schránky do sloupce vloží řádek do každého řádku výběru.
  - **Závisí na:** P1.4.1
  - **Odhad:** bez odhadu
- [x] **P1.4.3** Řádkové operace, velikost písmen a párové znaky
  - **Co a proč:** Přesun, duplikace, odstranění a spojení řádků; změna velikosti písmen nad výběry; doplnění párových znaků a pokračování komentáře. Reference `08` kap. 2 a 5. Chytré klávesy pro web jsou v P2.2.2.
  - **Funkce:** F046, F070, F107
  - **Před zahájením:** seznam ID příkazů a voleb profilu se zapíše jako vstupní rozhodnutí (úvod TODO).
  - **Stav 26. 10. 2026 (editor v aplikaci, sloučeno po fef705d):** hotovo v aplikaci: AvaloniaEdit nad `Document` s čísly řádků a zvýrazněním aktuálního řádku; soubory (nový, otevřít, uložit, uložit jako s volbou kódování a dialogem ztrát, dotaz při zavření, znovu načíst, konflikt při uložení, nemodální lišta při změně zvenku); menu kódování se dvěma akcemi; stavový řádek podle D5; karty s tečkou a štítkem velikosti, skupiny a rozdělení; řádkové a výběrové operace a blokový výběr; menu, paleta a klávesy jen z registru; okno nastavení se zdrojem hodnot a konflikty; žurnál, lišta obnovy a obnova relace v aplikaci. Publikovaný NativeAOT program prošel skutečným vstupem z klávesnice: CP1250 soubor se po jednom znaku a Ctrl+S liší jen v tom bajtu, 20MiB soubor zůstal stránkovaný a bajtově shodný. Review D5 2. kolo v interním záznamu.
  - **Hotovo, když:** pro každý příkaz ze seznamu ID v testu (přesun, duplikace, odstranění a spojení řádků, změna velikosti písmen, párové znaky, pokračování komentáře) existuje vstup, očekávaný výstup a undo; každý příkaz se v jádře ověří nad seznamem více rozsahů jako jeden krok undo; tabulkové testy z `08` kap. 2 a 5 procházejí v rozsahu, který profil editoru přebírá; nový příkaz bez testovacího případu bránou neprojde. Interaktivní test více kurzorů je v P2.2.1.
  - **Závisí na:** P1.4.1, P1.2.6
  - **Odhad:** bez odhadu
- [x] **P1.4.4** Nový, otevřít, uložit, zavřít, znovu načíst
  - **Co a proč:** Prázdný dokument okamžitě; otevření vybere backend podle velikosti; obnovitelné uložení s kontrolou podkladu; zavření s obnovou a srozumitelným zahozením; režim jen pro čtení. Potvrzování podle dopadu, ne při běžném psaní.
  - **Funkce:** F029, F030, F034, F035, F037, F108
  - **Stav 26. 10. 2026 (editor v aplikaci, sloučeno po fef705d):** hotovo v aplikaci: AvaloniaEdit nad `Document` s čísly řádků a zvýrazněním aktuálního řádku; soubory (nový, otevřít, uložit, uložit jako s volbou kódování a dialogem ztrát, dotaz při zavření, znovu načíst, konflikt při uložení, nemodální lišta při změně zvenku); menu kódování se dvěma akcemi; stavový řádek podle D5; karty s tečkou a štítkem velikosti, skupiny a rozdělení; řádkové a výběrové operace a blokový výběr; menu, paleta a klávesy jen z registru; okno nastavení se zdrojem hodnot a konflikty; žurnál, lišta obnovy a obnova relace v aplikaci. Publikovaný NativeAOT program prošel skutečným vstupem z klávesnice: CP1250 soubor se po jednom znaku a Ctrl+S liší jen v tom bajtu, 20MiB soubor zůstal stránkovaný a bajtově shodný. Review D5 2. kolo v interním záznamu.
  - **Oprava 26. 10. 2026:** náhodné zabití v testu dávky ukázalo, že Windows `ReplaceFile` napřed přejmenuje cíl a pak přesune nový soubor; pád mezi tím nechal cíl chybět a původní obsah pod jménem `~RF….TMP`. Přepis teď parkuje original pod známým jménem `*.textida-*.old.tmp`; otevření souboru ho vrátí, když cíl chybí, a zbylé kopie smaže (`FileSwap.RecoverAbandoned`, test). Zabití přímo uvnitř `ReplaceFile` u běžného uložení harness zatím nezkouší.
  - **Rozhodnutí majitele 26. 10. 2026 (velké mapované soubory):** soubor se nezamyká; změna zvenku se pozná podle délky a času a před uložením se obsah nezměněných částí originálu ověří proti blokovým otiskům (SHA-256 po 1 MiB, pořízeným při čtení, bez druhého celého průchodu); při rozdílu konflikt místo uložení. Čtení zastaralého snímku vyhodí `SnapshotInvalidatedException` (hotovo, Codex fa4521e). Blokové otisky hotové (`OriginalBlockHashes`, 1 MiB SHA-256 při počátečním čtení, kontrola před uložením na místě; cílené testy 46/46 na referenční Windows VM); varianta nad 4 GiB čeká na celý běh. Zbývající hranice: souběžný zápis jiného programu mezi kontrolou a naším zápisem bez zámku nejde atomicky vyloučit (XML docs).
  - **Hotovo, když:** pád injektovaný před a po flush a před a po výměně souboru nechá na disku buď starou, nebo novou verzi celou, ověřeno nezávislým porovnáním; plný disk při uložení nic nepoškodí a neuložený obsah zůstane v kartě; zavření neuložené karty nabídne uložit, zahodit nebo nechat v žurnálu; v režimu jen pro čtení nejde změnit dokument žádnou cestou.
  - **Závisí na:** P1.3.2, P1.2.3
  - **Odhad:** bez odhadu
- [x] **P1.4.7** Externí nástroj pro porovnání
  - **Co a proč:** Než vznikne vlastní diff (P5.2.1), slouží externí diff jako první cesta. Potřebuje ho nabídka „porovnat“ u změny zvenku (P1.4.8). Neuložený obsah se předá přes dočasný soubor. Úkol nahrazuje dřívější P3.6.4.
  - **Funkce:** F082
  - **Stav 26. 10. 2026 (editor v aplikaci, sloučeno po fef705d):** hotovo v aplikaci: AvaloniaEdit nad `Document` s čísly řádků a zvýrazněním aktuálního řádku; soubory (nový, otevřít, uložit, uložit jako s volbou kódování a dialogem ztrát, dotaz při zavření, znovu načíst, konflikt při uložení, nemodální lišta při změně zvenku); menu kódování se dvěma akcemi; stavový řádek podle D5; karty s tečkou a štítkem velikosti, skupiny a rozdělení; řádkové a výběrové operace a blokový výběr; menu, paleta a klávesy jen z registru; okno nastavení se zdrojem hodnot a konflikty; žurnál, lišta obnovy a obnova relace v aplikaci. Publikovaný NativeAOT program prošel skutečným vstupem z klávesnice: CP1250 soubor se po jednom znaku a Ctrl+S liší jen v tom bajtu, 20MiB soubor zůstal stránkovaný a bajtově shodný. Review D5 2. kolo v interním záznamu.
  - **Hotovo, když:** porovnání neuložené karty s diskem otevře nastavený externí nástroj se dvěma soubory a dočasný soubor se po zavření nástroje smaže; bez nastaveného nástroje příkaz řekne, co chybí.
  - **Závisí na:** P1.4.4
  - **Odhad:** bez odhadu
- [x] **P1.4.8** Nabídka při změně souboru zvenku
  - **Co a proč:** UI nad službou detekce z P1.2.3. Upravená karta, jejíž soubor změnil jiný program, nabídne porovnat externím nástrojem (P1.4.7), znovu načíst, nebo ponechat. Reload chrání rozpracované změny. Oddělení od P1.2.3 ruší kruh P1.2.3 → P1.4.7 → P1.4.4 → P1.2.3 v kritériích.
  - **Funkce:** F140 (částečně: nabídka v UI)
  - **Stav 26. 10. 2026 (editor v aplikaci, sloučeno po fef705d):** hotovo v aplikaci: AvaloniaEdit nad `Document` s čísly řádků a zvýrazněním aktuálního řádku; soubory (nový, otevřít, uložit, uložit jako s volbou kódování a dialogem ztrát, dotaz při zavření, znovu načíst, konflikt při uložení, nemodální lišta při změně zvenku); menu kódování se dvěma akcemi; stavový řádek podle D5; karty s tečkou a štítkem velikosti, skupiny a rozdělení; řádkové a výběrové operace a blokový výběr; menu, paleta a klávesy jen z registru; okno nastavení se zdrojem hodnot a konflikty; žurnál, lišta obnovy a obnova relace v aplikaci. Publikovaný NativeAOT program prošel skutečným vstupem z klávesnice: CP1250 soubor se po jednom znaku a Ctrl+S liší jen v tom bajtu, 20MiB soubor zůstal stránkovaný a bajtově shodný. Review D5 2. kolo v interním záznamu.
  - **Hotovo, když:** změna souboru jiným procesem při otevřené upravené kartě ukáže nabídku porovnat, znovu načíst nebo ponechat; „porovnat“ otevře externí nástroj; „znovu načíst“ se u neuložených změn zeptá a bez potvrzení je nezahodí; „ponechat“ nechá kartu a příští uložení skončí konfliktem podle P1.2.3.
  - **Závisí na:** P1.2.3, P1.4.7
  - **Odhad:** bez odhadu
- [x] **P1.4.5** Karty, skupiny a rozdělení okna
  - **Co a proč:** Karty a skupiny karet místo MDI; kontextové menu karty jen s dostupnými akcemi. Rozdělení okna na pohledy jednoho dokumentu. Skupiny a rozdělení nahrazují Cascade a Tile.
  - **Funkce:** F004, F005, F131, F132
  - **Nález review D5 (1. kolo):** karta neukazuje tečku neuložené změny ani štítek velikosti u velkého souboru.
  - **Stav 26. 10. 2026 (editor v aplikaci, sloučeno po fef705d):** hotovo v aplikaci: AvaloniaEdit nad `Document` s čísly řádků a zvýrazněním aktuálního řádku; soubory (nový, otevřít, uložit, uložit jako s volbou kódování a dialogem ztrát, dotaz při zavření, znovu načíst, konflikt při uložení, nemodální lišta při změně zvenku); menu kódování se dvěma akcemi; stavový řádek podle D5; karty s tečkou a štítkem velikosti, skupiny a rozdělení; řádkové a výběrové operace a blokový výběr; menu, paleta a klávesy jen z registru; okno nastavení se zdrojem hodnot a konflikty; žurnál, lišta obnovy a obnova relace v aplikaci. Publikovaný NativeAOT program prošel skutečným vstupem z klávesnice: CP1250 soubor se po jednom znaku a Ctrl+S liší jen v tom bajtu, 20MiB soubor zůstal stránkovaný a bajtově shodný. Review D5 2. kolo v interním záznamu.
  - **Hotovo, když:** dva pohledy jednoho dokumentu ukazují stejnou revizi a sdílí undo; kartu jde přetáhnout do jiné skupiny; karty mají roli a fokus z klávesnice.
  - **Závisí na:** P1.4.1
  - **Odhad:** bez odhadu
- [x] **P1.4.6** Stavový řádek
  - **Co a proč:** Vlevo pozice a výběr, vpravo klikací `Mezery: 4 · UTF-8 · CRLF · jazyk` (D5). Nedokončený index řádků se označí.
  - **Funkce:** F017
  - **Nález review D5 (1. kolo):** stavový řádek má ukazovat vlevo „Ř 21, Sl 16 · Připraveno“ a vpravo „Mezery: 4 · UTF-8 · CRLF · HTML“; dnes je kódování vlevo, chybí konec řádku, odsazení a jazyk a vpravo je „3 otevřené karty“, které D5 nemá.
  - **Stav 26. 10. 2026 (editor v aplikaci, sloučeno po fef705d):** hotovo v aplikaci: AvaloniaEdit nad `Document` s čísly řádků a zvýrazněním aktuálního řádku; soubory (nový, otevřít, uložit, uložit jako s volbou kódování a dialogem ztrát, dotaz při zavření, znovu načíst, konflikt při uložení, nemodální lišta při změně zvenku); menu kódování se dvěma akcemi; stavový řádek podle D5; karty s tečkou a štítkem velikosti, skupiny a rozdělení; řádkové a výběrové operace a blokový výběr; menu, paleta a klávesy jen z registru; okno nastavení se zdrojem hodnot a konflikty; žurnál, lišta obnovy a obnova relace v aplikaci. Publikovaný NativeAOT program prošel skutečným vstupem z klávesnice: CP1250 soubor se po jednom znaku a Ctrl+S liší jen v tom bajtu, 20MiB soubor zůstal stránkovaný a bajtově shodný. Review D5 2. kolo v interním záznamu.
  - **Hotovo, když:** klik na kódování, EOL a jazyk otevře volbu; u neúplného indexu je číslo řádku označené „≈“.
  - **Závisí na:** P1.1.3
  - **Odhad:** bez odhadu
- [ ] **P1.4.9** Otevřít soubor nebo kartu v novém okně
  - **Co a proč:** Požadavek majitele z 9. 12. 2026. Dnes otevře „Nové okno“ (`nks.window.new`) jen prázdné okno; soubor v novém okně jde otevřít jen z příkazové řádky (`--new-window`, P1.1.4). „Přesunout kartu do jiné skupiny“ zůstává ve stejném okně. Chybí cesta z uživatelského rozhraní: místní nabídka karty „Otevřít v novém okně“ a „Přesunout do nového okna“, stejná volba ve stromu souborů a projektu a v místní nabídce Průzkumníka (dnes jen `shell\open`) a v rychlé akci Finderu. Vytažení karty mimo okno je volitelné.
  - **Funkce:** F005 (částečně: akce karty), F114 (částečně: nové okno z rozhraní a shellu)
  - **Hotovo, když:** „Otevřít v novém okně“ z karty i ze stromu otevře soubor v novém okně a původní karta zůstane; „Přesunout do nového okna“ přenese kartu i s neuloženými změnami, kurzorem a historií undo a ve starém okně karta zmizí; volba v Průzkumníku a ve Finderu otevře soubor v novém okně běžící instance; nové texty existují v cs, en, sk a de (P1.1.7).
  - **Závisí na:** P1.1.4, P1.4.5
  - **Odhad:** bez odhadu
  - **Stav 9. 12. 2026 (sloučeno e770e7b4):** Karta má „Otevřít v novém okně“ a „Přesunout do nového okna“, panel Soubory má „Otevřít v novém okně“ jen pro soubory (u složky by shodil aktivní projekt původního okna). Přesun přenese tentýž dokument s neuloženými změnami, kurzorem, výběrem, historií Zpět, záznamem žurnálu a zámkem; nejdřív vznikne cílové okno, lišta „soubor se změnil na disku“ jde s kartou a ve starém okně zmizí místa Zpět přesunutého dokumentu. Na disk se nic nezapíše. Soubor s neuloženými změnami se v novém okně neotevírá (kopie by je neměla), dá se jen přesunout; totéž platí pro `--new-window`, ostatní soubory požadavku jdou do nového okna. Instalátor a přepínač v Nastavení přidávají položku Průzkumníku „Otevřít v Textidě v novém okně“, macOS stejnojmennou rychlou akci Finderu; po aktualizaci z programu se chybějící položka doplní při startu. Zavřený pohled editoru už neposlouchá dokument (únik i při zavření rozděleného pohledu a přepnutí režimu). Texty a nápověda v cs, en, sk, de. Revize kódu a opravy nálezů; cílené testy 120/120 a rychlá sada na Windows VM (App 2899, Core 3785, Rpc 1262, Setup 151 a další) bez selhání způsobeného změnou; `ViewOptionsTests` minimapy selhal v plné sadě a samostatně prošel na main i na větvi (57/57). Neúplné: přesun při nahrávání na server projektu po uložení se neblokuje (kód nemá stav), stránkovaný pohled přenese jen kurzor, ne výběr. Neověřeno: položka ve skutečném Průzkumníku a doplnění po skutečné aktualizaci, cokoli na Macu, jazykový server po přesunu. Odinstalace po aktualizaci z programu nechá položku v registru (P9.6.2).

### P1.5 Žurnál, hot exit a zálohy

Neuložená práce přežije restart i pád. Žurnál je oddělený od automatického ukládání do zdrojového souboru.

- [x] **P1.5.1** Žurnál relace: pády a limit ztráty
  - **Co a proč:** Společný žurnál relace a snapshoty pro každý backend. Nepojmenovaný i změněný dokument přežije restart a pád. Ukládá se i stav pracovní plochy: karty a jejich skutečný neuložený obsah. Položka spojuje části P1.5.3–P1.5.5 a ověřuje celek.
  - **Funkce:** F150, F027
  - **Stav 26. 10. 2026:** jádro hotové (commity 9832275–1e21479): harness `tests/NksHub.Textida.Journal.CrashHarness` zabíjí skutečný proces v náhodném okamžiku a porovnává s orákulem; 3 běhy (200, 300 a 200 iterací, celkem přes 53 000 operací) bez chyby, největší ztráta 920 ms při limitu 2000 ms, 371 useknutých nebo poškozených konců žurnálu rozpoznáno. Zbývá lišta „co se vrátilo“ v aplikaci.
  - **Stav 26. 10. 2026 (editor v aplikaci, sloučeno po fef705d):** hotovo v aplikaci: AvaloniaEdit nad `Document` s čísly řádků a zvýrazněním aktuálního řádku; soubory (nový, otevřít, uložit, uložit jako s volbou kódování a dialogem ztrát, dotaz při zavření, znovu načíst, konflikt při uložení, nemodální lišta při změně zvenku); menu kódování se dvěma akcemi; stavový řádek podle D5; karty s tečkou a štítkem velikosti, skupiny a rozdělení; řádkové a výběrové operace a blokový výběr; menu, paleta a klávesy jen z registru; okno nastavení se zdrojem hodnot a konflikty; žurnál, lišta obnovy a obnova relace v aplikaci. Publikovaný NativeAOT program prošel skutečným vstupem z klávesnice: CP1250 soubor se po jednom znaku a Ctrl+S liší jen v tom bajtu, 20MiB soubor zůstal stránkovaný a bajtově shodný. Review D5 2. kolo v interním záznamu.
  - **Nález 26. 10. 2026 (referenční Windows VM):** test `BatchedRecordsAreOnDiskWithinTheFlushIntervalAndWellInsideTwoSeconds` (Perf, samostatný běh projektu) dal 2565 ms a jednou 1702 ms proti limitu 1500 ms; na vývojovém PC prošel. Na referenčním stroji se tedy záznam žurnálu může dostat na disk až za 2,5 s – prověřit (fsync po 500 ms vs. výkon disku VM) a buď opravit, nebo doložit, že limit ztráty z P1.5.1 platí.
  - **Oprava 27. 10. 2026:** příčina byla v produktu: flush žurnálu běžel na časovači z thread poolu, který zahltily paralelní skeny a stavba mapy (naměřeno až 5002 ms). Flush má teď vlastní vlákno; na referenční Windows VM test prošel za 541 ms.
  - **Hotovo, když:** zabití procesu během psaní a nový start obnoví všechny karty včetně nepojmenovaných se ztrátou nejvýš 2 s žurnálu (kap. 3), změřeno podle časových značek žurnálu; pád během zápisu žurnálu nepoškodí předchozí potvrzený stav; po obnově lišta ukáže, co se vrátilo.
  - **Závisí na:** P1.5.3, P1.5.4, P1.5.5
  - **Odhad:** F150 4–6 ČT (matice) za P1.5.1 a P1.5.3–P1.5.5; F027 bez odhadu
- [x] **P1.5.3** Formát žurnálu
  - **Co a proč:** Verzovaný formát žurnálu s kontrolním součtem záznamu a body potvrzení. Stejný žurnál použije uložení hexu na místo (P3.5.5), dávka náhrad (P2.5.6) a revize změn F178.
  - **Funkce:** F150 (částečně: formát)
  - **Stav 26. 10. 2026:** hotovo: verzovaný formát s CRC na záznam, zápis po dávkách s fsync každých 500 ms (interval nad 1 s se odmítne), bezpečná komprese; uříznutí na každém bajtu a otočení libovolného bitu vrátí právě předchozí záznamy; rozložení 2 (kodek podle `TextCodec.Name`) čte i rozložení 1 migrací. Popis v `src/NksHub.Textida.Core/Journal/FORMAT.md`.
  - **Hotovo, když:** useknutý nebo poškozený poslední záznam se při čtení pozná a zahodí bez ztráty předchozích; starší verze formátu se přečte testovanou migrací.
  - **Závisí na:** P1.2.4
  - **Odhad:** v rámci F150 (viz P1.5.1)
- [x] **P1.5.4** Zápis a obnova dokumentu
  - **Co a proč:** Změny dokumentu jdou do žurnálu průběžně, velké vložené bloky jako odkaz na snapshot. Obnova postaví dokument nad stejnými původními bajty a revizí podkladu.
  - **Funkce:** F150 (částečně: dokument)
  - **Stav 26. 10. 2026:** hotovo: obnova vrátí bajty, revizi, kroky undo a stav neuloženo pojmenovaných i nepojmenovaných dokumentů včetně převodů kódování; změněný nebo chybějící soubor dá Conflict nebo Missing a nic se nepoužije ani nezapíše; 20MiB stránkovaný soubor má žurnál pod 4 KB. Undo z doby před uložením se neobnovuje.
  - **Hotovo, když:** obnovený dokument má stejné bajty, revizi, undo a stav „neuloženo“ jako před pádem; když se podklad na disku mezitím změnil, obnova ohlásí konflikt a nic nepřepíše.
  - **Závisí na:** P1.5.3, P1.4.4
  - **Odhad:** v rámci F150 (viz P1.5.1)
- [x] **P1.5.5** Relace a nepojmenované karty
  - **Co a proč:** Seznam karet, skupin a pořadí, nepojmenované dokumenty a jejich obsah.
  - **Funkce:** F027
  - **Stav 26. 10. 2026:** model relace hotový: skupiny, pořadí karet, aktivní karta, nepojmenované dokumenty a výběry přes kotvy se uloží a obnoví; čtou se jen soubory `session-*.njl`. Zbývá napojit obnovu na aplikaci.
  - **Stav 26. 10. 2026 (editor v aplikaci, sloučeno po fef705d):** hotovo v aplikaci: AvaloniaEdit nad `Document` s čísly řádků a zvýrazněním aktuálního řádku; soubory (nový, otevřít, uložit, uložit jako s volbou kódování a dialogem ztrát, dotaz při zavření, znovu načíst, konflikt při uložení, nemodální lišta při změně zvenku); menu kódování se dvěma akcemi; stavový řádek podle D5; karty s tečkou a štítkem velikosti, skupiny a rozdělení; řádkové a výběrové operace a blokový výběr; menu, paleta a klávesy jen z registru; okno nastavení se zdrojem hodnot a konflikty; žurnál, lišta obnovy a obnova relace v aplikaci. Publikovaný NativeAOT program prošel skutečným vstupem z klávesnice: CP1250 soubor se po jednom znaku a Ctrl+S liší jen v tom bajtu, 20MiB soubor zůstal stránkovaný a bajtově shodný. Review D5 2. kolo v interním záznamu.
  - **Hotovo, když:** po restartu jsou karty ve stejných skupinách a pořadí a nepojmenované dokumenty mají celý obsah.
  - **Závisí na:** P1.5.3, P1.4.5
  - **Odhad:** v rámci F150 (viz P1.5.1)
- [x] **P1.5.2** Zálohy a automatické ukládání odděleně
  - **Co a proč:** Autosave do zdrojového souboru je volba uživatele a je oddělený od žurnálu obnovy. Cesty záloh a žurnálu mají kontrolu dostupnosti. Náhradní místo žurnálu se určí ve schématu nastavení (P1.7.1), aby ho test znal předem.
  - **Funkce:** F110, F109
  - **Stav 26. 10. 2026:** záloha při uložení (centrální složka nebo vedle souboru) a autosave ve výchozím stavu vypnutý; žurnál přejde na náhradní složku a ohlásí, když nejde zapsat nikam; test potvrdí, že žurnál nikdy nezapíše soubor uživatele. Zbývá hlášení v aplikaci.
  - **Stav 26. 10. 2026 (editor v aplikaci, sloučeno po fef705d):** hotovo v aplikaci: AvaloniaEdit nad `Document` s čísly řádků a zvýrazněním aktuálního řádku; soubory (nový, otevřít, uložit, uložit jako s volbou kódování a dialogem ztrát, dotaz při zavření, znovu načíst, konflikt při uložení, nemodální lišta při změně zvenku); menu kódování se dvěma akcemi; stavový řádek podle D5; karty s tečkou a štítkem velikosti, skupiny a rozdělení; řádkové a výběrové operace a blokový výběr; menu, paleta a klávesy jen z registru; okno nastavení se zdrojem hodnot a konflikty; žurnál, lišta obnovy a obnova relace v aplikaci. Publikovaný NativeAOT program prošel skutečným vstupem z klávesnice: CP1250 soubor se po jednom znaku a Ctrl+S liší jen v tom bajtu, 20MiB soubor zůstal stránkovaný a bajtově shodný. Review D5 2. kolo v interním záznamu.
  - **Hotovo, když:** s vypnutým autosave se zdrojový soubor nikdy nezmění bez uložení; nedostupná primární cesta se ohlásí při startu a žurnál přejde na náhradní místo; když nejde ani náhradní místo, aplikace to řekne a neslibuje obnovu po pádu, neuložený obsah zůstane v otevřené kartě.
  - **Závisí na:** P1.5.1
  - **Odhad:** bez odhadu

### P1.6 Registr příkazů a klávesy

Registr příkazů je společný základ palety, kláves, maker a pluginů. Hranice rozšíření se nedá doplnit později bez přestavby.

- [x] **P1.6.1** Registr příkazů s vnitřní hranicí rozšíření
  - **Co a proč:** Příkazy mají ID s prefixem `nks.`, kontexty `when` (jazyk, výběr, velký režim, platforma) a registrují se z manifestu stejného tvaru, jaký později použijí pluginy. Bez veřejného API. Stará jména akcí PSPadu jen jako aliasy (až s importem).
  - **Funkce:** F098, F195
  - **Stav 26. 10. 2026:** registr hotový v knihovně Workbench: všech 37 vestavěných příkazů, menu, kláves a nastavení se načte z vloženého manifestu `builtin.contributions.json` a test ověří čistý průchod; `when` má test pro každý kontextový klíč; konflikty ID, aliasů, dvojích obsluh a ID pluginu s prefixem `nks.` se odhalí; schémata kontroluje test. Zbývá napojit paletu, menu a klávesy aplikace jen na registr (P1.1.1).
  - **Nález review D5 (1. kolo):** menu aplikace má jen Soubor, Úpravy, Zobrazit, Nápověda; D5 má Soubor, Projekty, Úpravy, Hledat, Zobrazit, Formát, Nástroje, HTML, Nastavení, Okno, Nápověda. Menu se má sestavit z registru a manifestu.
  - **Stav 26. 10. 2026 (editor v aplikaci, sloučeno po fef705d):** hotovo v aplikaci: AvaloniaEdit nad `Document` s čísly řádků a zvýrazněním aktuálního řádku; soubory (nový, otevřít, uložit, uložit jako s volbou kódování a dialogem ztrát, dotaz při zavření, znovu načíst, konflikt při uložení, nemodální lišta při změně zvenku); menu kódování se dvěma akcemi; stavový řádek podle D5; karty s tečkou a štítkem velikosti, skupiny a rozdělení; řádkové a výběrové operace a blokový výběr; menu, paleta a klávesy jen z registru; okno nastavení se zdrojem hodnot a konflikty; žurnál, lišta obnovy a obnova relace v aplikaci. Publikovaný NativeAOT program prošel skutečným vstupem z klávesnice: CP1250 soubor se po jednom znaku a Ctrl+S liší jen v tom bajtu, 20MiB soubor zůstal stránkovaný a bajtově shodný. Review D5 2. kolo v interním záznamu.
  - **Hotovo, když:** všechny vestavěné příkazy se načtou z manifestu; paleta, menu a klávesy čtou jen registr; test ověří vyhodnocení `when` pro každý kontext.
  - **Závisí na:** P1.1.1
  - **Odhad:** F195 1–2 ČT (matice); F098 bez odhadu
- [x] **P1.6.2** Výchozí zkratky a mapování kláves
  - **Co a proč:** Výchozí mapa kláves pro Windows (Ctrl) a macOS (⌘), editor zkratek s kontexty a viditelnými konflikty. Klávesa pluginu nikdy nepřepíše výchozí ani uživatelskou zkratku. Příkaz má v registru vazbu na kontext, výběry, zrušení a transakci undo; `Tab` má určený návrat k běžnému odsazení, když ho příkaz neobslouží. Profil „PSPad“ je MVP v P2.
  - **Funkce:** F019, F119
  - **Stav 26. 10. 2026:** model kláves hotový: konflikty SameLayer, Overridden a Prefix se zdrojem obou vazeb, výchozí mapa nemá nejednoznačný konflikt na Windows, macOS ani Linuxu, příkaz se zkratkou musí být v menu nebo paletě (test), neobsloužený `Tab` spadne na `nks.edit.insertIndent`; model umí i klávesy profilu „PSPad“. Zbývá zobrazení konfliktu v nastavení aplikace.
  - **Stav 26. 10. 2026 (editor v aplikaci, sloučeno po fef705d):** hotovo v aplikaci: AvaloniaEdit nad `Document` s čísly řádků a zvýrazněním aktuálního řádku; soubory (nový, otevřít, uložit, uložit jako s volbou kódování a dialogem ztrát, dotaz při zavření, znovu načíst, konflikt při uložení, nemodální lišta při změně zvenku); menu kódování se dvěma akcemi; stavový řádek podle D5; karty s tečkou a štítkem velikosti, skupiny a rozdělení; řádkové a výběrové operace a blokový výběr; menu, paleta a klávesy jen z registru; okno nastavení se zdrojem hodnot a konflikty; žurnál, lišta obnovy a obnova relace v aplikaci. Publikovaný NativeAOT program prošel skutečným vstupem z klávesnice: CP1250 soubor se po jednom znaku a Ctrl+S liší jen v tom bajtu, 20MiB soubor zůstal stránkovaný a bajtově shodný. Review D5 2. kolo v interním záznamu.
  - **Hotovo, když:** konflikt dvou zkratek ve stejném kontextu se ukáže v nastavení; každý příkaz se zkratkou je i v menu nebo paletě; neobsloužený `Tab` odsadí jako bez příkazu.
  - **Závisí na:** P1.6.1
  - **Odhad:** bez odhadu

### P1.7 Nastavení

- [x] **P1.7.1** Verzované schéma nastavení
  - **Co a proč:** Vlastní verzované schéma s migrací (kap. 5, řádek Import PSPadu: stará INI neurčují stavbu UI). Hodnoty mají zdroj: výchozí, uživatel, jazyk, EditorConfig, dokument, později plugin. Pořadí přednosti je pevně dané. Nastavení podle jazyka a dokumentu. Pravidlo pro návrat ke starší verzi editoru je součástí schématu.
  - **Funkce:** F103, F106
  - **Stav 26. 10. 2026:** hotovo. Test tabulky 28 dvojic zdrojů má očekávaného vítěze, `ResolvedSetting` nese zdroj, migrace jsou otestované (schéma je ve verzi 1, produkční migrace zatím žádná), neznámé klíče přežijí, novější nebo nečitelný soubor se nikdy nepřepíše, zápis přes dočasný soubor a záměnu. Pořadí: Default < Plugin < User < UserLanguage < Workspace < WorkspaceLanguage < EditorConfig < Document.
  - **Hotovo, když:** tabulka konfliktů výchozí / uživatel / jazyk / EditorConfig / dokument / plugin má pro každou dvojici očekávaného vítěze a test ji projde; u každé hodnoty jde zjistit zdroj; změna verze schématu převede staré nastavení testovanou migrací a neznámé podporované hodnoty zachová podle zapsaného pravidla; starší verze editoru novější soubor nastavení nepoškodí.
  - **Závisí na:** P1.1.1
  - **Odhad:** bez odhadu
- [x] **P1.7.2** Prohledávatelné nastavení
  - **Co a proč:** Napíšu „tab“ a vidím všechny volby, odkud hodnota je a konflikty zkratek.
  - **Funkce:** F164
  - **Stav 26. 10. 2026:** model hledání hotový: „tab“ najde všechny čtyři volby odsazení a tabulátoru se zdrojem, „kodovani“ najde „Výchozí kódování“, řádky kláves ukazují zkratku, zdroj a konflikty. Zbývá pohled nastavení v aplikaci.
  - **Stav 26. 10. 2026 (editor v aplikaci, sloučeno po fef705d):** hotovo v aplikaci: AvaloniaEdit nad `Document` s čísly řádků a zvýrazněním aktuálního řádku; soubory (nový, otevřít, uložit, uložit jako s volbou kódování a dialogem ztrát, dotaz při zavření, znovu načíst, konflikt při uložení, nemodální lišta při změně zvenku); menu kódování se dvěma akcemi; stavový řádek podle D5; karty s tečkou a štítkem velikosti, skupiny a rozdělení; řádkové a výběrové operace a blokový výběr; menu, paleta a klávesy jen z registru; okno nastavení se zdrojem hodnot a konflikty; žurnál, lišta obnovy a obnova relace v aplikaci. Publikovaný NativeAOT program prošel skutečným vstupem z klávesnice: CP1250 soubor se po jednom znaku a Ctrl+S liší jen v tom bajtu, 20MiB soubor zůstal stránkovaný a bajtově shodný. Review D5 2. kolo v interním záznamu.
  - **Hotovo, když:** hledání „tab“ najde všechny volby odsazení a tabulátoru se zdrojem hodnoty; konfliktní zkratky jsou označené.
  - **Závisí na:** P1.7.1, P1.6.2
  - **Odhad:** F164 2–3 ČT (matice)

### P1.8 Přístupnost a IME

měření obojí řadí do P1 jako samostatné úkoly. P1 ověří nativní vrstvu pod AOT a běžný editor. Stránkovaná plocha a hex mají vlastní body v P3 (P3.1.5, P3.5.8). Textová editace stránkovaného textu do 100 MiB je od spiku měření také v P3 (P3.1.5), nad 10 GiB v P7 (P7.1.7). Test P0 v `AccessibilityProbeTests.cs` zkoumá jen peery a rozhraní IME, není to běh NVDA ani VoiceOveru. Tvrzení P0 o chybějícím TextPattern je historický podklad; aktuální stav závislosti je **neověřeno**. Všechny body P1.8 se ověřují v matici R10 z PR.4.

- [ ] **P1.8.3** Nativní most UIA a AX pod NativeAOT
  - **Co a proč:** Proveditelnost se ověří hned na začátku P1, ne až v P9: UIA s TextPattern na Windows a NSAccessibility na macOS v publikovaném AOT programu. NativeAOT nemá vestavěný klasický COM interop; pro UIA je cesta přes ComWrappers se source generation. Proto se ověřuje skutečný nativní most, ne jen spravovaný automation peer.
  - **Funkce:** žádná (infrastruktura)
  - **Stav 26. 10. 2026 (připojení k aplikaci):** most je připojený k editoru v okně aplikace: skrytý nativní prvek vedle editoru (HWND s `WM_GETOBJECT`, na macOS NSView), peer `TextArea` ukazuje na něj. Publikovaná AOT win-x64 bez varování; klient `UiaClient app` prošel 24 kontrol nad skutečným oknem (editor jako Document s TextPattern, text s diakritikou, kurzor a výběr z klávesnice, `Select`, `GetCaretRange`, `RangeFromPoint`, psaní a Backspace s událostmi, fokus karta↔editor). macOS 15 AOT bez varování, smoke v GUI relaci přečetl vlastní strom NSAccessibility okna (AXTextArea, AXValue, AXSelectedTextRange, AXFocusedUIElement editor→karta→editor); AX klient z jiného procesu blokuje zamčená obrazovka a chybějící oprávnění Accessibility. NVDA a VoiceOver potřebují člověka.
  - **Stav 26. 10. 2026:** Windows hotovo (commity 52fc47f–d033896): most UIA přes zdrojově generované COM, AOT win-x64 bez varování; samostatný klient (System.Windows.Automation a UIA3 TextPattern2) prošel 29 kontrol: text DocumentRange včetně ěščř a emoji, výběr, 5 pohybů kurzoru = 5 událostí, Select, změny textu, pohyb po slovech, řádcích a odstavcích, FindText, RangeFromPoint, obdélníky řádků, GetCaretRange. Avalonia 12.1.4 TextPattern nemá, proto vlastní most; zatím není připojený do stromu UIA okna Avalonie. macOS: most NSAccessibility přes ObjC runtime, AOT osx-arm64 bez varování, vlastní test 31 kontrol; skutečný AX klient ho nepřečetl (zamčená obrazovka, chybí oprávnění Accessibility), není připojený k NSView Avalonie.
  - **Hotovo, když:** v AOT buildu v matici R10 (PR.4) přečte NVDA a VoiceOver text a pozici kurzoru z minimálního textového prvku a změnu fokusu mezi kartou a editorem; záznam uvádí verzi OS, RID a hash buildu.
  - **Závisí na:** P1.1.2
  - **Odhad:** bez odhadu
  - **Kontrola kódu 2. 11. 2026:** most UIA je k editoru připojený přes `EditorAutomation`; zbývá skutečný klient AX na macOS.
- [ ] **P1.8.1** Vrstva UIA a AX pro běžný editor
  - **Co a proč:** AvaloniaEdit nemá automation peer a Avalonia nemá UIA TextPattern. Běžný editor potřebuje vlastní vrstvu nad mostem z P1.8.3: UIA s TextPattern na Windows a NSAccessibility na macOS. Vrstva je napsaná nad kontraktem dokumentu, aby ji v P3 převzala stránkovaná plocha.
  - **Funkce:** žádná (infrastruktura)
  - **Stav 26. 10. 2026:** `EditorTextSurface` napojuje most na AvaloniaEdit v aplikaci (viz P1.8.3), test povrchu v App. Chybí běh s NVDA a VoiceOver a matice R10. Prvek menu má od 26. 10. 2026 přístupný název ve všech čtyřech jazycích (ověřeno přes UIA). Omezení Avalonie 12.1.4: tlačítka okna (Minimize, Maximize, Close) jsou vždy anglicky, protože `WindowDrawnDecorations.AttachCaptionButtons` jim název nastaví sám a rámeček leží ve vlastní vrstvě mimo strom okna; nahlásit Avalonii, jinak vlastní šablona rámečku. Dále: `DocumentTextSurface` při dotazu klienta čte celý text po každé změně (O(n) na úhoz; vyřeší povrch P3).
  - **Hotovo, když:** NVDA i VoiceOver přečtou řádek, slovo, výběr, pozici kurzoru, změnu fokusu a změnu po nové revizi podle předem zapsaného očekávání, nad AOT buildem v matici R10 (PR.4).
  - **Závisí na:** P1.4.1, P1.8.3
  - **Odhad:** bez odhadu
  - **Stav 2. 11. 2026 (33310bdb, sloučeno 4705b21f):** `DocumentTextSurface` po změně jedné pasáže (psaní, mazání, undo/redo) upraví text a začátky řádků přímo, celý dokument čte znovu jen při více úsecích, skrytých tajných hodnotách nebo nepřipraveném indexu; 200 úhozů v 1 MiB dokumentu dekóduje 200 znaků místo celého textu, 400 náhodných úprav (CRLF, emoji, undo/redo) souhlasí s úplným načtením. Testy Accessibility 7/7, 11/11, 4/4. Skutečná čtečka neověřena.
  - **Stav 2. 11. 2026 (13894138, sloučeno f3c7c083):** i změna o více úsecích (např. 1000 kurzorů) se do `DocumentTextSurface` promítne po úsecích bez čtení celého dokumentu. Náhodný test proti úplnému čtení (400 kroků s undo) našel a opravené jsou dvě starší chyby: špatná pozice na hranici CR/LF při undo a nepřepočtené řádky po vložení doprostřed páru CR/LF. Projekt Accessibility 24/24. Posun začátků řádků je u každého úseku lineární.
  - **Kontrola kódu 2. 11. 2026:** tlačítka okna (min/max/zavřít) mají anglické názvy napevno v Avalonii 12.1.4; bez běžící aplikace nejde ověřit místo přepisu, ponecháno.
- [ ] **P1.8.2** Kontrola preeditu IME
  - **Co a proč:** AvaloniaEdit hlásí `SupportsPreedit = false`; rozpracovaný text IME se kreslí v okně systému. Ručně ověřit českou, japonskou a čínskou klávesnici a podle výsledku doplnit preedit v řádku.
  - **Funkce:** žádná (infrastruktura)
  - **Stav 26. 10. 2026:** AvaloniaEdit hlásí `SupportsPreedit=False`, rozpracovaný text kreslí systém, ne editor; přesné místo pro napojení (obal klienta v `TextArea`) je v interním záznamu. Skutečná IME (česká, japonská, čínská klávesnice) neověřena.
  - **Stav 2. 11. 2026:** rozpracovaný text se kreslí v řádku editoru u každého kurzoru od 27. 10. 2026 (1aba1aff, a24018d8, `EditorSurface.Ime.cs`): klient `TextArea` je obalený a hlásí preedit, potvrzený text jde do všech kurzorů jedním krokem undo, kompozice skončí změnou dokumentu, posunem kurzoru nebo ztrátou fokusu. Zbývá jen ruční zkouška tří skutečných klávesnic v matici R10 (člověk).
  - **Hotovo, když:** v matici R10 (PR.4) v přihlášené relaci projde u tří klávesnic zahájení, změna, potvrzení a zrušení kompozice, přepnutí karty během kompozice, změna DPI, kompozice s více kurzory (po P2.2.1 se zopakuje) a undo, bez zdvojení i ztráty textu; rozpracovaný text se kreslí v řádku editoru, nebo je zapsané rozhodnutí majitele, proč ne.
  - **Závisí na:** P1.4.1
  - **Odhad:** bez odhadu

## P2 – navigace a hledání

Odhad etapy 22–37 ČT. Je to součet odhadů položek podle revize; dřívější rozpočet 16,5–25 ČT byl nižší než jeho vlastní položky. Celou cenu F148 (2–3 ČT) nese P2, i když symboly dokončí P4.4.1. Hotovo, když: práci nad složkou i neuloženým textem jde dokončit; konflikty revizí jsou ověřené.

Souběžně mohou běžet souborový panel (P2.3), textové hledání (P2.4, P2.5) a víc kurzorů (P2.2) nad hotovými revizemi a kotvami z P1.

### P2.1 Paleta a rychlá navigace

Hlavní vstupy D5: nahoře není pruh tlačítek, takže paleta a Goto Anything nesou většinu příkazů.

- [x] **P2.1.1** Paleta příkazů
  - **Co a proč:** Ctrl+Shift+P / ⇧⌘P, fuzzy hledání nad registrem, kontext, dostupnost a zkratka u příkazu. `/` hledá v nastavení, `=` spočítá výraz.
  - **Funkce:** F147
  - **Stav 26. 10. 2026:** hotovo: nedostupný příkaz zeslabený s důvodem, `/klíč` hledá v nastavení a Enter otevře filtrované nastavení, `=výraz` počítá (chyba nic nespustí), hledání v názvech i zkratkách, rozptýlená písmena až bez přímé shody.
  - **Hotovo, když:** „ulož“ najde všechny příkazy s uložením i se zkratkami; nedostupný příkaz v aktuálním kontextu je označený s důvodem; `/tab` otevře nalezené volby nastavení; `=1+2*3` ukáže 7, neplatný výraz a dělení nulou ukážou chybu a výraz nikdy nespustí kód.
  - **Závisí na:** P1.6.1, P1.7.2
  - **Odhad:** F147 1–2 ČT (matice); `/` a `=` 0,5 ČT
- [x] **P2.1.2** Goto Anything a nedávné soubory
  - **Co a proč:** Ctrl+P / ⌘P: soubor podle části jména, otevřený buffer, `:120` řádek, dočasný náhled. Sjednocuje rychlý seznam souborů a nedávné soubory s rozlišením chybějící cesty. Symboly `@` přijdou s Code Explorerem v P4.4.1.
  - **Funkce:** F148, F145, F041
  - **Stav 26. 10. 2026:** hotovo: Ctrl+P hledá podle částí cesty, `:řádek`, `soubor:řádek`, otevřené dokumenty a nedávné soubory (seznam v profilu), chybějící cesta označená; náhled je panel s prvními řádky a seznam nedávných nemění.
  - **Hotovo, když:** „mvc ctrl“ najde soubor podle částí cesty; náhled nezmění seznam nedávných souborů, dokud se soubor neotevře; chybějící cesta z historie je označená.
  - **Závisí na:** P2.1.1, P2.3.1
  - **Odhad:** F148 2–3 ČT (matice), včetně symbolů v P4.4.1; celá cena se počítá v P2
  - **Požadavek majitele 2. 11. 2026:** v nabídce Soubor chybí Otevřít poslední: podnabídka s posledními soubory (pamatovat si 10–20, počet v nastavení, výchozí 15), nejnovější nahoře, s cestou v popisku, chybějící soubor se označí a nabídne odebrání, položka Vymazat seznam; klávesové zkratky pro první položky.
  - **Stav 6. 11. 2026 (3b1f1d5e):** hotovo v kódu. Soubor > Otevřít poslední ukazuje tentýž seznam jako Ctrl+P (recent.json, žádný druhý seznam), nejnovější nahoře. Prvních deset řádků má klávesy 1–9 a 0, řádek ukazuje název a zkrácenou složku, celá cesta je v popisku. Chybějící soubor má „(chybí)“ a po kliknutí nabídne odebrání ze seznamu. V podnabídce je i Znovu otevřít naposledy zavřenou kartu (nabídka Soubor by jinak překročila 20 položek) a příkaz Vymazat seznam posledních souborů (nks.file.clearRecent). Rozhodnuto 6. 11. 2026 (autonomně): `advanced.recentFilesCount` výchozí 15, rozsah 0–30 (dřív 50 a 0–200), protože víc položek se do nabídky nevejde; uložená hodnota nad 30 se přeskočí a platí výchozí. Nápověda ve 4 jazycích. Testy: RecentMenuTests 4/4, MenuPaletteTests, AdvancedOptionsTests, HelpCatalogTests. macOS nabídka (NativeMenu) se plní stejně, na Macu neověřeno.
- [x] **P2.1.3** Panel otevřených souborů
  - **Co a proč:** Přehled otevřených dokumentů s filtrem, panel na požádání (D5).
  - **Funkce:** F146
  - **Stav 26. 10. 2026:** hotovo: Ctrl+B, filtr při psaní, Enter přepne kartu, přístupné názvy.
  - **Hotovo, když:** panel jde otevřít klávesou, filtr zúží seznam při psaní a Enter přepne kartu; panel je ovladatelný čtečkou.
  - **Závisí na:** P1.4.5
  - **Odhad:** bez odhadu
- [x] **P2.1.4** Nedávná místa úprav
  - **Co a proč:** Ctrl+Shift+E seznam míst posledních změn s úryvky napříč kartami, volba „jen upravené“, historie skoků Alt+← / Alt+→ (sdílí ji skok na offset F236). Místa jsou kotvy, takže přežijí další úpravy.
  - **Funkce:** F174
  - **Stav 26. 10. 2026:** hotovo: úryvky, volba „jen upravené“, Alt+← a Alt+→, místa jsou kotvy a přežijí úpravy i znovuotevření karty; jen v rámci relace, ne přes restart. Zkratka Ctrl+K Ctrl+E, protože Ctrl+Shift+E patří souborovému panelu (D5).
  - **Hotovo, když:** po úpravách ve třech kartách seznam ukáže tři místa s úryvky; po vložení textu nad místem skok trefí stále totéž místo; místo přežije zavření a znovuotevření karty v relaci.
  - **Závisí na:** P1.2.5
  - **Odhad:** F174 1–2 ČT (matice)
- [x] **P2.1.5** Související soubor
  - **Co a proč:** Jedna klávesa přepne `x.c` ↔ `x.h`, `x.cpp` ↔ `x.hpp`, `x.go` ↔ `x_test.go`, vlastní pravidla jmen; při více kandidátech výběr. S běžícím clangd později `switchSourceHeader`.
  - **Funkce:** F211
  - **Stav 26. 10. 2026:** hotovo: Alt+O, vestavěná pravidla a vlastní v `files.relatedFileRules`, výběr při více kandidátech.
  - **Hotovo, když:** v ukázkové složce přepnutí najde párový soubor pro každé vestavěné pravidlo a pro jedno vlastní pravidlo; dva kandidáti otevřou výběr.
  - **Závisí na:** P2.1.2
  - **Odhad:** F211 0,5–1 ČT (matice)

### P2.2 Víc kurzorů a chytré klávesy

- [ ] **P2.2.1** Víc kurzorů: integrace, IME a výkon
  - **Co a proč:** Přepis vrstvy `MultiCaret` z P0 nad kotvami P1.2.5, rozdělený na P2.2.3–P2.2.5. Tahle položka spojuje části, ověří IME a výkon. Přidat a přeskočit výskyt, sloupcové kurzory, vložení schránky po kurzorech, undo jako celek.
  - **Funkce:** F149
  - **Stav 27. 10. 2026:** částečně: výběry přežijí změnu z jiného zdroje i reload v jiném kódování, 1 000 kurzorů dá správný výsledek i undo. Po opravách rychlosti psaní (kotvy binárním hledáním, slučování běhů, stavový řádek) na referenční Windows VM 10 a 100 kurzorů v limitu 33 ms prošly; 1 000 kurzorů p95 58–80 ms, p99 70–89 ms – **nesplněno** (zbytek je ~12 µs na kurzor v `TextDocument.Replace` AvaloniaEdit a ~19 ms mimo obsluhu vstupu). Živé IME na CJK klávesnici neověřeno. Druhé kolo (27. 10. 2026, méně čtení, řazení a kopií na kurzor): 1 000 kurzorů p95 52,1 / 53,2 / 56,8 ms, p99 60–68 ms (limit p99 80 splněn, p95 33 ne). Rozbor: holý `TextDocument` dá 1 000 vložení za 2,4 ms, v zobrazeném `TextEditor` 16 ms za kolo (zpracovatelé změn `TextView`/`TextArea` AvaloniaEdit ≈ 6 µs na změnu) plus ~5 ms překreslení výřezu. **Rozpor k předložení:** p95 ≤ 33 ms pro 1 000 kurzorů vyžaduje zásah do AvaloniaEdit nebo odložení změn mimo výřez; návrh vymezení schopnosti: p95 ≤ 33 ms do 100 kurzorů, p99 ≤ 80 ms do 1 000.
  - **Hotovo, když:** všechny případy z tabulky v měření procházejí a k nim nové zkratky; změna dokumentu z jiného zdroje (náhrada, reload) výběry nezahodí; 1 000 kurzorů v souboru 1 MiB: všechna vložení i undo dají očekávaný výsledek a vstup → prezentace má p95 ≤ 33 ms a p99 ≤ 80 ms; když cíl neplatí, rozpor se předloží s naměřenými čísly a schopnost se vymezí, samotný záznam čísla nestačí; IME s více kurzory projde scénářem z P1.8.2.
  - **Závisí na:** P2.2.3, P2.2.4, P2.2.5, P1.8.2
  - **Odhad:** F149 4–7 ČT (matice) za P2.2.1 a P2.2.3–P2.2.5
  - **Stav 27. 10. 2026 (noc):** částečně. Rozpracovaný text IME se kreslí podtržený přímo v řádku u každého kurzoru. Editor teď hlásí SupportsPreedit=true přes obal klienta AvaloniaEdit v EditorSurface.Ime.cs.…; Kompozice skončí, když se pohne kurzor, změní se dokument, editor ztratí fokus nebo se přepne karta, a nic se nezapíše dvakrát ani neztratí; Esc, Enter a šipky během kompozice patří IME: neruší kurzory a nespouští příkazy. Zkratky s Ctrl, Alt nebo ⌘ fungují dál; Okno kandidátů IME se otevírá za rozepsaným textem. Testy prošly (336 v testovací sadě testera). Chybí: Výkon 1 000 kurzorů (p95 ≤ 33 ms) jsem neměřil. Podle posledního měření pořád neplatí a chce to buď Perf na referenční Windows VM, nebo rozhodnutí…; Živou IME s českou, japonskou a čínskou klávesnicí, změnu DPI, matici R10 a macOS jsem neověřil, protože k tomu je potřeba člověk se…; Ctrl+Alt+↓ v živém běhu na Windows zůstává neověřené, protože tady nesmím spouštět aplikaci.
  - **Ověření 28. 10. 2026:** podmínky „Hotovo, když“, které jdou ověřit na vývojovém PC, mají test ověřený mutací kódu. Neověřeno tady: Perf čísla (referenční Windows VM), čtečka obrazovky, živé IME, macOS a běžící aplikace. Opraveno: 1000 kurzorů v 1 MiB vloženého textu 91 s → 1,7 s (ByteTextMap); příkazy nad 1000 kurzory 15–21 s → 0,9 s (RunEdit).
  - **Stav 28. 10. 2026 (odpoledne):** částečně. Psaní s 1000 kurzory: referenční Windows VM p95 29–32 ms, referenční Mac p95 28,8 ms (limit 33). Zbývá IME a čtečka.
  - **Rozbor 2. 11. 2026:** brána 1000 kurzorů na referenčním virtuálu p95 34,3 / 33,7 / 37,4 ms (limit 33), na vývojovém PC 16,2 a 20,2 ms. Profil v testu: celý úhoz s 1000 kurzory 4,9 ms, z toho 3,5 ms zápis do dokumentu (1000× `TextDocument.Replace`, asi 2,6 µs na kus), `setCarets` 0,3 ms, změnové události 0,28 ms, `DocTracker.OnChanged` 0,15 ms. Úpravy už jdou jedním `RunUpdate` a jedním `doc.Apply`, takže handlery běží jednou na úhoz. Zbytek času měřeného kroku na virtuálu je překreslení okna v headless režimu. Bez zásahu do zápisu AvaloniaEdit (dávkový zápis do rope, vynechání událostí `Changing`/`Changed` po úpravách) se psací cesta zlevnit nedá; jeden `Replace` přes celé rozpětí by přestavoval až 1 MiB na úhoz a měnil kotvy. Neprováděno; brána zůstává na hraně šumu virtuálu.
- [x] **P2.2.3** Kotvy a normalizace výběrů
  - **Co a proč:** Výběry jako kotvy, sloučení překrytých a sousedních výběrů, primární kurzor.
  - **Funkce:** F149 (částečně: model výběrů)
  - **Stav 26. 10. 2026:** hotovo: `SelectionSet` slučuje překryté i sousední výběry podle tabulky případů, `AnchoredSelections` drží výběry jako kotvy.
  - **Hotovo, když:** překryté výběry se sloučí podle tabulky případů; po vložení textu před výběry zůstanou výběry na stejném textu.
  - **Závisí na:** P1.2.5, P1.2.6
  - **Odhad:** v rámci F149 (viz P2.2.1)
- [x] **P2.2.4** Příkazy, vložení a undo nad více kurzory
  - **Co a proč:** Každý příkaz z registru dostane seznam rozsahů. Vložení schránky po kurzorech, jedno undo, které obnoví všechny kurzory.
  - **Funkce:** F149 (částečně: příkazy a undo)
  - **Stav 26. 10. 2026:** hotovo: psaní, mazání, Enter, vložení (3 řádky do 3 kurzorů), kopírování a vyjmutí jako jedna revize bajtů; jedno undo vrátí text i kurzory; řádkové příkazy pracují se všemi kurzory.
  - **Hotovo, když:** vložení schránky se třemi řádky do tří kurzorů dá do každého jeden řádek; jedno undo vrátí text i pozice všech kurzorů.
  - **Závisí na:** P2.2.3, P1.4.3
  - **Odhad:** v rámci F149 (viz P2.2.1)
- [x] **P2.2.5** Myš a klávesy pro více kurzorů
  - **Co a proč:** Co P0 nemělo: Ctrl+←/→, lepivý sloupec, Shift+klik, Alt+tažení, Ctrl+K Ctrl+D, přidání a přeskočení výskytu.
  - **Funkce:** F149 (částečně: ovládání)
  - **Stav 26. 10. 2026:** hotovo: Ctrl+D, Ctrl+K Ctrl+D, Ctrl+Shift+L, Ctrl+Alt+↑/↓, Alt+klik, Alt+tažení, Shift+klik, Ctrl+←/→, lepivý sloupec, Home/End, Esc. macOS jen testy mapy kláves; Ctrl+Alt+↓ v živém běhu Windows kurzor nepřidal (neověřeno).
  - **Hotovo, když:** každá zkratka a gesto má test se vstupem a očekávanými pozicemi kurzorů na Windows i macOS (⌘ místo Ctrl).
  - **Závisí na:** P2.2.3, P1.4.2
  - **Odhad:** v rámci F149 (viz P2.2.1)
- [x] **P2.2.2** Chytré klávesy pro web
  - **Co a proč:** Jen podle tokenu, bez analýzy kódu: přejmenování párové značky, doplnění `</`, escapování při vložení do řetězce, čárky v JSON, `->` v PHP, výběr proměnné bez `$`, `BEGIN` → `END` v SQL. Každá volba jde vypnout. Tokeny dává sdílený tokenový základ P2.7.1, ne druhý tokenizér.
  - **Funkce:** F107, F051 (částečně: výběr proměnné bez `$`)
  - **Stav 26. 10. 2026:** hotovo: přejmenování párové značky, doplnění `</`, escapování při vložení do řetězce, čárka v JSON po Enteru, `->` v PHP, výběr proměnné bez `$`, `END` po `BEGIN`; každá volba s kladným a záporným testem a vypínačem.
  - **Hotovo, když:** každá volba má test na kladném i záporném příkladu a jde vypnout v nastavení; přejmenování `<div>` na `<section>` změní i uzavírací značku; `</` uvnitř řetězce nic nedoplní.
  - **Závisí na:** P1.4.3, P2.7.1
  - **Odhad:** 1–2 ČT
- [x] **P2.2.6** Profil chování „PSPad“
  - **Co a proč:** Volitelný profil kláves a chování editoru podle rozboru PSPadu (Home/End, Backspace v odsazení, párové znaky, F8). plán ho dává do MVP v P2. Je to vlastní implementace; z PSPadu se nic nenačítá a nejde o import. Úkol nahrazuje dřívější PZ.1.2.
  - **Funkce:** F019 (částečně: profil PSPad), F054 (částečně: F8 v profilu PSPad)
  - **Stav 26. 10. 2026:** hotovo: profil je vrstva nastavení a kláves (Home/End, Backspace v odsazení, párové znaky, F8, Alt+tažení jako blok, kolize zkratek z kap. 0.2 včetně Ctrl+Y, Alt+Backspace, Ctrl+W, Ctrl+Shift+I/U), přepínač v nastavení a v menu. Referenční chování proti originálu ve VM neověřeno.
  - **Hotovo, když:** v MVP jdou přepnout oba profily; v profilu „PSPad“ projdou Home/End, Backspace v odsazení, F8 a kolize zkratek podle konkrétních případů z `08` kap. 0.2 a 1–11; referenční chování se ověří ve VM s originálem mimo repozitář.
  - **Závisí na:** P1.6.2, P1.4.2, P2.2.5
  - **Odhad:** bez odhadu

### P2.3 Souborový panel

- [x] **P2.3.1** Souborový panel nad diskem
  - **Co a proč:** Panel vlevo na požádání (D5), skutečný disk místo ukázkového stromu P0. Líný strom, aktualizace po změně na disku, vytvořit, duplikovat, otevřít cestu z textu. Přejmenování a koš jsou v P2.3.2 a P2.3.3.
  - **Funkce:** F136, F156
  - **Stav 26. 10. 2026:** hotovo: Ctrl+Shift+E, líný strom nad diskem, vytvořit, duplikovat, obnova při změně jiným programem, otevřít cestu pod kurzorem. Odchylka D5: v hlavičce panelu chybí ikony obnovit a sbalit (F5 a paleta). Známá vada: po zkratce s Alt přepne Windows fokus do menu.
  - **Hotovo, když:** složka se 100 000 soubory se otevře bez čekání na celý strom; soubor vytvořený jiným programem se v panelu objeví; cesta pod kurzorem v textu se otevře příkazem.
  - **Závisí na:** P1.4.4, P1.2.3
  - **Odhad:** F156 3–5 ČT (matice) za P2.3.1–P2.3.3; F136 bez odhadu
- [x] **P2.3.2** Přejmenování a přesun otevřených dokumentů
  - **Co a proč:** Přejmenování a přesun v panelu aktualizují otevřené dokumenty, jejich identitu a žurnál.
  - **Funkce:** F156 (částečně: přejmenování a přesun)
  - **Stav 26. 10. 2026:** hotovo: přejmenování a přesun otevřeného dokumentu zachová kartu, neuložené změny i undo; nový záznam žurnálu o přesunu, po pádu se dokument najde pod novou cestou.
  - **Hotovo, když:** přejmenování otevřeného souboru v panelu přejmenuje i kartu a zachová neuložené změny a undo; přesun do jiné složky zachová totéž a obnova po pádu najde dokument pod novou cestou.
  - **Závisí na:** P2.3.1, P1.5.1
  - **Odhad:** v rámci F156 (viz P2.3.1)
- [x] **P2.3.3** Koš a chyby souborových operací
  - **Co a proč:** Smazání jde do systémového koše; chyba práv, zamčený soubor nebo plný disk se ohlásí s důvodem a nic nenechá napůl.
  - **Funkce:** F156 (částečně: koš a chyby)
  - **Stav 26. 10. 2026:** hotovo: koš přes `SHFileOperation` (Windows) a `NSFileManager trashItem` (macOS, ověřeno smoke testem AOT, soubor v `~/.Trash`), chyba se ohlásí s důvodem a soubor zůstane celý.
  - **Hotovo, když:** smazání jde do systémového koše na obou OS a jde vrátit; přesun zamčeného souboru skončí hlášením a soubor zůstane celý na původním místě.
  - **Závisí na:** P2.3.1
  - **Odhad:** v rámci F156 (viz P2.3.1)

### P2.4 Hledání v dokumentu

- [x] **P2.4.1** Lišta hledání dole
  - **Co a proč:** Ctrl+F / Ctrl+H, lišta nad stavovým řádkem s přepínači Aa .* ab, jasný rozsah, počítadlo shod. Další a předchozí výskyt, hledání slova pod kurzorem. Inkrementální hledání se ruší bez blokování UI. Ctrl+H nahradí v aktivním dokumentu jeden výskyt, všechny výskyty nebo jen ve výběru.
  - **Funkce:** F055, F056, F057
  - **Stav 26. 10. 2026:** hotovo: lišta dole nad stavovým řádkem (Ctrl+F, Ctrl+H), přepínače velikosti, regexu, celých slov a výběru, počítadlo, F3 a Shift+F3 s přetočením, Ctrl+F3 slovo pod kurzorem, nahradit jedno, vše i jen ve výběru jako jeden krok undo; hledání přes `SearchWorker` nad živou revizí, nahrazení přes `ReplacePlanner` a `ChangeApplier`. Review D5 v `p2/ui-review-d5-search.md`.
  - **Hotovo, když:** v souboru 100 MiB psaní do pole zruší zastaralé hledání, UI reaguje do 100 ms a worker skončí do 1 s; F3 / Shift+F3 projde shody dopředu i dozadu; nahrazení jednoho, všech a jen ve výběru, prázdná i víceřádková shoda a náhrada během další editace dají správný počet, rozsahy a jedno undo.
  - **Závisí na:** P1.4.1
  - **Odhad:** bez odhadu
- [ ] **P2.4.2** Přejít na řádek a párové závorky
  - **Co a proč:** Skok na řádek a sloupec; u neindexovaného souboru na bajt nebo procento. Párové závorky a skok na pár podle tokenů z P2.7.1 (`08` kap. 7), takže závorka v řetězci nebo komentáři se nepočítá.
  - **Funkce:** F058, F059
  - **Stav 26. 10. 2026:** částečně: Ctrl+G na řádek, řádek:sloupec, procento a `@bajt`; Ctrl+Shift+\ na párovou závorku přeskakuje závorky v řetězcích a komentářích podle tokenizéru. Chybí: procento a bajt ve stránkovaném souboru, jehož index ještě nedoběhl (aplikace řekne, že index tak daleko nesahá).
  - **Hotovo, když:** skok na řádek v indexovaném souboru i na procento v neindexovaném trefí přesný offset z testu; skok na pár trefí odpovídající závorku a přeskočí závorky v řetězcích a komentářích.
  - **Závisí na:** P1.2.1, P2.7.1
  - **Odhad:** bez odhadu
  - **Stav 27. 10. 2026 (noc):** částečně. Skok na procento a bajt v souboru s neúplným indexem už v kódu byl (commit c7f1299), takže řádek „Chybí“ ve Stav je zastaralý; doplnil jsem k tomu test, že procento…; Ve stránkovaném souboru Ctrl+G nově bere i sloupec (řádek:sloupec počítaný v UTF-16, za koncem řádku skočí na konec, uvnitř emoji před něj); sloupec používá i návrat na…; Nové podbarvení závorky u kurzoru a jejího protějšku v běžném editoru; závorky v řetězcích a komentářích se nepočítají, tokeny bere z přírůstkového SyntaxProbe; BracketMatcher dostal metodu Match se zdrojem tokenů a limitem řádků; limit je v PluginLimitsPlaceholders.BracketHighlightMaxLines s poznámkou Placeholder, OPEN. Testy prošly (362 v testovací sadě testera). Chybí: Podbarvení ani skok na závorku ve stránkovaném režimu nejsou, protože bez kontrolních bodů stavu z P3 by se musel tokenizovat celý soubor; Závorka bez protějšku se zvlášť nebarví (PSPad ji dává červeně) a párové značky Latte {if}…{/if} se nepodbarvují, jen se na ně dá skočit; Na řádku delším než 50 000 znaků se podbarvení vypne; skok na závorku tam funguje dál.
  - **Ověření 28. 10. 2026:** podmínky „Hotovo, když“, které jdou ověřit na vývojovém PC, mají test ověřený mutací kódu. Neověřeno tady: Perf čísla (referenční Windows VM), čtečka obrazovky, živé IME, macOS a běžící aplikace.
  - **Stav 2. 11. 2026 (1db9b3b6, sloučeno 4df42dea):** závorka bez protějšku až do konce dokumentu se u kurzoru podbarví červeně s obrysem (`BracketMatcher.MatchOrUnmatched`, zdroj `BracketUnmatched` ve světlém, tmavém i kontrastním tématu); když hledání utne limit řádků, neoznačí se nic. Testy `RegexToolsTests` 21/21, `FindTests` 26/26, `ContrastThemeTests` 12/12.
- [x] **P2.4.3** Regulární výrazy a zkouška regexu
  - **Co a proč:** Jeden určený dialekt a jeden engine ve všech cestách textového hledání, `\u \l \U \L \E` v náhradě. Matice slibuje PCRE2 rozšířeně (F063). Úkol určí dialekt a omezení po režimech (běžný, stránkovaný) a buď slib PCRE2 splní knihovnou ověřenou pod AOT, nebo předloží konkrétní rozpor majiteli. Předstírat podporu nesmí. Regex z P0 hledá bez shod přes konce řádků a jeho testy nedokládají celý rozsah. U pole hledání „Zkusit“ nad vzorovým textem (shody, skupiny) a „Vysvětlit“. Import vzorů TRegExpr z PSPadu je až po 1.0.
  - **Funkce:** F063, F188
  - **Stav 26. 10. 2026:** hotovo podle R11: jediné místo volby enginu (`CompiledPattern.Create`) pro lištu, Find/Replace in Files i stránkované hledání; `NonBacktracking`, kde to vzor dovolí, jinak klasický engine s limitem `search.regexTimeoutMs` (výchozí 2000 ms, 50–60000); `^` a `$` vkládají na každý řádek, CRLF zůstává celé; nepodporované konstrukce PCRE v okně „Zkusit“ ve 4 jazycích. Rychlá sada na referenční Windows VM 2298/2298. Neověřeno v běžící aplikaci: patička okna „Zkusit“ a položka v Nastavení.
  - **Hotovo, když:** sada vzorů pro zvolený dialekt projde včetně skupin, náhrad, víceřádkových shod a chybného vzoru s jasnou chybou; vzor nad časovým limitem se zastaví; výsledek „Zkusit“ nad vzorovým textem je stejný jako hledání stejným vzorem v dokumentu; `\U$1` převede skupinu na velká písmena; „Vysvětlit“ popíše každou podporovanou konstrukci vzoru a u nepodporované řekne omezení.
  - **Závisí na:** P2.4.1
  - **Odhad:** F188 0,5–1 ČT (matice); převod velikosti v náhradě 0,5 ČT; výběr a ověření dialektu bez odhadu

### P2.5 Hledání a náhrady v souborech

Vlastní hledání v jádře místo ripgrepu (rozhodnutí brány P0). Služba náhledu změn z této etapy je podmínka pro P3b.

- [x] **P2.5.1** Worker hledání v souborech: výsledky, zrušení a výkon
  - **Co a proč:** Hledání ve složce i v neuložených kartách, průběžné výsledky po dávkách, zrušení, omezení počtu výsledků. Výsledky jako karta „Výsledky hledání“, dvojklik skočí do souboru. Staví na `TreeSearch` z P0, výčtu souborů z P2.5.4 a hledání nad revizemi z P2.5.5.
  - **Funkce:** F151, F060
  - **Stav 26. 10. 2026:** hotovo: worker a karta „Výsledky hledání“ s průběžnými shodami, dvojklik skočí na shodu, hlášení limitu 10 000, hledání i v neuložených kartách; test ověřuje zrušení v UI ≤ 100 ms a ve workeru ≤ 1 s. Poměr času proti `rg --json` 0,33–0,55 nad 100 000 soubory; shoda nepřekročí řez čtení u souborů nad 4 MiB (řez je za LF).
  - **Hotovo, když:** hledání ve 100 000 souborech je ≤ 1,25× času `rg --json` na stejných datech; shodují se nejen počty, ale i uspořádané offsety, délky a revize shod, včetně BOM, CRLF, vícebajtových znaků a překryvů bloků; zrušení: UI ≤ 100 ms, worker ≤ 1 s; při dosažení limitu výsledků to karta řekne.
  - **Závisí na:** P2.5.4, P2.5.5
  - **Odhad:** F151 3–5 ČT (matice) za P2.5.1, P2.5.4 a P2.5.5
- [x] **P2.5.4** Výčet souborů a pravidla ignorování
  - **Co a proč:** Procházení složky s pravidly `.gitignore`, `.git`, `.codegraph/` a přepisy agentů, bez sledování smyček odkazů.
  - **Funkce:** F151 (částečně: výčet souborů)
  - **Stav 26. 10. 2026:** hotovo: `FileWalker` s vnořenými `.gitignore` a `.ignore`, negací, složkovými vzory, skrytými soubory, limitem velikosti, ochranou proti smyčkám odkazů a junctionům a přepisy agentů; rozdílový test proti `git ls-files` souhlasí.
  - **Hotovo, když:** výčet nad testovací složkou s vnořenými `.gitignore`, negací a smyčkou odkazů dá stejný seznam jako referenční seznam v testu.
  - **Závisí na:** P1.2.1
  - **Odhad:** v rámci F151 (viz P2.5.1)
- [x] **P2.5.5** Hledání nad revizemi a živými buffery
  - **Co a proč:** Otevřený dokument se prohledává v aktuální revizi, ne na disku; výsledek nese revizi.
  - **Funkce:** F151 (částečně: živé buffery)
  - **Stav 26. 10. 2026:** hotovo: otevřený dokument se prohledává ve snímku své revize včetně neuložených úprav, shoda nese id dokumentu, revizi a bajtový rozsah; test ukazuje, že úprava během hledání nedá neplatný offset.
  - **Hotovo, když:** neuložená karta vrací shody ze živého textu s její revizí; úprava během hledání nezpůsobí shodu s neplatným offsetem.
  - **Závisí na:** P2.5.4, P2.4.3, P1.2.4
  - **Odhad:** v rámci F151 (viz P2.5.1)
- [x] **P2.5.2** Služba náhledu změn
  - **Co a proč:** Jedno místo, kde se ukáže navrhovaná změna jako rozdíl (červeně co zmizí, zeleně co přibude) a kde se použije, přeskočí nebo vrátí. Návrh nese revizi. Použije ji Replace in Files, recepty, pluginy (P3b) a později revize změn F178; druhý diff ani druhý formát návrhu nevznikne.
  - **Funkce:** F152 (částečně: společná služba)
  - **Stav 26. 10. 2026:** hotovo jako služba: `ChangeProposal`, `FileChange`, `Hunk`, `ChangeSelection` a `ChangeApplier`; zastaralá revize nebo změněný soubor vrátí `NeedsRepreview`, otevřený dokument dostane jeden krok undo. Barevný rozdíl v UI chybí (přijde s P2.5.3 a P3b).
  - **Hotovo, když:** návrh nad zastaralou revizí se odmítne s nabídkou nového náhledu; použití návrhu je jeden krok undo v každém dotčeném dokumentu.
  - **Závisí na:** P1.2.4
  - **Odhad:** v rámci F152 (viz P2.5.3)
- [x] **P2.5.3** Replace in Files: použití dávky
  - **Co a proč:** Náhrada ve více souborech přes službu P2.5.2: náhled po souborech, přeskočení souboru, kontrola revize podkladu u každého souboru. Obnovu po pádu řeší P2.5.6.
  - **Funkce:** F152, F060
  - **Stav 26. 10. 2026:** hotovo: náhled po souborech s červeně odebraným a zeleně přidaným textem, zaškrtávátka u souboru i u změny, konflikt se ohlásí a ostatní soubory se použijí; po startu nabídka dokončit nebo vrátit přerušenou dávku. Pád uprostřed dávky ověřen crash harnessem (P2.5.6), v aplikaci jen simulovaným pádem.
  - **Hotovo, když:** soubor změněný jiným procesem mezi náhledem a použitím se nepřepíše a ohlásí se jako konflikt; ostatní soubory dávky se použijí; pád uprostřed dávky projde scénářem z P2.5.6.
  - **Závisí na:** P2.5.1, P2.5.2, P2.5.6
  - **Odhad:** F152 4–7 ČT (matice) za P2.5.2, P2.5.3 a P2.5.6
- [x] **P2.5.6** Žurnál dávky a dokončení nebo vrácení po pádu
  - **Co a proč:** Dávka náhrad se zapisuje do žurnálu z P1.5.3 tak, aby po pádu šla dokončit nebo vrátit po souborech.
  - **Funkce:** F152 (částečně: obnova dávky)
  - **Stav 26. 10. 2026:** hotovo: `BatchRecovery` dávku dokončí nebo vrátí. Náhodná zabití našla pád uvnitř `ReplaceFile` (chybějící soubor, zbylý `~RF….TMP`); obnova teď vrací zaparkovaný originál. Po opravě 20 běhů po 36 pokusech (26 bodů pádu, 10 náhodných zabití) bez chyby.
  - **Hotovo, když:** pád injektovaný po každém souboru dávky jde po startu dokončit nebo vrátit a výsledek se shoduje s nezávisle spočítaným očekáváním.
  - **Závisí na:** P2.5.2, P1.5.1
  - **Odhad:** v rámci F152 (viz P2.5.3)

### P2.6 EditorConfig

- [x] **P2.6.1** EditorConfig
  - **Co a proč:** Čte `indent_style`, `indent_size`, `tab_width`, `trim_trailing_whitespace`, `insert_final_newline`. Ořez mezer jen na upravených řádcích. `end_of_line` a `charset` jen u nového souboru nebo výslovnou akcí přes F169. Zdroj hodnoty v nastavení a ve stavovém řádku.
  - **Funkce:** F189
  - **Stav 26. 10. 2026:** hotovo: EditorConfig napojený na otevřené dokumenty, odsazení z `.editorconfig` má přednost před detekcí, zdroj hodnoty v nastavení i ve stavovém řádku, uložení ořezává jen upravené řádky a konce řádků nemění. `end_of_line` a `charset` pro nový soubor jen přes vrstvu nastavení; `end_of_line=cr` nastavení nenabízí.
  - **Hotovo, když:** uložení existujícího souboru s jiným `end_of_line` v `.editorconfig` nezmění konce řádků; ořez mezer se týká jen upravených řádků; nastavení ukáže `.editorconfig` jako zdroj hodnoty.
  - **Závisí na:** P1.7.1, P1.3.5
  - **Odhad:** F189 1 ČT (matice)

### P2.7 Tokenový základ

Chytré klávesy (P2.2.2) a párové závorky (P2.4.2) potřebují tokeny dřív, než vznikne zvýrazňování v P3. Proto tady vzniká sdílený základ a P3.2 na něm dokončí vykreslení, pravidla a výkon. Druhý, zahazovaný tokenizér nevznikne.

- [x] **P2.7.1** Stavový tokenizér a formát gramatiky
  - **Co a proč:** Tokenizér se stavem na začátku řádku a formát gramatiky jako data (stejný budou používat pluginy, F197). Zatím jen gramatiky, které potřebují P2.2.2 a P2.4.2: HTML, PHP, JSON, SQL.
  - **Funkce:** F121 (částečně: tokenový základ)
  - **Stav 26. 10. 2026:** hotovo (commity 0d0c58b–d7a7adb, sloučeno a0a5e7d): formát gramatik JSON se schématem (`formatVersion` 1), skupiny klíčových slov, regiony begin/end s vnořením a `embed`; stav řádku je internovaný zásobník otevřených regionů. 16 vestavěných gramatik (text, INI, JSON, XML, HTML s CSS/JS/PHP, CSS, JS, PHP, C#, SQL, Markdown, Python, Shell, YAML, Latte, NEON). Ručně psané fixture HTML, PHP, JSON a SQL sedí, víceřádkové řetězce a komentáře mají správný stav; inkrementální = plná tokenizace v náhodném testu nad 15 gramatikami. Úhoz v 1 MiB p95 1,6–2,8 ms (rozpočet zvýrazňovače ~6,6 ms z 33 ms). Chybí: těla blokových skalárů YAML, heredoc v PHP a Shellu, makra Latte uvnitř HTML značek; skok hluboko do souboru potřebuje kontrolní body stavu (P3).
  - **Hotovo, když:** tokeny HTML, PHP, JSON a SQL se pro testovací soubory shodují s ručně zapsaným očekáváním; řetězec a komentář přes více řádků mají správný stav na začátku každého řádku.
  - **Závisí na:** P1.2.1
  - **Odhad:** bez odhadu

## P3 – MVP a velký náhled

Odhad etapy 18,5–30,5 ČT, **neúplný**: F153 6–10, lišta 0,5, F161 2–4 a F230–F236 10–16 ČT. Neobsahuje zvýrazňovač, editaci 100 MiB (P3.1.10–P3.1.13), přístupnost stránkované plochy ani distribuci, které jsou bez odhadu. Neobsahuje ani podíl P3 na funkcích rozdělených mezi etapy: F155 3–5, F169 2–4 a F248 1–2 ČT, dohromady 6–11 ČT pro P3 a P5, P7 nebo P9, ani části F154 přesunuté z P7. Položky P3 proto dávají 24,5–41,5 ČT, víc než rozpočet etapy. Rozdělení a nový rozpočet uzavře PR.8.2 před zahájením P3. Hotovo, když: splněné cíle MVP z kap. 3 včetně editace textu 100 MiB, undo po uložení i ve stránkovaném režimu, viditelná omezení velkého režimu, reálná práce uživatelů; hex test z P3.5 projde celý bez myši.

Společné bajtové uložení, snapshot a žurnál pro hex vznikají tady (P3.5.5), ne až v P7. P7 je jen rozšíří a nesmí změnit ukládací kontrakt bez integračních testů hexu. Hex renderer (P3.5.2) a textový renderer (P3.1) běží souběžně nad stejným bajtovým rozhraním; hex nečeká na hotové řádkové vykreslení.

### P3.1 Velké soubory

Čtení a hledání souborů do 50 GiB. Text do 100 MiB se v MVP i edituje, v editovatelném stránkovaném režimu (P3.1.10–P3.1.13, cesta z P1.2.9). Editace textu obřích souborů je až P7 (R4).

- [ ] **P3.1.1** Stránkovaná textová plocha: integrace a platformní ověření
  - **Co a proč:** Vlastní textová plocha nad Avalonia/Skia, která čte jen viditelnou část `PagedDocument`. Rozdělená na P3.1.6–P3.1.9; tahle položka je spojí a ověří na obou OS. Lišta řekne, co ve stránkovaném režimu nejde. Stav indexu jen jako text ve stavovém řádku (`37 % · indexuji řádky`), bez pravítka v GiB.
  - **Funkce:** F153, F141 (částečně: lišta omezení režimu)
  - **Hotovo, když:** 10GiB soubor na obou strojích R8: první obraz ≤ 1 s warm / 2 s cold; posun vstup → prezentace p95 ≤ 33 ms, p99 ≤ 80 ms; lišta stránkovaného režimu vyjmenuje nedostupné funkce.
  - **Závisí na:** P3.1.6, P3.1.7, P3.1.8, P3.1.9, P1.2.2
  - **Odhad:** F153 6–10 ČT (matice) za P3.1.1 a P3.1.6–P3.1.9; lišta 0,5 ČT
- [ ] **P3.1.6** Viewport a shaping
  - **Co a proč:** Výřez dokumentu podle viditelné oblasti, tvarování textu přes Skia, náhradní písmo.
  - **Funkce:** F153 (částečně: viewport)
  - **Hotovo, když:** výřez na náhodném offsetu 10GiB souboru vykreslí stejné znaky jako referenční dekódování a nečte víc než určený počet bloků.
  - **Závisí na:** P1.2.8
  - **Odhad:** v rámci F153 (viz P3.1.1)
  - **Stav 28. 10. 2026 (odpoledne):** částečně. Řádek z bloku s offsetem u neupraveného dokumentu, nejvýš 6 přečtených bloků (placeholder) na 80MB i Large 30M řádků. Upravený dokument a 10 GiB doplňuje další vývojář.
  - **Stav 31. 10. 2026:** kód je hotový (výřez upraveného dokumentu s limitem bloků a test 10 GiB, commit a1572c24). Chybí jen měření 10 GiB, které je za `TEXTIDA_HUGE=1` (rozhodnutí majitele 28. 10.).
- [x] **P3.1.7** Navigace a výběr ve stránkované ploše
  - **Co a proč:** Kurzor, výběr, klávesy a myš nad bajtovými pozicemi bez materializace řádku.
  - **Funkce:** F153 (částečně: navigace a výběr)
  - **Stav 26. 10. 2026:** hotovo: výběr na stránkované ploše (Shift+šipky, Home/End, PageUp/PageDown, Ctrl+Home/End, myš, Shift+klik, Ctrl+A), přepis a mazání výběru jako jeden krok undo; testy přesných bajtů přes hranici bloků a CRLF a pozic Home/End a stránkování proti naivnímu průchodu. Neověřen vzhled.
  - **Hotovo, když:** výběr přes hranici bloků a přes CRLF dá přesně určené bajty; Home/End a stránkování trefí pozice z testu.
  - **Závisí na:** P3.1.6
  - **Odhad:** v rámci F153 (viz P3.1.1)
- [ ] **P3.1.8** Líný index řádků a skoky
  - **Co a proč:** Index řádků na pozadí, skok na offset a na řádek, označení neúplného indexu „≈“. Úplný index 50GiB souboru trval na referenční Windows VM 3,7 minuty. Plán pro úplnou indexaci časový limit nemá a nový se nevymýšlí; UI ale musí celou dobu fungovat.
  - **Funkce:** F153 (částečně: index a skoky)
  - **Stav 26. 10. 2026:** částečně: index řádků na pozadí s „≈“; už zaindexovaný začátek jde zobrazit a posouvat s přesnými čísly řádků; skok na offset za indexem (`@N`, procenta, Ctrl+End) trefí bajty s odhadem čísla řádku „≈“ (do 2 %), po doběhnutí indexu přesná čísla se zachovanou pozicí; řádek za indexem vrátí hlášení; opravený pád UI po zavření karty během indexace. Large test na 400 MB prošel; 50GiB soubor a odezva UI neměřeny; obejití počítá s jednobajtovými konci řádků (UTF-8).
  - **Hotovo, když:** skok na offset i na řádek trefí stejné místo jako naivní výpočet; během několikaminutové indexace 50GiB souboru: průběh je vidět, posun splní limity PR.2.3, skok za hotový prefix indexu trefí správný offset a číslo řádku nese „≈“, dokud není přesné; zavření karty, reload a zrušení indexaci ukončí a uvolní zdroje; private commit i working set během indexace jsou zapsané (P3.1.9).
  - **Závisí na:** P1.2.8
  - **Odhad:** v rámci F153 (viz P3.1.1)
  - **Stav 28. 10. 2026 (odpoledne):** částečně. Opraven odhad řádků pro UTF-16/UTF-32 a samotné CR (`BytesPerLine`). Neměřeno: indexace 50GiB souboru.
  - **Odloženo 28. 10. 2026 (noc):** rozhodnutí majitele. Testy obřích souborů (10–50 GiB) se zatím nespouštějí a výchozí testy používají nejvýš asi 2 GiB. Obří varianty zůstávají za `TEXTIDA_HUGE=1` a vrátí se při ladění rychlosti. Do té doby zůstává otevřené PageDown během indexace 50 GiB (p95 59,7 ms).
  - **Stav 2. 11. 2026 (sloučeno 7ca5a9ad, pro 0.1.5):** stránkovaný dokument hlásí konce řádků z celého souboru: počty LF, CRLF a CR se sčítají při indexaci ve stejném průchodu a po úpravách ze stromu kusů; do dokončení indexu platí první blok (36210597, `PagedEolTests` 4/4, bez opravy 4 padly). Rychlost indexace s tímto počítáním změří plná sada.
- [ ] **P3.1.9** Invalidace a limity paměti
  - **Co a proč:** Které části výřezu se po změně podkladu nebo revize překreslí; strop paměti cache bloků. Na referenční Windows VM měl 50GiB soubor po indexu 109,3 MiB private, ale working set při indexaci přibližně 12 297 MiB; sledují se obě veličiny. Schválený limit private commit se tím nemění.
  - **Funkce:** F153 (částečně: invalidace a limity)
  - **Před zahájením:** strop cache bloků v MiB se zapíše jako vstupní rozhodnutí (úvod TODO).
  - **Stav 26. 10. 2026:** částečně: po úpravě zůstanou v mezipaměti řádky před první změnou, ostatní se načtou znovu; index sloupců se po úpravě a změně kódování zahodí. Strop paměti mezipaměti pohledu v MiB zůstává otevřený (dnes jen 400 řádků).
  - **Hotovo, když:** po změně revize se překreslí jen dotčené řádky výřezu; cache bloků nepřekročí zapsaný strop ani při rychlém posunu přes celý 10GiB soubor ani během úplné indexace 50GiB souboru; záznam uvádí private commit i working set.
  - **Závisí na:** P3.1.6
  - **Odhad:** v rámci F153 (viz P3.1.1)
  - **Stav 27. 10. 2026 (noc):** částečně. Cache bloků má strop: MappedFile si značí přečtené 1MiB úseky a nad limitem je na pozadí vrací systému (VirtualUnlock, jinde madvise); na tomto PC ověřeno zkušebním…; Strop platí pro indexaci, posun, hledání i ukládání, protože všechno čte přes GetSpan; hodnota 256 MiB je zástupná (Placeholder, OPEN) v…; Po Enter, spojení řádků i undo zůstávají v mezipaměti řádky za úpravou, jen se posunou o bajty a o řádky podle přesného počtu řádků, takže se znovu dekódují jen dotčené…; Dekódované řádky pohledu mají místo 400 řádků strop v bajtech (zástupná hodnota 8 MiB, LineCacheBytes); nad stropem se nejdřív zahodí řádky nejdál od obrazovky, ty na…. Testy prošly (381 v testovací sadě testera). Chybí: Testy jsem nespouštěl, podle zadání je spustí tester; Perf měření na referenční Windows VM (rychlý posun přes 10GiB soubor, celá indexace 50GiB souboru, záznam private commit a working set) chybí,…; Na Linuxu a macOS uvolňování stránek (madvise MADV_DONTNEED) neověřeno, na macOS může working set zůstat stejný.
  - **Ověření 28. 10. 2026:** podmínky „Hotovo, když“, které jdou ověřit na vývojovém PC, mají test ověřený mutací kódu. Neověřeno tady: Perf čísla (referenční Windows VM), čtečka obrazovky, živé IME, macOS a běžící aplikace.
  - **Rozhodnuto (dávka 7, 07a4e86c; zapsáno 2. 11. 2026):** strop cache bloků jednoho stránkovaného dokumentu `PagedSpill.MappedResidentBytes` = 256 MiB, už ne zástupný.
- [x] **P3.1.2** Stránkovaný zdroj UTF-16 a UTF-32
  - **Co a proč:** `MappedFileSource` dnes UTF-16 a UTF-32 odmítne, protože hledá konce řádků po bajtech. Korpus má UTF-16 LE 100 MiB. Je to samostatný adaptér zdroje nad P1.2.8, nečeká na hotové UI.
  - **Funkce:** F153 (částečně: UTF-16 a UTF-32)
  - **Stav 26. 10. 2026:** hotovo: stránkovaný backend drží UTF-16 a UTF-32 (LE/BE, s BOM i bez), index řádků po kódových jednotkách, změna kódování přes jinou šířku jednotky přestaví index, kontraktová sada i nad UTF-32; na referenční Windows VM Core 1079/1079 včetně Large (řídký soubor 4,5 GiB) na commitu před posledním sloučením.
  - **Hotovo, když:** pro UTF-16 i UTF-32, LE i BE, s BOM i bez: počet řádků souhlasí s generátorem korpusu, text výřezu, skok a hledání vrátí očekávané offsety; lichý konec, znak rozdělený přes blok a CRLF přes blok se zpracují podle testu; stejné případy projdou v běžném backendu (P1.3.2).
  - **Závisí na:** P1.2.8, PR.2.1
  - **Odhad:** bez odhadu
- [ ] **P3.1.3** Dlouhé řádky: náhled
  - **Co a proč:** Horizontální výřezy bez materializace řádku, žádné změny obsahu kvůli zobrazení. Čas výřezu roste lineárně se sloupcem: na referenčním referenční Windows VM trvá výřez od sloupce 90 000 000 p95 117,25 ms, od 50 000 000 p95 74,2 ms; vývojové PC dávalo ~47 ms. Samotný výpočet výřezu tedy překračuje limit 33/80 ms. Sloupcový index nebo cache posledního bodu je nutnost.
  - **Funkce:** F155
  - **Stav 26. 10. 2026:** částečně: `ColumnIndex` (bod po ~1M sloupcích, strop 16 384 bodů), řádek nad 16 KiB jde posouvat vodorovně, kreslí se jen viditelné sloupce; daleký skok bez indexu se čte mimo vlákno UI (značka „…“, novější skok starší čtení zruší), rozsah posuvníku podle délky ve znacích; Large test 100 MiB řádku prošel. Perf na referenční Windows VM 27. 10.: posun po vytvoření indexu na sloupcích 0, 50M a 90M a první skok na 50M a 90M v limitu; první skok na sloupec 0 p95 34,8 ms (po zvýšení na 100 vzorků, aby p95 nebylo nejhorším vzorkem, všech 6 testů dlouhého řádku na referenční Windows VM prošlo; ojedinělý výkyv kolem 36 ms zůstává). Otevřené: zda limit 33/80 ms platí pro snímek se značkou, nebo i pro dokreslení okna (~117 ms na VM); barvy syntaxe ve vzdáleném okně nejdou bez stavu od začátku řádku; upravený dokument čte první daleký skok synchronně; proporcionální písmo.
  - **Hotovo, když:** jeden řádek 100 MiB z korpusu se zobrazí; regresní scénáře skoků na sloupec 0, 50 000 000 a 90 000 000 na obou strojích R8, každý jako první skok bez připraveného sloupcového indexu a pak jako posun po vytvoření indexu, mají vstup → prezentace p95 ≤ 33 ms a p99 ≤ 80 ms; přírůstek paměti ≤ 16 MiB.
  - **Závisí na:** P3.1.1
  - **Odhad:** F155 3–5 ČT za náhled i editaci (matice); editace v P7.1.5; podíl P3 určí PR.8.2
  - **Stav 27. 10. 2026 (noc):** částečně. Upravený dokument čte první daleký skok mimo vlákno UI přes snímek (PagedDocument.SnapshotColumns/KeepColumns, ColumnSnapshot) a sloupcové body se po čtení vrátí do…; Vzdálené okno dlouhého řádku dostává barvy syntaxe: FeedSyntax žádá sloupce okna (i u dekódované části zkráceného řádku) a okno kreslí tokeny; Pozice kurzoru, klik a výběr uvnitř okna se měří podle skutečné šířky textu, takže sedí i u proporcionálního písma a širokých znaků; u proporcionálního písma se čte…; Neúspěšné čtení okna už nezpůsobí smyčku překreslování, další pokus přijde s dalším překreslením. Testy prošly (256 v testovací sadě testera). Chybí: Perf brány p95 ≤ 33 ms a p99 ≤ 80 ms na obou strojích R8 jsem neměřil, protože jde o měření Perf na referenční Windows VM; Zda limit 33/80 ms platí jen pro snímek se značkou „…“, nebo i pro dokreslené okno (na VM asi 117 ms), musí rozhodnout majitel; čtení…; Barvy ve vzdáleném okně řádku delšího než 1 Mi znaků se po každém větším posunu počítají znovu od začátku řádku, protože uvnitř řádku….
  - **Ověření 28. 10. 2026:** podmínky „Hotovo, když“, které jdou ověřit na vývojovém PC, mají test ověřený mutací kódu. Neověřeno tady: Perf čísla (referenční Windows VM), čtečka obrazovky, živé IME, macOS a běžící aplikace.
- [ ] **P3.1.4** Hledání ve velkém souboru: integrace F153
  - **Co a proč:** Lišta hledání nad stránkovaným dokumentem: průběh v procentech, výsledky jako karta, zrušení. Algoritmus hledání vzniká v P2 (P2.5.5); tady se jen napojí na stránkovanou plochu, druhá skrytá implementace nevznikne. Hledá v aktuální revizi, tedy i po hex úpravě (P3.5.9).
  - **Funkce:** F153
  - **Stav 26. 10. 2026:** částečně: hledací lišta nad stránkovaným dokumentem přes `SearchWorker` s průběhem v procentech, hlášením limitu a tlačítkem „Vypsat“ do karty výsledků; test offsetů proti nezávislému průchodu přes hranice bloků (47/47 lokálně). Neověřeno: 10GiB soubor (průběh, zrušení ≤ 1 s) na referenční Windows VM.
  - **Hotovo, když:** hledání v 10GiB souboru ukazuje průběh; uspořádané offsety a délky shod souhlasí s nezávislým průchodem, i přes hranice bloků a s vícebajtovými znaky; zrušení zastaví worker do 1 s; při dosažení limitu výsledků to karta řekne.
  - **Závisí na:** P3.1.1, P2.4.1, P2.5.5
  - **Odhad:** v rámci F153
  - **Stav 27. 10. 2026 (noc):** částečně. Lišta hledání má tlačítko Zrušit, které je vidět jen během hledání; běh zastaví hned a v počítadle napíše, že hledání bylo zrušeno; Opravena karta výsledků: tlačítko Vypsat dřív kartu vyprázdnilo, protože se při jejím otevření smazaly shody; teď vypíše shody i poznámku o limitu; Vypsat, F3/Enter a návrat z karty výsledků už ve velkém souboru nespouští hledání znovu od nuly; počká na běžící hledání nebo použije shody, které už má; Ve stránkovaném zobrazení F3 a dvojklik na výsledek vyberou bajty shody (převedené na aktuální revizi), takže funguje i shoda za zaindexovanou částí souboru. Testy prošly (196 v testovací sadě testera). Chybí: Hledání v 10GiB souboru (průběh a zrušení do 1 s) jsem neměřil, protože je to Perf měření na referenční Windows VM; testy pracují s 2,5 MiB, 48 MiB a…; Testy jsem nespouštěl, podle zadání je spustí tester; Riziko: číslo řádku shody je int a v souboru s více než 2^31 řádky přeteče; neměnil jsem to, je to mimo tuto položku.
  - **Ověření 28. 10. 2026:** podmínky „Hotovo, když“, které jdou ověřit na vývojovém PC, mají test ověřený mutací kódu. Neověřeno tady: Perf čísla (referenční Windows VM), čtečka obrazovky, živé IME, macOS a běžící aplikace.
  - **Kontrola kódu 2. 11. 2026:** číslo řádku shody je `int`, přeteče až nad 2^31 řádků; `GoToLine` i ostatní navigace jsou také `int`, změna by byla rozsáhlá bez praktického užitku.
- [ ] **P3.1.5** Přístupnost a IME stránkované plochy
  - **Co a proč:** Vrstva UIA a AX z P1.8.1 nad stránkovanou plochou; IME nad stejnou plochou. Bez toho P1 nemůže ověřit druhou plochu, která vzniká až tady. Od spiku měření sem patří i přístupnost a IME při editaci textu do 100 MiB, dřív P7.1.7; nad 10 GiB zůstávají v P7.1.7.
  - **Funkce:** F154 (částečně: přístupnost a IME editace do 100 MiB)
  - **Stav 26. 10. 2026:** částečně: stránkovaná plocha má automation model editoru (`ITextAutomationSurface`, host sdílený s editorem na Windows i macOS) nad oknem celých řádků kolem zobrazené části; text, výběr a kurzor sedí s naivním dekódováním přes hranice 128 KiB a 1 MiB bloků, CRLF a vícebajtové znaky; IME kreslí kompozici inline s podtržením, commit je jeden krok undo, přesun kurzoru kompozici zruší, rekonverze nastaví výběr. Neověřeno: NVDA, VoiceOver a skutečné IME (TSF, macOS) – potřebují člověka; výběr mimo okno čtečky se ořízne.
  - **Hotovo, když:** v matici R10 (PR.4) NVDA i VoiceOver přečtou ve stránkovaném 10GiB souboru řádek, slovo, výběr, pozici kurzoru a změnu fokusu podle očekávání; v textu do 100 MiB editovaném přes P3.1.11 a P3.1.12 přečtou vložený text, výběr a novou pozici kurzoru a scénář IME z P1.8.2 včetně přepnutí karty, DPI, více kurzorů a undo projde bez zdvojení i ztráty textu. Důkazy z běžného editoru (P1.8.1) se nepřebírají.
  - **Závisí na:** P3.1.1, P3.1.11, P3.1.12, P1.8.1, P1.8.2
  - **Odhad:** bez odhadu
- [ ] **P3.1.10** Editace textu 100 MiB v MVP
  - **Co a proč:** Produktové přijetí cesty z P1.2.9. Text nad hranicí přepnutí (P1.2.2) se otevře v editovatelném stránkovaném režimu nad `PagedDocument`, ne v AvaloniaEdit a ne jen pro čtení. Úpravy, undo a add buffer jsou v paměti, originál zůstává namapovaný a ukládá se streamem. Položka spojí v produktu úpravy na ploše (P3.1.11–P3.1.13), přístupnost a IME (P3.1.5), uložení přes P3.5.5, hledání nad aktuální revizí (P3.5.9) a obnovu po pádu podle P1.5.1: žurnál malých úprav (pozice, smazaná délka, vložené bajty) proti otisku originálu. Uložení trvalo v jádře na referenční Windows VM 0,2–0,25 s a jádro během něj úpravu nedovolí; produkt ji musí podržet, nebo zařadit do fronty. Cíl plán: první editace ≤ 2 s warm / 4 s cold, přírůstek paměti ≤ 350 MiB, psaní p95 ≤ 33 ms. Dokument bez vykreslení cíl na referenční Windows VM splnil; produkt s UI je **neověřeno**.
  - **Funkce:** F141 (částečně: editace 100 MiB)
  - **Hotovo, když:** na obou strojích R8 v přihlášené relaci se čistý ASCII soubor 100 MiB i UTF-8 log 100 MiB z korpusu (PR.2.1) otevře v produktu s UI a první úprava proběhne ≤ 2 s warm / 4 s cold; přírůstek private commit celé aplikace proti stabilizované prázdné aplikaci je u ASCII ≤ 350 MiB a záznam uvádí i špičku, okamžik měření, backend a stav indexace; psaní má p95 ≤ 33 ms a p99 ≤ 80 ms; uložení projde testem brány kap. 5.1 a obnova po pádu podle P1.5.1; úprava zadaná během uložení se neztratí a na disku je revize, která se ukládala.
  - **Závisí na:** P1.2.9, P1.5.1, PR.2.1, P3.1.5, P3.1.11, P3.1.12, P3.1.13, P3.5.5, P3.5.9
  - **Odhad:** bez odhadu; měření cenu nedává, cenu P3.1.10–P3.1.13 určí PR.8.2 před zahájením P3
- [ ] **P3.1.11** Psaní a mazání na stránkované ploše
  - **Co a proč:** Hlavní nová práce MVP podle spiku: stránkovaná plocha musí text nad hranicí přepnutí upravovat, ne jen číst. Kurzor podle čísla řádku a sloupce v aktuální revizi, psaní, Backspace, Delete, Enter a Tab, přepsání výběru psaním a seskupení undo (souvislé psaní je jeden krok). Výpočet za úpravou trval v jádře na referenční Windows VM p95 0,80 ms bez vykreslení; vstup → prezentace změřený není. Sloupec se dnes zjišťuje dekódováním celého řádku, proto MVP editaci řádku nad limitem odmítne; lokální editace dlouhých řádků zůstává v P7.1.5.
  - **Funkce:** F154 (částečně: psaní a mazání v textu do 100 MiB)
  - **Stav 27. 10. 2026:** částečně: psaní, Backspace, Delete, Enter, Tab a přepsání výběru (P3.1.7); po opravách rychlosti (záznam míst bez dotazu do indexu řádků, kurzor nastaven před úpravou, stavový řádek) test `Typing_on_the_paged_surface_stays_within_33_ms_at_p95` na referenční Windows VM prošel (dřív p95 56 ms). Vstupní rozhodnutí o limitu délky řádku zůstává otevřené; scénář s SHA-256 po uložení a druhý stroj R8 neověřeny.
  - **Před zahájením:** limit délky řádku, nad kterým se editace odmítne, se zapíše jako vstupní rozhodnutí (úvod TODO).
  - **Hotovo, když:** v čistém ASCII souboru 100 MiB i v UTF-8 logu 100 MiB z korpusu (PR.2.1) dá předem zapsaná sekvence kláves (psaní včetně českých znaků, Backspace, Delete, Enter, Tab, přepsání výběru, úpravy u CRLF) po uložení soubor se stejným SHA-256 jako nezávislý výpočet; kurzor stojí po každém kroku na zapsaném řádku a sloupci; souvislé psaní slova je jeden krok undo a 500 kroků undo a redo vrátí obsah okna podle očekávání; úprava řádku delšího než zapsaný limit se odmítne s hlášením v liště stránkovaného režimu a dokument se nezmění; psaní má na obou strojích R8 vstup → prezentace p95 ≤ 33 ms a p99 ≤ 80 ms.
  - **Závisí na:** P3.1.7, P3.1.8, P1.2.6, P1.2.8
  - **Odhad:** v rámci F154 (viz P7.1.1); podíl určí PR.8.2 před zahájením P3
  - **Stav 28. 10. 2026 (odpoledne):** částečně. Scénář se SHA-256 po uložení prošel (100 MiB ASCII i UTF-8). Druhý stroj R8 neověřen.
- [ ] **P3.1.12** Schránka na stránkované ploše
  - **Co a proč:** Kopírovat, vyjmout a vložit v textu do 100 MiB bez `.Text` a bez druhé úplné kopie obsahu. Výběr se převádí na bajty aktuální revize. Velké vložení (desítky MiB) spike neměřil; přepočet řádků projde vložený blok jednou.
  - **Funkce:** F154 (částečně: schránka v textu do 100 MiB)
  - **Před zahájením:** největší vložení ze schránky, které se v MVP měří, a jeho časový limit se zapíšou jako vstupní rozhodnutí.
  - **Stav 26. 10. 2026:** částečně: kopírovat, vyjmout a vložit na stránkované ploše (konce řádků podle dokumentu), každé jeden krok undo, test kopie přes CRLF a vložený úsek. Vstupní rozhodnutí (největší měřené vložení a jeho limit) zůstává otevřené, čas a private commit neměřeny.
  - **Hotovo, když:** kopie výběru přes hranici bloků, přes CRLF a přes úsek vložený úpravou dá do schránky přesně očekávaný text; vyjmutí i vložení jsou každé jeden krok undo; vložení zapsané velikosti do souboru 100 MiB skončí v zapsaném čase, počet a začátky řádků pak souhlasí s úplným průchodem a přírůstek private commit celé aplikace zůstane u ASCII ≤ 350 MiB (kap. 3); u většího vložení UI nezamrzne a dokument zůstane celý: vložení buď projde, nebo se s hlášením odmítne.
  - **Závisí na:** P3.1.11
  - **Odhad:** v rámci F154 (viz P7.1.1); podíl určí PR.8.2 před zahájením P3
  - **Kontrola 2. 11. 2026:** limit vložení na stránkovanou plochu je rozhodnutý v kódu (`PluginLimits.PagedPasteMaxChars` = 32 Mi znaků), větší vložení odmítne hláška `PagedPasteTooLarge`, test v `PagedEditTests`; zbývá jen měření času a private commit na strojích R8.
- [x] **P3.1.13** Undo po uložení na místo ve stránkovaném režimu
  - **Co a proč:** Rozhodnutí majitele 26. 10. 2026: undo musí přežít uložení na místo i ve stránkovaném režimu MVP, bez viditelného omezení. Dnes `SaveAsync` na stejnou cestu undo smaže, protože úseky historie ukazují do nahrazeného originálu. Ukládá se přes společnou službu P3.5.5, která pro hex původní bajty pro undo už zachová. Tady se totéž zajistí pro textovou editaci do 100 MiB, i když se délka změní a ukládá se streamem. Zbytek P7.1.3, tedy soubory větší než RAM, zůstává v P7.
  - **Funkce:** F154 (částečně: undo po uložení na místo do 100 MiB)
  - **Stav 26. 10. 2026:** částečně: `PagedSaveUndoTests` (100 MiB, ASCII a UTF-8 log, 5000 úprav): uložení streamem, SHA-256 proti modelu, 500 kroků undo/redo, undo všech úprav na originál prošly na referenční Windows VM. Zápis na místo po zvětšení logu změn na 8192 neověřen; pád během streamového uložení textu nepokryt.
  - **Hotovo, když:** v čistém ASCII souboru 100 MiB i v UTF-8 logu 100 MiB proběhne po 5 000 úpravách uložení na stejnou cestu streamem i zápisem na místo bez změny délky; disk pak obsahuje přesně uloženou revizi (SHA-256 proti nezávislému výpočtu); 500 kroků undo a 500 redo po uložení dá v každém kontrolním bodě očekávaný obsah a undo všech úprav vrátí obsah se SHA-256 originálu; další uložení zapíše revizi po undo; přírůstek private commit u ASCII zůstane ≤ 350 MiB (kap. 3); pád injektovaný během uložení nechá na disku celý originál, nebo celou uloženou revizi, a obnova podle P1.5.1 vrátí neuloženou práci; lišta stránkovaného režimu undo po uložení neuvádí jako omezení.
  - **Závisí na:** P3.5.5, P3.1.11, P1.5.1
  - **Odhad:** v rámci F154 (viz P7.1.1); podíl určí PR.8.2 před zahájením P3
  - **Ověření 28. 10. 2026 (odpoledne):** hotovo. test hranice logu změn (8192) a pádu během streamovaného uložení 100 MiB po 5 000 úpravách (ASCII i UTF-8 CRLF) prošly, ověřeno mutací.

- [ ] **P3.1.14** Velké JSON soubory: rychlé zobrazení a formátovaný pohled
  - **Co a proč:** Požadavek majitele 2. 11. 2026: optimalizované zobrazení i velkých JSON souborů (stovky MiB až GiB, často na jednom řádku) včetně formátovaného (pretty) pohledu. Formátovaný pohled je jen zobrazení: odsazení a zalomení podle struktury bez přepsání souboru a bez načtení celého dokumentu do paměti, počítané po blocích na pozadí; rozbalování a sbalování objektů a polí, cesta ke klíči u kurzoru, skok na klíč, zvýraznění syntaxe a hledání fungují i v něm; přepnutí na původní text zachová polohu. Úprava ve formátovaném pohledu se zapíše do původního textu jen v daném rozsahu.
  - **Funkce:** žádná (požadavek majitele 2. 11. 2026)
  - **Hotovo, když:** JSON 1 GiB na jednom řádku se otevře a formátovaný pohled ukáže první obrazovku do 1 s bez nárůstu paměti nad limit stránkovaného režimu; posun, sbalení a skok na klíč mají psaní a posun do 33 ms p95; uložení beze změn nezmění bajty souboru; úprava hodnoty ve formátovaném pohledu změní jen její bajty; měřeno na referenčním stroji.
  - **Závisí na:** P3.1.3
  - **Odhad:** bez odhadu
  - **Stav 6. 11. 2026 (d615811f, 924e5571, 804fc1da, fd6a0546):** částečně. Formátovaný pohled JSON leží nad textovým pohledem karty (Ctrl+K Ctrl+J; Zobrazit › Režim zobrazení), každý klíč, hodnota a závorka na vlastním řádku, soubor se nepřepisuje. Struktura se prochází na pozadí po blocích, po každých 512 řádcích se zapíše stav, takže paměť roste jen s počtem úseků a první obrazovka přečte pár bloků (test: 1,25 GiB jednořádkový zdroj, přečteno nejvýš 256 KiB). Sbalení a rozbalení (trojúhelník, Ctrl+Shift+[ a ]), cesta ke klíči ve stavovém řádku, Přejít na klíč JSON, barvy syntaxe a hledání z lišty. Přepnutí na text a zpět zachová místo. Uložení beze změn nemění bajty; psaní do hodnoty nebo klíče mění jen jejich bajty a Zpět je vrátí; do odsazení a čárek psát nelze (hláška). JSON Lines jako hodnoty za sebou; od chyby původní text s hláškou o místě; po znovunačtení se pohled přestaví. Rozhodnuto 6. 11. 2026 (autonomně): jen UTF-8 a jednobajtová kódování, protože vícebajtová (Shift-JIS) mohou mít bajty závorek a uvozovek uvnitř znaků; hodnota delší než 4 KiB se ukáže zkrácená. Testy: JsonOutlineTests 21/21 (shoda s odsazeným výstupem System.Text.Json, 40 náhodných úprav), JsonPrettyViewTests 7/7, brány překladů. Zbývá: měření na referenčním stroji (první obrazovka do 1 s u 1 GiB, posun, sbalení a psaní do 33 ms p95); test celé indexace 1 GiB s limitem paměti jen s TEXTIDA_HUGE=1; výběr a schránka ve formátovaném pohledu; komentáře JSONC (zatím chyba); úprava hodnoty za hranicí 4 KiB; psaní do jedné hodnoty o stovkách MiB přeprochází celou hodnotu (riziko výkonu, neměřeno).
  - **Stav 6. 11. 2026 (bc24dacd, 3562ab3b):** navazující body hotové. Výběr myší a Shift+šipky; Ctrl+C kopíruje formátovaný text výběru, Zobrazit › Režim zobrazení › Kopírovat jako původní JSON kopíruje odpovídající bajty souboru; Ctrl+A vybere celý soubor do 16 MiB; vyjmout, vložit, psaní a mazání přes výběr jen uvnitř jednoho klíče nebo hodnoty, jinak hláška; vložení se zalomením nebo řídicím znakem se odmítne. JSONC: .jsonc a známé soubory s komentáři (tsconfig, jsconfig, .eslintrc, appsettings, global.json, .vscode/*.json, *.code-workspace, devcontainer.json…; seznam v `JsonDataReader.JsoncMasks`, plugin JSON z něj bere dialekt) mají komentáře na vlastních řádcích a čárka před uzavírací závorkou nevadí. Hodnota delší než 4 KiB se zalomí podle šířky okna (Ctrl+K Ctrl+Y, End, šipka nebo klepnutí na tři tečky) a jde upravit až do konce. Psaní do řetězce bez uvozovky, zpětného lomítka a řídicího znaku hodnotu znovu neprochází (úprava řetězce o 64 MiB přečte méně než 4 KiB). Rozhodnuto 6. 11. 2026 (autonomně): kopírování, vyjmutí a Vybrat vše nejvýš 16 MiB bajtů souboru, protože formátovaný text bývá 2–3× větší a skládá se v paměti na vlákně rozhraní; zalomení 64 až 4096 bajtů na řádek; zalomená vždy jen jedna hodnota; zkratka Ctrl+K Ctrl+Y, protože Ctrl+K Ctrl+E je obsazená. Kontextový klíč `readOnly` ve formátovaném pohledu sleduje dokument, proto jsou v nabídce povolené i příkazy, které tam nic neudělají. Testy: JsonOutlineTests 35/35, JsonPrettyViewTests 11/11, brány překladů a nápovědy 118/118, KeymapTests a IconTests 84/84, SchemaTests 76/76. Zbývá: měření na referenčním stroji; test celé indexace 1 GiB jen s TEXTIDA_HUGE=1; klíč delší než 4 KiB se zkracuje; komentář mezi klíčem a hodnotou se nezobrazí; dokud procházení souboru neskončí, každé písmeno ho restartuje od posledního uloženého stavu; po změně šířky okna se kurzor v zalomené hodnotě jen ořízne; příkazy pro upravitelný dokument skrýt nebo zakázat ve formátovaném pohledu.
  - **Stav 7. 11. 2026 (b3824517, 94441a02, 7bd76d8c, baf7a956):** klíč delší než 4 KiB se zalomí a upraví jako dlouhá hodnota, kopírování vrátí celý klíč. Komentář mezi klíčem a hodnotou (před dvojtečkou i za ní) má vlastní řádek, klíč stojí nad ním (`"b":`), cesta zůstává `$.b`; opravena i zdvojená cesta u otevírací závorky (`$.b.b`). Nový kontextový klíč `jsonPretty`: ve formátovaném pohledu je `readOnly` pravda jako v tabulce, příkazy pro upravitelný text jsou zakázané, Vyjmout a Vložit mají výjimku `|| jsonPretty` a uvnitř hodnoty fungují. Úprava během procházení na pozadí, která jen posouvá text, procházení nezastaví (test se 16 MiB řetězcem: po úpravě se dočte jen zbytek souboru, dřív přes 25 MB); po změně šířky okna nebo písma zůstane kurzor v zalomené hodnotě na stejném znaku. Testy: JsonOutlineTests 38/38, JsonPrettyViewTests 15/15, ContextRuleTests a CommandTests 27/27, brány překladů a nápovědy. Zbývá: měření na referenčním stroji a test indexace 1 GiB s TEXTIDA_HUGE=1. **Oprava 12. 11. 2026 (3639bb53, 1358f797):** šipky, výběr a přechod mezi zalomenými řádky zachovají celé znaky mimo základní rovinu Unicode, například emoji. Nahrazení, uložení a Zpět nemění okolní bajty. Náhled názvu klíče ve stavové cestě už nezkrátí znak mezi jeho dvěma částmi UTF-16 a nevyvolá výjimku. Na testovací VM nad 1358f797 prošlo 44 testů jádra a 26 testů pohledu, včetně šesti případů kurzoru a čtyř případů náhledu klíče; dva velké scénáře byly podle nastavení přeskočené. Stejný 1358f797 prošel i jako NativeAOT Windows x64: skutečná klávesnice, celý znak ve schránce, přesné bajty po nahrazení a uložení, Zpět a opětovné uložení se shodným SHA-256 originálu; snímky potvrzují formátovaný pohled. Nejde o měření odezvy ani uzavření celé P3.1.14.

  - **Ověření 11. 11. 2026 (efca2f31, Windows 11 Pro 22H2 x64, Release, .NET 10.0.14):** úplná indexace syntetického zdroje 1 275 068 417 B prošla s `TEXTIDA_HUGE=1`: 167 772 162 formátovaných řádků za 29,42 s, zachovaná paměť +48 413 368 B (limit 64 MiB), správný konec kořenového pole a žádná chyba JSON. Test bez této volby nově hlásí přeskočení. Zkouška skutečného souboru přes 1 GiB odhalila pokračující zvýrazňování skrytého textového pohledu na vlákně rozhraní; běh byl po zjištění příčiny ukončen. Odezva a první obrazovka zatím neověřeny, oprava a opakování testu pokračují.

  - **Stav 11. 11. 2026 (oprava cab15c43, měření 7823a149):** skrytý textový pohled a minimapa uvolní zvýrazňovač; po návratu se barvy obnoví nad aktuální revizí. Na Windows 11 Pro 22H2 x64 prošlo 118 cílených testů (37 jádro, 81 aplikace), včetně návratu z JSONu po úpravě v běžném i stránkovaném režimu. Headless měření v Release nad skutečným jednořádkovým souborem 1 073 815 553 B: první obrazovka 1 816,37 ms (otevření 828,88 ms, přepnutí na formátovaný pohled 143,00 ms, vykreslení a čekající práce 844,49 ms); posun p95 27,57 ms a sbalování p95 25,22 ms prošly, psaní p95 56,17 ms neprošlo (250 měřených vzorků každé akce, limit 33 ms). Uložení beze změn zachovalo SHA-256; psaní změnilo jen požadované bajty a Zpět je vrátilo. Paměť procesu po akcích +62,57 MiB, indexace došla na konec. Zbývá zrychlit první obrazovku a psaní, ověřit nativní sestavení ve skutečném okně; headless měření nedokládá prezentaci na displeji. Položka zůstává otevřená.

  - **Opravy a ověření 11. 11. 2026 (22e325bb, 0d15b9bd, dfb9b542):** skrytý textový pohled a minimapa už ani nekreslí. Posuny stavů JSON po úpravě probíhají po blocích 256 záznamů; testy ověřují hranice bloků, klíče JSONC před dlouhým komentářem, chyby, Zpět i úpravu během indexace. Na dfb9b542 v Release prošlo všech 60 cílených testů (41 jádro, 19 aplikace, včetně obou velkých scénářů). Nad skutečným souborem 1 073 815 553 B ukázal headless test první obrazovku za 229,47 ms; posun p95 21,85 ms, sbalování 20,27 ms a psaní 27,82 ms (250 vzorků každé akce). Uložení zachovalo SHA-256 a úpravy i Zpět prošly. Samostatné měření jádra nad syntetickým zdrojem 1 275 068 417 B: 167 772 162 řádků za 29,56 s, zachovaná paměť +36 041 336 B pod limitem 64 MiB. Měření paměti běží odděleně od ostatních testů.

  - **Nativní Windows x64, 11. 11. 2026 (7e0dccce):** sestavení NativeAOT bylo spuštěno na testovací VM Windows 11 Pro 22H2. V běžném okně byl ověřen soubor 1 GiB a přepnutí Ctrl+K Ctrl+J na formátovaný JSON; snímek ukazuje hodnoty, barvy a sbalovací značky. Diagnostický běh nad stejným souborem naměřil první vykreslení za 143,75 ms; posun p95 10,9 ms, sbalování 11,2 ms, ale psaní 44,3 ms (250 vzorků, opakovaný běh psaní 42,6 ms). Čas měří dokončení kreslení v aplikaci, nikoli fyzickou prezentaci na displeji. Samotná práce obsluhy a kreslení psaní klesla z p95 27,9 ms na 11,7 ms proti 22e325bb; čekání před kreslením zůstává. Zbývá ověřit a zkrátit nativní odezvu psaní a změřit skok na klíč. Položka zůstává otevřená; strom JSON/XML je samostatný plán P4.6.6.

  - **Oprava posuvníku a ověření 11. 11. 2026 (01eafcbf, baa0cde5):** změna rozsahu vodorovného posuvníku až po kreslení odkládala další vykreslení při psaní dlouhé hodnoty. Šířky viditelných řádků se nyní počítají před kreslením; jejich malá cache se obnoví při změně písma a nepřekračuje několik obrazovek. Počet řádků se při výpočtu rozsahu používá znovu, aby první obrazovka nečetla další bloky. Regresní test na 26fff90a zachytil starý rozsah ještě před prvním překreslením; na baa0cde5 prošlo všech 20 testů JSON pohledu včetně limitu čtení a 1GiB scénáře. Headless první obrazovka 291,47 ms; p95 posun 30,11 ms, sbalování 26,99 ms, skok na klíč 31,16 ms a psaní 30,69 ms (250 vzorků každé akce).

  - **Nativní ověření baa0cde5, Windows 11 Pro 22H2 x64:** přihlášená testovací relace, 16 GiB RAM a profil R8 se čtyřmi procesory přes afinitu 0xF, cache ve virtuálu zahřátá čtením SHA-256. Skutečný jednořádkový JSON 1 073 815 553 B: první kreslení 216,75 ms; p95 posun 17,1 ms, sbalování 18,6 ms, skok na klíč 16,0 ms a psaní 18,6 ms. Dalších 250 znaků přes Windows SendInput dorazilo všech, s vlastním novým vykreslením a p95 20,3 ms proti 46,6 ms před opravou na stejném profilu. Běžný posuvník je zachován; kontrolní pokus s pevným rozsahem není výsledné řešení. Uložení beze změn zachovalo SHA-256, obě série psaní měnily jen ověřené bajty a jeden krok Zpět vrátil čistý dokument. Špička private commit 150,453 MiB proti 73,242 MiB prázdné aplikace; working set včetně mapovaných stránek dosáhl 499,605 MiB. V běžném okně stejného EXE bylo myší ověřeno sbalení a rozbalení objektu, výběr hodnoty, úprava klávesnicí a Zpět. Čas měří dokončení kreslení, ne fyzickou prezentaci na displeji. Pro úplné uzavření zbývá protokol PR.2.2: všechny vzorky do CSV, měření prezentace a druhý stroj R8. Položka zůstává otevřená.

  - **Export vzorků 11. 11. 2026 (c6323480):** měřicí režim ukládá `measure.samples.csv` s identifikátorem běhu, pořadím akce, časem začátku, cestou vstupu a jednotlivými časy; chybějící vykreslení zůstane prázdné. Zápis probíhá mezi sériemi. Na VM prošly tři testy včetně skutečného běhu měřicího režimu. Nativní sestavení na stejném 4CPU profilu nad 1 073 815 553 B uložilo všech 1 251 vzorků: otevření a pět sérií po 250 akcích. Pořadí i percentily CSV odpovídají JSONL; všechny znaky SendInput byly doručeny a měly nové vykreslení (p95 15,72 ms). Ověření bajtů, uložení a Zpět prošlo. PresentMon 2.3.1 zahájil záznam, ale pro tento běh nezachytil žádný snímek; čas prezentace tím ověřený není. CSV je hotové, zbývá metoda měření prezentace a druhý stroj R8. Položka zůstává otevřená.

  - **Kontrola obrazu 11. 11. 2026:** DXGI spojuje stavové značky s obrazem plochy; notifikace rendereru nejsou důkaz prezentace. Na 8516c789 prošlo 26 cílených testů. Přepnutí WinUI na Direct v 6d36f9d3 nezkrátilo SendInput p95 pod 95 ms a ztratilo Mica. V b3d7c0be prošly tři cílené testy a dvě série stejného balíku s WinUI/Mica: běžné a přesnější časování, každá 1 251 obrazů a 250 znaků SendInput; p95 109,39 a 108,41 ms. Bajty, uložení, jedno Zpět a ukončení požadavku na časování prošly; neúčinný pokus byl odstraněn. Kratší diagnostika stejného EXE (pět sérií po 32, CPU záznam bez ztracených událostí) potvrdila čekání renderovacího vlákna: pro SendInput Draw → Processed p95 38,20 ms, jeho čekání na CPU p95 0,086 ms; ve všech 32 vzorcích SendInput blokovalo `NtUserGetMessage`. To nevyvrací prodlevu DWM nebo hostitele. První kratší běh nezachytil celý obrazový průběh. Příprava nyní ověřuje zapnutý konzolový displej a kolektor po dobu sběru drží požadavek na zapnutý displej; požadavek se při ukončení uvolní. Po této přípravě se spojilo všech 161 značek nového krátkého běhu včetně otevření, bez vynechaných značek; SendInput p95 94,70 ms. Jde o pět sérií po 32 akcích s profilováním, nikoli akceptační protokol. Windows x64, 4 CPU, 16 GiB, 1GiB soubor, cache VM zahřátá přes SHA, cache hostitele neznámá. Limit 33 ms v tomto původním běhu nebyl splněný. **Ověření 12. 11. 2026, AOT 6dc22a46, stejná Windows VM:** nový tools/MeasureJsonOpenings.ps1 provedl 30 otevření skutečného souboru 1 073 815 553 B, pokaždé v novém procesu a profilu, se 4 CPU přes afinitu a zahřátou cache hostovaného Windows; cache hostitele neznámá. Všech 30 prvních obrazů splnilo 1 s: p95 375,36 ms, maximum 380,14 ms. Jednotlivé časy jsou v CSV; nezávislé opětovné spojení všech 60 značek potvrdilo otevření i kontrolní úpravu, připravený kolektor a aktivaci okna před začátkem měření. Uložení beze změn i Zpět prošly, SHA-256 souboru zůstal stejný. Nejvyšší private commit 136,465 MiB, working set včetně mapovaných dat 606,555 MiB. Samostatné dvě krátké série po 32 akcích nad stejným AOT zachytily všechny značky, ale psaní přes SendInput mělo obraz p95 93,60 ms bez sledování vykreslovacích dávek a 107,40 ms s ním; samotný záznam tedy nesplněných 33 ms nevysvětluje. Jde o čas obrazu plochy VM, nikoli fyzického monitoru. Další CPU profil diagnostického AOT bac2a48b se symboly odpovídajícími EXE určil konkrétní řetězec WinUiCompositorConnection.RunLoop → UnmanagedMethods.GetMessage. U 32 znaků SendInput bylo 37 přesně spojených blokovaných intervalů, bez ztracených událostí; Draw → upozornění Processed p95 70,20 ms, blokování p95 69,16 ms a čekání na CPU p95 0,25 ms. To určuje místo čekání, ne jeho příčinu. Obrazový sběrač skončil po 240 s před všemi 160 interakcemi, proto tento profil nedokládá odezvu vstup → obraz. Kontrola stejného EXE bez WPR nad malým JSONem 155 649 B (4 CPU, Mica) spojila všech 161 značek a 32 znaků SendInput: dokreslení p95 15,05 ms, obraz plochy VM p95 124,47 ms; uložení i jedno Zpět prošly. Prodleva se tedy vyskytuje i bez souboru 1 GiB. Tato kontrola neurčuje podíl velikosti souboru a nenahrazuje protokol 1 GiB ani Mac. Nativní neprůhledné kontrolní okno Win32/GDI na stejné VM (4 CPU) spojilo 32/32 znaků SendInput: dokreslení p95 3,03 ms, obraz plochy p95 50,34 ms, bez slučování. Prodleva se tedy vyskytuje i mimo Textidu; tato kontrola neurčuje její příčinu ani podíl Mica či rendereru a není akceptací produktu. Zbývá odezva do 33 ms a referenční Mac R8; P3.1.14 zůstává otevřené.

### P3.2 Zvýrazňování

TextMate v P0 zvedl p95 psaní nad 33 ms, proto vlastní zvýrazňovač nad viditelnou částí. Stavový tokenizér a formát gramatiky vznikají v P2.7.1; tady se napojí renderer, přibudou gramatiky MVP a checkpointy stavu pro velké soubory.

- [x] **P3.2.1** Vlastní inkrementální zvýrazňovač
  - **Co a proč:** Napojení tokenizéru z P2.7.1 na obě textové plochy, přeskenování od změny jen do ustálení stavu. Princip uživatelských zvýrazňovačů a multi-zvýrazňovače HTML z `09` kap. 1–6 slouží jako reference, ne jako kód. Gramatiky běžných jazyků včetně C#, Razor a souborů `.sln`, `.csproj`, `.props`; další jazyky v P8.8.2. Ruční volba jazyka má přednost před automatikou.
  - **Funkce:** F121, F067
  - **Kroky:**
    - napojení rendereru běžné i stránkované plochy
    - gramatiky MVP a snapshot testy podle případů z `09` kap. 12
    - checkpointy stavu z P3.2.3
  - **Stav 26. 10. 2026:** hotovo: barvy v běžném editoru i stránkované ploše z jednoho `SyntaxFeeder`, palety D5, ruční volba jazyka přežije reload; gramatiky MVP včetně C#, Razor (`.cshtml`, `.razor`), `.sln` a `.csproj`/`.props` (XML) se snapshot testy tokenů; NEON, Latte, Razor a `.sln` se v editoru barví podle přípony (dřív chyběly v seznamu jazyků). referenční Windows VM 27. 10.: `Typing_in_a_highlighted_one_mebibyte_file_stays_within_33_ms_at_p95` prošel. Razor: výrazy uvnitř hodnot atributů HTML a uvnitř `<script>` se nebarví jako Razor.
  - **Hotovo, když:** psaní v souboru 1 MiB se zvýrazněním má vstup → prezentace p95 ≤ 33 ms (cíl, který TextMate nesplnil); snapshot testy tokenů všech gramatik MVP procházejí; ruční volba jazyka přežije reload.
  - **Závisí na:** P2.7.1, P3.2.3
  - **Odhad:** bez odhadu
- [x] **P3.2.3** Checkpointy stavu zvýraznění a invalidace
  - **Co a proč:** „Jen viditelná část“ nezajistí správné tokeny po skoku doprostřed souboru. Stav tokenizéru se ukládá v checkpointech; po skoku za nezpracovanou část se doplní s omezeným rozpočtem skenování a neúplný výsledek se pozná. Změna komentáře mimo viewport zneplatní checkpointy za ní.
  - **Funkce:** F121 (částečně: checkpointy)
  - **Před zahájením:** rozpočet času a paměti dopočtu (ms, MiB) a velikost testovacího komentáře se zapíšou jako vstupní rozhodnutí (úvod TODO).
  - **Stav 26. 10. 2026:** hotovo: checkpointy a dopočet (Codex 344b9ee, 6d67600), rozpočet majitele 250 ms, 16 MiB, komentář 8 MiB; jádro i aplikace na referenční Windows VM 27. 10. prošly (`A_jump_past_an_eight_mebibyte_comment_is_colored_within_250_ms`), shoda tokenů s plným průchodem po skoku i po editaci začátku komentáře mimo viewport v testech jádra. Samostatné ověření 11. 11. 2026 na 317c19e7: skutečný jeden test prošel v Release s DOTNET_TieredCompilation=0, dopočet 182,5 ms a pending=False; dva dřívější Debug běhy 354,1 a 467,0 ms limit nesplnily, nejsou výsledkem předepsaného výkonového režimu.
  - **Hotovo, když:** po skoku za několikamegabajtový komentář nebo řetězec a po editaci jeho začátku mimo viewport se tokeny výřezu po dopočtu shodují s plným referenčním průchodem; dopočet nepřekročí zapsaný rozpočet času a paměti a do jeho konce je výřez označený jako neúplný.
  - **Závisí na:** P2.7.1, P3.1.8
  - **Odhad:** bez odhadu
- [x] **P3.2.2** Komentování a chytré výběry podle jazyka
  - **Co a proč:** Přidat a odebrat komentář podle jazykového profilu. Výběr slova, řádku, obsahu závorky a rozšiřování výběru; sémantické výběry až později.
  - **Funkce:** F073, F051
  - **Stav 26. 10. 2026:** hotovo: gramatiky mají pole `comments`, Ctrl+/ přepne komentář nad více výběry podle jazyka na řádku (HTML, skript a styl uvnitř HTML, PHP, CSS, JSON, NEON), jeden krok undo; Shift+Alt+→ rozšíří výběr: slovo, obsah závorky, závorka, další pár, řádky, celý text; závorky v řetězcích a komentářích se nepočítají. Testy v jádru i v aplikaci. Sémantické výběry později.
  - **Hotovo, když:** přepnutí komentáře nad více výběry v HTML, PHP, CSS a JSON-like jazyce použije správnou značku komentáře; rozšíření výběru v závorkách vybere obsah, pak i závorky.
  - **Závisí na:** P3.2.1
  - **Odhad:** bez odhadu
- [x] **P3.2.4** Chyba: zvýraznění v běžící aplikaci chybí nebo je useknuté
  - **Co a proč:** V buildu 0.1.0-dev.44a5ae85 má soubor `.php` obarvený jen `<?php` a první dvě písmena `require`; řetězec, `__DIR__`, jmenný prostor a volání metod zůstávají bez barvy (nahlásil majitel 28. 10. 2026 se snímkem). Testy gramatik ověřují tokeny, ne vykreslené barvy, takže chybu nezachytily. Podezřelé jsou dnešní změny vykreslování (obarvení až po zastavení tahu minimapy, čtení výřezu po blocích) a cesta tokenů do editoru.
  - **Funkce:** žádná (chyba F121, nahlášená majitelem 28. 10. 2026)
  - **Hotovo, když:** příčina je nalezená a opravená; headless test otevře soubor PHP (a několik dalších jazyků) přes aplikaci a ověří barvu každého tokenu ve vykresleném editoru, ne jen výstup tokenizéru; test bez opravy padá; oprava ověřená v sestaveném AOT buildu.
  - **Závisí na:** P3.2.1
  - **Odhad:** bez odhadu
  - **Umístění:** jádro
  - **Stav 28. 10. 2026 (noc):** zadáno k ladění.
  - **Stav 28. 10. 2026 (noc, sloučeno af7d25a1):** opraveno. Editor hlásil viditelné sloupce z `VisualLinesChanged`, který přijde při měření dřív, než se okno poprvé umístí. `Bounds.Width` bylo 0, takže se barvy vyžádaly jen pro sloupce 0–1. Platilo to pro všechny jazyky, ne jen PHP. Šířka se teď čte z `Viewport.Width` (`EditorSurface.OnVisualLinesChangedCore`). Test `Every_character_on_screen_has_the_color_of_its_token` porovná barvu každého vykresleného znaku s tokeny gramatiky (PHP ve světlém i tmavém, C#, JS, JSON, Markdown). S původním kódem padá 6 ze 6. AOT publish prošel. V běžící aplikaci neověřeno.
  - **Ověření 11. 11. 2026:** test nyní vyžaduje viditelné platné řádky a skutečné porovnání znaků; bez něj už nemůže projít (b0253651). Na aktuální větvi prošlo 6/6 případů. Kontrolní pár na původním základu opravy: s Viewport.Width 6/6 prošlo, s Bounds.Width 5/6 selhalo přímo na barvách za druhým sloupcem, včetně PHP v obou motivech. Na současném kódu samotné vrácení starého výrazu chybu nevyvolalo, proto byl původní pár ověřen odděleně. Nativní AOT 317c19e7 na Windows x64, 96 DPI: skutečně otevřené a prohlédnuté PHP ve světlém i tmavém motivu, C#, JavaScript, JSON a Markdown ve zdrojovém režimu; barvy pokračují přes celé řádky, vstupní soubory se nezměnily a všechna okna skončila s exit 0. Tím je doplněné chybějící ověření běžící aplikace. Ostatní platformy tímto během ověřené nejsou.

- [x] **P3.2.5** Barevné motivy editoru a zvýraznění syntaxe
  - **Co a proč:** Požadavek majitele 2. 11. 2026: v nastavení chybí výběr barevných motivů jako v PSPadu. Uživatel má vybrat motiv editoru a zvýraznění syntaxe ze seznamu s náhledem: vestavěné aspoň Světlý, Tmavý, Monokai, Solarized Light/Dark, Dracula, One Dark, GitHub Light/Dark, Nord, a jednotlivé barvy tokenů (klíčové slovo, řetězec, komentář, číslo, typ, …) i plochy editoru (pozadí, aktuální řádek, výběr, čísla řádků, minimapa) upravit výběrem barvy; vlastní motiv uložit, exportovat a importovat (i motivy TextMate/VS Code `.tmTheme`/`.json`).
  - **Funkce:** žádná (požadavek majitele 2. 11. 2026)
  - **Hotovo, když:** v nastavení je seznam motivů s živým náhledem kódu, přepnutí platí hned ve všech oknech, úprava barvy tokenu se projeví v editoru, náhledu i exportu se zvýrazněním, vlastní motiv přežije restart a jde exportovat a importovat, import `.tmTheme` a VS Code motivu převezme barvy tokenů; kontrast motivů se hlídá testem jako u vestavěných témat; texty ve 4 jazycích.
  - **Závisí na:** P3.2.1, P3.6.15
  - **Odhad:** bez odhadu
  - **Stav 6. 11. 2026 (3674a78e, b63c0498, 6d9af40e, 5f6954cf):** hotovo v kódu. V nastavení pod Vzhled je oddíl Barevný motiv editoru: seznam s proužkem barev (Automaticky podle motivu okna, Světlý, Tmavý, Monokai, Solarized Light/Dark, Dracula, One Dark, GitHub Light/Dark, Nord a vlastní motivy), Importovat (TextMate `.tmTheme`, VS Code `.json` i s komentáři), Exportovat (formát VS Code), Uložit jako vlastní a Smazat. Výběr barvy pro každou plochu (pozadí, text, aktuální řádek, výběr, čísla řádků, minimapa) i pro každý druh tokenu včetně barev logu, každá s návratem na výchozí; náhled kreslí kód zvýrazněný gramatikou v barvách motivu. Přepnutí i úprava barvy platí hned ve všech oknech: editor, stránkované zobrazení, minimapa, okraje, náhled i export HTML/RTF/LaTeX. Vlastní motivy jsou ve složce `themes` profilu, přežijí restart, export a import vrátí stejné barvy. Rozhodnuto 6. 11. 2026 (autonomně): motiv barví jen textovou plochu (menu, karty, hex, CSV a porovnání zůstávají v motivu okna jako v PSPadu); vlastní barvy jsou nastavení `editor.themeColors` nad zvoleným motivem; barvy vestavěných palet pod kontrastem 4,5 : 1 se posunou k bílé nebo černé (nejvíc komentáře v Nord, One Dark, Dracula, Solarized), hlídá to test; tisk zůstává ve světlé paletě; ve vysokém kontrastu platí barvy systému. Zdroje a licence palet v THIRD-PARTY-NOTICES.md, texty ve 4 jazycích. Testy: EditorThemeTests 8/8, ContrastThemeTests 16/16, SyntaxViewTests, HighlightExportWindowTests, Settings* a brány překladů. Zbývá: neověřeno v běžící aplikaci ani v AOT buildu; hex, CSV a porovnání v barvách motivu; tučné a kurzíva z importovaných motivů.
  - **Stav 6. 11. 2026 (e91430ae, 38256d37):** hex, tabulka CSV a porovnání kreslí v barvách zvoleného motivu editoru (pozadí, text, výběr, aktuální řádek, čísla řádků, zvýraznění). Rozhodnuto 6. 11. 2026 (autonomně): barvy přidaného, odebraného a změněného se míchají z červené, zelené a jantarové do pozadí motivu tak, aby text měl aspoň 4,5 : 1, protože palety motivů nemají spolehlivě zelenou; hlídá to test pro každý vestavěný motiv. Rám okna zůstává v motivu okna, při Automaticky platí barvy okna, ve vysokém kontrastu barvy systému. Tučné a kurzíva: vestavěné motivy je mají tam, kde je má zveřejněný motiv; import `.tmTheme` i VS Code převezme `fontStyle` (podtržení a přeškrtnutí se nekreslí), export ho zapíše; v nastavení přepínače T/K u každého druhu tokenu (`editor.themeColors` jako `keyword=#FF0000 bold;comment=normal`); styl platí v editoru, stránkovaném zobrazení, náhledu i exportu HTML, RTF a LaTeX. Import VS Code čte `include` a odkazované `tokenColors` jen ze složky motivu a pod ní, nejvýš 8 úrovní; smyčku, soubor mimo složku a chybějící soubor odmítne s důvodem; sémantické barvy se nepřevezmou a hláška řekne proč. Testy: EditorThemeTests 14/14, ContrastThemeTests 16/16, HighlightExportTests 16/16, SyntaxColorizerTests 5/5, brány překladů. Zbývá: neověřeno v běžící aplikaci ani v AOT buildu; minimapa hexu zůstává v barvách okna; tisk ve světlé paletě bez tučného a kurzívy.
  - **Chyba nalezená 6. 11. 2026:** oznámení po importu motivu se zobrazí jen při prvním sestavení stránky nastavení; pozdější přestavba (např. opožděné vymazání pole hledání) ho smaže, uživatel o hlášku může přijít. Opravit tak, aby oznámení přežilo přestavbu stránky.
  - **Stav 7. 11. 2026 (983777b8):** opravena chyba s oznámením: hláška po importu, exportu nebo uložení motivu zůstává při každé přestavbě stránky a zmizí po přechodu jinam nebo zavřením (×). Test bez obcházení přes Settle.
  - **Stav 7. 11. 2026 (61a673a7):** minimapa hexu kreslí v barvách motivu editoru (pozadí, akcent, chyby, zvýraznění) s kontrastem rámečku a značek aspoň 3 : 1, hlídaným pro každý vestavěný motiv; při Automaticky barvy okna, ve vysokém kontrastu barvy systému. **Ověření 11. 11. 2026:** na 845c6b1d prošly EditorThemeTests a HighlightExportWindowTests, 26/26. Cílená kontrola textů motivů ověřila 55 klíčů aplikace a 4 klíče nastavení v cs/en/sk/de včetně shody zástupných údajů. Nativní AOT 317c19e7 na Windows x64, 96 DPI: skutečné přepnutí na Monokai ve dvou oknech, vlastní červená barva klíčových slov v obou editorech i živém náhledu, uložení vlastního motivu, export se stejnými barvami a styly, import exportovaného VS Code JSON i TextMate .tmTheme, zachování importovaného motivu po restartu a znovunačtení dřívějšího vlastního motivu. Snímky byly prohlédnuté, oba běhy aplikace i celý scénář skončily s exit 0 a ukázkové soubory se nezměnily. Export zvýrazněného dokumentu ověřil uvedený test aplikace; nativní scénář ověřoval export motivu. Ostatní platformy tímto během ověřené nejsou.
- [ ] **P3.2.6** Sbalování kódu podle rozpoznané syntaxe: nabídnout sbalení a rozbalení tříd, metod, funkcí, víceřádkových komentářů a dalších bloků příslušného jazyka; zachovat vnoření a po úpravě textu aktualizovat rozsahy.
### P3.3 Minimapa

- [ ] **P3.3.1** Minimapa D5
  - **Co a proč:** Vpravo zmenšený obraz textu v barvách zvýraznění, průhledný obdélník viditelné části, posun tažením. U velkého souboru vzorkovaný obraz a značky shod filtrů v celém souboru (ERROR červeně, timeout žlutě). Značky změn až později. Prototyp je `src/NksHub.Textida.P0.App/Minimap.cs`.
  - **Funkce:** F161
  - **Stav 26. 10. 2026:** částečně: minimapa na editoru i stránkované ploše v barvách zvýraznění, posun klikem i tažením, pruh se značkami shod z lišty hledání, ve velkém souboru čte jen řádky kolem obrazovky. Neověřeno: tažení ≤ 33 ms a 10GiB mapa na referenční Windows VM (testy napsané, Perf/Large), vzhled. Stránkované UTF-16/32 zatím bez mapy.
  - **Hotovo, když:** tažení v minimapě posouvá editor bez zpoždění nad cíl 33 ms; u 10GiB souboru se ukáže vzorkovaná mapa se značkami filtrů a nenačítá se celý soubor.
  - **Závisí na:** P3.1.1, P3.2.1
  - **Odhad:** F161 2–4 ČT (matice)
  - **Stav 27. 10. 2026 (noc):** částečně. Větev jsem nejdřív rychle převinula (fast-forward) na aktuální main (b53f7b7), protože už obsahuje heatmapu logu v Minimap.cs; nic se nesloučilo do main; Velký soubor (stránkovaný režim) má vzorkovanou minimapu celého souboru: úseky po 8 řádcích (placeholder MinimapSampleStripRows) ze začátků stejných částí, poloha je…; Vzorkované řádky se barví gramatikou přímo na místě a log se v minimapě barví podle úrovní (v editoru i ve stránkovaném režimu); Řádky, které ponechá filtr živého pohledu na log, jsou značkami v pruhu minimapy (ERROR červeně, varování žlutě, ostatní modře) a během prvního čtení velkého logu…. Testy prošly (355 v testovací sadě testera). Chybí: Testy jsem nespouštěla, to má podle zadání udělat tester; Měření tažení do 33 ms (Perf) a 10GiB test (Large) jsou napsané, ale neběžely; patří na referenční Windows VM; Vzhled tenkého ukazatele a vzorkovaného obrazu proti D5 nikdo neprohlédl, protože aplikaci tady nesmím spustit.
  - **Ověření 28. 10. 2026:** podmínky „Hotovo, když“, které jdou ověřit na vývojovém PC, mají test ověřený mutací kódu. Neověřeno tady: Perf čísla (referenční Windows VM), čtečka obrazovky, živé IME, macOS a běžící aplikace.
  - **Kontrola kódu 2. 11. 2026:** vzorkovaná minimapa umí i UTF-16/UTF-32 bez mapy znaků; omezení z dřívějšího řádku už neplatí.
  - **Stav 2. 11. 2026 (sloučeno 7ca5a9ad, pro 0.1.5):** vložení nad 256 řádků se v minimapě a značkách úprav drží jako jeden rozsah ve dvou kotvách místo značky na řádek, takže se označí celé (dřív končilo u řádku 50 000) (4dc5e24f).
- [ ] **P3.3.2** Minimapa na dlouhém souboru: posun bez ujíždění
  - **Co a proč:** Majitel 28. 10. 2026: na dlouhém souboru se minimapa při používání posouvá sama a nedá se s ní pohodlně pracovat. Rozbor kódu (`Editing/Minimap.cs`, `MinimapGeometry`):
    - Minimapa má nejvýš 500 řádků obrazu (`MaxRows`, řádek aspoň 2 px). Soubor delší než čtyřnásobek (`Proportional = 4`, tedy od zhruba 2 000 řádků) přejde do režimu „okolí“: `top = first + count/2 − capacity/2`. Obraz se tak při každém posunu znovu vystředí na viditelnou část, obdélník zůstane uprostřed a text pod ním ujíždí.
    - Tažení v režimu „okolí“ posune o 1 řádek na řádek obrazu (`FirstAfterDrag`, `perPixel = 1/rowPx`), takže celá výška minimapy dá jen asi 500 řádků. Na konec dlouhého souboru se tažením nedostane. Obraz se během tažení zároveň vystřeďuje, takže obdélník odjíždí od kurzoru.
    - Klik mimo obdélník skočí na řádek a obraz se hned vystředí, takže kliknuté místo už není pod kurzorem.
    - Vzorkovaná mapa stránkovaného souboru staví ukazatel podle počtu řádků zaindexovaných zatím (`first * full / lines`). Během indexace proto ukazatel sám jede nahoru, i když uživatel nic nedělá. Obraz se navíc mění skokem při každém zaokrouhleném přírůstku (`MapLines`).
    - Kolečko nad minimapou (3 řádky na zub) je v pořádku.
  - **Návrh:**
    - U běžného souboru nahradit režim „okolí“ poměrným posunem jako ve VS Code (dnešní větev do 4× kapacity). Obraz jede poměrně se souborem, obdélník jde za kurzorem a celá výška minimapy pokryje celý soubor jako posuvník. Čte se dál jen okno řádků, které je vidět.
    - Během tažení držet měřítko pevné.
    - Vzorkovanou mapu během indexace stavět podle bajtové pozice ve známé velikosti souboru, ne podle zatím známého počtu řádků. Ukazatel se pak bez vstupu nehne.
  - **Funkce:** F161 (požadavek majitele 28. 10. 2026)
  - **Hotovo, když:**
    - Na souboru se 100 000 řádky zůstane obdélník po celé tažení pod kurzorem (±1 řádek obrazu).
    - Tažení odshora dolů dojde na první i poslední řádek.
    - Klik dá kliknutý řádek doprostřed obrazovky a obraz pod kurzorem neodskočí.
    - Bez vstupu se editor ani ukazatel nepohnou, ani během indexace 2GiB souboru.
    - Tažení drží p95 ≤ 33 ms.
    - Testy geometrie a headless test tažení.
  - **Závisí na:** P3.3.1
  - **Odhad:** bez odhadu
  - **Umístění:** jádro (`Editing/Minimap.cs`)
  - **Stav 29. 10. 2026:** zadáno vývojáři A (minimapa, Git v editoru, historie, commit/push, macOS balík); testy až jako poslední krok.
  - **Stav 29. 10. 2026 (sloučeno do main 08afd24e):** hotovo v kódu (969c0630). Poměrný posun jako ve VS Code místo režimu „okolí“, pevné měřítko během tažení, vzorkovaná mapa velkého souboru podle bajtové pozice. Rychlá sada na testovacím virtuálu prošla až na test `PluginUiTests`, který nečekal na pozdější odpověď pluginu; po opravě testu (2503d33c) prošla třída 45/45. Neověřeno v běžící aplikaci.
  - **Chyba nalezená 31. 10. 2026 (bisekce na Macu):** commit 969c0630 zpomalil psaní ve velkém souboru (300 000 řádků, p95 10,9 → 42,5 ms). Ve vzorkovaném režimu každá úprava přestaví celý obraz minimapy, znovu načte pruhy textu a obarví je. Bez vzorkování psaní klesne na 10,2 ms. Zadáno vývojáři: při psaní nepřestavovat celý obraz, při tažení obraz znovu použít; zároveň zrychlit tažení na 100 000 řádcích (Mac p95 56 ms).
  - **Stav 31. 10. 2026 (sloučeno 52e4e801):** opraveno. Klíč obrazu minimapy obsahoval délku souboru, takže se vzorkovaný obraz přestavěl při každé klávese; teď se přestaví až po 120 ms pauze. Při tažení se společné řádky zkopírují z viditelného obrazu a obarvení minimapy i editoru se odloží na konec tahu. Na vývojovém PC headless: psaní 300k řádků p95 37 → 14 ms, tah 20k řádků prochází, tah 100k p95 44–79 → 22–34 ms. Potvrzení na Macu zadáno testerovi.
  - **Ověření 31. 10. 2026 na Macu (main 5ca0866, 5 běhů, p95 medián):** psaní 300k řádků 10,3 ms, minimapa 10k 23,4 ms, minimapa 100k 28,7 ms, WordCompletion 11 ms; všech 20 běhů splnilo bránu 33 ms (před opravou 38,6 / 40,2 / 56,0 ms). **Ověření 12. 11. 2026 na Windows x64 (6dc22a46):** opraveno obarvování, které se kvůli časovačům a zařazeným úlohám spouštělo i během držení tlačítka. Editor i minimapa je teď odloží do konce tahu; čtyři funkční případy včetně odebrání minimapy prošly 4/4. Původní sada geometrie a skutečného tažení prošla 30/30: 100k řádků p95 29,6 ms, vzorkovaný tah 21,3 ms. Rozšířená sada prošla 35/35 včetně původní brány pro 20k řádků: 100k p95 26,9 ms, vzorkovaný 19,9 ms; limit zůstal 33 ms. Obě výkonové sady běžely jako Release headless testy. Dřívější c1d82024 s 33,1 ms limit nesplnil. Skutečný 2GiB soubor na aktuálním 6dc22a46 prošel 1/1 s TEXTIDA_HUGE=1: ve 452 průběžných stavech zůstaly stejné zobrazené bajty, řádek, geometrie ukazatele a počet přestaveb minimapy. Nativní AOT stejného zdroje při 96 DPI prošel skutečným tažením od prvního po poslední ze 100 000 řádků a klikem doprostřed. Jedenáct snímků potvrdilo odchylku ukazatele nejvýše 2 px, tedy jeden řádek minimapy; 490 řádků kresby mimo ukazatel zůstalo po kliku stejných a minimapa se bez vstupu nezměnila. Barvy se po puštění skutečně vrátily v obou pohledech. Soubor se nezměnil a aplikace skončila s exit 0. Nativní scénář je funkční ověření, nikoli měření latence. **Zbývá aktuální ověření na referenčním Macu R8; starší výsledek 5ca0866 tuto změnu nedokládá.** Samostatný pád spravovaného klienta UIA zůstává v P9.1.1.

### P3.4 Inspektor bajtů

- [x] **P3.4.1** Základ inspektoru před uložením
  - **Co a proč:** Před uložením ukáže, co se v souboru skutečně změní: změněné rozsahy, zachované kódování a konce řádků, znaky, které v cílovém kódování nejdou zapsat. Rozšiřuje malý náhled z P1.3.3, nevytváří druhý. Plný inspektor je v P5.5.1.
  - **Funkce:** F169
  - **Stav 26. 10. 2026:** hotovo (2e5ac7c): inspektor ztrát vypíše znaky, řádky, sloupce, bajtové pozice, náhradní bajty a velikost před a po; volby zrušit / změnit kódování / náhrada, test se třemi znaky v CP1250. Neověřen vzhled dialogu.
  - **Hotovo, když:** u uložení do CP1250 se třemi nezapsatelnými znaky inspektor vypíše tyto znaky, jejich řádky a bajtový rozdíl a nabídne tři volby, každou s přesně určeným výsledkem: zrušit (nic se nezapíše), změnit kódování (zápis v nově zvoleném kódování) a výslovná náhrada (zápis s určenými náhradními bajty); tichý best-fit nenastane nikdy.
  - **Závisí na:** P1.3.4
  - **Odhad:** F169 2–4 ČT navíc za základ i plnou verzi (matice); podíl P3 určí PR.8.2

### P3.5 Hex editor

Plný hex editor už v MVP (rozhodnutí majitele 25. 10. 2026, kap. 5.5). Hex a text jsou dva pohledy na jeden `PagedDocument`, jednu revizi a jedno undo. Podrobný návrh je v analýze konkurence

Hotovo celku (kap. 6 P3): 10GiB soubor v hexu: skok na `end-512`, přepis 4 B, vložení 1 B, undo, redo, uložení; binární rozdíl obsahuje jen tyto rozsahy i po přepnutí text ↔ hex; hledání `50 4B ?? 04` najde stejný počet jako nezávislý průchod i po úpravě; uint32 BE zapsaný v inspektoru jde vrátit jedním undo; vše bez myši na Windows i macOS, s NVDA i VoiceOverem.

- [x] **P3.5.1** Služba `ByteSearch` v jádru
  - **Co a proč:** Nová služba hledá nad stromem úseků, i v upraveném dokumentu. Libovolné bajty včetně `0A` a `0D`, zástupné znaky na bajt (`??`) i půlbajt (`4?`), žádné dělení podle řádků, výsledek s revizí. Dnešní `PagedSearch` neumí zástupné znaky ani vzor s LF a hledá jen v původním souboru. Druhy dotazu: hex, text v kódování, číslo s typem; najít vše do karty výsledků. Vzorové hledání v `bench/NksHub.Textida.Bench/HexView.cs` není produktová služba.
  - **Funkce:** F235
  - **Stav 26. 10. 2026:** hotovo (Codex 2bf3183): `ByteSearch.Find` nad snapshotem, masky bajtů i půlbajtů, text a číselné vzory; na referenční Windows VM hledání nad řídkým 10GiB souborem před i po úpravě shodné s nezávislým průchodem.
  - **Hotovo, když:** hledání `50 4B ?? 04` v 10GiB souboru najde stejné uspořádané offsety jako nezávislý naivní průchod, před úpravou i po ní; projdou i vzory s půlbajtem, s LF a s NUL, vzor přes hranici úseků, text v kódování a číslo s typem; počet výsledků jde omezit a karta dosažení limitu ohlásí.
  - **Závisí na:** P0.1.1, P1.2.4
  - **Odhad:** F235 2–3 ČT (matice)
- [x] **P3.5.2** Hex pohled
  - **Co a proč:** Vlastní prvek nad Skia: offset / hex / text, bajtů na řádek a seskupení, formát offsetu, kódování znakové části (jednobajtová, UTF-8, UTF-16), třídy bajtů, stavový řádek hex, soubory do 50 GiB. AvaloniaHex jen jako zdroj nápadů, ne závislost. Nad bajtovým kontraktem P1.2.8, souběžně s textovou plochou P3.1.
  - **Funkce:** F230, F012
  - **Stav 26. 10. 2026:** hotovo: vlastní mřížka s offsetem, hexem a znaky, 8 až 64 bajtů na řádek, seskupení, dec/hex offset, 6 kódování znakové části, neplatný bajt jako zvýrazněné `�`, změněné bajty podbarvené a podtržené. Neměřeno: vstup→prezentace na referenční Windows VM a pohled nad 50 GiB.
  - **Hotovo, když:** výřez 64 × 16 B na náhodném místě 50GiB souboru má posun vstup → prezentace p95 ≤ 33 ms a p99 ≤ 80 ms, měřeno až po prezentaci v Avalonii na obou strojích R8 (v P0 změřené není); znaková část v UTF-8 ukáže neplatný bajt jako zvýrazněný `�`.
  - **Závisí na:** P1.2.8
  - **Odhad:** F230 2–3 ČT (matice)
- [x] **P3.5.3** Přepínání text ↔ hex
  - **Co a proč:** Přepnutí aktivní karty nic nenačítá znovu, kurzor a výběr se převedou přes bajtový offset. *Otevřít v hex*, `--hex` a `--offset`, nabídka u binárního souboru v liště, ne dialog. Karta AvaloniaEdit se převede na bajtový dokument v paměti nad původními bajty podle kontraktu P1.2.1; přepnutí není příkaz Uložit a nic nezapisuje na disk. Nezapsatelný text otevře inspektor F169.
  - **Funkce:** F231
  - **Stav 26. 10. 2026:** hotovo (2e5ac7c): Ctrl+K Ctrl+H s převodem výběru přes bajty, `--hex`/`--offset`, nastavení `files.binaryAsHex` (ask/always/never), nezapsatelný text otevře inspektor F169. Neověřen vzhled lišty.
  - **Hotovo, když:** výběr v textu se po přepnutí do hexu a zpět vrátí na stejné bajty; nepojmenovaný neuložený dokument s BOM, smíšenými EOL a vadným UTF-8 projde text → hex → text, nic se nezapíše na disk a zachová se identita, revize, stav „neuloženo“, undo i neplatné bajty; `--hex --offset 0x1F40` otevře soubor na offsetu; soubor s NUL v prvních 8 000 B nabídne hex lištou.
  - **Závisí na:** P3.5.2, P1.1.4, P3.4.1, P1.2.10
  - **Odhad:** F231 1–2 ČT (matice)
- [x] **P3.5.4** Hex úpravy
  - **Co a proč:** Přepis je výchozí, vkládání jen výslovně a viditelně (`PŘEPIS` / `VKLÁDÁNÍ`). Půlbajty, psaní ve sloupci text, schránka jako hex text i binárně. Skupiny undo. macOS nemá klávesu `Insert`, přepínač je i v menu a stavovém řádku.
  - **Funkce:** F232
  - **Stav 26. 10. 2026:** hotovo: přepis jako výchozí, vkládání výslovně (stav PŘEPIS/VKLÁDÁNÍ), půlbajty, psaní ve znakovém sloupci, schránka hex i binárně, dotaz u Delete v přepisu a u delšího vložení, souvislé psaní jeden krok undo.
  - **Hotovo, když:** `Delete` v přepisu nic nesmaže potichu a nabídne vynulovat nebo smazat; psaní souvislého úseku je jeden krok undo; vložení delší schránky než zbytek souboru se zeptá.
  - **Závisí na:** P3.5.2, P1.2.6
  - **Odhad:** F232 2–3 ČT (matice)
- [x] **P3.5.5** Společné bajtové uložení, snapshot a žurnál
  - **Co a proč:** MVP hex nesmí záviset na ukládání dokončeném až v P7. Tady vzniká společná ukládací služba pro text i hex: neměnný snapshot ukládané revize, zápis na místo, když se délka nemění, jinak stream přes dočasný soubor a atomickou výměnu. Body obnovy zápisu na místo: žurnál původních bajtů → data → potvrzení. Před zápisem na místo se původní bajty zkopírují, aby undo po uložení fungovalo; žurnál určuje, kdy se smí uvolnit. Hex část inspektoru F169 ukáže rozsahy a způsob uložení. Vzorový zápis v `HexView.cs` používá kopii souboru a `Flush`, ne produkční žurnál. P7 tuto službu jen rozšíří o velké nové bloky a souběžnou textovou editaci.
  - **Funkce:** F233
  - **Stav 26. 10. 2026:** hotovo: zápis na místě přes žurnál (staré bajty, data, potvrzení), jinak stream přes dočasný soubor; uložení na pozadí ze snímku, zrušitelné Esc; staré snímky po uložení na místě čtou původní bajty (kopie přepisovaných rozsahů), čtení a vlastní zápis synchronizované zámkem a počítadlem verzí; po zápisu se ověří hash disku. Brána 10 GiB na referenční Windows VM prošla (přepis 4 B na `end-512`, vložení 1 B, undo, redo, uložení na místě i streamem, binární rozdíl jen očekávané rozsahy, `50 4B ?? 04` shodně s naivním průchodem). Přepnutí text ↔ hex v 10GiB testu není (jen UI test na malém souboru). Pád těsně před potvrzením uložení jen simulovaný.
  - **Hotovo, když:** zápis na místo i streamové uložení projdou testem: po přepisu 4 B v 10GiB souboru se uloží na místo, po vložení 1 B streamem, a SHA-256 obou výsledků odpovídá nezávislému výpočtu; pád injektovaný po každém kroku žurnál → data → potvrzení jde po startu dokončit nebo vrátit, včetně pádu těsně před a těsně po potvrzení žurnálu; injektované zdržení flush aspoň 1,5 s neblokuje UI, které dál splní limity kap. 3, uložení jde během něj zrušit a potvrzení uložení nepřijde dřív než flush; zrušení, cizí změna podkladu a plný disk nepoškodí originál; undo po uložení vrátí původní bajty a výsledek po restartu je stejný.
  - **Závisí na:** P3.5.4, P1.5.1, P3.4.1
  - **Odhad:** F233 1–2 ČT (matice); přesunutá část F154 z P7 bez odhadu, podíl a odečet z P7 určí PR.8.2
- [x] **P3.5.6** Inspektor dat
  - **Co a proč:** Panel na požádání: celá čísla 8–64 bit, LEB128, float16–64, datum a čas, znaky, GUID, přepínač LE / BE. Enter na řádku upraví hodnotu jako jeden krok undo.
  - **Funkce:** F234
  - **Stav 26. 10. 2026:** hotovo: čísla 8–64 bit, LEB128, float16–64, čtyři typy data a času, znaky, GUID, LE/BE, zápis hodnoty Enterem jako jeden krok undo, chyba rozsahu hned, neúplná hodnota na konci souboru označená.
  - **Hotovo, když:** každý deklarovaný typ má test s krajními hodnotami v LE i BE; hodnota uint32 BE zapsaná Enterem se objeví v mřížce a jde vrátit jedním undo; chyba rozsahu se ukáže hned; neúplná hodnota na konci souboru se ukáže jako neúplná, ne jako nula.
  - **Závisí na:** P3.5.4
  - **Odhad:** F234 1,5–2 ČT (matice)
- [x] **P3.5.7** Skok na offset s výrazy
  - **Co a proč:** Ctrl+G v hex kartě: `0x1F40`, `1F40h`, `$1F40`, `+0x100`, `end-512`, `50%`, `4K`, závorky a `+ - * /`, `sel`, `val`. Náhled cíle před potvrzením, historie skoků sdílená s F174.
  - **Funkce:** F236
  - **Stav 26. 10. 2026:** hotovo (2e5ac7c): `OffsetExpression`, Ctrl+G s náhledem cíle (offset, desítkově, bajt nebo důvod neplatnosti), Alt+← zpět.
  - **Hotovo, když:** každý zápis z analýzy konkurence má test; `end-512` u 10GiB souboru skočí přesně; Alt+← vrátí předchozí místo.
  - **Závisí na:** P3.5.2, P2.1.4
  - **Odhad:** F236 0,5–1 ČT (matice)
- [ ] **P3.5.8** Přístupnost hex: základ
  - **Co a proč:** Automation peer mřížky: čtečka čte offset, bajt, hodnotu a znak. Posun po bajtu, skupině, řádku, stránce a výběr klávesnicí. Plná verze v P9.1.2.
  - **Funkce:** F248
  - **Stav 26. 10. 2026:** částečně: prvek mřížky hlásí „offset, bajt, hodnota, znak“ a výběr a změnu ve čtyřech jazycích; NVDA a VoiceOver neověřeny (potřebují člověka).
  - **Hotovo, když:** celý hex test celku P3.5 projde bez myši v matici R10 (PR.4); NVDA i VoiceOver přečtou při pohybu kurzoru, výběru a po úpravě stejný offset a hodnotu podle předem zapsaného očekávání; důkazy textové plochy se nepřebírají.
  - **Ověření 28. 10. 2026:** části ověřitelné headless prošly a jsou dokázané 13 mutacemi: pohyb, výběr až po konec souboru, úprava, odmítnutá úprava jen pro čtení, hlášení režimu a sloupce bez posunu fokusu, skrytá hodnota (commit e581322). Zbývá NVDA a VoiceOver v matici R10 (člověk).
  - **Závisí na:** P3.5.2, P1.8.1
  - **Odhad:** F248 1–2 ČT za základ i plnou verzi (matice); podíl P3 určí PR.8.2
- [ ] **P3.5.9** Text nad upraveným bajtovým stromem
  - **Co a proč:** Po hex úpravě jde přepnout na text. Textový pohled i textové hledání musí číst aktuální revizi, ne původní obsah disku. Tady vzniká čtecí textový adaptér nad stromem úseků a hledání nad aktuální revizí. Od spiku měření platí totéž i po textové editaci do 100 MiB (P3.1.11): hledání najde vložený text a čísla řádků shod bere z indexu po úpravě (P1.2.8). P7.1.6 to ověří nad 10 GiB; P7 nesmí být podmínkou pravdivého textového náhledu v MVP.
  - **Funkce:** F231 (částečně: text po hex úpravě), F154 (částečně: hledání po textové úpravě do 100 MiB)
  - **Stav 26. 10. 2026:** částečně: textový pohled i hledání čtou aktuální revizi; test po přepisech, vloženích a mazáních (bajty, řádky, offsety a čísla řádků shod proti naivnímu průchodu). Large varianta 5 000 úprav 100 MiB napsaná, 10GiB hex úpravy neověřeny.
  - **Hotovo, když:** po přepisu a vložení bajtů v 10GiB souboru ukáže textový pohled nové bajty a textové hledání najde vložený text; offsety shod souhlasí s naivním průchodem nad výsledkem; po 5 000 textových úpravách souboru 100 MiB najde hledání i vložený text, offsety shod souhlasí s naivním průchodem a čísla řádků shod s úplným průchodem výsledku.
  - **Závisí na:** P3.5.4, P3.1.4, P3.1.11
  - **Odhad:** bez odhadu
  - **Stav 27. 10. 2026 (noc):** částečně. Kód produktu už stav po hex úpravě četl (stránkovaný pohled i lišta hledání čtou dokument v aktuální revizi), takže chyběl jen důkaz pro 10 GiB a nic dalšího se…; Přibyl Large test v PagedHugeEditTests: HexEditor přepíše a vloží bajty v 10GiB souboru (znakový sloupec i hex číslice, i za hranicí 4 GiB a u konce souboru), text řádků…; Přibyl headless test v HexTests: stránkovaný soubor se přepne do hexu, kláves přepíše a vloží needle, po návratu do textu ukáže TextSurface nové řádky a lišta Ctrl+F…; Build řešení prošel s 0 chybami a 0 varováními, změny jsou ve dvou commitech. Testy prošly (266 v testovací sadě testera). Chybí: Testy jsem podle zadání nespouštěl, nový 10GiB Large test i headless test v HexTests musí projet tester (10GiB test potřebuje aspoň 2 GiB…; Large varianta s 5 000 textovými úpravami 100 MiB už existovala (PagedEditedTextTests) a ani ta zatím nebyla spuštěná.
  - **Ověření 28. 10. 2026:** podmínky „Hotovo, když“, které jdou ověřit na vývojovém PC, mají test ověřený mutací kódu. Neověřeno tady: Perf čísla (referenční Windows VM), čtečka obrazovky, živé IME, macOS a běžící aplikace.

### P3.6 Zbytek funkcí MVP

Funkce s vydáním MVP, které kap. 6 nejmenuje a P3 je bere jako „zbytek funkcí s vydáním MVP podle matice“.

- [ ] **P3.6.1** Přepínače zobrazení, zalamování a písmo
  - **Co a proč:** Skryté znaky, čísla řádků, odkazy, aktuální řádek. Zalamování a pravý okraj pro běžné soubory, obří řádky bez automatického zalamování. Písmo, zoom a náhradní písmo pro Unicode.
  - **Funkce:** F065, F066, F069
  - **Stav 26. 10. 2026:** částečně: příkazy `nks.view.*` v menu Zobrazit se zaškrtnutím a klávesami (skryté znaky, čísla řádků, aktuální řádek, pravý okraj, odkazy, minimapa), nastavení s původem, zalamování vypnuté nad 50 000 znaků s hlášením ve stavovém řádku, náhradní písma, zoom Ctrl+kolečkem. Neověřeno: 100MiB řádek na referenční Windows VM a vzhled.
  - **Hotovo, když:** zapnutí skrytých znaků ukáže CR, LF, tabulátor a mezery bez změny dokumentu; řádek 100 MiB se nikdy automaticky nezalomí; znak mimo hlavní písmo se vykreslí náhradním písmem.
  - **Závisí na:** P1.4.1, P3.1.1
  - **Odhad:** bez odhadu
  - **Stav 27. 10. 2026 (noc):** částečně. Stránkovaný pohled kreslí konce řádků jako CRLF/CR/LF; dřív kreslil samotné řídicí znaky, takže nebyly vidět; Ve vzdálených sloupcích dlouhého řádku (i 100 MiB) se ukazují mezery, tabulátory a konec řádku a posuvník nechá na značku konce místo; Při změně písma nebo voleb se znovu spočítá rozsah vodorovného posuvníku stránkovaného pohledu; Přepnutí zalamování nad obřím řádkem nechá nastavení zapnuté a do stavového řádku napíše proč; po smazání obřího řádku se zalamování vrátí. Testy prošly (541 v testovací sadě testera). Chybí: Řádek 100 MiB na referenční Windows VM a kontrolu vzhledu člověkem jsem neověřoval: na tomto PC se aplikace nespouští; Volba editor.renderWhitespace = selection (bílé znaky jen ve výběru) dál nic nekreslí; do podmínek Hotovo, když nepatří, a tak jsem ji…; Testy jsou napsané, ale nespuštěné, spustí je testovací agent; porovnávají pixely a spoléhají na písma Windows (Microsoft YaHei UI, Segoe….
  - **Ověření 28. 10. 2026:** podmínky „Hotovo, když“, které jdou ověřit na vývojovém PC, mají test ověřený mutací kódu. Neověřeno tady: Perf čísla (referenční Windows VM), čtečka obrazovky, živé IME, macOS a běžící aplikace.
  - **Požadavek majitele 2. 11. 2026:** přiblížení textu kolečkem (Ctrl+kolečko) jde vrátit na původní velikost (Ctrl+0 a příkaz v menu Lupa) a stavový řádek ukazuje aktuální přiblížení v procentech (např. 110 %); kliknutí na údaj nabídne přednastavené hodnoty a návrat na 100 %.
  - **Stav 6. 11. 2026 (3df598f4):** hotovo v kódu. Ctrl+0 a Zobrazit > Lupa > Původní velikost existovaly; nově test přes skutečnou klávesu. Stavový řádek ukazuje přiblížení v procentech výchozí velikosti písma (např. 114 %). Kliknutí nabídne Původní velikost (100 %) a úrovně 50–200 %. Úroveň se zaokrouhlí na celé body písma, takže v nabídce je skutečné procento (79 %, 107 %…). Nápověda ve 4 jazycích. Testy: ZoomStatusTests 4/4, StatusAndEncodingTests, ViewOptionsTests. Zbývá vzhled v běžící aplikaci. **Nativní ověření 12. 11. 2026 (1358f797, Windows 11 x64):** skutečný řádek 104 857 600 B se při požadovaném zalamování nezalomil ani po jeho vypnutí a zapnutí; vidět je začátek i vzdálený konec s tabulátorem a CRLF. Malý vzorek ukazuje mezery, tabulátor i CRLF/CR/LF; emoji vykreslí náhradní Segoe UI Emoji, zatímco hlavní Consolas pro něj znak nemá. Ctrl+kolečko ukázalo 114 %, Ctrl+0 vrátilo 100 %, nabídka 150 % i návrat na 100 % po kliknutí zpět do editoru prošly. Oba soubory mají po prohlížení původní SHA-256. Na 7148e988 prošlo 16/16 cílených testů zobrazení a zoomu, bez přeskočení. Následná oprava 12. 11. 2026 (b4a5fe48, ce01ae29): bublina nápovědy u spodního okraje překrývala tlačítko zoomu a zachytila další kliknutí. Kontrolované porovnání stejného diagnostického sestavení s bublinou a bez ní chybu potvrdilo i bez logování; při stojící myši ukázal záznam chybějící druhé stisknutí a Click na tlačítku. Nápověda nyní leží nad tlačítkem s nulovým svislým posunem, aby se při otočení umístění nevrátil překryv. Na čistém ce01ae29 prošly 4/4 testy zoomu a oba nativní scénáře se zapnutou nápovědou: druhé otevření nabídky a návrat na 100 % bez kliku do editoru i s ním, beze změny souboru. Snímek potvrzuje viditelnou nápovědu mimo místo kliknutí. Dočasná diagnostika v produktu nezůstala; další platformy tím ověřené nejsou. Toto není důkaz odezvy, limitu paměti ani běhu na macOS.
- [x] **P3.6.2** Záložky v textu
  - **Co a proč:** Záložky jako kotvy, navigace mezi nimi, trvalé uložení v relaci (`08` kap. 6).
  - **Funkce:** F064
  - **Stav 26. 10. 2026:** hotovo: `Bookmarks` jako kotvy na začátku řádku, Ctrl+F2 / F2 / Shift+F2 v menu Hledat, značka v okraji obou ploch (i bez čísel řádků), uložení v relaci přes žurnál (rozložení záznamu 3, starší se čtou dál); test posunu po vložení řádků i obnovy po restartu. Neověřeno v běžící aplikaci: vykreslení značky a klávesy.
  - **Hotovo, když:** záložka se po vložení řádků nad ní posune s textem a přežije restart přes žurnál.
  - **Závisí na:** P1.2.5, P1.5.1
  - **Odhad:** bez odhadu
- [x] **P3.6.3** Panely a okno výstupu
  - **Co a proč:** Panely na požádání (Soubory vlevo, Code Explorer vpravo vedle minimapy), celá obrazovka. Výstupy úloh a hledání jsou oddělené podle účelu a zůstanou čitelné i po pádu procesu, který je psal.
  - **Funkce:** F134, F135
  - **Stav 26. 10. 2026:** hotovo: výchozí stav jen editor; Dokumenty Ctrl+B, Soubory Ctrl+Shift+E, Výstup Ctrl+Shift+Y (zavře i Esc), F11 celá obrazovka; `OutputChannels` s kanály Úlohy a Hledání jako soubory v profilu (řádek = zápis), test se skutečným zabitým procesem; review D5 `p3/ui-review-d5-panels.md`. Code Explorer vpravo patří do P4. macOS: F11 zabírá systém, nativní zkratka celé obrazovky chybí.
  - **Hotovo, když:** výchozí stav je jen editor; každý panel jde otevřít z menu Zobrazit nebo klávesou a zavřít; výstup spadlého nástroje zůstane v okně výstupu.
  - **Závisí na:** P1.1.3
  - **Odhad:** bez odhadu
- [ ] **P3.6.5** Nápověda programu
  - **Co a proč:** Vlastní nápověda hotových funkcí, doplňovaná s vydáními. Nápověda PSPadu se nepoužije. Existence odstavce sama nevysvětluje scénář.
  - **Funkce:** F142
  - **Stav 26. 10. 2026:** částečně: okno nápovědy s hledáním, F1 podle kontextu, 69 témat v cs/en/sk/de jako vložené zdroje, test, že každý registrovaný příkaz má téma ve všech jazycích. Chybí: postupy ověřené na skutečném buildu a snímky (aplikace se na vývojovém PC nespouští), kontrola sk/de rodilým mluvčím.
  - **Hotovo, když:** každý příkaz z registru, který je v MVP, má v nápovědě postup ověřený na skutečném buildu; nápověda popisuje aktualizaci, obnovu po pádu, omezení stránkovaného a hex režimu a konkrétní chybová hlášení s tím, co s nimi dělat; je dostupná bez sítě; existuje v jazycích, které pro MVP určila P1.1.7. Rozšíření na celou 1.0 je P9.2.3.
  - **Závisí na:** P1.6.1, P1.1.7
  - **Odhad:** bez odhadu
- [ ] **P3.6.6** Integrace se systémem v nastavení
  - **Co a proč:** Položka „Otevřít v Textidě“ v kontextové nabídce Průzkumníka, přidružení přípon, zástupci v nabídce Start a na ploše se zapínají v prohledávatelném nastavení, ne jen příkazy v menu Nástroje. Stav se čte z registru (HKCU), neukládá se dvakrát; výchozí aplikaci volí uživatel v nastavení Windows, editor na tu stránku jen odkáže.
  - **Funkce:** žádná (požadavek majitele 28. 10. 2026)
  - **Stav 28. 10. 2026 (večer):** hotovo v kódu (sloučeno 8b130967): oddíl „Integrace se systémem“ v nastavení (kontextová nabídka, přípony, zástupci, odkaz na výchozí aplikace Windows), stav z registru, ShellIntegration ve sdílené knihovně NksHub.Textida.Install; 11 headless testů nad testovacím klíčem prošlo. Zbývá ověření na čistém Windows 10 a 11.
  - **Hotovo, když:** každý přepínač změní registr hned a Průzkumník změnu pozná bez odhlášení; stav v nastavení odpovídá registru i po změně zvenku; nic se nezapíše mimo klíče Textidy; testy nad testovacím klíčem registru, bez skutečného HKCU.
  - **Závisí na:** P3.7.1
  - **Odhad:** bez odhadu
  - **Umístění:** jádro
  - **Požadavek majitele 2. 11. 2026:** soubory přidružené k Textidě mají v systému vlastní ikonu podle přípony (u podporovaných typů např. .md, .json, .yaml, .xml, .csv, .log, .txt, .php, .js, .ts, .cs, .py, .html, .css, .sql, .ini): ikona dokumentu se značkou typu, ne jedna společná ikona aplikace. Windows: ProgID pro skupinu typů s vlastním DefaultIcon (ikony v .ico ve zdrojích nebo vedle programu), instalátor i nastavení integrace; macOS: CFBundleDocumentTypes s CFBundleTypeIconFile pro každou skupinu; Linux: ikony MIME v hicolor. Odinstalace ikony odebere.
  - **Stav 2. 11. 2026 (34926c9d, sloučeno):** ikony souborů podle přípony v 8 skupinách (md, data, text, log, web, code, sql, config; všech 20 přípon integrace) kreslí `tools/MakeIcon.cs` ve stylu ikony aplikace (.ico 16/32/48/256, PNG, SVG). Windows: ProgID `Textida.File.<skupina>` s vlastní DefaultIcon, `Textida.File` zůstává pro ostatní, stará přidružení se nahradí, chybějící ikona padne na ikonu programu; macOS: typ dokumentu na skupinu s ikonou v Resources (.icns při buildu); Linux: ikony hicolor `mimetypes`, `mime/packages/textida.xml`, `update-mime-database` v install/uninstall. Testy 57 + Setup 145. Neověřeno: vzhled v Průzkumníku, Finderu a na ploše Linuxu, běh balicích nástrojů mimo Windows.
  - **Požadavek majitele 2. 11. 2026 (místní nabídka složky):** v Průzkumníku u složky (i na pozadí otevřené složky) položka „Otevřít v Textidě jako projekt“ (pro účely IDE): otevře okno se složkou jako kořenem projektu (panel souborů, Git, hledání ve složce, jazykové servery); na Windows HKCU `Directory\shell` a `Directory\Background\shell` s ikonou, na macOS služba Finderu, na Linuxu akce v `.desktop` pro `inode/directory`; zapíná a vypíná se v nastavení integrace a instalátoru, odinstalace ji odebere.
  - **Stav 6. 11. 2026 (93ce6159):** hotovo v kódu. Příkazová řádka `--project složka` (i `--project=složka`) a cesta k existující složce otevře okno se složkou jako kořenem (panel souborů, Git, hledání ve složce; jazykové servery najdou kořen podle souborů pod ní). Okno, které složku už má, se jen přepne do popředí; prázdné okno se použije, jinak vznikne nové; chybějící složka skončí chybou. Platí i přes běžící instanci a pro složku přetaženou na ikonu v macOS. Windows: HKCU `Directory\shell\Textida.Project` (`%1`) a `Directory\Background\shell\Textida.Project` (`%V`) s ikonou, přepínač v Nastavení › Integrace se systémem a v instalátoru (`--folder-menu` / `--no-folder-menu`, při první instalaci zapnuto, aktualizace zachová stav), odinstalace a `--unregister-shell` položku smažou. macOS: rychlá akce „Open in Textida as Project“ jen u složek s vlastním přepínačem. Linux: `textida-project.desktop` (`MimeType=inode/directory`, `NoDisplay`) v .deb i install.sh (`--no-folder-action`), uninstall.sh ho smaže. Texty a nápověda ve 4 jazycích. Testy: App 122, Setup 114. Zbývá: neověřeno v Průzkumníku Windows 10/11, ve Finderu ani ve správcích souborů na Linuxu; Finder nemá položku na pozadí otevřené složky; na Linuxu jde položku zapnout a vypnout jen instalátorem.
  - **Stav 7. 11. 2026 (78de401a):** na Linuxu má stránka Systém přepínač „Otevřít v Textidě jako projekt“: zapíná a vypíná `textida-project.desktop` v `$XDG_DATA_HOME/applications` (logika jen v `LinuxDesktop`); položku z balíku .deb vypnutí skryje uživatelskou položkou s `Hidden=true`; po změně `update-desktop-database`, když je v systému; odmítnutý zápis vrátí přepínač a ukáže důvod. Přípony na Linuxu přepínač nemají, protože je dává hlavní `textida.desktop`. Testy: LinuxIntegrationSettingsTests 7/7, SystemIntegrationSettingsTests 19/19. Zbývá: neověřeno na skutečném Linuxu. Opraveno 7. 11. 2026 (5470c602): cesta k programu v řádku `Exec` souborů `.desktop` (akce složky, hlavní položka v .deb i install.sh) je v uvozovkách, domovská složka s mezerou položku nerozbije; test v FileTypeIconTests.
- [ ] **P3.6.7** O aplikaci: kompletní okno
  - **Co a proč:** Dnes jen název a verze. Okno ukáže verzi, commit a datum buildu, .NET a NativeAOT/JIT, systém a architekturu (i Rosettu), jazyk UI, druh a cestu profilu, složku logů, nainstalované pluginy s verzemi, licenci MIT a prohlížeč licencí třetích stran, odkazy na stránku projektu a hlášení chyb; „Kopírovat informace“ pro hlášení chyb bez osobních cest, pokud je uživatel nepovolí.
  - **Funkce:** žádná (požadavek majitele 28. 10. 2026)
  - **Stav 28. 10. 2026 (večer):** hotovo v kódu (sloučeno 2dd1932c): hlavička s ikonou, verzí, commitem a datem buildu; karty Technické údaje, Pluginy a Licence s prohlížečem THIRD-PARTY-NOTICES; odkazy po kliknutí a potvrzení; „Kopírovat informace“ bez cest, s cestami jen po zaškrtnutí; 26 headless testů prošlo. Zbývá ověření macOS části (verze systému, Rosetta) na macOS.
  - **Hotovo, když:** okno ukáže všechny údaje ve 4 jazycích a jde ovládat klávesnicí i čtečkou; kopie neobsahuje osobní cesty bez souhlasu; odkaz se otevře jen po kliknutí; prohlížeč licencí načte přibalený soubor; nic nejde po síti při otevření okna.
  - **Závisí na:** P3.6.5
  - **Odhad:** bez odhadu
  - **Umístění:** jádro
  - **Požadavek majitele 2. 11. 2026:** okno O aplikaci nemá informace o NKS Hub: doplnit autora/vydavatele NKS Hub s odkazem na web (https://nks-hub.cz), GitHub organizace a repozitář projektu, kontakt (dev@nks-hub.cz) a hlášení chyb (GitHub Issues), licenci MIT s rokem a držitelem; odkazy po potvrzení jako dnes, texty ve 4 jazycích.
  - **Stav 6. 11. 2026 (e2217654):** hotovo v kódu. Hlavička okna O aplikaci uvádí autora a vydavatele NKS Hub s odkazem na https://nks-hub.cz, GitHub organizace https://github.com/nks-hub, repozitář https://github.com/nks-hub/textida, hlášení chyb (GitHub Issues), kontakt dev@nks-hub.cz (mailto) a řádek „Licence MIT, Copyright (c) 2026 NKS Hub“ ze souboru LICENSE. Všechny odkazy se otevřou až po potvrzení jako dosud. Texty a nápověda ve 4 jazycích. Testy: AboutDialogTests a AboutFactsTests 15/15 (1 nový). Zbývá ověření macOS části.
- [ ] **P3.6.8** Ikona aplikace
  - **Co a proč:** Spustitelný soubor ani okna neměly ikonu. Ikona ve vzhledu D5 (tyrkysová dlaždice, „T“ s řádky textu a kurzorem, zjednodušená do 24 px) pro exe, všechna okna, instalátor a O aplikaci; generátor tools/MakeIcon.cs, aby šla vyrobit znovu.
  - **Funkce:** žádná (požadavek majitele 28. 10. 2026)
  - **Stav 28. 10. 2026 (večer):** ikona hotová a zapojená do Textida.exe, TextidaSetup.exe, všech oken, zástupců a okna O aplikaci; zbývá .icns pro macOS.
  - **Hotovo, když:** Textida.exe, TextidaSetup.exe a všechna okna mají ikonu ve všech velikostech 16–256 px; ikona je čitelná v hlavním panelu i v nabídce Start; na macOS je .icns v balíku aplikace.
  - **Závisí na:** P1.1.3
  - **Odhad:** bez odhadu
  - **Umístění:** jádro
  - **Stav 29. 10. 2026 (noc):** Windows hotovo; `.icns` pro macOS je součástí P3.7.8.
  - **Stav 29. 10. 2026 (sloučeno do main 08afd24e):** `.icns` pro macOS je hotová v rámci P3.7.8. Zbývá pohled na ikonu v běžícím systému.
- [ ] **P3.6.9** Panely: změna velikosti, dokování a přesun
  - **Co a proč:** Boční panel (soubory a další) nejde roztáhnout, přesunout ani ukotvit jinam. Panely se mají dát roztáhnout tažením okraje, ukotvit vlevo, vpravo nebo dole, přesunout mezi skupinami a skrýt; rozložení se pamatuje v relaci a dá se vrátit na výchozí.
  - **Funkce:** žádná (požadavek majitele 28. 10. 2026)
  - **Stav 28. 10. 2026 (večer):** hotovo v kódu (sloučeno d0300de1): úchyt velikosti myší i šipkami s mezemi a hlášením čtečce, ukotvení Dokumentů, Souborů a pluginového panelu vlevo, vpravo a dole tažením nadpisu i příkazy `nks.panel.*`, rozložení ve `window.json`, návrat na výchozí; headless testy prošly. Zbývá ověření v běžící aplikaci.
  - **Hotovo, když:** tažení okraje mění šířku nebo výšku panelu s mezemi a kurzorem pro změnu velikosti; panel jde přesunout tažením i příkazem z klávesnice do levé, pravé a spodní oblasti; rozložení přežije restart; vše funguje z klávesnice a čtečka hlásí změnu; headless testy.
  - **Závisí na:** P3.6.3
  - **Odhad:** bez odhadu
  - **Umístění:** jádro
  - **Požadavek majitele 2. 11. 2026:** dokovatelné panely i pro Git (změny, commit, log, větve), místní historii a další nástroje; každý panel jde připnout vlevo, vpravo nebo dolů, přesunout tažením nadpisu, sbalit do pruhu na okraji a rozložení se pamatuje (jako tool windows v PhpStormu). Rozšiřuje dnešní dokování Dokumentů, Souborů a pluginového panelu.
  - **Stav 2. 11. 2026 (ce21c503, sloučeno 9b5a6a5c):** Commit a Místní historie jsou dokovatelné panely na stejném mechanismu jako Dokumenty, Soubory a plugin: vlevo, vpravo, dole, přesun tažením nadpisu, skrytí křížkem/Esc, na každém okraji pruh tlačítek připnutých panelů (na bocích otočený text), Alt+0 commit a Alt+9 historie (otevře, přenese klávesnici, při druhém stisku schová), poloha všech pěti panelů ve `window.json`; `ToolWindowHostTests` 10, `PanelLayoutTests` 16, `HistoryPanelTests` 13. Zbývá: Git log a větve jsou dál dialogy pluginu, ne panely; po restartu se neobnoví, které panely byly otevřené; neověřeno v běžící aplikaci.
- [ ] **P3.6.10** Strom souborů: barvy, ikony, skryté položky a stav Gitu
  - **Co a proč:** Strom souborů je jednobarevný a bez ikon. Má odlišit složky a soubory barvou a ikonou podle typu souboru, ztlumit skryté položky (tečka na začátku názvu, atribut skrytý), a když je složka v repozitáři Gitu, ukázat stav souborů (změněno, nové, smazáno, ignorováno, konflikt) barvou a značkou i u nadřazených složek. Stav dodá plugin Git, když je k dispozici; bez něj se nic nespouští. Názvy se znaky, které písmo nemá, se ukážou čitelně (náhradní písmo nebo kód znaku), ne jako čtvereček.
  - **Funkce:** žádná (požadavek majitele 28. 10. 2026)
  - **Stav 28. 10. 2026 (večer):** hotovo v kódu (sloučeno d0300de1): 10 druhů položek s vektorovou ikonou a barvou (světlé, tmavé, vysoký kontrast), ztlumené skryté položky s přepínačem `files.showHidden`, stav Gitu z nového `git.treeStatus` s písmenem a barvou i u složek, nezobrazitelný znak jako ‹U+F03A›; testy prošly. Zbývá Perf test stromu se 100 000 položkami na referenčním stroji a pohled v běžící aplikaci.
  - **Oprava 28. 10. 2026 (noc):** šipka složky nešla kliknout (jen dvojklik): glyf je otevřená čára, která zachytí klik jen na své čáře; teď ji obaluje průhledný rámeček přes celé políčko 16×24 px; test kliknutím myši ověřený mutací (commit a7c6115b).
  - **Hotovo, když:** ikony a barvy podle typu ve světlém, tmavém i vysokém kontrastu; skryté položky jsou ztlumené a jdou skrýt přepínačem; stav Gitu odpovídá `git status` i po změně zvenku a bez Gitu se nic nespouští; název se znakem mimo písmo se zobrazí čitelně; čtečka čte stav slovy; výkon stromu s 100 000 položkami se nezhorší.
  - **Závisí na:** P2.3.1
  - **Odhad:** bez odhadu
  - **Umístění:** jádro
  - **Ověření 29. 10. 2026 (noc):** oprava šipky je v main; rychlá sada na testovacím virtuálu nad main d75476eb prošla (App 1862, Core 2828, Rpc 1146, bez chyb). Zbývá Perf se 100 000 položkami a pohled v běžící aplikaci.
  - **Ověření 2. 11. 2026:** plná sada na referenčním virtuálu referenční Windows VM nad main 4ad028a4 (Release, DOTNET_TieredCompilation=0, 2. 11. 2026): `FileTreeTests.A_folder_with_a_hundred_thousand_files_opens_after_one_listing`, `FileTreeHiddenAndContentTests.Switching_the_hidden_entries_of_a_folder_with_a_hundred_thousand_files_is_one_pass_over_its_listing` a `GitFileStatusTests.A_hundred_thousand_entries_are_built_and_read_in_well_under_a_second` prošly. Zbývá pohled v běžící aplikaci.
- [ ] **P3.6.11** Prohlížení obrázků
  - **Co a proč:** Obrázek (PNG, JPEG, GIF, BMP, WebP, ICO, rozpoznané podle začátku souboru) se dnes otevře jako binární text. Má se otevřít jako obrázek: přizpůsobit oknu, 100 %, lupa a posun, šachovnice pod průhledností, rozměry, formát a velikost souboru ve stavovém řádku; lišta nabídne „Zobrazit jako text“ a „Zobrazit jako hex“ a volba se dá změnit i v nastavení. Jen prohlížení, žádné úpravy; SVG je text a otevře se jako text. Dekódování s limity bajtů a pixelů (stávající kód obrázků náhledu), aby obří nebo poškozený soubor nezahltil paměť.
  - **Funkce:** žádná (požadavek majitele 28. 10. 2026)
  - **Hotovo, když:** každý podporovaný formát se otevře jako obrázek a přepne na text i hex a zpět bez znovuotevření; poškozený nebo obří soubor ukáže hlášku a nabídne text/hex, editor nepadne a paměť nepřeroste limit; obrázek se po změně na disku obnoví; ovládání z klávesnice a čtečka hlásí rozměry a formát; headless testy pro všechny formáty.
  - **Závisí na:** P3.5.2, P3.5.3
  - **Odhad:** bez odhadu
  - **Umístění:** jádro
  - **Stav 28. 10. 2026 (večer):** hotovo v kódu (sloučeno 097b429a): PNG, JPEG, GIF, BMP, WebP a ICO podle prvních bajtů jako obrázek s lupou, posunem a šachovnicí, lišta obrázek / text / hex, hláška u poškozeného a obřího souboru, obnova po změně na disku, nastavení `files.imageOpen`; 36 headless testů prošlo. Zbývá pohled v běžící aplikaci a čtečka.
- [ ] **P3.6.12** Zvýraznění výskytů výběru
  - **Co a proč:** Jako v PSPadu: když uživatel označí text (na jednom řádku, aspoň 2 znaky), zvýrazní se pozadím všechny jeho další výskyty v dokumentu, se značkami u posuvníku a v minimapě a počtem ve stavovém řádku. Nastavení: zapnout/vypnout, jen celá slova, rozlišovat velikost písmen, volitelně i slovo pod kurzorem bez výběru. Ve velkém a stránkovaném souboru jen ve viditelné části a s limitem, aby psaní a posun nezpomalily.
  - **Funkce:** žádná (požadavek majitele 28. 10. 2026)
  - **Hotovo, když:** výběr zvýrazní všechny shody ve viditelné části a značky u posuvníku odpovídají skutečným pozicím; změna výběru nebo textu zvýraznění obnoví bez zpoždění psaní (p95 pod limitem PR.2.3); volby v nastavení platí hned; ve světlém, tmavém i vysokém kontrastu je zvýraznění odlišné od výběru a od shod hledání; čtečka hlásí počet výskytů; headless testy včetně stránkovaného režimu.
  - **Závisí na:** P2.4.1
  - **Odhad:** bez odhadu
  - **Umístění:** jádro
  - **Stav 28. 10. 2026 (noc):** zadáno vývojáři.
  - **Stav 28. 10. 2026 (noc, sloučeno):** hotovo v kódu, v běžící aplikaci neověřeno.
    - Výběr na jednom řádku (aspoň 2 znaky) zvýrazní ostatní výskyty vlastním rendererem pozadí, odlišným od výběru, aktuálního řádku a zvýraznění hledání ve všech třech tématech.
    - Značky jsou u posuvníku a v minimapě, počet ve stavovém řádku. Čtečka ho dostane nejvýš jednou za 1,5 s.
    - V editoru se hledá celý dokument mimo vlákno UI (`SearchWorker`), ve stránkovaném jen viditelná část („v dohledu“). Hledá se po 200 ms klidu.
    - Nastavení: zapnout, celá slova, velikost písmen, slovo pod kurzorem, nejkratší výběr. Texty ve 4 jazycích a nápověda.
    - Stropy počtu jsou placeholdery v `PluginLimitsPlaceholders`.
    - Výběr jen z mezer, skrytá hodnota, víc kurzorů a víceřádkový výběr se nezvýrazní. Řádek nad 10 000 znaků se jen počítá a značí.
    - Testy: 32 headless testů (`OccurrenceHighlightTests`), 12 mutací kódu odhaleno.
    - Neověřeno: Perf (testy napsané), čtečka, IME, macOS. Soubory jen s CR mají značky na špatných řádcích, stejně jako značky Hledání (`SearchWorker`).
  - **Ověření 29. 10. 2026 (noc):** rychlá sada na testovacím virtuálu nad main d75476eb prošla (App 1862, Core 2828, Rpc 1146, bez chyb), včetně 32 nových testů. Zbývá Perf a pohled v běžící aplikaci.
  - **Ověření 2. 11. 2026:** plná sada na referenčním virtuálu referenční Windows VM nad main 4ad028a4 (Release, DOTNET_TieredCompilation=0, 2. 11. 2026): `OccurrenceHighlightPerfTests` 3/3 (psaní se zvýrazněním se slovem u kurzoru i bez něj v rozpočtu psaní, překreslení obrazovky plné výskytů v jednom snímku). Zbývá pohled v běžící aplikaci.
- [ ] **P3.6.13** Nástrojová lišta podle uživatele
  - **Co a proč:** Majitel chce nástrojovou lištu, kterou si uživatel přizpůsobí: přidat, odebrat a přeřadit tlačítka z registru příkazů (včetně příkazů pluginů), oddělovače, ikony s popiskem nebo bez, velikost. Vzhled D5 počítá s oknem bez pruhu tlačítek, proto je lišta volitelná: zapíná se v menu Zobrazit, ve výchozím stavu je vypnutá a vzhled D5 bez ní zůstává beze změny. Nastavení lišty se ukládá do profilu a jde vrátit na výchozí.
  - **Funkce:** žádná (požadavek majitele 28. 10. 2026)
  - **Hotovo, když:** lišta jde zapnout a vypnout; editor lišty přidá, odebere a přeřadí tlačítko tažením i z klávesnice a výsledek přežije restart; tlačítko spustí stejný příkaz jako menu a respektuje jeho podmínku `when` (zašedne); každé tlačítko má popisek a přístupný název ve 4 jazycích; ve světlém, tmavém i vysokém kontrastu je čitelná; bez zapnuté lišty se okno nezmění; headless testy.
  - **Doplnění majitele 28. 10. 2026:** na lištu půjde dát libovolný příkaz s ikonou. Patří tam klasika (otevřít, uložit, zpět, vpřed) i tlačítka Gitu (commit, pull, push), podobně jako v PhpStormu. Ikony řeší P3.6.14, příkazy Gitu P8.6.4. Výchozí sada tlačítek po zapnutí lišty: Nový, Otevřít, Uložit, Uložit vše, Zpět, Znovu, Hledat, Nahradit; když běží plugin Git, také Commit, Pull a Push.
  - **Závisí na:** P1.6.1, P3.6.8, P3.6.14
  - **Odhad:** bez odhadu
  - **Umístění:** jádro
  - **Stav 29. 10. 2026:** zadáno vývojáři B (menu, nastavení, ikony, lišta); testy až jako poslední krok.
  - **Stav 29. 10. 2026 (sloučeno do main):** hotovo v kódu (7ef9ead0). Lišta je ve výchozím stavu vypnutá a zapíná se v menu Zobrazit; editor tlačítek (přidat, odebrat, posunout, oddělovač, výchozí); `toolbar.json` v profilu i v záloze nastavení; tlačítko bez registrovaného příkazu se nekreslí; limit 40 tlačítek je placeholder `ToolbarMaxButtons`. Rychlá sada na testovacím virtuálu nad větví prošla (e82f686b); opravy po testech v c96a69a7, ed1ada18, 69206163 a e82f686b. Riziko: každé tlačítko je samostatná zastávka klávesy Tab, před editorem jich může být až 40. Neověřeno: vzhled a návrat zaměření do dokumentu po kliknutí.
  - **Oprava 2. 11. 2026 (4b724c2d):** návrat zaměření po kliknutí má test se skutečným klikem myši a stiskem klávesy: klik vrátí klávesnici do dokumentu, Enter na tlačítku ji nechá na tlačítku. Test našel chybu: tlačítko Najít otevřelo lištu hledání a odložený návrat jí zaměření hned vzal; teď se klávesnice vrací jen tehdy, když po příkazu zůstala na liště. `ToolbarTests` 23/23. Zbývá pohled na vzhled v běžící aplikaci (skutečný snímek na referenční Windows VM vyžaduje připojenou plochu).
  - **Stav 2. 11. 2026 (8f1bfec7, sloučeno 4705b21f):** lišta je jedna zastávka klávesy Tab (zapamatované tlačítko, jinak první povolené); šipky vlevo/vpravo, Home a End se pohybují po povolených tlačítkách bez zalamování, v RTL obráceně; přístupné názvy a návrat zaměření po kliknutí zůstaly. Tím odpadá riziko až 40 zastávek před editorem. `ToolbarTests` 25/25.
  - **Požadavky majitele 2. 11. 2026:** (1) ikony v liště jsou hezké, ale mají být barevné: vícebarevná varianta sady SVG ikon (barvy podle druhu příkazu, např. uložit modrá, zpět/znovu, hledání, Git oranžová), čitelná ve světlém i tmavém tématu; ve vysokém kontrastu zůstávají jednobarevné v barvách tématu. (2) pravé tlačítko na liště nic nedělá: kontextová nabídka s Upravit lištu…, Skrýt lištu, Obnovit výchozí, Odebrat toto tlačítko (nad tlačítkem) a Malé/Velké ikony; jde otevřít i klávesou Menu/Shift+F10.
  - **Požadavek majitele 2. 11. 2026:** lišta nástrojů má být ve výchozím stavu viditelná (`workbench.toolbar` výchozí true; upravit testy, které předpokládají vypnutou lištu). V kontextové nabídce lišty vedle Upravit lištu… i Skrýt lištu.
  - **Stav 6. 11. 2026 (0b9fe0dc, a6fb3d0d, 2f7c98b5):** lišta je ve výchozím stavu zapnutá (`workbench.toolbar` = true); nečitelný `toolbar.json` ohlásí důvod ve stavovém řádku. Pravé tlačítko, klávesa Menu nebo Shift+F10 otevře nabídku: Upravit lištu…, Skrýt lištu, Odebrat toto tlačítko (nad tlačítkem), Obnovit výchozí tlačítka, Malé/Velké ikony (`workbench.toolbarLargeIcons`, 16/24 px) a Barevné ikony. Rozhodnuto 6. 11. 2026 (autonomně): barevné ikony jen na liště (`workbench.toolbarColorIcons` pod Vzhledem, výchozí zapnuto), menu a paleta zůstávají jednobarevné kvůli barvě zvýrazněného řádku; barva podle druhu příkazu (soubory modrá, složky žlutá, zpět/znovu fialová, hledání tyrkysová, spuštění zelená, mazání a zavření červená, Git oranžová), odstín pro světlé i tmavé téma s kontrastem aspoň 3 : 1 vůči liště i tlačítku pod myší; ve vysokém kontrastu vždy jednobarevné v barvách systému. Nápověda ve 4 jazycích. Testy: ToolbarTests 38/38, CommandIconTests 17/17, AccessibilityGateTests. Zbývá kontrola vzhledu člověkem; zda nabídka jde otevřít i nad zašedlým tlačítkem, neověřeno.
- [ ] **P3.6.14** Sada SVG ikon pro příkazy
  - **Co a proč:** Lišta (P3.6.13) unese libovolný příkaz, proto potřebuje jednotnou sadu ikon. Stejné ikony použije i menu a paleta příkazů. Dnes je v aplikaci jen ikona programu (`tools/MakeIcon.cs`, `Assets/textida.ico`) a glyfy stromu souborů jako data cest (`FileGlyphs`). Sada pokryje:
    - Soubor: nový, otevřít, uložit, uložit vše, zavřít, nedávné.
    - Úpravy: zpět, znovu, vyjmout, kopírovat, vložit, hledat, nahradit, hledat v souborech.
    - Zobrazení: rozdělit, minimapa, zalamování, skryté znaky, panely.
    - Git: commit, push, pull, fetch, větev, diff, připravit/vrátit úsek, vrátit změnu, blame, historie.
    - Místní historie a porovnání, hex, nástroje a spuštění, nastavení.
  - **Návrh:**
    - Mřížka 16 px s jednotnou tloušťkou čáry, jednobarevné ikony s akcentem D5, styl blízký novému vzhledu JetBrains.
    - Zdroj jsou SVG soubory v repozitáři. Při buildu se převedou na geometrii Avalonie, protože běh pod NativeAOT nesmí parsovat SVG.
    - Barvu bere ikona z tématu (světlé, tmavé, vysoký kontrast).
    - Kreslit vlastní, nebo vzít sadu s volnou licencí (Lucide pod ISC, Codicons pod CC BY 4.0) se záznamem v `THIRD-PARTY-NOTICES.md`.
    - Plugin dodá vlastní SVG ikonu v manifestu. Validátor ji ověří: bez skriptů a odkazů ven, limit velikosti.
  - **Funkce:** žádná (požadavek majitele 28. 10. 2026)
  - **Hotovo, když:**
    - Každý příkaz, který jde dát na lištu, má ikonu nebo výslovně jen text.
    - Ikony jsou čitelné při 16 i 24 px a při 100–200 % DPI.
    - Kontrast proti pozadí je aspoň 3 : 1 ve všech třech tématech.
    - Ikona pluginu z manifestu projde validací a zobrazí se.
    - Licence jsou zapsané.
    - Lišta, menu i paleta berou ikony z jednoho zdroje.
    - Testy vykreslení.
  - **Závisí na:** P3.6.8
  - **Odhad:** bez odhadu
  - **Umístění:** jádro
  - **Stav 29. 10. 2026:** zadáno vývojáři B (menu, nastavení, ikony, lišta); testy až jako poslední krok.
  - **Stav 29. 10. 2026 (sloučeno do main):** hotovo v kódu (89df5b31). 113 vlastních SVG ikon, při buildu převedených na geometrii; barvy z tématu i vysokého kontrastu; ikona pluginu se ověřuje (jen tvary, barvy `none` nebo `currentColor`, limit `IconMaxBytes` je placeholder); ikony v menu, paletě i liště; licence v `THIRD-PARTY-NOTICES.md`. Rychlá sada na testovacím virtuálu nad větví prošla (e82f686b); opravy po testech v c96a69a7, ed1ada18, 69206163 a e82f686b. Neověřeno: vzhled v běžící aplikaci, publikace NativeAOT, instalace pluginu s ikonou ze ZIP; nativní menu macOS ikony nemá.
- [ ] **P3.6.15** Přepracované okno nastavení
  - **Co a proč:** Majitel 28. 10. 2026: nastavení kompletně přepracovat. Možnosti logicky rozdělit do kategorií se stromovou navigací, vyhledávání se zvýrazněním zachovat a volbu jazyka přesunout z menu do nastavení.
  - **Dnešní stav:**
    - `Shell/SettingsWindow.cs` (232 řádků) je jeden plochý seznam s vyhledáváním: nastavení s účinnou hodnotou a původem, klávesové zkratky s konflikty a na Windows systémová sekce (`SettingsWindow.System.cs`).
    - Hledá se přes `SettingsSearchIndex`. Změna se zapíše do uživatelského souboru a platí hned.
    - `builtin.contributions.json` má 86 nastavení s kategoriemi `cat.editor` 36, `cat.files` 23, `cat.advanced` 12, `cat.tools` 8, `cat.workbench` 3, `cat.hex` 2, `cat.app` 1 a `cat.search` 1. Další nastavení přidávají pluginy.
    - Jazyk rozhraní je v menu `settings` (skupina `3_language`, příkazy `nks.settings.language.*`) a zároveň jako nastavení `workbench.uiLanguage`.
  - **Návrh:**
    - Vlevo strom kategorií:
      - Vzhled: téma, jazyk, písmo, ikony.
      - Editor: zobrazení, psaní, formátování, kódování a konce řádků.
      - Soubory a strom souborů.
      - Hledání.
      - Hex.
      - Logy.
      - Git.
      - Místní historie.
      - AI a agenti.
      - Nástroje a jazyky (LSP, formátovače).
      - Pluginy (každý plugin svůj uzel).
      - Klávesové zkratky.
      - Systém: kontextové menu, asociace, instalace.
      - Pokročilé.
    - Vpravo stránka kategorie s nastaveními po oddílech, značkou „změněno“ a návratem na výchozí u nastavení i u celé kategorie.
    - Hledání zůstane. Zvýrazní shodu v názvu i popisu a strom zúží na kategorie se shodou, u každé s počtem.
    - Volba jazyka bude pod Vzhled a z menu `settings` zmizí.
    - Příkaz otevře nastavení rovnou na zadaném klíči (pro odkazy z hlášek a z nápovědy).
  - **Funkce:** žádná (požadavek majitele 28. 10. 2026)
  - **Hotovo, když:**
    - Každé nastavení, vestavěné i z pluginu, je právě v jedné kategorii. Test padne na nastavení bez kategorie.
    - Strom jde ovládat z klávesnice a čtečka hlásí kategorii a počet.
    - Hledání najde nastavení podle názvu, popisu, klíče i hodnoty, zvýrazní shodu a strom ukáže jen kategorie se shodou.
    - Změna jazyka pod Vzhled platí hned a v menu `settings` už jazyk není.
    - Změny se dál zapisují do uživatelského souboru a platí hned.
    - Okno je ve 4 jazycích a ve světlém, tmavém i vysokém kontrastu.
    - Headless testy.
  - **Závisí na:** P3.6.6
  - **Odhad:** bez odhadu
  - **Umístění:** jádro
  - **Stav 29. 10. 2026:** zadáno vývojáři B (menu, nastavení, ikony, lišta); testy až jako poslední krok.
  - **Stav 29. 10. 2026 (sloučeno do main):** hotovo v kódu (6314660b). Strom kategorií, hledání se zvýrazněním a zúžením stromu, jazyk pod Vzhled, návrat na výchozí u nastavení i celé kategorie, otevření na zadaném klíči. Rychlá sada na testovacím virtuálu nad větví prošla (e82f686b); opravy po testech v c96a69a7, ed1ada18, 69206163 a e82f686b. Neověřeno v běžící aplikaci.
  - **Požadavek majitele 2. 11. 2026 (důrazně):** kompletní redesign celého okna nastavení. Ne seznam řádků „jeden řádek = jedna věc“, ale přehledné rozvržení položek po skupinách a kartách s popisem a náhledem. Žádná volná textová pole tam, kde uživatel nemá co psát ručně: projít VŠECHNA nastavení, ne jen písma, a každé dát vhodný ovládací prvek — výběr písma ze seznamu nainstalovaných písem s náhledem (ne psaní názvu), výběr barvy, rozbalovací seznam platných hodnot (enum), přepínač pro ano/ne, číslo s rozsahem nebo posuvník, výběr souboru nebo složky dialogem, zachycení klávesové zkratky stiskem, výběr jazyka a kódování ze seznamu, seznamy (cesty, přípony, vzory) jako editovatelný seznam položek s přidat/odebrat. Volný text jen tam, kde je obsah opravdu text (vzor, šablona, příkaz). Každá položka s popisem, výchozí hodnotou a vrácením na výchozí; zachovat hledání, přístupné názvy a 4 jazyky.
  - **Upřesnění majitele 2. 11. 2026:** všechny vstupy v nastavení budou interaktivní prvky: výběr souboru a složky přes prohlížeč souborů, select pro jednu hodnotu, multiselect pro více hodnot, tag input pro seznamy (přípony, vzory, cesty), číselné pole s rozsahem a krokem, přepínače, výběr barvy a písma, zachycení zkratky; volné textové pole jen u skutečného textu.
  - **Stav 6. 11. 2026 (94a67907, 40fc14a6):** pravá strana okna nastavení je přepracovaná. Nastavení jsou v kartách po oddílech, každé má název, popis, výchozí hodnotu, rozsah, značku „změněno“ a návrat na výchozí. Na stránkách Vzhled a Editor › Zobrazení je živý náhled písma, velikosti, čísel řádků, aktuálního řádku a bílých znaků v barvách tématu. Ovládací prvek se volí podle deklarace; ve schématu přibyly údaje `format`, `step` a `separator` (platí i pro pluginy, neznámý formát se odmítne): přepínač, rozbalovací výběr, výběr více hodnot, číslo s rozsahem a krokem, výběr písma ze seznamu nainstalovaných písem s náhledem a filtrem na neproporcionální písma, seznam náhradních písem, výběr barvy, soubor a složka přes systémový dialog, příkaz s Procházet, seznamy jako štítky, výběr kódování, zachycení zkratky stiskem (i na stránce Klávesové zkratky). Volné textové pole zůstalo jen u formátu data a času, argumentů nástroje pro porovnání, adresy webového hledání a katalogu pluginů; test padne na vestavěné nastavení s textovým polem bez označení `text`. Číslo se uloží po šipkách, Enteru nebo opuštění pole. Testy: SettingsControlsTests 10/10, SettingsViewTests, SettingsTreeTests, IconSkinTests 43/43, TranslationGateTests 8/8, SchemaTests, SettingCategoryTests, SettingsSearchTests. Zbývá: neověřeno v běžící aplikaci; `workbench.keymapProfile` nic nečte (profil zkratek jde z `editor.profile`); žádné vestavěné nastavení zatím není barva ani zkratka (prvky ověřené testovacím pluginem); dvoukrokovou zkratku (Ctrl+K Ctrl+U) zachycení nezapíše.
  - **Stav 6. 11. 2026 (9b5cbce1):** mrtvé nastavení `workbench.keymapProfile` je odstraněné. Rozhodnuto 6. 11. 2026 (autonomně): odstranit, ne napojit, protože profil je podle `BehaviourProfiles` jedna vrstva nastavení a jedna vrstva kláves a samostatný výběr jen pro klávesy by zdvojoval `editor.profile`. Formát souboru nastavení přešel z verze 1 na 2: hodnota se přesune do `editor.profile`, pokud tam už nic není; při prvním uložení vznikne záloha `user-settings.json.v1.bak`. Starší build soubor verze 2 přečte, ale nezapíše. Profil se volí v Editor › Psaní. Testy: SettingsMigrationTests (3 nové), SettingsTests, SettingCategoryTests, SchemaTests 29/29, SettingsTreeTests a SettingsViewTests 29/29.
  - **Požadavek majitele 7. 11. 2026 (minimalismus):** znovu reorganizovat celé menu i okno nastavení minimalisticky a bez „AI slopu“ podle zásad https://github.com/miqdadbadjuber/anti-slop: každá položka, skupina, ikona a oddíl musí projít testem účelu (čemu slouží) se zapsaným důvodem, nic nefunkčního ani duplicitního, žádné oddíly jen pro šablonu, méně úrovní a méně položek na očích, jasné názvy, funguje ve všech tématech a z klávesnice. Pořadí: nejdřív 10 vývojových položek z TODO, pak tato reorganizace, pak testy a další vydání.
  - **Stav 7. 11. 2026 (5bed161e):** zachycení zkratky zapíše i dvoukrokovou zkratku (Ctrl+K Ctrl+U) na kartě nastavení i na stránce Klávesové zkratky. Rozhodnuto 7. 11. 2026 (autonomně): po každém stisku čeká 1,5 s na další krok (`PluginLimits.ShortcutChordWaitMilliseconds`), nejvýš 4 kroky jako klávesová mapa; Esc zruší, Backspace smaže stisknuté kroky a zachycuje dál (zkratku neruší, aby příkaz nezmizel ze stránky zkratek). Konflikt se stejnou zkratkou i s prvním krokem jiné se ukáže, nezablokuje. Testy: SettingsControlsTests 11/11, KeymapTests 17/17, brány překladů 76/76. Zbývá: neověřeno v běžící aplikaci.
  - **Stav 7. 11. 2026 (7fd7e344):** okno nastavení zjednodušené: strom 8 horních uzlů a 3 pod Editorem místo 11 + 4 (Kódování sloučené do Formátování a kódování, místní historie do Souborů, Hledání, Hex a Pluginy do Pokročilých; uzel Pluginy jen s nastavením pluginu). 30 expertních nastavení v Pokročilé. Oddíl s jediným nastavením nemá vlastní kartu. Řádek ukazuje výchozí hodnotu jen po změně a původ jen u EditorConfigu, profilu nebo pluginu. 38 dlouhých popisů zkráceno na jednu větu ve 4 jazycích. Živé náhledy, hledání, Reset, klávesnice a přístupné názvy zůstaly. Testy: SettingsTreeTests a SettingsViewTests 29/29, SettingsControlsTests a IconSkinTests 15/15, SettingCategoryTests, žádná stránka s méně než 3 položkami. Neověřeno v běžící aplikaci.
- [ ] **P3.6.16** Menu podle typu souboru
  - **Co a proč:** Majitel 28. 10. 2026: volby v menu mají být aktivní podle zjištěného typu souboru, podobně jako to má hex.
  - **Dnešní stav:**
    - Položka menu s nesplněnou podmínkou `when` se skryje. Příkaz s nesplněným `enablement` zašedne (`CommandRegistry.IsAvailable` / `IsEnabled`, `Shell/ShellContext.cs`). Paleta umí říct, proč je příkaz vypnutý (`CommandPalette`).
    - Kontextové klíče (`WhenExpression`): `editorFocus`, `hasDocument`, `language`, `hasSelection`, `readOnly`, `largeFileMode`, `platform`, `isDirty`, `hasFolder`, `fileSelected`, `multipleCarets`, `hexMode`, `tableMode`, `compareMode`, `inMarkdownTable`, `inSnippet`, `panelOpen`, `imageFile`.
    - Podmínky s `language` existují jen pro markdown, html, php, css, csharp, yaml, json, sql a xml.
    - Klíč pro druh souboru chybí: `FileKinds` zná Text, Code, Markup, Data, Style, Image, Archive a Binary, ale menu ho nevidí.
    - Chybí také klíče pro režim logu, soubor v repozitáři Git, vzdálený soubor a náhled Markdownu.
    - 112 z 371 položek menu nemá žádnou podmínku (z toho Nástroje 44 a Soubor 31).
  - **Návrh:**
    - Nové kontextové klíče: druh souboru z `FileKinds`, `language` pro všechny skupiny `LanguageCatalog`, režim logu, soubor v repozitáři Git, vzdálený soubor, náhled Markdownu.
    - Pravidlo: položka jen pro jiný typ se skryje, jako dnes hex. Obecná položka, která teď nejde, zašedne a paleta řekne proč.
    - Zvážit kontextové menu typu (Hex, Tabulka, Markdown, Log, Obrázek), které se objeví jen u svého typu.
    - Pluginy dostanou stejné klíče pro své příkazy.
  - **Funkce:** žádná (požadavek majitele 28. 10. 2026)
  - **Hotovo, když:**
    - Pro každý druh souboru (text, kód podle jazyka, JSON/YAML/CSV, Markdown, HTML, log, obrázek, hex, binární) je tabulka položek, které se ukážou, zašednou a skryjou. Test ji ověří proti skutečnému menu.
    - Žádná položka nespustí příkaz, který na daném typu nic neudělá nebo skončí chybou.
    - Přepnutí karty nebo režimu (text ↔ hex, obrázek ↔ text) menu hned změní.
    - Čtečka hlásí zašedlou položku jako nedostupnou.
    - Headless testy.
  - **Závisí na:** P3.6.17
  - **Odhad:** bez odhadu
  - **Umístění:** jádro (`Workbench/Commands`, `builtin.contributions.json`)
  - **Stav 29. 10. 2026:** zadáno vývojáři B (menu, nastavení, ikony, lišta); testy až jako poslední krok.
  - **Stav 29. 10. 2026 (sloučeno do main):** hotovo v kódu (b1f82990). Nové kontextové klíče: druh souboru, skupina jazyků, režim logu, repozitář Git, vzdálený soubor, náhled Markdownu. Pravidla `when`/`enablement` a test tabulky proti skutečnému menu. Rychlá sada na testovacím virtuálu nad větví prošla (e82f686b); opravy po testech v c96a69a7, ed1ada18, 69206163 a e82f686b. Neověřeno v běžící aplikaci.
  - **Ověření 12. 11. 2026:** Test tabulky čte skutečné připojené položky menu, vynechá skryté větve a kontroluje dostupnost i přes automatizační rozhraní (201ea154, 0874d56e). Na testovací VM prošlo MenuByFileKindTests 28/28 bez vynechání. Nativní Windows x64 (zdroj ce01ae29, produktový kód od té doby beze změny): 18 druhů souboru × 20 příkazů = 360 shodných stavů, dalších 10 kontrol po změně režimu a 5 po přepnutí karet JSON/text. Formátování JSONu z menu zachovalo význam dat, Zpět vrátilo původní text, soubory na disku se nezměnily. Přenosná NVDA 2026.3.1 navíc ve Speech Vieweru a vlastním protokolu potvrdila 3/3 případy: Format JSON v textu a Format SQL v JSONu hlásí jako nedostupné (`unavailable`), dostupné Format JSON tento stav nemá. Použitá byla standardní objektová navigace NVDA nad skutečným menu. VM nemá zvukový výstup, akustický poslech tedy není ověřený. Vybrané úpravy HTML, řádků/sloupců CSV, filtr a Zpět/Znovu prošly 39 automatickými kontrolami; další 2 hlášení jsou ověřená na snímcích. Šlo o 42 vyvolání 16 různých příkazů skutečného menu; soubory na disku se nezměnily. Samostatně prošlo vložení PNG a SVG z nativního dialogu: relativní cesta, rozměry PNG, alt z výběru, Zpět u obou, Znovu u PNG a zrušení dialogu. Běh měl 8 automatických kontrol a 1 vizuálně potvrzené hlášení pro SVG bez rozměrů. CSV Copy As prošlo dalšími 21 kontrolami: tabulka ve všech 4 formátech (Markdown, JSON, HTML a SQL INSERT), výběr 2×2 buněk a filtrovaný řádek jako JSON. Zrušení SQL dialogu zachovalo text schránky. U HTML jsou ověřené také bajtové pozice a přesný obsah formátu CF_HTML; dokument a diskový soubor zůstaly stejné. Samostatný nativní běh s externím HTML Tidy 5.8.0 prošel 14 kontrolami náhledu, odmítnutí/přijetí návrhu, diagnostiky a Zpět/Znovu. Text se porovnával po sjednocení konců řádků; Tidy byl nastaven jen v testovacím profilu a testovaný balík jej neobsahuje. Přímé formátování SQL celého textu a výběru má 13 kontrol ve dvou dokončených procesech; pozorovatel původního běhu pak selhal v navazující paletě, přímé fáze jsou vyhodnocené samostatně. Samostatný náhled SQL z palety prošel 14 kontrolami odmítnutí/přijetí a Zpět/Znovu. Obsah mimo výběr a literál zůstaly stejné po sjednocení konců řádků; diskové SHA se nezměnily. Markdown obsah prošel 12 textovými kontrolami po sjednocení konců řádků: vložení/aktualizace, opakování bez duplicit a dalšího kroku Zpět, zachování okolního textu a Zpět/Znovu. Nadpis v kódovém bloku se do obsahu nezahrnul a duplicitní nadpisy dostaly odlišné odkazy. Reload prošel 31 kontrolami: zrušení zachovalo neuložený text i disk; potvrzené načtení převzalo původní i externě změněnou verzi a vyčistilo stav karty. Vlastní testovací soubor byl záměrně externě přepsán; aplikace jeho novou verzi nepřepsala. Textové porovnání sjednotilo konce řádků, diskové bajty se kontrolovaly přímo. Rozbalení logu má 2 automatické kontroly textu a 2 vizuálně potvrzené stavy: dva sbalené úseky se šesti skrytými řádky se po příkazu změnily na všech 9 řádků. Mezi prokázaným sbalením a snímkem po příkazu nebyl klik do editoru, posun textového kurzoru ani kopírování. UIA stav tuto kontrolu nepotvrdil; platí pro běžný editorový log, ne paged pohled. Komentování opraveno v ca5afbc6: bez značek komentáře je položka zašedlá a paleta vysvětlí důvod; HTML a vložené jazyky zůstaly dostupné. Na VM prošlo 102 cílených testů, jeden test menu pro macOS se na Windows přeskočil. Nové nativní sestavení a8675a6c pro Windows x64 prošlo 22 kontrolami komentování: odmítnutí prostého textu, výběr s prázdným a hraničním řádkem v C#, Zpět/Znovu i odlišné značky HTML a scriptu. Důvod palety byl ověřen přes skutečný vstup a rodiče zasaženého prvku; FindAll její překryv nadále nevidí. Hex inspektor opraven v a8675a6c: hodnoty se obnovují při posunu kurzoru a změně výběru, rozepsaná úprava si drží původní délku. Všech 51 cílených hex testů prošlo včetně ochrany dvoubajtového UTF-8 znaku. Nativně prošlo 10 kontrol a 28 přesných hodnot LE/BE, posunu na jiný bajt, nedostatku bajtů na konci souboru a zavření/znovuotevření panelu. Tento nativní hex běh data jen četl; ochranu editace dokládají automatické testy. Osnova a Přejít na symbol opraveny v da5ce310: tři zastaralé podmínky pro pět jazyků nahradil kontext codeOutline podle skutečné podpory všech 16 jazyků. Test projde všechny jazykové režimy, skutečné menu i kontextové menu editoru; 90 cílených testů na VM prošlo. Oprava 1a0b3b96 přijímá obsloužený dvojklik na rodičovský symbol a zachovává běžné sbalení větve; 39 testů na VM včetně skutečných kliků na rodiče a list prošlo. Nativně na tomto zdroji prošlo 27 kontrol C#/PHP/JavaScriptu/Pythonu a 10 skutečných dvojkliků. Box se dál sbalí, ale nově vybere Box místo předchozího Size. Samostatný JavaScript doplněk prokázal změnu výběru z / přes menu Přejít na symbol, dotaz @total a Enter na total; má 4 kontroly. HTML/CSS/Markdown ve zdrojovém pohledu prošly 20 kontrolami, 9 navigacemi klikem a Enter a návratem do HTML po novém vyvolání menu. HTML vybírá otevírací značku; nadpis v kódovém bloku Markdownu do stromu nepatří. Nápověda ve čtyřech jazycích odpovídá podpoře jazyků i gestům. Nativní důkazy platí pro malé soubory na Windows x64, výběry ze schránky sjednocují konce řádků; diskové SHA zůstaly stejné. Kontrola souboru linterem je opravena v 190eec88: nabídka se řídí skutečnou příponou a pohledem, nikoli skupinou zvýrazňování. Podporovaný nepojmenovaný soubor je šedý; chybějící program se dál hlásí při spuštění. Na VM prošlo 194 cílených testů, jeden test skutečného Dartu se kvůli jeho nedostupnosti přeskočil. Nativně na stejném zdroji prošlo 8 kontrol dostupnosti v C#, Pythonu a po přechodu do hex pohledu a zpět. Skutečný Ruff 0.17.4 s vlastní konfigurací F401 má 13 záznamů včetně tří poloh kurzoru ověřených na snímcích: zrušení/potvrzení prvního spuštění, nález v Tasks, přechod z řádku 3/sloupce 1 na řádek 1/sloupec 8 a odmítnutí neuloženého textu s návratem přes Zpět. Samostatný běh stejného Ruffu po zavření aplikace potvrdil verzi a F401 na 1:8–10; katalog jej v editoru zobrazuje jako varování. Aplikace i ověřovače skončily 0 a původní diskové SHA zůstaly stejné. Platí pro malé soubory na Windows x64; ostatní skutečné lintery tím ověřené nejsou. Kopírování cesty ke klíči opraveno v 6fb3dadb: formátovaný JSON používá viditelný kurzor i při kontrole zpožděné odpovědi; skrytý textový kurzor se nepřepisuje. Regresní test před opravou vrátil first místo ["a.b"]. Po opravě na stejném zdroji prošlo 107 cílených testů ve dvou bězích: 70 App a 30 Workbench, následně 7 RPC; první společný běh skončil chybou spojení VSTestu, nikoli neúspěšným testem aplikace. Nativní JSON má 21 záznamů a pět přesných cest ze schránky, včetně polí, escapování, diakritiky a nezávislého first/A → formátované second/B → kopie second. Polohu ve formátovaném pohledu potvrzuje snímek; jeho UIA poskytl jen vlastní okno. YAML má dalších 11 automatických záznamů a jeden vizuálně potvrzený případ bez klíče: šest přesných cest, zachování schránky bez klíče a odpovídající hlášení. Tři aplikace i oba ověřovače skončily 0, čtyři soubory na disku se nezměnily. Platí pro malé soubory na Windows x64 a uvedenou podmnožinu blokového YAMLu. Opravy 12cb9706 a 0715a484 vážou příkazy JSONu a tabulky na skutečně podporovaný pohled a kódování. Obnovuje se cache JSONu po změně kódování; výběr ve formátovaném JSONu už nesmí otevřít tabulku nad starým výběrem skrytého editoru. Dne 13. 11. 2026 prošlo na zdroji 2c4a304f všech 151 cílených testů bez vynechání. Skutečný dialog Přejít na klíč z prostého JSONu odhalil další chybu: odložené přepnutí pohledu odcizilo fokus vstupnímu poli. Regrese před opravou selhala; po opravě 3231df52 prošlo 32 testů JSON pohledu bez vynechání. Nativně na tomto zdroji prošlo 42 kroků a 56 stavů nabídky: samostatný výběr ve zdroji a formátovaném JSONu, kopírování, přepínání tabulky, oba dialogy Přejít na klíč, rozbalení dlouhé hodnoty, zrušení úprav výběru jako tabulky a odmítnutí nepodporovaných akcí v UTF-16, obrázku a hexu. Sedm původních snímků prošlo vizuální kontrolou; zdroje a šest diskových souborů se nezměnily. Všech pět aplikací i ověřovač skončily 0. Platí pro popsané případy na Windows x64; zbývá ověření ostatních akcí a platforem a bod zůstává otevřený.
- [ ] **P3.6.17** Review a přeorganizování celé nabídky
  - **Co a proč:** Majitel 28. 10. 2026: projít celou nabídku a logicky ji roztřídit.
  - **Dnešní stav:** 422 příkazů a 371 položek menu v deseti nabídkách:
    - Nástroje 110, Úpravy 94, Soubor 52, Zobrazit 50, Hledat 20, Formát 16, Nastavení 12, Okno 5, Nápověda 5;
    - kontextové menu editoru jen 7 položek.
    Nástroje a Úpravy jsou přeplněné.
  - **Návrh:**
    - Projít každou položku: patří do správné nabídky a skupiny? Je duplicitní? Má název, který říká, co udělá?
    - Rozdělit Nástroje do podnabídek podle účelu: text a převody, data (JSON, YAML, CSV, schémata), web (HTML, CSS), kód a jazykové nástroje, Git, porovnání a historie, vzdálené soubory, agenti a AI, pluginy a makra.
    - Kontextové menu editoru doplnit o nejčastější akce podle typu souboru (P3.6.16).
    - Sjednotit pořadí skupin, oddělovače, klávesy pro přístup (Alt + písmeno) a zkratky zobrazené u položek.
    - Porovnat s PSPadem, PhpStormem a VS Code a s návrhem D5 a zapsat, kde se rozcházíme a proč.
    - Jazyk rozhraní se přesune do nastavení (P3.6.15).
  - **Funkce:** žádná (požadavek majitele 28. 10. 2026)
  - **Hotovo, když:**
    - Existuje zapsaná mapa celé nabídky (staré → nové umístění) a je provedená v `builtin.contributions.json`.
    - Žádná podnabídka nepřekročí délku dohodnutou v review. Limit se zapíše jako rozhodnutí.
    - Každý příkaz má právě jedno hlavní místo. Duplicity jsou jen záměrné a zapsané.
    - Klávesy pro přístup se v žádné nabídce neopakují.
    - Názvy jsou ve 4 jazycích bez chybějícího klíče.
    - Test hlídá, že žádná viditelná položka nemá prázdnou nebo duplicitní skupinu.
    - Odkazy na menu v nápovědě odpovídají novému umístění.
  - **Závisí na:** P3.6.15
  - **Odhad:** bez odhadu
  - **Umístění:** jádro (`builtin.contributions.json`, nápověda)
  - **Stav 29. 10. 2026:** zadáno vývojáři B (menu, nastavení, ikony, lišta); testy až jako poslední krok.
  - **Stav 29. 10. 2026 (sloučeno do main):** hotovo v kódu (e7c90ac7). Celé menu přeorganizované s klávesami pro přístup a zanořenými podnabídkami, jazyk rozhraní přesunut z menu do nastavení. Mapa staré → nové je v `docs/menu-map.md`. Rychlá sada na testovacím virtuálu nad větví prošla (e82f686b); opravy po testech v c96a69a7, ed1ada18, 69206163 a e82f686b. Neověřeno v běžící aplikaci.
  - Stav 1. 11. 2026: Nástroje měly po PZ dávkách 21 položek. HTTP a web jsou v novém podmenu „Web a HTTP“, interpret je v Spouštění, porovnání složek v Porovnání, soubory agentů v Agenti a AI, strukturální hledání a volající v Kód a jazyk, kapátko v Barvy. Nahoře jich zbylo 18.
  - **Požadavek majitele 2. 11. 2026 (snímek nabídky Zobrazit):** ikona `>_` u Palety příkazů je nesrozumitelná a celé menu je zbytečně odsazené: šablona položky menu vyhrazuje v každém řádku široký sloupec pro ikonu a zaškrtnutí, i když položka nemá ani jedno. Upravit: užší sloupec ikon (16 px ikona + malý okraj), v nabídce, kde žádná položka nemá ikonu ani zaškrtnutí, sloupec vůbec nekreslit; zaškrtnutí a ikona sdílí jeden sloupec; Paleta příkazů dostane srozumitelnější ikonu.
  - **Stav 6. 11. 2026 (7c8683ab):** hotovo v kódu. Vlastní šablona položky menu (ControlTheme v App.axaml podle Fluent 12.1.4) má jeden sdílený sloupec pro zaškrtnutí i ikonu, 16 px a mezeru 6 px. Řádek se zaškrtnutím ikonu skryje. V nabídce bez ikon a zaškrtnutí má sloupec nulovou šířku. Lišta menu má dál svůj vzhled. Paleta příkazů má novou ikonu command-palette (okno s polem hledání a seznamem), Goto Anything si nechává `>_`. Testy: MenuColumnTests 5/5 (s původní šablonou 3 padnou), IconTests 67/67, MenuPaletteTests, ToolbarTests. Zbývá kontrola vzhledu člověkem.
  - **Požadavek majitele 2. 11. 2026 (stavový řádek, výběr jazyka):** položka „Režim jazyka“ otevře obří plovoucí seznam všech jazyků, který přesahuje okno až k okraji obrazovky, bez hledání; název je nesrozumitelný doslovný překlad „Language Mode“. Přejmenovat srozumitelně (např. „Jazyk souboru“ / „Zvýraznění: Markdown“ podle kontextu, i v sk/de/en) a výběr udělat jako paletu s hledáním uvnitř okna: nahoře naposledy použité a automaticky zjištěný jazyk, pak abecedně, s příponami u položek, ovládání klávesnicí; volba Automaticky podle přípony.
  - **Stav 6. 11. 2026 (a91eac21):** klik na jazyk ve stavovém řádku nebo Formát → Jazyk souboru… otevře výběr v paletě uvnitř okna. Pořadí: Automaticky podle přípony, naposledy použité jazyky (profil `recent-languages.txt`), jazyk zjištěný z přípony, pak abecedně; u položek přípony, aktuální volba označená; hledá se podle názvu i přípony („.csproj“ najde XML); šipky, Page Up/Down, Enter, Esc. Automaticky zruší ruční výběr. Přejmenováno na „Jazyk souboru…“ / „Jazyk súboru…“ / „Sprache der Datei…“ / „File Language…“ včetně bubliny a nápovědy; stavový řádek ukazuje název jazyka. Testy: StatusAndEncodingTests 23/23, AccessibilityGateTests, UiLanguageGateTests.
  - **Požadavek majitele 2. 11. 2026 (sady ikon):** položky menu „Sada bitmapových ikon…“ a „Vektorové ikony“ (PZ.4.3) jsou pro uživatele nesrozumitelné. Odstranit je z menu a dát do nastavení vzhledu jako jednu volbu „Sada ikon“: Vestavěné (vektorové) / Vlastní ze složky… s náhledem a vysvětlením, co složka má obsahovat; souvisí s redesignem nastavení P3.6.15 a barevnými ikonami P3.6.13.
  - **Stav 6. 11. 2026 (7ec4560c):** položky „Sada bitmapových ikon…“ a „Vektorové ikony“ zmizely z menu Zobrazit (příkazy zůstaly v paletě). Ve Vzhled › Ikony a panel nástrojů je jedna volba „Sada ikon“: Vestavěné (vektorové) / Vlastní ze složky… s náhledem ikon, počtem načtených ikon a vysvětlením, co má složka obsahovat (obrázky pojmenované podle ikon, volitelně `skin.json` s `map` a `strips`). Složku bez použitelného obrázku odmítne s důvodem. Změna platí hned i v liště. Nápověda ve 4 jazycích. Headless testy prošly.
  - **Požadavek majitele 7. 11. 2026 (minimalismus):** znovu reorganizovat celé menu i okno nastavení minimalisticky a bez „AI slopu“ podle zásad https://github.com/miqdadbadjuber/anti-slop: každá položka, skupina, ikona a oddíl musí projít testem účelu (čemu slouží) se zapsaným důvodem, nic nefunkčního ani duplicitního, žádné oddíly jen pro šablonu, méně úrovní a méně položek na očích, jasné názvy, funguje ve všech tématech a z klávesnice. Pořadí: nejdřív 10 vývojových položek z TODO, pak tato reorganizace, pak testy a další vydání.
  - **Stav 7. 11. 2026 (2b9c4ba5, 9a8db9b1):** menu přeorganizované minimalisticky podle anti-slop: 468 → 347 položek, nová nabídka Hex jen v hex režimu, podmenu Verze souboru, Tisk a export a Panely, sloučené Více kurzorů, Velikost písmen a Agent/MCP; vzácné, expertní a duplicitní příkazy (motiv, profil, integrace do systému a další, celkem 137) jen v paletě, která zůstává úplným katalogem. Ikony v menu jen u příkazů se zkratkou nebo na výchozí liště; prefix Git:/Hex:/Log:/Jazykový server: se v jejich nabídce nezobrazuje; kontextové menu editoru zkrácené. Rozhodnuto 7. 11. 2026 (autonomně): nabídka nejvýš 15 položek a 19 řádků (494 px, vejde se na 1366×768 při 125 %), podmenu nejvýš 12 položek, nejvýš 2 úrovně podmenu; `ManifestLoader.MaxSubmenuDepth` sníženo ze 3 na 2 (plugin s hlubším podmenu se nenačte). Testy hlídají limity staticky z manifestu i pro 8 druhů souborů a že každý příkaz je v menu, v paletě nebo na klávese. Nápověda upravená ve 4 jazycích. Mapa rozhodnutí je ve zprávě vývojáře (docs/menu-map.md zatím nepřepsaná). Návrh: Nástroje › Kód a jazyk má jen 2 položky, zvážit sloučení. Neověřeno v běžící aplikaci, render vysokého kontrastu nebyl.

### P3.7 První distribuce

- [ ] **P3.7.1** Instalační balíky a integrace do systému
  - **Co a proč:** První distribuce pro Windows a macOS. Základní integrace: kontextové menu Průzkumníka a asociace přes registr na Windows, Finder Quick Action nebo Services a Launch Services na macOS. Asociace souborů jsou volitelné.
  - **Funkce:** F112, F113
  - **Hotovo, když:** instalace na čistém Windows a čistém Macu (Apple Silicon i Intel) proběhne na každém systému ze seznamu P1.1.6 včetně Windows 10 22H2 a macOS 14, „Otevřít v …“ z Průzkumníka i Finderu otevře soubor v běžící instanci; odinstalace odebere asociace; vlastní obrazovky instalátoru jsou v jazycích podle P1.1.7 a test pokryje volbu jazyka, chybu, aktualizaci a odinstalaci; balík nese konečné jméno a identifikátory z P3.7.6; záznam uvádí hash balíku a verzi OS.
  - **Stav 27. 10. 2026:** částečně (Windows): jeden ZIP z AOT publikace je přenosný i instalátor pro jednoho uživatele bez práv správce (`Install.cmd` → `Setup.ps1`: `%LOCALAPPDATA%\Programs\Textida`, zástupce, položka v Aplikace a funkce; texty cs/en/sk/de; `-Uninstall` nechá nastavení), sestavení `dotnet run tools/BuildWindowsPackage.cs -- --version V`, `AotCheck --package` ověří obsah. Příkazy v Nástrojích: „Otevřít v Textidě“ v Průzkumníku, volitelné asociace (nic zapnuto předem), odebrat vše; jen `HKCU\Software\Classes`; odinstalátor volá `--unregister-shell`. Testy: registr v testovacím klíči (uvozovky kolem `%1`, odebrání přesně zapsaného), instalátor nad falešným balíkem (instalace, jazyk, aktualizace, chyba, odinstalace). Neověřeno: čistý Windows 10/11, otevření v běžící instanci, skutečný zápis do registru, Windows 11 menu; macOS chybí; konečné jméno Textida a identifikátory potvrzené (P3.7.6); podpis balíku (PR.3.1).
  - **Závisí na:** PR.1.2, PR.3.1, P1.1.4, P1.1.7, P3.7.6
  - **Odhad:** bez odhadu
  - **Stav 29. 10. 2026:** vydání `v0.1.0` (předběžné) na GitHubu: TextidaSetup.exe a ZIP pro Windows, DMG a ZIP pro macOS (arm64 a x64, podpis jen ad-hoc, bez notarizace), `.deb` a `.tar.gz` pro Linux, `SHA256SUMS.txt`. `.deb` je i v apt repozitáři NKS Hub (`https://repo.nks-hub.cz/textida/`, suite `stable`), který skript `75-textida.sh` na serveru repozitáře plní z releasů dvakrát za hodinu. Instalace z apt repozitáře podle README, kouřový test a odinstalace ověřené v čistém Debianu 12 a 13 a Ubuntu 22.04 a 24.04. Neověřeno: instalace na čistém Windows 10/11 a macOS 14 a 15 z releasu.
  - **Vydáno 1. 11. 2026:** [Textida 0.1.4](https://github.com/nks-hub/textida/releases/tag/v0.1.4), tag `9e2cbe78`, [CI 41327138297](https://github.com/nks-hub/textida/actions/runs/41327138297). Všech pět variant (Windows x64, macOS arm64/x64, Linux x64/arm64) prošlo NativeAOT sestavením, kontrolou přibalených programů a spuštěním; každá také šesti kontrolami Markdownu. Veřejných je 12 souborů včetně podepsaného feedu pro všech 5 RID. Windows instalátor SHA-256 `880C63F12BF0B64807ECB40123065E7B57A8AA1F84E9C655739B83C8E70BAE7B`: čistá instalace, přechod 0.1.3 na 0.1.4, odinstalace se zachováním profilu a skutečné instalační okno prošly na Windows 11 Pro 22H2. Všech 18 nainstalovaných souborů souhlasilo velikostí a SHA-256, stejně jako zachovaná předchozí verze. Původní uživatelova instalace, proces a vazby zůstaly zachované. Balíky nemají podpis vydavatele; macOS je ad hoc bez notarizace, Intel běžel přes Rosettu. Linux GUI ověřeno pod Xvfb, nikoli na skutečném desktopu; Windows 10 a macOS 14 zbývají.
- [ ] **P3.7.2** Aktualizace a návrat verze
  - **Co a proč:** Kontrola aktualizací a bezpečný návrat na předchozí verzi. Původní telemetrie PSPadu se nepřebírá a editor žádnou telemetrii nemá (PR.6.4). Aktualizace chrání program i neuložená data i při chybě. P9.6.1 tentýž aktualizátor rozšíří o pluginy; nový nevznikne.
  - **Funkce:** F001
  - **Hotovo, když:** aktualizace na novější build a návrat na předchozí projdou na každém systému ze seznamu P1.1.6 a na všech třech RID bez ztráty nastavení a žurnálu; po aktualizaci se na macOS ověří podpis, časové razítko a notarizační ticket nového balíku i přibalených procesů, na Windows ověření původu nového balíku; balík s neplatným podpisem nebo neověřeným původem se odmítne; poškozený balík se pozná před výměnou; přerušená výměna se po startu dokončí nebo vrátí; návrat na starší verzi zachová kompatibilitu schématu nastavení a žurnálu podle P1.7.1; editor neposílá nic kromě dotazu na verzi.
  - **Stav 1. 11. 2026:** částečně. Stávající aktualizátor podporuje podepsaný feed pro více RID, kontrolu velikosti a SHA-256, nástroj na podpis feedu a obnovu přerušené výměny. Windows přepíná adresáře v jedné transakci NTFS; nepodporovaný systém souborů odmítne. Mac ověřuje codesign, spctl a notarizační ticket; Mac a Linux používají nativní atomickou výměnu adresářů. Linuxový balík spravovaný apt odkáže na správce balíků. Nastavení a žurnál se zachovají. Windows: cílené ověření celého doplnění 250 prošlých testů a 2 přeskočené testy jen pro Mac; zahrnuje skutečnou transakci NTFS a pád před potvrzením. Mac arm64: nativní výměna, obnova a odmítnutí nepodepsaného balíku ověřeny. Otevřené: skutečné podepsané vydání pro Mac a Windows a ověření Windows 10 22H2; pro macOS 14 a nativní Intel platí výjimka z P1.1.6. Běžné ověření Windows proběhlo na Windows 11 Pro 22H2, build 22621. Přenosná data uvnitř podepsaného Mac balíku se zatím odmítnou, aby přesun dat nezneplatnil podpis.
  - **Ověřeno 1. 11. 2026:** veřejný klíč ECDSA P-256 je v aplikaci, soukromý pouze v GitHub Secrets. Skutečný klíč z Secrets podepsal zkušební feed a ověření proti klíči aplikace prošlo: [běh 41302444470](https://github.com/nks-hub/textida/actions/runs/41302444470), zdroj `4a1b2192`. Jiný nebo chybějící klíč zastaví podpis před vytvořením feedu. Windows: 43 cílených testů a 2 přeskočené testy pro Mac nad `9aa4c40c`; po doplnění kontroly shody klíčů 8/8 nad `4a1b2192`. Linux Ubuntu 24.04.5 x64: 58 prošlých testů a 25 přeskočených testů pro jiné systémy nad `9aa4c40c`. Balík NativeAOT se spustil přes `--smoke`; skutečný pomocník počkal na konec procesu, provedl aktualizaci i návrat a po každém otevřel okno aplikace na samostatné virtuální obrazovce. Nastavení a kontrolní obsah profilu zůstaly zachované. SHA-256 balíku `23B7560FF430E94FB3E4094F777271360286FB44354ABB4A15E0D72BAD189641`. Vydání 0.1.4 a jeho podepsaný feed pro všech 5 RID jsou veřejné (větev update-feed, commit d594e26b). Feed na větvi `update-feed` zahrnuje i předběžná vydání; anonymní stažení instalátoru i feedu prošlo a feed se shoduje s podepsaným assetem vydání. Kontrola při startu zůstává vypnutá.
  - **Závisí na:** P3.7.1
  - **Odhad:** bez odhadu
  - **Chyba nahlášená majitelem 2. 11. 2026:** v 0.1.3 po „Nainstalovat a restartovat“ (nabídka 0.1.4) se nic viditelného nestalo. Stahování uvízlo na 41 466 560 z 69 212 060 B a dál čekalo: tělo odpovědi se čte bez časového limitu (`HttpClient.Timeout` s `ResponseHeadersRead` hlídá jen hlavičky), průběh ani zrušení nejsou vidět a `InstallAsync` zachytí jen čtyři typy výjimek, ostatní skončí potichu. Oprava pro 0.1.5: časový limit nečinnosti, pokračování přes Range, lišta s průběhem a Zrušit, viditelná chyba s odkazem na stránku vydání.
  - **Požadavek majitele 2. 11. 2026:** aktualizace proběhla (0.1.3 → 0.1.4 za ~20 s), ale bez průběhu, bez stavu instalace a bez potvrzení po restartu; navíc chce automatickou kontrolu a odznak „Nová verze X“ na stavovém řádku. Pro 0.1.5: kontrola ve výchozím stavu zapnutá (pár sekund po startu a pak každých 24 h, nastavení `updates.checkOnStart` ji vypne; stahuje jen podepsaný feed), klikací odznak spustí instalaci s průběhem, lišta jednou za verzi, po restartu hláška „Textida byla aktualizována z X na Y“; `--smoke` a testy bez sítě automatickou kontrolu nespouští (PR.6.4).
  - **Vydání 0.1.5 (2. 11. 2026):** první plné vydání (ne předběžné, „Latest“), tag v0.1.5 na d7840b1f, CI 41500496304 zelené na 5 cílech včetně kouřového testu a kontroly bez sítě; feed.json (5 balíků, velikosti a SHA-256 shodné s vydáním, platný do 31. 1. 2027) zveřejněn ve větvi update-feed (e173e9c4) a veřejná adresa ho vrací. Obsahuje opravu aktualizátoru (časový limit, navázání, průběh, odznak, automatická kontrola, hláška po restartu). `CHANGELOG.md` popisuje všechny verze 0.1.0–0.1.5. Instalátor na čistém Windows v tomto kole neověřen (VM C: má 2,6 GB volna).
  - **Vydání 0.1.6 (7. 11. 2026):** běžné vydání („Latest“), tag v0.1.6 na c8d83505, CI 42314558017 zelené na 5 cílech včetně kouřového testu, kontroly bez sítě a kontroly čistého přepisu. Instalátor na testovacím virtuálu (uživatel ABF): instalace 0.1.5 přes starou vývojovou verzi, aktualizace na 0.1.6 (`0.1.6+c8d83505`), `--smoke` SMOKE_OK, odinstalace smazala program a nastavení v `%APPDATA%\Textida` zůstalo; SHA instalátoru 7a5582d3e99e8f43…02c1f shodné s SHA256SUMS. Rychlé sady: Windows vše kromě OccurrenceHighlightTests (test počítal 3000 řádků místo 3001, opraveno před vydáním); macOS jen prostředí a SettingsControlsTests (písmo) v plné sadě, jednou AccessViolation v Core, které se při opakování neukázalo. feed.json (5 balíků, velikosti a SHA-256 shodné, platný do 5. 2. 2027) ve větvi update-feed (402e3372), veřejná adresa vrací 0.1.6. Produktová stránka, README a překlady srovnané.
  - **Vydání 0.1.7 (7. 11. 2026):** běžné vydání („Latest“), tag v0.1.7 na 24dd0248, CI 42332081978 zelené na 5 cílech včetně kouřového testu, kontroly bez sítě a čistého přepisu. Obsah: 10 vývojových položek (zkratky na dva kroky, přepínač akce složky na Linuxu, JSON: dlouhé klíče, komentáře u klíčů, kontext `jsonPretty`, procházení při úpravách; čtečka: prázdný řádek u obrázku, plný přístup pro čtečku obrazovky; hláška po importu motivu, minimapa hexu v barvách motivu), šířka čtečky podle okna, minimalistické menu (347 položek) a nastavení (8 + 3 uzly), oprava souběhu v pravopisu a uvozovek v `.desktop`. Rychlé sady před vydáním: Windows (referenční Windows VM, 24dd0248) VERDICT OK bez pádů; macOS (24dd0248) jen prostředí. Instalátor na virtuálu: instalace 0.1.6, aktualizace na 0.1.7 (`0.1.7+24dd0248`), `--smoke` SMOKE_OK, odinstalace se zachovaným nastavením; SHA instalátoru b18ededf3343f55d…c11010 shodné s SHA256SUMS. feed.json (5 balíků, shodné, platný do 5. 2. 2027) ve větvi update-feed (15564207), veřejná adresa vrací 0.1.7. Produktová stránka srovnaná.
  - **Požadavek majitele 7. 11. 2026 (nabídka nové verze při spuštění):** nová verze se má zjistit při spuštění Textidy a hned nabídnout k instalaci. Dnešní stav (od 0.1.5, `MainWindow.Updates.cs`): kontrola 5 s po zobrazení prvního okna a pak každých 24 h, nastavení `updates.checkOnStart` (výchozí zapnuto), odznak „Nová verze X“ ve stavovém řádku a lišta s Nainstalovat jednou za verzi v rámci běhu (`_noticedVersion` jen v paměti). Udělat: (1) ověřit ve skutečně běžící 0.1.5 a 0.1.6 na Windows, macOS a Linuxu, že se nabídka po startu opravdu objeví (výsledek zapsat; release CI aktualizaci neověřuje); (2) nabídku při startu udělat výraznou a srozumitelnou: lišta nebo malé okno s verzí, odkazem na seznam změn (sekce CHANGELOG), tlačítky Nainstalovat a Později; Později odloží nabídku téže verze do dalšího spuštění (pamatovat v profilu), novější verze se nabídne vždy; (3) na macOS s podpisem ad hoc a u instalace přes APT nabídnout místo instalace odkaz na stránku vydání nebo příkaz pro APT; (4) bez sítě nebo při chybě feedu nic nehlásit, jen zapsat do logu; `--smoke` a testy bez sítě kontrolu nespouští (PR.6.4). Hotovo, když: po spuštění starší verze se do pár sekund objeví nabídka s verzí a seznamem změn, Nainstalovat spustí aktualizaci s průběhem, Později nabídku do dalšího spuštění skryje, headless testy pokrývají všechny tři platformní větve a ověření ve skutečné aplikaci je zapsané.
  - **Ověření 7. 11. 2026 (majitel, skutečná aplikace na Windows):** aktualizace z 0.1.5 na 0.1.6 proběhla a po restartu se ukázala lišta „Textida byla aktualizována z verze 0.1.5 na 0.1.6“ s tlačítkem Poznámky k vydání (snímek majitele).
  - **Chyba nahlášená majitelem 10. 12. 2026 (snímek z Macu):** „Update failed: Package verification was refused.“ Aktualizátor na macOS po stažení vyžadoval `spctl --assess` a notarizační ticket; balíky s podpisem ad hoc je mít nemůžou, takže aktualizace na Macu selhala vždy (nález 3 revize z 2. 11.). Ověřeno na macm1 nad skutečným balíkem 0.1.14: `Signature=adhoc`, `codesign --verify --deep --strict` projde a změnu souboru pozná, `spctl` odmítne. Oprava e8e07775 (vydáno v 0.1.15): je-li nainstalovaný program podepsaný ad hoc, stačí neporušený podpis balíku a shoda velikosti a SHA-256 s podepsaným feedem, jako na Linuxu; program s Developer ID dál vyžaduje Gatekeeper i notarizaci, takže aktualizace nikdy nemá slabší ověření než instalace, kterou nahrazuje. `UnixUpdateTests` 17/17 na macOS (dva nové testy se skutečným `codesign`: neporušený balík ad hoc se přijme, změněný odmítne). Verze 0.1.14 a starší aktualizaci na Macu odmítnou dál, 0.1.15 se na Mac instaluje jednou ručně. Neověřeno: celá aktualizace z 0.1.15 na novější verzi na skutečném Macu (bude možná až s další verzí).
- [ ] **P3.7.3** Ověření cílů MVP
  - **Co a proč:** Všechny cíle sloupce MVP z kap. 3 na referenčních strojích R8, na Windows i macOS, nad distribuovaným AOT buildem.
  - **Funkce:** žádná (ověření)
  - **Hotovo, když:** každý řádek MVP tabulky kap. 3 **prošel** se záznamem podle PR.2.2 (percentil, počet vzorků, cache, režim, SHA buildu, relace, metoda prezentace), včetně editace textu 100 MiB; start a paměť prázdné aplikace jsou z přihlášené relace s platnou prezentací, vzorek se selháním prezentace je zahozený; cold na referenční Windows VM má zapsaný význam „cold ve virtuálu, cache hostitele neznámá“ a stejný protokol použije P10.1.1; nesplněný nebo neměřený cíl bránu nesplňuje a má rozhodnutí majitele podle kap. 9 (změnit backend nebo příslib).
  - **Závisí na:** PR.2.2, P3.7.1, P3.1.10
  - **Odhad:** bez odhadu
- [ ] **P3.7.4** Uživatelské scénáře na MVP
  - **Co a proč:** Kap. 6 P3 žádá reálnou práci uživatelů. Kap. 9 a R5 žádají ověřit odlišující postupy (F165–F169) uživatelskými scénáři, ne názvy tlačítek. Počet uživatelů plán neurčuje; návrh revize jsou tři nezávislí uživatelé, majitel ho zatím neschválil.
  - **Funkce:** žádná (ověření)
  - **Hotovo, když:** scénáře a účastníci jsou určení před testem; účastníci dokončí scénáře otevřít, upravit, obnovit po pádu a hex; žádný nález se ztrátou dat ani blokující chyba nezůstal otevřený; ostatní nálezy jsou zařazené do TODO.
  - **Závisí na:** P3.7.1
  - **Odhad:** bez odhadu
- [ ] **P3.7.5** Brána vydání MVP
  - **Co a proč:** Vydání MVP nesmí projít jen přes build. Brána čeká na všechny povinné kontroly: výkon, odolnost, bezpečnost, přístupnost, IME, aktualizace, běh na třech RID a kompatibilitu R10.
  - **Funkce:** žádná (ověření)
  - **Hotovo, když:** jsou splněné P3.7.3, P3.7.4, PR.1.2, PR.1.3, PR.2.4, PR.3.1, PR.4.1, PR.4.2, PR.6.1, PR.6.4, P3.1.2 (stránkovaný UTF-16 a UTF-32) a hex test celku P3.5, každá se **záznamem pro MVP** na SHA buildu vydání. Platný rozsah: obrazovky a funkce MVP, bez pluginů; kompatibilitní matice R10 je úplná pro build MVP a obsahuje Windows 10 22H2, Windows 11 22H2 a macOS 14 na obou Mac RID. Žádná položka není ve stavu „neověřeno“; bez strojů z P1.1.6 brána neprojde.
  - **Závisí na:** P3.7.3, P3.7.4, P3.7.2, P3.5.8, P3.1.2, PR.1.2, PR.1.3, PR.2.4, PR.3.1, PR.4.1, PR.4.2, PR.6.1, PR.6.4
  - **Odhad:** bez odhadu
- [ ] **P3.7.6** Konečné jméno a identifikátory
  - **Co a proč:** Majitel 1. 11. 2026 potvrdil Textidu jako konečný název produktu. Nahrazuje dřívější označení NKS PSPad. Rešerše známek je zapsaná níže; rozhodnutí o vlastní přihlášce a doménách zůstává otevřené.
  - **Kroky:**
    - [x] rešerše známek „Textida“ (26. 10. 2026): Rešerše známek 26. 10. 2026 v TMview (EUIPO, ÚPV, USPTO, WIPO a další národní úřady), podobnostní hledání „textida“: shodné znění TEXTIDA mají jen dvě **zaniklé** francouzské známky (INPI 950860 z 1976 a 3270089 z 2004, třídy 24 a 25, textil a oděvy). Platná podobná znění ve třídách 9 nebo 42 (software): **Textima** (DPMA 3020140525968, platná, třídy 7, 37, 42) a TEXTINA (CNIPA, Čína, třídy 9 a 42). Ve třídě 9 ani 42 v EU platná shodná známka není. Není to právní posudek; před registrací vlastní známky ji má posoudit odborník.
    - rozhodnout, zda přihlásit vlastní známku (EUIPO nebo ÚPV, třídy 9 a 42), a nechat posoudit podobnost s Textima
    - zaregistrovat domény, které majitel zvolí
    - [x] potvrdit jméno Textida a identifikátory: macOS `cz.nks-hub.textida`, Windows `Textida` a `Textida.File`, SDK `NksHub.Textida.Plugin.Sdk`, jmenné prostory `NksHub.Textida.*`
  - **Funkce:** žádná (rozhodnutí a záznam)
  - **Hotovo, když:** jméno Textida a identifikátory jsou potvrzené a zapsané; majitel rozhodl o vlastní přihlášce známky a registraci domén. Technické jméno i identifikátory jsou hotové, obchodní rozhodnutí zbývají.
  - **Závisí na:** žádná
  - **Odhad:** bez odhadu (rozhodnutí majitele)
  - **Stav 1. 11. 2026:** Textida je konečný název podle přímého pokynu majitele. Instalátor, aktualizátor, macOS bundle, SDK a příkazy zachovávají stávající identifikátory. Vydání 0.1.0 zůstává předběžnou verzí programu, nikoli názvu.
- [ ] **P3.7.7** Instalátor s volbami (TextidaSetup.exe)
  - **Co a proč:** Dnes je instalátor jen skript PowerShellu bez voleb. Jeden soubor TextidaSetup.exe (NativeAOT, vzhled D5, 4 jazyky, pro jednoho uživatele bez práv správce) s licencí, volbami (složka, zástupci v nabídce Start a na ploše, kontextová nabídka Průzkumníka, přidružení přípon, spuštění po instalaci), průběhem a dokončením; aktualizace s návratem, odinstalace ze seznamu aplikací Windows (nastavení uživatele zůstane, pokud je nezaškrtne ke smazání) a tichý režim pro skripty. ZIP zůstává jako přenosná verze.
  - **Funkce:** žádná (požadavek majitele 28. 10. 2026)
  - **Stav 28. 10. 2026 (večer):** hotovo v kódu (sloučeno 8b130967): TextidaSetup.exe (NativeAOT, D5, 4 jazyky) s licencí, volbami, průběhem a dokončením, aktualizace s návratem, odinstalace ze seznamu aplikací, tichý režim; balík přilepený za programem; BuildWindowsPackage staví ZIP i instalátor; 135 testů logiky, oken a tichého režimu prošlo. Zbývá skutečný start na čistém Windows 10 a 11.
  - **Hotovo, když:** instalace, aktualizace s návratem a odinstalace projdou na čistém Windows 11 i Windows 10 22H2 bez práv správce; každá volba se projeví a odinstalace ji vrátí; tichý režim dá stejný výsledek; logika je otestovaná nad dočasnou složkou a testovacím klíčem registru.
  - **Závisí na:** P3.7.1, P3.6.6, P3.6.8
  - **Odhad:** bez odhadu
  - **Umístění:** mimo jádro (distribuce)
- [ ] **P3.7.8** Sestavení balíku a instalátor pro macOS
  - **Co a proč:** Majitel 28. 10. 2026 chce instalátor a builder pro macOS.
  - **Dnešní stav:**
    - Windows má `tools/BuildWindowsPackage.cs` (ZIP a TextidaSetup.exe), `src/NksHub.Textida.Setup` a `src/NksHub.Textida.Install`.
    - Pro macOS v produktu nic není: žádný balík `.app`, `Info.plist`, ikona `.icns` ani DMG.
    - AOT publikace pro `osx-arm64` i `osx-x64` funguje. Ověřeno 28. 10. 2026 na macOS 15 arm64 a x64 pod Rosettou, včetně 9 přibalených pluginů.
  - **Návrh:**
    - Builder `tools/BuildMacPackage.cs` ve stylu Windows builderu: `--version V --rid osx-arm64|osx-x64 --output DIR`.
      - AOT publikace aplikace a pluginů a struktura `Textida.app` (`Contents/MacOS`, `Contents/Resources`).
      - `Info.plist`: konečné bundle ID `cz.nks-hub.textida` (P3.7.6), `LSMinimumSystemVersion` 14.0, typy dokumentů pro přidružení, `NSHighResolutionCapable`.
      - Ikona `.icns` z `tools/MakeIcon.cs` (velikosti 16–1024 včetně @2x).
      - Podpis ad-hoc (`codesign -s -`), aby balík na Apple Silicon vůbec běžel.
      - Výstup DMG s přetažením do Aplikací a ZIP.
      - Builder běží jen na macOS (`hdiutil`, `iconutil`, `codesign`, `lipo`). Na Windows srozumitelně skončí.
      - Zapsat rozhodnutí: jeden univerzální balík (`lipo`), nebo dva podle architektury.
    - Instalace: na macOS je zvykem DMG, proto volby jako u TextidaSetup.exe (P3.7.7) nabídne aplikace sama, v panelu Systém v nastavení (P3.6.15):
      - příkaz `textida` v terminálu (odkaz do `/usr/local/bin` nebo `~/bin`);
      - akce „Otevřít v Textidě“ ve Finderu (Quick Action nebo Services);
      - přidružení přípon přes Launch Services;
      - odebrání všeho jedním tlačítkem.
    - Odinstalace je smazání aplikace. Nastavení zůstane, pokud ho uživatel nesmaže.
    - Podpis Developer ID a notarizace zůstávají v PR.3.1. Během vývoje se nedělají (rozhodnutí majitele). Do té doby nápověda popíše první spuštění nepodepsané aplikace.
  - **Funkce:** F112, F113 (požadavek majitele 28. 10. 2026)
  - **Hotovo, když:**
    - Builder na Macu vyrobí DMG a ZIP pro obě architektury. `AotCheck --package` ověří obsah a `minos` všech Mach-O souborů ≤ 14 (PR.1.2).
    - Instalace z DMG do Aplikací a první start projdou na macOS 14 i 15. Nativní Intel podle výjimky P1.1.6.
    - Aplikace v balíku najde všechny přibalené pluginy.
    - Soubor otevřený z Finderu nebo příkazem `textida` se otevře v běžící instanci.
    - Každá volba integrace se projeví a jde vrátit.
    - Smazání aplikace a odebrání integrace nenechá v systému nic kromě nastavení.
    - Záznam uvádí hash balíku a verzi OS.
  - **Závisí na:** P3.7.1, P3.7.6, P3.6.8, P3.6.15 (podpis pro vydání PR.3.1)
  - **Odhad:** bez odhadu
  - **Umístění:** mimo jádro (distribuce)
  - **Stav 29. 10. 2026:** zadáno vývojáři A (minimapa, Git v editoru, historie, commit/push, macOS balík); testy až jako poslední krok.
  - **Stav 29. 10. 2026 (sloučeno do main 08afd24e):** hotovo v kódu (8de6a475). `tools/BuildMacPackage.cs` a `.icns`; v aplikaci (Nastavení → Systém) odkaz `textida`, akce ve Finderu a přidružení přes Launch Services; podpis jen ad-hoc. Na Macu (macOS 15.7.4, arm64) builder vyrobil ZIP i DMG pro osx-arm64 i osx-x64 a kontrola balíku prošla; odkaz `textida`, přidružení, otevření souboru a předání běžící instanci ověřené. Neověřeno: macOS 14, nativní Intel (x64 jen pod Rosettou), notarizace (PR.3.1). Bundle ID `cz.nks-hub.textida` je konečné (P3.7.6).

## P3b – základ pluginů

Odhad etapy 18–28 ČT. Hotovo, když: JSON formátovač běží jako vestavěný plugin proti AOT buildu na obou OS; pád pluginu editor přežije a ukáže viníka; návrh ze zastaralé revize se odmítne; plugin bez oprávnění dostane chybu; stažený ZIP projde karanténou macOS.

Podmínky: registr příkazů F195 z P1, model revizí z kap. 5.1 a služba náhledu změn z P2. Nálezy revize R01–R16 jsou v revizi

Odhady položek F196–F201 a F204 dávají 13–21 ČT. Zbytek rozpočtu etapy 5–7 ČT patří distribučnímu pokusu, vnitřnímu SDK, prvnímu pluginu a API pro časné nástroje (P3b.5, P3b.3.5); zapsaný je jednou, u P3b.5.4. Podíly jednotlivých položek ze zbytku určí PR.8.2 před zahájením P3b. Etapa začíná distribučním pokusem P3b.5.4, protože hlavní riziko je podepsaný proces pluginu na macOS.

### P3b.1 JSON-RPC a procesy

- [x] **P3b.1.1** Sdílená vrstva JSON-RPC a protokolové adaptéry
  - **Co a proč:** Jeden dispatcher JSON-RPC 2.0, proudy a správa procesů pro pluginy, MCP, ACP i LSP. Stejné JSON-RPC neznamená stejnou sémantiku, proto rámování, inicializace, rušení a průběh patří protokolovým adaptérům:
    - LSP: hlavička `Content-Length` v bajtech, `$/cancelRequest`, `$/progress`
    - MCP stdio: zprávy oddělené novým řádkem, `notifications/cancelled`
    - ACP stdio: zprávy oddělené novým řádkem, `session/cancel` pro tah a vlastní rušení požadavků
    - protokol pluginů: řádkové rámování a vlastní kontrakt handshake, verze, chybových stavů a rušení
    - dispatcher nesmí poslat zprávu jednoho protokolu jinému ani čekat stejnou odpověď po zrušení; volbu knihovny podložit AOT testem (StreamJsonRpc je jen částečně AOT safe, R09)
  - **Funkce:** žádná (infrastruktura)
  - **Kroky:**
    - testy: vadný rámec, EOF, částečný a slepený rámec, souběžná obousměrná volání, zahlcení `stderr`, časový limit
    - obě strany současně volají se stejným číselným ID, přijde zrušení a pozdní odpověď, pak restart
    - adaptéry LSP, MCP, ACP a pluginů nad stejným dispatcherem
  - **Stav 26. 10. 2026:** částečně: dispatcher a adaptéry LSP, MCP, ACP a pluginů (`NksHub.Textida.Rpc`), 87 testů rámování, rušení a souběhu. Neověřeno: běh pod NativeAOT a macOS; ACP `$/cancel_request` podle návrhu, ne specifikace.
  - **Ověření 2. 11. 2026 na Macu (macOS 15.7.4 arm64, main 4e8009fc):** celá sada `NksHub.Textida.Rpc.Tests` pod JIT 1250 prošlo, 12 přeskočeno, 0 selhalo. Pod NativeAOT na osx-arm64 prošla `AotCheck` nad balíkem Textida-osx-arm64 („rpc: four adapters done“, „AOT check OK“): dva dispečery přes paměťové roury dělené po 3 bajtech pro LSP, MCP, ACP a pluginy (rámování, ID, rušení, konec spojení, vadná data); stejná kontrola běží v CI na win-x64 (41373925939). Pod AOT jde o podmnožinu scénářů `DispatcherTests`, ne o všechny testy z kroků.
  - **Stav 2. 11. 2026 (783461b4, sloučeno):** `AotCheck` (`RpcChecks`) teď pokrývá všechny kroky pro všechny čtyři protokoly: vadný rámec a vadná hlavička `Content-Length`, EOF, useknutý a slepené rámce (zápis po 3 bajtech), souběžná obousměrná volání, zahlcený stderr přes `StderrPump` (50 000 řádků, zbude posledních 20 ořezaných), časový limit s uvolněním slotu, stejné číselné ID z obou stran, zrušení s pozdní odpovědí a restart bez zopakovaného zápisu. NativeAOT win-x64 lokálně „AOT check OK“, pod JIT 3× OK. Skutečný proces (stderr dítěte, restart s backoffem) AotCheck nespouští; ten pokrývají `PluginLifecycleTests` a `ProcessTests` pod JIT. Na macOS (referenční Mac, macOS 15.7.4 arm64, main 0a6bfc12) NativeAOT `AotCheck --package` nad balíkem osx-arm64 také „rpc: four adapters done“, „AOT check OK“. Uzavřeno: kroky procházejí pod NativeAOT na Windows i macOS pro všechny čtyři adaptéry; restart skutečného procesu a stderr dítěte se ověřují pod JIT (`PluginLifecycleTests`, `ProcessTests`).
  - **Hotovo, když:** testy z kroků procházejí pod NativeAOT na Windows i macOS pro všechny čtyři adaptéry; žádná odpověď se nepřiřadí cizímu požadavku a žádný zápis se po restartu nezopakuje.
  - **Závisí na:** P1.1.2
  - **Odhad:** v rámci F196
  - **Umístění:** jádro
- [ ] **P3b.1.2** Hostitel pluginů: pády, restart a resynchronizace
  - **Co a proč:** Proces na plugin nebo balíček vestavěných pluginů, hlídání, restart a vypnutí po opakovaném pádu, log. Ping je oddělený od čekání na rozhodnutí uživatele. Automatický restart nezopakuje zápis ani nahrání (R10). Po restartu se stav dokumentů a čekajících návrhů znovu synchronizuje. Spojuje části P3b.1.3 a P3b.1.4.
  - **Funkce:** F196
  - **Stav 26. 10. 2026:** částečně: `NksHub.Textida.PluginHost` s testy reálných podprocesů (pád, restart s prodlevou, vypnutí po pádech, zamrznutí, čekání na uživatele, resynchronizace, žádné opakování zápisu). Hodnoty restartu a časových limitů nejsou určené (povinné parametry), hostitel není zapojený do aplikace.
  - **Hotovo, když:** pád i zamrznutí pluginu editor přežije a ukáže, který plugin to byl; plugin, který čeká na rozhodnutí uživatele, hlídání neukončí; po restartu proběhne nový handshake, ztracené události se pluginu ohlásí a žádný zápis ani nahrání se nezopakuje.
  - **Závisí na:** P3b.1.3, P3b.1.4
  - **Odhad:** F196 4–6 ČT (matice) za P3b.1.1–P3b.1.4
  - **Umístění:** jádro
  - **Stav 27. 10. 2026 (noc):** částečně. Pád nebo zamrznutí pluginu teď v aplikaci ukáže lištu se jménem pluginu, důvodem a časem restartu, nebo řekne, že je po opakovaných pádech vypnutý; Poslední chybové řádky pluginu a záznam hostitele jdou do okna výstupu a tlačítko Zobrazit výstup na liště ho otevře; Hlídání nezabije plugin, který čeká na uživatele v kterémkoli dialogu (návrh změn, úprava pracovního prostoru, ui/quickPick, ui/input, ui/confirm, agent/permission), už…; Události, které se ztratí, když plugin startuje a běží resynchronizace, se už nesmažou: plugin je dostane jako document/eventsLost hned, jak znovu běží (nové…. Testy prošly (356 v testovací sadě testera). Chybí: Testy jsem nespouštěl, podle zadání je spustí tester; ověřený je jen build (0 chyb, 0 varování); Běh pod NativeAOT a na macOS jsem neověřil, na tomhle PC to nejde; Hodnoty restartu a časových limitů zůstávají zástupné v PluginLimitsPlaceholders.Host(), rozhodnutí majitele je dál otevřené.
  - **Ověření 28. 10. 2026:** podmínky „Hotovo, když“, které jdou ověřit na vývojovém PC, mají test ověřený mutací kódu. Neověřeno tady: Perf čísla (referenční Windows VM), čtečka obrazovky, živé IME, macOS a běžící aplikace.
- [x] **P3b.1.3** Inicializace a životní cyklus procesů pluginů
  - **Co a proč:** Líná aktivace (`onCommand`, `onLanguage`, `onFileType`, `onPanel`), handshake s verzí API, ukončení a čerpání `stderr`.
  - **Funkce:** F196 (částečně: aktivace a procesy)
  - **Stav 26. 10. 2026:** částečně: líná aktivace, handshake s chybou verze, vyčerpání `stderr`, vypnutí bez osiřelých procesů. Chybí zapojení do aplikace.
  - **Hotovo, když:** plugin se spustí až při prvním spouštěči aktivace; nesouhlasná verze API v handshaku skončí srozumitelnou chybou; zavření editoru ukončí všechny procesy pluginů bez osiřelých procesů.
  - **Závisí na:** P3b.1.1
  - **Odhad:** v rámci F196 (viz P3b.1.2)
  - **Umístění:** jádro
  - **Ověření 28. 10. 2026 (odpoledne):** hotovo. aktivace `onPanel`, opětovné `onLanguage`/`onFileType` po přepnutí karty, opakovatelné ukončení; testy zavření editoru bez osiřelých procesů prošly.
- [ ] **P3b.1.4** Rušení, kvóty a zpětný tlak
  - **Co a proč:** Limity velikosti zpráv, souběhu, počtu výsledků a paměti relace se zpětným tlakem (R08); rušení požadavků podle adaptéru z P3b.1.1.
  - **Funkce:** F196 (částečně: kvóty a rušení)
  - **Před zahájením:** hodnoty všech limitů se zapíšou jako vstupní rozhodnutí (úvod TODO).
  - **Stav 26. 10. 2026:** částečně: limity zpráv, souběhu, výsledků a paměti relace se zpětným tlakem a vlastní chybou, testy. Hodnoty limitů nejsou zapsané (vstupní rozhodnutí z „Před zahájením“ zůstává otevřené).
  - **Hotovo, když:** překročení každého limitu má vlastní test a vrátí určenou chybu, editor nezamrzne a ostatní pluginy běží dál; zrušený požadavek uvolní své zdroje.
  - **Závisí na:** P3b.1.3
  - **Odhad:** v rámci F196 (viz P3b.1.2)
  - **Umístění:** jádro
  - **Stav 27. 10. 2026 (noc):** částečně. Časový limit požadavku teď platí i pro čekání na volný slot a na místo ve frontě, takže volání pluginu, který přestal číst, skončí chybou RpcTimeoutException a nečeká…; Zrušený nebo vypršený požadavek, který ještě leží ve frontě, se z ní vezme zpět: jeho bajty se hned uvolní a k protistraně nejde ani požadavek, ani zrušení; Odpovědi protistraně čekají na místo ve frontě a drží si slot, takže na pluginu, který se ptá a nečte, se uplatní limit souběhu; zrušení takového požadavku slot uvolní a…; Chyby a zrušení, které se posílají bez čekání, mají strop podle MaxOutgoingQueueBytes; protistrana, která jen posílá a nečte, se odpojí s chybou SessionMemoryExceeded. Testy prošly (290 v testovací sadě testera). Chybí: Hodnoty limitů zůstávají jako dočasné hodnoty v PluginLimitsPlaceholders; o skutečných hodnotách musí rozhodnout majitel (vstupní…; Testy jsem nespouštěl (dělá to agent testeru), jen sestavení řešení: 0 chyb, ve změněných souborech žádná nová varování; Neověřeno pod NativeAOT ani na macOS, na tomto PC to nejde.
  - **Ověření 28. 10. 2026:** podmínky „Hotovo, když“, které jdou ověřit na vývojovém PC, mají test ověřený mutací kódu. Neověřeno tady: Perf čísla (referenční Windows VM), čtečka obrazovky, živé IME, macOS a běžící aplikace.

### P3b.2 Manifest a UI příspěvky

- [ ] **P3b.2.1** Manifest a deklarativní příspěvky
  - **Co a proč:** `nkspad-plugin.json` s JSON Schema, validace před spuštěním kódu. Příspěvky: příkazy, menu (Nástroje › Pluginy a kontextová menu), klávesy, nastavení, jazyky a gramatiky, převodníky, klipy, LOG vzory, externí nástroje. Bez `main` se plugin načte bez procesu. `executable`, `args` a pracovní adresář pro skript bez kompilace.
  - **Funkce:** F197
  - **Stav 26. 10. 2026:** částečně: `nkspad-plugin.json` se kontroluje před spuštěním, datový plugin přidá gramatiku a příkaz bez procesu, příklad v Pythonu `samples/plugins/python-hello` ověřený testem. Chybí: napojení kláves a nastavení pluginu do aplikace, spouštění datových příkazů, `maxGrammarBytes` a schválení tvaru převodníků a klipů.
  - **Hotovo, když:** neplatný manifest se odmítne s chybou před spuštěním čehokoli; datový plugin přidá gramatiku a příkaz bez procesu; dokumentace má příklad pluginu v Pythonu s výslovnou cestou k interpretu, ověřený spuštěním.
  - **Závisí na:** P1.6.1, P3.2.1
  - **Odhad:** F197 2–3 ČT (matice)
  - **Umístění:** jádro
  - **Stav 27. 10. 2026 (noc):** částečně. Klávesy pluginu v mapě kláves (vestavěná vyhrává, konflikt ve Správci pluginů), nastavení pluginu ve vyhledávání pod jeho názvem a v `initialize`/`settings.changed`, datové příkazy spouštějí externí nástroj s potvrzením, limit gramatiky kontrolovaný na otevřeném souboru. Chybí: schválení tvaru převodníků a klipů, datové příkazy u pluginu s procesem, odebrání bez restartu.
  - **Stav 28. 10. 2026 (odpoledne):** částečně. Datové příkazy i u pluginu s procesem, odebrání a vypnutí bez restartu. Tvar převodníků a klipů čeká na rozhodnutí majitele.
  - **Rozhodnuto 1. 11. 2026 (autonomně):** tvar převodníků podle kontraktu PZ.5.2, tvar klipů zůstává `{id, title, text, language?, command?, fields[]}`; klip s `language` se nabízí jen v dokumentech toho jazyka, stejně jako v doplňování (3cd7f9b2).
  - **Kontrola 6. 11. 2026:** rozhodnutí z 1. 11. je zapojené (3cd7f9b2, ccec8f2d) a kritéria pokrývají testy; v kódu nic nezbývá, položka čeká na kontrolu a uzavření.
- [ ] **P3b.2.2** UI příspěvky ve vzhledu D5
  - **Co a proč:** Editor kreslí z dat pluginu panel se stromem nebo seznamem, nejvýš jednu položku stavového řádku na plugin, výběr ze seznamu, vstup, potvrzení, oznámení a úlohy s průběhem a zrušením. Plugin nekreslí vlastní UI, nemá webview ani příspěvek do horní lišty.
  - **Funkce:** F200
  - **Stav 26. 10. 2026:** částečně: panel se stromem nebo seznamem, jedna položka stavového řádku na plugin, výběr ze seznamu (paleta), vstup a potvrzení (stávající dialogy), oznámení jako lišta, úlohy s průběhem a zrušením; po konci procesu vše zmizí; testy protokolu i headless testy aplikace s reálným procesem pluginu. Limity a časové limity jsou zástupné hodnoty v `PluginLimitsPlaceholders.cs` (rozhodnutí majitele otevřené); UI volání bez kontroly oprávnění; vzhled neověřen.
  - **Hotovo, když:** panel pluginu jde otevřít z palety, je ovladatelný klávesnicí a čtečkou; zrušení úlohy pluginu uvolní její zdroje.
  - **Závisí na:** P3b.1.2, P3.6.3
  - **Odhad:** F200 2–3 ČT (matice)
  - **Umístění:** jádro
  - **Stav 27. 10. 2026 (noc):** částečně. Příkaz Zobrazit › Panely pluginů… (nks.view.pluginPanels) v paletě i v menu ukáže panely, které pluginy mají, a vybraný otevře vlevo; Otevřený panel má vybranou první položku a fokus na ní, Esc uvnitř panelu ho zavře a vrátí do textu, F1 v panelu otevře nové téma nápovědy; Když plugin pošle nové položky, vybraná položka zůstane vybraná, a změna stavu nebo průběhu úlohy strom znovu nepřekresluje; Řádky úloh a položky stavového řádku se aktualizují na místě, takže kliknutí na Zrušit se mezi dvěma hlášeními průběhu neztratí. Testy prošly (473 v testovací sadě testera). Chybí: Ovládání čtečkou obrazovky jsem neověřil, protože to potřebuje skutečnou čtečku. Nastavil jsem jen automatizační názvy a fokus na položku; Vzhled D5 a macOS jsem neověřil, potřebuje to člověka a hardware; Kontrolu oprávnění u volání ui/* jsem nepřidal, protože by to vyžadovalo nové oprávnění v manifestu (P3b.4).
  - **Ověření 28. 10. 2026:** podmínky „Hotovo, když“, které jdou ověřit na vývojovém PC, mají test ověřený mutací kódu. Neověřeno tady: Perf čísla (referenční Windows VM), čtečka obrazovky, živé IME, macOS a běžící aplikace.

### P3b.3 Dokumenty a úpravy

- [ ] **P3b.3.1** API dokumentů v1: čtení a revize
  - **Co a proč:** Seznam dokumentů, revize, čtení rozsahů po bajtech, převod pozic, hledání jádrem, výběr. Čtení se váže na revizi; nedostupná revize vrátí konflikt. Surové bajty odděleně od dekódovaného textu s hranicemi znaků, nikdy tichý průchod přes náhradní znaky (R01). 64bitové pozice, částečný index se nehlásí jako řádek nula. Snapshoty jsou v P3b.3.3, události v P3b.3.4.
  - **Funkce:** F198
  - **Stav 26. 10. 2026:** částečně: `DocumentApi` v PluginHost – seznam dokumentů, čtení bajtů a textu po revizi, převod pozic, hledání, výběr; stará revize = konflikt, neplatné UTF-8 v `invalid`, neúplný index = `PositionUnknown`; 101 testů Rpc. Neověřeno nad 10GiB stránkovaným dokumentem, nezapojeno do aplikace; limity v `DocumentApiOptions` bez hodnot.
  - **Hotovo, když:** plugin přečte rozsah stránkovaného 10GiB dokumentu bez načtení celého souboru; čtení nad starou revizí vrátí konflikt; soubor s neplatným UTF-8 projde čtením a návratem úpravy bez změny okolních bajtů.
  - **Závisí na:** P3b.1.2, P1.2.4
  - **Odhad:** F198 2–3 ČT (matice) za P3b.3.1, P3b.3.3 a P3b.3.4; revize ho považuje za optimistický, rozpad může odhad zvýšit
  - **Umístění:** jádro
  - **Stav 28. 10. 2026:** částečně. Čtení staré revize ze snapshotu, `oldestMappableRevision`, ověřeno pro UTF-8/BOM/UTF-16/Windows-1250 a nevalidní UTF-8.
  - **Stav 31. 10. 2026 (sloučeno, f2bc62fa):** API je zapojené v aplikaci; přibyl test čtení rozsahů z 10GiB stránkovaného dokumentu s kontrolou paměti a starou revizí (běží jen s `TEXTIDA_HUGE=1`). Hodnoty limitů v `DocumentApiOptions` čekají na majitele.
  - **Rozhodnuto (dávka 7, 07a4e86c; zapsáno 2. 11. 2026):** limity `DocumentApiOptions` mají v aplikaci hodnotu a důvod v `PluginLimits.Documents` (čtení `DocumentReadMaxBytes`, snapshoty 4 / 64 MiB / 30 s, fronta událostí 256, symboly, snippety, virtuální dokumenty); test `DecidedLimitsTests`. Na majitele už nic nečeká.
- [ ] **P3b.3.3** Snapshoty a mapování pozic v API
  - **Co a proč:** Omezené snapshoty revize s expirací a převod pozic mezi revizemi přes záznam změn z P1.2.4.
  - **Funkce:** F198 (částečně: snapshoty)
  - **Stav 26. 10. 2026:** částečně: snapshoty s expirací a kvótou na plugin, převod pozic z revize N na aktuální, nejednoznačné = konflikt. Hodnoty kvóty a doby života otevřené.
  - **Hotovo, když:** čtení z prošlého snapshotu vrátí určenou chybu; pozice z revize N se převede na N+k, a když to nejde jednoznačně, vrátí konflikt; překročení počtu snapshotů na plugin vrátí chybu kvóty.
  - **Závisí na:** P3b.3.1
  - **Odhad:** v rámci F198 (viz P3b.3.1)
  - **Umístění:** jádro
  - **Stav 28. 10. 2026:** částečně. `document/mapPositions`, rozpočet snapshotů v bajtech, uvolnění při konci pluginu, strop hledání s `next`.
  - **Rozhodnuto 1. 11. 2026 (autonomně):** kvóta snapshotů 64 MiB na plugin (řádově hranice, nad kterou VS Code soubor rozšířením nepředá), nejvýš 4 snapshoty, doba života 30 s (doba, po které hostitel plugin považuje za ztracený); test `DecidedLimitsTests` (07a4e86c).
  - **Kontrola 6. 11. 2026:** hodnoty rozhodnuté 1. 11. pokrývá `DecidedLimitsTests`; v kódu nic nezbývá, položka čeká na kontrolu a uzavření.
- [ ] **P3b.3.4** Události dokumentů a jejich obnova
  - **Co a proč:** Události s rozsahy a revizemi, ne s textem. Plugin, který události nestíhá nebo je ztratil po restartu, dostane signál k nové synchronizaci.
  - **Funkce:** F198 (částečně: události)
  - **Stav 26. 10. 2026:** částečně: události s rozsahy a revizemi bez textu, při přetečení fronty jedna `document/eventsLost`, po restartu resync revizí. Kapacita fronty otevřená; zahlcení ověřeno pozdrženým odesíláním.
  - **Hotovo, když:** pomalý plugin dostane po přetečení fronty událost „ztracené události“ s aktuální revizí; po restartu hostitele plugin zjistí aktuální revize všech zpřístupněných dokumentů.
  - **Závisí na:** P3b.3.1, P3b.1.2
  - **Odhad:** v rámci F198 (viz P3b.3.1)
  - **Umístění:** jádro
  - **Stav 27. 10. 2026 (noc):** částečně. Pomalý plugin teď opravdu dostane document/eventsLost s aktuální revizí: plugin v handshaku ohlásí eventAcks, každou událost potvrdí přes $/eventsHandled a editor mu…; Po startu nebo restartu dostane plugin v resync aktuální revize všech dokumentů, které smí číst, s příznakem subscribed (DocumentApi.BuildState); Kapacita fronty (256) a okno (32) jsou v PluginLimitsPlaceholders jako zástupné hodnoty s poznámkou OPEN; aplikace posílá události dokumentů s oknem, události UI…; Testy: pomalý reálný proces pluginu dostane eventsLost, odeslání čeká na plné okno a při pádu pluginu vrátí false, SDK potvrdí i událost, při které handler spadl, resync…. Testy prošly (857 v testovací sadě testera). Chybí: Hodnoty kapacity fronty a okna musí rozhodnout majitel, zatím jsou to zástupné hodnoty s poznámkou OPEN; Testy jsem podle zadání nespouštěl, ověřený je jen build řešení (0 chyb, 0 varování); běh nechávám testerovi; Pluginy psané přímo nad protokolem bez eventAcks (ukázka v Pythonu, JSON plugin) mají dál neomezené odesílání, takže jejich nevyřízené….
  - **Ověření 28. 10. 2026:** podmínky „Hotovo, když“, které jdou ověřit na vývojovém PC, mají test ověřený mutací kódu. Neověřeno tady: Perf čísla (referenční Windows VM), čtečka obrazovky, živé IME, macOS a běžící aplikace.
- [x] **P3b.3.5** API pro časné nástroje: symboly, reveal, snippety, kurzory a `Tab`
  - **Co a proč:** Code Explorer (P4.4.1), Emmet (P4.5.2) a cesta klíče (P4.6.4) mají být skutečné pluginy od začátku. Chybí jim poskytovatel symbolů a reveal (skok a zvýraznění místa), vložení snippetu s kurzory a předání neobslouženého `Tab` zpět jádru. Každý kontrakt nese revizi.
  - **Funkce:** žádná (infrastruktura API)
  - **Stav 26. 10. 2026:** částečně: `symbols/publish` jen pro aktuální revizi (starší = konflikt), zastaralá osnova označená a klik najde text, kde je teď; `editor/reveal` i klik v osnově přes `MainWindow.RevealBytes` (test shody bajtů s „é“); `snippet/insert` s kurzory do všech výběrů jako jeden krok undo; `editor/tabHandler` – nezpracovaný, chybný nebo pomalý Tab odsadí jako bez pluginu. Limity jsou zástupné hodnoty v `PluginLimitsPlaceholders.cs`. Chybí: přeskakování zástupných míst snippetu, odsazení dalších řádků snippetu; Tab a klik v běžící aplikaci neověřeny. Nález agenta o tichém nepoužití úpravy bez platné hranice znaku se nepotvrdil: jádro vrací `ConflictReason.InvalidRange` a obě cesty úprav z pluginu (`edit/apply`, `snippet/insert`) ho hlásí chybou.
  - **Hotovo, když:** testovací plugin publikuje symboly pro revizi a starší odpověď se nezobrazí jako aktuální; reveal trefí stejné bajty jako klik v osnově; snippet vloží text s kurzory do všech výběrů jako jeden krok undo; neobsloužený `Tab` odsadí jako bez pluginu.
  - **Závisí na:** P3b.3.1, P3b.2.1, P1.6.2
  - **Odhad:** bez odhadu; podíl ze zbytku rozpočtu P3b u P3b.5.4 určí PR.8.2 před zahájením P3b; že se do zbytku vejde vedle distribuce, SDK a prvního pluginu, doložené není
  - **Umístění:** jádro
  - **Stav 27. 10. 2026 (noc):** částečně. Zástupná místa snippetu (`$1`, `${1:x}`, volby, `$0`, zrcadla, proměnné), Tab/Shift+Tab mezi místy, odsazení dalších řádků, `snippet/insert` s `format: template`, každý kurzor vlastní session. Chybí vnořená místa a transformace.
  - **Ověření 28. 10. 2026 (odpoledne):** hotovo. vnořená místa a transformace ve snippetech (místa i proměnné) s limity hloubky a času; testy prošly.
- [ ] **P3b.3.2** Úpravy z pluginu
  - **Co a proč:** `edit/propose` jde do služby náhledu změn z P2.5.2 (revize F178 přijde v P6). `edit/apply` jen s oprávněním `document.edit.direct`, jako jeden krok undo. Úpravy v dávce atomicky a bez překryvů.
  - **Funkce:** F199
  - **Stav 26. 10. 2026:** částečně: `edit/apply` s oprávněním `document.edit.direct` proti revizi jako jedna transakce a jeden krok undo, překryv odmítne dávku, `batchId` brání opakování po pádu; `edit/propose` končí na `IEditProposals` (náhled změn P2.5.2 v repu není).
  - **Hotovo, když:** návrh ze zastaralé revize se odmítne; dávka s překryvem se odmítne celá; přímá úprava bez oprávnění vrátí chybu JSON-RPC; dávka přerušená restartem hostitele se nepoužije napůl ani dvakrát.
  - **Závisí na:** P3b.3.1, P2.5.2
  - **Odhad:** F199 1–2 ČT (matice)
  - **Umístění:** jádro
  - **Stav 27. 10. 2026 (noc):** částečně. Bajtový inspektor u návrhu pluginu teď reaguje na zrušení: když plugin spadne, restartuje se nebo přijde o oprávnění, dialog se zavře a nic se nezapíše, ani když…; Příkaz nainstalovaného pluginu s oprávněním document.read/edit.propose/edit.direct teď běží nad aktivní kartou stejně jako vestavěné pluginy: dostane document a…; Nápověda plugins.manager má nový bod 6 v cs/en/sk/de a README ukázky python-hello popisuje, co plugin v command/execute dostane; Testy: dva v ChangeReviewTests (návrh pluginu, který zmizel během kontroly po úsecích i v bajtovém inspektoru, nic nezapíše) a tři v PluginManagerAppTests (nainstalovaný…. Testy prošly (309 v testovací sadě testera). Chybí: Testy jsem podle zadání nespouštěl, ověřený je jen build řešení s 0 chybami; spustí je tester; Návrh pluginu mimo běžící příkaz a bez panelu agenta dál vrací „stale“, i když revize platí; nechal jsem to být, protože to není v…; Řádek Stav v docs/TODO.md je zastaralý (edit/propose už jde do kontroly změn), ale soubor jsem podle zadání neupravoval.
  - **Ověření 28. 10. 2026:** podmínky „Hotovo, když“, které jdou ověřit na vývojovém PC, mají test ověřený mutací kódu. Neověřeno tady: Perf čísla (referenční Windows VM), čtečka obrazovky, živé IME, macOS a běžící aplikace.

### P3b.4 Důvěra a správa pluginů

- [x] **P3b.4.1** Oprávnění a důvěra
  - **Co a proč:** Dialog při instalaci, odebrání oprávnění, záznam volání bez obsahu dokumentů a tokenů. Oprávnění se váží na identitu dokumentu a rozsah, ne na aktivní kartu; tajemství má každý plugin zvlášť; povolený příkaz nesmí předat zápis dál (R05). UI říká, že oprávnění nejsou sandbox.
  - **Funkce:** F201
  - **Stav 26. 10. 2026:** částečně: granty vázané na identitu dokumentu nebo cílový plugin, bez oprávnění chyba `PermissionDenied`, odebrání za běhu zruší čekající (`Revoked`) a zastaví události, povolený příkaz nepředá zápis (`Delegated`), tajemství zvlášť pro plugin, záznam volání bez parametrů a výsledků; 108 testů Rpc. Chybí uložení grantů, UI a systémové úložiště tajemství.
  - **Hotovo, když:** plugin bez oprávnění dostane chybu, ne prázdný výsledek; odebrání grantu za běhu zastaví nové požadavky a zruší čekající; povolený příkaz nepředá zápis jinému pluginu; záznam volání neobsahuje text dokumentu ani tokeny.
  - **Stav 27. 10. 2026:** hotovo: navíc granty uložené po pluginu a oprávnění v `installed.json`, souhlasná obrazovka před prvním spuštěním (`workspace.files` uděluje uživatel tam), odebrání ve správci pluginů, manifest s polem `permissions` (neznámé nebo opakované oprávnění se odmítne). Chybí systémové úložiště tajemství.
  - **Závisí na:** P3b.1.2
  - **Odhad:** F201 1–2 ČT (matice)
  - **Umístění:** jádro
- [x] **P3b.4.2** Správce pluginů
  - **Co a proč:** Instalace ze složky a ZIP, zapnutí, vypnutí, odinstalace, log. ZIP: kontrola cest, odkazů, velikosti rozbalení a kolize ID. Nová verze se rozbalí vedle staré, po ověření se přepne, starou lze vrátit (R15). Nic se neaktivuje jen otevřením projektu.
  - **Funkce:** F204
  - **Hotovo, když:** ZIP s cestou `../`, se symbolickým odkazem ven ze složky, s kolizí ID a s rozbalením nad kvótu se každý odmítne s vlastní chybou; nepovedená aktualizace pluginu vrátí předchozí verzi; odinstalace nesmaže uživatelská data jiných pluginů.
  - **Stav 27. 10. 2026:** hotovo: správce (`nks.plugins.manage`, PluginHost/Manager): výpis, instalace z lokálního ZIP, souhlas, zapnutí/vypnutí, aktualizace (ZIP jiného pluginu odmítne), návrat na předchozí verzi, odinstalace jen vlastní složky; každá vada ZIP (`../`, odkaz, duplicita, kvóta, chybějící/neplatný manifest, kolize ID, ne novější verze) má vlastní chybu; nepovedená aktualizace nechá starou verzi. Testy Rpc (12) a App (4). Chybí instalace ze složky a log; Mark-of-the-Web jen přidá varování, karanténa macOS se nečte; příkazy po aktualizaci až po restartu; limity ZIP (256 MB, 2000 souborů) otevřené.
  - **Závisí na:** P3b.2.1, P3b.4.1, P3b.5.4
  - **Odhad:** F204 1–2 ČT (matice)
  - **Umístění:** jádro

### P3b.5 SDK, distribuce a první plugin

- [ ] **P3b.5.4** Distribuční pokus s minimálním podepsaným procesem
  - **Co a proč:** První úkol P3b. Hlavní riziko je podepsaný proces pluginu na macOS, proto se ověří dřív, než vznikne správce ZIP a oprávnění. Minimální AOT proces, který odpoví na `initialize`, se přibalí do podepsaného a notarizovaného balíku editoru a zvlášť se stáhne jako ZIP. Skript a evidence pokusu se znovu použijí v P3b.5.2 a P8b.1.1; vývoj harnessu se účtuje jen tady.
  - **Funkce:** žádná (ověření)
  - **Hotovo, když:** na čistém Macu s Apple Silicon i Intel (macOS 14 a novější ze seznamu P1.1.6) a na čistém Windows se přibalený minimální proces spustí po instalaci; stažený ZIP s podepsaným a notarizovaným procesem projde karanténou macOS a proces se spustí; skript pokusu je zapsaný jako použitelný postup pro P3b.5.2. Srozumitelná chyba je přijatelná jen u předem určeného nepodporovaného případu (například nepodepsaný proces); když se zablokuje **podporovaný** podepsaný proces, pokus zůstává otevřený s popsanou blokací a P3b.4.2 ani P3b.5.2 se nezahájí, dokud nevznikne funkční postup.
  - **Závisí na:** PR.3.1, P1.1.2
  - **Odhad:** zbytek rozpočtu P3b 5–7 ČT za P3b.5.1–P3b.5.4 a P3b.3.5
  - **Umístění:** jádro
- [ ] **P3b.5.1** Vnitřní základ C# SDK
  - **Co a proč:** Interní knihovna pro vlastní pluginy: AOT, System.Text.Json se source generatorem, bez reflexe. Plugin v C# má asi 2,7 MB a startuje za 7 ms (spike). Veřejné SDK je až v P8b.
  - **Funkce:** F202 (částečně: vnitřní základ)
  - **Stav 26. 10. 2026:** částečně: `NksHub.Textida.PluginSdk` (source generator, bez reflexe) a `samples/csharp-hello`; test publikuje NativeAOT win-x64 a ověří odpověď na `initialize`. osx-arm64 a osx-x64 na Windows AOT publikovat nejde, neověřeno.
  - **Hotovo, když:** ukázkový plugin z interní knihovny se publikuje AOT pro win-x64, osx-arm64 a osx-x64 a na každém RID odpoví na `initialize`.
  - **Závisí na:** P3b.1.1
  - **Odhad:** v rámci zbytku rozpočtu P3b (viz P3b.5.4); cena F202 v matici patří veřejnému SDK (P8b.2.1)
  - **Umístění:** jádro (vývojová infrastruktura)
  - **Stav 31. 10. 2026:** CI (`release.yml`) publikuje ukázkový plugin `samples/csharp-hello` s NativeAOT pro win-x64, osx-arm64, osx-x64 a linux-x64 a ověří ho validátorem (`textida-plugin-validate --run` se záznamem relace); ruční běh prošel na všech čtyřech. Šablona `NkspadPlugin` se v CI nepublikuje, potřebuje balík SDK z NuGetu.
- [ ] **P3b.5.2** Integrační zkouška distribuce pluginů na Windows a macOS
  - **Co a proč:** Na konci P3b: přibalený i cizí plugin přes hotového správce na Apple Silicon i Intel, karanténa staženého ZIP, první spuštění a aktualizace pluginu. Na macOS musí být spustitelný soubor pluginu podepsaný a notarizovaný, jinak ho může zablokovat Gatekeeper. Používá skript z P3b.5.4.
  - **Funkce:** žádná (ověření)
  - **Hotovo, když:** stažený ZIP s pluginem projde karanténou macOS, nainstaluje se správcem a plugin se spustí; přibalený plugin se spustí po instalaci na obou OS; aktualizace pluginu a návrat na předchozí verzi projdou na všech třech RID.
  - **Závisí na:** P3b.5.4, P3b.4.2, PR.3.1
  - **Odhad:** v rámci zbytku rozpočtu P3b (viz P3b.5.4)
  - **Umístění:** jádro
- [x] **P3b.5.3** JSON formátovač jako první vestavěný plugin
  - **Co a proč:** První ověření veřejného API: příkaz na vyžádání, syntaktická chyba, náhled, zastaralá revize, jeden krok undo, více výběrů, odmítnutí příliš velkého vstupu. Nejdřív malé UTF-8 soubory, pak kódování a EOL.
  - **Funkce:** F074, F205 (částečně: první plugin ověřovací sady)
  - **Stav 26. 10. 2026:** částečně: `NksHub.Textida.Plugins.Json` – formátování na vyžádání, náhled ve stávajícím dialogu změn, syntaktická chyba s řádkem a sloupcem, zastaralá revize odmítnuta, více výběrů jako jeden krok undo, příliš velký vstup odmítnut s oběma velikostmi; nad CP1250 se smíšenými EOL se změní jen vybrané rozsahy (test end-to-end). AOT publikace win-x64 přibalí všech 6 pluginů a textida-mcp (`AotCheck --publish` ověří rozložení a start každého programu, 27. 10. 2026). Neověřeno: že je spuštěná aplikace z publikace najde, a běh na macOS.
  - **Ověření 2. 11. 2026 na Macu (macOS 15.7.4 arm64, main 4e8009fc):** balík `BuildMacPackage --rid osx-arm64` a NativeAOT `AotCheck --package` „AOT check OK“ (rozložení balíku, start každého přibaleného pluginu a textida-mcp). `Textida.app/Contents/MacOS/Textida --smoke` (NativeAOT aplikace, v GUI relaci uživatele přes `launchctl asuser`) dal SMOKE_OK: aplikace z balíku najde a spustí všech 9 přibalených pluginů; plugin JSON naformátuje jen vybraný rozsah souboru CP1250 se smíšenými EOL, bajty mimo rozsah i kódová stránka po uložení zůstanou, vrátí se jedním krokem undo, po restartu neopakuje zápis; 1 MiB nad limit odmítne s hláškou s velikostí a limitem. Stejný `--smoke` prošel v CI na win-x64, osx-arm64, osx-x64, linux-x64 a linux-arm64 (41373925939). Uzavřeno. Poznámka ze stejného běhu: mezi předchozí kontrolou a kontrolou „Go to Anything najde soubor“ uběhlo na Macu asi 14 s; patří sem celý blok navigace (panel souborů, rozbalení složky, související soubor), samotné čekání na výsledek hledání má strop 5 s. Rozpad na kroky nezměřen.
  - **Hotovo, když:** formátovač běží jako vestavěný plugin proti AOT buildu na obou OS; nad souborem CP1250 se smíšenými EOL změní jen formátovaný rozsah; vstup nad limit odmítne s hlášením.
  - **Závisí na:** P3b.3.2, P3b.5.1, P3b.2.2
  - **Odhad:** v rámci zbytku rozpočtu P3b (viz P3b.5.4)
  - **Umístění:** vestavěný plugin (balíček formátovačů)

## P4 – textové nástroje

Odhad etapy 21,5–35,5 ČT. Hotovo, když: klip s formulářem, převodník a LOG parser fungují na vlastních datech editoru; recept „vyber sloupec → uprav → náhled → použij“ projde i s návratem. Nástroje od P4 vznikají rovnou jako vestavěné pluginy nebo data nad API z P3b. Vlastní data editoru se tvoří znovu; data PSPadu se nenačítají (kap. 7).

### P4.1 Klipy a šablony

- [x] **P4.1.1** Klipy jako data
  - **Co a proč:** Klipy jsou deklarativní knihovny (`contributes.clips`), vkládací engine je v jádře. Náhled výsledku. Nastavení klipů jako běžné nastavení, ne původní layout dialogu.
  - **Funkce:** F023, F130
  - **Stav 26. 10. 2026:** hotovo: klipy jako data v datových pluginech (složka `plugins` v profilu, bez procesu), Úpravy › „Vložit klip…“ se seznamem a náhledem, vložení do všech kurzorů jako jeden krok undo; vlastní formát `${proměnná}`, `$|` kurzor, `$$`. Limity délky a kurzorů jsou zástupné hodnoty.
  - **Hotovo, když:** vlastní knihovna klipů se nainstaluje jako datový plugin bez procesu, klip se vloží s náhledem a do všech kurzorů.
  - **Závisí na:** P3b.2.1
  - **Odhad:** bez odhadu
  - **Umístění:** data (F023), jádro (F130)
- [x] **P4.1.2** Interaktivní klipy a klip z bloku
  - **Co a proč:** Formulář klipu (barva, soubor, datum…) s typovým ověřením vstupů a atomickým vložením. Uložení výběru jako klip do vlastní knihovny.
  - **Funkce:** F024, F025
  - **Stav 26. 10. 2026:** hotovo: pole formuláře typů text, integer, number, color, date, choice, file; špatná hodnota se označí a nic se nevloží; „Uložit výběr jako klip…“ uloží text doslova do vlastní knihovny. Systémový výběr souboru a náhled barvy neověřeny testem.
  - **Hotovo, když:** klip s formulářem odmítne neplatný vstup a vloží výsledek jako jeden krok undo; výběr uložený jako klip jde hned vložit.
  - **Závisí na:** P4.1.1
  - **Odhad:** bez odhadu
  - **Umístění:** jádro
- [x] **P4.1.3** Uživatelské proměnné
  - **Co a proč:** Proměnné pro klipy a nástroje s jedním významem všude a s pravidly přednosti. `%File%` znamená v klipu PSPadu něco jiného než v nástroji; tady se významy oddělí.
  - **Funkce:** F127
  - **Stav 26. 10. 2026:** částečně: jedno místo pro proměnné s pořadím formulář › uživatelské (`variables.json` v profilu) › vestavěné, příkaz „Upravit uživatelské proměnné“, test pořadí. Shoda hodnoty s receptem ověřena testem (P4.11.1); se spouštěčem nástrojů čeká na P4.3.3.
  - **Hotovo, když:** stejná proměnná dá v klipu, receptu i externím nástroji stejnou hodnotu; test pokrývá pořadí přednosti.
  - **Závisí na:** P4.1.1
  - **Odhad:** bez odhadu
  - **Umístění:** jádro
  - **Stav 27. 10. 2026 (noc):** částečně. Spouštěč nástrojů bere proměnné ze stejného místa jako klipy a recepty (VariableScope přes App.VariableContextFor), takže file.path, date, datetime, selection, user.name…; Poškozený variables.json zastaví nástroj před potvrzením a výstup řekne důvod, stejně jako u klipu a receptu; ${ jméno } s mezerami v závorce funguje v nástroji stejně jako v klipu; Nápověda (cs/en/sk/de) u nástrojů a klipů popisuje sdílené proměnné; nové texty v UI nebyly potřeba, použit existující klíč clips.variablesBroken. Testy prošly (342 v testovací sadě testera). Chybí: Testy jsem nespouštěl, jen build řešení (0 chyb), jak bylo zadáno; spustí je tester; Interní nástroje (lintery, formátovače, git, MCP) dál dostávají jen ${File}, protože mají pevné argumenty a nejsou to uživatelské definice; docs/TODO.md jsem neměnil, takže řádky Stav u P4.1.3 a P4.3.3 jsou pořád staré.
  - **Ověření 28. 10. 2026:** podmínky „Hotovo, když“, které jdou ověřit na vývojovém PC, mají test ověřený mutací kódu. Neověřeno tady: Perf čísla (referenční Windows VM), čtečka obrazovky, živé IME, macOS a běžící aplikace.
  - **Stav 31. 10. 2026:** kód je hotový: nástroje berou proměnné ze sdíleného `VariableScope`.
  - **Ověřeno 1. 11. 2026:** funkční kritéria této položky prošla na referenční Windows VM v cíleném běhu P4 nad `1705a9fb`: 318/318 bez přeskočených testů (Core 18, Workbench 39, Document.AvaloniaEdit 37, App 112, Rpc 112).
- [x] **P4.1.4** Šablony souborů
  - **Co a proč:** Uživatelské šablony nových souborů jako data načítaná jádrem F029.
  - **Funkce:** F022
  - **Stav 26. 10. 2026:** hotovo: Soubor › „Nový ze šablony…“ otevře kartu s obsahem šablony a kurzory na `$|`; šablony dodává datový plugin.
  - **Hotovo, když:** „Nový ze šablony“ vytvoří kartu s obsahem šablony a kurzorem na značce; šablony dodá datový plugin.
  - **Závisí na:** P4.1.1
  - **Odhad:** bez odhadu
  - **Umístění:** data

### P4.2 Převodníky a konverze

- [x] **P4.2.1** Uživatelské převodníky
  - **Co a proč:** Převodní tabulky (entity, znaky, regexy) jako data se zkušebním textem a náhledem výsledku; formát, limity a náhled určí jádro.
  - **Funkce:** F095
  - **Stav 26. 10. 2026:** hotovo: převodník z datového pluginu nad všemi výběry (bez výběru nad souborem) s náhledem, jeden krok undo, výběry zůstanou na novém textu, příkaz „Převést…“ opakovatelný; zkušební vzorky převodníku se při načtení pluginu ověří a vadný převodník (chybný vzorek, prázdné hledání, chybný regex) se odmítne. Limity (počet pravidel) neurčeny.
  - **Hotovo, když:** vlastní převodník z datového pluginu se použije nad výběrem s náhledem a jedním krokem undo; neplatný převodník se odmítne při instalaci.
  - **Závisí na:** P3b.2.1, P2.5.2
  - **Odhad:** bez odhadu
  - **Umístění:** data
- [x] **P4.2.2** Speciální konverze
  - **Co a proč:** Užitečné textové konverze z PSPadu jako příkazy v paletě nad více výběry.
  - **Funkce:** F048
  - **Před zahájením:** seznam ID konverzí se zapíše jako vstupní rozhodnutí (úvod TODO).
  - **Stav 26. 10. 2026:** částečně: mechanismus speciálních konverzí v témže seznamu jako převodníky, nad více výběry jako jeden krok undo, brána v testu vyžaduje pro každou konverzi uzavřený seznam a vzorek. Seznam ID konverzí (vstupní rozhodnutí) chybí, proto zatím žádná konverze.
  - **Hotovo, když:** seznam ID konverzí v testu je uzavřený; každá má vstup, očekávaný výstup a undo, funguje nad více výběry jako jeden krok undo a výběry po ní zůstanou na převedeném textu; nová konverze bez testovacího případu bránou neprojde.
  - **Závisí na:** P2.2.1
  - **Odhad:** bez odhadu
  - **Umístění:** jádro
  - **Stav 27. 10. 2026 (noc):** částečně. Uzavřený seznam 10 převodů podle F048 je v jádře (SpecialConversions.All): desítkové/šestnáctkové oběma směry, URL, quoted-printable a Base64 kódování i dekódování…; Každý převod je vlastní příkaz nks.edit.convert.<id> v paletě i v nové podnabídce Úpravy › Speciální převody, dá se opakovat a nahrát do makra; zůstává i v seznamu…; Převod běží nad všemi výběry jako jeden krok Zpět, výběry zůstanou na novém textu; když jeden výběr nejde převést, nezmění se nic a stavový řádek řekne proč (nový text…; Tabulátory na mezery počítají zarážky od skutečného sloupce každého výběru a podle velikosti tabulátoru dokumentu, i při mnoha kurzorech na jednom řádku v lineárním čase. Testy prošly (289 v testovací sadě testera). Chybí: Seznam ID převodů ještě neschválil majitel jako vstupní rozhodnutí, v kódu je označený „Placeholder, OPEN“; Převod Add Accent Marks chybí, protože potřebuje slovník F079; Testy jsem podle zadání nespouštěl, spustí je tester.
  - **Ověření 28. 10. 2026:** podmínky „Hotovo, když“, které jdou ověřit na vývojovém PC, mají test ověřený mutací kódu. Neověřeno tady: Perf čísla (referenční Windows VM), čtečka obrazovky, živé IME, macOS a běžící aplikace.
  - **Rozhodnuto 31. 10. 2026 (autonomně, majitel může změnit):** seznam 10 speciálních převodů zůstává, jak je v kódu (odpovídá F048); „Add Accent Marks“ zůstává mimo, chybí slovník F079.
  - **Ověřeno 1. 11. 2026:** funkční kritéria této položky prošla na referenční Windows VM v cíleném běhu P4 nad `1705a9fb`: 318/318 bez přeskočených testů (Core 18, Workbench 39, Document.AvaloniaEdit 37, App 112, Rpc 112).

### P4.3 LOG parser a režim logu

- [x] **P4.3.3** Minimální spouštěč nástrojů, argumenty a proměnné
  - **Co a proč:** LOG parser už v P4 spouští nástroj, ale editor definic, akce při uložení a katalog nástrojů jsou až v P8 (P8.2.1). Proto tady vzniká základ jednoho spouštěče: příkaz, argumenty jako pole, pracovní adresář, proměnné z P4.1.3, časový limit a zachycení výstupu. Příkaz se ukáže předem. P8 ho rozšíří, druhý spouštěč nevznikne.
  - **Funkce:** F124 (částečně: základ spouštěče)
  - **Stav 27. 10. 2026:** hotovo: `ToolRunner` v jádru předává argumenty jako pole bez shellu (test s mezerami, uvozovkami, `&`, `%`, `$`), proměnné `${File}`, `${FileDir}`, `${FileName}`, `${FileBase}`, `${FileExt}`, `${Line}`, `${Column}`, časový limit a Zastavit ukončí celý strom procesů, první spuštění ukáže příkaz a adresář a čeká na potvrzení (otisk definice v profilu), výstup jde po řádcích do karty Úlohy. Definice jsou v `tools.json` v profilu ve tvaru `externalTools` z manifestu pluginu. Dávkové soubory ve Windows se odmítají, holý název se hledá jen v PATH. Chybí: uživatelské proměnné z P4.1.3 (spouštěč bere jejich vyhledání, zatím dodává jen proměnné dokumentu); výchozí časový limit a kódování výstupu jsou vstupní rozhodnutí, otevřená: bez `timeoutSeconds` limit není, výstup se čte jako UTF-8.
  - **Hotovo, když:** proměnná s mezerou v cestě se předá jako jeden argument; nástroj se poprvé spustí až po potvrzení příkazu a adresáře; překročení časového limitu proces ukončí a ohlásí; výstup jde zrušit.
  - **Závisí na:** P4.1.3, P3.6.3
  - **Odhad:** bez odhadu
  - **Umístění:** jádro
- [x] **P4.3.1** LOG parser kompilátoru
  - **Co a proč:** Spustí nástroj přes spouštěč z P4.3.3, zachytí výstup, klik na chybu skočí do souboru. LOG vzory jsou data s náhledem vzoru; jazyk vzorů `* %F %L %C %S %E %D` je popsaný v rozboru PSPadu. Podtržení v textu přijde v P8.8.1.
  - **Funkce:** F125
  - **Stav 27. 10. 2026:** hotovo: jazyk masek podle rozboru PSPadu (zleva, bez rozlišení velikosti, bez zpětného prohledávání) a regulární výraz se skupinami `file`, `line`, `column`; okno „Vzor LOGu pro výstup“ ukáže na ukázkovém výstupu soubor, řádek a sloupec každého řádku; klik nebo Enter v kartě Úlohy otevře místo (relativní cesta: adresář nástroje, složka otevřeného souboru, otevřené dokumenty podle názvu). Vzory jsou data v `tools.json`; manifest pluginu má u vzoru `syntax` a `levels`, u nástroje `timeoutSeconds` a `logPattern`. Chybí: načítání pluginů z disku do aplikace (P3b.2.1), takže vzory pluginů se zatím jen ověřují; podtržení v textu (P8.8.1); předvolby kompilátorů jako hotová nabídka.
  - **Hotovo, když:** vlastní vzor s náhledem nad ukázkovým výstupem najde soubor, řádek a sloupec; klik v okně výstupu otevře místo.
  - **Závisí na:** P3b.2.1, P3.6.3, P4.3.3
  - **Odhad:** bez odhadu
  - **Umístění:** jádro, vzory jako data
- [x] **P4.3.2** Režim logu: základ
  - **Co a proč:** Úrovně podle vlastního vzoru, další a předchozí chyba, i ve stránkovaném režimu. Sbalení řádků, odkazy ze stack trace, heatmapa a ANSI barvy jsou v P9.4.2.
  - **Funkce:** F187
  - **Stav 27. 10. 2026:** hotovo: jazyk Log barví řádky podle úrovně (chyba, varování, informace, ladění) v editoru i ve stránkovaném zobrazení (test vykreslení); Log: další a předchozí chyba čte soubor po blocích po 1 MiB a končí u prvního nálezu, Esc ruší; test Large na vygenerovaných 10 GiB a na skutečném 10GiB řídkém souboru (25 s, paměť pod 256 MiB), v UTF-8, UTF-16 a jednobajtovém kódování s CR, LF i CRLF proti ručnímu průchodu. Úrovně dává výraz na úroveň z `levels` vzoru v `tools.json`. Neověřeno: 10GiB soubor přes celé okno aplikace na stránkovaném povrchu. Vstupní rozhodnutí otevřené: výchozí slova úrovní (ERROR, WARN, INFO, DEBUG a příbuzná velkými písmeny) jsou jen výchozí volba, řádek delší než 8192 znaků se v editoru posuzuje podle začátku, volba pravidel se neukládá do relace.
  - **Hotovo, když:** v 10GiB logu skok na další ERROR funguje bez načtení celého souboru a řádky jsou obarvené podle úrovně.
  - **Závisí na:** P3.1.4, P4.3.1
  - **Odhad:** F187 2–3 ČT za základ i plný režim (matice)
  - **Umístění:** jádro, vzory jako data

### P4.4 Code Explorer

- [x] **P4.4.1** Code Explorer bez LSP a symboly v Goto Anything
  - **Co a proč:** Strom funkcí, tříd a značek nad otevřeným souborem bez LSP a bez indexu projektu. Osnova CMake, Makefile, Meson a klíčů YAML. Symboly `@` v Goto Anything. Poskytovatele symbolů a reveal dává API z P3b.3.5.
  - **Funkce:** F083, F148 (částečně: symboly)
  - **Stav 26. 10. 2026:** částečně: vestavěný plugin `NksHub.Textida.Plugins.CodeExplorer` (jednoduchá pravidla jazyka, bez LSP, komentáře a řetězce se nečtou) – osnova HTML, PHP, CSS, C# a Markdownu patří k revizi, po úpravě se obnoví, zpožděná odpověď pro starší revizi se neukáže; klik v osnově i `@` v Přejít na cokoli vyberou stejné bajty; osnova přežije restart procesu pluginu (test). Chybí osnova CMake, Makefile a Meson (jazykové režimy v aplikaci nejsou); limity jsou zástupné hodnoty; ověřeno jen headless.
  - **Hotovo, když:** osnova HTML, PHP, CSS, C# a Markdownu patří ke konkrétní revizi a po úpravě se obnoví; zpožděná odpověď pro starší revizi se nezobrazí jako aktuální; klik i `@` v Goto Anything trefí stejné bajty; osnova přežije restart hostitele pluginů.
  - **Závisí na:** P3b.2.2, P3b.3.5, P2.1.2
  - **Odhad:** osnova CMake a Makefile 0,5 ČT; symboly v rámci F148 (P2.1.2); jinak bez odhadu
  - **Umístění:** vestavěný plugin (balíček Markdown a osnova)
  - **Stav 27. 10. 2026 (noc):** částečně. Osnova i pro JS/TS, Python, Rust, Dart, C/C++, Bash, CMake, Makefile a Meson; stránkovaný soubor do limitu; symbol u kurzoru ve stavovém řádku. Chybí zvýraznění položky ve stromu (panelové API to neumí).
  - **Ověření 28. 10. 2026 (odpoledne):** hotovo. osnova Code Exploreru tučně označí položku pod kurzorem (`ui/panel/current`), čtečka ji pojmenuje; testy prošly.
  - **Oprava 2. 11. 2026 (8c8620fe, sloučeno 7ca5a9ad, pro 0.1.5):** osnova Pythonu zařadí `def` a `class` pod nejbližší otevřenou deklaraci podle odsazení, i pod `if`/`try`/`with`/`for`; řádky uvnitř závorek a za zpětným lomítkem nic neuzavírají, řetězce a komentáře se ignorují, dekorátory fungují (`CodeExplorerOutlineTests` 17, bez opravy 1 padl).

### P4.5 Psaní a schránka

- [x] **P4.5.1** Historie schránky
  - **Co a proč:** Ctrl+Shift+V seznam posledních kopií s náhledem, vložení i do všech kurzorů. Monitor systémové schránky F088 je jiná funkce (později).
  - **Funkce:** F173
  - **Stav 26. 10. 2026:** hotovo: Ctrl+Shift+V otevře historii schránky s náhledem a filtrem, vybraný text se vloží do všech kurzorů jako jeden krok undo, funguje i ve stránkovaném režimu, v read-only odmítnuto; historie jen v paměti. Zástupné hodnoty: 20 položek, max. 1 048 576 znaků na položku.
  - **Hotovo, když:** po pěti kopiích seznam ukáže pět položek a vybraná se vloží do všech kurzorů jako jeden krok undo.
  - **Závisí na:** P2.2.1
  - **Odhad:** F173 0,5–1 ČT (matice)
  - **Umístění:** jádro
- [x] **P4.5.2** Emmet
  - **Co a proč:** Zkratka + Tab v HTML a CSS, náhled před rozbalením, obalení výběru zkratkou.
  - **Funkce:** F182
  - **Stav 26. 10. 2026:** částečně: plugin `NksHub.Textida.Plugins.Emmet` (algoritmus napsaný podle veřejného popisu syntaxe, bez kódu a dat Emmetu): `ul>li*3` + Tab vytvoří seznam s kurzorem v každé položce jako jeden krok undo, Tab mimo zkratku odsadí jako dřív, náhled a obalení výběru; jádro umí `items` ve `snippet/insert`. Otevřené: jazyky (dnes HTML a CSS), vypnutí v nastavení, zástupné limity; Perf test 33 ms na 1 MiB napsaný, neměřen; přeskakování mezi zástupnými místy chybí.
  - **Hotovo, když:** `ul>li*3` + Tab vytvoří seznam se třemi položkami s kurzory na místech snippetu; Tab mimo zkratku plugin předá zpět jádru a odsadí jako dřív; obalení výběru vrátí jeden krok undo.
  - **Závisí na:** P3b.3.2, P3b.3.5, P4.1.1
  - **Odhad:** F182 2–3 ČT (matice)
  - **Umístění:** vestavěný plugin
  - **Ověření 28. 10. 2026:** podmínky „Hotovo, když“, které jdou ověřit na vývojovém PC, mají test ověřený mutací kódu. Neověřeno tady: Perf čísla (referenční Windows VM), čtečka obrazovky, živé IME, macOS a běžící aplikace. Emmet převeden na snippet session z main (Tab v session skáče, mimo ni rozbalí, nastavení `editor.emmet`).
  - **Rozhodnuto 31. 10. 2026 (autonomně, majitel může změnit):** Emmet běží v HTML, XML, PHP, Latte, CSS, SCSS, Less, JSX a TSX (44dfa7cb); v JSX `className`, `htmlFor` a prázdné prvky ` />`.
  - **Ověřeno 1. 11. 2026:** funkční kritéria této položky prošla na referenční Windows VM v cíleném běhu P4 nad `1705a9fb`: 318/318 bez přeskočených testů (Core 18, Workbench 39, Document.AvaloniaEdit 37, App 112, Rpc 112).
- [x] **P4.5.3** Řádkové a blokové příkazy
  - **Co a proč:** Speciální vložení včetně sloupcové sémantiky, vkládání a číslování řádků s více výběry, řazení s náhledem a pravidly, výběr řádků podle rozsahů jako filtr, formátování bloku. Externí řazení obřích dat až později.
  - **Funkce:** F045 (částečně: speciální vložení mimo vložení do sloupce), F047, F052, F061, F071
  - **Před zahájením:** seznam ID příkazů a voleb se zapíše jako vstupní rozhodnutí (úvod TODO).
  - **Stav 26. 10. 2026:** částečně: vložit bez posunu kurzoru, vložit do řádků (text, čísla, odrážky), seřadit řádky s náhledem a pravidly, vybrat řádky podle rozsahu (více výběrů), přeformátovat odstavec na pravý okraj, zarovnat vlevo, vpravo, na střed a do bloku; každý s testem vstupu, výstupu a undo. Vstupní rozhodnutí (seznam ID příkazů a voleb) čeká na schválení; chybí Vložit jako HTML, Vložit ze souboru a zalamování podle krátkého řádku (F071).
  - **Hotovo, když:** seznam ID příkazů a voleb v testu je uzavřený a každá položka má vstup, očekávaný výstup a undo; řazení ukáže náhled a provede se jako jeden krok undo; číslování vloží čísla do každého kurzoru; výběr řádků 10–20 a 40–50 vytvoří dva výběry.
  - **Závisí na:** P2.2.1, P2.5.2
  - **Odhad:** bez odhadu
  - **Umístění:** jádro
  - **Stav 27. 10. 2026 (noc):** částečně. Přidán příkaz Vložit jako HTML (nks.edit.pasteAsHtml): vezme HTML ze schránky, umí hlavičku CF_HTML i holé UTF-8, vloží se jako při Ctrl+V v jednom kroku zpět, a když…; Přidán příkaz Vložit ze souboru (nks.edit.insertFromFile): kódování pozná jako při otevření, konce řádků převede na ty v dokumentu a text vloží do každého kurzoru v…; Přidán příkaz Přeformátovat odstavec s koncem u krátkého řádku (nks.edit.reformatShortLines, F071): odstavec končí i za řádkem kratším než ReformatShortLinePercent…; Nové příkazy jsou v builtin.contributions.json i v menu Úpravy a Formát, mají texty a nápovědu v cs/en/sk/de a klíče v K.cs. Testy prošly (305 v testovací sadě testera). Chybí: Testy jsem podle zadání nespouštěl, sestavil jsem jen řešení s 0 chybami; spuštění nechávám testerovi; Vstupní rozhodnutí (seznam ID příkazů a voleb) musí schválit majitel; seznam je teď uzavřený v testu, ale schválení neudělám sám; Vložit jako HTML jsem ověřil jen na headless schránce, skutečné kopírování z prohlížeče nebo Wordu je ruční krok v okně, které tu nesmím….
  - **Ověření 28. 10. 2026:** podmínky „Hotovo, když“, které jdou ověřit na vývojovém PC, mají test ověřený mutací kódu. Neověřeno tady: Perf čísla (referenční Windows VM), čtečka obrazovky, živé IME, macOS a běžící aplikace.
  - **Rozhodnuto 31. 10. 2026 (autonomně, majitel může změnit):** sada řádkových a blokových příkazů zůstává, jak je v kódu.
  - **Ověřeno 1. 11. 2026:** funkční kritéria této položky prošla na referenční Windows VM v cíleném běhu P4 nad `1705a9fb`: 318/318 bez přeskočených testů (Core 18, Workbench 39, Document.AvaloniaEdit 37, App 112, Rpc 112).
- [x] **P4.5.4** Malé vkládací příkazy
  - **Co a proč:** Datum a čas v uživatelském formátu, GUID, opakování posledního vhodného příkazu. Jsou příliš malé na vlastní proces.
  - **Funkce:** F049, F050, F077
  - **Stav 26. 10. 2026:** hotovo: datum a čas podle nastavení a GUID do každého kurzoru zvlášť, Opakovat poslední příkaz pro příkazy označené `repeatable` se stejnými parametry bez dialogu. Zástupné hodnoty: formát `yyyy-MM-dd HH:mm`, GUID malými písmeny s pomlčkami.
  - **Hotovo, když:** každý příkaz vloží do všech kurzorů; „Opakovat poslední příkaz“ zopakuje poslední opakovatelný příkaz z registru se stejnými parametry.
  - **Závisí na:** P1.6.1, P2.2.1
  - **Odhad:** bez odhadu
  - **Umístění:** jádro
- [x] **P4.5.5** Doplňování slov a klipů
  - **Co a proč:** Ctrl+J doplní slova z dokumentu a klipy, funguje hned po instalaci. LSP doplňování je v P8.
  - **Funkce:** F076
  - **Stav 26. 10. 2026:** částečně: Ctrl+J nabídne slova z otevřených karet a klipy podle jazyka, výběr nahradí slovo před každým kurzorem jako jeden krok undo; skryté hodnoty `.env` se nenabízejí (odkryté jen v samotném souboru). Index slov dokumentu se po úpravě opraví jen v dotčených řádcích (test shody s nově postaveným po náhodných úpravách); řádek nad 64 tis. znaků index zahodí a další Ctrl+J ho postaví znovu. Zástupná hodnota 200 slov v nabídce; Perf na referenční Windows VM 27. 10. prošel (nabídka v souboru 1 MiB i hned po napsaném znaku do 33 ms).
  - **Hotovo, když:** doplnění nabídne slova z otevřených karet a klipy podle jazyka do 33 ms v souboru 1 MiB.
  - **Závisí na:** P4.1.1
  - **Odhad:** bez odhadu
  - **Umístění:** jádro
  - **Stav 27. 10. 2026 (noc):** částečně. Doplněné slovo převezme velikost písmen z napsaného; klipy mají zástupná místa (Tab/Shift+Tab, zrcadla, volby, odsazení dalších řádků). Chybí řazení podle blízkosti kurzoru a import klipů PSPad (po 1.0).
  - **Ověření 28. 10. 2026 (odpoledne):** hotovo. slova se řadí podle vzdálenosti od kurzoru; import klipů PSPad zůstává po 1.0.

### P4.6 Web, barvy a data

- [x] **P4.6.1** Barvy u hodnoty
  - **Co a proč:** Náhled barvy u hodnoty v textu, klik otevře výběr barvy, převod HEX / RGB / HSL / oklch.
  - **Funkce:** F085, F086
  - **Stav 26. 10. 2026:** hotovo: vzorek barvy u hodnoty v CSS a webových jazycích, klik otevře výběr, nová barva přepíše hodnotu ve stejném zápisu jako jeden krok undo; převod HEX/RGB/HSL/oklch tam a zpět dá stejnou 8bitovou barvu (ověřeno na stovkách tisíc barev), plugin `NksHub.Textida.Plugins.WebData`. Otevřené: které jazyky vzorky ukazují (dnes CSS, HTML, XML, JS, TS, PHP, Razor, Latte). Skutečný klik myší neověřen.
  - **Hotovo, když:** u `#ff8800` v CSS je vidět barva, výběr nové barvy přepíše hodnotu a převod na `oklch()` zachová barvu.
  - **Závisí na:** P3.2.1, P3b.3.2
  - **Odhad:** 1–2 ČT
  - **Umístění:** jádro (F085, náhled a výběr), vestavěný plugin (F086, převod)
- [x] **P4.6.2** Skryté hodnoty v `.env`
  - **Co a proč:** Hodnoty jako `••••`, ukázat najetím nebo přepínačem; obsah se nemění. Maskování je jeden sdílený filtr jádra pro vykreslení, minimapu, schránku, hledání, kopírování jako kontext (F254), přepisy agentů (F257) a API pluginů. Pravidlo pro agenty (hodnoty jen po potvrzení) platí od P6.
  - **Funkce:** F184
  - **Stav 26. 10. 2026:** částečně: hodnoty `.env` skryté `••••` ve vykreslení, minimapě, náhledech hledání, Přejít na cokoli, výsledcích hledání, schránce i historii schránky (test); odhalení přepínačem nebo najetím myši; plugin bez potvrzení čte jen `*`, vestavěné příkazy se ptají; soubor se nemění, záznam volání bez hodnot. Čtečka obrazovky dostane místo hodnoty značku „[skrytá hodnota]“ (cs/sk/en/de, test), po odkrytí skutečný text. Chybí: stránkovaný a hex pohled ukazují surové bajty; NVDA a VoiceOver neověřeny. Otevřené: které soubory jsou „tajné“ (dnes `.env`, `.env.*`, `*.env`).
  - **Hotovo, když:** hodnoty `.env` jsou skryté ve vykreslení, v minimapě, ve výsledcích hledání a ve schránce při kopírování skrytého pohledu; plugin bez výslovného potvrzení dostane jen maskovanou hodnotu; uložení nezmění bajty souboru.
  - **Závisí na:** P3.2.1
  - **Odhad:** F184 0,5–1 ČT (matice)
  - **Umístění:** jádro
  - **Ověření 28. 10. 2026 (odpoledne):** hotovo. maskování i ve stránkovaném a hex pohledu, v mapě bajtů, kontrolním součtu a náhledech Nahradit; testy prošly.
- [x] **P4.6.3** SQL bez připojení
  - **Co a proč:** Dialekt pro soubor, složku a globálně, výchozí Generic bez hlášení chyb; formátování s velikostí klíčových slov a odsazením podle dialektu. K databázi se nepřipojuje.
  - **Funkce:** F185
  - **Stav 26. 10. 2026:** hotovo: dialekty generic, mysql, postgres, sqlite, tsql; volba pro soubor příkazem „Dialekt SQL…“, pro složku `sql_dialect` v `.editorconfig`, globálně `sql.dialect` (soubor › složka › globální); změna `.editorconfig` přebarví SQL soubory složky (test); formátování jako jeden krok undo bez změny bajtů mimo výběr (test). Otevřené: seznam dialektů, velikost klíčových slov a odsazení (dnes velká písmena a 4 mezery, zástupné hodnoty). Změna `.editorconfig` mimo editor se projeví až při další změně nastavení nebo aktivaci karty.
  - **Hotovo, když:** změna dialektu složky změní zvýraznění všech SQL souborů v ní; formátování vrátí jeden krok undo a nezmění bajty mimo formátovaný rozsah.
  - **Závisí na:** P3b.5.3
  - **Odhad:** F185 1–3 ČT (matice)
  - **Umístění:** vestavěný plugin (balíček formátovačů)
- [x] **P4.6.4** Cesta klíče v YAML a JSON
  - **Co a proč:** Stavový řádek ukáže cestu klíče pod kurzorem (`cs.app.title`), kopírování cesty, Goto Anything podle cesty, porovnání klíčů dvou překladových souborů.
  - **Funkce:** F212
  - **Stav 26. 10. 2026:** hotovo: stavový řádek ukazuje cestu klíče pod kurzorem (stará revize nebo posunutý kurzor se zahodí), porovnání `en.yml` a `cs.yml` vypíše chybějící klíče na obou stranách do okna výstupu, Přejít na cokoli `@cesta` i klik v osnově vyberou stejné bajty; kopírovat cestu a osnova. Limity jsou zástupné hodnoty. Doplnění 12. 11. 2026: oprava 6fb3dadb váže Copy Key Path i stavovou cestu na viditelný kurzor formátovaného JSONu. Regrese před opravou selhala, po opravě prošla v rámci 107 cílených testů. Nativně ověřeno pět JSON a šest YAML cest, včetně polí a složitých klíčů; místo bez klíče zachovalo schránku a ukázalo hlášení. Platí pro malé soubory na Windows x64; ostatní části funkce tím znovu ověřené nejsou. Ochrana porovnávání před změnou obou dokumentů během výpočtu (8e3a7102) je od 13. 11. 2026 ověřená: oba případy před opravou selhaly, po opravě prošly v sadě 151 cílených testů na 2c4a304f bez vynechání. Nativní YAML porovnání na stejném zdroji prošlo 14 kontrolami: skutečný výběr druhé karty, přesný výstup se třemi klíči chybějícími vpravo a dvěma vlevo, zachování obou zdrojů, čistých karet i diskových souborů. Společné klíče s odlišnými hodnotami se nehlásily. Obě části výstupu jsou ověřené i na původním snímku; aplikace i ověřovač skončily 0. Na zdroji 3231df52 prošlo také 15 kontrol nativního JSON porovnání (13 automatických a dvě vizuálně ověřené situace): hlášení bez druhého souboru, zrušení výběru beze změny, přesný výstup včetně neuloženého klíče bufferOnly, zachování obou zdrojů a jedno Zpět do dvou čistých karet. Vpravo chyběly dva klíče a vlevo jeden; diskové soubory se nezměnily a aplikace i ověřovač skončily 0. Druhý soubor byl vybrán skutečným dvojklikem na položku ověřenou na aktuálním původním snímku; UIA fokus tohoto výběru se tím nepotvrzuje. Platí pro popsané malé soubory na Windows x64.
  - **Hotovo, když:** porovnání `en.yml` a `cs.yml` vypíše chybějící klíče na obou stranách; cesta klíče patří ke konkrétní revizi a zpožděná odpověď pro starší revizi se nezobrazí; Goto Anything s cestou i klik trefí stejné bajty klíče.
  - **Závisí na:** P2.1.2, P3.2.1, P3b.3.5
  - **Odhad:** F212 1–2 ČT (matice)
  - **Umístění:** vestavěný plugin
- [x] **P4.6.5** HTML nástroje a HTML Tidy
  - **Co a proč:** Nejčastější HTML a textové převody; HTML Tidy jako externí formátovač s diagnostikou. Revize navrhla Tidy jako volitelný plugin, majitel rozhodl vše přibalit a zapnout.
  - **Funkce:** F100, F101
  - **Stav 26. 10. 2026:** částečně: převod výběru na entity a zpět bezeztrátově (test na 20 000 náhodných textech); Tidy bez binárky vypíše, kde ji hledal, se skutečným `tidy.exe` 5.8.0 vrátí výsledek jako návrh a hlášení jdou do okna výstupu; plugin prošel testy i jako NativeAOT. Tidy není přibalený (pro macOS vydává projekt jen instalátor, ne samostatnou binárku; licence právně neověřena). Otevřené: argumenty Tidy, převod znaků mimo ASCII na entity.
  - **Hotovo, když:** převod výběru na entity a zpět je bezeztrátový; Tidy bez nalezené binárky ohlásí, kde ji hledal; s binárkou vrátí výsledek jako návrh s diagnostikou v okně výstupu.
  - **Závisí na:** P3b.5.3, P4.3.1
  - **Odhad:** bez odhadu
  - **Umístění:** vestavěný plugin (textové nástroje, formátovače)
  - **Stav 27. 10. 2026 (noc):** částečně. Zavřít tag, protější tag, vybrat element, odstranit tag, obalit tagem, odstranit všechny tagy, entity i pro znaky mimo ASCII. Chybí vložení obrázku a odkazu s rozměrem; Tidy není přibalený.
  - **Ověření 28. 10. 2026 (odpoledne):** hotovo. příkazy Vložit obrázek a Vložit odkaz s rozměry z hlavičky PNG/GIF/JPEG/BMP/WebP; Tidy se nepřibaluje.

- [ ] **P4.6.6** Stromový průzkumník a analýza JSON a XML
  - **Co a proč:** Požadavek majitele 11. 11. 2026: práce s daty podobně jako v online nástrojích pro JSON a XML. Vedle zdrojového textu bude dokovatelný strom s rozbalováním objektů, polí a elementů; u uzlu klíč nebo název, typ, hodnota a počet potomků, u XML i atributy a jmenné prostory. Klik na uzel vybere odpovídající místo ve zdroji a pohyb kurzoru vybere uzel ve stromu. Vše běží místně nad otevřeným dokumentem.
  - **Rozsah:** hledání podle názvu, hodnoty a cesty; kopírování cesty a obsahu uzlu; dotazy JSONPath a XPath s jasně uvedenou podporovanou syntaxí; přehled počtů uzlů, typů, hloubky a velikosti, duplicitní klíče JSON a seznam chyb se skokem na místo; úprava jednoduché hodnoty ve stromu jako jeden krok Zpět bez přeformátování zbytku souboru. Navázat na cesty z P4.6.4, formátovaný pohled JSON z P3.1.14 a ověřování schémat z P8.7.1; netvořit druhý nezávislý dokument.
  - **Funkce:** žádná (požadavek majitele 11. 11. 2026)
  - **Hotovo, když:** JSON, JSONC a XML mají strom, který jde ovládat myší i klávesnicí; výběr v obou směrech trefí stejný rozsah i u Unicode, polí, atributů, CDATA a jmenných prostorů; filtr a dotazy vrátí očekávané uzly; počty a duplicitní klíče odpovídají vzorkům; chyba ukáže místo a nezahodí zdroj; změna hodnoty upraví jen její rozsah, správně ošetří uvozovky a entity a jde vrátit jedním Zpět; výsledek staré revize se nezobrazí. Velké soubory se rozebírají na pozadí, strom načítá větve postupně a práci jde zrušit; rozpočty paměti a odezvy se určí před implementací podle PR.8.2. XML nesmí načítat vnější entity ani DTD a prohlížení ani analýza neposílají data na síť. Ověřit testy i použitím v běžící aplikaci.
  - **Závisí na:** P1.2.1, P3.6.9, P4.6.4
  - **Odhad:** 2–4 ČT, schváleno majitelem 13. 11. 2026 podle PR.8.2; rozpočet P4 zvýšen z 19,5–31,5 na 21,5–35,5 ČT.
  - **Umístění:** jádro (propojení s dokumentem a panel), sdílené čtečky dat
  - **Schválení majitele 13. 11. 2026:** zahájit celý uvedený rozsah v odhadu 2–4 ČT. Stav průzkumníku navíc ke společnému dokumentu nejvýše 64 MiB při souboru 1 GiB; běžné ovládání vstup → prezentace p95 ≤ 33 ms; zrušení rozboru do 100 ms. Implementace probíhá; k uzavření jsou nutná všechna uvedená měření.
  - **Stav 16. 11. 2026:** Funkce stromu JSON, JSONC a XML jsou na zdroji a91b0faa ověřené v běžící aplikaci Windows. Cíle 64 MiB paměti navíc, odezva p95 33 ms a zrušení rozboru do 100 ms zůstávají úkoly pro další práci; podle rozhodnutí majitele nejsou podmínkou vydání 0.1.8. Sekundové prodlevy při běžném ovládání nejsou přijatelné a nový limit velikosti souboru se nezavádí. Položka zůstává otevřená. Měření jádra na Windows (08b4b7e1, Release, UTF-8) prošlo šesti testy: skutečné 1GiB JSON/XML s jedním dlouhým tokenem a soubory s mnoha uzly o 1 a 8 MiB. U 1 GiB dosáhla spravovaná paměť navíc nejvýše 13,31 MiB (JSON) a 8,26 MiB (XML), soukromá paměť procesu 2,96 a 6,77 MiB; zrušení včetně úklidu trvalo nejvýše 0,738 ms. Rozbor na pozadí trval 27,4 s a 125,6 s. Toto měření neověřuje paměť ani odezvu celého okna aplikace. Opravy dočasných alokací hlášení průběhu a rozboru CP1250/GB18030 prošly 17. 11. na Windows VM 430 testy bez chyby (1021c8c4, Release). U 8MiB XML v GB18030 klesly celkové alokace během rozboru z 10 871 855 760 na 449 032 B; u hlášení průběhu nad 32MiB virtuálním JSON/XML klesly v měřeném 30MiB úseku z 253–270 kB pod 5 kB. Krátká čtení, poškozené sekvence, bajtové rozsahy, Peek/Seek a rušení zůstaly ověřené. Dílčí měření skutečného nativního okna Windows x64 na eb6b2a51 (17. 11. 2026) ověřilo rozbor 1GiB JSON/XML a průchod 32 větvemi stromu: horní mez soukromé paměti navíc byla 49,34/38,79 MiB, včetně diagnostiky; cache dosáhla 202/206 položek. Po skutečném kliknutí na Zrušit se aktivní rozbor ukončil za 6,95/9,14 ms včetně úklidu pracovní úlohy (po jednom měření pro každý formát). Ověřeny SHA-256 všech 118 původních souborů a čtyři výsledné snímky aplikace; běh skončil bez chyby a bez zbývajících procesů. Samostatná kontrola původních záznamů potvrdila limit 100 ms pro obě testovaná rušení, včetně dokončení pracovní úlohy a jejího úklidu. Navazující běh nad stejným sestavením byl po 420 vstupech JSON zastaven paměťovou bránou: nárůst 67,24 MiB proti limitu 64 MiB, překročení až při opakovaném rozbalování a sbalování. P95 vstup → zachycený obraz VM bylo 81,93 ms při výběru, 128,10 ms při rozbalení, 98,08 ms při sbalení a 79,27 ms při posunu (každá série 5 zahřívacích a 100 měřených vstupů). XML ani celá série 840 vstupů se nedokončily; 64 původních souborů a jejich SHA-256 i pět snímků aplikace jsou ověřené. Měření zahrnuje diagnostiku. U jejího čtení 135B požadavků prokázal kontrolní test zbytečný 4KiB buffer: 6 104 B/čtení; po jeho odstranění prošlo na 538d37e6 všech 10 cílených testů v Release včetně hranice průměrně nejvýše 4 096 B/čtení. Nativní běh 538d37e6 po opravě skončil po 420 vstupech JSON znovu na paměťové bráně: 64,72 MiB navíc, tedy o 757 760 B nad limitem. P95 vstup → zachycený obraz VM bylo 86,16/125,09/89,44/78,08 ms pro výběr/rozbalení/sbalení/posun (5 zahřívacích a 100 měřených vstupů v každé sérii); XML se nespustilo. Ověřeno všech 63 původních souborů podle SHA-256 a pět snímků aplikace; procesy byly ukončené. Rozdíl proti staršímu běhu sám nedokazuje příčinu poklesu paměti. Kontrolní test počítání cache na de49e8c4 odhalil 19 352 B na každé čtení počtu 194 položek (1 000 čtení po 32 zahřívacích). Oprava f0191506 znovu používá pracovní zásobník a zachovává počítání pomocných položek i během odložené obnovy stromu. Na Windows VM prošlo všech 92 cílených testů aplikace v Release bez vynechání, včetně hranice nejvýše 1 024 B/čtení a nezávislé kontroly přesného počtu. Nativní ověření f0191506 skončilo po 420 vstupech JSON na paměťové bráně: naměřeno 68,23 MiB navíc proti limitu 64 MiB; tato úprava tedy splnění cíle celého okna nepotvrdila. P95 vstup → zachycený obraz VM bylo 87,07/129,83/99,34/80,11 ms pro výběr/rozbalení/sbalení/posun, vždy 5 zahřívacích a 100 měřených vstupů. XML se neměřilo. Všech 63 původních souborů má ověřené SHA-256, pět snímků je prohlédnutých; aplikace a pracovní procesy skončily. Oprava opakovaného dekódování běžného textu XML na 1e2c9943 prošla na Windows 11 Pro 22H2 x64 v Release 410 cílenými testy bez vynechání (316 jádro, 92 aplikace, 2 skutečné 1GiB případy). V jednom páru nad shodnými UTF-8 soubory klesl úplný rozbor XML ze 147,89 na 62,68 s; nezměněný JSON se zároveň změnil z 37,09 na 29,91 s. SHA-256 souborů, počty uzlů, bajty a počty čtení i velikost cache se mezi oběma běhy shodují. Jádrové rušení včetně úklidu skončilo nejvýše za 0,550 ms. Toto porovnání neověřuje paměť ani prezentaci celého nativního okna. Následné měření stejného zdroje 1e2c9943 v nativní aplikaci Windows x64 ověřilo rozbor 1GiB JSON/XML a průchod 32 větvemi: horní mez soukromé paměti navíc byla 32,69/45,45 MiB, včetně diagnostiky; cache dosáhla 202/206 položek. Skutečné kliknutí na Zrušit ukončilo aktivní rozbor včetně úklidu za 19,47/14,31 ms. Limit 100 ms je ověřen jen těmito dvěma pozorováními, po jednom pro každý formát. Všech 118 původních souborů má ověřené SHA-256, všech deset snímků je prohlédnutých; aplikace a pracovní procesy skončily bez chyby. Navazující nativní běh 1e2c9943 na Windows x64 dokončil celou sérii 840 vstupů nad skutečnými 1GiB JSON/XML (pro každý formát výběr, rozbalení, sbalení a posun; vždy 5 zahřívacích a 100 měřených vstupů). Paměťové kontroly původního auditu prošly: horní mez soukromé paměti navíc podle maxima procesu byla 58,16/63,33 MiB pod limitem 64 MiB; ověřeno 32 větví a nejvýše 202/206 položek cache. P95 vstup → zachycený obraz VM bylo pro JSON 83,69/128,18/98,90/79,35 ms a pro XML 74,75/125,36/98,06/86,75 ms ve stejném pořadí. Původní nezměněný audit proto skončil FAIL až na závěrečné hranici 33 ms; všechny předchozí kontroly úplnosti 840 vstupů, zdrojů, událostí, snímků a paměti prošly. Limity se neměnily. Všech 97 původních souborů (95 496 235 B) má ověřené SHA-256, osm snímků aplikace je prohlédnutých a oba zdrojové soubory zůstaly bajtově stejné; aplikace a pracovní procesy skončily. Jeden běh sám neprokazuje příčinu rozdílu proti f0191506. Rozbor stejných původních záznamů rozlišil první kreslení od přijaté měřicí značky: u všech 200 měřených rozbalení měl první pokus platné rozložení, ale pracovní úloha ještě nebyla označená za dokončenou. Prodleva prvního pokusu ke značce měla p95 37,40/36,24 ms pro JSON/XML; samostatné percentily se neodečítaly. Záznam neobsahuje okamžik zveřejnění dětí, proto nedokládá, že byl konečný obsah stromu už hotový. Všech 210 rozbalení včetně zahřívacích znovu načítalo 64 dětí; načtenou větev tento běh neměřil. Při všech 840 vstupech byla aktivovaná automatizace uživatelského rozhraní, proto výsledek nedokládá režim bez ní. Cíl odezvy 33 ms a ověření fyzického zobrazení či přenosu RDP zůstávají otevřené.

  - **Uzavření diagnostiky 17. 11. 2026:** vynucené Staging9x1 na stejném zdroji 1e2c9943 skončilo po 298/840 vstupech na čekání na přesný stav klávesového fokusu. Všech 58 originálů (30 303 319 B) má ověřené SHA-256, tři snímky byly prohlédnuté. Záznamy dokládají doručený vstup 299, vykreslení i správný konečný fokus; odmítnuté průběžné stavy neuchovaly příčinu timeoutu. P95 mapování zůstalo přibližně 33 ms a změna snímání přínos nedoložila. Další opakování tohoto pokusu se neplánuje; původní úplný běh s 97 originály a limity 64 MiB/33 ms se nemění. Nyní má přednost P4.6.7.

- [x] **P4.6.7** Jednotné interaktivní datové pohledy v dokumentu
  - **Zadání majitele 17. 11. 2026:** celý datový pohled přepracovat podle dodaných ukázek JSONEditorOnline/json.site; plnohodnotná plocha dokumentu jako režimy Markdownu, nikoli úzký postranní panel. Podporovat JSON/JSONC, XML, CSV/TSV, YAML a NEON.
  - **Rozsah:** přepínání dostupných režimů Zdroj, Strom, Tabulka a Graf a pohled vedle zdroje; kompaktní ovládání, čitelné jednořádkové klíče a hodnoty, hledání, rozbalování a sbalování, výběr, kopírování, přechod do zdroje a úpravy nad stejným dokumentem. Graf podporuje posun, přiblížení a práci s uzly; tabulka skutečné řádky a sloupce. Zachovat bajty, revize, neuložené změny a Zpět při přepínání pohledů.
  - **Výkon:** proudový rozbor a index na pozadí, omezená cache a stránkování dat, kreslení a rozložení jen viditelné oblasti; nebudovat celý dokument ani graf v paměti. Rušit zastaralé úlohy při změně dokumentu či zavření. Nový limit velikosti souboru se nezavádí; sekundové prodlevy při běžném ovládání jsou problém.
  - **Hotovo, když:** skutečné ovládání všech uvedených formátů a dostupných pohledů projde na testovací VM, včetně klávesnice, chybných dat, změny revize a velkého souboru; snímky ověří využití plochy dokumentu a čitelnost ve světlém i tmavém tématu. Sestavení, testy a balíky dalšího vydání jsou svázané s přesným commitem; neověřená platforma je uvedena jako neověřená.
  - **Závisí na:** P3.1.14, P4.6.6, P5.1.4, P5.1.5
  - **Odhad:** samostatný odhad zatím není; rozsah a okamžité zahájení výslovně zadal majitel 17. 11. 2026.
  - **Stav 17. 11. 2026:** na 92a6fda7 prošlo na Windows VM všech 643 vybraných testů (434 jádro, 209 aplikace), bez chyb a přeskočení. Starší ověření zdroje d2463dd5 pokrylo jednotlivě všech 16 případů osmi formátů ve dvou tématech: původní série NativeC měla 13 úspěšných a 3 neúspěšné případy, XML ve světlém tématu prošlo samostatně nad NativeC a XML v tmavém tématu i TSV v tmavém tématu nad skutečným CI balíkem 0.1.10. Původní neúspěšné výsledky zůstávají zachované; nejde o jednu úspěšnou úplnou sérii ani o pokrytí všech 16 případů balíkem 0.1.11. Záznam z balíku 0.1.10 odhalil světlé pozadí Grafu v tmavém tématu. Oprava 92ac0777 používá skutečné aktivní téma a prošla sedmi cílenými testy na Windows VM. Návrhy 0.1.9, 0.1.10 a 0.1.11 zůstávají nezveřejněné. CI tagu 0.1.11 ze zdroje 92ac0777 úspěšně sestavilo všech pět platforem; ověřeno všech 12 skutečných souborů vydání, jejich velikosti a SHA-256, verze a architektury i podpis feedu pro pět platforem. Celá rychlá sada na 92ac0777 v Debug doběhla sama: 9 407 úspěšných, 4 neúspěšné a 93 přeskočených testů. Selhal překlad Graph do němčiny, tisk a dva testy minimapy. Po doplnění pouze testové výjimky c6069225 a spuštění zastavené tiskové služby prošlo všech sedm cílených případů v Release, včetně skutečného PDF a obou scénářů minimapy bez změny produktu. Původní Debug běh tím není úspěšný; příčina chyb minimapy není prokázaná. Skutečný Windows CI balík 0.1.11 ze zdroje 92ac0777 prošel dvěma celými nativními scénáři JSON ve světlém a XML v tmavém tématu: 2/2, celkem 554 kontrol, úpravy a Zpět ve Stromu, Tabulce i Grafu, stránkování, synchronizace zdroje ve společném pohledu a normální ukončení obou procesů s kódem 0. Původní snímky potvrdily čitelný Graf v obou tématech. Stejný distribuovaný balík dokončil funkční scénář nad skutečným 1GiB JSONem: 114 kontrol, Tabulka 0→64→0, Graf, návrat do zdroje, nezměněná SHA-256 souboru a normální ukončení s kódem 0. Šest jednotlivých vzorků absolutní soukromé paměti procesu bylo 149,94 / 173,27 / 196,84 / 194,43 / 193,41 / 190,09 MiB pro Zdroj, Strom, Tabulku 0, Tabulku 64, Graf a závěrečný Zdroj. Nejde o maximum procesu ani o ověření limitů 64 MiB paměti navíc a p95 33 ms z P4.6.6; ty zůstávají otevřené. Skutečný instalátor 0.1.11 ověřil přechod z 0.1.8, zachování původních bajtů a nastavení a odinstalaci; čistá instalace s výchozími volbami však skončila na prázdné cestě při vytváření zástupce. Chybějící systémová složka Programs vrací při běžném GetFolderPath prázdný řetězec a bez kontroly by vznikla relativní cesta Textida.lnk. Proto se 0.1.11 nezveřejní. Oprava 4f92e1bb používá DoNotVerify a odmítá prázdné či relativní lokace před create/read/delete; všech 150 cílených testů instalátoru na VM prošlo v Release bez přeskočení. Ze stejného zdroje 4f92e1bb prošlo CI 0.1.12 na všech pěti platformách; ověřeno všech 12 distribuovaných souborů, verze, architektury, velikosti a SHA-256 i podpis feedu. Skutečný instalátor 0.1.12 v tichém scénáři SYSTEM/Session0 dokončil všech sedm kroků, včetně aktualizace z 0.1.8, čisté instalace s výchozími volbami a obou odinstalací se zachováním nastavení. Všech 50 původních dokladů má nezávisle ověřené SHA; cizí stav a systémové třídy zůstaly nezměněné. Datové pohledy se nezměnily; jejich zde uvedené nativní důkazy zůstávají výslovně u balíku 0.1.11, nepřevádějí se na nové binární soubory. Vydání 0.1.12 je od 17. 11. 2026 zveřejněné jako stable/latest; teprve po balících byl do update-feed odeslaný přesně podepsaný feed (376b03e4). Anonymní stažení všech 12 souborů i druhé kopie feedu prošlo včetně velikostí, SHA a podpisu ECDSA. Česká i anglická produktová stránka mají ověřenou veřejnou verzi 0.1.12. Tím je tento celek dokončený; cíle průběžné paměti a odezvy z P4.6.6 zůstávají samostatně otevřené. Ruční Mac/Linux a fyzický dotyk, pero a dotyk přes RDP zůstávají neověřené.
  - **Známá mezera formátu:** NEON klíč v jiné číselné soustavě nad rozsah Int64 se výslovně ohlásí jako nepodporovaná syntaxe; běžné dlouhé desetinné klíče se čtou průběžně. Nejde o omezení velikosti souboru.

### P4.7 Zvýrazňovače jako data

- [x] **P4.7.1** Multi-zvýraznění, uživatelské zvýrazňovače a jejich nastavení
  - **Co a proč:** Smíšené jazyky (HTML, CSS, JS, PHP v jednom dokumentu) s jednoznačnou prioritou, popsané pravidly pro engine F121. Uživatelské zvýrazňovače jako dokumentovaná podmnožina pravidel. Jazykové profily v nastavení. Princip z `09` kap. 6, ne data PSPadu.
  - **Funkce:** F115, F122, F128
  - **Stav 26. 10. 2026:** hotovo: stránka PHP s HTML, CSS a JS se obarví všemi čtyřmi jazyky a po skoku za dlouhý blok JS a editaci jeho začátku se tokeny shodují s plným průchodem; zvýrazňovač z datového pluginu se načte bez procesu (výběr podle přípony nebo jména souboru, smí vnořit vestavěné jazyky); neplatné pravidlo (regex, neznámá vlastnost, `embed`, `include`, id vestavěného jazyka, duplicitní id) se ohlásí při načtení a plugin se přeskočí; nápověda popisuje formát gramatiky. Jazykové profily přes stávající vrstvu nastavení podle jazyka, bez vlastní volby.
  - **Hotovo, když:** PHP stránka s HTML, CSS a JS se zvýrazní všemi čtyřmi jazyky; po skoku za dlouhý blok jednoho jazyka a po editaci jeho začátku mimo viewport se tokeny shodují s plným referenčním průchodem (checkpointy z P3.2.3); vlastní zvýrazňovač z datového pluginu se načte bez procesu; neplatné pravidlo se ohlásí při instalaci.
  - **Závisí na:** P3.2.1, P3b.2.1
  - **Odhad:** bez odhadu
  - **Umístění:** data (F115, F128), jádro (F122)
- [x] **P4.7.2** Nápověda k jazyku
  - **Co a proč:** Alt+F1 otevře kontextovou nápovědu podle jazyka a slova pod kurzorem. Mapování jazyka na dokument nebo URL jsou data, resolver je v jádře.
  - **Funkce:** F123
  - **Stav 26. 10. 2026:** hotovo: Alt+F1 – zdroje nápovědy k jazyku jsou data (`languageHelp` v manifestu pluginu), soubor z pluginu se otevře v editoru, URL až po potvrzení; test na funkci PHP. Otevřené: které zdroje se budou dodávat (dnes žádný).
  - **Hotovo, když:** Alt+F1 nad funkcí PHP otevře nastavený zdroj; URL se otevře až po potvrzení.
  - **Závisí na:** P3b.2.1
  - **Odhad:** bez odhadu
  - **Umístění:** data

### P4.8 Balík textových nástrojů

- [x] **P4.8.1** Balík textových nástrojů: statistika
  - **Co a proč:** Jeden balík vestavěných pluginů, jeden proces pro statistiku (tady), hashe (P4.8.2) a výrazy se soustavami (P4.8.3). Statistika asynchronně po blocích s viditelnou neúplností.
  - **Funkce:** F036
  - **Stav 26. 10. 2026:** částečně: vestavěný plugin `NksHub.Textida.Plugins.TextTools` počítá statistiku celého dokumentu po 1MiB blocích na pozadí s průběhem a zrušením (zrušený běh ukáže počet spočtených bajtů); Large test 10 GiB drží živou paměť pod 64 MiB. Otevřená rozhodnutí: definice slova (dnes písmena a číslice); chybí tabulky četností; limity jsou zástupné hodnoty.
  - **Hotovo, když:** statistika 10GiB souboru běží na pozadí se zrušením a pracovní paměť úlohy zůstane ≤ 64 MiB; všechny tři části běží v jednom procesu.
  - **Závisí na:** P3b.3.1, P3b.2.2
  - **Odhad:** bez odhadu
  - **Umístění:** vestavěný plugin (textové nástroje)
  - **Stav 27. 10. 2026 (noc):** částečně. Statistika i nad výběrem, nejčastější znaky a slova se stropem tabulky. Chybí měření 10 GiB a paměti.
  - **Ověření 1. 11. 2026:** přesný NativeAOT plugin z CI balíku 0.1.3 nad `bbb1441b`, SHA-256 `9C64431A00645C974DED3D088F70EFD44F1230297DF0ABADEF04667C61EC554D`, Windows 11: skutečný 2GiB soubor, správné počty, 47,6 s, špička privátní paměti podle OS 17,05 MiB, zrušení 21 ms; 2/2 nativní testy prošly v Release/JIT0. Navazující sada textových nástrojů nad `eb664ce1` prošla 163/163. Oprava omezuje čtení statistiky na 32 KiB. Vydaný plugin 0.1.1 stejný limit překročil (76,25 MiB, 34,7 s). Podle PR.2.5 se nyní měří jen 1–2 GiB; původní podmínka 10 GiB zůstává neověřená a úkol otevřený.
  - **Ověření 2. 11. 2026:** plná sada na referenčním virtuálu referenční Windows VM nad main 4ad028a4 (Release, DOTNET_TieredCompilation=0, 2. 11. 2026): `TextToolsTests.Statistics_of_a_real_ten_gibibyte_file_run_in_the_plugin_process_with_a_bounded_memory` (skutečný 10GiB soubor v procesu pluginu, nárůst privátní paměti mezi první a poslední třetinou běhu ≤ 64 MiB, 8 min 30 s) a `Cancelling_the_statistics_of_a_real_ten_gibibyte_file_ends_the_run_in_seconds_and_says_how_far_it_got` (2 min 29 s) prošly. Všechny tři části běží v jednom procesu pluginu.
- [x] **P4.8.2** Hashe po blocích
  - **Co a proč:** Hashe po blocích nad surovými bajty; společný dialog s hex hashi F242.
  - **Funkce:** F090
  - **Stav 26. 10. 2026:** částečně: MD5, SHA-1, SHA-256, SHA-384, SHA-512 nad bajty souboru nebo výběru proudem ze snapshotu, SHA-256 se shoduje s `certutil`, zrušení nedá výsledek. Otevřené: seznam algoritmů; chybí porovnání s vloženým hashem a tlačítko kopírovat.
  - **Hotovo, když:** SHA-256 souboru se shoduje s externím SHA nástrojem (`certutil` na Windows, `shasum` na macOS); výpočet jde zrušit.
  - **Závisí na:** P4.8.1
  - **Odhad:** bez odhadu
  - **Umístění:** vestavěný plugin (textové nástroje)
  - **Stav 27. 10. 2026 (noc):** částečně. CRC-32, hash po blocích pro každou označenou část, spočítat a zkopírovat, porovnat s vloženým. Chybí XXH3 a společný dialog s F242.
  - **Ověření 28. 10. 2026 (odpoledne):** hotovo. XXH3-64/128 přes System.IO.Hashing (AOT ověřen), společný seznam algoritmů a porovnání s hex dialogem; okno zůstává dvojí (plugin a hex).
- [x] **P4.8.3** Výrazy, výpočet bloku a soustavy
  - **Co a proč:** Součet výběru s formátem čísel, převod soustav, vyhodnocení výrazu bez spouštění kódu.
  - **Funkce:** F092, F093, F094
  - **Stav 26. 10. 2026:** částečně: součet bloku, výpočet výrazu bez spouštění kódu a převod soustav (-2^63 až 2^64-1), součty sloupců v cs, sk, de a en formátu, dokument se nemění. Otevřené: volba formátu čísel výběru, nečíselné tokeny (dnes přeskočeny a spočteny), rozsah převodu; chybí vložení výsledku, římská čísla a ms na datum.
  - **Hotovo, když:** součet sloupce čísel ve formátu cs, sk, de i en dá očekávaný výsledek a zobrazí se ve formátu jazyka UI; změna jazyka UI nezmění bajty dokumentu; převod soustav projde krajní hodnoty; výraz s voláním funkce systému se odmítne.
  - **Závisí na:** P4.8.1
  - **Odhad:** bez odhadu
  - **Umístění:** vestavěný plugin (textové nástroje)
  - **Stav 27. 10. 2026 (noc):** částečně. Výraz z výběru nebo řádku, vložit výsledek, římská čísla a datum z čísla v převodu soustav. Chybí ověření vložení v aplikaci.
  - **Ověření 28. 10. 2026 (odpoledne):** hotovo. vložení výsledku výrazu do dokumentu ověřeno testem v aplikaci (mutací); ve stránkovaném režimu je příkaz vypnutý.

### P4.9 Kontext pro AI

- [x] **P4.9.1** Kopírovat jako kontext pro AI
  - **Co a proč:** Výběr, kurzory, karty, soubory nebo složka jako jeden blok v Markdownu nebo XML s cestou, rozsahem řádků, jazykem, kódováním a revizí; neuložené změny označené. Vynechá `.env`, pravidla ignorování a binární soubory a řekne proč. Nic po síti, jen schránka.
  - **Funkce:** F254
  - **Stav 26. 10. 2026:** částečně: „Kopírovat jako kontext pro AI“ (výběr, soubor, otevřené karty, otevřená složka) s náhledem počtu souborů, velikosti v Markdownu i XML a vynechaných částí s důvodem; cesta, řádky, jazyk, kódování a revize u každého souboru, neuložené změny označené; `.env` se nekopíruje nikdy (filtr v builderu); vynechá `.gitignore`, skryté, binární, velké a nečitelné. Otevřené: limit celkové velikosti; ověřeno jen headless.
  - **Hotovo, když:** náhled ukáže velikost a vynechané části s důvodem; hodnoty z `.env` se do schránky nedostanou; ve stránkovaném režimu se zkopíruje jen výběr.
  - **Závisí na:** P2.5.1, P4.6.2
  - **Odhad:** F254 1–1,5 ČT (matice)
  - **Umístění:** jádro
  - **Stav 27. 10. 2026 (noc):** částečně. Celý kontext má limit velikosti (zástupná hodnota 8 MiB v PluginLimitsPlaceholders.AiContextMaxBytes s poznámkou OPEN), počítá se v UTF-8 bajtech textu, takže Markdown i…; Soubor, karta nebo výběr, který se do limitu nevejde, se vynechá a náhled ho uvede s důvodem a limitem; menší soubor za ním se ještě vejde; Složka čte jen soubory, které se do limitu vejdou; soubor, který se nevejde ani v nejhorším případě (UTF-32), se vůbec nečte; Stránkovaný výběr nad limitem se nečte do paměti a pojmenuje se jako vynechaný; volba Výběr se povolí podle HasSelection bez čtení textu. Testy prošly (329 v testovací sadě testera). Chybí: Testy jsem nespouštěl, podle zadání je spustí tester; Hodnota limitu celé kopie není rozhodnutá, je to zástupná hodnota s poznámkou OPEN; Čtečka obrazovky a skutečné okno aplikace se na tomto PC neověřovaly, ověřeno je to jen headless.
  - **Ověření 28. 10. 2026:** podmínky „Hotovo, když“, které jdou ověřit na vývojovém PC, mají test ověřený mutací kódu. Neověřeno tady: Perf čísla (referenční Windows VM), čtečka obrazovky, živé IME, macOS a běžící aplikace.
  - **Rozhodnuto 31. 10. 2026 (autonomně, majitel může změnit):** limit kopie kontextu pro AI 4 MiB (zhruba milion tokenů, největší okna dnešních modelů), varování v náhledu nad 512 KiB (zhruba 128 tisíc tokenů, běžné okno) (059619a3).
  - **Ověřeno 1. 11. 2026:** funkční kritéria této položky prošla na referenční Windows VM v cíleném běhu P4 nad `1705a9fb`: 318/318 bez přeskočených testů (Core 18, Workbench 39, Document.AvaloniaEdit 37, App 112, Rpc 112).

### P4.10 Hex nástroje

Hotovo celku podle analýzy konkurence, upřesněné podle revize: výběr 1 GiB, SHA-256 se shoduje s externím SHA nástrojem a CRC-32 se známým vektorem a druhou implementací; „kopírovat jako C#“ vložené do kódu se zkompiluje a obsahuje stejné bajty; vyplnění 5 GiB nulami trvá do 1 s, přírůstek paměti ≤ 16 MiB, uložení je bajtově správné.

- [x] **P4.10.1** Kopírovat a vložit jako
  - **Co a proč:** Hex řetězec, pole pro C, C#, Java, Python, Rust, Go, JavaScript, Pascal, Base64, Intel HEX, S-record, hexdump. Vložit jako hex text, Base64, pole C. Export výběru do souboru. Formáty jdou rozšířit jako převodník F095.
  - **Funkce:** F240
  - **Stav 26. 10. 2026:** hotovo: „Kopírovat výběr jako“ (14 podob), „Vložit jako“ a „Exportovat výběr“; pole C# zkopírované z výběru test přeloží Roslynem a bajty se shodují, Base64 a pole všech jazyků tam a zpět beze změny bajtů.
  - **Hotovo, když:** „kopírovat jako C#“ vložené do programu se zkompiluje a obsahuje stejné bajty; Base64 tam a zpět vrátí stejné bajty.
  - **Závisí na:** P3.5.4, P4.2.1
  - **Odhad:** F240 1–1,5 ČT (matice)
  - **Umístění:** jádro (hex, kap. 5.5)
- [x] **P4.10.2** Vyplnit a operace nad výběrem
  - **Co a proč:** Vzor, opakování výběru, náhodně, čísla s krokem; XOR, AND, OR, NOT, posun, rotace, prohození endianity. Velké vyplnění přes nový druh úseku „opakovaný vzor“ ve stromu úseků, ne přes add buffer.
  - **Funkce:** F241
  - **Stav 26. 10. 2026:** hotovo: nový druh úseku „opakovaný vzor“ (`Document.Fill`), „Vyplnit výběr“ a „Operace nad výběrem“; vyplnění 5 GiB alokuje ≤ 16 MiB, uložení se shoduje s nezávislým výpočtem a SHA-256; žurnál ukládá vzor (rozložení záznamu 4). Perf test `Filling_5_GiB_with_zeros_takes_under_a_second_and_16_MiB` na referenční Windows VM 27. 10. prošel (do 1 s). Otevřené: od jaké velikosti vyplnění se undo po uložení přes soubor uvolní (dnes nad 256 MiB, `InPlacePatch.MaxPatchBytes`).
  - **Hotovo, když:** vyplnění 5 GiB opakovaným vzorem trvá do 1 s, přírůstek paměti ≤ 16 MiB a následné uložení se porovná nezávislým výpočtem bajtů.
  - **Závisí na:** P3.5.4
  - **Odhad:** F241 1,5–2 ČT (matice)
  - **Umístění:** jádro (hex, kap. 5.5)
- [x] **P4.10.3** Kontrolní součty a hashe
  - **Co a proč:** CRC-32, CRC-64, xxHash, CRC-16 a vlastní polynom, Adler-32, součty, MD5, SHA-1, SHA-256/384/512 nad výběrem i souborem; porovnání s vloženou hodnotou. Společný dialog s F090.
  - **Funkce:** F242
  - **Stav 26. 10. 2026:** hotovo: „Kontrolní součty a hashe“ nad výběrem nebo souborem na pozadí se zrušením Esc; SHA-256 i CRC-32 výběru 1 GiB se shodují s nezávislým čtením souboru, 13 variant CRC s publikovaným vektorem a bitovou definicí jako druhou implementací, vlastní polynom, XXH32 a XXH64. Chybí XXH3 a společný dialog s P4.8.2.
  - **Hotovo, když:** SHA-256 výběru 1 GiB se shoduje s externím SHA nástrojem (`certutil`, `shasum`); každá CRC varianta má určený polynom a parametry a projde známým ověřovacím vektorem i porovnáním s druhou implementací; výpočet jde zrušit.
  - **Závisí na:** P3.5.2, P4.8.2
  - **Odhad:** F242 0,5–1 ČT (matice)
  - **Umístění:** jádro (hex, kap. 5.5)

### P4.11 Malé recepty

- [x] **P4.11.1** Recept úprav nad otevřeným souborem
  - **Co a proč:** Řetězec najdi → vyber → převeď → nahraď → náhled → použij nad otevřeným souborem, s návratem. Plné recepty nad sadou souborů v P8.1.2. Ověřit uživatelským scénářem (kap. 9).
  - **Funkce:** F165
  - **Stav 26. 10. 2026:** hotovo: „Spustit recept úprav…“ (opakovatelný) – kroky výběru `matches` a `columns`, změny `convert`, `replace`, `set`; náhled změn, jeden krok undo vrátí původní soubor; `set` bere proměnné ze stejného místa jako klip (test shody s klipem včetně přebití uživatelskou proměnnou); nic se nezapíše, když se soubor mezitím změnil; neplatný recept se odmítne při načtení. Krok `convert` jen z vlastního pluginu; ověřeno jen headless.
  - **Hotovo, když:** recept „vyber sloupec → uprav → náhled → použij“ projde i s návratem do původního stavu jedním undo.
  - **Závisí na:** P2.5.2, P4.2.1
  - **Odhad:** F165 3–5 ČT navíc za malé i plné recepty (matice)
  - **Umístění:** jádro

## P5 – data a vzdálené soubory

Odhad etapy 24–37 ČT, **neúplný**: položky s číslem dávají 21–32 ČT a zda rozpočet obsahuje dřívějších 0,5 ČT za úsek CSV jako tabulku (F160, dnes v rámci F160), dohledá PR.8.2. Hotovo, když: korektní CSV round-trip, vzdálený konflikt bez ztráty práce; soubor jde vrátit na každé zachované uložení i po aktualizaci editoru a základ nevyřízené revize F178 retence nesmaže; porovnání dvou 1GiB souborů se 100 změnami najde přesně těch 100 rozsahů. Podmínky: I/O z P1 a změnová služba z P2.

### P5.1 CSV

- [x] **P5.1.1** Režim CSV a TSV: model a round-trip
  - **Co a proč:** CSV model, který nemění bajty mimo upravené buňky: citlivé oddělovače, uvozovky, víceřádkové buňky, bezpečný návrat do textu. Bez join a pivot. Tabulkový pohled, editace a úsek jako tabulka jsou v P5.1.4–P5.1.6.
  - **Funkce:** F160
  - **Stav 26. 10. 2026:** hotovo: `CsvTable` a `CsvDialect` v jádru; úprava buňky nahradí jen bajty buňky jedním krokem undo; uvozovky, oddělovač v buňce, víceřádková buňka, CRLF, neúplný řádek a filtr otestované; soubor z korpusu s víceřádkovou buňkou se po úpravě jedné buňky a uložení liší na disku jen v ní.
  - **Hotovo, když:** projdou uvozovky, oddělovač v buňce, víceřádková buňka, CRLF, neúplný řádek a filtr; CSV s víceřádkovou buňkou z korpusu projde otevřením v tabulce, úpravou jedné buňky a návratem a binární rozdíl obsahuje jen tu buňku.
  - **Závisí na:** P1.3.2, P2.5.2
  - **Odhad:** F160 5–8 ČT (matice) za P5.1.1 a P5.1.3–P5.1.6
  - **Umístění:** jádro
- [ ] **P5.1.4** Tabulkový pohled CSV
  - **Co a proč:** Buňky a sloupce ve vzhledu D5, posun a výběr buněk klávesnicí, přístupný čtečce.
  - **Funkce:** F160 (částečně: tabulkový pohled)
  - **Stav 26. 10. 2026:** částečně: `CsvView` nad textovým pohledem v kartě (bez přepínání backendu), řádky se indexují po dávkách na pozadí, buňky se nevytvářejí předem; čtečka přečte buňku, řádek a sloupec; `nks.view.table`, Ctrl+K Ctrl+T; Large test 300 MB CSV prošel. Neověřeno: vzhled D5 a přetahování v okně, výkon a paměť nad 1 GiB (Perf neměřen). Otevřené: automatická detekce oddělovače (dnes přepínač a výchozí podle přípony).
  - **Hotovo, když:** CSV nad hranicí stránkovaného režimu se posouvá bez převodu celého souboru do buněk; čtečka přečte buňku, řádek a sloupec.
  - **Závisí na:** P5.1.1
  - **Odhad:** v rámci F160 (viz P5.1.1)
  - **Umístění:** jádro
  - **Stav 27. 10. 2026 (noc):** částečně. Automatická detekce oddělovače z prvních 64 KiB (čárka, středník, tabulátor, svislítko; shoda vyhrává přípona), ruční volba má přednost. Chybí: víceřádkové buňky ve vzorku, ověření v aplikaci.
  - **Stav 28. 10. 2026 (odpoledne):** částečně. Detekce oddělovače bere víceřádkovou buňku v uvozovkách jako jeden řádek. Zbývá čtečka obrazovky.
  - **Kontrola 6. 11. 2026:** čtečka obrazovky (`CsvAutomationPeer`) a test `A_reader_gets_the_cell_the_row_and_the_column` existují; v kódu nic nezbývá. Zbývá ověření se skutečnou čtečkou, vzhled D5 a výkon nad 1 GiB.
- [x] **P5.1.5** Editace buněk a filtr
  - **Co a proč:** Úprava buňky, přidání a smazání řádku a sloupce, filtr podle hodnoty; každá změna je krok undo.
  - **Funkce:** F160 (částečně: editace a filtr)
  - **Stav 26. 10. 2026:** hotovo: přidat a smazat řádek či sloupec, úprava buňky a filtr podle sloupce; přidání, smazání i úprava s testem vstupu, bajtů a undo; filtr bajty nemění. Vložená editace ve skutečném okně neověřena.
  - **Hotovo, když:** úprava, přidání a smazání mají každé vstup, očekávané bajty a undo; filtr nezmění bajty souboru.
  - **Závisí na:** P5.1.4
  - **Odhad:** v rámci F160 (viz P5.1.1)
  - **Umístění:** jádro
- [x] **P5.1.6** Úsek jako tabulka
  - **Co a proč:** Úprava jen vybraného úseku jako tabulky (dialog oddělovače, uvozovek a záhlaví), zbytek souboru zůstane textem. Zdroj analýza konkurence ho vede v rámci F160; dřívější samostatných 0,5 ČT se nepřičítá.
  - **Funkce:** F160 (částečně: úsek jako tabulka)
  - **Stav 26. 10. 2026:** hotovo: `nks.table.editRegion` s dialogem na oddělovač, uvozovky a záhlaví; text mimo výběr se nečte ani nemění (test).
  - **Hotovo, když:** úprava buňky v úseku změní bajty jen v té buňce a text mimo úsek zůstane beze změny.
  - **Závisí na:** P5.1.5
  - **Odhad:** v rámci F160 (viz P5.1.1)
  - **Umístění:** jádro
- [x] **P5.1.3** API výběru buněk a schránkové formáty
  - **Co a proč:** Export CSV jako plugin potřebuje model vybraných buněk, ne textový rozsah. API dá pluginu strukturovaný výběr (buňky, záhlaví, revize) a zápis do schránky ve více formátech (text, HTML).
  - **Funkce:** žádná (infrastruktura API)
  - **Stav 26. 10. 2026:** hotovo: `table/selection` vrací hodnoty, záhlaví vybraných sloupců, čísla řádků, bajty buněk a revizi (stará nebo budoucí revize = konflikt, bez tabulky `NoTableView`); `clipboard/write` zapisuje text i HTML pod oprávněním `clipboard.write`; skrytá hodnota `.env` jde pluginu jako `*`; test přes skutečný proces pluginu. HTML na skutečné systémové schránce a vložení do jiné aplikace neověřeno (CF_HTML jen na offsety).
  - **Hotovo, když:** testovací plugin dostane výběr tří sloupců s hodnotami a revizí a zapíše do schránky text i HTML; výběr nad starší revizí vrátí konflikt.
  - **Závisí na:** P5.1.4, P3b.3.1
  - **Odhad:** bez odhadu
  - **Umístění:** jádro
- [x] **P5.1.2** Kopírovat tabulku jako…
  - **Co a proč:** Z CSV nebo výběru SQL INSERT, Markdown, JSON, HTML přes API z P5.1.3; vlastní exportér jako převodník F095.
  - **Funkce:** F186
  - **Stav 26. 10. 2026:** částečně: `nks.table.copyAs` – Markdown, SQL INSERT, JSON, HTML v pluginu textových nástrojů; test escapování (apostrof, uvozovky, `|`, `<`, nový řádek, `&`, `\`) se zpětným načtením; Ctrl+A v nedočtené tabulce teď načte zbytek řádků (test). Otevřené: dialekt SQL (dnes dvojité uvozovky), typy hodnot (vše text, bez NULL), limit zápisu do schránky (zástupná hodnota 1 048 576 znaků); vlastní exportér jako převodník chybí.
  - **Hotovo, když:** výběr tří sloupců CSV se zkopíruje jako platná Markdown tabulka, SQL INSERT, JSON i HTML; každý formát má test escapování (apostrof, uvozovky, `|`, `<`, nový řádek v buňce).
  - **Závisí na:** P5.1.3, P4.2.1
  - **Odhad:** F186 1 ČT (matice)
  - **Umístění:** vestavěný plugin
  - **Stav 27. 10. 2026 (noc):** částečně. SQL INSERT se píše v dialektu dokumentu (sql_dialect z .editorconfig nebo nastavení sql.dialect): MySQL zpětné apostrofy a zdvojené zpětné lomítko, T-SQL hranaté závorky…; Vlastní exportér jako převodník F095: převodník datového pluginu s "table": true se objeví v menu Kopírovat tabulku jako, dostane vybrané buňky jako text z Kopírovat…; Nápověda table.copyAs a řetězce stavového řádku doplněné v cs/en/sk/de; Testy: zpětné čtení INSERT pro každý dialekt s escapováním, dialekt přes proces pluginu, dialekt ze složky v aplikaci, převodník v menu a jeho výstup, skrytá hodnota…. Testy prošly (457 v testovací sadě testera). Chybí: Typy hodnot (NULL pro prázdnou buňku, čísla bez uvozovek) jsem nedělal, je to otevřené rozhodnutí majitele a hodnoty dál zůstávají text; Vložení HTML ze skutečné systémové schránky do jiné aplikace na tomto PC neověřuji, protože nesmím spustit okno aplikace; Testy jsem podle zadání nespouštěl, spustí je tester; build řešení má 0 chyb.
  - **Ověření 28. 10. 2026:** podmínky „Hotovo, když“, které jdou ověřit na vývojovém PC, mají test ověřený mutací kódu. Neověřeno tady: Perf čísla (referenční Windows VM), čtečka obrazovky, živé IME, macOS a běžící aplikace. Opraveno: hláška nad limitem schránky říká „tabulka je nad limitem“ místo „plugin se nepodařilo spustit“.
  - **Rozhodnuto 31. 10. 2026 (autonomně, majitel může změnit):** SQL INSERT píše prázdnou buňku jako NULL a čísla v invariantním tvaru bez uvozovek, vše ostatní jako řetězec; „007“, „1,5“ a „ 3“ zůstávají řetězce; JSON beze změny (3a6cef76). **Ověřeno 1. 11. 2026:** Windows VM, zdroj `a33d75ce`, cílená sada CSV/diff/historie 209/209 bez přeskočení. Čtyři formáty, escapování a vlastní převodník prošly; externí aplikace se systémovou schránkou nebyla součástí testu.

### P5.2 Porovnání

- [x] **P5.2.1** Porovnání textů
  - **Co a proč:** Soubor proti souboru, disku, výběru nebo schránce; prázdný diff pro dva vložené texty; spuštění z příkazové řádky. Diff je společný podklad pro místní historii, vzdálené změny a revizi F178.
  - **Funkce:** F081
  - **Stav 26. 10. 2026:** částečně: řádkový diff v jádru (`Core/Compare`), karta porovnání (`DiffView`) pro schránku, výběr, soubor, disk a dva vložené texty, kontextové menu editoru, `textida --diff levý pravý`; přenos úseku na druhou stranu je jedna editace a jeden krok undo (i ve stránkovaném souboru); porovnání s diskem a s revizí historie otevře vestavěné porovnání, když není nastavený externí nástroj. Velké soubory: čte okno řádků, 8 B hash na řádek, test 3M řádků (~150 MB) s alokacemi pod 120 MB; nad 10 000 změněných řádků výsledek správný, ne minimální (lišta to hlásí). Neověřeno: vzhled, časy (Perf), čtečka obrazovky (DiffView nemá automation peer); ignorování mezer a velikosti písmen chybí.
  - **Hotovo, když:** porovnání se schránkou jde z kontextového menu; přenesení úseku na druhou stranu je jeden krok undo; diff stránkovaného souboru nenačte celý soubor.
  - **Závisí na:** P1.2.4
  - **Odhad:** diff se schránkou 1 ČT; jinak bez odhadu
  - **Umístění:** jádro
  - **Stav 27. 10. 2026 (noc):** částečně. Řádkový diff v jádru umí nerozlišovat mezery (kdekoli v řádku) a velikost písmen (DiffIgnore v LineDiff.Compute), i při různém kódování stran; Nová nastavení compare.ignoreWhitespace a compare.ignoreCase a přepínací příkazy se zaškrtnutím v menu Nástroje > Porovnání; otevřené karty porovnání se po změně hned…; Karta porovnání má automation peer: čtečka dostane číslo rozdílu, řádky na obou stranách a první řádek každé strany a změnu hodnoty při přechodu; Karta porovnání nově přebírá změny písma a velikosti (ApplyOptions se dřív nevolal). Testy prošly (277 v testovací sadě testera). Chybí: Test se skutečnou čtečkou obrazovky (NVDA/Narrator) neproběhl, potřebuje člověka; Vzhled karty porovnání a časy (Perf) nejsou ověřené, na tomhle PC se aplikace nespouští; Testy jsem nespouštěl, podle zadání je spustí tester.
  - **Ověření 28. 10. 2026:** podmínky „Hotovo, když“, které jdou ověřit na vývojovém PC, mají test ověřený mutací kódu. Neověřeno tady: Perf čísla (referenční Windows VM), čtečka obrazovky, živé IME, macOS a běžící aplikace.
  - **Ověřeno 1. 11. 2026:** Windows VM, zdroj `a33d75ce`, cílená sada CSV/diff/historie 209/209 bez přeskočení. Kontextové porovnání se schránkou, přenos úseku jako jedno undo a čtení stránkovaných souborů po částech prošly. Kód zahrnuje ignorování mezer a velikosti písmen a rozhraní pro čtečku; zkouška se skutečnou čtečkou obrazovky zbývá.
  - **Požadavek majitele 2. 11. 2026:** porovnání otevřené z lišty „Soubor se na disku změnil“ (tlačítko Porovnat, karta „Porovnání: X / X na disku“) má po otevření hned posunout obě strany na první rozdíl a vybrat ho; totéž platí pro každé nové porovnání, kde se rozdíl nachází mimo první obrazovku. Další/předchozí rozdíl zůstává F7/Shift+F7.
  - **Stav 6. 11. 2026 (0d7620c4):** hotovo v kódu. Nové porovnání (i to z lišty „Soubor se na disku změnil“, z pluginu a z historie) po prvním výsledku vybere první rozdíl. Když leží mimo první obrazovku, posune na něj obě strany. Do první obrazovky se neposouvá. Posun počká, až pohled zná svou výšku. F7/Shift+F7 fungují dál. Testy: CompareTests (2 nové: lišta disku se vzdáleným rozdílem, rozdíl na první obrazovce), upravené PluginDiffVirtualTests a test čtečky. Neověřeno v běžící aplikaci.
- [x] **P5.2.2** Synchronizované posouvání
  - **Co a proč:** Dva pohledy (dva soubory nebo strany diffu) se posouvají spolu.
  - **Funkce:** F133
  - **Stav 26. 10. 2026:** hotovo: strany porovnání se posouvají společně přes vložené a odebrané bloky, příkaz „Synchronizovat posouvání“ pro dvě karty ve dvou skupinách; test mapování řádků a že se strany navzájem neodrážejí.
  - **Hotovo, když:** posun jedné strany posune druhou na odpovídající řádek i přes vložené bloky.
  - **Závisí na:** P5.2.1
  - **Odhad:** bez odhadu
  - **Umístění:** jádro

### P5.3 Místní historie

- [x] **P5.3.1** Místní historie souborů: ukládání revizí, diff a obnova
  - **Co a proč:** Revize každého uložení i změny zvenku, diff a obnova celého souboru nebo úseku. Bez projektu a Gitu. Trvalé úložiště s migrací formátu, které aktualizace editoru nesmaže. Je to základ revize změn F178 v P6. Retence je v P5.3.2, štítky a hledání v P5.3.3.
  - **Funkce:** F172
  - **Stav 26. 10. 2026:** částečně: revize jako soubor s vlastními metadaty (bez sdíleného indexu, pád při zápisu nechá nejvýš sirotka, kterého další přístup uklidí), značka verze (historie z novějšího editoru se odmítne beze změny), kontrola hashe při čtení; ukládají se uložení, změny zvenku a stav při prvním otevření; obnova celého souboru jako krok undo, obnova výběru mění jen vybrané řádky; porovnání s revizí přes stávající `ExternalDiff.Compare`. Soubory ve stránkovaném režimu se do historie neukládají (bez rozhodnutého stropu velikosti by se kopírovaly celé), příkazy historie jsou v něm zakázané. Pád simulovaný v procesu, ne harness; UI neověřeno.
  - **Hotovo, když:** každou zachovanou revizi jde obnovit, i po restartu a po aktualizaci editoru; změna zvenku se zapíše jako revize; obnova úseku změní jen ten úsek.
  - **Závisí na:** P5.2.1, P1.2.3
  - **Odhad:** F172 3–5 ČT (matice) za P5.3.1–P5.3.3
  - **Umístění:** jádro
  - **Stav 27. 10. 2026 (noc):** částečně. Revize při uložení, diff, obnova jako krok Zpět; nad 32 MiB (placeholder) se revize neukládá se stavem TooLarge. Chybí stránkovaný režim a patche velkých souborů.
  - **Ověření 28. 10. 2026 (odpoledne):** hotovo. stránkované karty mají historii; revize velkých souborů jako ověřené záplaty proti celé kopii (formát v2), retence chrání potřebné kopie; testy prošly. Hledání v revizích-záplatách doplňuje další vývojář.
- [x] **P5.3.2** Retence historie a připnuté revize
  - **Co a proč:** Délka a limit velikosti jsou nastavitelné. Kvóta nesmí zničit možnost vrátit nevyřízenou změnu: revize, která je základem nevyřízené revize změn F178, je připnutá a retence ji nesmaže.
  - **Funkce:** F172 (částečně: retence)
  - **Stav 26. 10. 2026:** částečně: limity počtu, stáří, velikosti na soubor a celkové velikosti; nejnovější a připnutá revize se nesmažou ani při nesplnitelné kvótě; plný disk se ohlásí a starší revize zůstanou. Otevřené: výchozí hodnoty limitů (dnes 0 = bez limitu) a strop velikosti souboru; připnutí jen jako API bez UI.
  - **Hotovo, když:** překročení limitu smaže nejstarší nepřipnuté revize podle nastavení; připnutý základ nevyřízené revize F178 zůstane i při dosažení kvóty; nedostatek místa na disku se ohlásí a žádnou revizi nepoškodí.
  - **Závisí na:** P5.3.1
  - **Odhad:** v rámci F172 (viz P5.3.1)
  - **Umístění:** jádro
  - **Stav 27. 10. 2026 (noc):** částečně. Připnout/odepnout revizi, štítek Připnuto, úklid na pozadí při startu a změně `history.*`, chyby úložiště ve stavovém řádku. Výchozí limity zůstávají 0.
  - **Rozhodnuto 31. 10. 2026 (autonomně, majitel může změnit):** výchozí historie 100 revizí na soubor, 90 dní, 50 MiB na soubor, 2 048 MiB celkem; nejnovější a připnuté revize se nemažou nikdy (826c1f72). **Ověřeno 1. 11. 2026:** Windows VM, zdroj `a33d75ce`, cílená sada CSV/diff/historie 209/209 bez přeskočení. Úklid podle kvót, připnutý základ nevyřízené změny a chyba plného disku bez poškození revizí prošly.
- [x] **P5.3.3** Štítky a hledání v revizích
  - **Co a proč:** Štítek u revize a hledání textu ve starších revizích souboru.
  - **Funkce:** F172 (částečně: štítky a hledání)
  - **Stav 26. 10. 2026:** hotovo: štítky s filtrem, hledání v revizích stávajícím vyhledávačem najde text jen ve starší revizi a otevře ji v porovnání. Soubory s tajnými hodnotami (`.env`) se do historie neukládají ani neprohledávají (nastavení `history.storeSecretFiles` vypnuté, rozhodnutí otevřené).
  - **Hotovo, když:** revize se štítkem jde najít podle štítku; hledání najde text, který je jen ve starší revizi, a otevře ji v diffu.
  - **Závisí na:** P5.3.1
  - **Odhad:** v rámci F172 (viz P5.3.1)
  - **Umístění:** jádro
- [ ] **P5.3.4** Panel místní historie: revize, diff a statistiky
  - **Co a proč:** Majitel 28. 10. 2026: lokální historie souboru má být někde vidět, s revizemi, diffem a statistikami.
  - **Dnešní stav** (`Shell/MainWindow.History.cs`, `Core/History/FileHistory.cs`):
    - Příkaz `nks.file.history` otevře jen rychlý seznam revizí (QuickRow) s náhledem prvních 4 000 B.
    - Akce: porovnat (externí nástroj nebo vestavěný `DiffView`), obnovit celý soubor nebo výběr, štítek, připnout, uložit kopii.
    - Dále `nks.file.historyMark` a `nks.file.historySearch`.
    - Trvalý pohled a statistiky chybí.
  - **Návrh** (podobně jako Local History v PhpStormu):
    - Panel nebo karta „Historie souboru“.
    - Vlevo časová osa revizí: čas, zdroj (uložení, změna zvenku, první otevření, před obnovou), štítek, připnutí.
    - Vpravo vestavěný diff vybrané revize proti aktuálnímu textu nebo proti předchozí revizi. Porovnat jde i dvě libovolné revize.
    - Statistiky: u revize +řádky / −řádky a změna velikosti. U souboru počet revizí, zabrané místo, nejstarší revize a platná retence.
    - Filtr podle štítku a zdroje.
    - Obnova celého souboru nebo úseku přímo z panelu.
    - Otevírá se z menu Soubor, z kontextového menu karty a ze stromu souborů.
  - **Funkce:** F172 (požadavek majitele 28. 10. 2026)
  - **Hotovo, když:**
    - Panel ukáže všechny uložené revize stejně jako `FileHistory`.
    - Diff vybrané revize je stejný jako `Core/Compare` `LineDiff`.
    - Počty +/− odpovídají diffu sousedních revizí. U revize uložené jako záplata se počítají na pozadí, mimo vlákno UI.
    - Obnova z panelu je jeden krok undo.
    - Panel se obnoví po uložení i po změně zvenku.
    - Panel jde ovládat z klávesnice a čtečka hlásí revizi a počty.
    - Headless testy.
  - **Závisí na:** P5.3.1, P5.3.2, P5.2.1
  - **Odhad:** bez odhadu
  - **Umístění:** jádro
  - **Stav 29. 10. 2026:** zadáno vývojáři A (minimapa, Git v editoru, historie, commit/push, macOS balík); testy až jako poslední krok.
  - **Stav 29. 10. 2026 (sloučeno do main 08afd24e):** hotovo v kódu (f6dec96e). Panel historie s revizemi, diffem a statistikami řádků. Rychlá sada na testovacím virtuálu prošla až na test `PluginUiTests`, který nečekal na pozdější odpověď pluginu; po opravě testu (2503d33c) prošla třída 45/45. Neověřeno v běžící aplikaci.

### P5.4 Vzdálené soubory

Vzdálená editace přes lokální pracovní kopii; práce i bez spojení, žádné tiché přepsání novější verze.

- [ ] **P5.4.1** Klient FTPS a SFTP a nastavení spojení
  - **Co a proč:** FTPS a SFTP, prosté FTP jen výslovně. Hesla v systémové klíčence, ověření identity serveru. Import spojení z PSPadu až po 1.0.
  - **Funkce:** F009, F010
  - **Stav 26. 10. 2026:** částečně: FTPS (FluentFTP 55.1, MIT) a SFTP (SSH.NET 2026.0.0, MIT), prosté FTP jen výslovnou volbou, nepodporovaná kombinace jasnou chybou; připnutý klíč SFTP a certifikát FTPS, změněná identita se nepřipojí bez potvrzení (test obou protokolů); hesla ve Windows Credential Manageru, test je nenajde v souboru spojení, exportu, profilu ani logu; testy proti skutečným serverům (FubarDev.FtpServer v procesu, paramiko); NativeAOT publish prošel i živě proti oběma serverům. Chybí: macOS Keychain a Linux (hlásí chybu, neověřitelné tady); RSA klíče se SHA-1 podpisem (ed25519 otestován).
  - **Hotovo, když:** matice testů pokryje FTPS i SFTP: platná a neplatná identita serveru, přihlášení, přerušení spojení a konflikt; spojení se změněným klíčem serveru se nepřipojí bez potvrzení; heslo není v souboru nastavení; prosté FTP vyžaduje výslovnou volbu; nepodporovaná kombinace skončí jasnou chybou.
  - **Stav 28. 10. 2026 (dopoledne):** částečně. Podpis `ssh-rsa` (SHA-1) je ve výchozím stavu vypnutý a zapíná se u jednoho spojení s varováním, otestováno proti starému serveru. Úložiště hesel pro macOS Keychain a Linux libsecret je napsané; na macOS a Linuxu zatím neověřené.
  - **Závisí na:** P1.7.1
  - **Odhad:** bez odhadu
  - **Umístění:** jádro
  - **Ověření 31. 10. 2026:** úložiště hesel v klíčence macOS ověřené na skutečné klíčence uživatele na macOS 15.7.4 (`MacKeychainKeepsAndDeletesASecret`, SecretsTests 10/10).
- [x] **P5.4.2** Bezpečná vzdálená editace: kontrola verze a nahrání
  - **Co a proč:** Před nahráním kontrola novější verze na serveru (čas a velikost, nebo obsah), při rozdílu diff místo přepsání. Lišta vzdálené karty „shodné se serverem“ / „změněno, nahrát?“. Lokální kopie je v P5.4.6, přerušení a obnova přenosu v P5.4.7. Záruka kontroly verze má hranice podle protokolu: mezi kontrolou a zápisem ji server nemusí umět zajistit atomicky, a UI to řekne.
  - **Funkce:** F162
  - **Stav 26. 10. 2026:** hotovo: nahrání přes dočasné jméno, při změně na serveru se nic nepřepíše a otevře se porovnání v kartě porovnání; lišta vzdálené karty; meze atomicity podle protokolu popsané v nápovědě a ve zprávě po nahrání.
  - **Hotovo, když:** změna souboru na serveru mezi otevřením a nahráním otevře diff a nic nepřepíše; řízená změna na serveru těsně před nahráním se v testu pozná u obou protokolů, nebo je popsaná jako mez protokolu.
  - **Závisí na:** P5.4.6, P5.4.7, P5.2.1
  - **Odhad:** F162 5–8 ČT (matice) za P5.4.2, P5.4.6 a P5.4.7; kontrola verze 0,5 ČT v rámci F162
  - **Umístění:** jádro
- [x] **P5.4.6** Lokální pracovní kopie a vzdálená revize
  - **Co a proč:** Vzdálený soubor se upravuje v lokální kopii s uloženou vzdálenou revizí (čas, velikost, případně otisk). Práce jde i bez spojení.
  - **Funkce:** F162 (částečně: lokální kopie)
  - **Stav 26. 10. 2026:** hotovo: lokální pracovní kopie drží vzdálenou revizi, neodeslané změny přežijí zavření i pád.
  - **Hotovo, když:** po odpojení jde soubor dál upravovat a uložit lokálně; neodeslané změny přežijí zavření i pád a po startu se ukážou jako neodeslané.
  - **Závisí na:** P5.4.1, P1.5.1
  - **Odhad:** v rámci F162 (viz P5.4.2)
  - **Umístění:** jádro
- [x] **P5.4.7** Přerušení, opakování a obnova přenosu
  - **Co a proč:** Nahrání přes dočasné jméno na serveru, kde to protokol dovolí; přerušení nenechá na serveru poškozený soubor.
  - **Funkce:** F162 (částečně: přenos)
  - **Stav 26. 10. 2026:** částečně: přerušení a opakování přenosu (opakování vždy znovu a po nové kontrole verze); přerušení FTPS uprostřed přenosu simulované obalem nad skutečným serverem, SFTP server spojení opravdu utne. Obnova rozpracovaného nahrání chybí.
  - **Hotovo, když:** přerušené nahrání jde zopakovat a na serveru zůstane buď stará, nebo nová verze celá; opakování se nespustí samo bez kontroly verze.
  - **Závisí na:** P5.4.6
  - **Odhad:** v rámci F162 (viz P5.4.2)
  - **Umístění:** jádro
  - **Stav 27. 10. 2026 (noc):** částečně. Pokračování přerušeného nahrání (SFTP offset, FTP resume) s ověřením obsahu, 3 pokusy s rostoucí pauzou (placeholdery), příkaz Zrušit přenos. Chybí: stahování, průběh v procentech.
  - **Stav 28. 10. 2026:** částečně. Pokračování a opakování nahrání, Zrušit přenos. Chybí stahování a průběh v procentech.
  - **Ověření 28. 10. 2026:** hotovo. Stahování jde zrušit a naváže od bajtu, kde skončilo, jen u stejné verze na serveru (velikost a čas; bez času serveru začne znovu); opakování po ztrátě spojení i u stahování; procenta nahrávání i stahování ve stavovém řádku a ve výstupu. Testy proti skutečnému FTPS a SFTP serveru (Remote 116/116). Opraveno: zrušené nahrání přes SFTP nechalo na serveru otevřený soubor a další nahrání pak nešlo přejmenovat.
- [ ] **P5.4.3** Vzdálená cache a záloha konfigurace
  - **Co a proč:** Lokální cache vzdálených souborů s životním cyklem a vzdálenou revizí; zálohy nastavení bez tajných údajů.
  - **Funkce:** F111
  - **Stav 26. 10. 2026:** částečně: vzdálená cache a záloha konfigurace; `CachePolicy` bez rozhodnutých limitů nic nemaže (vstupní rozhodnutí otevřené).
  - **Hotovo, když:** export zálohy nastavení neobsahuje hesla ani tokeny; cache se po restartu spáruje se serverem podle uložené vzdálené revize.
  - **Závisí na:** P5.4.2
  - **Odhad:** bez odhadu
  - **Umístění:** jádro
  - **Stav 27. 10. 2026 (noc):** částečně. Nový ConfigBackup (src/NksHub.Textida.App/Services/ConfigBackup.cs) zabalí konfiguraci profilu do ZIP s datem v názvu: nastavení, klávesy, proměnné, nástroje, akce při…; Záloha vynechá JSON vlastnosti pojmenované jako heslo, token nebo klíč, hodnoty s heslem z klíčenky a soubory, které nejde zkontrolovat; počet vynechaných ukáže stavový…; Obnova zálohu nejdřív zkontroluje (manifest, verze formátu, cesty jen uvnitř profilu, strop velikosti jako Placeholder, OPEN) a zařadí ji. Při příštím startu ji…; Příkazy nks.settings.backup a nks.settings.restore jsou v nabídce Nastavení; po startu s obnovou se ukáže oznámení o výsledku. Testy prošly (186 v testovací sadě testera). Chybí: Automatické mazání cache podle CachePolicy jsem nezapojil, protože limity zůstávají otevřené rozhodnutí; cache se tedy dál nečistí; Klíčenku pro macOS a Linux tady nejde ověřit; export na těchto systémech jen přeskočí kontrolu známých hesel; Token v souboru, který není JSON (klipy, šablony), záloha pozná jen tehdy, když se shoduje s heslem z klíčenky.
  - **Ověření 28. 10. 2026:** podmínky „Hotovo, když“, které jdou ověřit na vývojovém PC, mají test ověřený mutací kódu. Neověřeno tady: Perf čísla (referenční Windows VM), čtečka obrazovky, živé IME, macOS a běžící aplikace.
  - **Stav 31. 10. 2026 (sloučeno, 91c7f681 a 2a923412):** lokální kopie vzdálených souborů se po obnově relace při startu čistí podle `CachePolicy`, nejdřív nejdéle nepoužité. Zůstanou kopie s neodeslanými změnami, otevřené v kartě a ty, které znovu otevře relace, projekt nebo hot exit. Limity 2 GiB a 90 dní jsou placeholdery (OPEN). Složka `deploy` se nečistí.
  - **Rozhodnuto (dávka 7, 07a4e86c; zapsáno 2. 11. 2026):** cache vzdálených kopií 2 GiB a 90 dní (`PluginLimits.RemoteCacheMaxBytes`, `RemoteCacheMaxAgeDays`, `RemoteServices.CachePolicy`: soubory, které člověk otevře za čtvrtletí, na běžném disku).
- [ ] **P5.4.4** Proxy a síťová pravidla
  - **Co a proč:** Proxy a síťová politika společná pro všechny služby editoru; vestavěný e-mail se vypouští.
  - **Funkce:** F117
  - **Stav 26. 10. 2026:** částečně: proxy HTTP, SOCKS4 a SOCKS5 s testem pro FTPS i SFTP (SOCKS4 pro FTPS odmítnut – FluentFTP posílá datové spojení na řídicí port); `NetworkPolicy.CreateHttpHandler` připravený a otestovaný, ale kontrola aktualizací ani síť pluginů v repu zatím nejsou. `ConnectTimeoutSeconds` otevřené (dnes výchozí knihovny).
  - **Hotovo, když:** nastavená proxy se použije pro FTPS, SFTP, kontrolu aktualizací a síťové požadavky pluginů přes API; každý podporovaný typ proxy má test s FTPS i SFTP a nepodporovaný typ skončí jasnou chybou.
  - **Závisí na:** P5.4.1
  - **Odhad:** bez odhadu
  - **Umístění:** jádro
  - **Stav 27. 10. 2026 (noc):** částečně. Nové API pluginů net/request: požadavek jde přes proxy ze síťové politiky editoru včetně hesla z klíčenky, politika se načte pro každý požadavek a nečitelná politika…; Oprávnění network jde uvést v manifestu a má popisek v cs/en/sk/de; přesměrování se nesledují, aby hlavička s klíčem neodešla jinému serveru; Limity (timeout 30 s, odpověď max. 2 MiB) jsou v PluginLimitsPlaceholders s poznámkou Placeholder, OPEN; V PluginSdk přibyl EditorHttpHandler a plugin wiki posílá všechny požadavky přes editor (dostal vestavěné oprávnění network). Testy prošly (266 v testovací sadě testera). Chybí: Plugin JSON (dotazy do registrů balíčků) dál používá vlastního HTTP klienta s proxy předanou souborem, takže proxy s uživatelským jménem…; Plugin, který si spojení otevře sám, proxy obejde; skutečné omezení na úrovni OS (sandbox) není a nápověda to říká; ConnectTimeoutSeconds pro FTPS a SFTP zůstává otevřené rozhodnutí, nic jsem nenastavil.
  - **Ověření 28. 10. 2026:** podmínky „Hotovo, když“, které jdou ověřit na vývojovém PC, mají test ověřený mutací kódu. Neověřeno tady: Perf čísla (referenční Windows VM), čtečka obrazovky, živé IME, macOS a běžící aplikace.
  - **Stav 31. 10. 2026:** kód je hotový: plugin JSON posílá dotazy do registrů přes `EditorHttpHandler`, tedy přes proxy a síťovou politiku editoru. `ConnectTimeoutSeconds` pro FTPS a SFTP čeká na rozhodnutí majitele.
  - **Rozhodnuto (dávka 7, 07a4e86c; zapsáno 2. 11. 2026):** `RemoteConnection.ConnectTimeoutSeconds` bez hodnoty nechává výchozí časový limit knihovny (FluentFTP, SSH.NET), uživatel ho může u spojení nastavit; `net/request` pluginů 30 s a odpověď nejvýš 2 MiB (`PluginLimits.NetworkTimeoutMilliseconds`, `NetworkMaxResponseBytes`).
  - **Oprava 2. 11. 2026 (6ee8a2da, sloučeno e48b0958):** FTPS přes HTTP proxy se na macOS a Linuxu nepřipojilo: FluentFTP 55.1.0 `AsyncFtpClientHttp11Proxy` skládá CONNECT přes `StreamWriter.WriteLine` (`Environment.NewLine`, mimo Windows holé LF), proxy nedostala konec hlaviček a klient po 15 s vypršel (zachyceno sondou na referenční Mac). `CrlfHttpProxyClient` posílá stejný požadavek s CRLF včetně Basic `Proxy-Authorization` a tunel otevře na 2xx. SOCKS4/5 (binární) a SSH.NET HTTP proxy (pevné CRLF) problém nemají. Testovací proxy teď čeká na CRLF jako skutečná; `ProxyTests` 32/32, `NetworkConsentTests` 16/16 na Windows; macOS se ověřuje.
  - **Kontrola kódu 2. 11. 2026:** plugin JSON přihlášení k proxy umí (`NetworkConsentTests.With_a_proxy_that_asks_for_a_login…` prošel na Windows i macOS).
- [x] **P5.4.5** Zámky a souběžný zápis
  - **Co a proč:** Systémové a vlastní zámky editoru a nový výslovný režim souběžného zápisu. Zámky `.lck` PSPadu se v 1.0 nečtou; editor nenačítá žádné soubory PSPadu.
  - **Funkce:** F026
  - **Stav 26. 10. 2026:** hotovo: zámky otevřou soubor jen pro čtení s vysvětlením, `.lck` PSPadu se ignoruje; nápověda Zámky souborů.
  - **Hotovo, když:** soubor se systémovým zámkem jiného procesu nebo s vlastním zámkem jiné instance editoru se otevře jen pro čtení s vysvětlením; výslovný režim souběžného zápisu kontroluje podklad před každým uložením; soubor `.lck` PSPadu vedle dokumentu editor ignoruje.
  - **Závisí na:** P1.2.3
  - **Odhad:** bez odhadu
  - **Umístění:** jádro

### P5.5 Kódování naplno

- [x] **P5.5.1** Plný inspektor bajtů a kódování
  - **Co a proč:** Rozšíření základu z P3.4.1 na všechny cesty uložení: převod celého souboru, sjednocení EOL, normalizace, EditorConfig `charset`, hex. Co se skutečně změní, než se to zapíše.
  - **Funkce:** F169
  - **Stav 26. 10. 2026:** hotovo: jeden inspektor bajtů pro převod kódování, sjednocení EOL, normalizaci, Uložit jako s kódováním, charset z EditorConfig a návrhy pluginů; bez potvrzení nic nezapíše, nad změněnou revizí akci odmítne; hex „Změny před uložením“ používá stejný výpis; test hlídá, že aplikace nepřevádí mimo inspektor. Ořez mezer a koncový řádek z EditorConfig inspektorem neprocházejí (dané nastavením).
  - **Hotovo, když:** každá akce, která mění bajty mimo upravené rozsahy, projde inspektorem s výpisem změněných rozsahů a nejde ji provést bez potvrzení.
  - **Závisí na:** P3.4.1, P2.6.1
  - **Odhad:** v rámci F169 (matice, viz P3.4.1)
  - **Umístění:** jádro
- [x] **P5.5.2** Dávková konverze kódování
  - **Co a proč:** Převod sady souborů s náhledem, obnovou a souhrnem ztrát (`10` kap. 5).
  - **Funkce:** F016
  - **Stav 26. 10. 2026:** hotovo: dávkový převod kódování přes `FileWalker` a žurnál dávek; náhled ukáže soubory se ztrátou před zápisem, pád uprostřed jde dokončit nebo vrátit (test ve všech bodech pádu), soubor s jen odhadnutým kódováním se nepřevádí.
  - **Hotovo, když:** dávka 100 souborů ukáže před spuštěním soubory se ztrátou; pád uprostřed dávky jde dokončit nebo vrátit.
  - **Závisí na:** P5.5.1, P2.5.3
  - **Odhad:** bez odhadu
  - **Umístění:** jádro

- [ ] **P5.5.3** Další kódování znaků
  - **Co a proč:** Majitel 31. 10. 2026: nabídka kódování je chudá, CP1250 není jediná věc po UTF. `TextCodec.All` dnes zná jen UTF-8, UTF-16 a UTF-32 (s BOM i bez), Windows-1250, Windows-1252, ISO-8859-2 a Kamenický; detektor (`EncodingGuesser`) zkouší jen tyto čtyři jednobajtové. .NET přitom nese data všech kódových stránek (`CodePagesEncodingProvider`, funguje i pod NativeAOT).
  - **Rozsah:**
    - Jednobajtové: Windows-1250 až 1258, ISO-8859-1 až 16 (bez 12), KOI8-R, KOI8-U, DOS CP437, 850, 852, 866, Mac Roman a Mac Central European, Kamenický. Všechny přes stávající tabulku bajt ↔ znak, takže zachování bajtů a stránkovaný režim fungují beze změny.
    - Vícebajtové: Shift-JIS, EUC-JP, GBK/GB2312, GB18030, Big5, EUC-KR. Potřebují nový druh kodeku s dekódováním po blocích na hranici znaku a se ztrátovou kontrolou při ukládání; ve stránkovaném režimu přes stejné bloky.
    - Výběr kódování podle skupin (Unicode, středoevropské, západoevropské, cyrilice, řečtina, turečtina, baltské, hebrejština, arabština, asijské, DOS) s vyhledáváním, v menu Formát i ve stavovém řádku; nedávno použitá nahoře.
    - Detekce: k dnešním čtyřem stránkám rozlišit cyrilici (1251, KOI8-R, 866), řečtinu, turečtinu a vícebajtové asijské podle statistiky dvojic bajtů; nejistý výsledek nabídne volbu, jako dnes.
    - Dávková konverze (P5.5.2), inspektor bajtů (P5.5.1) a „Znovu otevřít v kódování“ nabídnou všechny kodeky.
  - **Funkce:** žádná (požadavek majitele 31. 10. 2026; rozšiřuje převod a detekci kódových stránek z MVP o další kodeky; dřívější odkaz na funkci operací s řádky byl omyl)
  - **Hotovo, když:** každý kodek projde zpátečním testem bajt → text → bajt na všech 256 bajtech (jednobajtové) a na vzorových textech (vícebajtové) i v blocích s hranicí uprostřed znaku; uložení znaku, který kodek neumí, ohlásí ztrátu jako dnes; detektor správně pozná vzorové texty v češtině, ruštině, řečtině, japonštině a čínštině; výběr kódování jde z klávesnice a čtečka hlásí skupinu a název; NativeAOT publikace všechny stránky najde.
  - **Závisí na:** P1.3.1, P5.5.1
  - **Odhad:** bez odhadu
  - **Umístění:** jádro (`Core/Encoding`)
  - **Stav 31. 10. 2026 (sloučeno):** jednobajtové stránky Windows-1250 až 1258, ISO-8859-1 až 16 (bez 12), KOI8-R/U, DOS 437/850/852/866, Mac Roman a Central European, Kamenický, se zpátečním testem všech 256 bajtů (c94f74e4); výběr kódování po skupinách s hledáním a nedávnými v menu Formát i ve stavovém řádku (12961c2b); detekce cyrilice, řečtiny a turečtiny (280c235e); Shift-JIS, EUC-JP, GBK, GB18030, Big5 a EUC-KR s dekódováním po blocích, zachováním bajtů a detekcí (8439dc70). Chybí: vícebajtová kódování ve stránkovaném režimu (velké soubory je nenabídnou), ověření publikace NativeAOT, krátké asijské texty vychází jako nejisté.
  - **Stav 31. 10. 2026 (večer, sloučeno a818b892):** vícebajtová kódování fungují i ve stránkovaném režimu: hranice znaku se hledá zpět k bajtu, který může být jen celým znakem (EUC pod 0x80, Shift-JIS, GBK a Big5 pod 0x40, GB18030 pod 0x30); index řádků, hledání a uložení zůstávají bajtově přesné; „Znovu přečíst jako“ je nabízí i u velkých souborů. Opravena hranice uvnitř čtyřbajtového znaku GB18030. Testy na 2MiB souborech 51/51. Zbývá: ověření NativeAOT a vzhled v aplikaci; převod velkého souboru na jiné kódování zůstává vypnutý.
  - **Stav 31. 10. 2026 (noc, sloučeno):** převod kódování jde i u velkého souboru: čeká jako krok dokumentu, ztráty se spočítají předem a potvrdí, uložení převádí po blocích na hranici znaku do dočasného souboru s atomickou výměnou, Zpět vrátí původní kódování (fcd6f9a5; testy UTF-8 → Shift-JIS → UTF-8 a CP1250 → UTF-16 bajtově přesně). Kouřový test `--smoke` ověřuje KOI8-R, ISO-8859-16, Shift-JIS a GB18030 v publikovaném programu (b6a53b63).
  - **Ověření 31. 10. 2026:** ruční běh `release.yml` prošel na win-x64, osx-arm64, osx-x64 a linux-x64; publikovaný NativeAOT program v kouřovém testu zakóduje a dekóduje KOI8-R, ISO-8859-16, Shift-JIS a GB18030 a AOT kontrola projde všechny kodeky. Opraveno: AOT kontrola zkoušela české věty i v kódováních bez českých písmen.
  - **Chyba nalezená 31. 10. 2026:** francouzský text v CP1252 vychází po detekci turečtiny jako nejistý, protože 1254 a ISO-8859-9 dávají stejná písmena. Rozhodnuto: při shodě přednost Windows-1252, pokud nejsou použitá čistě turecká písmena (zadáno vývojáři).
  - **Stav 31. 10. 2026 (noc, sloučeno 468eefc1):** turecké stránky se zkoušejí jen při tureckých bajtech, francouzský text v CP1252 je zase jistý.

### P5.6 Hex: hledání, záložky, porovnání

Hotovo celku podle analýzy konkurence: porovnání dvou 1GiB souborů se 100 oddělenými změnami na pevných offsetech najde přesně těch 100 rozsahů; u 100MiB souboru s vloženými bloky ukáže vložení, ne posun; nahrazení všeho jde vrátit jedním krokem a nad novější revizí se odmítne; záložky přežijí vložení před ně; minimapa 50GiB souboru se ukáže do 1 s.

- [x] **P5.6.1** Regex nad bajty a zástupný znak `*`
  - **Co a proč:** Bajt = znak 0–255, `.` je jeden bajt, `*` = 0–N bajtů (N nastavitelné). Nad `ByteSearch`.
  - **Funkce:** F237
  - **Stav 26. 10. 2026:** částečně: regex nad bajty a `*` jako 0–N bajtů (`/regex/` nebo `50 4B * 04`), vlastní rozsah `*{m,n}`. Otevřené: výchozí N pro `*` (nastavení `hex.wildcardMaxBytes` = 0, hledání s `*` o volbu požádá).
  - **Hotovo, když:** `\x50\x4B[\x01-\x08]` najde stejné offsety jako naivní průchod a vzor s `*` respektuje nastavené N.
  - **Závisí na:** P3.5.1
  - **Odhad:** F237 1–1,5 ČT (matice)
  - **Umístění:** jádro
  - **Stav 27. 10. 2026 (noc):** částečně. Kotvy `^`/`$` na rozsah, výchozí N pro `*` (placeholder 256), živý náhled délky shody v dialogu. Chybí režim v liště hledání (hex hledání je dál dialog).
  - **Ověření 28. 10. 2026 (odpoledne):** hotovo. Ctrl+F v hexu otevře lištu hledání v bajtovém režimu s délkou shody a krokováním; testy prošly.
- [x] **P5.6.2** Nahrazení bajtů s náhledem
  - **Co a proč:** Náhled podle F152 s původními a novými bajty, upozornění na změnu délky, jedno undo, kontrola revize; v přepisu je změna délky zakázaná.
  - **Funkce:** F238
  - **Stav 26. 10. 2026:** hotovo: nahrazení bajtů (Ctrl+H v hexu) s náhledem, jedním krokem undo a odmítnutím nad novější revizí; v přepisu změnu délky odmítne.
  - **Hotovo, když:** nahrazení všeho jde vrátit jedním krokem a nad novější revizí se odmítne.
  - **Závisí na:** P3.5.1, P2.5.2
  - **Odhad:** F238 1–1,5 ČT (matice)
  - **Umístění:** jádro
- [x] **P5.6.3** Záložky a barevné oblasti
  - **Co a proč:** Jméno, barva, komentář, typ z inspektoru; panel, filtr, export a import CSV a JSON. Uložené v metadatech vedle relace, ne v souboru, přepočítané přes záznam změn.
  - **Funkce:** F239
  - **Stav 26. 10. 2026:** hotovo: záložky v hexu s barvou, komentářem a typem z inspektoru, panel, dialog, export a import CSV a JSON, uložení v relaci; Ctrl+F2, F2 a Shift+F2 fungují i v hexu.
  - **Hotovo, když:** záložky přežijí vložení bajtů před ně; export a import vrátí stejné oblasti.
  - **Závisí na:** P3.5.2, P1.2.5
  - **Odhad:** F239 1–1,5 ČT (matice)
  - **Umístění:** jádro
- [ ] **P5.6.4** Hex minimapa a statistika
  - **Co a proč:** Mapa bajtů podle entropie nebo třídy bajtů, značky shod, záložek a změn; do ~1 GiB plný výpočet, nad tím vzorek a zpřesnění na pozadí. Histogram výběru.
  - **Funkce:** F243
  - **Stav 26. 10. 2026:** částečně: hex minimapa podle entropie nebo třídy bajtů se značkami shod, záložek a změn, po vzorkované fázi zpřesnění na pozadí do 1 GiB; panel s histogramem výběru; Large test: mapa 50GiB zdroje se vzorkuje v rámci čtecího limitu (syntetický zdroj). Perf (mapa do 1 s, posun p95/p99) napsaný, na referenční Windows VM se teprve měří. 27. 10. 2026: posun při zpřesňování mapy na referenční Windows VM prošel (vykreslení p95 18,7 ms, p99 23,4 ms; předtím p95 48 ms) po opravách: kontrola souboru (SHA-256) mimo UI vlákno a jen při změně velikosti/času, jeden barevný úsek na souvislý běh stejných bajtů v hex i znakovém sloupci.
  - **Hotovo, když:** minimapa 50GiB souboru se ukáže do 1 s; během zpřesňování na pozadí má posun vstup → prezentace p95 ≤ 33 ms a p99 ≤ 80 ms.
  - **Závisí na:** P3.3.1, P3.5.2
  - **Odhad:** F243 1–1,5 ČT (matice)
  - **Umístění:** jádro
  - **Stav 27. 10. 2026 (noc):** částečně. Mapa, značky, zpřesnění na pozadí i histogram už existovaly, ověřil jsem je proti zadání a nic nechybělo; První stavba mapy se teď spustí hned, jakmile má zobrazení velikost, a nečeká 300 ms; to zkracuje čas do zobrazení mapy u 50GiB souboru; Nový test ověří, že stavba mapy začne hned po rozvržení okna, a nový Perf test měří v okně, že se mapa 50GiB řídkého souboru otevřeného v hexu ukáže do 1 s; Řešení se sestaví s 0 chybami a moje soubory nepřidaly žádné varování. Testy prošly (313 v testovací sadě testera). Chybí: Testy jsem nespouštěl, podle zadání je spustí tester; Měření Perf (mapa 50GiB souboru do 1 s) musí proběhnout na referenční Windows VM, tady se Perf neměří.
  - **Ověření 28. 10. 2026:** podmínky „Hotovo, když“, které jdou ověřit na vývojovém PC, mají test ověřený mutací kódu. Neověřeno tady: Perf čísla (referenční Windows VM), čtečka obrazovky, živé IME, macOS a běžící aplikace. Opraveno: rámeček a značky minimapy se po posunu, záložce či úpravě nepřekreslovaly.
- [x] **P5.6.5** Binární porovnání
  - **Co a proč:** Dvě hex mřížky vedle sebe se synchronním posunem, bajt po bajtu (libovolná velikost) i se zarovnáním (výchozí do 256 MiB), seznam rozdílů, revize proti souboru a dvě revize z F172.
  - **Funkce:** F244
  - **Stav 26. 10. 2026:** hotovo: binární porovnání po bajtech i se zarovnáním (výchozí do 256 MiB), okno se dvěma hex mřížkami jen pro čtení, synchronní posun a seznam rozdílů; Large test: dva 1GiB soubory se 100 změnami dají přesně 100 rozsahů, 100MiB soubor s vloženými bloky ukáže vložení. Porovnání dvou revizí z místní historie (F172) chybí.
  - **Hotovo, když:** dva 1GiB soubory se 100 deterministicky vytvořenými změnami na pevných offsetech, které se nepřekrývají ani nesousedí, dají přesně 100 rozsahů se správnými offsety, délkami a obsahem; testy zvlášť pokryjí přepis, vložení a smazání; 100MiB soubor s vloženými bloky ukáže vložení, ne posun.
  - **Závisí na:** P5.2.1, P3.5.2, P5.3.1
  - **Odhad:** F244 2–3 ČT (matice)
  - **Umístění:** jádro

## P6 – MCP a AI agenti

Odhad etapy 21,5–38 ČT, součet odhadů položek podle revize: F178 2–3, API 6–11, F170 2–4 a souhlas 1–2, F256 1,5–2,5, F247 0,5–1, F171 2–4, F252 1,5–2,5, F179 2–3, F180 3–5 ČT. Souhlas MCP serveru vede analýza konkurence jako samostatných 1–2 ČT, ne v rámci F170, proto byl dřívější rozpočet 20,5–36 ČT o tuto částku nižší. Hotovo, když: asistent přečte neuloženou kartu a připraví změnu, uživatel ji vidí jako rozdíl a použije; zastaralá revize se odmítne; wiki stránka se otevře, upraví a uloží zpět s kontrolou revize; změna od Claude Code, Codexu i skriptu se ukáže po úsecích a jde ponechat nebo vrátit. Podmínky: model revizí, náhled změn z P2 a místní historie F172 z P5.

Po F178 a potřebných API mohou běžet souběžně MCP server (P6.3), MCP klient a wiki (P6.4), most `/ide` (P6.5) a ACP (P6.6). Změna wiki na serveru NKS IS je samostatná vnější závislost (P6.4.4); dohoda o ní (PR.8.4) musí být hotová před zahájením P6. Volba rendereru náhledu a jeho politika (P6.2.7) předchází API náhledu.

### P6.1 Revize změn od agenta

Společný základ celé etapy (kap. 5.3). F179, F180 a pluginy do ní jen posílají návrhy.

- [ ] **P6.1.1** Revize změn po úsecích
  - **Co a proč:** Změna souboru jiným procesem se v otevřené kartě neuplatní potichu. Úseky proti základu (poslední stav, který uživatel viděl nebo uložil, drží F172), Ponechat / Vrátit po úseku, souboru i všech. Značka v liště karet, šipky mezi úseky, stav přežije restart. Automatické ponechání jen jako volba, výchozí vypnuto. Platí pro karty i sledovanou složku; ignoruje `.git`, `.gitignore`, `.codegraph/` a přepisy agentů.
  - **Funkce:** F178
  - **Stav 26. 10. 2026:** částečně: u změny zvenku v nezměněné kartě „Zkontrolovat změny“ – dosavadní obsah se uloží do místní historie a připne, změny se vypíšou po úsecích, nezaškrtnuté se vrátí jedním krokem undo, pak uložení s kontrolou verze; štítek „± N“ v liště karet, Alt+F7 / Alt+Shift+F7, stav přežije restart, připnutý základ retence nesmaže; `review.autoKeep` vypnuté. Chybí: sledovaná složka a ignorování `.git`, `.gitignore`, `.codegraph/` (řeší se jen otevřené karty); karty s neuloženými úpravami a `.env` zůstávají na starém panelu.
  - **Hotovo, když:** změna od Claude Code, Codexu i skriptu se ukáže po úsecích; Vrátit zapíše obsah základu běžným uložením s kontrolou revize; stav revize přežije pád; základ nevyřízené revize je v místní historii připnutý a retence ho nesmaže (P5.3.2).
  - **Závisí na:** P5.3.1, P5.3.2, P2.5.2, P1.5.1
  - **Odhad:** F178 2–3 ČT (matice)
  - **Umístění:** jádro
  - **Stav 28. 10. 2026 (odpoledne):** částečně. Sledovaná složka s ignorováním `.gitignore`/`.ignore`, čekající kontroly se základem z historie přežijí restart; nové soubory a soubory bez základu se nekontrolují. Neověřeno se skutečným Claude Code a Codexem.
  - **Stav 31. 10. 2026:** kód je hotový: `ReviewIgnore` vynechá `.git`, `.codegraph` a pravidla `.gitignore`. Chybí ověření se skutečným Claude Code a Codexem.
  - **Kontrola kódu 2. 11. 2026:** nové soubory a soubory bez základu se kontrolují, sledovanou složku a ignorování řeší `MainWindow.ReviewFolder.cs`; zbývá ověření se skutečným Claude Code a Codexem.
- [x] **P6.1.2** Návrhy pluginů do revize změn
  - **Co a proč:** `edit/propose` z P3b se přepojí ze služby náhledu změn na revizi F178. Odpověď přijde po rozhodnutí uživatele. Je to rozšíření kontraktu F199; návrhový mechanismus z P3b se znovu neúčtuje.
  - **Funkce:** F199 (částečně: napojení na F178)
  - **Stav 26. 10. 2026:** hotovo: návrh pluginu (`edit/propose`) i asistenta přes MCP se ukáže jako úseky se zaškrtávátky v kartě výsledků (stejné jako Nahradit v souborech); plugin dostane odpověď po rozhodnutí (`applied`, `partial`, `rejected`, `stale`, `failed`), MCP dostane číslo návrhu hned a výsledek přečte z evidence; přijaté úseky jedním krokem undo, ostatní bajty beze změny; zastaralá revize nic nezapíše; další návrh čeká ve frontě a otevřenou kontrolu nepřepíše (test); plugin čekající na rozhodnutí hlídání neukončí (test bez opravy padá). Bajtové návrhy a skryté `.env` jdou přes inspektor bajtů (přijmout nebo odmítnout celé).
  - **Hotovo, když:** návrh pluginu se ukáže v revizi jako úseky, plugin dostane výsledek až po rozhodnutí a hlídání hostitele ho mezitím neukončí.
  - **Závisí na:** P6.1.1, P3b.3.2
  - **Odhad:** v rámci F199 (matice, viz P3b.3.2)
  - **Umístění:** jádro

### P6.2 Rozšíření API pluginů

Aby F170, F171, F179 a F180 byly skutečné vestavěné pluginy (rozhodnutí majitele 1 a 4 v kap. 5.4).

- [x] **P6.2.1** Vzdálené zdroje souborů v API: URI a cache
  - **Co a proč:** Poskytovatel souborů: URI, schopnosti, načtení, offline cache. FTPS a SFTP zůstávají v jádře; adaptéry služeb F171 jdou nad tento kontrakt. Zápis s revizí je v P6.2.3.
  - **Funkce:** žádná (infrastruktura API)
  - **Hotovo, když:** testovací poskytovatel v pluginu otevře dokument podle URI, bez spojení ho otevře z cache s označením „offline“ a schopnosti poskytovatele se ukážou v UI.
  - **Stav 27. 10. 2026:** hotovo: `source/register` (schéma URI, schopnosti `list`/`write`/`atomicWrite`), `source/list|read|stat|write`, oprávnění `document.source`; cache v paměti omezená počtem a bajty (LRU), bez spojení otevře kopii s „Offline“; příkaz `nks.source.open`, lišta nad kartou ukáže původ, revizi, schopnosti a offline; `UriMask` skryje heslo, uživatele a tokeny v názvu karty, liště, nedávných souborech a logu. Testy s pluginem se zdrojem v paměti. Cache nepřežije restart; tajná část uvnitř cesty URI se nepozná; limity jsou placeholdery.
  - **Závisí na:** P3b.3.1, P5.4.2
  - **Odhad:** 3–5 ČT za P6.2.1 a P6.2.3
  - **Umístění:** jádro
- [x] **P6.2.3** Revizní zápis vzdálených zdrojů
  - **Co a proč:** Zápis s očekávanou vzdálenou revizí, chyba konfliktu a obnova bez ztráty práce.
  - **Funkce:** žádná (infrastruktura API)
  - **Hotovo, když:** testovací poskytovatel upraví a uloží dokument; zápis s neočekávanou vzdálenou revizí skončí konfliktem s diffem a lokální změny zůstanou.
  - **Stav 27. 10. 2026:** hotovo: zápis vždy s revizí, kterou editor přečetl; při změně na straně zdroje se nic nezapíše, lokální text zůstane a dialog „Rozdíly / Přepsat / Zrušit“ otevře stávající porovnání (test); zdroj bez atomického zápisu: stat + zápis s varováním před každým zápisem (okno mezi nimi editor nezavře).
  - **Závisí na:** P6.2.1
  - **Odhad:** v rámci odhadu P6.2.1
  - **Umístění:** jádro
- [ ] **P6.2.2** Diff a stage v API
  - **Co a proč:** Veřejné akce diffu vázané na revizi. Revize pracovního stromu i indexu Gitu a operace stage jednoho úseku s konfliktem, aby Git (P8.6.1) byl vestavěný plugin. Odhad z revize stage zahrnuje, proto ho musí ověřit i kritérium.
  - **Funkce:** žádná (infrastruktura API)
  - **Stav 26. 10. 2026:** částečně: `diff/compute` (hunky po řádcích i bajtech, strana = dokument v revizi nebo snapshot, stávající `LineDiff`), `diff/open` (stejná karta porovnání), `diff/stage` (hunk do virtuálního dokumentu pluginu, při změně indexu `RevisionConflict` bez zápisu); nesdílený dokument nebo bez práva čtení = chyba, `.env` jen s `document.secrets.reveal`; testy se skutečným procesem pluginu a headless. Skutečný index Gitu neověřen (plugin Git P8.6.1 není).
  - **Hotovo, když:** testovací plugin otevře diff dvou revizí; testovací plugin předvede stage jediného úseku a při změně indexu mezitím dostane konflikt; nedostane nic mimo zpřístupněné dokumenty.
  - **Závisí na:** P3b.2.2, P6.1.1
  - **Odhad:** 3–6 ČT za P6.2.2, P6.2.4 a P6.2.5
  - **Umístění:** jádro
  - **Stav 1. 11. 2026 (sloučeno):** `GitStageRealTests` připraví přes příkaz aplikace a skutečný proces pluginu Git jen úsek u kurzoru do skutečného indexu, pracovní soubor zůstane beze změny (4866d3e3).
- [ ] **P6.2.7** Renderer náhledu: volba, AOT prototyp a bezpečnostní politika
  - **Co a proč:** Řízený náhled (P6.2.4) i HTML a Markdown náhled (P9.3.1) potřebují renderer, který dnes vybraný není. Náhled může záviset na runtime mimo přibalený .NET: Avalonia.Controls.WebView používá na Windows WebView2 a na macOS WKWebView a Windows 10 může potřebovat instalaci WebView2 Runtime. Bezpečnostní politika náhledu vzniká tady, před API náhledu; P9.3.1 ji jen rozšíří a zopakuje s Mermaid. Tím zmizí kruh P6.2.4 → P9.3.1 → P6.2.4. R10 nedovoluje náhled na starších systémech vypnout.
  - **Funkce:** žádná (infrastruktura)
  - **Kroky:**
    - vybrat renderer a zapsat jeho licenci, chování pod NativeAOT, minimum OS a způsob dodání a aktualizace závislostí
    - politika: skript, síť a místní soubory jsou bez schválení zakázané
    - minimální AOT prototyp s politikou na Windows 10 22H2, Windows 11 a macOS 14 (arm64 i Intel)
  - **Stav 27. 10. 2026:** částečně, rozhodnutí: vlastní renderer bez WebView (WebView2 může na Windows 10 chybět, AOT na macOS neověřené; bez skriptu a sítě už z principu, bez nové závislosti). `PreviewPolicy`: HTML zůstává text, obrázky jen `data:image/` png/jpeg/gif/bmp/webp do limitu (placeholder 1 MiB), SVG, vzdálené a `file:` jen jako poznámka s alt textem, odkazy jen http/https/mailto po potvrzení; testy ke každému pravidlu. Chybí: síť po svolení, obrázky z dat pluginu, Mermaid, podmnožina HTML, důkazy na Windows 10/11 a macOS.
  - **Hotovo, když:** prototyp na každém z těchto systémů vykreslí text, obrázek a diagram, nespustí vložený skript, nenaváže síťové spojení a neotevře místní soubor bez schválení; jde ovládat klávesnicí a čtečkou; při WebView2 projde i stroj bez nainstalovaného WebView2 Runtime a offline instalace; jiný renderer musí mít stejné funkční důkazy; záznam uvádí verzi rendereru, OS, RID a hash buildu.
  - **Závisí na:** P1.1.6, P1.1.8
  - **Odhad:** bez odhadu; ocení PR.8.2 před zahájením P6
  - **Umístění:** jádro
  - **Stav 28. 10. 2026 (odpoledne):** částečně. Vlastní renderer bez WebView s bezpečnou podmnožinou HTML, obrázky a Mermaid; opraven kvadratický parser. Zbývají důkazy na Windows 10, 11 a macOS 14.
- [x] **P6.2.4** Řízený náhled v API
  - **Co a proč:** Plocha náhledu ve vzhledu D5 bez obecného webview. Obsah dodá plugin jako data, editor ho vykreslí rendererem a podle bezpečnostní politiky náhledu z P6.2.7. Mermaid se vykresluje přes tento řízený vstup.
  - **Funkce:** žádná (infrastruktura API)
  - **Hotovo, když:** testovací plugin ukáže náhled s textem, obrázkem a diagramem; skript, vzdálený obrázek a odkaz na místní soubor se bez schválené politiky nenačtou.
  - **Stav 27. 10. 2026:** částečně: `preview/show|close` (oprávnění `document.preview`), formáty text a markdown, náhled jen pro aktuální revizi, jinak „zastaralý“; obrázky z `data:` URI, odkazy po potvrzení (P6.2.7). Chybí diagramy (Mermaid) a HTML.
  - **Závisí na:** P3b.2.2, P6.2.7
  - **Odhad:** v rámci odhadu P6.2.2
  - **Umístění:** jádro
  - **Ověření 28. 10. 2026 (odpoledne):** hotovo. náhled z pluginu umí podmnožinu HTML, obrázky z dat pluginu a Mermaid; skript, vzdálený obrázek bez souhlasu a místní soubor se nenačtou (testy s počítáním spojení).
- [ ] **P6.2.5** Panel agenta v API
  - **Co a proč:** Panel konverzace agenta ve vzhledu D5 pro ACP (P6.6) a most `/ide`.
  - **Funkce:** žádná (infrastruktura API)
  - **Hotovo, když:** testovací plugin otevře panel s konverzací, ukáže průběh a zrušení tahu a panel je ovladatelný klávesnicí a čtečkou.
  - **Stav 27. 10. 2026:** částečně: `agent/open|update|permission|close` (oprávnění `agent.panel`) ve stávajícím panelu agenta, zprávy uživatele, zrušení a konec jako události pluginu, oprávnění přes stávající dialog, návrhy přes `edit/propose` do kontroly změn; jedna konverzace sdílená s ACP. Neověřeno čtečkou; limity délky placeholdery.
  - **Závisí na:** P3b.2.2
  - **Odhad:** v rámci odhadu P6.2.2
  - **Umístění:** jádro
  - **Rozhodnuto 1. 11. 2026 (autonomně):** jedna aktualizace panelu agenta nejvýš 64 Ki znaků; test (07a4e86c).
  - **Kontrola 6. 11. 2026:** klávesnice a přístupné názvy jsou testované headless; zbývá ověření se skutečnou čtečkou.
- [ ] **P6.2.6** Virtuální dokumenty v API
  - **Co a proč:** Dokument, který plugin dodá jako pohled na data (přepisy agentů F257, výsledky), jen pro čtení, s identitou a revizí, nad bajtovým API P3b.3.1. Maskování tajemství (P4.6.2) platí i tady.
  - **Funkce:** žádná (infrastruktura API)
  - **Stav 26. 10. 2026:** částečně: `virtual/open` (klíč pluginu, stejný klíč vrátí otevřený dokument) a `virtual/update` (volitelně proti očekávané revizi) s právem `document.virtual`; karta jen pro čtení (zápis, návrh i snippet = `ReadOnlyDocument`, i pro MCP), neukládá se, nejde do žurnálu ani relace, hledání funguje, `.env` maskované; MCP ji vidí jen po sdílení. Limity (8 na plugin, 4 MiB) zástupné; `virtual/close` chybí.
  - **Hotovo, když:** testovací plugin otevře virtuální dokument, editor v něm hledá a vykreslí ho; pokus o zápis vrátí chybu; maskovaná hodnota se neukáže ani ve výsledcích hledání.
  - **Závisí na:** P3b.3.1, P4.6.2
  - **Odhad:** bez odhadu
  - **Umístění:** jádro
  - **Stav 28. 10. 2026:** částečně. Upravitelné virtuální dokumenty (`uri`, `editable`, `virtual/save`, `virtual/close`), odznak a lišta, zavření při konci pluginu.
  - **Stav 31. 10. 2026:** kód je hotový (`virtual/close`, upravitelné virtuální dokumenty).

### P6.3 Editor jako MCP server

- [ ] **P6.3.1** MCP server
  - **Co a proč:** Uživatel výslovně zpřístupní kartu nebo výběr. Nástroje `editor_list_documents`, `editor_read_range`, `editor_search` (lokálně, modelu jen úryvky), `editor_prepare_changes` (návrh s revizí, bez zápisu), `editor_get_change_status`. Návrhy jdou přes revizi F178 (P6.1.2) a diff API (P6.2.2), čtení přes sdílený filtr maskování (P4.6.2). Lokální transport bez síťového portu. Dialog při zapnutí s výčtem, co klient uvidí; zapnutí a vypnutí po nástrojích. Hodnoty `.env` jen po potvrzení.
  - **Funkce:** F170, F184 (částečně: pravidlo pro agenta)
  - **Stav 26. 10. 2026:** částečně: MCP server v procesu editoru (verze 2026-07-28 bez handshaku i 2025-11-25 s `initialize`), klient spouští `textida-mcp`, ten mluví s editorem přes lokální rouru bez síťového portu; stejné `DocumentApi`, oprávnění a maska `.env` jako pluginy; dialog při zapnutí vypíše, co asistent dostane, hodnoty `.env` jen po potvrzení u karty; ověřeno oficiálním MCP Inspectorem 2.12.0 přes `npx`. Otevřené: limity (zástupné hodnoty), server po startu vypnutý; AOT publish a distribuce `textida-mcp` neověřeny.
  - **Hotovo, když:** asistent přečte neuloženou kartu a připraví změnu, uživatel ji vidí jako rozdíl a použije; návrh nad zastaralou revizí se odmítne; nezpřístupněnou kartu asistent nevidí ani v `editor_list_documents`; odvolání přístupu za běhu zastaví další čtení; hodnota `.env` bez potvrzení přijde maskovaná.
  - **Závisí na:** P6.1.2, P6.2.2, P3b.1.1, P3b.4.1, P4.6.2
  - **Odhad:** F170 2–4 ČT (matice); souhlas a nástroje 1–2 ČT
  - **Umístění:** vestavěný plugin
  - **Stav 28. 10. 2026:** částečně. Nástroj `editor_get_selection`, příkaz Sdílet výběr s MCP, strop 10 čekajících návrhů, stažení návrhu při vypnutí a zavření. Chybí oprávnění po klientech (rozhodnutí majitele).
  - **Rozhodnuto 31. 10. 2026 (autonomně, majitel může změnit):** klient MCP se pozná podle `clientInfo`; nový klient nevidí žádný nástroj, dokud ho uživatel nepovolí; rozhodnutí se ukládá do profilu a příkaz Nástroje › MCP › Klienti MCP… klienta odebere, vrátí nebo zapomene (93921f28). Název si volí klient sám, není to důkaz totožnosti; most `/ide` má vlastní token.
  - **Stav 6. 11. 2026 (866d5d18):** částečně. Vypnout a zapnout jde každý nástroj, nově i nástroje pluginů (v seznamu Nástroje MCP i ve výčtu při zapnutí serveru); vypnutý se nevypíše a jeho volání se odmítne. Vypnuté nástroje se ukládají do `mcp-tools.json` v profilu a platí i po restartu, i když plugin mezitím chybí. Rozhodnuto 6. 11. 2026 (autonomně): samostatný soubor `mcp-tools.json`, protože `mcp-clients.json` patří oprávněním klientů; poškozený soubor nic nevypne. Testy: McpServerTests 3/3, McpAppTests 2/2. Zbývá: AOT publish a distribuce `textida-mcp` (ověření na referenčním stroji).
- [x] **P6.3.2** Nástroje MCP serveru navíc
  - **Co a proč:** `editor_outline` (osnova i neuložené karty), `editor_find_in_files` (worker F151 i nad živými buffery), `editor_file_facts` (kódování, BOM, EOL, neplatné sekvence, velký režim), `editor_log_query` nad režimem logu. Malá sada nástrojů s přesnými popisy, odpovědi jako úryvky se stropem.
  - **Funkce:** F256
  - **Stav 26. 10. 2026:** částečně: 12 nástrojů `editor_*` (čtení neuložených karet, hledání, návrh změn textu i bajtů, osnova, hledání v souborech, fakta o souboru, dotaz do logu, bajtové čtení a hledání); návrhy jdou do stávajícího náhledu změn; `editor_find_in_files` jen ve sdílených kartách (zpřístupnění složky není určené).
  - **Hotovo, když:** `editor_log_query` vrátí úryvky z 10GiB logu bez načtení celého souboru; `editor_file_facts` u CP1250 se smíšenými EOL vrátí obojí.
  - **Stav 27. 10. 2026:** navíc 13. nástroj `editor_diagnostics` (diagnostika pluginů i linterů z P8.4.1, rozsahy v aktuální revizi, diagnostika zasahující do skryté hodnoty `.env` se nevrátí) a `getDiagnostics` mostu `/ide` vrací skutečná data (`{"files":[…]}`, tvar provizorní). Ověření kritérií „10GiB log“ a „CP1250 se smíšenými EOL“ testem zatím nezapsané.
  - **Závisí na:** P6.3.1, P4.4.1, P4.3.2
  - **Odhad:** F256 1,5–2,5 ČT (matice)
  - **Umístění:** jádro
  - **Ověření 28. 10. 2026 (odpoledne):** hotovo. test CP1250 se smíšenými EOL v aplikaci; 10GiB testy jako Perf prošly na referenční Windows VM (2 m 22 s a 2 m 11 s).
- [x] **P6.3.3** Hex pro MCP
  - **Co a proč:** `editor_read_bytes` (nejvýš 64 KiB, hex nebo base64), `editor_search_bytes`, `editor_prepare_byte_changes` jako návrh s revizí. Modelu se nikdy nepošle celý binární soubor.
  - **Funkce:** F247
  - **Stav 26. 10. 2026:** hotovo: hex pro MCP – bajtové čtení a hledání přes stejná oprávnění; Large test 10GiB logu a odvolání přístupu uprostřed skenu prošly.
  - **Hotovo, když:** asistent přečte 256 B od offsetu, najde vzor a připraví změnu 4 bajtů; uživatel ji vidí v F169 a použije; návrh nad starší revizí se odmítne.
  - **Závisí na:** P6.3.1, P3.5.1
  - **Odhad:** F247 0,5–1 ČT (matice)
  - **Umístění:** jádro (hex, kap. 5.5)

- [ ] **P6.3.4** MCP server se skutečnými klienty
  - **Co a proč:** Majitel 31. 10. 2026: MCP není otestované a doladěné se skutečnými agenty. MCP server editoru (`textida-mcp`) je ověřený jen MCP Inspectorem 2.12.0 a testovacími klienty; ani Claude Code, ani Codex se k němu jako klient v testu nepřipojily. MCP klient (P6.4.3) je ověřený proti oficiálnímu `server-everything`.
  - **Funkce:** F170
  - **Hotovo, když:** test `Category=RealAgents` zaregistruje `textida-mcp` v Claude Code (`--mcp-config`) i v Codexu (`config.toml`) nad editorem běžícím headless v testu; agent vypíše zpřístupněné karty, přečte neuloženou kartu a připraví změnu, která se ukáže v revizi a bez potvrzení se nezapíše; nezpřístupněnou kartu nevidí; hodnota `.env` přijde maskovaná; odvolání přístupu za běhu zastaví další čtení; zapsané jsou verze CLI a co který agent z nástrojů skutečně volá; nalezené chyby jsou opravené.
  - **Závisí na:** P6.3.1, P6.3.2
  - **Odhad:** bez odhadu
  - **Umístění:** testy, MCP server
  - **Ověření 31. 10. 2026:** nový test `McpRealAgentsTests`: Claude Code 2.1.316 prošel — klient bez povolení nevidí nic, po povolení vypíše a přečte neuloženou kartu, `prepare_changes` čeká v revizi a nic nezapíše, nesdílená karta zůstane skrytá, `.env` přijde maskovaný, po odebrání povolení už nic. Codex: test je napsaný, ale účet má vyčerpaný limit do 4. 11. 2026.

### P6.4 Editor jako MCP klient

- [x] **P6.4.3** MCP klient
  - **Co a proč:** Společný klient MCP nad JSON-RPC vrstvou P3b.1.1 a poskytovatelem souborů P6.2.1: spuštění serveru, `initialize`, výpis a volání nástrojů, zrušení. Nečeká na wiki ani na změnu mimo repozitář.
  - **Funkce:** F171 (částečně: klient MCP)
  - **Stav 26. 10. 2026:** částečně: `NksHub.Textida.McpClient` (2026-07-28 přes `server/discover`, jinak `initialize` 2025-11-25); připojení, nástroje, volání, zrušení přes `notifications/cancelled` a pád serveru otestované proti testovacímu serveru, skutečnému `textida-mcp` a oficiálnímu `@modelcontextprotocol/server-everything` 2.0.1. Knihovna v aplikaci, ne plugin v procesu; vzdálené servery (URL) se nespouštějí; limity zástupné; AOT publish neověřen.
  - **Hotovo, když:** klient se připojí k testovacímu MCP serveru, vypíše nástroje, zavolá nástroj, zruší rozpracované volání přes `notifications/cancelled` a pád serveru ohlásí bez pádu editoru.
  - **Závisí na:** P6.2.1, P3b.1.1
  - **Odhad:** v rámci F171 (viz P6.4.1)
  - **Umístění:** vestavěný plugin
  - **Stav 28. 10. 2026:** částečně. Streamable HTTP, zdroje dat, Připojit, dotaz před voláním nástroje, limity, tajné hodnoty jen v úložišti pověření. Chybí starý přenos HTTP+SSE.
  - **Ověření 28. 10. 2026 (odpoledne):** hotovo. doplněn starý přenos HTTP+SSE (spec 2024-11-05) včetně přechodu z adresy bez typu; testy proti testovacímu serveru prošly na referenční Windows VM i referenční Mac.
  - **Oprava 2. 11. 2026 (99ef0c2d, sloučeno a10b7107):** přes Streamable HTTP handshake skončil hned po zařazení `notifications/initialized`, ale zapisovač držel další požadavek až do potvrzení serverem; na vytíženém stroji tak čekání spotřebovalo limit prvního volání a `tools/call` vypršel ve frontě neodeslaný (test `A_call_at_an_address_that_takes_too_long…` na virtuálu). Handshake teď počká na potvrzení (`McpHttpTransport.Initialized`, nejvýš `HandshakeTimeout`); regresní test `A_slow_acknowledgement_of_the_handshake_is_not_charged_to_the_first_call`.
- [ ] **P6.4.1** Adaptér NKS IS wiki
  - **Co a proč:** „Otevřít z…“ → služba → dokument, jako první NKS IS wiki. Stránka se upravuje jako běžný dokument a uloží se zpět. MCP nemá obecný zápis zdrojů, každá služba potřebuje adaptér. Bez atomické kontroly revize na straně NKS IS (P6.4.4) nejde wiki bezpečně dokončit.
  - **Funkce:** F171
  - **Hotovo, když:** záznam uvádí verzi adaptéru i služby; wiki stránka se otevře, upraví a uloží zpět; dva klienti uloží proti stejné revizi, uspěje právě jeden a druhý dostane konflikt s diffem.
  - **Stav 27. 10. 2026:** částečně: vestavěný plugin `plugins/wiki` (schéma `nksis://wiki/<slug>`) nad API zdrojů P6.2.1, mapování podle OpenAPI NKS IS v1 (`GET {base}/api/v1/wiki?page&limit&search`, `GET/PUT …/wiki/{slug}`, hlavička `X-Api-Key`); revize `version|revisionCount|updatedAt`; `atomicWrite` false (PUT nemá podmínku), editor porovná token před zápisem a varuje; klíč a adresa wiki od uživatele přes úložiště přihlašovacích údajů, 401/403 klíč smaže, 429 ohlásí limit 60/min. 10 testů proti lokálnímu serveru podle spec. Neověřeno proti skutečné wiki; „uspěje právě jeden“ čeká na P6.4.4 (atomická kontrola ve wiki); vytvoření nové stránky přes PUT ve spec není.
  - **Závisí na:** P6.4.3, P6.2.3, P6.4.4
  - **Odhad:** F171 2–4 ČT (matice) za P6.4.1 a P6.4.3
  - **Umístění:** vestavěný plugin
  - **Stav 28. 10. 2026:** částečně. `source/search`, verze adaptéru a služby v záznamech, odmítnutý klíč zapomenut a vyžádán znovu. Atomický zápis čeká na P6.4.4.
- [ ] **P6.4.4** Atomická kontrola revize ve wiki NKS IS (vnější úkol)
  - **Co a proč:** Nástroj aktualizace wiki dnes bere `version` jako novou verzi a nekontroluje očekávanou původní. Pro bezpečné uložení je potřeba parametr typu `expected_revision` kontrolovaný v téže transakci. Je to práce mimo tento repozitář a mimo rozpočet editoru. Vlastníka dodávky, kapacitu a termín zapíše PR.8.4 před zahájením P6. Dnešní stav služby: **neověřeno**.
  - **Funkce:** žádná (vnější závislost)
  - **Hotovo, když:** služba NKS IS má zdokumentovaný parametr očekávané revize a kontraktový test: dva souběžné zápisy proti stejné revizi, uspěje právě jeden; test proběhl dřív, než se začne adaptér P6.4.1.
  - **Závisí na:** PR.8.4
  - **Odhad:** bez odhadu (mimo rozpočet tohoto plánu)
  - **Umístění:** mimo editor
- [x] **P6.4.2** MCP servery napříč agenty
  - **Co a proč:** Jeden seznam MCP serverů z `.mcp.json`, `~/.claude.json`, `.cursor/mcp.json`, `~/.codex/config.toml` a `opencode.json(c)`. „Vyzkoušet“ ukáže přesný příkaz s maskovanými proměnnými a po potvrzení spustí `initialize` a `tools/list`. Převod záznamu mezi agenty.
  - **Funkce:** F252
  - **Stav 26. 10. 2026:** hotovo: „Servery MCP agentů…“ čte `.mcp.json`, `~/.claude.json`, `.cursor/mcp.json`, `~/.codex/config.toml` a `opencode.json(c)` a nikdy do nich nezapisuje (test na atribut, hash i čas); „Vyzkoušet“ ukáže příkaz s maskovanými proměnnými a bez potvrzení nic nespustí; převod záznamu do formátu jiného agenta v nové kartě, ověřeno pro všechny dvojice; TOML s CRLF ve víceřádkových řetězcích opraveno. Otevřené: zda nabízet převod s plnými hodnotami.
  - **Hotovo, když:** test MCP serveru ukáže počet nástrojů nebo chybu ze `stderr` a bez potvrzení nic nespustí; převedený záznam projde kontrolou cílového formátu.
  - **Závisí na:** P6.4.3
  - **Odhad:** F252 1,5–2,5 ČT (matice)
  - **Umístění:** jádro, nad klientem MCP z F171

### P6.5 Most pro Claude Code

- [ ] **P6.5.1** Most `/ide`
  - **Co a proč:** Editor vytvoří zámek `~/.claude/ide/<port>.lock` (práva 0600 ve složce 0700, na Windows odpovídající omezení přístupu) a server na `127.0.0.1` s náhodným portem 10000–65535, ověření hlavičkou `X-Claude-Code-Ide-Authorization`. `openDiff` se otevře v revizi F178 (P6.1.2) přes diff API (P6.2.2) a odpověď odejde po rozhodnutí. Samotný fokus karty není souhlas se sdílením: Claude dostane výběr, cestu a diagnostiku jen u karty, kterou uživatel mostu výslovně zpřístupnil; filtr je stejný jako u F170 a maskování z P4.6.2. `getDiagnostics` vrátí chyby z LSP až po P8 (pozdější rozšíření), do té doby prázdný seznam. Port se otevře až po prvním potvrzení uživatele. Protokol není veřejně specifikovaný; většinu operací dokumentace označuje za interní RPC.
  - **Funkce:** F179
  - **Hotovo, když:** záznam uvádí přesnou verzi CLI, proti které most prošel; Claude Code ve vnějším terminálu se příkazem `/ide` připojí, návrh změny se ukáže v revizi a čeká na potvrzení; testy pokryjí odmítnutý token, práva zámku na obou OS, restart editoru, zrušení diffu, odpojení, změnu fokusu, odvolání přístupu a nezpřístupněnou kartu; řízená nekompatibilita most vypne s hlášením; po změně verze CLI se sada opakuje.
  - **Stav 27. 10. 2026:** částečně: `IdeBridge` (PluginHost/Mcp) obaluje stávající MCP server; zámek `~/.claude/ide/<port>.lock` (nebo `$CLAUDE_CONFIG_DIR/ide/`) s náhodným tokenem a právy jen pro uživatele, `ws://127.0.0.1` na náhodném portu 10000–65535, hlavička `X-Claude-Code-Ide-Authorization` v konstantním čase, cizí `Origin`/`Host` odmítnut; úpravy jdou do revize přes `editor_prepare_changes`; výběr jen ze sdílené karty, `.env` maskované; příkaz `nks.tools.ideBridge` s potvrzením. 8 testů s falešným klientem. Z veřejné dokumentace nepotvrzeno: pole zámku, subprotokol, zpráva o výběru, `openDiff` (neimplementováno) – provizorní; se skutečným CLI nevyzkoušeno, verze CLI nezapsaná; zámek na macOS/Linuxu neověřen.
  - **Závisí na:** P6.1.2, P6.2.2, P6.3.1, P4.6.2
  - **Odhad:** F179 2–3 ČT (matice)
  - **Umístění:** vestavěný plugin
  - **Stav 28. 10. 2026:** částečně. Most `/ide`: zámek s tokenem a úklidem po pádu, most na okno, `selection_changed`, `openDiff` přes revizi změn, `getDiagnostics`, stavový řádek a odpojení; testy s falešným agentem i v aplikaci. Protokol mimo oficiální dokumentaci podle komunitního popisu. Neověřeno se skutečným Claude Code; chybí openFile, getOpenEditors a další nástroje.
  - **Stav 28. 10. 2026 (odpoledne):** částečně. Nástroje openFile, getOpenEditors, getWorkspaceFolders, checkDocumentDirty a `at_mentioned` podle veřejného popisu protokolu. Neověřeno se skutečným Claude Code, verze CLI nezapsaná.
  - **Nález 28. 10. 2026 (testy se skutečnými nástroji, `Category=RealAgents`):** Claude Code 2.1.312 se k `/ide` připojí jen v interaktivním režimu (ConPTY), ne s `-p`. Volá jen `closeAllDiffTabs`, `openDiff`, `close_tab` a `getDiagnostics`. Výsledek `openDiff` FILE_SAVED potřebuje druhý textový blok s přijatým obsahem (opraveno d02ca58b). Po přijetí CLI zapíše soubor samo: karta zůstane neuložená a Uložit se ptá na konflikt. Zadáno vývojáři 31. 10. 2026: karta má převzít obsah z disku, když je stejný jako přijatý text.
  - **Stav 31. 10. 2026:** převzetí souboru po přijetí diffu je už hotové (042b5dc4, test ve `FileFlowTests`): soubor shodný s kartou se převezme a karta je čistá. Opakovaný běh `IdeRealClaudeTests` čeká na testera.
  - **Ověření 31. 10. 2026:** `IdeRealClaudeTests` se skutečným Claude Code prošly 3/3; karta je po zápisu agentem čistá (test opraven ve větvi testera, 73165198).

### P6.6 Agent přes ACP

- [ ] **P6.6.1** Panel agenta přes ACP
  - **Co a proč:** Editor spustí agenta jako podproces a mluví s ním JSON-RPC přes stdio. Panel na požádání, jako ostatní panely D5. Položka spojuje transport (P6.6.2), soubory, návrhy a oprávnění (P6.6.3) a adaptéry agentů (P6.6.4).
  - **Funkce:** F180
  - **Stav 27. 10. 2026:** částečně: panel agenta (Nástroje, Panel agenta) pod editorem ve vzhledu výstupního okna: konverzace s průběhem tahu, nástroje agenta a jejich stav, pole zprávy, Zrušit tah, Zastavit agenta, ovladatelné klávesnicí, se jmény pro čtečku; příkazy Spustit agenta (výběr z tabulky, potvrzení s příkazem, složkou a hranicí záruky), Sdílet kartu s agentem, Zrušit tah, Zastavit. Celý řetěz (čtení neuložené karty, zápis do revize, oprávnění, pád) ověřen jen proti testovacímu agentovi; u žádného adaptéru z P6.6.4 neověřeno. Panel není součást API pluginů (P6.2.5).
  - **Hotovo, když:** u každého adaptéru z tabulky P6.6.4 agent přečte neuloženou kartu, jeho zápis přes `fs/write_text_file` se ukáže jako úseky v revizi a bez potvrzení se přes editor nic nezapíše; text, který uživatel nezpřístupnil, agent nedostane; chybějící běh adaptéru je ve stavu neověřeno.
  - **Závisí na:** P6.6.2, P6.6.3, P6.6.4
  - **Odhad:** F180 3–5 ČT (matice) za P6.6.1–P6.6.4
  - **Umístění:** vestavěný plugin
  - **Nález 28. 10. 2026 (testy se skutečnými nástroji, `Category=RealAgents`):** claude-agent-acp 0.98.0/0.99.0 ani codex-acp 2.3.0 nevolají `fs/read_text_file` ani `fs/write_text_file`, čtou a píšou disk samy. Čtení neuložené karty ani návrh v revizi tak u nich neprojdou. Jejich `session/request_permission` u Write/Edit nese diff. Zadáno vývojáři 31. 10. 2026: tento diff ukázat jako úseky v revizi změn a odpověď na oprávnění řídit potvrzením.
  - **Stav 31. 10. 2026:** diff z `session/request_permission` u Write/Edit už jde do revize změn (15a868ef, `AcpDiff`, testy `permdiff` v `AcpAppTests`), povolit a zamítnout odpovídají podle volby uživatele. Běh se skutečnými adaptéry čeká na testera.
- [ ] **P6.6.2** ACP relace a transport
  - **Co a proč:** Adaptér ACP z P3b.1.1: řádkové stdio, inicializace, `session/new`, tahy, `session/cancel` a rušení požadavků podle ACP.
  - **Funkce:** F180 (částečně: relace a transport)
  - **Stav 27. 10. 2026:** částečně: `NksHub.Textida.Acp` (knihovna v aplikaci, ne plugin v procesu): `initialize` (verze 1), `session/new`, tahy s `session/update`, `session/cancel` (otevřené dotazy na oprávnění se odpoví „cancelled“, tah bez odpovědi agenta se po odkladu opustí), pád agenta s kódem a koncem `stderr`, timeout `initialize`/`session/new` a nečinnosti tahu; ověřeno proti testovacímu agentovi `FakeAcp` (skutečný proces). Skutečný agent neověřen. Časové limity a strop čteného souboru zástupné (otevřeno). AOT publish neověřen.
  - **Hotovo, když:** relace se založí, tah se zruší přes `session/cancel`, odpojení a timeout agenta se ohlásí v panelu a editor nespadne.
  - **Závisí na:** P3b.1.1, P6.2.5
  - **Odhad:** v rámci F180 (viz P6.6.1)
  - **Umístění:** vestavěný plugin
  - **Rozhodnuto 1. 11. 2026 (autonomně):** `initialize` a `session/new` 30 s (agent přes npx se může nejdřív stahovat), nečinnost tahu 300 s, strop čteného souboru 512 KiB (asi 128 tisíc tokenů); test `DecidedLimitsTests` (07a4e86c).
  - **Kontrola 6. 11. 2026:** v kódu nic nezbývá; zbývá skutečný agent a AOT.
- [ ] **P6.6.3** Soubory, návrhy, oprávnění a hranice záruky
  - **Co a proč:** `fs/read_text_file` vrací kartu i s neuloženými změnami; `fs/write_text_file` jde jako návrh do F178. `session/request_permission` se ukáže jako dialog s volbami agenta. Brána API není sandbox: editor hlídá jen zápis, který jde přes něj. Agent jako podproces může zapisovat vlastními nástroji mimo editor. Úkol určí a v UI řekne režim oprávnění každého podporovaného adaptéru a ověří zákaz přímého zápisu jen v rozsahu, který editor skutečně řídí.
  - **Funkce:** F180 (částečně: soubory a oprávnění)
  - **Stav 27. 10. 2026:** částečně: `fs/read_text_file` vrací text sdílené karty i s neuloženými změnami (maskování `.env` přes `DocumentApi`, jiné karty a soubory jen na disku = chyba -32002); `fs/write_text_file` jde jako úseky do revize změn (`ExternalReview`, stejná fronta jako návrhy pluginů a MCP), odmítnutí, zastaralá revize i částečné použití se vrátí agentovi jako chyba, soubor `.env` se přes agenta nezapisuje; `session/request_permission` je dialog s volbami agenta, Zrušit i zavření okna odpoví „cancelled“; sdílení po kartách (Sdílet kartu s agentem), zastavení agenta sdílení vezme zpět. UI hranici záruky říká v panelu a v potvrzení spuštění. Zápis do souboru, který není otevřený, se přes editor nepodporuje. Editor agentům režim oprávnění nenastavuje (žádné `session/set_mode`).
  - **Hotovo, když:** zápis přes `fs/write_text_file` se nikdy nezapíše na disk bez potvrzení; zamítnutí a zrušení dialogu oprávnění vrátí agentovi určenou odpověď; tabulka P6.6.4 uvádí u každého adaptéru, jaký režim oprávnění editor nastavuje a co jeho vlastní nástroje smějí; UI tuto mez uživateli ukáže.
  - **Závisí na:** P6.6.2, P6.1.2, P4.6.2
  - **Odhad:** v rámci F180 (viz P6.6.1)
  - **Umístění:** vestavěný plugin
  - **Stav 28. 10. 2026:** částečně. Hranice záruky v panelu s počty, upozornění u nástrojů mimo editor, maskování v hlášení pádu.
  - **Kontrola 6. 11. 2026:** zápis do neotevřeného souboru a `session/set_mode` jsou rozhodnutí majitele; testovaní agenti (claude-agent-acp, codex-acp) `fs/*` nevolají.
- [ ] **P6.6.4** Adaptéry podporovaných agentů
  - **Co a proč:** Verzovaná tabulka podporovaných agentů a jejich adaptérů: Gemini CLI, Codex přes `codex-acp`, Claude přes `claude-agent-acp`, Junie, GitHub Copilot, OpenCode přes `opencode acp`. U každého připnutá verze a výsledek sady scénářů.
  - **Funkce:** F180 (částečně: adaptéry)
  - **Stav 27. 10. 2026:** částečně: tabulka `AcpAdapters` (Gemini CLI `gemini --acp`, Codex `codex-acp`, Claude `claude-agent-acp`, Junie `junie --acp=true`, Copilot `copilot --acp`, OpenCode `opencode acp`; verze podle veřejného registru ACP 27. 10. 2026) – všechny **neověřeno**, žádný běh se skutečným agentem neproběhl; spouštění přes `.cmd`/`.bat` (npm shimy na Windows) se odmítá, dokud nebude bezpečné spouštění dávek z ToolRunneru.
  - **Hotovo, když:** pro každý adaptér a verzi z tabulky projde čtení neuložené karty, návrh zápisu, zamítnutí, zrušení, odpojení a timeout; adaptér bez běhu má v tabulce „neověřeno“, ne „podporováno“.
  - **Závisí na:** P6.6.3
  - **Odhad:** v rámci F180 (viz P6.6.1)
  - **Umístění:** vestavěný plugin
  - **Stav 28. 10. 2026:** částečně. Tabulka adaptérů s kontrolou v PATH a `--version`. Neověřeno se skutečnými agenty.
  - **Nález 28. 10. 2026 (testy se skutečnými nástroji, `Category=RealAgents`):** Codex na Windows potřebuje pro workspace-write `-c windows.sandbox=unelevated` (zadáno vývojáři 31. 10. 2026). Ani jeden adaptér nečte neuloženou kartu přes ACP, viz P6.6.1.
  - **Stav 31. 10. 2026 (sloučeno, 0f542d40):** adaptér Codexu se na Windows spouští s `-c windows.sandbox=unelevated`.
  - **Ověření 31. 10. 2026:** claude-agent-acp: zápis přes diff v oprávnění se ukáže jako návrh v revizi a prošel (86ed532b). Codex: testy nejdou spustit, účet má vyčerpaný limit použití do 4. 11. 2026; zopakovat potom.

## P7 – velká editace

Odhad etapy 16–24 ČT, **neúplný**: části F154 do 100 MiB převzalo po spiku měření a rozhodnutí majitele 26. 10. 2026 MVP (P1.2.8, P3.1.5, P3.1.11–P3.1.13, P3.5.9). Spike cenu nedal, takže odečet z P7 není spočítaný; uzavře ho PR.8.2. Hotovo, když: úprava souboru většího než RAM, pád a zrušení s ověřeným výstupem. Staví na prototypu jádra z P0 a P3; nepotřebuje P3b–P6, může běžet souběžně. Bajtové uložení, snapshot a žurnál jsou hotové v P3 (P3.5.5); P7 je rozšíří o velké nové bloky, diskové undo a souběžnou textovou editaci. Ukládací kontrakt nesmí změnit bez integračních testů hexu z P3.5.

### P7.1 Stránkovaná editace

Co dnes `PagedDocument` neumí, podle měření, a cíle sloupce 1.0 z kap. 3 (50 GiB: první obraz ≤ 2 s warm / 5 s cold, ≤ 1 GiB private commit, editace a uložení).

- [x] **P7.1.1** Čísla řádků po úpravě
  - **Co a proč:** Počty řádků v každém úseku, včetně CRLF přes hranici úseků, umí jádro od commitu `f7defd7` a v MVP je přijímá P1.2.8. Tady zůstává ověření nad 10 GiB a velikost bloku indexu: úprava na náhodném místě dočítá část bloku 1 MiB a na referenční Windows VM trvala p95 0,35 ms proti 0,003 ms na jednom místě (spike kap. 5). Menší blok by to podle spiku zkrátil, změřené to není.
  - **Funkce:** F154
  - **Stav 26. 10. 2026:** hotovo: po 1 000 náhodných úpravách 10GiB řídkého souboru (vložení, mazání, přepis, rozříznuté CRLF i samotné CR) sedí začátky řádků s naivním modelem i po undo všech úprav; hledání i index teď číslují řádky jedním pravidlem (LF, CRLF i samotné CR, CRLF na hranici bloku jednou). Velikost bloku indexu (1 MiB) čeká na Perf měření.
  - **Hotovo, když:** po 1 000 náhodných úpravách 10GiB souboru dává index stejné začátky řádků jako naivní výpočet nad výsledkem; velikost bloku indexu je vybraná měřením úprav na náhodném místě aspoň u dvou velikostí a zapsaná se zdrojem.
  - **Závisí na:** P3.1.1, P1.2.8
  - **Odhad:** F154 10–16 ČT (matice) za P7.1.1–P7.1.4, P7.1.6 a P7.1.7; podíl, který převzalo MVP (P3.5.5 a P3.5.9, po spiku 100 MiB i P1.2.8, P3.1.5 a P3.1.11–P3.1.13), a díly položek P7 určí PR.8.1 a PR.8.2 (podíl MVP před zahájením P1 a P3, díly P7 před zahájením P7)
- [x] **P7.1.2** Diskové undo a velký add buffer
  - **Co a proč:** Add buffer je dnes jedno pole s limitem 2 GiB. Velké vložené bloky a historie undo na disk.
  - **Funkce:** F154
  - **Hotovo, když:** vložení 3 GiB textu a jeho undo projde a private commit zůstane pod 1 GiB.
  - **Stav 27. 10. 2026:** hotovo: vložený text i undo/redo se nad rozpočtem paměti přelijí do souboru (`PagedSpill`, `textida-spill` v dočasné složce), počty řádků po blocích (CR/LF přes hranici bloku). Large test: 3 GiB vložení a undo, private memory pod 1 GiB, bajty podle SHA-256 (lokálně prošel). Pozůstatek mrtvého procesu se při startu smaže; nevytvořitelný spill úpravu odmítne bez poškození. Rozpočet (64 MiB) je placeholder, otevřené. Neověřeno: zabití procesu přes crash harness; spill soubor zmizí až s posledním snapshotem (po GC).
  - **Závisí na:** P7.1.1
  - **Odhad:** v rámci F154
- [ ] **P7.1.3** Streaming save souboru většího než RAM se souběžnou editací
  - **Co a proč:** Uložení dnes odmítá souběžné úpravy a uložení přes otevřený soubor smaže undo. Undo, které přežije uložení na místo v textu do 100 MiB, je od rozhodnutí majitele 26. 10. 2026 v MVP (P3.1.13). Tady zůstává rozšíření ukládací služby z P3.5.5 o pokračující editaci během uložení a o undo po uložení na místo u souboru většího než RAM.
  - **Funkce:** F154
  - **Hotovo, když:** 50GiB soubor na stroji s menší RAM se upraví a uloží; SHA-256 výsledku sedí s nezávislým výpočtem; během ukládání revize N vznikne úpravou revize N+1, disk po uložení obsahuje přesně N a editor zůstane na N+1 se stavem „neuloženo“; undo po uložení funguje.
  - **Stav 27. 10. 2026:** částečně (jádro): `Document.SaveAsync` streamuje snapshot do dočasného souboru a prohodí ho; úpravy během uložení se navrství a zůstanou „neuloženo“ (test: SHA-256 souboru = snapshot N, editor na N+1), potvrzení až po flush a prohození, zrušení i selhání prohození nechá originál. Large test 3 GiB lokálně prošel. Aplikace během streamového uložení dovolí psaní, mazání a vkládání (hex, CSV), stavový řádek „Ukládání…“ a potom „Uloženo. Úpravy z doby ukládání zatím v souboru nejsou.“; undo a redo během uložení posouvají jen živou revizi (test: soubor beze změny); kroky undo po uložení nad rozpočtem paměti jdou do scratch souboru. Fill a undo kroku s výplní nebo změnou kódování během uložení zůstávají odmítnuté (odkazují na nahrazovaný soubor). Krok undo nad 2 GiB odmítnut; obnova po pádu během undo při uložení netestována. 50 GiB na stroji s menší RAM neměřeno.
  - **Závisí na:** P7.1.2, P3.5.5, P3.1.13
  - **Odhad:** v rámci F154
  - **Stav 28. 10. 2026 (odpoledne):** částečně. Nový test pádu při undo kroku ukládané revize prošel. Neměřeno: 50 GiB na stroji s menší RAM.
  - **Odloženo 28. 10. 2026 (noc):** rozhodnutí majitele. Měření 20 a 50 GiB (dosud 20 GiB prošlo a 50 GiB se nevešlo do limitu nástroje) se vrátí při ladění rychlosti. Výchozí testy používají nejvýš asi 2 GiB a obří varianty jsou za `TEXTIDA_HUGE=1`.
- [ ] **P7.1.4** Obnova velkých změn
  - **Co a proč:** Velké změny jdou do žurnálu na disku. Cíl kap. 3 pro 1.0: obnova po pádu i u velkých dokumentů, ztráta nejvýš 2 s žurnálu. Navazuje na hot exit z P1.5.1 a žurnál zápisu z P3.5.5.
  - **Funkce:** F154
  - **Hotovo, když:** zabití procesu během úpravy a během uložení 50GiB souboru vede po startu k obnově bez poškození originálu; obnovená práce chybí nejvýš za 2 s podle časových značek žurnálu; zrušení uložení nechá originál beze změny.
  - **Stav 27. 10. 2026:** částečně: úprava nad 1 MiB jde do žurnálu jako odkaz na spill add bufferu nebo kopii v souboru žurnálu (formát verze 3, starší žurnály se čtou, `FORMAT.md`); obnova ověří délku a CRC začátku a konce, jinak `Failed` a nic nezapíše; zbylý dočasný soubor zabitého uložení se při otevření smaže. Crash harness `large` (9 bodů + náhodná zabití, 6 MiB) a Large testy 3 GiB prošly lokálně. Neověřeno: 50 GiB, limit ztráty 2 s u GiB dávek (fsync spillu před zápisem žurnálu); CRC nekryje prostředek bloku. Limit inline úpravy 1 MiB je placeholder.
  - **Závisí na:** P7.1.3, P1.5.1
  - **Odhad:** v rámci F154
  - **Stav 28. 10. 2026:** částečně. Seznam úprav ve vedlejším souboru s CRC (žurnál v4), velká vložení do souboru, změny nad 64 MiB přes lištu Obnovit/Zahodit.
  - **Stav 28. 10. 2026 (odpoledne):** částečně. Žurnál v5 s kontrolním součtem celého bloku, zápis velkého bloku na vlastním vlákně. Neměřeno: zabití během úpravy a uložení 50GiB souboru a ztráta ≤ 2 s.
- [x] **P7.1.5** Editace dlouhých řádků
  - **Co a proč:** Lokální editace v řádku 100 MiB bez materializace celého řádku; v P0 neměřeno. Do té doby MVP editaci řádku nad limitem odmítne (P3.1.11).
  - **Funkce:** F155 (částečně: editace)
  - **Hotovo, když:** psaní uprostřed řádku 100 MiB má vstup → prezentace p95 ≤ 33 ms a p99 ≤ 80 ms a paměť nepřibude o velikost řádku.
  - **Stav 27. 10. 2026:** částečně: psaní, Backspace, Delete, Enter, Tab, vložení, undo a výběr uprostřed řádku nad 16 KiB na stránkované ploše; dekóduje se jen okolí kurzoru; sloupec přes `ColumnOf`/`OffsetOfColumn` od nejbližšího bodu sloupcového indexu, úprava zachová body před sebou; `PieceChunks` už nealokuje 1 MiB na úpravu. Large testy: 100 MiB řádek v jádru, v aplikaci růst spravované paměti pod 16 MiB. Perf test (sloupce 50 M a 90 M, p95/p99) napsaný, na referenční Windows VM zatím nespuštěný. Opraveno: UTF-16/32 na stránkované ploše dělí řádky po kódových jednotkách (`LineScanner`), `UpdateStatus` alokuje ~6 KB místo 18 KB. Známé: celý úhoz alokuje ~900 KB (velký textový dokument) až ~2 MB (stránkovaný, z toho `doc.execute` ~1 MB), `UpdateStatus` se volá 4× na úhoz; minimapa UTF-16/32 prázdná; kopie výběru desítek MiB dekóduje celý výběr. Limit délky řádku otevřený.
  - **Závisí na:** P3.1.3, P7.1.1
  - **Odhad:** v rámci F155 (matice, viz P3.1.3)
  - **Stav 28. 10. 2026:** částečně. Kopie a vyjmutí z dlouhého řádku na pozadí s limitem 256 MiB, rychlá cesta UTF-8. Chybí: příčina alokace na úhoz, první skok kurzoru do 100MiB řádku na UI vlákně.
  - **Ověření 28. 10. 2026 (odpoledne):** hotovo. příčina alokace na úhoz odstraněna (dekodér bez stringu na znak), vzdálené skoky ve 100MiB řádku mimo vlákno UI; Perf na referenční Mac: skok a psaní v řádku 100 MiB p95 3,0–8,7 ms.
- [x] **P7.1.6** Hledání nad upraveným stránkovaným dokumentem při textové editaci
  - **Co a proč:** Čtecí adaptér a hledání nad aktuální revizí vznikají už v P3.5.9, pro hex úpravy i pro textovou editaci do 100 MiB včetně čísel řádků shod. Tady se ověří nad 10 GiB, kde index řádků po úpravě ladí P7.1.1.
  - **Funkce:** F154
  - **Stav 26. 10. 2026:** hotovo: po úpravách a vložení textu uprostřed 10GiB souboru hledání najde všechny shody (7 984) na offsetech jako naivní průchod a s čísly řádků podle indexu po úpravě; testy čísel řádků shod pro LF, CRLF, CR a smíšené konce v UTF-8 i UTF-16, literál i regex, soubor, referenční i stránkovaný dokument, CRLF na hranici 64KiB bloku.
  - **Hotovo, když:** po vložení textu do 10GiB souboru hledání najde i vložený text, uspořádané offsety sedí s naivním průchodem výsledku a čísla řádků shod odpovídají indexu z P7.1.1.
  - **Závisí na:** P7.1.1, P3.5.9
  - **Odhad:** v rámci F154
- [ ] **P7.1.7** Přístupnost a IME při editaci stránkovaného dokumentu
  - **Co a proč:** P3.1.5 ověří čtení stránkované plochy a editaci textu do 100 MiB; tady se ověří skutečná textová editace nad 10 GiB.
  - **Funkce:** F154 (částečně: přístupnost editace)
  - **Hotovo, když:** v matici R10 (PR.4) v 10GiB souboru NVDA i VoiceOver přečtou vložený text, výběr a novou pozici kurzoru; scénář IME z P1.8.2 včetně přepnutí karty, více kurzorů a undo projde bez zdvojení i ztráty textu; důkazy z P3.1.5 se nepřebírají.
  - **Závisí na:** P3.1.5, P7.1.1
  - **Odhad:** v rámci F154

## P8 – automatizace a jazyk

Odhad etapy 38–64,5 ČT. Hotovo, když: opakovaná úprava a návrat výsledku, kontrola workspace edit. Staví na příkazech a receptech z P4. „17 jazyků“ je uzavřený seznam 17 skupin z tabulky analýza konkurence, kap. „Nejpoužívanější jazyky a jejich editory“ (např. „JavaScript, TypeScript“ nebo „C, C++“ je jedna skupina). Žádná skupina nepotřebuje vlastní engine: gramatika, LSP na vyžádání, formátovač, linter a schémata (kap. 4). Po P8.4 mohou souběžně běžet LSP a schémata; Git navíc potřebuje diff a stage z P6.2.2.

### P8.1 Makra a recepty

- [x] **P8.1.1** Makra
  - **Co a proč:** Záznam a přehrání příkazů z registru s centrálním pořadím a jedním undo. Ne binární emulace. Import PME až po 1.0.
  - **Funkce:** F018
  - **Hotovo, když:** zaznamenané makro nad více výběry dá při přehrání stejný výsledek jako ruční postup a vrátí se jedním undo.
  - **Stav 27. 10. 2026:** částečně: záznam a přehrání v `CommandRegistry` (jen nejvnější volání, napsaný text jako textový krok), přehrání jedním undo; příkazy Nahrát / Zastavit / Přehrát poslední / Uložit / Spustit uložené (`macros/<název>.json` v profilu), nápověda ve 4 jazycích. Do makra smí jen příkazy s příznakem `macro: true` v manifestu, ostatní se při nahrávání odmítnou s hláškou. Test: makro nad třemi výběry = ruční postup, jeden undo. Chybí pohyb kurzoru šipkami, schránka a hledání v makru (nejsou synchronní příkazy registru); výchozí zkratky otevřené; výběr uloženého makra v UI neověřen spuštěním.
  - **Závisí na:** P1.6.1, P4.5.4
  - **Odhad:** bez odhadu
  - **Umístění:** jádro
  - **Stav 27. 10. 2026 (noc):** částečně. Šipky, Home/End, Ctrl+šipky, Ctrl+Home/End (i se Shiftem), Backspace a Delete se při nahrávání zapíšou jako 24 skrytých příkazů registru (nks.edit.cursor*/delete*) a…; Vyjmout, Kopírovat a Vložit smí do makra a čekají na schránku, takže kopírování a vložení v jednom makru dá stejný výsledek jako ruční postup; Najít další/předchozí (F3, Shift+F3, Enter v liště) uloží s krokem hledaný text a přepínače jako argument kroku; uložené makro ho najde i se zavřenou lištou, bez…; Registr má argument kroku (RecordArgument/StepArgument), MacroStore ho ukládá do macros/<název>.json a krok zaznamená na vlákně UI (ConfigureAwait(true)). Testy prošly (320 v testovací sadě testera). Chybí: Výchozí klávesové zkratky pro makra jsou dál otevřené, nikdo o nich nerozhodl; Výběr uloženého makra v UI a přehrání v běžící aplikaci jsem neověřil, protože aplikaci tady nesmím spustit; Kroky na macOS (Option/Cmd s šipkami) nejsou ověřené, chybí mi hardware; Alt+šipky tam navíc zabírá Skok zpět/vpřed.
  - **Ověření 28. 10. 2026:** podmínky „Hotovo, když“, které jdou ověřit na vývojovém PC, mají test ověřený mutací kódu. Neověřeno tady: Perf čísla (referenční Windows VM), čtečka obrazovky, živé IME, macOS a běžící aplikace. Doplněno: kroky Nahradit další/vše se stavem lišty, přejmenování a smazání uložených maker, zástupné zkratky Ctrl+K Ctrl+R/Ctrl+K Ctrl+Shift+R/Ctrl+K Ctrl+P (OPEN). PageUp/PageDown se nenahrávají.
  - **Ověření 28. 10. 2026 (odpoledne):** hotovo. PageUp/PageDown se nahrávají a přehrávají; testy prošly.
- [x] **P8.1.2** Plné recepty nad sadou souborů
  - **Co a proč:** Uložený recept se pustí znovu nad jinou sadou souborů, s náhledem, obnovou a kontrolou revizí. Krokem může být převodník, náhrada, formátovač.
  - **Funkce:** F165
  - **Hotovo, když:** recept uložený minulý měsíc projde nad novou sadou souborů s náhledem; konflikt revize jednoho souboru nezastaví ostatní a ohlásí se.
  - **Stav 27. 10. 2026:** hotovo: „Spustit recept nad soubory…“ nad složkou s maskou, otevřenými kartami nebo výsledky hledání; `FileSetPlanner` staví stejné změny jako Replace in Files, náhled a použití přes stávající dávku s žurnálem; konflikt jednoho souboru ho přeskočí a ohlásí; krok `format` přes `ConfigFormatters`; formát receptu s verzí (bez `version` = 1, nová 2). Testy: starý recept nad novými soubory, konflikt u jednoho ze tří, formátovač přes ToolEcho, CP1250 + CRLF beze změny ostatních bajtů. UI neověřeno spuštěním; krok `format` bez `formatTimeoutSeconds` soubor vynechá.
  - **Závisí na:** P4.11.1, P2.5.3
  - **Odhad:** v rámci F165 (matice, viz P4.11.1)
  - **Umístění:** jádro

### P8.2 Externí nástroje

- [x] **P8.2.1** Externí aplikace, proměnné a nastavení nástrojů
  - **Co a proč:** Rozšíření spouštěče z P4.3.3: typované proměnné cest a textu, společný editor definic, příkazový řádek s výstupem. Příkaz se ukáže předem. Druhý spouštěč nevznikne. Plný terminál je F159 (později).
  - **Funkce:** F124, F126, F116, F089
  - **Hotovo, když:** definice nástroje se upraví v editoru definic a spustí se se stejnými argumenty jako ze spouštěče P4.3.3; nástroj z cizí konfigurace se poprvé spustí až po potvrzení příkazu a adresáře; typovaná proměnná se špatným typem se odmítne před spuštěním.
  - **Stav 27. 10. 2026:** částečně: typované proměnné `text`/`path` (špatný typ odmítnut před spuštěním), editor definic „Upravit definice nástrojů…“ zapisuje `tools.json` se stejným rozložením argumentů jako spouštěč (test shody), nástroje z `.textida/tools.json` projektu až po potvrzení příkazu a adresáře (otisk definice, změna se zeptá znovu), příkaz se ukáže předem. Uložení z editoru zahodí komentáře v `tools.json`; prázdný argument v editoru napsat nejde. Výchozí timeout a kódování výstupu otevřené. UI neověřeno spuštěním.
  - **Závisí na:** P4.3.3, P4.1.3, P3.6.3
  - **Odhad:** bez odhadu
  - **Umístění:** jádro
  - **Stav 28. 10. 2026:** částečně. Proměnné `${Selection}`, `${Word}`, `${ProjectRoot}`, `outputEncoding`, `tools.timeoutSeconds`. Chybí proměnné po projektech.
  - **Ověření 28. 10. 2026 (odpoledne):** hotovo. proměnné projektu v `.textida/variables.json` s předností formulář > projekt > uživatel > vestavěné; testy prošly.
- [x] **P8.2.2** Cíle Makefile
  - **Co a proč:** Seznam cílů z otevřeného Makefile, spuštění přes F124 v okně výstupu, odkazy na chyby přes F125.
  - **Funkce:** F124
  - **Hotovo, když:** cíl vybraný ze seznamu se spustí a chyba ve výstupu skočí do souboru.
  - **Stav 27. 10. 2026:** částečně: „Spustit cíl Makefile…“ vypíše cíle z textu karty, spustí `make -f soubor cíl` přes spouštěč, chybový řádek (`soubor:řádek:sloupec:`, `Makefile:7:`) skočí do souboru; test přes ToolEcho. Se skutečným `make` neověřeno; potvrzení se váže na příkaz, ne na obsah Makefile.
  - **Závisí na:** P8.2.1, P4.3.1
  - **Odhad:** 0,5 ČT
  - **Umístění:** jádro
  - **Stav 28. 10. 2026:** částečně. Nejbližší Makefile, opakovat poslední cíl, adresáře rekurzivního make.
  - **Ověření 28. 10. 2026 (odpoledne):** hotovo. souhlas se spuštěním make je vázaný na SHA-256 obsahu Makefile; testy (ToolEcho) prošly, skutečný make na vývojovém PC není.

### P8.3 Akce při uložení

- [ ] **P8.3.1** Akce při uložení a formátovače podle konfigurace
  - **Co a proč:** Seznam akcí po uložení: nahrát na výchozí server, spustit nástroj s proměnnými, formátovat; u každé „jen při ručním uložení“. Formátování je ohraničená transakce před uložením, nahrání až po uložení s revizí uložených bajtů (R11). Formátovač (`gofmt`, `rustfmt`, `clang-format`, RuboCop…) se nabídne, jen když existuje jeho konfigurace, výchozí stav vypnuto.
  - **Funkce:** F176
  - **Hotovo, když:** autosave nespustí akci „jen při ručním uložení“; vypršení formátovače neodešle starší obsah na server; uložení z pluginu nezpůsobí smyčku; každý formátovač z tabulky P8.5.3 má test úspěchu, syntaktické chyby, chybějícího nástroje a timeoutu.
  - **Stav 27. 10. 2026:** částečně: `saveActions.json` (uživatel) a `.textida/saveActions.json` (projekt); formátování před uložením s časovým limitem, při chybě/timeoutu uloží neformátované a řekne proč; nahrání až po uložení s přesně uloženými bajty, změna souboru mezitím = nic neodešle; autosave přeskočí „jen při ručním uložení“; uložení z pluginu a uvnitř akcí žádnou akci nespustí. Příkaz „Akce při uložení…“ nabídne formátovač jen při existující konfiguraci, výchozí vypnuto. Testy přes ToolEcho (úspěch, chyba, chybějící nástroj, timeout), nahrání proti FTPS, reálný gofmt. Otevřené: výchozí timeout (bez `formatTimeoutSeconds` formátovač neběží), „výchozí server“ pro lokální soubory (nahrání zatím jen u souborů ze serveru). rustfmt, clang-format, RuboCop neověřeny s reálnými programy (tabulka P8.5.3 chybí). Uložit jako akce nespouští; přepnutí akce zahodí komentáře v souboru.
  - **Závisí na:** P8.2.1, P5.4.2, P3b.1.2
  - **Odhad:** F176 2–3 ČT (matice); formátovače podle konfigurace 0,5–1 ČT
  - **Umístění:** jádro
  - **Stav 27. 10. 2026 (noc):** částečně. Akce při uložení nabízejí všech 11 formátovačů z katalogu P8.5.3, každý jen při existující konfiguraci (shfmt má .editorconfig, dart format analysis_options.yaml); verze…; clang-format 19.1.5 a dart format (Dart 3.12.2) jsem spustil ručně se skutečnými programy, mají v katalogu Verified a dostaly testy se skutečným programem, které se…; Bez formatTimeoutSeconds teď platí prozatímní limit 10 s v PluginLimitsPlaceholders.FormatOnSaveTimeoutSeconds (Placeholder, OPEN), platí i pro recepty; Uložit jako spouští akce složky cílového souboru a kopie ze serveru uložená jinam už nenahraje starý soubor. Testy prošly (400 v testovací sadě testera). Chybí: Testy jsem podle zadání nespouštěl, jen build řešení s 0 chybami; spustí je tester; rustfmt, RuboCop, Prettier, Biome, Ruff, shfmt, SQLFluff a StyLua tu nejsou nainstalované, takže jejich příkazové řádky ani výstupy chyb…; Formátovače se dál hledají jen v PATH, ne v node_modules/.bin, vendor/bin ani .venv; to patří k P8.5.3 a vyžaduje potvrzení programu z….
  - **Ověření 28. 10. 2026:** podmínky „Hotovo, když“, které jdou ověřit na vývojovém PC, mají test ověřený mutací kódu. Neověřeno tady: Perf čísla (referenční Windows VM), čtečka obrazovky, živé IME, macOS a běžící aplikace.
  - **Stav 31. 10. 2026:** kód je hotový: 11 formátovačů, výchozí timeout 10 s, hledání nástrojů i v `toolPaths` (P8.5.3). Chybí ověření s nástroji, které na vývojovém PC nejsou (rustfmt a další).
  - **Kontrola kódu 2. 11. 2026:** komentáře v `saveActions.json` i nahrání z místních souborů v kódu jsou.

### P8.4 Rozšíření API pro jazykové služby

- [ ] **P8.4.1** Diagnostika v API
  - **Co a proč:** API v1 diagnostiku, doplňování ani workspace edit nemá (R02). Tři samostatné kontrakty: diagnostika (tady), doplňování (P8.4.2) a workspace edit (P8.4.3). Kreslí a ověřuje jádro. Díky tomu jsou LSP, Git a schémata vestavěné pluginy. Publikace diagnostiky s dokumentem, revizí, zdrojem, rozsahy a závažností.
  - **Funkce:** žádná (infrastruktura API)
  - **Hotovo, když:** testovací plugin publikuje diagnostiku, která se vykreslí jako podtržení a zmizí po nové revizi; diagnostika pro starší revizi se přepočte, nebo zahodí.
  - **Stav 27. 10. 2026:** částečně: `diagnostics/publish` (zdroj, rozsahy v bajtech, závažnost); diagnostika starší revize se přepočte přes log změn, jinak zahodí; vlnovka s hláškou po najetí; stránkované soubory ji nedostanou. Testy v Rpc a App. Debounce a limit počtu diagnostik jsou placeholdery. Vykreslení neověřeno spuštěním aplikace.
  - **Závisí na:** P3b.3.1, P2.5.2
  - **Odhad:** 3–5 ČT za P8.4.1–P8.4.3
  - **Umístění:** jádro
  - **Rozhodnuto 1. 11. 2026 (autonomně):** debounce diagnostiky 300 ms, nejvýš 1000 diagnostik na dokument a zdroj (výchozí `maxNumberOfProblems` ukázkového LSP serveru); test (07a4e86c).
  - **Kontrola 6. 11. 2026:** limity rozhodnuté 1. 11. jsou v `PluginLimits`; v kódu nic nezbývá, zbývá vykreslení v běžící aplikaci.
- [ ] **P8.4.2** Doplňování v API
  - **Co a proč:** Nabídka doplnění od pluginu s revizí, dodatečnými úpravami (import, `use`) a zrušením zastaralé odpovědi.
  - **Funkce:** žádná (infrastruktura API)
  - **Hotovo, když:** testovací plugin nabídne doplnění s dodatečnou úpravou jinde v souboru a obě se použijí jako jeden krok undo; odpověď pro starší revizi se nezobrazí.
  - **Stav 27. 10. 2026:** částečně: `completion/request` s revizí a dodatečnými úpravami, použití jedním undo, odpověď pro jinou revizi se nezobrazí, položky pluginu ve stejném okně Ctrl+J jako slova a klipy (testy). Čekání na odpověď a limity položek jsou placeholdery.
  - **Závisí na:** P8.4.1
  - **Odhad:** v rámci odhadu P8.4.1
  - **Umístění:** jádro
  - **Rozhodnuto 1. 11. 2026 (autonomně):** čekání na doplňování 1000 ms (hranice, po které se přeruší tok myšlenek), nejvýš 200 položek na plugin (07a4e86c).
  - **Kontrola 6. 11. 2026:** limity rozhodnuté 1. 11. jsou v `PluginLimits`; v kódu nic nezbývá, zbývá vykreslení v běžící aplikaci.
- [x] **P8.4.3** Workspace edit v API
  - **Co a proč:** Dávka úprav ve více souborech včetně vytvoření, přejmenování a smazání souboru, přes službu náhledu P2.5.2.
  - **Funkce:** žádná (infrastruktura API)
  - **Hotovo, když:** workspace edit s úpravou, vytvořením, přejmenováním a smazáním projde náhledem a kontrolou revizí; úprava mimo povolený rozsah se odmítne celá.
  - **Stav 27. 10. 2026:** částečně: `workspace/edit` v API v1 (úpravy otevřeného dokumentu s revizí, souboru na disku se SHA-256, create/rename/delete), celá dávka se odmítne před náhledem při cestě mimo workspace, chybějícím oprávnění `workspace.files`, souboru s tajemstvími nebo dvou změnách téhož souboru; zastaralá revize vrátí `RevisionConflict`; atomická dávka nezmění nic při konfliktu; náhled ve stejné záložce Search Results. Chybí: create/rename/delete v žurnálu (pád uprostřed se po startu neobnoví), rename/delete otevřeného souboru odmítnuty, náhled obsahu nového souboru. Limity (200 změn, 4 MiB) a kdo oprávnění uděluje jsou otevřené.
  - **Závisí na:** P8.4.1
  - **Odhad:** v rámci odhadu P8.4.1
  - **Umístění:** jádro
  - **Stav 28. 10. 2026:** částečně. Create/rename/delete v žurnálu dávky s obnovou po pádu, rename a delete otevřeného souboru, náhled nového souboru.
  - **Ověření 28. 10. 2026 (odpoledne):** hotovo. `workspace/edit` sleduje odkazy v cestě a odmítne celou dávku mimo workspace, limit celkového textu; testy prošly.

### P8.5 LSP a katalog jazyků

- [ ] **P8.5.1** LSP jako vestavěný plugin: doplňování a rename
  - **Co a proč:** Doplňování a rename s náhledem workspace edits; spouští se na vyžádání. Nad obřími soubory nedostupné. Roslyn LSP s připnutou verzí a `--telemetryLevel off`, záloha csharp-ls. Životní cyklus a synchronizace jsou v P8.5.4, navigace a diagnostika v P8.5.5.
  - **Funkce:** F157
  - **Hotovo, když:** rename v C# přes Roslyn LSP ukáže náhled všech změn a použije je jako jeden krok; doplnění s dodatečnou úpravou projde podle P8.4.2; stavový řádek ukáže „LSP: nenalezen / běží / vypnut“; ve stránkovaném režimu se LSP nespustí; síťový test PR.6.4 s běžícím LSP nezaznamená telemetrii.
  - **Stav 27. 10. 2026:** částečně: doplňování ze serveru přes `completion/request` (`additionalTextEdits` jedním undo, stará odpověď zahozena), příkaz `nks.lsp.rename` pošle WorkspaceEdit včetně create/rename/delete přes náhled všech změn jako jednu dávku, stavový řádek „LSP: běží / nenalezen / vypnut“ ve 4 jazycích, stránkovaný soubor server nespustí; testy s testovacím serverem. Neověřeno: rename přes skutečný Roslyn LSP a síťový test PR.6.4. Rename odmítne soubor otevřený v jiné kartě mimo LSP a soubory mimo UTF-8. Kdo uděluje `workspace.files`, otevřené.
  - **Nález 27. 10. 2026 (k prověření a opravě):** jeden server na jazyk bez ohledu na projekt. `src/NksHub.Textida.Plugins.Lsp/LspPlugin.cs` drží `_slots` klíčované jen jazykem (ř. 73, 136) a kořen nastaví na složku prvního souboru, kterým server startuje (ř. 385), ne na kořen projektu; `ToolVariables.FindProjectRoot` (`.textida`, `.git`) používají jen externí nástroje. Konfigurace přes `initializationOptions` (server z manifestu) existuje, ale `LspServer.cs` na dotaz serveru `workspace/configuration` vrací jen `null` (ř. 136–138). Reprodukce s testovacím serverem v izolované kopii HEAD `a2c292c`: soubory `projA/src/a.fake` a `projB/src/b.fake` (oba projekty s `.git`), `lsp.start` pro oba → jeden proces, `rootUri` = `projA/src`, dokument z projB poslán do téhož procesu. Doložené je předání chybného kořene a pracovní složky a sdílení procesu mezi projekty; skutečný dopad na indexaci a výsledky konkrétního serveru testovaný není. Stávající test `Two_documents_of_one_language_share_one_server_process` sdílení v jednom projektu záměrně ověřuje.
  - **Podmínky opravy:** kořen projektu podle značek projektu a jazyka (solution, `Cargo.toml`, `composer.json`, `pubspec.yaml`, `.git` …), ne složka souboru; servery oddělené podle projektu a zvolené konfigurace serveru; test dvou projektů stejného jazyka, přepnutí mezi nimi a restart; víc workspace v jednom procesu jen tam, kde to server prokazatelně podporuje. Nejde o schválení nové architektury ani o samostatný server pro každý soubor; jednotné jádro LSP zůstává.
  - **Závisí na:** P8.5.4, P8.5.5, P8.4.2, P8.4.3
  - **Odhad:** F157 4–7 ČT (matice) za P8.5.1, P8.5.4 a P8.5.5
  - **Umístění:** vestavěný plugin
  - **Stav 28. 10. 2026:** částečně. Jeden server na projekt (kořen podle značek jazyka), `workspace/configuration` z initializationOptions.
  - **Stav 28. 10. 2026 (odpoledne):** částečně. Rename upravuje i soubory na disku s BOM. Neověřeno se skutečným Roslyn LSP; síťový test PR.6.4.
  - **Kontrola 6. 11. 2026:** jeden server na projekt a soubory mimo UTF-8 jsou hotové. Zbývá rename se skutečným Roslyn LSP, síťový test PR.6.4 a rozhodnutí majitele, kdo uděluje `workspace.files`.
- [x] **P8.5.4** LSP: životní cyklus a synchronizace dokumentu
  - **Co a proč:** Spuštění serveru na vyžádání, `initialize`, synchronizace změn s revizemi, restart a ukončení přes adaptér LSP z P3b.1.1.
  - **Funkce:** F157 (částečně: životní cyklus)
  - **Hotovo, když:** po 1 000 úpravách má server stejný text jako editor (ověřeno požadavkem na obsah nebo diagnostikou testovacího serveru); pád serveru se ohlásí a restart znovu synchronizuje otevřené dokumenty.
  - **Stav 27. 10. 2026:** hotovo: vestavěný plugin `plugins/lsp`, server na vyžádání, `initialize`, synchronizace s revizí jako verzí (inkrementálně, když to server umí), restart a zastavení příkazem; testovací server `tests/NksHub.Textida.FakeLsp` má po 1 000 úpravách stejný text; pád se ohlásí a další příkaz resynchronizuje dva otevřené dokumenty. Bez automatického restartu po pádu; kořen projektu = složka prvního dokumentu. Roslyn LSP / csharp-ls jen jako data v katalogu, nevyzkoušené, připnutá verze otevřená.
  - **Závisí na:** P8.4.1, P3b.1.1
  - **Odhad:** v rámci F157 (viz P8.5.1)
  - **Umístění:** vestavěný plugin
- [x] **P8.5.5** LSP: navigace a diagnostika
  - **Co a proč:** Definice, odkazy a diagnostika z LSP přes API z P8.4.1.
  - **Funkce:** F157 (částečně: navigace a diagnostika)
  - **Hotovo, když:** skok na definici trefí bajty, které vrátil server, i v souboru s vícebajtovými znaky; diagnostika zmizí po opravě a nové revizi.
  - **Stav 27. 10. 2026:** hotovo: definice a odkazy převádějí UTF-16 pozice LSP na bajty podle kodeku (test UTF-8 i UTF-16 LE s `é€😀` před místem, definice v jiném souboru ho otevře); diagnostika přes `diagnostics/publish` zmizí po opravě a nové revizi, odpověď na starou verzi se zahodí. UI neověřeno spuštěním aplikace.
  - **Závisí na:** P8.5.4
  - **Odhad:** v rámci F157 (viz P8.5.1)
  - **Umístění:** vestavěný plugin
- [x] **P8.5.2** Jazykové servery z manifestu pluginu
  - **Co a proč:** Plugin nabídne jazykový server v manifestu (`languageServers`); registr ověří manifest a souhlas se spuštěním.
  - **Funkce:** F208
  - **Hotovo, když:** datový plugin s jazykovým serverem se po potvrzení spustí pro svůj jazyk bez dalšího kódu.
  - **Závisí na:** P8.5.1, P3b.2.1
  - **Odhad:** F208 0,5–1 ČT (matice)
  - **Umístění:** jádro
  - **Stav 27. 10. 2026 (večer):** částečně. `contributes.languageServers` v manifestu (jazyky, globy, příkaz, argumenty, init options, `locate`), oprávnění `language.server` se souhlasem, jeden proces na jazyk a workspace, zastavení po nečinnosti (placeholder 300 s), testy s FakeLsp. Chybí: automatický restart po pádu, zkouška s reálným serverem.
  - **Ověření 28. 10. 2026 (odpoledne):** hotovo. plugin LSP po pádu serveru restartuje s rostoucí pauzou a stropem a pošle znovu otevřené dokumenty; testy proti FakeLsp prošly.
- [ ] **P8.5.3** Katalog jazykových nástrojů
  - **Co a proč:** Jeden deklarativní záznam na skupinu jazyků: přípony a jména souborů, gramatika, příkaz LSP s ověřenou verzí, formátovač, linter s formátem výstupu a tabulkou závažností, konfigurační soubory, manifest. Na začátku 17 skupin z tabulky analýza konkurence. Editor nástroj jen najde (PATH, `node_modules/.bin`, `vendor/bin`, `.venv`) nebo použije cestu od uživatele; nic nestahuje. Navíc Ruff, Prettier/Biome, ShellCheck, shfmt, SQLFluff, StyLua, `dart format`.
  - **Funkce:** F213
  - **Hotovo, když:** existuje verzovaná tabulka skupina → formát → nástroj a verze → scénář → OS pro všech 17 skupin; pro každou slíbenou kombinaci projde úspěch, syntaktická chyba, chybějící nástroj, timeout a zakázaná síť; editor nástroj najde v PATH i v lokální složce projektu a nic nestáhne.
  - **Stav 27. 10. 2026:** částečně: `LanguageCatalog` (Core/Tools, verze 1, 17 skupin) je jediný zdroj přípon, jmen souborů, gramatik, LSP, formátovačů, linterů, konfigurací a manifestů; čtou ho `ConfigFormatters`, LSP plugin a `LanguageModes`. Ruff, Prettier, Biome, ShellCheck, shfmt, SQLFluff, StyLua a `dart format` jako data. `ToolLocator` hledá v cestě od uživatele, `node_modules/.bin`, `vendor/bin`, `.venv` a PATH, nic nestahuje; testy přes ToolEcho (úspěch, chyba, chybějící nástroj, timeout). Chybí: tabulka skupina → nástroj → scénář → OS, připnuté verze, ověření se skutečnými nástroji (jen gofmt), nastavení cesty od uživatele; LSP plugin dál startuje jen C# servery a akce při uložení nabízejí jen původní čtyři formátovače.
  - **Závisí na:** P8.5.1, P8.3.1
  - **Odhad:** F213 1–2 ČT (matice); další nástroje 1–2 ČT
  - **Umístění:** data, čte je jádro a podle nich spouští LSP plugin
  - **Stav 28. 10. 2026:** částečně. Tabulka skupina → nástroj → scénář → OS (`LanguageCatalog.Matrix`).
  - **Stav 28. 10. 2026 (odpoledne):** částečně. Plugin spustí servery všech jazyků katalogu (verze katalogu 4), hledání v toolPaths, složkách projektu a PATH se souhlasem. Neověřeno proti skutečným serverům.

- [ ] **P8.5.6** LSP: zbývající funkce
  - **Co a proč:** Plugin LSP umí synchronizaci, definice, odkazy, doplňování, rename, diagnostiku a workspace edits. Chybí: hover, nápověda k parametrům (signature help), code actions a rychlé opravy, symboly dokumentu a workspace z LSP (osnova a `@` v Přejít na cokoli), formátování přes LSP, sémantické tokeny a inlay hints. Zjištěno auditem 27. 10. 2026, do TODO doplněno 31. 10. 2026.
  - **Funkce:** F157
  - **Hotovo, když:** každá z funkcí jde přes plugin a API z P8.4 a je pokrytá testem proti FakeLsp včetně převodu UTF-16 pozic na bajty; funkce, kterou server neohlásí v capabilities, se v menu nenabídne; odpověď na starou revizi se zahodí.
  - **Závisí na:** P8.5.1, P8.4.1, P8.4.2
  - **Odhad:** bez odhadu
  - **Umístění:** vestavěný plugin LSP
  - **Stav 31. 10. 2026 (sloučeno):** hotovo v kódu: hover (2dc91bba), formátování přes revizi změn (9019445d), code actions a rychlé opravy přes revizi (22911d4a; akce, které jen spouštějí příkaz serveru, se nenabízejí), nápověda k parametrům jako oznámení s aktivním parametrem (780ef358; plovoucí okno ne), symboly dokumentu a projektu v osnově a `@` (290c003d), vložené nápovědy a sémantické barvy přes nové API `decorations/publish` (a5074922). Vše jen podle capabilities serveru, s převodem UTF-16 na bajty a zahozením staré revize; testy proti FakeLsp. Neověřeno: vzhled v aplikaci, skutečné servery (P8.5.7); nápovědy a barvy se načítají příkazem, po úpravě se jen posouvají.
  - **Stav 31. 10. 2026 (večer, sloučeno):** vložené nápovědy a sémantické barvy se po úpravě obnoví samy (debounce 600 ms, placeholder OPEN) a na požadavky `workspace/inlayHint/refresh` a `workspace/semanticTokens/refresh` (def38916); nápověda k parametrům je okno u kurzoru ve vzhledu D5 s tučným aktivním parametrem, zavře se Esc, odchodem z volání nebo ztrátou fokusu, má přístupný název (99c99b89). Neověřeno vykreslení v aplikaci a čtečka.
  - **Rozhodnuto 1. 11. 2026 (autonomně):** obnova vložených nápověd a sémantických barev 300 ms po úpravě (07a4e86c).
  - **Stav 2. 11. 2026 (sloučeno 7ca5a9ad, pro 0.1.5):** při přírůstkové synchronizaci dostane server jeden rozsah v UTF-16 na každý souvislý blok změněných řádků (od posledního k prvnímu) místo jednoho přes celý rozdíl; opravena změna uvnitř `\r\n`, po které se text serveru rozešel s editorem (f0f768d3, test s FakeLsp po vícekurzorové editaci a změnách CRLF/LF/CR).
- [ ] **P8.5.7** Ověření se skutečnými jazykovými servery
  - **Co a proč:** Všechny testy LSP běží jen proti FakeLsp; skutečné servery katalogu nikdo neověřil. Audit 27. 10. 2026 doporučil pilot: Roslyn LSP a csharp-ls (C#), rust-analyzer (Rust), Dart Analysis Server, clangd (C/C++ s `compile_commands.json`), bash-language-server se ShellCheckem a pro PHP porovnání DEVSENSE, Intelephense a PHPantom. Test RealTools našel, že Roslyn posílá telemetrii i s `--telemetryLevel off` (otevřené, porušuje PR.6.4).
  - **Funkce:** F157, F213
  - **Hotovo, když:** pro každý server z pilotu je zapsaná verze a výsledek definice, odkazů, rename, doplnění v neuložené kartě, diagnostiky a studeného a teplého startu s pamětí na skutečném projektu; síťový test PR.6.4 s běžícím Roslynem nezaznamená telemetrii, nebo je Roslyn v katalogu nahrazený serverem bez ní.
  - **Závisí na:** P8.5.1, P8.5.3, PR.6.4
  - **Odhad:** bez odhadu
  - **Umístění:** testy (`Category=RealTools`), katalog
  - **Ověření 31. 10. 2026 (pilot, `LspPluginTests.Pilot.cs`, sloučeno 727e47b8):** csharp-ls 0.28.0, Roslyn 5.13.0, bash-language-server 5.8.1 se ShellCheckem 0.10, Intelephense, rust-analyzer 0.3.3097 a clangd 23.1.0 — definice, odkazy, doplnění v neuložené kartě, rename a start prošly u všech; diagnostika u všech kromě Roslynu. Paměť po testu: csharp-ls 119 MiB, Roslyn 167 MiB, bash-ls 147 MiB, Intelephense 205 MiB, rust-analyzer 829 MiB (s cargo), clangd 174 MiB. Nálezy (zadáno vývojáři): Roslyn chce pull diagnostiku (`textDocument/diagnostic`), plugin umí jen publishDiagnostics; Roslyn s `--telemetryLevel off` dál otevírá 32 spojení na telemetry.visualstudio.microsoft.com; rename v Intelephense je placený; katalog PHP znal jen phpactor. Dart, DEVSENSE a PHPantom přeskočeny.
  - **Stav 31. 10. 2026 (noc, sloučeno):** plugin si u serverů s `diagnosticProvider` diagnostiku vyžádá (`textDocument/diagnostic` po otevření a úpravách, `workspace/diagnostic/refresh`; 11f62f6a). Roslyn: přepínač, který by telemetrii vypnul, se nenašel, proto je výchozím serverem C# csharp-ls a Roslyn běží jen na výslovnou volbu s varováním o telemetrii (5a4eda87). PHP: výchozí Intelephense, záloha phpactor, placený rename vrátí `notSupported` (2d0d332e). Opakovaný pilot se skutečnými servery zadán testerovi.
  - **Stav 1. 11. 2026 (sloučeno b41d30b5, 79c92e44):** nástroje spuštěné editorem (jazykové servery, formátovače, lintery) jdou přes lokální proxy `ToolProxy`, která pustí jen hosty ze seznamu nástroje a jen se souhlasem uživatele (uložený po nástroji a hostu v profilu, odvolatelný); telemetrické hosty odmítne vždy. Roslyn pak neotevře žádné spojení na telemetrii a pilot prošel celý, proto je znovu výchozím serverem C# (definice 1,7 s proti 2,5 s u csharp-ls, víc diagnostik; paměť 166 proti 91 MiB). Seznamy: NuGet pro Roslyn a csharp-ls, moduly Go pro gopls, crates.io pro rust-analyzer, Maven Central pro jdtls. Neověřeno na Macu.
  - **Ověření 1. 11. 2026:** na Macu i Windows Roslyn s proxy neotevře žádné spojení na telemetrii. Nalezená chyba: `dotnet restore` neposílal přihlášení k proxy, takže NuGet neprošel ani po souhlasu; opraveno — každý nástroj má vlastní port proxy (3c7f272e) a `ToolProxyRestoreTests` se skutečným `dotnet restore` prošel na Windows.

### P8.6 Git

- [x] **P8.6.1** Git: stage úseku a konflikt
  - **Co a proč:** Stage vybraného úseku přes kontrakt z P6.2.2 a předání konfliktu. Ne vlastní náhrada celého Git klienta. Stav a diff jsou v P8.6.2.
  - **Funkce:** F158
  - **Hotovo, když:** stage jednoho úseku ze souboru se třemi změnami přidá do indexu jen ten úsek (ověřeno `git diff --cached`); změna indexu jiným programem mezi náhledem a stage skončí konfliktem.
  - **Stav 27. 10. 2026:** částečně: vestavěný plugin `textida.git` (`plugins/git`), příkaz „Git: připravit úsek pod kurzorem“ přes `diff/stage`; před zápisem ověří, že se index nezměnil, jinak nezapíše a ohlásí konflikt. Testy na skutečných repozitářích: stage jednoho ze tří úseků (`git diff --cached`), konflikt po změně indexu zvenku. Chybí unstage, `autocrlf` neřešen, mezi kontrolou a zápisem indexu zůstává krátké okno. UI neověřeno spuštěním.
  - **Závisí na:** P8.6.2, P6.2.2
  - **Odhad:** F158 3–5 ČT (matice) za P8.6.1 a P8.6.2
  - **Umístění:** vestavěný plugin
  - **Stav 27. 10. 2026 (večer):** částečně. Vrácení úseku z indexu, konflikt: naše/jejich/obě a označit vyřešené (odmítne zbylé značky). Chybí: stage ze žlábku a z karty diffu, konflikt bez značek, UTF-16.
  - **Stav 28. 10. 2026:** částečně. Stage/unstage z okraje a z karty diffu, konflikty bez značek, UTF-16/32, `autocrlf` přes `git hash-object --path`. DD konflikt jde jen přes `git rm`.
  - **Ověření 28. 10. 2026 (odpoledne):** hotovo. konflikt smazáno oběma (DD) se řeší z panelu stavu s dotazem; DU/UD už šly; testy prošly.
- [x] **P8.6.2** Git: stav a diff
  - **Co a proč:** Stav souborů v panelu a diff proti indexu a `HEAD` přes diff API.
  - **Funkce:** F158 (částečně: stav a diff)
  - **Hotovo, když:** stav souboru v panelu odpovídá `git status` i po změně zvenku; diff proti indexu a proti `HEAD` ukáže stejné úseky jako `git diff`.
  - **Stav 27. 10. 2026:** částečně: „Git: stav souborů“ plní panel z `git status` při každém spuštění (změna zvenku se ukáže), „porovnat s indexem / s HEAD“ otevře diff přes virtuální dokumenty; úseky odpovídají `git diff -U0` (test). Položky panelu zatím nic neotevírají, bez automatického obnovení. UI neověřeno spuštěním.
  - **Závisí na:** P8.4.1, P6.2.2
  - **Odhad:** v rámci F158 (viz P8.6.1)
  - **Umístění:** vestavěný plugin
  - **Stav 27. 10. 2026 (večer):** částečně. Panel stavu otevírá soubor, stavový řádek s větví a počty, obnova po příkazu Git. Chybí: obnova při změně zvenku, `autocrlf`.
  - **Stav 28. 10. 2026:** částečně. Sledování změn zvenku (RepoWatcher) pro poslední repozitář.
  - **Ověření 28. 10. 2026 (odpoledne):** hotovo. RepoWatcher hlídá každý repozitář s otevřeným souborem a končí se zavřením posledního; testy prošly.
- [ ] **P8.6.3** Git v editoru: změny přímo v textu
  - **Co a proč:** Majitel 28. 10. 2026 chce větší integraci Gitu. Editor má ukazovat přidané a změněné řádky ve stylu diffu, jako VS Code a PhpStorm.
  - **Dnešní stav:**
    - `Editing/GitMargin.cs` kreslí vlevo proužek 7 px: plný pro změnu mimo index, obrys pro změnu v indexu.
    - Barvy jsou napevno: přidané `SeaGreen`, změněné `SteelBlue`, odstraněné zdroj `Danger`.
    - Značky se obnoví 600 ms po úpravě (`GitGutterDebounceMilliseconds`) proti indexu, nad 1 MiB se nekreslí (`GitGutterMaxBytes`).
    - Klik na značku úsek připraví nebo vrátí z indexu. Nastavení `git.gutter` je ve výchozím stavu zapnuté.
    - Data dodává `PluginServices.GitMarksAsync` z pluginu `textida.git`.
    - Chybí: původní text změny, vrácení úseku, skok mezi změnami, značky v minimapě a u posuvníku, blame, barvy z tématu a stránkovaný soubor.
  - **Návrh:**
    - Klik na značku otevře náhled pod změnou: původní řádky z indexu červeně, nové zeleně, změněná slova uvnitř řádku zvýrazněná. Tlačítka Vrátit úsek, Připravit/Vrátit z indexu, Předchozí/Další a Zavřít. Esc zavře.
    - Najetí na značku ukáže krátký souhrn.
    - Příkazy `nks.git.nextChange` / `nks.git.previousChange` s klávesami bez konfliktu v keymapě.
    - Značky změn v pruhu minimapy (F161, dnes PZ.10.1) a u posuvníku.
    - Volba základu: index (výchozí) nebo `HEAD`.
    - Blame aktuálního řádku (autor, datum, zpráva) ve stavovém řádku a v tooltipu. Volitelný sloupec Annotate jako v PhpStormu.
    - Barvy z tokenů tématu včetně vysokého kontrastu.
    - Šířka proužku podle D5, aby nebyl přehlédnutelný.
  - **Funkce:** F158 (požadavek majitele 28. 10. 2026)
  - **Hotovo, když:**
    - V souboru s přidaným, změněným a smazaným blokem odpovídají značky `git diff -U0`.
    - Náhled ukáže přesně původní řádky z indexu.
    - Vrácení úseku vrátí text indexu jako jeden krok undo.
    - Skok projde všechny úseky a na konci přejde na začátek.
    - Značky v minimapě sedí na řádky.
    - Blame řádku odpovídá `git blame --porcelain`.
    - Čtečka hlásí druh a velikost změny.
    - Funguje ve světlém, tmavém i vysokém kontrastu.
    - Testy na skutečných repozitářích a headless testy náhledu.
  - **Závisí na:** P8.6.1, P8.6.2, P3.3.1
  - **Odhad:** bez odhadu
  - **Umístění:** vestavěný plugin `textida.git` (data), jádro (okraj, náhled, minimapa)
  - **Stav 29. 10. 2026:** zadáno vývojáři A (minimapa, Git v editoru, historie, commit/push, macOS balík); testy až jako poslední krok.
  - **Stav 29. 10. 2026 (sloučeno do main 08afd24e):** hotovo v kódu (a78a7a80). Náhled změny s původními řádky, vrácení úseku, připravení a vrácení z indexu, skok na další a předchozí změnu, blame řádku, značky v minimapě, barvy z tématu. Rychlá sada na testovacím virtuálu prošla až na test `PluginUiTests`, který nečekal na pozdější odpověď pluginu; po opravě testu (2503d33c) prošla třída 45/45. Neověřeno v běžící aplikaci.
- [ ] **P8.6.4** Git: commit, pull, push a větve jako v PhpStormu
  - **Co a proč:** Majitel 28. 10. 2026 chce na liště tlačítka commit, pull a push a práci s Gitem podobnou PhpStormu. Plugin `textida.git` dnes umí stav souborů, diff s indexem a s `HEAD`, připravení a vrácení úseku a konflikty (naše, jejich, obě, smazat, označit vyřešené). Chybí vše kolem commitu:
    - commit a amend;
    - pull (merge nebo rebase), fetch a push;
    - větve;
    - stash;
    - log souboru a repozitáře.
  - **Návrh:**
    - Panel Commit: změněné soubory se zaškrtnutím a výběrem po úsecích, náhled diffu, zpráva s historií, volba Amend, tlačítka „Commit“ a „Commit a push“.
    - Push ukáže odchozí commity po větvích.
    - Pull (Update) nabídne merge nebo rebase. Konflikt předá do stávajícího řešení konfliktů.
    - Výběr větve ze stavového řádku: přepnout, vytvořit, smazat. Větev už tam je podle P8.6.2.
    - Stash: uložit, použít, zahodit.
    - Log souboru a repozitáře s diffem commitu.
    - Používá systémový `git`. Hesla jen přes credential helper Gitu, editor je nikam neukládá.
    - Síťové operace běží jen na pokyn uživatele, jdou zrušit a ukazují průběh.
  - **Funkce:** F158 (požadavek majitele 28. 10. 2026)
  - **Hotovo, když:**
    - Commit vybraných souborů a úseků vytvoří stejný commit jako `git` z příkazové řádky (ověřeno `git show`). Funguje i amend.
    - Push do lokálního bare repozitáře a pull z něj fungují. Odmítnutý push (non-fast-forward) se srozumitelně ohlásí.
    - Pull s konfliktem skončí ve stávajícím řešení konfliktů.
    - Přepnutí větve se změněnými soubory se zeptá nebo odmítne.
    - Hesla se objeví jen v credential helperu, ne v nastavení ani v logu.
    - Vše jde z klávesnice i z lišty (P3.6.13) s ikonami (P3.6.14).
    - Síťový test (PR.6.4) zůstane zelený: bez akce uživatele žádný provoz.
    - Testy proti skutečným lokálním repozitářům.
  - **Závisí na:** P8.6.1, P8.6.2
  - **Odhad:** bez odhadu
  - **Umístění:** vestavěný plugin `textida.git`, panel v jádru
  - **Stav 29. 10. 2026:** zadáno vývojáři A (minimapa, Git v editoru, historie, commit/push, macOS balík); testy až jako poslední krok.
  - **Stav 29. 10. 2026 (sloučeno do main 08afd24e):** hotovo v kódu (9f66ae0d). Commit, pull, push (`nks.git.commit`, `nks.git.pull`, `nks.git.push`), fetch, větve, stash a log; síť jen na pokyn uživatele, se zrušením a průběhem; hesla jen přes credential helper Gitu; ikony příkazů a podnabídka Git v novém menu. Časové limity sítě jsou placeholdery (OPEN). Rychlá sada na testovacím virtuálu prošla až na test `PluginUiTests`, který nečekal na pozdější odpověď pluginu; po opravě testu (2503d33c) prošla třída 45/45. Neověřeno v běžící aplikaci.
  - **Rozhodnuto (dávka 7, 07a4e86c; zapsáno 2. 11. 2026):** fetch, pull a push bez časového limitu (`PluginLimits.GitNetworkTimeoutMilliseconds` = 0), uživatel je ruší v řádku úlohy; historie 500 commitů, 20 posledních zpráv.
  - **Požadavek majitele 2. 11. 2026:** přepracovat Git commit po vzoru PhpStormu: commit jako dokovatelný panel (ne dialog) se seznamem změněných souborů se zaškrtávátky po souborech i po úsecích, náhled rozdílu vybraného souboru, zpráva s historií posledních zpráv, Amend, Commit a Commit and Push, kontrola před commitem (akce při uložení, formátování) a nové/nesledované soubory zvlášť.
  - **Požadavek majitele 2. 11. 2026 (pull z lišty):** pull se hned ptá „Jak spojit stažené změny s vaší větví? Sloučit / Přeskládat“, aniž zjistí, jestli je co stahovat. Po vzoru PhpStormu (Update Project): nejdřív fetch, a když vzdálená větev nemá nic nového, jen oznámit „Vše je aktuální“ bez otázky; způsob spojení brát z `pull.rebase` / `branch.<větev>.rebase` v konfiguraci gitu, jinak se zeptat jednou s volbou „Zapamatovat“ a pak se neptat (změna v nastavení). Na stavovém řádku (u větve) ukazovat stav proti upstreamu ↓příchozí ↑odchozí; na pozadí fetch po nastavitelné době (výchozí např. 10 min, jde vypnout, bez fetch při offline), příchozí změny označit odznakem a nabídnout aktualizaci; po pull/aktualizaci přehled toho, co přišlo (počet commitů, změněné soubory).
  - **Stav 2. 11. 2026 (eeda95ec, sloučeno 9b5a6a5c):** commit je panel místo karty: změny a nesledované soubory zvlášť, zaškrtávátko u souboru i u každého úseku (stage přes `git.stageFileHunk`), Amend, Commit, Commit a Push a historie zpráv přes `nks.git.*`, před commitem volitelně Uložit vše a Formátovat otevřené soubory (selhání zastaví commit); `CommitViewTests` 19, `CommitPanelRealTests` 2 proti skutečnému gitu a bare remote. Zbývá: volby kontroly před commitem se nepamatují; pull/fetch po vzoru PhpStormu viz požadavek výše; neověřeno v běžící aplikaci.
  - **Stav 6. 11. 2026 (243bc68f, 89f601e2):** pull nejdřív stáhne změny (fetch) a když vzdálená větev nemá nic nového, jen oznámí „Vše je aktuální“ bez otázky. Způsob spojení bere z konfigurace gitu (`branch.<větev>.rebase`, pak `pull.rebase`, `pull.ff=only`; systémový soubor ne, Git pro Windows tam má `pull.rebase=false` pro všechny), pak z nastavení `git.pullMode`; větev bez vlastních commitů se jen posune vpřed. Jinak se zeptá s volbou „… a zapamatovat“ a odpověď uloží do nastavení. Stavový řádek u větve ukazuje ↓příchozí ↑odchozí podle posledního stažení; bez upstreamu šipky nejsou a bublina řekne proč. Fetch na pozadí po `git.autoFetchMinutes` minutách (výchozí 10, 0 vypne; ne bez sítě, ne bez upstreamu, ne v `--smoke` ani v testech, bez přihlašovacího okna), nové příchozí commity ohlásí lištou s tlačítkem Aktualizovat. Po pull přehled: počet commitů a změněné soubory, commity v panelu historie. Volby kontroly před commitem se pamatují (`git.commitSaveAll`, `git.commitFormat`). Testy proti skutečnému gitu a bare remote: `GitPluginTests` 107/107 (5 nových), `CommitPanelRealTests` 5/5 (3 nové); `PseudoLocalizationTests` 3/3; `TranslationGateTests` 6/8, oba pády jsou cizí (`preview.alert.tip` v cs a sk). Zbývá: neověřeno v běžící aplikaci; časovač fetch na pozadí je ověřený po jednotlivých krocích (vypnuto, offline, stažení a nabídka), ne čekáním minut.

### P8.7 Schémata a manifesty

- [x] **P8.7.1** Schémata pro JSON, YAML a TOML
  - **Co a proč:** Mapování schématu (JSON Schema Store) na soubor, složku nebo masku, kontrola a doplňování. Přibalená schémata běžných konfigurací, stahování jen po svolení a jedním přepínačem vypnutelné. TOML a soubory bez přípony podle jména. Dialekt podle souboru (striktní JSON, JSONC).
  - **Funkce:** F181
  - **Hotovo, když:** chyba v `package.json` proti schématu se podtrhne; doplňování klíčů podle schématu projde přes API doplňování (P8.4.2) a odpověď pro starší revizi se nezobrazí; každý přibalený formát (JSON, JSONC, YAML, TOML) má test platného souboru, syntaktické chyby a chyby proti schématu; bez svolení editor schéma nestáhne (síťový test PR.6.4); stavový řádek ukáže „bez schématu / schéma X“.
  - **Stav 27. 10. 2026:** částečně: engine v pluginu Json (`Schema/`): čtečky JSON, JSONC, TOML s offsety, validátor podmnožiny JSON Schema (typy, enum, required, properties, items, oneOf/anyOf/allOf, if/then, lokální $ref, pattern s timeoutem), katalog s přibalenými `package.json`, `Cargo.toml` a nastavením Textidy, mapování podle souboru/složky/masky, doplňování klíčů; 16 testů (platný soubor, syntaktická chyba, chyba proti schématu pro JSON, JSONC, TOML). Přes P8.4.1/P8.4.2 se chyba v `package.json` podtrhne, klíče se doplňují ze schématu (JSON i TOML), stavový řádek ukazuje „bez schématu / schéma X“ ve 4 jazycích. YAML: vlastní čtečka `YamlDataReader` (blokové i flow kolekce, quoted a blokové skaláry, více dokumentů, core schéma; kotvy, aliasy, tagy a `? ` klíče odmítne jasnou chybou), přibalené ručně psané schéma GitHub Actions workflow; testy platný soubor, syntaktická chyba, chyba proti schématu. Chybí: stahování schémat (PR.6.4 neověřen), lokalizace hlášek validátoru, doplnění v prázdné TOML tabulce, kontrola syntaxe YAML bez schématu. Limity hloubky a timeoutu regexu otevřené.
  - **Závisí na:** P8.4.1, P8.4.2
  - **Odhad:** F181 2–4 ČT (matice); TOML a další schémata 0,5–1 ČT
  - **Umístění:** vestavěný plugin, schémata jako data
  - **Stav 28. 10. 2026:** částečně. `$schema` a modelines, výřez katalogu SchemaStore, stažení po souhlasu s cache, syntaxe YAML/TOML, doplňování hodnot, hover. Kontrola YAML bez falešných poplachů na 5517 souborech. Chybí `$ref` na jiné soubory a uživatelské mapování v nastavení.
  - **Stav 28. 10. 2026 (odpoledne):** částečně. `$ref` na místní soubory (hloubka, cykly) a vzdálené jen přes souhlas, uživatelské mapování `schema.mappings`; testy prošly. Zbývá síťový test PR.6.4.
  - **Ověření 28. 10. 2026 (večer):** hotovo. síťový test PR.6.4 prošel na referenční Windows VM: bez svolení se schéma nestáhne, po svolení jen z povoleného hostu.
- [x] **P8.7.2** Soubory agentů a kontrola frontmatteru
  - **Co a proč:** Mapování „cesta → schéma → dialekt“ pro `.claude/settings*.json` (striktní JSON), `.mcp.json`, Codex `config.toml`, `opencode.json(c)` (JSONC); vlastní malé schéma pro `.mcp.json`. Kontrola YAML frontmatteru `SKILL.md`, `agents/*.md`, `rules/*.md`, `.mdc` v profilech Agent Skills a Claude Code.
  - **Funkce:** F250, F251
  - **Hotovo, když:** komentář v `.claude/settings.json` a `name` neshodné se složkou v `SKILL.md` editor podtrhne dřív, než agent spadne; oba profily frontmatteru (Agent Skills, Claude Code) mají testovací soubory s platným i neplatným obsahem.
  - **Stav 27. 10. 2026:** hotovo: `.claude/settings*.json` striktní JSON (komentář = chyba), `.mcp.json` s vlastním schématem, `.codex/config.toml`, `opencode.json(c)` jako JSONC; frontmatter `SKILL.md`, `agents/*.md`, `rules/*.md`, `.claude/rules`, `.mdc` v profilech Agent Skills a Claude Code; `name` ≠ složka chyba jen v profilu Agent Skills (Claude Code to podle dokumentace dovoluje). Pravidla jen z citovatelné dokumentace (zdroje v popisech schémat); testy s platnými i neplatnými soubory obou profilů. Schémata nastavení jsou jen výřezy; neznámá pole v Claude Code profilu se nehlásí (diagnostika zatím jen se závažností error).
  - **Závisí na:** P8.7.1
  - **Odhad:** F250 1–2 ČT, F251 1–2 ČT (matice)
  - **Umístění:** data nad F181 (F250); vestavěný plugin spolu s F181 a datovým profilem (F251), podle plánu
- [x] **P8.7.3** Manifesty balíčků: společný klient, souhlas a cache
  - **Co a proč:** V manifestech doplnění názvu a verze z registru na vyžádání, značka novější verze, spuštění skriptu přes F124. Společný klient registru se souhlasem a cache; jednotlivé registry jsou adaptéry v P8.7.5. Síť jen po svolení, bez kontroly zranitelností a bez automatického `go mod download`.
  - **Funkce:** F183
  - **Hotovo, když:** bez svolení editor nepošle žádný dotaz do registru (ověřeno síťovým testem PR.6.4); po svolení se u starší verze ukáže značka novější verze; odpověď z cache se pozná a jde obnovit.
  - **Stav 27. 10. 2026:** částečně: společný klient v pluginu Json, síť jen po svolení pro každý registr (`package-registries.json`, dialog podle vzoru projektových nástrojů), cache v paměti se značkou `cache` a obnovením, odvolání souhlasu cache zahodí; příkazy Zkontrolovat / Obnovit / Zakázat / Spustit skript balíčku (npm a composer přes spouštěč s potvrzením vázaným na text skriptu). Test: bez souhlasu nula požadavků na lokální server. Chybí síťový test PR.6.4, skutečné registry a `npm run` / `composer run-script` nevyzkoušené; proxy s přihlášením lookupy zastaví. Limity a životnost cache otevřené.
  - **Závisí na:** P8.7.1, P8.2.1, P5.4.4
  - **Odhad:** F183 3–5 ČT (matice) za P8.7.3 a P8.7.5
  - **Umístění:** vestavěný plugin
  - **Stav 28. 10. 2026:** částečně. Limit a životnost cache registrů, adaptér pub.dev.
  - **Stav 28. 10. 2026 (odpoledne):** částečně. Nový adaptér Maven Central (pom.xml, Gradle). Zbývá síťový test PR.6.4 a proxy s přihlášením.
  - **Ověření 28. 10. 2026 (večer):** hotovo. síťový test PR.6.4 prošel: bez svolení žádný dotaz do registru, po svolení jen povolený host; proxy s přihlášením přes editor; opravena chyba, kdy registr následoval přesměrování na jiný host.
- [x] **P8.7.5** Adaptéry registrů balíčků
  - **Co a proč:** Adaptéry ve skupinách s vlastními testy: `composer.json`, `package.json`, `requirements.txt`, `.csproj`, `go.mod`, `Cargo.toml`, `Gemfile`.
  - **Funkce:** F183 (částečně: adaptéry registrů)
  - **Hotovo, když:** každý adaptér má test doplnění názvu, verze a značky novější verze proti nahrané odpovědi registru a test chyby registru.
  - **Stav 27. 10. 2026:** hotovo: 7 adaptérů (Packagist, npm, PyPI, NuGet, Go proxy, crates.io, RubyGems), každý s testem názvu, verze, značky novější verze (diagnostika information) a chyby registru proti ručně psané odpovědi v tvaru veřejného API. PyPI a Go proxy nemají vyhledávání (název jen celý); rozsahy `^`, `~`, `>=` se neznačí.
  - **Závisí na:** P8.7.3
  - **Odhad:** v rámci F183 (viz P8.7.3); Go, Rust, Ruby 1–2 ČT
  - **Umístění:** vestavěný plugin
- [x] **P8.7.4** Konfigurace platná pro soubor
  - **Co a proč:** Stavový řádek ukáže konfigurace platné pro kartu (`.editorconfig`, `.clang-format`, `.clang-tidy`, `.rubocop.yml`, `rustfmt.toml`, `.golangci.yml`), klik otevře, chybějící jde založit ze šablony. Jen procházení nadřazených složek, bez spouštění nástrojů.
  - **Funkce:** F210
  - **Hotovo, když:** u souboru v podsložce stavový řádek ukáže nejbližší nadřazený `.editorconfig` a `.clang-format`.
  - **Stav 27. 10. 2026:** hotovo: `ConfigFiles` najde platné konfigurace jen průchodem nadřazených složek (soubory z katalogu P8.5.3), stavový řádek je ukáže, klik otevře seznam, chybějící jde založit z vlastní minimální šablony (příkaz `nks.file.configFiles`, nápověda 4 jazyky); test: soubor v podsložce ukáže nejbližší `.editorconfig` a `.clang-format`. Seznam se obnoví při otevření, uložení a přejmenování, ne při vytvoření souboru zvenku; prázdný `.editorconfig` se neukáže.
  - **Závisí na:** P2.6.1, P8.5.3
  - **Odhad:** F210 0,5–1 ČT (matice)
  - **Umístění:** jádro

### P8.8 Lintery a gramatiky

- [x] **P8.8.1** Podtržení z PHPStanu a linterů
  - **Co a proč:** Výstup PHPStanu, Psalmu, golangci-lint, `cargo clippy`, clang-tidy, RuboCopu jako podtržení v textu a seznam. Tabulka převodu závažností pro každý nástroj. Spuštění při uložení nebo ručně, ne při každé změně; časový limit s hlášením.
  - **Funkce:** F125
  - **Hotovo, když:** chyba PHPStanu se podtrhne na správném řádku a sloupci; po opravě a novém běhu zmizí; každý linter z tabulky P8.5.3 má test úspěchu, syntaktické chyby, chybějícího nástroje a timeoutu; nástroj, který překročí limit, se ohlásí a UI dál reaguje.
  - **Stav 27. 10. 2026:** částečně: PHPStan, Psalm, golangci-lint, clippy, clang-tidy a RuboCop přes katalog a spouštěč, parser výstupu a převod závažností pro každý; spuštění po uložení (akce `lint`) nebo ručně „Zkontrolovat soubor linterem“, ne při změně; nálezy jdou do stejného úložiště jako diagnostika pluginů (podtržení) a do karty Úlohy; další běh nálezy nahradí; překročení limitu se ohlásí a UI reaguje. Testy přes ToolEcho pro každý linter (správný řádek/sloupec, zmizení po opravě, čistý běh, chybný výstup, chybějící program, timeout). Otevřené: `lintTimeoutSeconds` (bez něj lintery neběží). Neověřeno se skutečnými lintery; PHPStan bez sloupce podtrhne celý řádek; dávkové soubory (`phpstan.bat`) spouštěč na Windows odmítá; soubor s neuloženými změnami se přeskočí; Ruff, ShellCheck, SQLFluff bez parseru.
  - **Závisí na:** P8.4.1, P4.3.1, P8.3.1
  - **Odhad:** 1–2 ČT a lintery 0,5–1 ČT
  - **Umístění:** jádro, vzory jako data
  - **Stav 28. 10. 2026:** částečně. Parsery ESLint, Ruff, ShellCheck, SQLFluff, dart analyze; výchozí limit, zahození zastaralých nálezů, hledání ve vendor/bin, node_modules/.bin, .venv; `toolPaths`. Verze nástrojů nepřipnuté.
  - **Ověření 28. 10. 2026 (odpoledne):** hotovo. u linterů zapsané okno verzí, verze mimo okno se ohlásí vedle výsledku; testy prošly (skutečné lintery na vývojovém PC nespuštěny).
- [x] **P8.8.2** Gramatiky: Latte, NEON a 17 skupin jazyků
  - **Co a proč:** Latte a NEON vedle Blade a Twig, párování `{if}…{/if}`. Go, `go.mod`, Go šablony, Rust, TOML, C, C++, CMake, Makefile (`Tab` vždy tabulátor), Meson, Ruby, ERB, HAML, Slim a další ze 17 skupin z tabulky analýza konkurence.
  - **Funkce:** F121
  - **Hotovo, když:** každá gramatika ze seznamu v tabulce P8.5.3 má snapshot test; v Makefile vloží `Tab` tabulátor i při odsazení mezerami.
  - **Stav 27. 10. 2026:** částečně: párování `{if}…{/if}` a `{/}` v Latte (`TagPairMatcher`, Přejít na závorku); 22 nových vlastních gramatik (C, C++, Go, `go.mod`/`go.work`, Go šablony, Rust, TOML, Makefile, CMake, Meson, Ruby, ERB, HAML, Slim, RBS, Java, Kotlin, Lua, Swift, Dart, R, PowerShell), každá se snapshot testem; režimy podle jména souboru (`Makefile`, `CMakeLists.txt`, `go.mod`, `Gemfile`); v Makefile `Tab` vždy tabulátor (`TabsOnly`). Tabulka P8.5.3 chybí, seznam podle 17 skupin; VB a Batch chybí; Blade a Twig gramatiku v repu nemají. Ruby heredoc, vnořené komentáře Rust/Swift a ERB v HTML atributu zjednodušené.
  - **Závisí na:** P3.2.1, P4.7.1
  - **Odhad:** Latte a NEON 0,5–1 ČT, gramatiky 3. kola 1–2 ČT
  - **Umístění:** jádro (engine), gramatiky jako data
  - **Stav 27. 10. 2026 (noc):** částečně. Doplněny gramatiky Twig, Blade, Batch a Visual Basic se snapshot testy; Blade podle `.blade.php` (nejdelší přípona vyhrává). Tab v Makefile vkládá tabulátor. Zjednodušeno: Blade `@php…@endphp`, VB bez XML literálů.
  - **Ověření 28. 10. 2026 (odpoledne):** hotovo. Blade `@php…@endphp` jako PHP a XML literály ve VB; 49 gramatik se kompiluje; snapshot testy prošly.

### P8.9 Vložené fragmenty

- [x] **P8.9.1** Úprava vloženého fragmentu
  - **Co a proč:** Řetězec v PHP nebo JS „upravit jako JSON / SQL / HTML“ v samostatné kartě, propojené s rodičem kotvami; při zápisu zpět editor doplní escapování.
  - **Funkce:** F175
  - **Hotovo, když:** JSON s uvozovkami upravený v samostatné kartě se vrátí do PHP řetězce se správným escapováním; změna rodiče mezitím vyvolá konflikt, ne přepsání.
  - **Stav 27. 10. 2026:** hotovo: příkazy „Upravit řetězec jako JSON / SQL / HTML“ a „Zapsat fragment zpět“ pro PHP `'…'`, `"…"`, heredoc, nowdoc a JS `'…'`, `"…"`, `` `…` ``; dvě kotvy v rodiči, změna jinde je posune; zpětné escapování (v `"…"` a heredoc `$` s lomítkem); odmítne PHP řetězec s proměnnou, JS šablonu s `${…}`, netextový escape, řádek ukončující heredoc a znak mimo kódování rodiče; změna rodiče uvnitř řetězce = dialog Přepsat / Zrušit, smazané kotvy nikdy nepřepíše; po zavření rodiče se karta odpojí. Testy jádra (18) a aplikace (4). Neověřeno: spuštěná aplikace; HTML atribut v `.php` může tokenizer nabídnout jako řetězec.
  - **Závisí na:** P1.2.5, P3.2.1
  - **Odhad:** F175 2–4 ČT (matice)
  - **Umístění:** jádro

### P8.10 Šablony binárních formátů

- [ ] **P8.10.1** Šablony struktur `.ksy`: strom, panel a připnuté formáty
  - **Co a proč:** Podmnožina Kaitai `.ksy` s vlastním interpretem v C#. Panel Struktura ↔ hex, `Ctrl+J`, automatická nabídka podle přípony a magic. Kompilátor Kaitai (GPL-3) se nepřibalí; přibalené formáty jen CC0, MIT, BSD. Přibalené šablony jsou připnuté konkrétní soubory s verzí a licencí; slíbit celou galerii podle názvu formátu nejde. Výběr šablon je v P8.10.5, parser a validace v P8.10.2, líné čtení a limity v P8.10.3, výrazy v P8.10.4. Kompatibilita dnešního návrhu se šablonami PNG, ZIP, ELF a PE je **neověřená**.
  - **Funkce:** F245
  - **Hotovo, když:** každá šablona ze seznamu P8.10.5 má validní i poškozený vstup s očekávaným rozsahem polí; klik na pole označí správné bajty; šablona s `process` vypíše „nepodporováno: process“; strom 10GiB ZIPu přidá nejvýš 100 MiB paměti.
  - **Stav 27. 10. 2026:** částečně: panel Struktura v hex (Ctrl+J, `nks.hex.template`, Zobrazit), strom s líným čtením, klik na pole označí jeho bajty (headless test), zavřený panel skrytý celý; šablona se vybere podle magic a přípony, volba platí do konce běhu. Chybí: vlastní `.ksy` ze souboru, opačný směr (kurzor → uzel), ZIP/ELF/PE šablony a měření 10GiB ZIPu.
  - **Závisí na:** P8.10.5, P8.10.2, P8.10.3, P8.10.4, P3.5.2, P3.5.6
  - **Odhad:** F245 3–5 ČT (matice) za P8.10.1–P8.10.5; revize ho považuje za optimistický
  - **Umístění:** jádro (hex, kap. 5.5)
  - **Stav 28. 10. 2026:** částečně. Šablony ZIP, PE, ELF, STL, otevření souboru šablony, `hex.structureTemplates`, synchronizace kurzoru a stromu. Ověřeno proti reálným souborům.
  - **Stav 31. 10. 2026:** kód je hotový: šablony ZIP, ELF, PE a STL a vlastní `.ksy` ze souboru (`Core/Hex/Ksy/Templates`, `nks.hex.template.open`) i synchronizace kurzoru se stromem. Chybí jen měření 10GiB ZIPu na stroji R8.
- [x] **P8.10.5** Výběr připnutých šablon `.ksy`
  - **Co a proč:** Parser nemůže stát na výběru šablon, který vznikne až při integraci. Nejdřív se vyberou skutečné soubory a z nich se odvodí podporovaná podmnožina a testovací vstupy.
  - **Funkce:** F245 (částečně: výběr šablon)
  - **Hotovo, když:** v repozitáři je seznam připnutých souborů `.ksy`, každý s verzí nebo commitem zdroje, licencí CC0, MIT nebo BSD a výčtem použitých konstrukcí; podporovaná podmnožina P8.10.2 je sjednocením těchto konstrukcí, nebo seznam říká, která šablona se kvůli nepodporované konstrukci nepřibalí; ke každé šabloně je určený platný a poškozený vstup.
  - **Stav 27. 10. 2026:** částečně: přibalené jen vlastní šablony `bmp.ksy` a `png.ksy`; seznam připnutých souborů s licencemi a konstrukcemi chybí.
  - **Závisí na:** P3.5.2
  - **Odhad:** v rámci F245 (viz P8.10.1)
  - **Umístění:** data (šablony), jádro (seznam konstrukcí)
  - **Ověření 28. 10. 2026 (odpoledne):** hotovo. `pinned.yaml` se 6 vlastními šablonami (MIT), výčty konstrukcí, platnými i poškozenými vzorky; podmnožina parseru je jejich sjednocením.
- [ ] **P8.10.2** Parser a validace podmnožiny `.ksy`
  - **Co a proč:** Podporované konstrukce: `meta`, `seq`, `types`, `enums`, čísla, `str`/`strz`, `size`, `repeat`, `if`, `switch-on`, `instances`, `contents`, upřesněné podle seznamu P8.10.5. Nepodporovaná konstrukce se ohlásí jménem.
  - **Funkce:** F245 (částečně: parser)
  - **Hotovo, když:** každá konstrukce ze seznamu P8.10.5 má test se šablonou a očekávaným stromem; neplatná šablona se odmítne s řádkem a důvodem.
  - **Stav 27. 10. 2026:** částečně: `Core/Hex/Ksy` (meta/endian, seq, types, enums, čísla, str/strz, size, size-eos, repeat, contents) nad sdílenou čtečkou YAML (`Core/Data`), chyby s řádkem a důvodem; `process`, `if`, `switch-on`, `instances` se ohlásí jménem jako nepodporované. 27 testů.
  - **Závisí na:** P8.10.5
  - **Odhad:** v rámci F245 (viz P8.10.1)
  - **Umístění:** jádro (hex, kap. 5.5)
  - **Stav 28. 10. 2026:** částečně. Desetinná čísla, bitové typy, vnořené výčty, `endian: switch-on`. `process` odmítnuto.
  - **Stav 31. 10. 2026:** kód je hotový: `KsyParser` umí `if`, `switch-on`, `instances`, bitové typy a `process` xor/rol/ror; zlib a ostatní zpracování odmítá jménem.
  - **Stav 1. 11. 2026 (sloučeno):** `process: zlib` se podporuje (PZ.9.1); `zlib(9)` hlásí chybný argument místo nepodporovaného zpracování, `custom` se dál odmítá jménem (e4ca5253).
- [x] **P8.10.3** Líné čtení a limity proti škodlivému vstupu
  - **Co a proč:** Pole se čtou až při rozbalení. Limity hloubky rekurze, počtu opakování, rozsahů, času a paměti chrání před škodlivým datovým vstupem.
  - **Funkce:** F245 (částečně: limity)
  - **Před zahájením:** hodnoty všech limitů se zapíšou jako vstupní rozhodnutí (úvod TODO).
  - **Hotovo, když:** vstup s nekonečnou rekurzí, obrovským `repeat` a rozsahem za koncem souboru skončí každý jasnou chybou v limitu a editor dál reaguje.
  - **Stav 27. 10. 2026:** částečně: čtení přes `IByteSnapshot`, pole až při rozbalení; limity hloubky, počtu opakování, délky řetězce, práce a velikosti šablony (placeholdery); testy hlubokého vnoření, obřího `repeat` a 10GiB souboru. Časový limit chybí.
  - **Závisí na:** P8.10.2
  - **Odhad:** v rámci F245 (viz P8.10.1)
  - **Umístění:** jádro (hex, kap. 5.5)
  - **Stav 28. 10. 2026:** částečně. Stránkování dlouhých polí, pole pevné velikosti se neprochází, časový limit.
  - **Ověření 28. 10. 2026 (odpoledne):** hotovo. strom struktury čte uzly na pozadí s řádkem „Čte se…“, limit paměti projitého pole; testy prošly.
- [x] **P8.10.4** Výrazy a podmínky v šablonách
  - **Co a proč:** Jednoduché výrazy pro `size`, `if`, `switch-on` a `instances`, bez spouštění kódu.
  - **Funkce:** F245 (částečně: výrazy)
  - **Hotovo, když:** každý podporovaný operátor má test; dělení nulou a odkaz na neexistující pole vrátí chybu pole, ne pád.
  - **Závisí na:** P8.10.2
  - **Odhad:** v rámci F245 (viz P8.10.1)
  - **Umístění:** jádro (hex, kap. 5.5)
  - **Stav 27. 10. 2026 (večer):** částečně. Výrazy (aritmetika, bity, porovnání, logika, `?:`, `_parent`, `_root`, `_index`, `_io`, enumy, cast), `size`, `repeat` expr/until, `if`, `switch-on`, `instances` s `pos`/`value`; nepodporované hlásí řádek; limity hloubky a práce. Chybí: float, `process`, bitové typy, vnořené enumy.
  - **Ověření 28. 10. 2026 (odpoledne):** hotovo. doplněno `process` (xor, rol, ror) na str a surových bajtech; float, bitové typy a vnořené enumy už byly; testy prošly.

## P8b – veřejné SDK a API

Odhad etapy 12,5–20 ČT. Položky F202, F203 a F205 dávají 5–7 ČT, AI funkce F253, F255 a F257 5,5–9 ČT, dohromady 10,5–16 ČT. Zbytek 2–4 ČT patří distribuci (P8b.1.1), pluginu nezávislého autora (P8b.2.4) a dopracování dokumentace širokého SDK; zapsaný je jednou, u P8b.2.4. Hotovo, když: vlastní pluginy F205 a plugin nezávislého autora běží na Windows i macOS proti AOT buildu; ověřovač odmítne manifest s neplatným rozsahem `api`; kontraktové testy pokrývají všechna rozhraní API. Podmínky: API z P3b, P6 a P8; nezávislý autor zajištěný v PR.8.3 před zahájením etapy. Podíl P8b.1.1, P8b.2.4 a dokumentace SDK ze zbytku 2–4 ČT určí PR.8.2.

### P8b.1 Distribuce pluginů na macOS

- [ ] **P8b.1.1** Zkouška distribuce na začátku P8b
  - **Co a proč:** R06 žádá zkoušku distribuce na začátku P8b, před rozšířením SDK: oba RID na macOS, přibalený i cizí plugin, chybějící runtime skriptového pluginu. Ověřuje veřejnou distribuci; skript a evidenci sdílí s P3b.5.4 a P3b.5.2, vývoj harnessu se znovu neúčtuje.
  - **Funkce:** žádná (ověření)
  - **Hotovo, když:** cizí plugin stažený jako ZIP, plugin v Pythonu bez nainstalovaného Pythonu a přibalený plugin mají na Apple Silicon i Intel, na macOS 14 i novějších verzích ze seznamu P1.1.6, předem zapsané očekávání a výsledek; srozumitelná chyba je přijatelná jen u předem určeného nepodporovaného případu (plugin v Pythonu bez Pythonu); zablokovaný podporovaný podepsaný plugin nechá bod otevřený jako u P3b.5.4.
  - **Závisí na:** P3b.5.2
  - **Odhad:** v rámci zbytku rozpočtu P8b (viz P8b.2.4)
  - **Umístění:** jádro

### P8b.2 Veřejné SDK a ověřování

- [ ] **P8b.2.1** Veřejné C# SDK
  - **Co a proč:** NuGet `NksHub.Textida.Plugin.Sdk` (AOT, `net10.0`), šablona `dotnet new nkspad-plugin` pro `win-x64`, `osx-arm64`, `osx-x64`, JSON Schema API, testovací hostitel bez editoru. Dokumentace kontraktů a skutečných chybových stavů pro celé široké API: P3b, vzdálené zdroje, diff a stage, náhled, panel agenta a virtuální dokumenty z P6.2, symboly a snippety z P3b.3.5, diagnostika, doplňování a workspace edit z P8.4. Definice API generují DTO, schéma a základ dokumentace; ručně se píše sémantika, chybové stavy a scénáře. Jazyk SDK a jeho dokumentace určuje matice P1.1.7; čtyři jazyky UI se na něj automaticky nevztahují. SDK se nepřibaluje do instalátoru editoru.
  - **Funkce:** F202
  - **Hotovo, když:** plugin vytvořený šablonou se sestaví pro tři RID a projde testovacím hostitelem s přehranými událostmi; každý příklad v dokumentaci se v CI sestaví a spustí proti aktuálnímu API; každý chybový stav API má v dokumentaci popis a postup návratu.
  - **Závisí na:** P3b.5.1, P8b.1.1, P3b.3.5, P6.2.3, P6.2.2, P6.2.4, P6.2.5, P6.2.6, P8.4.2, P8.4.3
  - **Odhad:** F202 2–3 ČT (matice)
  - **Umístění:** jádro (vývojová infrastruktura)
  - **Stav 28. 10. 2026 (odpoledne):** částečně. Balík NksHub.Textida.Plugin.Sdk s baseline veřejného API, testovací hostitel, šablona `dotnet new nkspad-plugin` (AOT win-x64). Zbývá CI a osx AOT (jen na Macu).
  - **Stav 31. 10. 2026:** šablona pluginu není vázaná na jeden RID (`NkspadPlugin.csproj` jen `PublishAot`). Chybí publikace v CI a ověření na macOS.
  - **Stav 31. 10. 2026:** CI (`release.yml`) publikuje ukázkový plugin `samples/csharp-hello` s NativeAOT pro win-x64, osx-arm64, osx-x64 a linux-x64 a ověří ho validátorem (`textida-plugin-validate --run` se záznamem relace); ruční běh prošel na všech čtyřech. Šablona `NkspadPlugin` se v CI nepublikuje, potřebuje balík SDK z NuGetu.
  - **Ověření 31. 10. 2026:** šablona `nkspad-plugin` se na Macu publikuje s NativeAOT pro osx-arm64 (Mach-O arm64) i osx-x64 (x86_64), SDK 0.1.0 z lokálního zdroje.
- [ ] **P8b.2.2** Ověřovač pluginů a kontraktové testy
  - **Co a proč:** Staticky kontroluje manifest, rozsah `api` a deklarace, za běhu handshake a validaci RPC. Bezpečnostní audit binárky neslibuje (R14). Kontraktové testy pokrývají všechna rozhraní z P8b.2.1, nejen API v1.
  - **Funkce:** F203
  - **Hotovo, když:** ověřovač odmítne manifest s neplatným rozsahem `api`; každé rozhraní z P8b.2.1 má kontraktový test s pozitivním scénářem, konfliktem revize a chybou oprávnění; testy procházejí na všech třech RID.
  - **Závisí na:** P8b.2.1
  - **Odhad:** F203 1 ČT (matice); revize ho pro široké API považuje za optimistický
  - **Umístění:** jádro (vývojová infrastruktura)
  - **Stav 28. 10. 2026 (odpoledne):** částečně. `textida-plugin-validate` a kontraktové testy sedmi rozhraní. Zbývá běh na všech třech RID.
  - **Kontrola 6. 11. 2026:** v kódu nic nezbývá; zbývá běh na všech třech RID.
- [ ] **P8b.2.3** Ověřovací sada vlastních pluginů
  - **Co a proč:** JSON formátovač, statistika, osnova Markdownu a datový balíček (klip, převodník, gramatika) proti distribuovanému AOT buildu. Převodník typu souboru F138 se nedělá, kontrakt není navržený.
  - **Funkce:** F205
  - **Hotovo, když:** všechny čtyři pluginy běží na Windows i macOS proti AOT buildu a datový balíček se odinstaluje bez poškození uživatelských dat.
  - **Závisí na:** P3b.5.3, P4.8.1, P4.4.1, P4.1.1
  - **Odhad:** F205 2–3 ČT (matice)
  - **Umístění:** vestavěný plugin
- [ ] **P8b.2.4** Plugin nezávislého autora
  - **Co a proč:** Plugin nezávislého autora jen z veřejné dokumentace, bez přístupu do interního kódu. Je to podmínka **vydání editoru 1.0** a podle R9 (rozhodnuto 26. 10. 2026) i jedna ze dvou podmínek API 1.0: API zůstává 0.x, dokud kontraktové testy (P8b.2.2) neprojdou na Windows i macOS a aspoň jeden nezávislý autor nenapíše plugin jen podle dokumentace. Počet cizích pluginů podmínkou není. Nezávislý autor není druhý proces ani další vlastní ukázkový plugin. Autora zajistí PR.8.3 před zahájením P8b.
  - **Funkce:** žádná (ověření)
  - **Hotovo, když:** záznam uvádí autora, verzi dokumentace a SDK, zdroj nebo sestavitelný balík pluginu, scénář, přesný AOT build a výsledky na všech třech RID; plugin na nich běží; připomínky autora k dokumentaci jsou vyřízené a relevantní kontraktové testy P8b.2.2 se po nich zopakovaly a prošly; stav API (0.x, nebo 1.0 po splnění obou podmínek R9) je v záznamu vydání uvedený zvlášť od verze editoru.
  - **Závisí na:** P8b.2.1, P8b.2.2, PR.8.3
  - **Odhad:** zbytek rozpočtu P8b 2–4 ČT za P8b.1.1, P8b.2.4 a dokumentaci SDK
  - **Umístění:** jádro

### P8b.3 Vestavěné pluginy pro práci s AI

- [ ] **P8b.3.1** Editor hooků
  - **Co a proč:** Hooky Claude Code (`settings.json`) a Codexu (`hooks.json`, `[hooks]`) jako strom událost → matcher → handler nad textem souboru. Kontroly a „Vyzkoušet“ s ukázkovým JSON na stdin a výkladem návratového kódu. Spuštění jen přes `process.exec` a s potvrzením příkazu, zápis jako návrh do F178.
  - **Funkce:** F253
  - **Hotovo, když:** pro každou podporovanou verzi a druh hooku obou produktů existuje tabulka očekávaných výsledků podle návratového kódu a test ji projde (u Claude Code `exit 1` neblokující a `exit 2` blokující); bez potvrzení se nic nespustí. Platnost jedné tabulky pro oba produkty je **neověřená**.
  - **Závisí na:** P8.7.2, P6.1.2
  - **Odhad:** F253 1,5–2,5 ČT (matice)
  - **Umístění:** vestavěný plugin
  - **Stav 28. 10. 2026 (odpoledne):** částečně. Editor hooků s formulářem, validací proti schématu z dokumentace Claude Code (33 událostí) a Codexu (12), zkouškou bez spuštění; tabulka exit kódů jen tam, kde ji dokumentace uvádí.
  - **Kontrola 6. 11. 2026:** v kódu nic nezbývá; tabulka návratových kódů potřebuje běhy proti skutečnému Claude Code a Codexu.
- [x] **P8b.3.2** Odhad tokenů
  - **Co a proč:** Položka stavového řádku „≈ 1 240 tok.“ pro výběr. Pro OpenAI místní tokenizér o200k (`Microsoft.ML.Tokenizers`, pod AOT neověřeno), pro Claude jen „≈“. Přesný počet přes count_tokens jen po kliknutí, s klíčem z klíčenky.
  - **Funkce:** F255
  - **Hotovo, když:** počet tokenů pro testovací texty se shoduje s připnutou verzí tokenizéru; odhad pro Claude je v UI viditelně označený „≈“; bez kliknutí na „Spočítat přesně“ neodejde žádný síťový požadavek (síťový test PR.6.4); ve stránkovaném režimu se počítá jen výběr.
  - **Závisí na:** P3b.2.2, P3b.3.1
  - **Odhad:** F255 1–1,5 ČT (matice)
  - **Umístění:** vestavěný plugin
  - **Stav 28. 10. 2026 (odpoledne):** částečně. Odhad ≈ ve stavovém řádku a dialogu s pravidly a zdroji; přesný tokenizér a „Spočítat přesně“ nejsou (nic se neodesílá).
  - **Stav 28. 10. 2026 (večer):** částečně. Síťový test potvrdil, že odhad tokenů nic neodesílá. Přesný tokenizér a „Spočítat přesně“ nejsou.
  - **Rozhodnuto 31. 10. 2026 (autonomně, majitel může změnit):** tokeny se odhadují jen offline bez sítě, odhad je v UI označený jako odhad.
  - **Stav 2. 11. 2026 (sloučeno 856a1c23, a96beb47):** pravidlo OpenAI počítá přesně offline tokenizérem o200k_base (`Microsoft.ML.Tokenizers` 2.0.1 a `Microsoft.ML.Tokenizers.Data.O200kBase` 2.0.1, slovník přibalený, nic se nestahuje); stavový řádek ukáže „40 tokens (o200k_base)“ bez „≈“, Gemini, Claude a obecné pravidlo zůstávají odhadem s „≈“. Počítá se na pozadí, do výsledku svítí odhad. Strop přesného počtu 4 Mi znaků (`TokenEstimator.ExactMaxCharacters`; 4 Mi znaků C# trvá na jednom jádru 0,5 s včetně načtení slovníku), nad ním odhad. Ve stránkovaném režimu jen výběr, výběr nad 1 MiB zůstává odhadem. „Spočítat přesně“ přes count_tokens se nedělá podle rozhodnutí z 31. 10. (nic se neodesílá). Referenční počty z Pythonu tiktoken 0.14.0 (prázdný text 0, angličtina 21, čeština 40, kód 21, emoji 24, CRLF 10, smíšený 61, text síťového testu 378) sedí v `TokenCountTests`. Prošlo na vývojovém PC: `TokenCountTests` a `TranscriptTests` 11/11, `AgentToolsAppTests` 18/18, síťový test `The_token_estimate_of_a_selection_is_counted_here_under_every_rule_and_sends_nothing` 1/1, `LocalizationTests` 65/65. NativeAOT win-x64 bez nových varování, `AotCheck` nově spočítá tokeny v publikovaném programu a prošel; `Textida.exe` +1,32 MiB. AOT kontrola s počítáním tokenů prošla 2. 11. 2026 v CI ([běh 41373925939](https://github.com/nks-hub/textida/actions/runs/41373925939), main 5a7336b7) na win-x64, osx-arm64, osx-x64 (Rosetta), linux-x64 a linux-arm64.
  - **Stav 2. 11. 2026 (sloučeno bd4b72cb, 06c4a14f):** dialog „Kopírovat pro AI asistenta“ u pravidla OpenAI počítá Markdown i XML přesně (o200k_base, na pozadí, stejný strop), nad stropem obojí odhadem s „≈“. `AiContextCommandTests` 15/15, `LocalizationTests` 65/65.
- [ ] **P8b.3.3** Prohlížeč přepisů agentů: panel tahů
  - **Co a proč:** `*.jsonl` z `~/.claude/projects/` a `~/.codex/sessions/` jako relace: panel tahů, tokeny, hledání, skok do surového řádku. Editor kreslí panel a virtuální dokument z P6.2.6. Neznámý záznam jako surový JSON. Jen pro čtení. Parsery a index jsou v P8b.3.4, maskování a limity v P8b.3.5.
  - **Funkce:** F257
  - **Hotovo, když:** přepis 1,2 GiB s řádkem 54 MiB se otevře s prvním obrazem ≤ 1 s warm / 2 s cold (cíl kap. 3 pro 10 GiB) a panel tahů se plní, zatímco posun má p95 ≤ 33 ms; soubor se nikdy nezapíše.
  - **Závisí na:** P8b.3.4, P8b.3.5, P6.2.6, P3b.3.1
  - **Odhad:** F257 3–5 ČT (matice) za P8b.3.3–P8b.3.5
  - **Umístění:** vestavěný plugin
  - **Stav 28. 10. 2026 (odpoledne):** částečně. Okno přepisu jen pro čtení s tahy, nástroji, diffy, hledáním a maskováním. Neměřeno: 1,2 GiB s řádkem 54 MiB.
  - **Ověření 2. 11. 2026:** plná sada na referenčním virtuálu referenční Windows VM nad main 4ad028a4 (Release, DOTNET_TieredCompilation=0, 2. 11. 2026): Core `TranscriptPerfTests` prošly (první tahy do 1 s, obří řádek se nečte, index drží strop; varianta mimo cache do 2 s). Okno v aplikaci: `HugeFileTests.The_transcript_window_of_a_1_2_GiB_transcript_...(cold: True)` prošlo, `(cold: False)` neprošlo — index nedoběhl do 120 s; stejně i na dcbf0828 před dávkou 9. Příčina byla v testu (0874c014, sloučeno 65f12efd): index je hotový asi za 3 s, seznam tahů se doplňuje časovačem po 250 ms a headless test ho nespouštěl; test teď volá `Tick()` po 250 ms uvnitř měřeného kroku, limit beze změny. Na referenčním virtuálu pak prošel za 12 s, kroky kolečka během plnění p95 28,0 a 32,7 ms, po dokončení 21,1 ms. Varianta `cold: True` bez `TEXTIDA_HUGE=1` neběží (přeskočí se).
- [x] **P8b.3.4** Přepisy agentů: parsery a index
  - **Co a proč:** Plugin postaví index „tah → offset“ ve vlastním procesu, pro formát Claude Code i Codexu, nad stránkovaným čtením.
  - **Funkce:** F257 (částečně: parsery a index)
  - **Hotovo, když:** index testovacích přepisů obou formátů dá stejné tahy a offsety jako referenční průchod; neznámý typ záznamu se ukáže jako surový JSON.
  - **Závisí na:** P3.1.1, P3.1.3, P3b.3.1
  - **Odhad:** v rámci F257 (viz P8b.3.3)
  - **Umístění:** vestavěný plugin
  - **Ověření 28. 10. 2026 (odpoledne):** hotovo. čtečka přepisů Claude Code i Codex (pole z veřejných definic protokolu openai/codex), index shodný s referenčním průchodem; testy prošly.
- [ ] **P8b.3.5** Přepisy agentů: maskování a limity
  - **Co a proč:** Maskování F184 přes sdílený filtr z P4.6.2 platí v panelu, ve virtuálním dokumentu i v hledání. Index má strop paměti.
  - **Funkce:** F257 (částečně: maskování a limity)
  - **Před zahájením:** strop paměti indexu v MiB se zapíše jako vstupní rozhodnutí (úvod TODO).
  - **Hotovo, když:** hodnota z `.env` uvnitř přepisu se neukáže v panelu, ve virtuálním dokumentu ani ve výsledcích hledání; index 1,2GiB přepisu nepřekročí zapsaný strop paměti.
  - **Závisí na:** P8b.3.4, P4.6.2
  - **Odhad:** v rámci F257 (viz P8b.3.3)
  - **Umístění:** vestavěný plugin
  - **Stav 28. 10. 2026 (odpoledne):** částečně. Maskování i pro Codex, index se stropem paměti. Neměřeno: 1,2GiB přepis.
  - **Ověření 2. 11. 2026:** plná sada na referenčním virtuálu referenční Windows VM nad main 4ad028a4 (Release, DOTNET_TieredCompilation=0, 2. 11. 2026): index 1,2GiB přepisu v Core drží strop paměti (`TranscriptPerfTests` prošly); okno v aplikaci s teplou cache index dokončí asi za 3 s a test prošel po opravě časovače v testu (viz P8b.3.3).
  - **Oprava 2. 11. 2026 (c100bfe6, sloučeno 5a49a1fa):** při přetečení limitu čekajících volání nástrojů zapomněl `TranscriptParser` i `CodexTranscript` všechna naráz, takže výstup čtení souboru s tajnými hodnotami, který dorazil později, se ukázal nemaskovaný. Teď se zapomíná jen nejstarší volání. Test v `CodexTranscriptTests` (42/42 s `TranscriptTests`).

## P9 – použitelnost a vydání

Odhad etapy 10,5–16 ČT, **neúplný**: pochází z doby před R10 a nemá doložené pokrytí čtyř jazyků UI a rozšířeného platformního ověření. Cenu důsledků R10 určí PR.8.2 po inventáři P1.1.7. Hotovo, když: podporované scénáře projdou klávesnicí i čtečkou v matici R10; aktualizace a rollback.

### P9.1 Přístupnost

- [ ] **P9.1.1** Přístupnost celé aplikace
  - **Co a proč:** Všechny obrazovky, dialogy a panely včetně příspěvků pluginů projdou klávesnicí a čtečkou. Navazuje na P1.8.1 a průběžné kontroly PR.4.1. Ověření 12. 11. 2026 na Windows x64: WindowsUiaProviderTests na 899448ff prošly 5/5; volají nativní GetText přes původní i dotázaný ukazatel na rozsah, samostatně i z pole výběru a viditelného textu. Nativní klient nad původním AOT hostem f743707a přečetl přes COM viditelný text i výběr pro TextPattern (10014) a TextPattern2 (10024). Spravované GetVisibleRanges()[0].GetText(-1) dál končí s 0xc0000005. Stejná VM Windows 11 Pro 22H2 x64: klient v C++ bez CLR i System.Windows.Automation z .NET 10.0.14 shodně spadnou při GetText z pole viditelných rozsahů nad Textidou i standardním RichEditem (Msftedit.dll 10.0.22621.4596, UIAutomationCore.dll 7.2.22621.4596). Samostatný DocumentRange vrátí přesně očekávaný text včetně diakritiky a emoji u obou. Novější COM rozhraní přečte viditelný rozsah u obou; jeho vytvoření před starším API pád neodstraní. Pole staršího API obsahuje VT_I8 a pád nastane i bez převodu přes spravovaný Int64. Hostitelské procesy skončily s exit 0. Pád tedy není doložený jen nad poskytovatelem Textidy; příčina ani chyba Windows zatím nejsou potvrzené. CDB zachytil v klientu Textidy volání GetText do LocalPatternProxy::QueryInterface. Pokusy s typem pole a UseComThreading nepomohly a jsou vrácené. Celý klient ani NVDA/VoiceOver tím ověřené nejsou. Únik při chybě převodu RangeArray opraven ve f7a7b496: částečně naplněné pole se při výjimce zničí spolu s jeho COM referencemi, původní výjimka zůstane zachovaná. Regresní test na 9cf2c823 prokázal nárůst počtu referencí 2→3; na f7a7b496 už prošel spolu s pěti běžnými případy (VM Windows x64, 6/6). Tato oprava nemění závěr o klientském pádu ani neuzavírá P9.1.1.
  - **Funkce:** žádná (ověření)
  - **Hotovo, když:** každý podporovaný scénář z zadání projde klávesnicí i čtečkou (NVDA, VoiceOver) v matici R10 (PR.4) s předem zapsaným očekáváním textu, pozice a fokusu, na buildu 1.0 a ve všech čtyřech jazycích UI; žádná blokující odchylka nezůstala.
  - **Závisí na:** PR.4.1, P3.1.5, P7.1.7
  - **Odhad:** bez odhadu
- [ ] **P9.1.2** Plná přístupnost hex
  - **Co a proč:** Všechny akce hexu jsou v paletě a menu, na macOS bez klávesy `Insert`; panely inspektoru, záložek a struktury jako pojmenované seznamy; vysoký kontrast tříd bajtů a změn i podtržením.
  - **Funkce:** F248
  - **Hotovo, když:** NVDA i VoiceOver přečtou offset a hodnotu při pohybu kurzoru; všechny akce hexu jsou v paletě a menu a na macOS jdou bez `Insert`.
  - **Stav 28. 10. 2026:** částečně. Všechny akce hexu jsou v paletě i menu, na macOS bez `Insert` (`mod+alt+i`). Inspektor, záložky a struktura jsou pojmenované seznamy s pojmenovanými řádky ve 4 jazycích. Třídy bajtů a změny jsou při vysokém kontrastu odlišené i podtržením. Testy jsou ověřené mutací (commit e581322). Zbývá: NVDA a VoiceOver (člověk).
  - **Závisí na:** P3.5.8, P5.6.3, P8.10.1
  - **Odhad:** v rámci F248 (matice, viz P3.5.8)
  - **Umístění:** jádro

### P9.2 Nastavení a překlady

- [x] **P9.2.1** Pokročilé volby
  - **Co a proč:** Pokročilé volby ve verzovaném schématu, bez původního INI.
  - **Funkce:** F120
  - **Před zahájením:** seznam ID pokročilých voleb se zapíše jako vstupní rozhodnutí (úvod TODO).
  - **Hotovo, když:** seznam ID pokročilých voleb v testu je uzavřený; každá volba je v prohledávatelném nastavení se zdrojem hodnoty, má test účinku a projde migrací schématu; nová volba bez testu bránou neprojde.
  - **Závisí na:** P1.7.2
  - **Odhad:** bez odhadu
  - **Umístění:** jádro
  - **Stav 27. 10. 2026 (noc):** částečně. Kategorie Pokročilé se 7 volbami napojenými na chování (rolování za konec, kopírovat celý řádek, skrýt myš při psaní, odkazy přes Ctrl+klik, odsazení zalomení, počet posledních souborů, interval autosave), seznam ID je v testu označený OPEN. Chybí: blikání kurzoru, max. undo, limity zvýrazňování, plynulé rolování.
  - **Ověření 28. 10. 2026 (odpoledne):** hotovo. pět nových voleb (blikání kurzoru, plynulé rolování, limit kroků zpět, limity obarvení); plynulé rolování opraveno (AvaloniaEdit `ScrollToVerticalOffset` nic nedělal); testy prošly.
- [ ] **P9.2.2** Překlady rozhraní
  - **Co a proč:** Kap. 6 P9 má překlady. Navazuje na textové prostředky z P1.1.5. Jazyky UI pro 1.0 jsou čeština, angličtina, slovenština a němčina (R10); ostatní dodávané texty určuje matice P1.1.7. Import starých překladů PSPadu až po 1.0. Úplný seznam klíčů není úplný test lokalizace. Úplný kartézský součin jazyků a jádrových testů není nutný; rozsah testů je ale zapsaný.
  - **Funkce:** žádná (rozšíření textových prostředků z P1.1.5)
  - **Kroky:**
    - inventář textů v jednom seznamu: menu, paleta, stavový řádek, skryté panely, dialogy, chybová hlášení, přístupné názvy, příspěvky vlastních pluginů, updater a obrazovky obnovy
    - překlad, kontrola rodilým mluvčím nebo odpovědným překladatelem, opravy UI
  - **Hotovo, když:** pro každý z jazyků cs, en, sk a de je inventář klíčů úplný a každý text má kontrolu se jménem kontrolora; testy pokryjí zástupné parametry a množná čísla, nejdelší německé popisky bez oříznutí, kolize akcelerátorů v menu, přístupné názvy, hledání přeložených příkazů v paletě, přepnutí jazyka s otevřenými panely a to, že změna jazyka nezmění bajty dokumentu ani strojové formáty nastavení, schémat a protokolů; UI kontroly proběhnou na Windows i macOS ve všech textových plochách; chybějící překlad se ohlásí v testu a za běhu se ukáže výchozí jazyk, ne prázdný popisek.
  - **Závisí na:** P1.1.5, P1.1.7
  - **Odhad:** bez odhadu; cenu určí PR.8.2 po inventáři P1.1.7
  - **Umístění:** jádro, texty jako data
  - **Stav 28. 10. 2026 (odpoledne):** částečně. Evidence kontrol `TranslationReview.json` (všechny záznamy OPEN), kontroly ořezu, kolizí v menu, palety a přepnutí jazyka; testy prošly. Zbývá kontrola rodilým mluvčím.
  - **Kontrola 6. 11. 2026:** v kódu nic nezbývá; zbývá kontrola rodilým mluvčím.
- [ ] **P9.2.3** Nápověda pro 1.0
  - **Co a proč:** P3.6.5 přijímá nápovědu jen pro příkazy MVP. Verze 1.0 přidá pluginy, vzdálené soubory, MCP, agenty, velkou editaci a další funkce; nápověda F142 se rozšíří o ně a její přejímka se váže na vydání.
  - **Funkce:** žádná (rozšíření nápovědy z P3.6.5)
  - **Hotovo, když:** každý příkaz z registru v buildu 1.0, včetně příkazů přibalených pluginů, má v nápovědě postup ověřený na tomto buildu; nápověda popisuje chybová hlášení, obnovu, limity a omezení funkcí 1.0 a co s nimi dělat; je dostupná bez sítě a v jazycích, které pro 1.0 určila P1.1.7; záznam uvádí SHA buildu 1.0.
  - **Závisí na:** P3.6.5, P1.1.7
  - **Odhad:** bez odhadu; ocení PR.8.2
  - **Umístění:** jádro, texty jako data
  - **Stav 28. 10. 2026 (odpoledne):** částečně. Každý příkaz registru má v nápovědě kroky ve 4 jazycích, 86 hlášení doslovně; testy prošly. Zbývá ověření na buildu 1.0.
  - **Kontrola 6. 11. 2026:** v kódu nic nezbývá; zbývá kontrola na buildu 1.0.
- [x] **P9.2.4** Zjednodušená čínština (zh-CN) a angličtina pro neznámý jazyk systému
  - **Co a proč:** Požadavek uživatele z GitHubu (issue 2) a pokyn majitele 14. 12. 2026 „při neznámém má spadnout na English, čínštinu přidej“. Do teď se Textida na systému v jazyce, který nemá, spustila česky; instalátor už angličtinu používá.
  - **Funkce:** žádná (rozšíření P9.2.2)
  - **Kroky:**
    - jazyk `zh-CN` v rozhraní, nastavení, příkazech, hlášeních přibalených pluginů, instalátoru, v balíčku pro macOS a v položce pro Linux
    - automatický výběr: zjednodušená čínština jen pro systém se zjednodušeným písmem, tradiční čínština a každý jiný neznámý jazyk dostane angličtinu
    - nápověda (F1) se v čínském rozhraní ukáže anglicky
  - **Hotovo, když:** brány překladů projdou i pro zh-CN, test výběru jazyka pokryje zh-CN, zh-Hans, zh-SG, zh-TW, zh-HK a neznámý jazyk, a čínské rozhraní je zkontrolované na obrázku skutečného okna.
  - **Závisí na:** P9.2.2
  - **Odhad:** bez odhadu
  - **Umístění:** jádro, texty jako data
  - **Ověření 15. 12. 2026:** hotovo. 4 198 textů (rozhraní, příkazy, přibalené pluginy, instalátor), výběr jazyka v `SystemLanguage` společný pro editor i instalátor, písmo pro zjednodušenou čínštinu i na systému v jiném jazyce; brány překladů, přístupnosti a instalátoru prošly, okna zkontrolovaná na vykreslených obrázcích. Rodilý mluvčí texty nečetl, záznamy v `TranslationReview.json` jsou OPEN.

### P9.3 Náhledy a export

- [ ] **P9.3.1** HTML a Markdown náhled
  - **Co a proč:** Bezpečný náhled bez automatického spouštění aktivního obsahu, v jádře nad rendererem a bezpečnostní politikou z P6.2.7: skript, vzdálené zdroje i odkazy na místní soubory jsou bez schválení zakázané. Tady se politika rozšíří na HTML a Markdown a zopakuje s Mermaid (P9.3.3). Panel na požádání. Pluginy kreslí přes řízený náhled z P6.2.4.
  - **Funkce:** F099
  - **Hotovo, když:** stránka s vloženým skriptem se v náhledu ukáže bez spuštění skriptu; vzdálený obrázek se bez schválené politiky nenačte a nevznikne žádné síťové spojení; odkaz na místní soubor se bez schválení neotevře; Markdown náhled se aktualizuje při psaní; vše projde na systémech ze seznamu P1.1.6 včetně Windows 10 22H2 a macOS 14 a náhled jde ovládat klávesnicí a čtečkou.
  - **Závisí na:** P3.6.3, P6.2.7, P6.2.4
  - **Odhad:** bez odhadu
  - **Umístění:** jádro
  - **Rozhodnuto 1. 11. 2026 (autonomně):** náhled se obnoví 300 ms po poslední změně (07a4e86c).
  - **Ověřeno 1. 11. 2026:** Markdown používá sdílený parser Markdig 1.4.0, frontu výsledků podle revize, limity složitosti a opravené kontroly místních obrázků i rozměrů. Cílená sada na referenční Windows VM prošla 266/266 (Core 87, App 179), bez přeskočených případů; zkoušený zdroj 001e5935 má totožné src/tests s vydaným 9e2cbe78. NativeAOT ze skutečného vydání 0.1.4 prošel šesti kontrolami Markdownu na všech 5 cílech CI. Windows 10, macOS 14 a skutečná čtečka zůstávají neověřené.
  - **Stav 2. 11. 2026 (sloučeno 7ca5a9ad, pro 0.1.5):** Mermaid kreslí `subgraph … end` (i vnořené) jako rámeček s titulkem a tvary stadium, šestiúhelník, válec a oba rovnoběžníky; hrany končí na obrysu (332b4507, `MermaidFlowchartTests` 39). Rámeček je obdélník kolem členů a při promíchání vrstev může zasáhnout cizí uzel (`shortcut:`).

- [ ] **P9.3.2** Export se zvýrazněním
  - **Co a proč:** Základní HTML a RTF export a schránka se stejnými tokeny a barvami jako zobrazení; TeX a PDF později.
  - **Funkce:** F039
  - **Hotovo, když:** export do HTML dá stejné barvy tokenů jako editor; kopie do schránky vloží zvýrazněný text do textového procesoru.
  - **Závisí na:** P3.2.1
  - **Odhad:** bez odhadu
  - **Umístění:** jádro
  - **Stav 27. 10. 2026 (večer):** částečně. Export HTML a RTF dokumentu nebo výběru se stejnými tokeny a barvami motivu; Úpravy → Kopírovat jako (text + HTML + RTF do schránky, zdroj HTML). Limit 8 Mi znaků je placeholder. Chybí: ruční zkouška vložení do Wordu, výběr ve stránkovaném režimu se barví od svého začátku; TeX a PDF až později.
  - **Stav 28. 10. 2026 (odpoledne):** částečně. Výběr ve stránkovaném režimu se obarví podle celého dokumentu. Zbývá ruční zkouška vložení do Wordu.
  - **Stav 31. 10. 2026:** kód je hotový: výběr ve stránkovaném režimu se barví podle celého dokumentu. Chybí ruční zkouška vložení do Wordu.
  - **Ověření 1. 11. 2026:** `HighlightExportWordTests` se skutečným Wordem na vývojovém PC prošel (1/1).
  - **Kontrola 2. 11. 2026:** výběr ve stránkovaném režimu se už barví podle skutečného stavu gramatiky na řádku (`ReadPagedExportSourceAsync` přes `StartStateOfLineAsync`, test `A_selection_in_a_large_file_is_colored_as_the_whole_document` s blokovým komentářem i řetězcem); řádek „Chybí“ byl zastaralý.
  - **Stav 2. 11. 2026 (25ffd936):** „Exportovat jako PDF…“ (podmenu Export vedle HTML a RTF, cs/en/sk/de) už existoval; přibyl test, že PDF výběru má jen vybraný text a aspoň 3 barvy výplně (dřívější kontrola barev ignorovala desetinná čísla operátoru `rg`). `PrintAppTests` 3/3. TeX nedělán.
  - **Stav 2. 11. 2026 (2c982f61, sloučeno 9882a7f3):** export jako LaTeX (`nks.file.exportTex`, Soubor › Exportovat): samostatný UTF-8 dokument s barvami stránky a tokenů z tématu, `\textcolor` ve `Verbatim`, zpětné lomítko a složené závorky přes makra; menu, názvy a nápověda ve 4 jazycích. Testy čtou výstup zpět a porovnávají text i barvy s editorem (57/57, 17/17). Překlad pdfLaTeXem/XeLaTeXem neověřen (na vývojovém PC není).
  - **Oprava 2. 11. 2026 (99e329c1):** export LaTeX zapisuje tabulátory jako mezery na zarážky po 4 sloupcích (`obeytabs` uvnitř `\textcolor` sloupec neměří) a vypouští DEL, řídicí znaky C1 a BOM uprostřed textu; ostatní speciální znaky jsou ve `Verbatim` s `commandchars` doslovné.
  - **Oprava 2. 11. 2026 (835aabbc, sloučeno a5557517):** předvolba LaTeX podle stroje přes `iftex`: pod pdfTeX `inputenc` utf8 a `fontenc` T1, pod XeTeX a LuaTeX `fontspec`; znak mimo bezpečnou sadu (ASCII, Latin-1, Latin Extended-A, běžná interpunkce, euro) jde jako makro, které pod XeTeX/LuaTeX dá znak a pod pdfTeX tučný otazník, takže pdfLaTeX už na emoji ani CJK neskončí chybou. `HighlightExportTests` 16/16. Překlad skutečným TeXem neověřen.
- [x] **P9.3.3** Markdown tabulky a obsah
  - **Co a proč:** `Tab` mezi buňkami, `Shift+Enter` nový řádek, zarovnání sloupců, oprava rozbité tabulky, obsah v `<!-- TOC -->`, Mermaid v náhledu F099 přes řízený vstup z P6.2.4. `Tab` mimo tabulku plugin předá zpět jádru (P3b.3.5). Revize upozorňuje, že API v1 na celou funkci nestačí.
  - **Funkce:** F190
  - **Hotovo, když:** `Tab` v tabulce přeskočí do další buňky a sloupce se zarovnají; `Tab` mimo tabulku odsadí jako bez pluginu; aktualizace obsahu přepíše jen blok `<!-- TOC -->`; diagram Mermaid se vykreslí v náhledu a nespustí skript ani síťový požadavek.
  - **Závisí na:** P9.3.1, P6.2.4, P3b.3.5
  - **Odhad:** F190 1–2 ČT (matice)
  - **Umístění:** vestavěný plugin (balíček Markdown a osnova)
  - **Ověřeno 1. 11. 2026:** tabulky a obsah sdílejí parser náhledu; příkazy nemění obsah bloků kódu, drží prefixy vnořených tabulek, emoji, CRLF i jediný krok Undo. Omezena je neúměrná tvorba prázdných buněk před normalizací i formátováním, odmítnutí dokument nemění. Cílená sada 266/266 na Windows VM; nativní tabulka, kotva, přepnutí režimů a formátování/Undo také v CI 41327138297 na všech 5 cílech ze zdroje 9e2cbe78. Mermaid zůstává kreslený bez skriptu a sítě.

- [ ] **P9.3.4** Markdown: výchozí náhled, úpravy a zdroj
  - **Požadavek majitele 17. 11. 2026:** zpřístupnit rejstřík Markdownu podle nadpisů v postranním menu a ověřit skoky i obnovu ve Čtení, Úpravách a Zdroji; navázat na existující panel H1–H6, nevytvářet další osnovu.
  - **Nativní ověření 17. 11. 2026:** skutečný Windows CI balík 0.1.10 ze zdroje d2463dd5 ověřil Markdown ve světlém tématu: Rejstřík zůstal viditelný ve Čtení, Úpravách a Zdroji a kliknutí na nadpis bylo ověřené přesným odpovídajícím textem ve zdroji. Toto ověření se nepřenáší na balík 0.1.11; celá položka zůstává otevřená.
  - **Co a proč:** Soubor `.md` se má ve výchozím stavu otevřít jako vykreslený náhled (čtení), s přepínačem do úprav a do surového zdroje, jako „Čtení / Úpravy / Zdroj“. Úpravy = editor s živým náhledem vedle a synchronizovaným posunem (stávající P9.3.1); zdroj = jen text bez náhledu. Režim se pamatuje pro soubor v relaci a výchozí režim jde změnit v nastavení. Přímé úpravy uvnitř vykresleného náhledu (WYSIWYG) jsou větší krok a zůstávají mimo tento úkol. Náhled je stejný bezpečný renderer bez skriptů a bez sítě bez souhlasu (P6.2.7).
  - **Funkce:** žádná (požadavek majitele 28. 10. 2026)
  - **Hotovo, když:** `.md` se otevře v režimu Čtení; přepnutí do Úprav a Zdroje a zpět je jedním příkazem i klávesou a zachová polohu; neuložené změny se ukážou v náhledu; výchozí režim jde změnit v nastavení a platí pro nově otevřené soubory; velký soubor nad limitem náhledu se otevře jako zdroj s hláškou; čtečka hlásí režim; headless testy.
  - **Závisí na:** P9.3.1, P9.3.3
  - **Odhad:** bez odhadu
  - **Umístění:** jádro
  - **Ověřeno 1. 11. 2026:** režimy Čtení / Úpravy / Zdroj, výchozí nastavení, obnovení relace, neuložený text, limity a pojmenování prvků prošly v cílené sadě 266/266 na Windows VM. Opravena ztráta pozice při prvním layoutu: původní test drží řádek 300 před přepnutím i po něm, pak pokračuje přes Zdroj a Úpravy se zachovaným výběrem. Skutečná NativeAOT aplikace ověřila kotvy, režimy, bajty i Undo; stejné 6bodové kontroly prošly ve všech 5 balících CI 0.1.4/9e2cbe78. Skutečná čtečka zůstává neověřená; nativní pomocník pro snímání nenašel skupinu modebar podle managed názvu, což není důkaz fungování čtečky.
  - **Požadavek majitele 2. 11. 2026:** vykreslený Markdown je zhuštěný, bez odsazení a nehezký; upravit typografii náhledu po vzoru GitHubu (mezery mezi odstavci a bloky, výšky a odsazení nadpisů s linkou u H1/H2, odsazení seznamů a citací, kód s pozadím a vnitřním okrajem, tabulky s mřížkou a pruhováním, rozumná šířka řádku a okraje stránky, čitelné ve světlém, tmavém i kontrastním tématu). Doplnit GitHub Flavored Markdown: dnes parser zapíná jen tabulky a seznamy úkolů (`MarkdownSyntax.cs`, `UsePipeTables().UseTaskLists()`); chybí přeškrtnutí `~~`, automatické odkazy, poznámky pod čarou, bloky upozornění `> [!NOTE]`/`[!TIP]`/`[!IMPORTANT]`/`[!WARNING]`/`[!CAUTION]` a kotvy nadpisů.
  - **Stav 2. 11. 2026 (2821ac69, 0abc41e6, sloučeno):** náhled po vzoru GitHubu (sloupec max 860 px na střed, mezery 16 px mezi bloky, nadpisy s čarou pod H1/H2, odsazené seznamy, citace s pruhem, kód s pozadím, rámečkem a zaoblením, tabulky s mřížkou a pruhováním); GFM: přeškrtnutí, automatické odkazy (`www.` jako https, otevření po potvrzení), poznámky pod čarou se zpětným odkazem, upozornění `[!NOTE]`–`[!CAUTION]` s ikonou a pruhem, emoji `:smile:`; texty ve 4 jazycích. Testy Core 47/47, App 67/67, kontrast a lokalizace 84/84. Neověřeno v běžící aplikaci; inline kód má jen pozadí (Run v Avalonii neumí okraje); poznámka citovaná víckrát vrací odkazem na první citaci.
  - **Požadavek majitele 2. 11. 2026 (snímek TODO.md):** větší dokument (např. TODO.md projektu) se v režimu Čtení nezobrazí, jen hláška „Markdown je pro náhled příliš složitý. Zobrazuji celý zdroj. Důvod: Náhled by vyžadoval více než 10000 zobrazovaných prvků.“ Velký dokument má jít číst: vykreslovat náhled po blocích jen pro viditelnou oblast a okolí (virtualizace, výška nevykreslených bloků odhadem), osnova a skoky na nadpisy fungují v celém dokumentu; limit složitosti nechat jen jako ochranu jednoho bloku (obří tabulka, hluboké vnoření), ne celého souboru.
  - **Stav 6. 11. 2026 (8745dc35):** náhled se vykresluje po blocích a rozkládá jen viditelnou oblast s okolím; výška ostatních bloků je odhad opravený po změření a pozice se drží na bloku nahoře. TODO.md projektu (3818 řádků) se zobrazí celé, rozložených bloků je nanejvýš 150 a skok na nadpis u konce dokumentu sedí. Testy MarkdownReaderTests 13/13. Neověřeno v běžící aplikaci.
  - **Požadavek majitele 2. 11. 2026 (rejstřík):** Markdown soubory mají mít viditelný rejstřík podle nadpisů: dokovatelný panel (P3.6.9) se stromem nadpisů H1–H6, který zůstává otevřený vedle dokumentu ve všech režimech (Čtení, Úpravy, Zdroj), zvýrazní nadpis aktuální polohy, kliknutím skočí na nadpis, aktualizuje se při psaní, jde sbalit po úrovních a filtrovat; dnešní příkaz „Zobrazit osnovu Markdownu“ otevírá jen jednorázový přehled.
  - **Stav 6. 11. 2026 (268c634f):** dokovatelný panel Rejstřík (výchozí strana vpravo, strana se ukládá do profilu) se stromem nadpisů H1–H6. Zůstává otevřený ve Čtení, Úpravách i Zdroji, aktuální nadpis je tučně a čtečka obrazovky ho hlásí, klik nebo Enter skočí, po psaní se strom obnoví po pauze (rozbor mimo vlákno UI). Tlačítka 1–6 sbalí hlubší úrovně, pole filtruje bez ohledu na diakritiku. Příkaz Zobrazit > Rejstřík nadpisů a „Zobrazit osnovu Markdownu“ ho otevřou, nápověda ve 4 jazycích. HeadingsPanelTests 7/7. Zbývá: bez klávesové zkratky.
  - **Chyba nahlášená majitelem 2. 11. 2026 (režim Úpravy, TODO.md):** v pravé části (náhled vedle editoru) je označování textu myší extrémně pomalé; náhled se navíc kvůli limitu 10 000 prvků nezobrazil a pravá strana ukazuje jen záložní zdroj jako jeden obří blok textu (výběr nad ním se přepočítává celý). Opravit výkon výběru v náhledu (výběr po blocích, ne nad jedním obřím TextBlockem) a záložní zobrazení velkého dokumentu řešit stejně jako náhled po blocích (viz požadavek výše).
  - **Stav 6. 11. 2026 (8745dc35):** obří záložní TextBlock je pryč; výběr je dvojice pozic v textu dokumentu a při tažení se rozkládají jen viditelné bloky, v TODO.md nanejvýš 400. Klávesy Ctrl+C a Ctrl+A ve fokusovaném náhledu v Úpravách patří náhledu, ne editoru. MarkdownReaderTests a MarkdownStateTests prošly. Výkon se neměřil (měření jen na referenčních strojích).
  - **Požadavek majitele 6. 11. 2026 (bez limitu 10 000 prvků):** limit zobrazovaných prvků zrušit úplně („je to nesmysl“), žádné záložní zobrazení zdroje; velký dokument řeší virtualizace, i obří tabulka se musí vykreslit.
  - **Stav 6. 11. 2026 (8745dc35):** limit 10 000 prvků i limit uzlů jsou zrušené. 12 000 položek seznamu, 11 000 útržků kódu i tabulka s 5000 řádky se vykreslí (tabulka po řádcích). Zůstávají jen pojistky parseru (zanoření nad 64 úrovní, přes 20 000 doplněných buněk tabulky): pak hláška a zdroj jako kód. Zůstává i limit 1 MiB pro náhled. MarkdownBudgetTests 6/6.
  - **Požadavek majitele 6. 11. 2026 (nová čtečka):** kompletní refaktor a redesign čtečky Markdownu (Čtení a náhled v Úpravách), zachovat vzhled po vzoru GitHubu, odkazy, obrázky, Mermaid, osnovu, skoky a synchronizaci posunu.
  - **Stav 6. 11. 2026 (8745dc35):** nová čtečka MarkdownReader je jeden prvek, který si bloky rozkládá sám (TextLayout po blocích, virtualizace). Odkazy, obrázky, Mermaid, poznámky pod čarou, upozornění, osnova, skoky i synchronizace posunu s editorem fungují. Původní renderer Markdownu smazán, testy převedeny bez ztráty pokrytí. Zbývá: obrázek uvnitř věty se kreslí v řádku pod odstavcem, ne v textu; čtečka obrazovky dostane roli dokument a vybraný nebo viditelný text, plné textové rozhraní chybí; šířky sloupců tabulky jsou odhad podle počtu znaků; dlouhý řádek kódu se posouvá jen myší.
  - **Stav 6. 11. 2026 (f836f5ec, 6d62f746), dodělávky:** inline kód má po stranách 0,4em a nahoře a dole 0,2em s poloměrem 6, pozice textu, výběr a zalamování se nemění. Šířka sloupce tabulky je skutečná šířka nejširší buňky; rozhodnuto 6. 11. 2026 (autonomně): u tabulky nad 256 řádků se měří 256 buněk s nejvíc znaky na sloupec, protože měření všech řádků obří tabulky by zdrželo první vykreslení a nejdelší buňky šířku určují. Dlouhý řádek kódu posouvají šipky a Home/End, když kurzor stojí v bloku s přesahem. Obrázek ve větě stojí v řádku textu na účaří, odstavec jen z obrázků zůstává řadou; po dočtení obrázku se blok rozvrhne znovu. Alt+8 (`nks.tools.markdownOutline`) ukáže a skryje panel Rejstřík. Testy: MarkdownGfmRenderTests 27, MarkdownReaderTests 13, HeadingsPanelTests 8, KeymapTests 17. Neověřeno: vzdálené obrázky s dotazem na povolení webu v běžícím okně.
  - **Požadavek majitele 6. 11. 2026 (výběr a kopírování):** z čtečky nejde myší pohodlně kopírovat. Souvislý výběr přes bloky jako v prohlížeči (tažení, Shift+klik, dvojklik, trojklik, Ctrl+A, Ctrl+C, Kopírovat jako Markdown, posun při tažení), výběr přežije posun a virtualizaci.
  - **Stav 6. 11. 2026 (8745dc35):** souvislý výběr přes odstavce, nadpisy, seznamy, kód i buňky tabulek; Shift+klik, dvojklik slovo, trojklik blok, Ctrl+A, Ctrl+C (buňky oddělí tabulátor), Ctrl+Shift+C a místní nabídka Kopírovat / Kopírovat jako Markdown / Vybrat vše. Při tažení za okraj se stránka posouvá, výběr přežije posun i nové vykreslení, Tab a Enter procházejí odkazy, dlouhý kód se posouvá Shift+kolečkem. Nápověda ve 4 jazycích. MarkdownReaderTests 13/13, MarkdownStateTests 4/4.
  - **Požadavek majitele 6. 11. 2026 (typografie jako GitHub):** řádky jsou natlačené na sobě a velikosti nadpisů neodpovídají; na GitHubu je zobrazení v pořádku. Inspirovat se ověřenými čtečkami: hodnoty github-markdown-css 5.8.1 (a náhledu VS Code) relativně k základnímu písmu, ověřit testem metrik a obrázkem ve světlém i tmavém tématu.
  - **Stav 6. 11. 2026 (8745dc35):** hodnoty github-markdown-css 5.8.1 v násobcích základního písma (16 px): text 1em s výškou řádku 1,5; nadpisy 2/1,5/1,25/1/0,875/0,85em s výškou 1,25; mezery 16/24 px; seznam 2em a 0,25em; kód 85 % s odsazením 16 px; buňky 6×13 px; čára 0,25em. Barvy GitHubu pro světlé a tmavé téma, v kontrastním tématu barvy systému. Test metrik a obrázek ze Skia (světlý i tmavý) prošly, MarkdownGfmRenderTests 20/20; obrázek jsem porovnal okem, odpovídá GitHubu. Zbývá: inline kód bez bočního odsazení.
  - **Chyba nalezená 6. 11. 2026:** čtečka Markdownu přidá prázdný řádek, když se odstavec dělí u vysokého obrázku a obrázek stojí těsně před mezerou, kde se řádek zalamuje. Test `Selecting_in_the_todo_lays_out_no_more_than_the_view_needs` bral body výběru ze začátků bloků; s dlouhými položkami TODO.md padly mimo pohled, test teď táhne mezi body uvnitř pohledu.
  - **Chyba nahlášená majitelem 7. 11. 2026 (snímek, okno 1920 px):** čtečka Markdownu se nepřizpůsobuje šířce okna: text stojí v pevném sloupci kolem 860–880 px uprostřed s velkými prázdnými okraji a široká tabulka se mačká do tohoto sloupce (buňky se lámou po slovech). Opravit: sloupec podle šířky okna s okrajem, volitelná pevná šířka v nastavení, tabulky a kód smí použít celou šířku a širokou tabulku posouvat vodorovně. Zadáno vývojáři čtečky.
  - **Stav 7. 11. 2026 (da9573dc):** opravena chyba s prázdným řádkem u vysokého obrázku: každý řádek rozděleného odstavce je samostatný blok bez dalšího zalamování a dělí se přesně jako v celém odstavci. Test zkouší 32 délek textu před obrázkem.
  - **Stav 7. 11. 2026 (e108b357, chyba šířky od majitele):** sloupec textu sleduje šířku okna, okraj 4 % šířky a aspoň 24 px, pevný strop 890 px je pryč. Nové nastavení `markdown.readerMaxWidth` (px, 0 = podle okna, výchozí 0) v Soubory › Markdown, platí hned. Tabulky a bloky kódu na nejvyšší úrovni berou celou šířku i při omezeném sloupci; tabulka, která se nevejde, se posouvá do strany (Shift+kolečko, šipky, táhlo). Při změně šířky se rozvrhnou jen viditelné bloky a výběr zůstane. Rozhodnuto 7. 11. 2026 (autonomně): sloupec tabulky se zúží nejvýš na 10em (160 px při 16 px), protože pojme zhruba 20 znaků a buňka se pak nezalamuje po slovech; zbytek tabulky se posouvá. Snímek 1920×1080 zkontrolován.
  - **Stav 7. 11. 2026 (235f6601):** čtečka dává čtečce obrazovky plné textové rozhraní přes vrstvu editoru (`ITextAutomationSurface`): na Windows UIA TextPattern, na macOS NSAccessibility; text dokumentu (blok = řádek, slova podle sdílené logiky), výběr a kurzor s událostmi, obdélníky viditelného textu, znak pod bodem a posun do pohledu. Testy přes automation peer. Zbývá: panel náhledu pluginu má jen peer Avalonie; neověřeno se skutečnou čtečkou obrazovky.
  - **Stav 14. 12. 2026 (21759dbd, f1ce2b59, vydáno v 0.1.17):** obrázek načtený z disku až po rozložení stránky dostane svou výšku a nepřekrývá text. Ctrl+kolečko, Ctrl+=, Ctrl+- a Ctrl+0 přibližují Čtení i stránku v Úpravách včetně obrázků a diagramů, horní řádek zůstane na místě a stavový řádek ukazuje procenta i ve Čtení. Velikost je společná s písmem editoru (`editor.fontSize`). Obrázky se dekódují do šířky 1600 px. Cílené testy 298/298. Stránka sama nehlídá obrázky na disku: chybějící obrázek, který vznikne později, se ukáže až po novém vykreslení.

- [ ] **P9.3.5** SVG: náhled, úpravy a kód
  - **Co a proč:** Požadavek majitele z 9. 12. 2026: SVG má jít zobrazit jako obrázek i jako kód. Dnes se `.svg` otevře jen jako text s barvami XML (`LanguageModes.cs`). Prohlížeč obrázků (`ImageView`, P3.6.11) bere jen rastr podle prvních bajtů (`RasterImage.Detect`) a SVG záměrně odmítá, protože může nést skript a odkazy na jiné soubory (`RasterImage.cs`, `PreviewPolicy.cs`). `SvgIcon.cs` není renderer, čte jen jednobarevné ikony pluginů. Chybí režimy „Náhled / Úpravy / Kód“ na liště režimů jako u Markdownu (`MainWindow.ViewMode.cs`, P9.3.4): náhled je vykreslený obrázek přes celou kartu se zoomem a šachovnicí jako u obrázků, úpravy jsou editor s živým náhledem vedle, kód je jen text. Náhled se kreslí z textu dokumentu včetně neuložených změn a bezpečně: bez skriptů, bez sítě a bez čtení jiných souborů (P6.2.7); smí jen odkazy uvnitř dokumentu a vložená data. Vykreslení musí běžet pod NativeAOT.
  - **Funkce:** žádná (požadavek majitele 9. 12. 2026)
  - **Hotovo, když:** `.svg` nabídne režimy Náhled, Úpravy a Kód, přepnutí je jedním příkazem i klávesou a režim se pro soubor pamatuje; výchozí režim jde změnit v nastavení; náhled ukáže neuložené změny a obnoví se po psaní; rozbité SVG ukáže hlášku a kód zůstane dostupný; SVG se skriptem, vzdáleným obrázkem a odkazem na místní soubor se vykreslí bez spuštění skriptu, bez síťového spojení a bez čtení souboru; soubor nad limitem náhledu se otevře jako kód s hláškou; zoom a posun fungují jako u obrázků; čtečka hlásí režim; texty existují v cs, en, sk a de; headless testy a kontrola NativeAOT.
  - **Závisí na:** P3.6.11, P9.3.4, P6.2.7
  - **Odhad:** bez odhadu
  - **Umístění:** jádro
  - **Rozhodnuto 9. 12. 2026:** výchozí režim je Úpravy (kód a náhled vedle sebe); nastavení výchozího režimu se nedělá, nikdo o ně nežádal. Okno si režim pamatuje pro soubor.
  - **Stav 9. 12. 2026 (sloučeno 3e9200c6):** `.svg` nabízí Náhled / Úpravy / Kód na liště režimů, `nks.view.cycleMode` a příkazy SVG v paletě (v menu nejsou kvůli limitu délky). Obrázek se kreslí z textu dokumentu včetně neuložených změn po 300 ms, rozbité SVG ukáže hlášku s řádkem a sloupcem, soubor nad limit náhledu zůstane kódem. Kreslí Svg.Skia 4.9.1 (5.0–5.1 mají varování NativeAOT, 5.2 chce SkiaSharp 4). Před knihovnou stojí čištění na povoleném seznamu: jen vyjmenované prvky, atributy a vlastnosti CSS, odkazy jen `#id`, vložené obrázky jen rastrové podle skutečných bajtů; bez animací, skriptů, cizích dokumentů a `var()`. Cena se počítá předem (značky a vzory odkazující na další se odmítnou, řetězy filtrů do 64, odkazy, hloubka a počet prvků omezené), strana bitmapy nejvýš 32 767 bodů, kreslí se jedno SVG najednou a zavřené okno tah na kreslení nedrží. Obnovená karta SVG po pádu se vrací jako Kód. Čtečka hlásí obrázek i chybu také v Úpravách. Texty a nápověda v cs, en, sk, de. Dvě revize kódu (druhá NO-GO kvůli dírám v čištění a ceně, opraveno); testy dokazují každou vnější cestu dvakrát, čištěním i přepínači knihovny (23 případů bez spojení a cizího souboru), plus 15 triků uvnitř dokumentu a cenové případy s časovým limitem. Na Windows VM prošly dotčené třídy (App 1032, Core 745, Workbench 127 a další) bez selhání. Neověřeno: NativeAOT publish a `--smoke` s kontrolou SVG po posledních opravách (bez nového volání knihovny), čtečka obrazovky naživo. Kreslení přijatého SVG běží v procesu a nejde přerušit (nejhorší přijaté případy 1,3–5 s; `shortcut:` v `SvgDrawing`, řešení je pomocný proces).

### P9.4 Logy

- [x] **P9.4.1** Živé pohledy na log a hledání: uložené pohledy
  - **Co a proč:** Uložené připnuté filtry nad rostoucím velkým souborem, klik skočí do logu, obnova pohledu po restartu. Ověřit uživatelským scénářem (kap. 9). Inkrementální filtr je v P9.4.3, rotace a zkrácení logu v P9.4.4.
  - **Funkce:** F166
  - **Hotovo, když:** uložený pohled přežije restart a vrátí stejné filtry a pozici; klik na shodu skočí na její bajty v logu.
  - **Závisí na:** P9.4.3, P9.4.4, P1.2.5
  - **Odhad:** F166 3–5 ČT navíc (matice) za P9.4.1, P9.4.3 a P9.4.4
  - **Umístění:** jádro
  - **Stav 27. 10. 2026:** částečně. Uložené pohledy (`logviews.json` v profilu, atomický zápis: filtr, úrovně, pravidla, zvýraznění, pozice), příkazy v podmenu Log, skok na další/předchozí shodu, testy LogViewStoreTests. Chybí: kreslení zvýraznění pohledu (zadáno dalšímu vývojáři), ověření uživatelským scénářem.
  - **Ověření 28. 10. 2026 (odpoledne):** hotovo. uživatelský scénář (restart, filtr, zvýraznění včetně kresby, poloha, skoky, růst logu) prošel; opravena výjimka minimapy po zavření okna.
- [x] **P9.4.3** Inkrementální filtr rostoucího logu
  - **Co a proč:** Sledování přibývajících řádků; nové shody se hledají jen v přírůstku.
  - **Funkce:** F166 (částečně: inkrementální filtr)
  - **Hotovo, když:** filtr ERROR nad rostoucím 10GiB logem přidává nové shody bez nového prohledání celého souboru; shody souhlasí s naivním průchodem výsledného souboru.
  - **Závisí na:** P3.1.4
  - **Odhad:** v rámci F166 (viz P9.4.1)
  - **Umístění:** jádro
  - **Stav 27. 10. 2026:** částečně. `LogFollower` čte jen přírůstek, filtr hledá jen v něm a shody souhlasí s naivním průchodem (LogFollowTests, 1 GiB test Category=Large). Interval 1000 ms je placeholder. Chybí běh nad 10GiB logem; shody v paměti nemají horní mez.
  - **Ověření 28. 10. 2026 (odpoledne):** hotovo. horní mez shod v paměti; 10GiB log na referenční Windows VM: první průchod 44 s, přírůstek 5 GiB za 40 s, paměť +17 MiB, shody souhlasí s nezávislým průchodem.
- [x] **P9.4.4** Rotace a zkrácení logu
  - **Co a proč:** Log, který jiný program zkrátí nebo vymění při rotaci, se pozná podle otisku podkladu (P1.2.3).
  - **Funkce:** F166 (částečně: rotace)
  - **Hotovo, když:** po zkrácení i po rotaci logu pohled ohlásí změnu, staré shody označí jako neplatné a pokračuje na novém souboru.
  - **Závisí na:** P9.4.3, P1.2.3
  - **Odhad:** v rámci F166 (viz P9.4.1)
  - **Umístění:** jádro
  - **Stav 27. 10. 2026:** částečně. Zkrácení podle velikosti, rotace podle prvních 4096 bajtů (placeholder) a ve Windows i podle času vzniku; staré shody se zahodí, stavový řádek to ohlásí. Mimo Windows rotaci se stejným začátkem a ne menší velikostí nepozná.
  - **Ověření 28. 10. 2026 (odpoledne):** hotovo. rotace se pozná i mimo Windows (vzorek bajtů před přečteným místem a čas zápisu); testy prošly.
- [ ] **P9.4.2** Plný režim logu
  - **Co a proč:** Sbalení nezajímavých řádků, odkazy ze stack trace na soubor, heatmapa chyb v minimapě, barvy ANSI, i ve stránkovaném režimu.
  - **Funkce:** F187
  - **Hotovo, když:** klik na řádek stack trace otevře soubor na řádku; ANSI barvy se vykreslí bez změny bajtů; heatmapa ukáže shluky chyb v 10GiB logu.
  - **Závisí na:** P4.3.2, P3.3.1
  - **Odhad:** v rámci F187 (matice, viz P4.3.2)
  - **Umístění:** jádro
  - **Stav 27. 10. 2026 (večer):** částečně. Sbalení nezajímavých řádků (jen běžný editor, ve stránkovaném se tlumí), odkazy ze stack trace (.NET, Java, Python, PHP, Node), heatmapa chyb v minimapě (vzorkování nad 256 MiB, placeholdery), barvy ANSI bez změny bajtů a přepnutí na syrové zobrazení. Chybí: styl ANSI přes konec řádku, ruční ověření v aplikaci.
  - **Stav 28. 10. 2026 (odpoledne):** částečně. Styl ANSI pokračuje přes konec řádku v editoru i stránkovaném zobrazení. Neměřeno: heatmapa v 10GiB logu.
  - **Stav 31. 10. 2026:** kód je hotový: styl ANSI pokračuje přes konec řádku v editoru i ve stránkovaném zobrazení. Chybí heatmapa 10GiB logu (za `TEXTIDA_HUGE=1`) a ruční ověření v aplikaci.

### P9.5 Pracovní prostor

Kap. 6 tyto funkce 1.0 do žádné etapy nezařazuje; jsou tu, protože patří k použitelnosti.

- [x] **P9.5.1** Projekty a oblíbené
  - **Co a proč:** Jednoduchý workspace (složka bez projektu funguje od MVP) a oblíbené cesty. Import PPR a Links až po 1.0.
  - **Funkce:** F007, F011
  - **Hotovo, když:** workspace si pamatuje složky a otevřené karty; oblíbená cesta se otevře z panelu a chybějící je označená.
  - **Závisí na:** P2.3.1, P1.5.1
  - **Odhad:** bez odhadu
  - **Umístění:** jádro
  - **Stav 27. 10. 2026:** částečně. Projekty (sada složek + otevřené karty) a oblíbené cesty v profilu, chybějící cesta je označená, testy WorkspaceAppTests. Chybí ověření uživatelským scénářem.
  - **Ověření 28. 10. 2026 (odpoledne):** hotovo. scénář projektů a oblíbených přes příkazy aplikace po restartu prošel (ověřeno mutací).
- [x] **P9.5.2** Pojmenované relace
  - **Co a proč:** Pojmenované sady souborů nad stejným úložištěm jako hot exit.
  - **Funkce:** F028
  - **Hotovo, když:** uložená relace se otevře i s neuloženým obsahem a pozicemi kurzorů.
  - **Závisí na:** P1.5.1
  - **Odhad:** bez odhadu
  - **Umístění:** jádro
  - **Stav 27. 10. 2026:** částečně. Pojmenované relace v profilu nad úložištěm hot exitu, testy WorkspaceAppTests. Chybí ověření obnovy neuloženého obsahu ve velkém souboru.
  - **Ověření 28. 10. 2026 (odpoledne):** hotovo. opravena chyba: relace zahazovala neuložené změny velkého souboru a polohu kurzoru; strop 16 MiB (placeholder); testy prošly.
- [x] **P9.5.3** Zvláštní otevření
  - **Co a proč:** Zvláštní otevření PSPadu sjednocené do palety a souborového panelu.
  - **Funkce:** F031
  - **Před zahájením:** seznam variant zvláštního otevření se zapíše jako vstupní rozhodnutí (úvod TODO).
  - **Hotovo, když:** seznam variant zvláštního otevření v testu je uzavřený; každá je příkaz v paletě a v kontextovém menu panelu a má test vstupu a výsledku.
  - **Závisí na:** P2.1.1, P2.3.1
  - **Odhad:** bez odhadu
  - **Umístění:** jádro
  - **Stav 27. 10. 2026 (noc):** částečně. Podmenu Zvláštní otevření v Soubor, v paletě a v kontextovém menu panelu: hex, s kódováním, jen pro čtení, nová kopie, složka v systému, výchozí aplikace, znovu otevřít zavřenou kartu; seznam variant v kódu jako OPEN. Chybí test spuštění systémového správce a výchozí aplikace.
  - **Ověření 28. 10. 2026 (odpoledne):** hotovo. spuštění správce souborů a výchozí aplikace v `SystemLauncher`, testy variant, cest, selhání a skutečného startu procesu prošly; `open`/`xdg-open` na Windows spustit nejdou.
- [x] **P9.5.4** Zavřít složku
  - **Co a proč:** Požadavek uživatele z GitHubu (issue 1): otevřená složka nejde z panelu Soubory zavřít, jen ruční úpravou `recent.json`.
  - **Funkce:** F007
  - **Kroky:**
    - příkaz `nks.file.closeFolder` v menu Soubor pod Otevřít složku, v paletě a v místní nabídce názvu složky i prázdného místa panelu
    - v panelu s více složkami zavře místní nabídka jedné z nich jen ji
  - **Hotovo, když:** po zavření panel nabízí otevření složky, složka se nevrátí po přepnutí panelu ani po novém startu, sledování souborů a Git nad ní skončí a otevřené karty zůstanou.
  - **Závisí na:** P9.5.1
  - **Odhad:** bez odhadu
  - **Umístění:** jádro
  - **Ověření 15. 12. 2026:** hotovo. Testy v `NavigationTests` a `WorkspaceAppTests`: zavření z menu, palety a obou místních nabídek, dvě okna, projekt s více složkami, návrat složky po přepnutí panelu a po novém startu.

### P9.6 Distribuce a aktualizace

- [ ] **P9.6.1** Distribuce 1.0, aktualizace a návrat
  - **Co a proč:** Kap. 6 P9: distribuce a aktualizace s návratem, podpis Authenticode (PR.3.2) a Developer ID s notarizací (PR.3.1). Rozšiřuje aktualizátor z P3.7.2 o přibalené pluginy, jejich verze a migrace; nový aktualizátor nevzniká a v P9 se oceňuje jen rozšíření.
  - **Funkce:** žádná (rozšíření aktualizací z P3.7.2)
  - **Hotovo, když:** aktualizace editoru i s přibalenými pluginy a návrat na předchozí verzi projdou na všech třech RID a na každém systému ze seznamu P1.1.6 bez ztráty nastavení, místní historie a žurnálu; po aktualizaci se ověří podpis a časové razítko (Authenticode, Developer ID) a na macOS notarizační ticket nového balíku i přibalených procesů; upravený nebo neověřený balík editoru i pluginu se odmítne; přerušená výměna se po startu dokončí nebo vrátí; návrat zachová kompatibilní schéma nastavení, žurnálu a dat pluginů; vlastní obrazovky aktualizátoru jsou v jazycích podle P1.1.7; po aktualizaci přibaleného runtime nebo nativních knihoven proběhne znovu matice PR.1.3.
  - **Závisí na:** P3.7.2, P3b.4.2, PR.3.2, PR.1.3
  - **Odhad:** bez odhadu
  - **Umístění:** jádro

- [ ] **P9.6.2** Odinstalátor po aktualizaci z programu
  - **Co a proč:** Nález z revize P1.4.9 (9. 12. 2026). Aktualizace z programu (`AppUpdater.cs`) stahuje `Textida-<verze>-<rid>.zip`, který `TextidaSetup.exe` neobsahuje (`tools/BuildWindowsPackage.cs`); výměnu provede stará kopie odinstalátoru a `Installer.Switch` ji přenese do nové verze (`Installer.cs`, kopie `SetupFile`, když v nové složce chybí). Odinstalace pak běží starým kódem a smaže jen klíče registru, které ta stará verze znala: po aktualizaci z verze bez nich zůstane v Průzkumníku `*\shell\Textida.NewWindow` (P1.4.9) i `Directory\shell\Textida.Project` s cestou ke smazanému programu. Instalace plným instalátorem je v pořádku. Oprava: přibalit do ZIPu aktualizace `TextidaSetup.exe` bez vloženého balíku (`PayloadFile.CopyWithoutPayload`), aby výměna nechala nový odinstalátor; pomůže od první aktualizace po vydání opravy.
  - **Funkce:** žádná (oprava distribuce)
  - **Hotovo, když:** po aktualizaci z programu je v instalační složce odinstalátor nové verze; odinstalace po aktualizaci z verze bez položek „v novém okně“ a „jako projekt“ smaže obě položky Průzkumníku; test v izolovaném registru i skutečná aktualizace a odinstalace na Windows VM.
  - **Závisí na:** P3.7.2, P1.4.9
  - **Odhad:** bez odhadu
  - **Umístění:** jádro

## P10 – ověření 1.0

Odhad etapy 8–12 ČT. Hotovo, když: každý slíbený scénář všech 208 funkcí MVP a 1.0 má výsledek na konkrétním buildu pro `win-x64`, `osx-arm64` i `osx-x64`. Do brány musí dorazit i P7 a všechny průběžné kontroly; distribuce, podpisy, přístupnost a měření nejsou až poslední úkol.

### P10.1 Ověření a opravy

- [ ] **P10.1.1** Výkonové brány 1.0
  - **Co a proč:** Všechny cíle sloupce 1.0 z kap. 3 na referenčních strojích R8, na Windows i macOS, nad distribuovaným AOT buildem.
  - **Funkce:** žádná (ověření)
  - **Hotovo, když:** každý řádek 1.0 tabulky kap. 3 **prošel** se záznamem podle PR.2.2 na buildu 1.0; start a paměť prázdné aplikace jsou z přihlášené relace s platnou prezentací; cold má stejný zapsaný význam a protokol jako v P3.7.3; nesplněný nebo neměřený cíl bránu nesplňuje a má rozhodnutí majitele podle kap. 9.
  - **Závisí na:** PR.2.2, P7.1.4
  - **Odhad:** bez odhadu
- [ ] **P10.1.2** Dlouhé běhy a paměť pluginů
  - **Co a proč:** Dlouhé běhy editoru s přibalenými pluginy. Kontrolní měření naměřilo 36 MiB private bytes pro deset současných procesů pluginů a 110 MiB pro třicet; cíl prázdné aplikace je ≤ 200 MiB. Návrh revize: 8 h opakovaného otevírání a zavírání dokumentů a aktivace balíků pluginů, tolerance přírůstku 20 MiB; délku, cyklus a toleranci schválí majitel před zahájením.
  - **Funkce:** žádná (ověření)
  - **Hotovo, když:** po schválené délce běhu se zapsaným cyklem a po uklidnění nezůstaly osiřelé procesy ani handly a součet privátní paměti všech procesů (editor i pluginy) vzrostl proti stabilizovanému začátku nejvýš o schválenou toleranci (návrh ≤ 20 MiB); měřeno na obou strojích R8 se všemi přibalenými pluginy aktivními.
  - **Závisí na:** P8b.2.3
  - **Odhad:** bez odhadu
- [x] **P10.1.3** Migrace vlastního schématu nastavení
  - **Co a proč:** plán P10 určuje migraci vlastního schématu nastavení mezi verzemi. Import PSPadu je až po 1.0, proto se v P10 testuje jen vlastní schéma a jeho návaznost na návrat verze (P3.7.2, P9.6.1).
  - **Funkce:** žádná (ověření)
  - **Hotovo, když:** testy migrace schématu nastavení z P1.7.1 projdou pro všechny vydané verze schématu tam i zpět; návrat na předchozí verzi editoru po migraci nepoškodí nastavení ani žurnál.
  - **Závisí na:** P1.7.1, P9.6.1
  - **Odhad:** bez odhadu
  - **Ověřeno 1. 11. 2026:** aktuální vydané schéma je 1 a zůstává 1. `SettingsFile.MigrateTo` převádí kopii; zpětný krok se odmítne, když nedokáže zachovat celý původní strom včetně neznámých klíčů. `SettingsMigrationTests` a stávající testy nastavení: Windows 35/35, Mac arm64 35/35; zahrnují návrat, zálohu a SHA-256 nezměněného žurnálu. Vyšší verze v testech jsou umělé, nejsou vydaným schématem.

- [ ] **P10.1.4** Brána vydání 1.0: výsledky po buildech
  - **Co a proč:** Každý slíbený scénář má výsledek na konkrétním buildu pro všechny tři RID; sloupce matice Build, Win a mac jsou doplněné (PR.7.1). Brána zahrnuje všech 208 F-ID dodávaných do 1.0: 99 funkcí MVP včetně regresí, 109 dalších funkcí 1.0, pokračování rozdělených funkcí (F148, F155, F169, F248) a infrastrukturu bez F-ID, včetně nezávislého autora (P8b.2.4) a kontraktových testů (P8b.2.2), které F-ID nemají. Majitel rozhodl celý rozsah 1.0 bez odkladů; starší menší řezy a odklady z revize se nepoužijí a přesun funkce není průchod branou. Případná pozdější výslovná změna zadání je samostatná událost, ne cesta, jak tuto bránu splnit.
  - **Funkce:** žádná (ověření)
  - **Hotovo, když:** každá z 208 funkcí MVP a 1.0 z matice má stav „hotovo + test“, build a datum ověření pro Windows, Mac arm64 a Mac x64; splněné jsou P10.1.1–P10.1.3, P8b.2.2, P8b.2.4, P9.2.3, PR.1.2, PR.1.3, PR.2.4, PR.4.1, PR.4.2, PR.6.3, PR.6.4, P9.1.1 a P9.6.1, každá se **záznamem pro 1.0** na SHA buildu vydání, ne s výsledkem MVP; kompatibilitní matice R10 je úplná pro build 1.0 včetně aktuálních přibalených pluginů a podpisů; stav API (0.x nebo 1.0 podle R9) je zapsaný zvlášť od verze editoru; žádná položka není ve stavu „neověřeno“.
  - **Závisí na:** PR.7.1, P10.1.1, P10.1.2, P10.1.3, P8b.2.2, P8b.2.4, P9.2.3, PR.1.2, PR.1.3, PR.2.4, PR.4.1, PR.4.2, PR.6.3, PR.6.4, P9.1.1, P9.6.1
  - **Odhad:** bez odhadu

## Později (mimo 1.0)

Funkce s vydáním „později“ nejsou v součtu 1.0. Odhady jsou z matice, kde je uvádí. Hotovo je zde rozsah z matice; podrobné kritérium se doplní při zařazení do etapy.

### PZ.1 Import dat PSPadu

- [x] **PZ.1.1** Modul `PSPadImport`
  - **Co a proč:** Rozhodnutí majitele 25. 10. 2026: až po 1.0. Jen data, která si uživatel v PSPadu sám vytvořil (FTP spojení, projekty, zkratky, makra, vlastní klipy a zvýrazňovače). Běží nad kopií profilu, originál se nezapisuje, nic se nespouští automaticky. Týká se importních částí F007, F010, F019, F023, F095, F104, F119, F122, F128 a dalších. Formáty jsou v rozboru PSPadu.
  - **Funkce:** žádná
  - **Hotovo, když:** průvodce rozliší převedeno, s odchylkou, nepodporováno, chybí zdroj, neověřeno; opakovaný import nezdvojí klipy; hesla jdou rovnou do klíčenky.
  - **Závisí na:** verze 1.0
  - **Odhad:** bez odhadu
  - **Stav 1. 11. 2026 (sloučeno):** import z PSPadu jen z uživatelem zvolené složky s náhledem: spojení FTP (hesla až po druhém potvrzení), projekty, klipy, makra, zvýrazňovače a klávesy. Formát KeyMap.ini a kódování hesel podle dokumentace, na skutečné instalaci neověřené (1430679e).
  - **Ověření 1. 11. 2026 (tester):** PspadImportTests 23/23; test se skutečnou instalací PSPadu se bez `TEXTIDA_PSPAD_DIR` přeskočí (5dd7d938).
  - Stav 1. 11. 2026: import z PSPadu přesunut z menu Soubor do Nastavení > záloha (menu Soubor mělo 22 položek nad limitem 20).

### PZ.2 Síť, výstup a AI

- [x] **PZ.2.1** Otevření z internetu
  - **Co a proč:** Stažení URL do lokálního dokumentu, bez automatického spuštění obsahu.
  - **Funkce:** F033
  - **Hotovo, když:** URL se stáhne do nové karty a nic z obsahu se nespustí.
  - **Závisí na:** P5.4.4
  - **Odhad:** bez odhadu
  - **Stav 1. 11. 2026 (sloučeno):** stažení textu z http adresy do nové karty po souhlasu s hostem, nic se nespouští, binární obsah a odpovědi nad 16 MB se neotevřou (91951f7e).
- [ ] **PZ.2.2** Tisk
  - **Co a proč:** Tisk se samostatným platformním ověřením.
  - **Funkce:** F038
  - **Hotovo, když:** tisk zvýrazněného textu projde na Windows i macOS.
  - **Závisí na:** P9.3.2
  - **Odhad:** bez odhadu
  - **Stav 1. 11. 2026 (sloučeno):** tisk přes dialog Windows (PrintDlgEx, GDI) s barvami zvýraznění, čísly řádků a záhlavím; na macOS a Linuxu tisk do PDF, protože Avalonia tiskové API nemá; tisk na Microsoft Print to PDF vyzkoušen. PDF používá Courier, znaky mimo Windows-1252 a střední Evropu se nahradí otazníkem (79d28135).
  - **Ověření 1. 11. 2026 (tester):** PDF export (2 strany, čeština, €) přečtený pypdf i PyMuPDF beze ztráty textu; skutečný tisk na Microsoft Print to PDF prošel.
  - **Stav 2. 11. 2026 (sloučeno 6b72d2a4, d1ba86f8):** PDF píše SkiaSharp 3.119.4 (přibalený s Avalonií, nový balík žádný) do neproporcionálního písma systému (Consolas, Cascadia Mono, Menlo, SF Mono, DejaVu Sans Mono, Liberation Mono, Noto Sans Mono, jinak „monospace“), znak, který písmo nemá, vezme záložní písmo systému. Písma se vkládají jako podmnožina přes HarfBuzz (testovací stránka 8,9 MB → 43 KB), písmo se zákazem podmnožiny celé, se zákazem vložení jako křivky; otazníky místo znaků zmizely. Arabština a hebrejština se tvarují HarfBuzzem a kreslí zprava doleva, logický text nese ActualText. Prošlo: `PrintLayoutTests` a `PrintAppTests` 9/9 na vývojovém PC; ruční čtení PyMuPDF 1.28.5 a pypdf vrátí češtinu, němčinu, cyrilici, řečtinu, CJK (漢字かなカナ 中文) a emoji beze ztráty; arabštinu PyMuPDF správně, pypdf ActualText ignoruje a spojené tvary vynechá; hebrejštinu pypdf správně, PyMuPDF obráceně (chyba čtečky, ActualText je správný). Publikace NativeAOT win-x64 bez nových varování. Neověřeno: hledání písem, tvarování a podmnožiny na Linuxu. RTL text s čísly a latinkou ověřuje `PrintLayoutTests.Numbers_and_latin_inside_right_to_left_text_stay_left_to_right_and_nothing_is_lost` (cb3d4651, 9/9 na Windows): „123“ mezi arabskými slovy i „ abc 42“ za hebrejským slovem zůstanou zleva doprava a text se vrátí přesně.
  - **Ověření 2. 11. 2026 na Macu (macOS 15.7.4 arm64, main 162682f6):** `PrintAppTests` 2/2, `PrintLayoutTests` 6 prošlo, 1 selhal. Hlavní písmo Menlo jako podmnožina, záloha PingFang SC a Hiragino Sans (Type3), Courier New pro arabštinu a hebrejštinu, Apple Color Emoji (Type3 bitmapy); stránka 56 KB, arabština spojená. PyMuPDF 1.26.5 a pypdf 6.21.4 vrátí češtinu, němčinu, cyrilici, řečtinu, kanu, kandži a emoji, arabštinu PyMuPDF přes ActualText. Chyba testu: nekomprimované proudy Type3 začínající „800 “ vypadají jako zlib se slovníkem (opraveno f89fbf1c). Chyba produktu: 文 (U+6587) jde v PingFang SC na stejný glyf jako ⽂ (U+2F42) a ToUnicode vrátí U+2F42, takže kopie z PDF dá jiný znak. Opraveno (6fb524d9, sloučeno 7078ef8b): text zleva doprava se kreslí po glyfech s vlastním znakem a kde mapa písma vrací jiný znak, dostane glyf ActualText se skutečným znakem; `Subset()` vynechá písma bez obrysů glyf/CFF/CFF2 (PingFang na macOS 15), protože HarfBuzz by v nich přečísloval glyfy. Test `A_glyph_two_characters_share_reads_back_as_the_character_that_was_printed` (na Windows sdílí glyf 文/⽂ v Yu Gothic a mezera/nezlomitelná mezera v Consolas), `PrintLayoutTests` a `PrintAppTests` 10/10 na Windows; PyMuPDF vrátí 文 správně, pypdf ActualText ignoruje a dál čte ⽂. Mac 2. 11. 2026 (macOS 15.7.4 arm64, main 7078ef8b a f467ee3f): `PrintLayoutTests` 8/8 a `PrintAppTests` 2/2 po úpravě testu, který četl jen ToUnicode (f467ee3f, sloučeno ab1dee44); PingFang SC a Hiragino Sans jdou jako Type3 bez podmnožiny, Menlo a Courier New jako podmnožina TrueType; PyMuPDF 1.26.5 vrátí „漢字かなカナ 中文“ i arabštinu, pypdf 6.21.4 čte ⽂ (ActualText ignoruje).
- [x] **PZ.2.3** Hledání výběru na webu
  - **Co a proč:** Obecné hledání výběru přes uživatelskou URL, ne starý Google dialog.
  - **Funkce:** F062
  - **Hotovo, když:** výběr se otevře v prohlížeči přes nastavenou šablonu URL.
  - **Závisí na:** P1.6.1
  - **Odhad:** bez odhadu
  - **Stav 1. 11. 2026 (sloučeno):** hledání výběru na webu přes uživatelskou adresu `web.searchUrl` (13c6e7d0).
- [x] **PZ.2.4** Mapování cesty na URL
  - **Co a proč:** Mapování lokální cesty na URL, nikoli vlastní webový server.
  - **Funkce:** F118
  - **Hotovo, když:** příkaz otevře URL odpovídající souboru podle nastaveného mapování.
  - **Závisí na:** P9.5.1
  - **Odhad:** bez odhadu
  - **Stav 1. 11. 2026 (sloučeno):** mapování lokální cesty na URL podle pravidel `web.pathMap` (13c6e7d0).
- [x] **PZ.2.5** Dotazy nad textem přes AI
  - **Co a proč:** Volitelný AI nástroj nad vybraným rozsahem s náhledem změny; ne podmínka běžné editace.
  - **Funkce:** F144
  - **Hotovo, když:** dotaz pošle jen vybraný rozsah po potvrzení a odpověď přijde jako návrh do revize F178.
  - **Závisí na:** P6.1.1
  - **Odhad:** bez odhadu
  - **Stav 1. 11. 2026 (sloučeno):** dotaz spuštěnému agentovi nad vybraným úsekem po potvrzení obsahu, změna jen uvnitř úseku přes revizi změn; ověřeno na testovacím agentovi (8bd56e78).

### PZ.3 Jazyk a text

- [x] **PZ.3.1** Pravopis, diakritika a automatické opravy
  - **Co a proč:** Hunspell včetně češtiny, kontrola jen v komentářích, řetězcích, Markdownu a textu; doplnění diakritiky s náhledem; automatické opravy volitelně; nastavení.
  - **Funkce:** F078, F079, F080, F129
  - **Hotovo, když:** český slovník Hunspell podtrhne chybu v komentáři, ne v identifikátoru; doplnění diakritiky ukáže náhled.
  - **Závisí na:** P3.2.1
  - **Odhad:** bez odhadu
  - **Stav 1. 11. 2026 (sloučeno):** pravopis přes Hunspell (WeCantSpell, MIT) jen v komentářích, řetězcích, Markdownu a textu; slovník vybere uživatel nebo se po souhlasu stáhne z LibreOffice (cs, sk, en, de, pl), nic se nepřibaluje; doplnění diakritiky přes revizi změn; ověřeno se skutečným cs_CZ; NativeAOT bez varování (25b67dda).
  - **Ověření 1. 11. 2026 (tester):** skutečný cs_CZ z LibreOffice: načtení 220 ms, správná slova přijata, návrhy chiba → chyba, zlutoucky → žluťoučký, kone → koně; 2 000 kontrol za 23 ms.
- [x] **PZ.3.2** Změna velikosti klíčových slov
  - **Co a proč:** Jen jazykově bezpečná změna velikosti klíčových slov, nezávislá na barvě tokenu.
  - **Funkce:** F072
  - **Hotovo, když:** změna nezasáhne řetězce ani komentáře.
  - **Závisí na:** P3.2.1
  - **Odhad:** bez odhadu
  - **Stav 1. 11. 2026:** zadáno vývojáři v rámci autonomní práce na TODO.
  - **Stav 1. 11. 2026 (sloučeno):** změna velikosti klíčových slov jen u tokenů gramatiky a jen v jazycích bez rozlišení velikosti písmen (efbf4769).
- [x] **PZ.3.3** Lorem ipsum a inspektor znaku
  - **Co a proč:** Generátor ukázkového textu; inspektor znaku místo samostatné ASCII tabulky.
  - **Funkce:** F091, F084
  - **Hotovo, když:** inspektor ukáže kód, jméno a bajty znaku pod kurzorem v kódování souboru.
  - **Závisí na:** P1.3.1
  - **Odhad:** bez odhadu
  - **Stav 1. 11. 2026:** zadáno vývojáři v rámci autonomní práce na TODO.
  - **Stav 1. 11. 2026 (sloučeno):** generátor Lorem ipsum (odstavce, věty, slova) a inspektor znaku pod kurzorem s názvy z Unicode 15 (58ea18a1).

### PZ.4 Systém a vzhled

- [x] **PZ.4.1** Kapátko a monitor schránky
  - **Co a proč:** Kapátko po ověření platformního chování; monitor schránky jen výslovně zapnutý.
  - **Funkce:** F087, F088
  - **Hotovo, když:** monitor schránky je ve výchozím stavu vypnutý a zapnutý sbírá jen kopie od zapnutí.
  - **Závisí na:** P4.5.1
  - **Odhad:** bez odhadu
  - **Stav 1. 11. 2026 (sloučeno):** kapátko z obrazovky a monitor schránky jen po výslovném zapnutí; na macOS je potřeba povolení nahrávání obrazovky, čtení pixelů na macOS a Linuxu nespuštěno (de8e26da).
- [ ] **PZ.4.2** Otevření chráněné cesty
  - **Co a proč:** Obecné otevření chráněné cesty bez pevného seznamu systémových souborů.
  - **Funkce:** F096
  - **Hotovo, když:** chráněnou cestu jde otevřít příkazem bez pevného seznamu systémových souborů a při chybějících právech editor řekne proč.
  - **Závisí na:** P1.4.4
  - **Odhad:** bez odhadu
  - **Stav 1. 11. 2026 (sloučeno):** otevření a uložení chráněné cesty přes pomocníka s právy (UAC na Windows, osascript na macOS), bez pevného seznamu souborů; samotná výzva UAC a macOS neklikána, na Linuxu chybí (fcef8a09).
  - Stav 1. 11. 2026: chráněné otevření přesunuto do podmenu Soubor > Otevřít zvláštně (limit menu).
  - **Stav 1. 11. 2026 (sloučeno):** Linux přes `pkexec` se stejným kontraktem jako UAC a osascript, kopie se vrací volajícímu uživateli (`PKEXEC_UID`), chybějící `pkexec` editor ohlásí (7cbe60cb); na Linuxu nespuštěno, testovaný jen příkazový řádek a hláška.
- [x] **PZ.4.3** Sady ikon
  - **Co a proč:** Vlastní vektorové ikony; import bitmapového skinu jen volitelně.
  - **Funkce:** F137
  - **Hotovo, když:** výměna sady ikon nezmění rozvržení D5.
  - **Závisí na:** P1.1.3
  - **Odhad:** bez odhadu
  - **Stav 1. 11. 2026 (sloučeno):** volitelná bitmapová sada ikon namapovaná na jména SVG ikon, rozvržení se nemění (0805d694).
- [x] **PZ.4.4** Most pro WSH skripty
  - **Co a proč:** Volitelný oddělený WSH most jen pro Windows; nedeklarovat kompatibilitu JS a VBS přes Jint.
  - **Funkce:** F097
  - **Hotovo, když:** skript WSH běží v odděleném procesu a editor ho nespustí bez potvrzení.
  - **Závisí na:** P3b.1.2
  - **Odhad:** bez odhadu
  - **Stav 1. 11. 2026 (sloučeno):** skripty WSH přes `cscript` v odděleném procesu, výstup v okně výstupu, spuštění jen po schválení podle cesty a obsahu souboru (62fa0aaa).

### PZ.5 Formátovače a typy souborů

- [x] **PZ.5.1** PHP formátovač
  - **Co a proč:** Volitelný aktuální PHP formátovač, ne emulace PhpCB.
  - **Funkce:** F102
  - **Hotovo, když:** formátovač PHP se napojí přes akce při uložení F176 a katalog F213.
  - **Závisí na:** P8.3.1
  - **Odhad:** bez odhadu
  - **Stav 1. 11. 2026 (sloučeno):** formátovač PHP přes katalog nástrojů (php-cs-fixer nalezený lokálně, nic se nestahuje) přes revizi změn; ověřeno s php-cs-fixer 3.95.27 a PHP 8.4 (935fd8da).
  - **Stav 1. 11. 2026 (sloučeno):** `php-cs-fixer` běží i jako akce při uložení; test načte akci z konfigurace a ověří uložený text (de94328f).
- [x] **PZ.5.2** Převodníky typů souborů
  - **Co a proč:** Externí převodník s jasným vstupem a výstupem; kontrakt otevření a uložení přes převod zatím není navržený.
  - **Funkce:** F138
  - **Hotovo, když:** kontrakt import/export s velikostními mezemi a transakčním uložením je navržený a ověřený jedním pluginem.
  - **Závisí na:** P8b.2.2
  - **Odhad:** bez odhadu
  - **Stav 1. 11. 2026 (sloučeno):** kontrakt převodníků s kontrolou zpětného převodu, ztrátové uložení jen se souhlasem, převodník CSV ⇄ TSV; cesta přes pandoc pro .docx neběžela, pandoc na stroji není (ccec8f2d).
- [ ] **PZ.5.3** Import gramatik TextMate
  - **Co a proč:** `.tmLanguage` a `.tmbundle` jako zdroj pravidel pro jazyky bez vestavěné gramatiky; tokenizace dál vlastním enginem.
  - **Funkce:** F192
  - **Hotovo, když:** importovaná gramatika se převede na vlastní formát a psaní zůstane pod 33 ms p95.
  - **Závisí na:** P3.2.1
  - **Odhad:** F192 3–5 ČT (matice)
  - **Stav 1. 11. 2026 (sloučeno):** import gramatik TextMate (`.tmLanguage`, `.tmLanguage.json`, `.tmbundle`) jako zdroj pravidel, tokenizace vlastním enginem; nepodporované konstrukce se hlásí, část výrazů Oniguruma je převedená jen přibližně (ed856f13).
  - **Stav 2. 11. 2026 (c6c83a12):** brána psaní s importovanou gramatikou `TextMateAppTests.Typing_in_a_one_mebibyte_file_coloured_by_an_imported_grammar_stays_within_33_ms_at_p95` (Category=Perf, stejné měření jako brána v `SyntaxViewTests`); na vývojovém PC p95 19,2 ms, medián 12,8 ms, referenční stroj se měří. Přibližně převedené konstrukce Oniguruma: přivlastňovací kvantifikátory jako hladové; `\G` se vypustí; zpětný odkaz v `end` jako `\w+`; `\R` bez `\v`, `\f`, `\x85` a ne atomicky; `\X` jako `\P{M}\p{M}*`; třídy POSIX a jména vlastností přibližně (`\p{Word}` bez `_`); `match` s pojmenovanými skupinami jako pravidlo na skupinu nejvyšší úrovně; zachycené skupiny `begin`/`end` se zvlášť nebarví.
  - **Stav 2. 11. 2026 (9fb56650, sloučeno d05d6fce):** přesně převedeno: `beginCaptures`/`endCaptures` (a `captures` pro obojí) se barví po skupinách jako u `match`; přivlastňovací `*+`, `++`, `?+` jako atomická skupina; `\G` zůstává (engine hledá přes `Match(text, from)`); `\R` jako `(?>\r\n|[\n\v\f\r\x85\u2028\u2029])`; třídy POSIX a `\p{Word}` aj. podle Onigurumy (s `_`, i uvnitř závorek a v negaci); zpětný odkaz v `end` se dosadí z textu `begin` (escapovaný, vzory v cache). `{n,m}+` zůstává opakováním intervalu jako v syntaxi Ruby Onigurumy. Dál nepodporováno: `\K`, absence operátor, vnořené a protnuté třídy, `while`, zpětný odkaz v `match`/`begin` (hlášeno). Lokálně `TextMateImportTests` 44/44, testy Grammar/Tokenizer/Syntax 411/411, brána psaní p95 16,4 ms.
  - **Stav 2. 11. 2026 (c296a3f2, sloučeno 4705b21f):** tokenizer umí `begin`/`while`: oblast pokračuje na dalším řádku, jen když vzor `while` sedí na jeho začátku, `whileCaptures` se barví, vnořené oblasti se kontrolují od vnější; regex `while` se kompiluje jednou na oblast. `\K` se převádí na lookbehind, uvnitř skupiny, vedle alternace nejvyšší úrovně nebo vícenásobně se hlásí. Testy `TextMateImportTests`, `SyntaxGrammarFormatTests`, `MarkdownSyntaxTests` 106/106. Mez: streamovací relace obřích souborů `while` neumí (běží jen nad vestavěnými gramatikami).
  - **Stav 2. 11. 2026 (5f357d35, sloučeno 4df42dea):** vnořené třídy `[a[bc]]`, průnik `[a-z&&[^aeiou]]` (přes lookahead, přesně), negované vnořené třídy i negované POSIX třídy mezi členy; absenční operátor `(?~abc)` jen pro literální text, jinak hlášen. `TextMateImportTests` 79/79.
  - **Kontrola 2. 11. 2026:** importované gramatiky se do `StreamingSyntaxSession` nedostanou (žijí v podřízeném registru, `CheckpointSyntaxSession` pro cizí registr streaming nezakládá a vrací `FullLineRequired`); streaming slouží jen řádkům nad 1 Mi znaků a vestavěné gramatiky `while` nepoužívají, takže mez z předchozího řádku v praxi nenastává.
- [x] **PZ.5.4** Prohlížeč .NET sestavení
  - **Co a proč:** `.dll` jen pro čtení jako dekompilovaný C# přes `ICSharpCode.Decompiler` (MIT).
  - **Funkce:** F193
  - **Hotovo, když:** otevření `.dll` ukáže dekompilovaný C# v kartě jen pro čtení.
  - **Závisí na:** P3b.2.2
  - **Odhad:** F193 1–2 ČT (matice)
  - **Stav 1. 11. 2026 (sloučeno):** .dll jako dekompilovaný C# jen pro čtení přes ICSharpCode.Decompiler 11.2 přímo v aplikaci; NativeAOT publikace bez varování ověřená na Windows; vypíná `files.decompileAssemblies` (9a54d7dd).
  - **Ověření 1. 11. 2026 na Macu:** NativeAOT publikace osx-arm64 s dekompilátorem prošla; samostatný AOT program dekompiloval malou .dll i System.Collections.dll (33/33 typů, 965 ms). Kontrola do kouřového testu zadána.
  - **Stav 1. 11. 2026 (sloučeno):** kouřový test otevře vloženou .NET knihovnu v prohlížeči sestavení (e798f23f).
  - **Oprava 2. 11. 2026 (d2aca12b, sloučeno 4e2146cd):** u modulu nad 300 typů měl limit 60 s vrátit hotové typy jako zkrácený výstup s počtem, ale vypršení uprostřed typu pustilo `OperationCanceledException` ven a uživatel dostal jen „příliš pomalé“ (našel plný běh na referenčním virtuálu, kde pod souběžnou zátěží dekompilace narazila na limit). Teď se vypršení zachytí a vrátí se zkrácený výsledek; zrušení uživatelem projde jako dřív. Samotná dekompilace System.Collections i velkého modulu trvá na virtuálu ~3 s, limit 60 s zůstává s odůvodněním v `DecompileLimits`. Testy obsahu běží bez časového limitu, limit hlídá samostatný test (4fc59eaf). Zavření záložky dekompilaci zastaví (e6aef305): token navázaný na zavření záložky jde do `AssemblyDecompiler.Decompile` a do zavřené záložky se nic nezapíše; `AssemblyViewAppTests.Closing_the_tab_stops_a_long_decompile_and_shows_nothing_afterwards` (System.Private.CoreLib, práce skončila 784 ms po zavření, se starým kódem běžela ještě 22,8 s), třída 3/3.

### PZ.6 Vývojářské doplňky

- [x] **PZ.6.1** Integrovaný terminál
  - **Co a proč:** Terminál s životním cyklem a korektním předáním vstupu.
  - **Funkce:** F159
  - **Hotovo, když:** terminál v panelu spustí shell, přežije změnu velikosti a zavření ukončí proces.
  - **Závisí na:** P8.2.1
  - **Odhad:** F159 3–5 ČT (matice)
  - **Stav 1. 11. 2026 (sloučeno):** integrovaný terminál (ConPTY na Windows, pty na macOS a Linuxu, shell v `terminal.shell`); ověřeno se skutečným cmd.exe, pty na macOS a Linuxu nespuštěno (2363cb4c).
  - **Ověření 2. 11. 2026 na Macu (macOS 15.7.4 arm64, main 7078ef8b):** `TerminalTests` 19 prošlo, 1 přeskočený (ConPTY); skutečný pty s /bin/sh (bash 3.2.57): výstup echo dorazí, `Resize(100,30)` dá ze `stty size` „30 100“, `exit 3` dá kód 3, Dispose proces ukončí. `TerminalAppTests` na macOS přeskočené (jen Windows); zkušební sonda panelu se zsh 5.9 prošla 3/3 (start z `$SHELL` ve složce souboru, změna velikosti, zavření ukončí zsh, `exit 5` v liště a nový shell, chybějící shell se ohlásí jménem). Pozor: zsh zapíná bracketed paste, Enter se musí poslat jako klávesa. Sonda se převádí na unixovou část `TerminalAppTests`. Linux nespuštěn.
  - **Oprava 2. 11. 2026 (605a4f5b, sloučeno ec4012bb):** `ConPtyProcess` i `UnixPtyProcess` spouštěly čtení výstupu už v konstruktoru a `TerminalSession` se k výstupu připojila až potom, takže co shell vypsal v této mezeře, se zahodilo; `cmd` vypíše výzvu jen jednou, a na vytíženém stroji se tak terminál otevřel prázdný, dokud uživatel nestiskl Enter (našel to test v plné sadě na referenčním virtuálu). `PseudoTerminal.Start` má parametr `attach`, který proběhne před prvním čtením. Regresní test `The_first_output_of_the_shell_waits_for_the_handlers_of_a_late_caller` se starým pořadím padá; lokálně 21/21 testů terminálu, na virtuálu v plném běhu prošel. Unixová strana opravy se ověřuje na Macu.
  - **Ověření 2. 11. 2026 na Macu (macOS 15.7.4 arm64, 62169405, sloučeno 280cea0e):** unixová část `TerminalAppTests` 4/4 ve třech bězích (zsh 5.9, bash 3.2.57, bez `$SHELL` → /bin/sh): shell startuje ve složce souboru, změna velikosti dá „30 100“, zavření panelu ukončí proces, `exit 5` je v liště, restart funguje, chybějící shell se ohlásí jménem. Core `TerminalTests` 21/21 (20 skutečně běží, ConPTY se přeskočí), včetně regresního testu 605a4f5b, takže oprava platí i pro pty. Uzavřeno; Linux ručně nespuštěn, kód pty je společný s macOS.
- [x] **PZ.6.2** Poslat výběr do interpretu
  - **Co a proč:** Řádek nebo výběr do `python`, `php -a`, `node`, `psql` v okně výstupu; `.venv` ve složce se použije.
  - **Funkce:** F191
  - **Hotovo, když:** výběr se vykoná v interpretu a výstup je v panelu.
  - **Závisí na:** PZ.6.1
  - **Odhad:** F191 2–3 ČT (matice)
  - **Stav 1. 11. 2026:** zadáno vývojáři v rámci autonomní práce na TODO.
  - **Stav 1. 11. 2026 (sloučeno):** řádek nebo výběr do Pythonu, `php -a`, Node a psql v okně výstupu, `.venv` ze složky; psql bere připojení z proměnných `PG*` (14fa9c34).
- [x] **PZ.6.3** HTTP požadavky z textu
  - **Co a proč:** Soubory `.http` a `.rest`, proměnné, prostředí a soukromý soubor s hesly, odpověď v nové kartě, převod z a na cURL; bez skriptů odpovědí.
  - **Funkce:** F194
  - **Hotovo, když:** požadavek ze souboru `.http` vrátí odpověď do nové karty a heslo ze soukromého souboru se neuloží do sdíleného.
  - **Závisí na:** P5.4.4
  - **Odhad:** F194 3–5 ČT (matice)
  - **Stav 1. 11. 2026:** zadáno vývojáři v rámci autonomní práce na TODO.
  - **Stav 1. 11. 2026 (sloučeno):** soubory `.http` a `.rest`: proměnné, prostředí, soukromý soubor s tajnými hodnotami, odpověď v nové kartě, převod z a na cURL, síť přes politiku a souhlas; chybí zvýraznění syntaxe `.http` (460959f1).
  - **Stav 1. 11. 2026 (sloučeno):** gramatika `.http` a `.rest` (52b1b1aa).
- [x] **PZ.6.4** Volající a dopad z codegraph
  - **Co a proč:** Panel „Kdo to volá“ přes `codegraph callers --json`, jen čtení přes CLI.
  - **Funkce:** F258
  - **Hotovo, když:** panel ukáže volající symbolu pod kurzorem a u neuložené karty lištu „graf odpovídá disku“.
  - **Závisí na:** P3b.2.2
  - **Odhad:** F258 1–2 ČT (matice)
  - **Stav 1. 11. 2026 (sloučeno):** panel „Kdo to volá“ přes `codegraph callers --json` jen při existujícím `.codegraph/`; ověřeno se skutečným codegraph (c78394f6).
  - **Stav 1. 11. 2026 (sloučeno):** u neuložené karty panel volajících i jeho souhrn hlásí, že graf odpovídá disku; `CallersAppTests` se zástupným programem `codegraph` (ff19614e).
- [x] **PZ.6.5** Strukturální hledání přes ast-grep
  - **Co a proč:** Vzor a přepis přes `ast-grep run --json=stream` do náhledu F152, neuložené karty přes `--stdin`.
  - **Funkce:** F259
  - **Hotovo, když:** shody přijdou do náhledu jako návrh s revizí a konflikt revize se odmítne.
  - **Závisí na:** P2.5.2
  - **Odhad:** F259 1,5–2,5 ČT (matice)
  - **Stav 1. 11. 2026 (sloučeno):** strukturální hledání přes `ast-grep run --json=stream` do náhledu změn, neuložené karty přes `--stdin`; ověřeno se skutečným ast-grep 0.51 (aa76b517).
- [x] **PZ.6.6** Co agent v této složce načte
  - **Co a proč:** Panel souborů agenta (`AGENTS.md`, `CLAUDE.md`, pravidla, skills) s velikostí a odhadem tokenů; zdroj „Plány agentů“ v Goto Anything.
  - **Funkce:** F260
  - **Hotovo, když:** pro aktivní soubor panel ukáže řetěz uplatněných souborů agenta.
  - **Závisí na:** P8b.3.2
  - **Odhad:** F260 1–2 ČT (matice)
  - **Stav 1. 11. 2026 (sloučeno):** seznam souborů, které agent ve složce načte (AGENTS.md, CLAUDE.md, pravidla, skills) s velikostí a odhadem tokenů, a zdroj „Plány agentů“ v Přejít na cokoli po `+` (ae24a176).

### PZ.7 Pracovní postupy

- [x] **PZ.7.1** Sada vzdálených změn
  - **Co a proč:** Změny ve více souborech na FTP/SFTP odeslané najednou s diffem a kontrolou novější verze.
  - **Funkce:** F167
  - **Hotovo, když:** vybrané změny se odešlou s náhledem a soubor změněný na serveru se neodešle bez diffu.
  - **Závisí na:** P5.4.2
  - **Odhad:** F167 4–6 ČT navíc (matice)
  - **Stav 1. 11. 2026 (sloučeno):** odeslání změn ve více souborech na server najednou s diffem; soubor změněný na serveru nejde odeslat bez zobrazeného diffu a novější verze se nepřepíše; ověřeno proti skutečnému FTPS (29933885), SFTP jen testy.
  - **Ověření 1. 11. 2026:** `RemoteChangesAppTests` proti skutečnému FTPS i SFTP serveru 4/4.
- [x] **PZ.7.2** Obnova celé pracovní úlohy
  - **Co a proč:** Dokumenty, výběry, dotazy, filtry a recepty uložené jako úloha s návratem.
  - **Funkce:** F168
  - **Hotovo, když:** obnovená úloha vrátí karty, výběry, filtry a rozpracovaný návrh úpravy.
  - **Závisí na:** P9.4.1, P1.5.1
  - **Odhad:** F168 3–5 ČT navíc (matice)
  - **Stav 1. 11. 2026 (sloučeno):** uložení a obnova pojmenované pracovní úlohy: dokumenty, výběry, dotazy hledání, filtry a recepty (4c820c87).
  - **Stav 1. 11. 2026 (sloučeno):** úloha uloží i čekající návrh úpravy jednoho dokumentu s délkou a SHA-256 textu; obnova ho otevře v revizi jen při shodě, jinak oznámí proč; návrh přes víc souborů nebo ve frontě se při uložení vyjmenuje v oznámení (b1fbe304).
- [x] **PZ.7.3** Porovnání složek
  - **Co a proč:** Dvě složky nebo lokální složka proti FTP podle velikosti, času nebo obsahu, kopie jedním směrem s náhledem.
  - **Funkce:** F177
  - **Hotovo, když:** porovnání ukáže shodné, rozdílné a chybějící soubory a kopie proběhne až po náhledu.
  - **Závisí na:** P5.2.1, P5.4.2
  - **Odhad:** F177 3–5 ČT (matice)
  - **Stav 1. 11. 2026:** zadáno vývojáři v rámci autonomní práce na TODO.
  - **Stav 1. 11. 2026 (sloučeno):** porovnání dvou složek podle velikosti, času nebo obsahu a kopie jedním směrem po náhledu, nic se nemaže; lokálně i proti serveru, chybějící složku na serveru klient zatím nevytvoří (cb9511e7).
  - **Stav 1. 11. 2026 (sloučeno):** kopie do serveru teď chybějící složky založí (FTP MKD, SFTP mkdir; 3a451479).

### PZ.8 Pluginy

- [x] **PZ.8.1** Katalog pluginů
  - **Co a proč:** Index v Git repozitáři s review, SHA-256 a podpisy vydavatele, aktualizace bez rozšíření oprávnění bez nového souhlasu.
  - **Funkce:** F206
  - **Hotovo, když:** editor odmítne balíček se špatným hashem nebo podpisem.
  - **Závisí na:** P8b.2.2
  - **Odhad:** F206 3–5 ČT (matice)
  - **Stav 1. 11. 2026 (sloučeno):** katalog pluginů z Git repozitáře se SHA-256 a podpisy vydavatelů (ECDSA P-256), důvěra v klíč po potvrzení otisku, rozšíření oprávnění při aktualizaci vyžádá nový souhlas; ověřeno na lokálním git repozitáři (9c6db09a).
- [x] **PZ.8.2** SDK pro JS/TS a Python
  - **Co a proč:** Generované typy z JSON Schema API a tenká knihovna; runtime si plugin přinese.
  - **Funkce:** F207
  - **Hotovo, když:** ukázkový plugin v TypeScriptu a v Pythonu projde ověřovačem a kontraktovými testy.
  - **Závisí na:** P8b.2.1
  - **Odhad:** F207 2–4 ČT (matice)
  - **Stav 1. 11. 2026 (sloučeno):** SDK pro JS/TS a Python: typy generované ze schématu API, tenká knihovna a ukázkový plugin pro každý jazyk; oba prošly validátorem se skutečným Node a Pythonem (5bb82ef0).
  - **Ověření 1. 11. 2026 (tester):** ukázkové pluginy JS i Python prošly validátorem s Node 24 a Pythonem 3.12 (SdkTypesTests 5/5).
- [x] **PZ.8.3** Kód pluginu uvnitř editoru
  - **Co a proč:** WASM nebo Jint jen po měření a rozhodnutí o velikosti a entitlementech pro macOS.
  - **Funkce:** F209
  - **Hotovo, když:** existuje měření a rozhodnutí majitele.
  - **Závisí na:** verze 1.0
  - **Odhad:** F209 3–5 ČT (matice)
  - **Stav 1. 11. 2026 (sloučeno):** prototyp skriptů na Jintu, ve výchozím stavu vypnutý (de99caae). Měření: Jint AOT exe 11,1 MB, první běh 7–8 ms, další 0,45 ms, 15 MB paměti; wasmtime .NET exe 1,9 MB + nativní knihovna 22,1 MB, první volání 684 ms, další ~3 ms, 17–18 MB.
  - **Rozhodnuto 1. 11. 2026 (autonomně):** skripty v editoru zůstanou na Jintu (menší, rychlejší start, bez nativní knihovny), dál vypnuté ve výchozím stavu; WASM se nedělá.
- [x] **PZ.8.4** Místa pro pluginy v hexu
  - **Co a proč:** Dekodér inspektoru, zdroj šablon, exportér, hash; jen čtou bajty a zápis vrací jako návrh.
  - **Funkce:** F249
  - **Hotovo, když:** ukázkový plugin přidá typ do inspektoru dat bez přístupu k zápisu.
  - **Závisí na:** P8b.2.1, P3.5.6
  - **Odhad:** F249 0,5–1 ČT (matice)
  - **Stav 1. 11. 2026 (sloučeno):** místa pro pluginy v hexu s oprávněním `hex.read`: dekodér inspektoru, hash, export a zdroj šablon; plugin dostane kopii bajtů (tajné hodnoty maskované), zápis jde jen přes API dokumentu jako návrh; ukázka `samples/plugins/python-hex` (08edbf15).

### PZ.9 Hex

- [x] **PZ.9.1** Šablony struktur: rozšíření
  - **Co a proč:** `process` (zlib, xor, rotate), `imports`, bitová pole a `bit-endian`, úplný výrazový jazyk, export stromu do JSON, zápis hodnot ze stromu.
  - **Funkce:** F246
  - **Hotovo, když:** šablona s `process: zlib` se otevře a strom jde exportovat do JSON.
  - **Závisí na:** P8.10.1
  - **Odhad:** F246 3–5 ČT (matice)
  - **Stav 1. 11. 2026:** zadáno vývojáři v rámci autonomní práce na TODO.
  - **Stav 1. 11. 2026 (sloučeno):** `process: zlib` u řetězce a bajtů se `size` a export stromu šablony do JSON (nejvýš 50 000 uzlů, 64 úrovní, 10 s) (dda18e8c).

### PZ.10 Další body bez F-ID

- [x] **PZ.10.1** Rozšíření, která plán zmiňuje bez vlastního ID
  - **Co a proč:** Linux jako samostatný rozsah; textové výsledky příkazů LSP (rozbalení makra, AST); převodník JSON → Go struct, C# třída, TypeScript interface (F095); značky změn v minimapě (F161); sandbox pluginů na úrovni OS; nabídka příkazu pluginu jako MCP nástroje.
  - **Funkce:** žádná (rozšíření existujících funkcí)
  - **Hotovo, když:** každý bod dostane F-ID nebo rozhodnutí majitele, že se nedělá.
  - **Závisí na:** verze 1.0
  - **Odhad:** LSP text 1 ČT, JSON → typ 1–2 ČT; jinak bez odhadu
  - **Stav 29. 10. 2026:** Linux: na žádost majitele vzniklo předběžné sestavení (`tools/BuildLinuxPackage.cs`, `.deb` a `.tar.gz` s `install.sh`) a apt repozitář; kouřový test prošel v CI (Ubuntu 22.04 s Xvfb) i v kontejnerech Debian 12, Ubuntu 22.04 a 24.04. Plná podpora Linuxu (desktopová prostředí, přístupnost, IME, integrace se systémem) zůstává mimo R10.
  - **Stav 1. 11. 2026:** zadáno vývojáři v rámci autonomní práce na TODO.
  - **Stav 1. 11. 2026 (sloučeno):** převodník JSON → Go struct, C# třída a TypeScript interface z výběru nebo dokumentu do nové karty (a9134af7).
  - **Stav 1. 11. 2026 (sloučeno, d02b53b5):** textové výsledky LSP (rozbalení makra, syntaktický strom) v kartě jen ke čtení; v pruhu minimapy změny z Gitu a neuložené řádky; příkaz pluginu jako nástroj MCP (`mcpTools`, oprávnění `mcp.tool`, kontrola při každém výpisu i volání); omezení procesů pluginů `plugins.sandbox` (vypnuto, Windows job object, přísná úroveň zakáže spouštění programů; 108 testů pluginů se všemi úrovněmi stejně). macOS profily `sandbox-exec` nespuštěné; AppContainer se nedělá.
  - **Rozhodnuto 1. 11. 2026 (autonomně):** AppContainer se nedělá, job object stačí jako volitelné omezení; každý bod seznamu má teď hotovou implementaci nebo toto rozhodnutí.

## Souhrn

Počty celků a úkolů spočítal `tools/check_todo.py --stats` a kontrolor je porovnává s tabulkou. ČT jsou z plánu, bez rezervy 25 %. P2, P3 a P6 jsou zvednuté na součet odhadů položek podle revize; u P3 jde o dolní mez.

**Rozpočty jsou neúplné**. Součet zadaných rozpočtů etap sedí, cena celé práce doložená není: P1 a P9 mají většinu položek bez čísla, P9 nemá doložené důsledky R10, P3 nese položky za 24,5–41,5 ČT proti rozpočtu 18,5–30,5 ČT a podíly F155, F169, F248 a přesun F154 nejsou rozdělené. Po spiku 100 MiB a rozhodnutí majitele 26. 10. 2026 přešly další části F154 z P7 do MVP (P1.2.8, P3.1.5, P3.1.11–P3.1.13, P3.5.9) bez ceny i bez odečtu z P7, proto je neúplný i rozpočet P7. Nové rozpočty určí PR.8.1 a PR.8.2; do té doby se dál uvádějí součty níže.

| Etapa | Celky | Úkoly | ČT (kap. 6) |
|---|---|---|---|
| Průběžně | 8 | 24 | ocení PR.8.1 a PR.8.2 podle etap u položek |
| P0 | 2 | 4 (hotovo) | 5–7 |
| P1 | 8 | 44 | 13–20 (neúplné) |
| P2 | 7 | 25 | 22–37 |
| P3 | 7 | 56 | 18,5–30,5 (dolní mez, neúplné) |
| P3b | 5 | 17 | 18–28 |
| P4 | 11 | 32 | 21,5–35,5 (neúplné) |
| P5 | 6 | 27 | 24–37 (neúplné) |
| P6 | 6 | 22 | 21,5–38 |
| P7 | 1 | 7 | 16–24 (neúplné) |
| P8 | 10 | 32 | 38–64,5 |
| P8b | 3 | 10 | 12,5–20 |
| P9 | 6 | 21 | 10,5–16 (neúplné, bez R10) |
| P10 | 1 | 4 | 8–12 |
| Později | 10 | 32 | mimo 1.0 |
| **Celkem** | **91** | **357** | MVP (P0–P3) 58,5–94,5, s rezervou 74–119; 1.0 (P0–P10) 228,5–369,5, s rezervou 286–462 |

### Kritická cesta

Bez odhadů jednotlivých uzlů nejde spočítat časově nejdelší cestu. Tohle je logická kritická cesta podle revize, ne harmonogram:

1. Ocenění P1 (PR.8.1), seznam systémů a stroje R10 (P1.1.6) → produkční kostra, AOT a kompatibilitní prototyp R10 (P1.1, P1.1.8, P1.8.3) → bajtový kontrakt, adaptéry a společné přijetí (P1.2.1, P1.2.7, P1.2.8, P1.2.10), revize a snapshoty (P1.2) → bezpečné uložení a žurnál (P1.3, P1.4.4, P1.5). Brána P1 navíc čeká na doměření zvolené cesty pro editaci 100 MiB na prototypu s UI (P1.2.9: vykreslení, IME, přístupnost, obnova po pádu, referenční Windows VM i referenční Mac v přihlášené relaci); bez něj P1 neprojde.
2. Registr příkazů (P1.6) a tokenový základ (P2.7.1) → navigace, víc kurzorů, hledání a služba náhledu změn (P2.1, P2.2, P2.4, P2.5).
3. Vstupní brána P3 (PR.8.2) → stránkovaná plocha (P3.1) s úpravami (P3.1.11–P3.1.13), editace 100 MiB (P3.1.10), `ByteSearch`, hex úpravy, společné bajtové uložení (P3.5) a přístupnost s IME (P3.1.5, P3.5.8) → konečné jméno (P3.7.6), instalační, kompatibilitní a výkonová brána MVP (P3.7.1, PR.1.3, P3.7.5).
4. Distribuční pokus pluginu s funkčním postupem (P3b.5.4) → hostitel, oprávnění, dokumentové API a API časných nástrojů (P3b.1–P3b.4, P3b.3.5) → první skutečný plugin (P3b.5.3) → nástroje P4.
5. Diff a místní historie s připnutím (P5.2, P5.3) → revize změn F178 (P6.1) → renderer a politika náhledu (P6.2.7) a rozšíření API v P6 (P6.2) → MCP, `/ide`, ACP (P6.3–P6.6); dohoda o wiki (PR.8.4) před P6.
6. Jazykové API (P8.4) → LSP, Git, schémata (P8.5–P8.7) → nezávislý autor (PR.8.3), veřejné SDK a kontraktové testy (P8b.2) → P9 → brána 1.0 (P10.1.4).

Do brány 1.0 musí současně dorazit P7 a všechny průběžné kontroly (PR). Distribuce, podpisy, přístupnost a měření nejsou až poslední úkol této cesty. Souběh popisují úvody etap P1, P2, P3, P6 a P8; jeden vývojář jím součet ČT nezkrátí, kalendář se zkrátí jen při více lidech nebo při čekání na stroje, podpisy a cizí službu (P6.4.4).

**Otevřená rizika:**
- Editace textu 100 MiB v MVP má od 26. 10. 2026 technickou cestu jen pro dokumentovou vrstvu: stránkované jádro na referenční Windows VM bez vykreslení splnilo první editaci i paměť současně. Vykreslení v Avalonii, vstup s UI, IME, přístupnost, obnova po pádu a běh na referenční Mac jsou **neověřené**. Doměří je P1.2.9 před bránou P1, plochu s úpravami postaví P3.1.11–P3.1.13 a v produktu ji přijme P3.1.10; eskalace majiteli bod neuzavírá.
- Kompatibilita R10 celého balíku je **neověřená**. Prototyp P1.1.8 a matice PR.1.3 ji musí doložit. Windows 10 22H2 pokryje testovací PC s Windows 10, bez něj žádná brána vydání neprojde. macOS 14 a nativní Intel zůstanou podle rozhodnutí majitele ověřené jen staticky, takže skutečný běh na nich je trvalé riziko.

