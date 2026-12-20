## [start] Začíname
commands: nks.help.contents
Tento pomocník je priamo v programe a nepotrebuje internet. Otvoríte ho klávesom F1 alebo z ponuky Pomocník. F1 funguje v každom okne, dialógu a paneli: stlačte ho pri vybranom príkaze v palete príkazov, vo vnútri panela (hľadanie, súbory, dokumenty, výstup, náhľad, agent, hex panely), v lište nad dokumentom, v dialógu alebo v inom okne programu a otvorí sa rovno téma, ktorá sedí.
### Ako v pomocníkovi hľadať
- Vľavo je zoznam tém. Do poľa nad ním napíšte slovo; zostanú len témy, ktoré obsahujú všetky napísané slová. Diakritika a veľkosť písmen nehrajú rolu.
- Šípky nahor a nadol v poli prepínajú témy, Esc pomocníka zavrie.
### Skratky
- Vo všetkých postupoch je Ctrl; na macOS sa namiesto neho používa ⌘ (Cmd). Uvedené skratky sú predvolené. Vlastné skratky nájdete v nastaveniach a v profile správania PSPad sa niekoľko líši (téma Profil správania).
- Každý príkaz sa dá nájsť v palete príkazov: Ctrl+Shift+P a napísať časť názvu.
### Čo pomocník pokrýva
- Opisuje len funkcie, ktoré táto verzia naozaj má. Čo táto verzia nemá, sa týka témy Čo táto verzia nevie.
- Osobitné témy: Obnova po páde, Veľké súbory (stránkovaný režim), Chybové hlásenia.

## [view.palette] Paleta príkazov
commands: nks.view.commandPalette
Paleta je zoznam všetkých príkazov programu s hľadaním.
1. Stlačte Ctrl+Shift+P.
2. Napíšte časť názvu príkazu, napríklad uloz. Diakritika sa nemusí písať.
3. Šípkami vyberte riadok a stlačte Enter. Esc paletu zavrie.
- Pri príkaze sa zobrazí skratka. Príkaz, ktorý sa teraz nedá použiť (napríklad Uložiť bez otvoreného dokumentu), je stlmený a má pri sebe dôvod.
- Ak napíšete na začiatok /, paleta hľadá v nastaveniach a Enter otvorí nastavenia na nájdenej položke.
- Ak napíšete na začiatok =, paleta počíta: =1+2*3 ukáže 7 a Enter výsledok skopíruje. Neplatný výraz, delenie nulou alebo príliš veľké číslo paleta ohlási vedľa výrazu.
- F1 na vybranom príkaze otvorí jeho tému pomocníka.
- Pred názvom príkazu je jeho ikona, rovnaká ako v ponukách. Čiary majú farbu textu a vyznačené časti farbu zvýraznenia motívu, v kontrastnom režime farby systému. Príkaz bez obrázka má na mieste ikony prázdno.

## [help.contents] Pomocník
commands: nks.help.contents
Otvorí toto okno pomocníka.
1. Stlačte F1, alebo zvoľte Pomocník a Pomocník.
2. Okno sa otvorí na téme podľa toho, kde sa práve nachádzate: pri vybranom príkaze v palete na jeho téme, v hľadaní, v paneli, v pohľade (hex, tabuľka, porovnanie, veľký súbor) alebo v lište nad dokumentom na téme tej časti, v dialógu na téme príkazu, ktorý ho otvoril, inak na úvode.
3. F1 v nastaveniach, v skúške regulárneho výrazu, v editore nástrojov, v skúške vzoru LOGu, v binárnom porovnaní a v tomto okne pomocníka otvorí tému o tom okne.
- Pomocník je jedno okno. Ďalšie F1 ho len prepne na inú tému.

## [help.about] O aplikácii
commands: nks.help.about
Ukáže verziu a zostavenie programu, systém, na ktorom beží, pluginy, licenciu a odkazy projektu.
1. Zvoľte Pomocník a O aplikácii.
2. Hore v okne je verzia, zostavenie (revízia a dátum) a údaje o NKS Hub, ktorý program vydáva: odkaz na web nks-hub.cz, organizáciu NKS Hub na GitHube, stránku projektu, hlásenia chýb cez GitHub Issues, kontakt dev@nks-hub.cz a licenciu MIT s rokom a držiteľom. Karta Technické údaje uvádza behové prostredie .NET, NativeAOT alebo JIT, systém, architektúru, jazyk rozhrania, typ profilu a priečinky profilu a protokolov. Hodnotu si môžete označiť a skopírovať. Tlačidlo Otvoriť priečinok vedľa priečinka ho ukáže v správcovi súborov.
3. Ak chcete nahlásiť chybu, stlačte Kopírovať informácie. Blok v schránke obsahuje verziu, zostavenie, prostredie, systém, architektúru, jazyk, typ profilu a pluginy. Priečinky sa pridajú, len keď zaškrtnete políčko nad tlačidlom, pretože obsahujú vaše používateľské meno.
4. Okno zatvoríte tlačidlom Zavrieť alebo klávesom Esc.
- Karta Pluginy vypisuje pluginy s verziou; každý je vstavaný alebo nainštalovaný (nainštalovaný môže byť vypnutý alebo nečitateľný).
- Karta Licencia uvádza licenciu MIT a jej copyright. Pole pod ňou ukazuje súbor THIRD-PARTY-NOTICES.md, ktorý leží vedľa programu; ak chýba, pole to povie. Posúvajte ho myšou alebo šípkami a text v ňom označte klávesom Shift so šípkami.
- Odkazy pod zostavením (web, GitHub, stránka projektu, hlásenia chýb a e-mail) sa otvoria v prehliadači alebo poštovom programe, až keď odkaz stlačíte a potvrdíte otázku. Samotné okno nenadväzuje žiadne spojenie so sieťou.
- Popisky v bloku na nahlásenie chyby sú vždy po anglicky, nech je program v akomkoľvek jazyku.
- Rovnaké číslo verzie je uvedené hore v každej téme pomocníka.

## [file.new] Nový dokument
commands: nks.file.new
1. Stlačte Ctrl+N, alebo zvoľte Súbor a Nový.
2. Otvorí sa karta Bez názvu 1 (ďalšie dostanú čísla 2, 3 a tak ďalej) a kurzor je v nej.
- Kódovanie nového dokumentu určuje nastavenie Predvolené kódovanie, konce riadkov nastavenie Konce riadkov.
- Text sa hneď zapisuje do žurnálu obnovy, takže sa nestratí ani pri páde (téma Obnova po páde). Názov a miesto dostane dokument pri prvom uložení.

## [file.open] Otvorenie súboru
commands: nks.file.open, nks.file.clearRecent
1. Stlačte Ctrl+O, alebo zvoľte Súbor a Otvoriť.
2. V systémovom okne vyberte jeden alebo viac súborov a potvrďte.
3. Každý súbor sa otvorí na vlastnej karte. Súbor, ktorý je už otvorený, sa len zobrazí.
- Súbory sa dajú aj pretiahnuť do okna programu.
- Kódovanie sa pozná samo. Ak je to len odhad, ukáže to stavový riadok s percentom istoty; kliknutím na kódovanie ho zmeníte (téma Kódovanie).
- Súbor väčší ako hranica veľkého súboru (predvolene 6 MiB) sa otvorí v stránkovanom režime s obmedzenou editáciou (téma Veľké súbory).
- Súbor, ktorý sa nedá prečítať, sa neotvorí a v stavovom riadku je dôvod (téma Chybové hlásenia).
- Súbor a Otvoriť posledné ukáže naposledy otvorené súbory, najnovší hore; sú to tie isté súbory, ktoré ponúka Ctrl+P. Prvých desať riadkov otvoríte klávesmi 1 až 9 a 0. Riadok ukazuje názov a priečinok, celá cesta sa ukáže po prejdení myšou. Súbor, ktorý už neexistuje, má pri sebe (chýba) a po kliknutí ponúkne odobratie zo zoznamu. Pod zoznamom je Znova otvoriť naposledy zatvorenú kartu a Vymazať zoznam posledných súborov, ktorý zoznam vyprázdni. Koľko súborov si zoznam pamätá (predvolene 15, najviac 30), určuje nastavenie Počet pamätaných posledných súborov.

## [file.openFolder] Otvorenie priečinka
commands: nks.file.openFolder, nks.file.closeFolder
1. Stlačte Ctrl+K a potom Ctrl+O, alebo zvoľte Súbor a Otvoriť priečinok.
2. V systémovom okne vyberte priečinok.
3. Vľavo sa ukáže panel Súbory so stromom priečinka. Hľadanie súborov podľa názvu (Ctrl+P) a Hľadať v súboroch potom pracujú nad týmto priečinkom.
- Ak sa priečinok nedá otvoriť, stavový riadok napíše dôvod.
- Súbor a potom Zavrieť priečinok priečinok v paneli zavrie a ďalšie spustenie ho už neotvorí. Otvorené súbory zostanú. Rovnaký príkaz ponúka pravé tlačidlo na názve priečinka hore v paneli a na prázdnom mieste pod súbormi. Keď panel ukazuje viac priečinkov, pravé tlačidlo na jednom z nich zavrie len ten; v projekte ho tým z projektu odoberie.

## [file.save] Uloženie
commands: nks.file.save, nks.file.saveAll
1. Ctrl+S uloží aktívnu kartu, Ctrl+Alt+S uloží všetky karty s neuloženými zmenami.
2. Dokument bez súboru sa pri uložení opýta na názov a kódovanie rovnako ako Uložiť ako.
3. Po uložení sa v stavovom riadku objaví Uložené.
- Pred prepísaním súboru program vyhotoví zálohu pôvodnej verzie. Ak sa záloha nepodarí, súbor zostane bez zmeny a stavový riadok to napíše. Ak sa nepodarí len záloha po zápise, napíše sa Uložené, ale záloha sa nepodarila.
- Ak sa súbor medzitým na disku zmenil alebo zmizol, program sa opýta: Prepísať súbor, Porovnať, alebo Zrušiť. Nič sa neprepíše bez vášho súhlasu (téma Zmena súboru zvonku).
- Ak text obsahuje znaky, ktoré kódovanie súboru nevie, program ich vypíše a ponúkne Nahradiť a uložiť (znaky sa nahradia otáznikom) alebo Zrušiť.
- Nastavenia Odstrániť medzery na koncoch riadkov, Vložiť koniec riadka na koniec súboru a Automatické ukladanie sa týkajú ukladania.

## [file.saveAs] Uložiť ako
commands: nks.file.saveAs
1. Stlačte Ctrl+Shift+S, alebo zvoľte Súbor a Uložiť ako.
2. Do poľa Súbor napíšte cestu alebo ju vyberte tlačidlom Prehľadávať.
3. V poli Kódovanie vyberte kódovanie. Pri kódovaní, ktoré by niektoré znaky stratilo, je napísané stratové a počet znakov.
4. Potvrďte tlačidlom Uložiť.
- Ak cieľový súbor existuje, program sa opýta na prepísanie.
- Karta potom patrí novému súboru.
- Veľký súbor v stránkovanom režime sa dá uložiť len vo vlastnom kódovaní.

## [file.close] Zavretie karty
commands: nks.file.close
1. Stlačte Ctrl+W, alebo zvoľte Súbor a Zavrieť.
2. Ak má dokument neuložené zmeny, program sa opýta: Uložiť, Neukladať, Nechať v žurnále alebo Zrušiť. Nechať v žurnále sa ponúka, len keď obnova po páde funguje; zmeny potom čakajú v žurnále a pri ďalšom spustení sa vrátia.
- Ak sú otvorené dva pohľady toho istého dokumentu (rozdelené zobrazenie), zavretie jedného sa na nič nepýta.
- V profile správania PSPad je Ctrl+W prepínanie zalamovania riadkov; kartu potom zavriete z ponuky alebo krížikom na karte.

## [file.reload] Znova načítať z disku
commands: nks.file.reload
1. Zvoľte Súbor, Verzie súboru a Znova načítať z disku, alebo príkaz nájdite v palete.
2. Ak má karta neuložené zmeny, program sa opýta; tlačidlo Zahodiť zmeny a načítať ich zahodí.
3. V stavovom riadku sa objaví Znova načítané z disku.
- Príkaz funguje len pri karte, ktorá má súbor na disku.
- To isté ponúka lišta nad dokumentom, keď sa súbor zmení zvonku (téma Zmena súboru zvonku).

## [file.compare] Porovnať s diskom
commands: nks.file.compareWithDisk
Karta a súbor na disku sa zobrazia vedľa seba v samostatnej karte. Vľavo je karta aj s neuloženými zmenami, vpravo súbor na disku.
1. Zvoľte Súbor, Verzie súboru a potom Porovnať s diskom. Otvorí sa karta s porovnaním (téma Porovnanie textov).
2. Ak je v nastaveniach vyplnený Externý porovnávač, spustí sa namiesto toho váš program: vľavo súbor na disku, vpravo obsah karty. V šablóne argumentov je {left} súbor na disku a {right} obsah karty. Kópia karty odovzdaná programu sa po jeho skončení zmaže.
- Karta bez súboru na disku povie: Karta nemá súbor na disku, nie je s čím porovnávať.
- Keď sa váš program nespustí, stavový riadok napíše Porovnávač sa nespustil a uvedie dôvod.

## [remote.connections] Vzdialené pripojenia
commands: nks.remote.connections
Pripojenie si pamätá server, používateľa a protokol. Heslo je v systémovej kľúčenke operačného systému a nikdy sa nezapíše do súboru nastavení ani do zálohy.
1. Zvoľte Súbor a potom Vzdialené súbory a potom Vzdialené pripojenia. Zoznam ukáže uložené pripojenia.
2. Zvoľte Nové pripojenie a odpovedzte na otázky: názov, protokol, server, port, používateľ a heslo. Pri SFTP možno namiesto hesla zadať súbor so súkromným kľúčom.
3. Vyberte pripojenie, otvorte z neho súbor, alebo ho zmažte aj s uloženým heslom.
- Bežná voľba je FTPS a SFTP. Obyčajné FTP posiela heslo aj súbory nešifrovane a použije sa, až keď ho pre dané pripojenie výslovne povolíte.
- Pri prvom pripojení program ukáže identitu servera (kľúč SSH alebo certifikát TLS) a opýta sa, či jej veríte. Porovnajte ju s tou, ktorú vám dal správca servera.
- Ak sa zmení identita servera, ktorému ste uverili, program sa nepripojí, kým novú nepotvrdíte. Skôr než to urobíte, prečítajte si varovanie.
- Heslo sa ukladá do systémového úložiska: vo Windows do Správcu poverení, v macOS do Kľúčenky (Keychain), v Linuxe do Secret Service cez libsecret (napríklad GNOME Keyring alebo KWallet). Ak toto úložisko chýba, program to povie, namiesto aby heslo uložil inam. Úložiská pre macOS a Linux zatiaľ nikto nevyskúšal na skutočnom systéme.
- ssh-rsa: niektoré staré servery SFTP berú kľúč RSA, alebo ukazujú svoj kľúč servera, len so slabým podpisom SHA-1 zvaným ssh-rsa. Program ho sám nikdy neponúkne. Ak takýto server pripojenie odmietne, vyberte pripojenie a potom Starý podpis RSA (ssh-rsa), prečítajte si varovanie a povoľte ho len pre toto pripojenie. Výstup Vzdialené pred každým takým pripojením varuje; vypnite ho, hneď ako sa server aktualizuje.

## [remote.open] Otvoriť vzdialený súbor
commands: nks.remote.open
1. Zvoľte Súbor a potom Vzdialené súbory a potom Otvoriť vzdialený súbor a vyberte pripojenie.
2. Napíšte cestu na serveri. Cesta k priečinku ukáže jeho obsah: priečinok otvorte, aby sa vošlo dovnútra, súbor, aby sa otvoril.
3. Súbor sa skopíruje do tohto počítača a otvorí v karte. Upravujte a ukladajte ako zvyčajne: Uložiť mení len kópiu v tomto počítači.
- Lišta nad textom hovorí, či je kópia zhodná so serverom. Editor sám funguje bez pripojenia.
- Vzdialený súbor, ktorý už kópiu má, sa otvorí z kópie, vrátane zmien, ktoré ste ešte neposlali. Verzia zo servera sa nikdy nestiahne cez vašu prácu.
- Záznam prenosov je na karte Vzdialené v okne výstupu.
- Sťahovanie ukazuje percentá v stavovom riadku a vo výstupe Vzdialené. Zrušiť prenos ho zastaví. To, čo už dorazilo, zostáva a ďalšie otvorenie alebo opätovné načítanie rovnakej verzie zo servera naviaže na tomto bajte. Ak sa medzitým zmenila veľkosť alebo čas súboru na serveri, rozpracovaná časť sa zahodí a sťahuje sa znova. Ak sa spojenie preruší, program sťahovanie niekoľkokrát zopakuje s rastúcimi pauzami.

## [remote.upload] Nahrať na server
commands: nks.remote.upload
1. Zvoľte Súbor a potom Vzdialené súbory a potom Nahrať na server. Zmenená karta sa najprv uloží.
2. Skôr než program čokoľvek pošle, pozrie sa na súbor na serveri. Ak je to stále verzia, ktorú ste otvorili, nový obsah sa pošle pod dočasným menom a až potom nahradí starý súbor. Nepodarené alebo prerušené nahranie nechá na serveri starú verziu.
3. Ak sa súbor na serveri medzitým zmenil, nepošle sa nič. Zvoľte Zobraziť rozdiely, uvidíte verziu zo servera vedľa svojej, prevezmite do svojej strany, čo potrebujete, uložte a nahrajte znova. Aj tak nahrať nahradí práve tú verziu servera, ktorú ste videli.
- Nastavenie Kontrola verzie na serveri určuje, ako sa zmena pozná: stat porovnáva veľkosť a čas zmeny, content vždy stiahne súbor zo servera a porovná ho; pozná aj zmenu v rovnakej sekunde a s rovnakou veľkosťou.
- Medza: kontrola a výmena sú dva kroky, pretože FTP ani SFTP nemajú podmienený zápis. Zmena, ktorú niekto urobí v tom poslednom okamihu, sa nespozná. Kontrola beží až po dokončenom nahraní, takže ten okamih je krátky.
- Ak sa spojenie počas nahrávania preruší, program to niekoľkokrát zopakuje s rastúcimi pauzami. Každý pokus najprv znova skontroluje verziu na serveri a čiastočne poslaný dočasný súbor sa doplní od miesta prerušenia, až keď sa jeho obsah zhoduje s vaším súborom. Ak server odmietne premenovanie, ktorým sa súbor dáva na miesto, starý súbor sa odloží, nový sa presunie a pri zlyhaní sa starý vráti.
- Stavový riadok ukazuje percentá nahrávania a výstup Vzdialené riadok za každú desatinu. Percentá počítajú bajty, ktoré prevzalo spojenie, takže môžu byť o kúsok pred serverom.

## [remote.cancel] Zrušiť prenos
commands: nks.remote.cancel
Nahrávanie alebo sťahovanie, ktoré trvá príliš dlho, sa dá zastaviť. Vaše zmeny zostanú uložené v tomto počítači.
1. Spustite Nahrať na server (téma Nahrať na server), alebo otvorte vzdialený súbor.
2. Počas prenosu zvoľte Súbor a potom Vzdialené súbory a potom Zrušiť prenos.
3. Nahrávanie sa zastaví a stavový riadok povie Nahrávanie súboru názov je zrušené. Server si ponecháva predchádzajúcu verziu.
- Čiastočne poslaný dočasný súbor doplní ďalšie nahrávanie, keď porovná jeho obsah s vaším súborom.
- Sťahovanie súboru cesta je zrušené. To, čo už dorazilo, zostáva a ďalšie stiahnutie rovnakej verzie zo servera naň naviaže.
- Nebeží žiadny prenos. Zrušiť prenos pôsobí len počas nahrávania alebo sťahovania; nie je čo rušiť.

## [remote.check] Skontrolovať verziu na serveri
commands: nks.remote.check
Kontrola porovná kópiu v tomto počítači so súborom na serveri. Nič sa nesťahuje ani nemení.
1. Nechajte aktívnu kartu vzdialeného súboru (téma Otvoriť vzdialený súbor).
2. Zvoľte Súbor a potom Vzdialené súbory a potom Skontrolovať verziu na serveri. Program sa pripojí k serveru súboru.
3. Výsledok povie lišta nad textom: Zhodné so serverom. Zmenené tu, na server zatiaľ neodoslané. Nahrať? Súbor na serveri sa od otvorenia zmenil. Zmenené tu aj na serveri. Pred nahraním porovnajte. Súbor už na serveri neexistuje. Tlačidlá lišty sú Skontrolovať znova, Nahrať, Zobraziť rozdiely a Znova načítať zo servera.
- Táto karta nie je vzdialený súbor. Otvorte ho príkazom Otvoriť vzdialený súbor. Príkaz pôsobí len na karte vzdialeného súboru.
- Pripojenie tohto súboru bolo zmazané. Pripojenie bolo zo zoznamu zmazané, takže súbor nejde skontrolovať. Vytvorte pripojenie znova (téma Vzdialené pripojenia).
- So serverom nekontrolované. Zmeny zostávajú uložené v tomto počítači. Server sa nepodarilo zastihnúť. Keď bude pripojenie fungovať, zvoľte v lište Skontrolovať znova.
- Kontrola so serverom zlyhala: dôvod. Nič sa nestiahlo ani nezmenilo. Odstráňte dôvod a skontrolujte znova (téma Chybové hlásenia: vzdialené súbory a zdroje).

## [remote.unsent] Neodoslané vzdialené zmeny
commands: nks.remote.unsent
Zmeny vzdialeného súboru sa najprv uložia v tomto počítači. Zoznam ukáže vzdialené súbory, ktorých kópia je zmenená a neodoslaná, aj po zatvorení programu alebo po páde. Vyberte jeden a otvorí sa kópia; lišta ponúkne Nahrať.
1. Zvoľte Súbor a potom Vzdialené súbory a potom Neodoslané vzdialené zmeny. Zoznam ukáže každý vzdialený súbor, ktorého kópia je zmenená a neodoslaná, s názvom pripojenia a cestou na serveri.
2. Vyberte súbor. Kópia sa otvorí v karte a lišta ponúkne Nahrať.
3. Zvoľte v lište Nahrať, alebo Súbor, Vzdialené súbory, Nahrať na server (téma Nahrať na server).
- Úpravy nepotrebujú pripojenie. Neodoslané zmeny zostanú, kým ich nenahráte.
- Žiadny vzdialený súbor nemá neodoslané zmeny. Nič nečaká na odoslanie.
- Miestna kópia súboru cesta bola zmazaná. Kópia bola z tohto počítača odstránená. Otvorte súbor zo servera znova (téma Otvoriť vzdialený súbor).

## [remote.cache] Porovnať vyrovnávaciu pamäť so serverom
commands: nks.remote.pairCache
Kópie vzdialených súborov zostávajú v tomto počítači s verziou zo servera, z ktorej vznikli, aj po zatvorení programu.
1. V palete príkazov zvoľte Porovnať vyrovnávaciu pamäť so serverom a vyberte pripojenie.
2. Program sa pripojí a porovná každú kópiu toho pripojenia so serverom podľa uloženej verzie. Zoznam pri každom súbore povie: zhodné so serverom, zmenené tu a neodoslané, zmenené na serveri, zmenené na oboch miestach, alebo súbor už na serveri nie je.
3. Vyberte súbor a otvorí sa jeho kópia. Lišta ju ešte raz skontroluje a ponúkne Nahrať, Zobraziť rozdiely alebo Znova načítať zo servera.
- Nič sa nesťahuje ani neprepisuje. Zoznam ponúka len pripojenia, ktoré majú kópie.

## [source.open] Otvoriť zo zdroja pluginu
commands: nks.source.open
1. V palete príkazov zvoľte Otvoriť zo zdroja pluginu. Zoznam ukazuje zdroje, ktoré pluginy ponúkajú, a čo každý vie: či zapisuje, či chráni zmenený súbor a či vypisuje priečinky.
2. Vyberte zdroj a napíšte adresu, ktorá začína schémou zdroja.
3. Text sa otvorí v karte. Lišta nad ním ukazuje zdroj, adresu s tajnými časťami nahradenými *** a revíziu, v ktorej bol text načítaný.
- Uložiť zapíše text späť len vtedy, keď je súbor v zdroji stále v tej revízii. Ak sa zmenil, nič sa nezapíše a váš text zostane v karte. Zobraziť rozdiely ich porovná, Prepísať nahradí presne nájdenú verziu, Zrušiť nechá všetko tak, ako je.
- Zdroj, ktorý nevie skontrolovať revíziu v jednom kroku, to hovorí, a program pred každým uložením varuje: najprv skontroluje revíziu a potom zapíše, takže zmena vykonaná medzitým sa prepíše bez upozornenia.
- Keď zdroj nie je dostupný, karta sa otvorí z kópie, ktorú program drží v pamäti, a uvádza Offline. Načítať znova zo zdroja to skúsi znova a nikdy nenahradí neuložené zmeny.
- Adresy s heslom, tokenom alebo kľúčom sa na lište, v nedávnych súboroch a v logu ukazujú s ***. Nedávne súbory držia len zamaskovanú adresu, takže zdroj, ktorý tajnú časť v adrese potrebuje, si ju vyžiada znova.
- Obmedzenie: tajná časť vnútri cesty adresy sa nepozná a zostane viditeľná. Uložiť ako zapíše kópiu na disk a ukončí väzbu na zdroj.
- Zdroj, ktorý hľadá (zoznam to hovorí), prijme okrem adresy aj slová. Slová dajú zoznam nájdených stránok a výber stránku otvorí; adresa, ktorá začína schémou zdroja, sa otvorí hneď.
- Výstup Vzdialené hovorí pri každom otvorenom a uloženom súbore, aký adaptér a akú službu zdroj uviedol, napríklad: adaptér 1.0.0, služba NKS IS API v1.
- Wiki NKS IS (nksis://wiki/stránka): prvýkrát sa program opýta na adresu wiki a na kľúč API. Oboje sa uloží do úložiska prihlasovacích údajov systému, nikdy do súboru. Kľúč, ktorý wiki odmietne, sa zabudne a hneď sa opýta na nový; ak je odmietnutý aj ten, volanie skončí správou. Wiki pri zápise nevie skontrolovať revíziu, takže program pred každým uložením varuje, ako je popísané vyššie. Stránku, ktorá ešte neexistuje, odtiaľto vytvoriť nejde.

## [plugins.virtual] Karty, ktoré dodá plugin
Plugin môže otvoriť vlastnú kartu s dátami, ktoré si drží: prepis konverzácie, vygenerovaný súbor, výpis alebo rozdiel. Takáto karta nemá súbor. Nesie štítok („virtuálna · iba čítanie“ alebo „virtuálna · upraviteľná“) a lištu, ktorá menuje plugin a adresu, ktorú mu dal (adresa s heslom alebo tokenom ukazuje na ich mieste ***).
1. V karte iba na čítanie sa dá hľadať, vyberať a kopírovať a má osnovu ako každý súbor svojho jazyka, ale nedá sa do nej písať ani ju uložiť. Uložiť aj Uložiť ako to povedia v stavovom riadku.
2. Do upraviteľnej karty sa dá písať, vrátane Späť a Znova. Plugin sa o každej úprave dozvie sám. Uložiť (aj keď kartu zatvoríte a zvolíte Uložiť) pošle text pluginu, nikdy do súboru; keď plugin odmietne alebo neodpovie včas, karta zostane neuložená a stavový riadok uvedie dôvod. Uložiť ako nie je k dispozícii.
3. Plugin môže text svojej karty nahradiť. Nahradí tým aj to, čo ste napísali a neuložili, a skončí tým história späť karty; plugin, ktorý tomu chce predísť, uvedie revíziu, ktorú videl naposledy, a zmena, ktorú ste medzitým urobili, potom nahradenie zastaví.
4. Keď plugin svoju kartu zatvorí, skončí alebo je vypnutý, karta sa zatvorí bez pýtania a stavový riadok to povie. Neuložený text je stratený.
- Karta pluginu sa neukladá do relácie, do žurnálu ani do nedávnych súborov.
- Hodnoty v karte .env sú skryté ako v súbore. Plugin na ich mieste vidí hviezdičky, ak ste mu to nepovolili.

## [remote.backup] Záloha pripojení
commands: nks.remote.exportConnections, nks.remote.importConnections
1. V palete príkazov zvoľte Exportovať pripojenia a pomenujte súbor. Obsahuje zoznam pripojení: názov, protokol, server, port, používateľa a dôveryhodnú identitu servera.
2. V palete príkazov zvoľte Importovať pripojenia a načítate taký súbor na inom počítači alebo po preinštalovaní.
- Súbor neobsahuje heslá, prístupové frázy ani tokeny, takže ho možno zdieľať. Po importe vyberte pripojenie a zvoľte Nastaviť heslo.
- Importované pripojenie nahradí pripojenie s rovnakým vnútorným identifikátorom.
- Celú konfiguráciu vrátane pripojení prenesiete cez Nastavenia a potom Zálohovať konfiguráciu (téma Záloha konfigurácie).

## [remote.proxy] Sieťový proxy
commands: nks.remote.proxy
1. V palete príkazov zvoľte Sieťový proxy a vyberte HTTP, SOCKS4, SOCKS5 alebo žiadny proxy.
2. Zadajte server a port, a podľa potreby používateľa a heslo proxy. Heslo sa uloží do systémovej kľúčenky.
- Proxy sa používa pre FTPS, SFTP, kontrolu aktualizácií a požiadavky, ktoré pluginy posielajú cez editor (oprávnenie network). Pripojenie, ktoré má vlastný proxy, si ho ponechá.
- Plugin, ktorý si spojenie otvorí sám, proxy obíde. Dopyty do registrov balíčkov a sťahovanie schém proxy použijú, aj s používateľským menom: idú cez editor, ktorý sa prihlási uloženým heslom, takže ho plugin nikdy nevidí.
- SOCKS4 funguje len pre SFTP. Pre FTPS použite SOCKS5 alebo HTTP.
- Iný typ proxy program odmietne so správou.

## [file.locks] Zamknuté súbory
Súbor sa otvorí len na čítanie, keď ho má otvorený iný program a nedovoľuje ostatným zapisovať, alebo keď ho upravuje iné okno Textidy. Lišta nad textom uvedie dôvod.
- Skúsiť znova skontroluje zámok znova, napríklad po zatvorení súboru v inom programe.
- Aj tak upraviť zapne pre súbor súbežný zápis. Každé uloženie potom porovná súbor na disku s tým, čo ste otvorili, a opýta sa, keď sa zmenil; nič sa neprepíše potichu.
- Zámok okna zaniká s oknom, aj po páde. Textida nezapisuje žiadne súbory zámkov k vašim dokumentom a súbory .lck iných programov ignoruje.

## [file.history] Miestna história
commands: nks.file.history
Program uchováva revíziu súboru pri každom uložení a pri každej zmene, ktorú súbor urobí iný program. Nepotrebuje projekt ani Git.
1. Zvoľte Súbor a potom Verzie súboru a potom Miestna história. Zoznam ukazuje revízie súboru z karty, najnovšie prvé, s dôvodom, veľkosťou a štítkom.
2. Vyberte revíziu. Porovnať ju ukáže vľavo a kartu vpravo v karte s porovnaním (téma Porovnať s diskom); ak je nastavený Externý porovnávač, spustí sa namiesto toho on. Obnoviť súbor vloží do karty celú revíziu. Obnoviť výber nahradí len vybrané riadky zodpovedajúcimi riadkami revízie. Štítok revíziu pomenuje.
- Obnova je úprava v karte; Späť ju vráti a nič sa nezapíše, kým neuložíte. Text, ktorý v karte bol, zostane ako revízia.
- Revízie ležia v priečinku profilu, takže ich aktualizácia programu nezmaže.
- Súbory s tajnými hodnotami, napríklad .env, sa neukladajú, kým v nastaveniach nezapnete Ukladať históriu súborov s tajnými hodnotami.
- Limity (revízií na súbor, dni, MiB na súbor, MiB celkom) sa nastavujú v nastaveniach; 0 znamená bez obmedzenia. Najnovšia revízia súboru sa nikdy nezmaže.
- Keď je disk plný, stavový riadok to oznámi a žiadna revízia sa nepoškodí.
- Pripnutú revíziu limity nikdy nezmažú; Pripnúť v ponuke revízie ju drží, Odopnúť ju uvoľní. Súbor nad limitom veľkosti revíziu nedostane a stavový riadok to oznámi. Staré revízie sa upratujú na pozadí.
- Veľký súbor, teda taký, ktorý sa otvorí v zobrazení veľkých súborov, sa uchováva tiež. Pri prvej zmene sa celý skopíruje raz a každá ďalšia revízia je malá záplata voči tejto kópii, ak je záplata kratšia ako polovica súboru; zoznam takú revíziu označí slovom záplata a veľkosťou záplaty. Celá kópia zostáva, kým ju nejaká záplata potrebuje, takže revízií môže byť viac, ako hovorí limit.
- Pri veľkom súbore Porovnať potrebuje Externý porovnávač z nastavení, Obnoviť súbor a Obnoviť výber sa neponúkajú a Označiť revíziu chce súbor najprv uložiť. Uložiť ako kópiu zapíše ľubovoľnú revíziu vedľa súboru ako názov (dátum čas).prípona a otvorí ju; funguje pre každý súbor.
- Revízie uchované ako záplata Hľadať v histórii nenájde.

## [file.historyPanel] Panel miestnej histórie
commands: nks.file.historyPanel, nks.files.history
1. Zvoľte Súbor, potom Verzie súboru, potom Panel miestnej histórie, alebo Miestna história v ponuke súboru v paneli Súbory, alebo História súboru v ponuke karty. Panel sa otvorí ako nástrojové okno dolu (ako každý panel ho možno ukotviť k okraju); ukazuje vždy jeden súbor a otvorenie pre iný súbor ho nahradí.
2. Zoznam vľavo ukazuje všetky revízie súboru, najnovšia prvá: kedy vznikla, prečo, aká je veľká a vpravo koľko riadkov pridala k revízii pred ňou a koľko z nej odobrala. Počty sa počítajú na pozadí, revíziu po revízii, a objavujú sa, ako sú hotové; najstaršia revízia nemá s čím sa porovnať.
3. Vyberte revíziu a vpravo uvidíte jej porovnanie. Pole nad zoznamom volí, s čím sa porovnáva: s aktuálnym textom súboru, alebo s revíziou pred ňou. Dve revízie vyberiete klávesom Ctrl alebo Shift a porovnajú sa medzi sebou, staršia vľavo. Porovnanie je rovnaké ako pri Porovnať s diskom, takže fungujú jeho šípky, Predchádzajúca a Ďalšia.
4. Obnoviť súbor vloží celú revíziu do karty súboru. Ak chcete obnoviť len časť, použite šípku bloku v porovnaní s aktuálnym textom. Oboje je jeden krok Späť v karte a text, ktorý tam bol, sa predtým uchová ako revízia.
5. Štítok, Pripnúť a Uložiť ako kópiu robia to isté ako v zozname Miestna história. Filtre zúžia zoznam podľa dôvodu revízie a podľa slova z jej štítka.
- Pod zoznamom je počet revízií súboru, miesto, ktoré zaberajú na disku, najstaršia revízia a platné limity. Bez limitov sa najnovšia revízia napriek tomu ponechá.
- Zoznam aj počty sledujú uloženie, zmenu iným programom, štítok a pripnutie, bez toho aby ste panel otvárali znova.
- Revízia nad limitom veľkosti textovej karty sa tu neporovnáva, rovnako ako veľký súbor: použite Uložiť ako kópiu alebo Externý porovnávač. Pri veľkom súbore sa Obnoviť súbor nenúka.
- Ovládanie klávesnicou funguje: Tab prechádza filtre, zoznam, tlačidlá a porovnanie, šípky vyberajú revíziu a čítačka obrazovky číta každý riadok s jeho počtami.

## [file.historyMark] Označiť revíziu
commands: nks.file.historyMark
1. Zvoľte Súbor a potom Verzie súboru a potom Označiť revíziu a napíšte štítok, napríklad Pred refaktorom.
2. Súčasný text karty sa uloží ako revízia s týmto štítkom. Ak posledná revízia už obsahuje rovnaký text, štítok dostane ona.
- Revíziu neskôr nájdete v Miestnej histórii podľa štítka.
- Pri veľkom súbore je revíziou uložený súbor na disku, takže súbor najprv uložte.

## [file.historySearch] Hľadať v histórii
commands: nks.file.historySearch
1. Zvoľte Súbor a potom Verzie súboru a potom Hľadať v histórii a napíšte text.
2. Zoznam ukáže revízie súboru, ktoré text obsahujú, s počtom zhôd a prvým riadkom. Vyberte jednu a otvoria sa akcie, napríklad Porovnať.
- Revízie súborov s tajnými hodnotami sa neprehľadávajú.

## [file.openPath] Otvoriť cestu pod kurzorom
commands: nks.file.openPathAtCaret
1. Dajte kurzor na cestu k súboru v texte, napríklad src/a.cs:12.
2. Zvoľte v palete príkazov Otvoriť cestu pod kurzorom. Skratku nemá.
3. Súbor sa otvorí; riadok (a prípadne stĺpec) uvedený za dvojbodkou sa použije.
- Relatívna cesta sa hľadá v priečinku aktuálneho súboru a v otvorenom priečinku. Cesta začínajúca ~/ mieri do vášho domovského priečinka.
- Ak cesta mieri na priečinok, ukáže sa v paneli Súbory.
- Pod kurzorom nie je cesta: Pod kurzorom nie je cesta k súboru. Súbor neexistuje: napíše sa cesta a že neexistuje.

## [file.openSpecial] Osobitné otvorenie
commands: nks.open.special, nks.open.hex, nks.open.withEncoding, nks.format.reread, nks.open.readOnly, nks.open.newCopy, nks.file.openPathAtCaret, nks.search.relatedFile, nks.open.containingFolder, nks.open.defaultApp, nks.open.lastClosed
1. Zvoľte Súbor a potom Osobitné otvorenie, alebo spustite Osobitné otvorenie v palete. V paneli súborov kliknite na súbor pravým tlačidlom a zvoľte Osobitné otvorenie.
2. Vyberte, ako súbor otvoriť. Z panela sa použije vybraný súbor, inak súbor aktuálnej karty; ak žiadny nie je, vyberiete ho.
- Otvoriť súbor v hex, Otvoriť s kódovaním (zoznam kódovaní sa otvorí po súbore), Otvoriť iba na čítanie (karta neukladá), Otvoriť ako novú kópiu (neuložený dokument s textom súboru).
- Znova otvoriť s kódovaním, Otvoriť cestu pod kurzorom a Súvisiaci súbor pracujú s aktuálnou kartou.
- Otvoriť priečinok súboru ukáže priečinok v správcovi súborov systému; Otvoriť predvolenou aplikáciou odovzdá súbor programu, ktorý mu systém priradil.
- Znova otvoriť naposledy zatvorenú kartu otvorí súbor karty zatvorenej ako posledná; zatvorené súbory, ktoré už neexistujú, sa preskočia.
## [app.settings] Nastavenia
commands: nks.app.openSettings
1. Stlačte Ctrl+čiarka, alebo zvoľte Nastavenia a Nastavenia.
2. Vľavo vyberte kategóriu: Vzhľad (motív, jazyk rozhrania, písmo, lišta), Editor, Súbory, Hľadanie, Hex, Git, Lokálna história, Nástroje a jazyky, Klávesové skratky, Systém alebo Pokročilé; každý plugin má svoj uzol pod Pluginy. Vpravo je stránka kategórie s nastaveniami po oddieloch. Strom sa ovláda šípkami.
3. Do poľa hore napíšte, čo hľadáte, napríklad tab alebo skratka. Hľadá sa v nastaveniach aj v klávesových skratkách, podľa názvu, popisu, kľúča aj hodnoty. Strom sa zúži na kategórie so zhodou a pri každej ukáže počet; zhoda je v texte tučne a stránka ukáže zhody všetkých kategórií.
4. Pri každej položke je vidieť platná hodnota a odkiaľ pochádza (predvolená, používateľ, pracovný priestor, EditorConfig, dokument). Čo ste zmenili, má značku „zmenené“.
5. Hodnotu zmeňte priamo v riadku; prejaví sa hneď a uloží sa do súboru nastavení. Tlačidlo Obnoviť predvolené vráti pôvodnú hodnotu jedného nastavenia, tlačidlo Vrátiť kategóriu na predvolené (nad stránkou) všetky vaše zmeny v kategórii, po otázke.
- Jazyk rozhrania je vo Vzhľade: voľba platí hneď a zmení ponuky, hlásenia aj tohto pomocníka.
- Nezmyselná hodnota sa odmietne a riadok napíše, čo s ňou je. Ak sa súbor nastavení nedá zapísať, nad zoznamom je dôvod.
- Konflikty skratiek sú vidieť pri príslušných riadkoch.
- Skratku zmeníte tlačidlom Zmeniť… a stlačením novej skratky. Dvojkroková skratka ako Ctrl+K Ctrl+U sa zapíše, keď po druhom stlačení chvíľu počkáte; po jednom stlačení a chvíli čakania sa zapíše jednoduchá skratka. Esc zachytenie zruší, Backspace vymaže, čo ste zatiaľ stlačili. Skratka, ktorá je rovnaká ako iná, alebo ktorej prvý krok je skratkou iného príkazu, sa zapíše a riadok ukáže konflikt.
- Skupina Pokročilé obsahuje voľby, ktoré potrebuje málo ľudí: rolovanie za koniec textu, vystrihnutie celého riadka bez výberu, skrytie ukazovateľa myši pri písaní, odkazy cez Ctrl+klik, odsadenie zalomených riadkov, koľko posledných súborov a krokov späť sa drží, interval automatického ukladania, dobu blikania textového kurzora (0: neblikne), plynulé rolovanie kolieskom myši a koľko riadkov a stĺpcov okolo obrazovky sa naraz zafarbí. Textový kurzor s obvyklou dobou blikania je kurzor editora; iná doba ho vykreslí v programe a blokový výber používa zase kurzor editora.
- F1 v tomto okne otvorí túto tému.

## [app.accessibility] Prístupnosť
commands: nks.view.nextPane, nks.view.previousPane
Program sa dá ovládať len klávesnicou aj s čítačkou obrazovky. Overuje sa cez prístupnostný strom programu; so samotným NVDA ani VoiceOverom zatiaľ vyskúšaný nie je, takže napíšte, kde čítačka číta niečo zle.
1. Klávesom F6 presuniete klávesnicu na ďalšiu časť okna a klávesmi Shift+F6 na predchádzajúcu. Rovnaké príkazy sú Ďalšia oblasť okna a Predchádzajúca oblasť okna v palete príkazov.
2. V dosiahnutej časti sa klávesmi Tab a Shift+Tab pohybujete medzi ovládacími prvkami a šípkami medzi riadkami zoznamu.
3. Klávesom Esc zatvoríte dialóg, paletu alebo panel; klávesnica sa vráti do dokumentu.
### Klávesnica
- Každý príkaz je v palete príkazov (Ctrl+Shift+P) a, ak ho má, aj v ponuke. Položka, ktorá patrí len inému druhu súboru alebo režimu (napríklad hexu), sa v ponuke aj v palete skryje; položka, ktorá teraz nejde, je sivá a čítačka obrazovky ju hlási ako nedostupnú. Paleta pri sivom príkaze napíše prečo. K ponukovej lište sa dostanete klávesom Alt vo Windows; na macOS je to ponuková lišta systému (Ctrl+F2).
- Editor si necháva kláves Tab pre seba. F6 presunie klávesnicu na ďalšiu časť okna: zoznam vľavo, dokument, panely náhľadu, agenta a výstupu, lištu hľadania, stavový riadok. Shift+F6 ide späť. Zatvorená časť sa preskočí.
- V ostatných častiach sa Tab a Shift+Tab pohybujú medzi ovládacími prvkami zhora nadol a zľava doprava; v zozname sa medzi riadkami pohybujete šípkami. Esc zatvorí dialóg, paletu a panely a vráti klávesnicu do dokumentu.
- Po zatvorení dialógu sa klávesnica vráti na prvok, ktorý ju mal predtým.
### Čo dostane čítačka obrazovky
- Každý ovládací prvok, okno a dialóg má meno a rolu vo všetkých jazykoch rozhrania (čeština, angličtina, slovenčina, nemčina, zjednodušená čínština). Mená sa pri zmene jazyka zmenia hneď.
- Správa v stavovom riadku, upozornenie nad dokumentom, počet zhôd pri hľadaní, vybraný riadok v palete a stav agenta sa prečítajú, hneď ako sa objavia, bez toho, aby sa pohla klávesnica.
### Vysoký kontrast
- Keď systém žiada vysoký kontrast (vysoko kontrastný motív vo Windows), program pre okná, karty, zoznamy, rámčeky a rámček fokusu použije farby systému, aj v editore. Text vybraného riadku má farbu, ktorú pre neho systém určuje. Na macOS to platí, keď systém tento údaj programu oznámi (voľba Zvýšiť kontrast).
- Farby zvýraznenia syntaxe sa nemenia. Fokus klávesnice je rámček okolo ovládacieho prvku vo farbe akcentu (vo vysokom kontraste vo farbe systému pre odkazy).

## [app.quit] Koniec programu
commands: nks.app.quit
1. Stlačte Ctrl+Q, alebo zvoľte Súbor a Koniec.
2. Ak obnova po páde funguje, program sa na nič nepýta: neuložený text zostane v žurnále a po ďalšom spustení sa vráti.
3. Ak nefunguje (žurnál sa nedá zapisovať), program sa pri každom dokumente s neuloženými zmenami opýta: Uložiť, Neukladať, Zrušiť.
- Rozloženie kariet sa pri konci uloží a pri ďalšom spustení vráti.

## [edit.undo] Späť a Znova
commands: nks.edit.undo, nks.edit.redo
1. Ctrl+Z vráti posledný krok, Ctrl+Y alebo Ctrl+Shift+Z ho vráti späť. Ponuka Úpravy má to isté.
2. Krok je celý súvislý kus písania alebo jeden príkaz (napríklad Odstrániť riadok alebo prevod kódovania).
3. Po kroku sa kurzor vráti na miesto, kde zmena prebehla.
- Dva pohľady toho istého dokumentu majú spoločnú históriu.
- V stránkovanom režime Späť a Znova fungujú tiež.
- V profile PSPad sú aj Alt+Backspace (Späť) a Shift+Alt+Backspace (Znova).

## [edit.clipboard] Vystrihnúť, Kopírovať, Vložiť
commands: nks.edit.cut, nks.edit.copy, nks.edit.paste
1. Vyberte text; Ctrl+X ho vystrihne, Ctrl+C skopíruje, Ctrl+V vloží na miesto kurzora alebo cez výber.
- Vložený text dostane konce riadkov podľa dokumentu.
- Pri viacerých kurzoroch sa vybrané texty skopírujú po jednom na riadok a pri vložení dostane každý kurzor svoj kus.
- V blokovom výbere sa vkladá po jednom riadku schránky na každý riadok bloku.
- Vloženie do reťazca v programovacom jazyku escapuje úvodzovky a spätné lomky (nastavenie Escapovať pri vložení do reťazca).
- Vystrihnúť a Vložiť nejdú pri dokumente len na čítanie. V stránkovanom režime fungujú všetky tri (téma Veľké súbory); výber väčší ako tamojší limit kopírovania (256 MiB) sa neskopíruje a stavový riadok to povie.

## [edit.select] Výber
commands: nks.edit.selectAll, nks.edit.selectLine, nks.edit.expandSelection
1. Ctrl+A vyberie celý text.
2. Ctrl+L vyberie riadok vrátane konca riadka. Opakované Ctrl+L pridá ďalší riadok.
3. Shift+Alt+šípka doprava rozšíri výber: najprv slovo, potom obsah zátvoriek okolo neho, potom aj zátvorky, ďalšie zátvorky, celé riadky a nakoniec celý text.
- Pri viacerých kurzoroch vyberie každý kurzor svoj riadok.
- Ak vyberiete text na jednom riadku, ostatné miesta s rovnakým textom sa na obrazovke zvýraznia, označia sa pri posuvníku a v minimape a stavový riadok ich spočíta. Mení to nastavenie Zvýrazniť ďalšie výskyty výberu, Výskyty: len celé slová, Výskyty: rozlišovať veľkosť písmen, Výskyty: slovo pod kurzorom a Výskyty: najkratší výber. Výber len z medzier, z viacerých riadkov alebo s viacerými kurzormi sa nehľadá; vo veľkom súbore v stránkovanom režime sa hľadá len v časti na obrazovke.

## [edit.lines] Práca s riadkami
commands: nks.edit.deleteLine, nks.edit.duplicateLine, nks.edit.moveLineUp, nks.edit.moveLineDown, nks.edit.joinLines, nks.edit.toggleComment
Príkazy sa týkajú riadka s kurzorom, prípadne všetkých riadkov výberu. Každý je jeden krok Späť.
1. Dajte kurzor na riadok, alebo označte niekoľko riadkov.
2. Stlačte skratku príkazu, alebo ho zvoľte v ponuke Úpravy či v palete.
3. Príkaz zmení celý riadok, alebo všetky označené riadky, jedným krokom Späť; Ctrl+Z ho vráti.
- Odstrániť riadok: Ctrl+Shift+K.
- Duplikovať riadok: Ctrl+Shift+D vloží kópiu pod riadok.
- Presunúť riadok nahor alebo nadol: Alt+šípka nahor, Alt+šípka nadol.
- Spojiť riadky: Ctrl+Shift+J spojí riadok s nasledujúcim.
- Zakomentovať / odkomentovať: Ctrl+/ riadky zakomentuje, alebo komentár zase odstráni. Použije značky jazyka na danom riadku, takže skript vnútri HTML dostane // a HTML okolo neho komentár HTML.
- Všetky sú aj v ponuke Úpravy.
- Nejdú pri dokumente len na čítanie ani v stránkovanom režime.
- V profile PSPad je Odstrániť riadok na Ctrl+Y, Duplikovať riadok na Shift+Alt+šípka nadol a Alt+šípky riadky nepresúvajú.

## [edit.indent] Odsadenie
commands: nks.edit.indent, nks.edit.outdent, nks.edit.insertIndent, nks.edit.tab
1. Ctrl+] zväčší odsadenie vybraných riadkov (alebo riadka s kurzorom), Ctrl+[ ho zmenší.
2. Kláves Tab pri výbere cez viac riadkov odsadí všetky, bez takého výberu vloží odsadenie na miesto kurzora. Shift+Tab odsadenie zmenší.
- Odsadenie je toľko medzier alebo tabulátorov, koľko hovoria nastavenia Veľkosť odsadenia a Odsadzovať medzerami. Pri otvorenom súbore program odsadenie odhadne (nastavenie Zistiť odsadenie) a súbor s .editorconfig sa riadi ním. Odsadenie zmeníte kliknutím naň v stavovom riadku.
- Príkaz Vložiť odsadenie skratku nemá; je to to, čo robí Tab bez výberu cez viac riadkov.
- V profile PSPad sú Zväčšiť a Zmenšiť odsadenie na Ctrl+Shift+I a Ctrl+Shift+U.

## [edit.newline] Nový riadok
commands: nks.edit.newline
1. Enter založí nový riadok s odsadením predchádzajúceho, vo formáte konca riadka dokumentu.
2. Ak je kurzor v komentári, nový riadok komentár založí znova (nastavenie Pokračovať v komentári).
- V dokumente len na čítanie Enter nič nezapíše. Pri veľkom súbore v stránkovanom režime funguje Enter ako písanie (téma Veľké súbory (stránkovaný režim)).

## [edit.case] Veľkosť písmen
commands: nks.edit.upperCase, nks.edit.lowerCase
1. Vyberte text.
2. Ctrl+K a potom Ctrl+U zmení písmená na veľké, Ctrl+K a potom Ctrl+L na malé.
- Bez výberu sú príkazy stlmené. Sú aj v ponuke Úpravy.

## [edit.clipboardHistory] História schránky
commands: nks.edit.clipboardHistory, nks.edit.pasteKeepCaret
1. Stlačte Ctrl+Shift+V (ponuka Úpravy, Schránka, História schránky). Zoznam ukáže naposledy skopírované alebo vystrihnuté texty, najnovší prvý, s náhľadom označenej položky.
2. Písaním zoznam zúžite, šípkami vyberiete text a stlačíte Enter.
- Text sa vloží ako pri Ctrl+V: pri viacerých kurzoroch do každého kurzora (jeden riadok na kurzor, keď sa počet riadkov rovná počtu kurzorov), ako jeden krok späť. Funguje aj v stránkovanom režime.
- História drží toľko textov, koľko hovorí nastavenie Veľkosť histórie schránky. Je len v pamäti a po zatvorení programu sa zabudne. Text dlhší ako 1 048 576 znakov sa neukladá.
- Vložiť bez posunu kurzora (ponuka Úpravy, Schránka) vloží text zo schránky a kurzor nechá tam, kde bol, pred novým textom. V blokovom výbere sa kurzor vráti do ľavého horného rohu.
- Vloženie nefunguje v dokumente len na čítanie; Vložiť bez posunu kurzora nefunguje ani v stránkovanom režime (téma Veľké súbory).

## [edit.specialPaste] Vložiť ako HTML a zo súboru
commands: nks.edit.pasteAsHtml, nks.edit.insertFromFile
1. Dajte kurzor tam, kam má text prísť. Pri Vložiť ako HTML najprv skopírujte formátovaný text v prehliadači alebo textovom editore.
2. Zvoľte Úpravy, Schránka, Vložiť ako HTML, alebo Úpravy, Vkladanie, Vložiť zo súboru. Vložiť zo súboru vás požiada o výber súboru.
3. Text sa vloží do každého kurzora jedným krokom Späť; Ctrl+Z ho vráti.
- Vložiť ako HTML (Úpravy, Schránka) vloží zdrojový kód HTML, ktorý do schránky uložil prehliadač alebo textový editor pri kopírovaní formátovaného textu. Vloží sa ako text, rovnako ako pri Ctrl+V, ako jeden krok späť. Keď v schránke HTML nie je, povie to stavový riadok.
- Vložiť zo súboru (Úpravy, Vkladanie) vloží text vybraného súboru do každého kurzora ako jeden krok späť. Kódovanie súboru sa rozpozná ako pri otvorení a konce riadkov sa prevedú na konce riadkov dokumentu. Súbor väčší ako 16 MiB sa nevloží.
- Oba príkazy nefungujú v dokumente len na čítanie ani v stránkovanom režime (téma Veľké súbory).
- V schránke nie je HTML. Skopírujte text z prehliadača alebo textového editora, ktorý HTML do schránky ukladá. Nič sa nevložilo.
- Súbor názov je väčší než hranica bajtov a nevložil sa. Hranica je 16 MiB; nič sa nevložilo. Vložte menší súbor, alebo veľký otvorte v samostatnej karte.

## [edit.insertLines] Vloženie do riadkov
commands: nks.edit.insertIntoLines
Príkaz zapíše text, čísla alebo odrážky do riadkov výberu, alebo do všetkých riadkov, keď je len kurzor.
1. Zvoľte Úpravy, Riadky, Vložiť do riadkov. Náhľad ukáže prvé riadky, ako budú vyzerať.
2. Zvoľte Text, Čísla alebo Odrážky a kam písať: začiatok každého riadka, koniec každého riadka, pred stĺpec, alebo do každého kurzora.
3. Stlačte OK. Výsledok je jeden krok späť.
- Čísla: Prvé číslo, Počet číslic (číslo sa zľava doplní nulami na túto šírku) a Oddeľovač, ktorý leží medzi číslom a textom riadka (na začiatku riadka za číslom, na konci pred číslom). Do každého kurzora sa zapíše len číslo, takže tri kurzory dostanú 1, 2 a 3.
- Začiatok každého riadka píše na začiatok riadka; Preskočiť odsadenie píše pred prvý viditeľný znak. Pred stĺpec počíta znaky od 1 a kratší riadok dostane text na koniec. Preskočiť prázdne riadky preskočí aj riadky len z medzier a tie nespotrebujú číslo.
- Konce riadkov dokumentu sa nemenia. Nefunguje v dokumente len na čítanie ani v stránkovanom režime (téma Veľké súbory).
- Opakovať posledný príkaz ho spustí znova s rovnakou voľbou. V profile PSPad je to Alt+I.

## [edit.sort] Zoradenie riadkov
commands: nks.edit.sortLines
1. Vyberte riadky (alebo dajte kurzor kamkoľvek, aby sa zoradili všetky) a zvoľte Úpravy, Riadky, Zoradiť riadky.
2. Zvoľte vzostupne alebo zostupne, či záleží na veľkosti písmen, či odstrániť duplicitné riadky a podľa čoho porovnávať. Náhľad ukáže prvé riadky výsledku.
3. Stlačte OK. Výsledok je jeden krok späť a zoradené riadky zostanú vybrané.
- Kód znakov radí podľa kódu znakov. Jazykové pravidlá použijú pravidlá jazyka zadaného značkou, napríklad cs-CZ, alebo šestnástkovým číslom, napríklad 0405 (prázdne znamená bez jazyka). Číslo na začiatku číta číslo, ktorým riadok začína; riadky bez čísla sú prvé.
- Od stĺpca a Po stĺpec porovnajú len tú časť každého riadka (0 znamená celý riadok).
- Odstránenie duplicít porovnáva celé riadky a nechá prvý z nich.
- Viac výberov sa radí každý zvlášť. Konce riadkov sa nemenia. Nefunguje v dokumente len na čítanie ani v stránkovanom režime.

## [search.selectLines] Výber riadkov podľa rozsahu
commands: nks.search.selectLinesByRange
1. V palete príkazov zvoľte Vybrať riadky podľa rozsahu.
2. Napíšte čísla riadkov a rozsahy, napríklad 10-20, 40-50, oddelené čiarkami, bodkočiarkami alebo medzerami. Riadok pod poľom hovorí, koľko výberov vznikne.
3. Stlačte OK. Každý rozsah sa stane vlastným výberom s vlastným kurzorom a Kopírovať potom skopíruje riadky všetkých rozsahov.
- Rozsahy, ktoré sa prekrývajú alebo na seba nadväzujú, sa spoja. Čísla riadkov začínajú od 1; riadky za koncom dokumentu sa ignorujú.
- Opakovať posledný príkaz vyberie rovnaké riadky znova.
- Nefunguje v stránkovanom režime.

## [format.block] Zarovnanie a zalomenie riadkov
commands: nks.edit.reformatParagraph, nks.edit.reformatShortLines, nks.edit.justifyLeft, nks.edit.justifyRight, nks.edit.justifyCenter, nks.edit.justifyBlock
Tieto príkazy sú v ponuke Formát. Pôsobia na vybrané riadky, alebo na všetky riadky, keď je len kurzor (Preformátovať odsek: na odsek s kurzorom). Každý je jeden krok späť.
1. Označte riadky, ktoré chcete zmeniť. Ak je len kurzor, príkazy pôsobia na všetky riadky; Preformátovať odsek pôsobí na odsek s kurzorom.
2. Zvoľte Formát a potom Preformátovať odsek, Zarovnať riadky vľavo, Zarovnať riadky vpravo, Vycentrovať riadky alebo Zarovnať riadky do bloku. Preformátovať odsek (koniec pri krátkom riadku) je v palete príkazov.
3. Riadky sa zmenia jedným krokom Späť; Ctrl+Z ho vráti.
- Preformátovať odsek zalomí text na stĺpci z nastavenia Stĺpec pravého okraja, spojí riadky odseku a odstráni nadbytočné medzery. Odseky oddeľuje prázdny riadok a každý riadok odseku dostane odsadenie prvého riadka. Keď nie je pravý okraj nastavený, povie to stavový riadok.
- Preformátovať odsek (koniec pri krátkom riadku) robí to isté, ale odsek končí aj za riadkom kratším ako polovica pravého okraja, takže sa nespojí s ďalším riadkom. Hodí sa pre text bez prázdnych riadkov medzi odsekmi.
- Zarovnať riadky vľavo odstráni medzery na začiatku a na konci riadkov.
- Zarovnať riadky vpravo a Vycentrovať riadky zarovnajú na šírku najdlhšieho riadka.
- Zarovnať riadky do bloku rozšíri medzery medzi slovami, kým nie je každý riadok taký široký ako najdlhší; riadok s jedným slovom zostane.
- V profile PSPad je Zarovnať riadky vľavo na Ctrl+Alt+šípka vľavo a Zarovnať riadky vpravo na Ctrl+Alt+šípka vpravo.
- Nefungujú v dokumente len na čítanie ani v stránkovanom režime.
- Najprv nastavte stĺpec pravého okraja v nastaveniach; odsek sa zalomí na tomto stĺpci. Oba príkazy Preformátovať potrebujú nastavenie Stĺpec pravého okraja.

## [edit.insertSmall] Dátum, GUID a opakovanie
commands: nks.edit.insertDateTime, nks.edit.insertGuid, nks.edit.repeatLast
1. Dajte kurzor tam, kam má text prísť; kurzorov môže byť viac.
2. Zvoľte Úpravy, Vkladanie a potom Vložiť dátum a čas alebo Vložiť GUID. Opakovať posledný príkaz je v palete príkazov.
3. Text sa vloží do každého kurzora jedným krokom Späť; Ctrl+Z ho vráti.
- Vložiť dátum a čas zapíše aktuálny dátum a čas do každého kurzora vo formáte z nastavenia Formát dátumu a času (vlastný formát .NET, napríklad yyyy-MM-dd HH:mm; názvy mesiacov a dní podľa jazyka rozhrania). Výber sa nahradí. V profile PSPad je to Alt+D.
- Vložiť GUID zapíše nový GUID do každého kurzora, každý iný: malými písmenami, s pomlčkami, bez zložených zátvoriek.
- Opakovať posledný príkaz spustí znova posledný príkaz, ktorý menil text: Odstrániť riadok, Duplikovať riadok, Presunúť riadok, Spojiť riadky, Zväčšiť odsadenie, Zmenšiť odsadenie, zmena veľkosti písmen, Zakomentovať / odkomentovať, Vložiť do riadkov, Zoradiť riadky, Preformátovať odsek a príkazy zarovnania, Vložiť dátum a čas, Vložiť GUID. Príkaz s dialógom sa zopakuje s voľbou z posledného spustenia, bez pýtania. V profile PSPad je to Alt+Q.
- Nefungujú v dokumente len na čítanie ani v stránkovanom režime.
- Formát dátumu a času nie je platný: dôvod. Nič sa nevložilo. Opravte nastavenie Formát dátumu a času: musí to byť vlastný formát .NET, napríklad yyyy-MM-dd HH:mm.

## [edit.macro] Makrá
commands: nks.macro.record, nks.macro.stop, nks.macro.playLast, nks.macro.save, nks.macro.run, nks.edit.cursorLeft, nks.edit.cursorLeftSelect, nks.edit.cursorRight, nks.edit.cursorRightSelect, nks.edit.cursorWordLeft, nks.edit.cursorWordLeftSelect, nks.edit.cursorWordRight, nks.edit.cursorWordRightSelect, nks.edit.cursorUp, nks.edit.cursorUpSelect, nks.edit.cursorDown, nks.edit.cursorDownSelect, nks.edit.cursorLineStart, nks.edit.cursorLineStartSelect, nks.edit.cursorLineEnd, nks.edit.cursorLineEndSelect, nks.edit.cursorDocumentStart, nks.edit.cursorDocumentStartSelect, nks.edit.cursorDocumentEnd, nks.edit.cursorDocumentEndSelect, nks.edit.cursorPageUp, nks.edit.cursorPageUpSelect, nks.edit.cursorPageDown, nks.edit.cursorPageDownSelect, nks.edit.deleteLeft, nks.edit.deleteRight, nks.edit.deleteWordLeft, nks.edit.deleteWordRight, nks.macro.rename, nks.macro.delete
1. Nástroje, Makrá, Nahrať makro, spustí nahrávanie. Pracujte príkazmi a písaním. Nástroje, Makrá, Zastaviť nahrávanie makra, ho ukončí.
2. Nástroje, Makrá, Prehrať posledné makro, ho znova prehrá nad aktuálnymi výbermi a kurzormi.
3. Nástroje, Makrá, Uložiť posledné makro ako, ho uloží pod názvom do priečinka macros v profile. Nástroje, Makrá, Spustiť uložené makro, ukáže uložené makrá a prehrá vybrané.
4. Premenovať uložené makro (paleta príkazov) ukáže uložené makrá a vybrané premenuje; názov, ktorý už má iné makro, sa odmietne. Zmazať uložené makro (paleta príkazov) sa opýta a vybrané zmaže natálo.
- Makro si pamätá príkazy, nie klávesy: Duplikovať riadok, veľkosť písmen, Pridať ďalší výskyt a podobné, Vystrihnúť, Kopírovať, Vložiť, a napísaný text. Pri viacerých kurzoroch urobí to isté ako ručný postup.
- Pri nahrávaní sa ako príkazy zaznamenajú aj šípky, Home, End, Ctrl+Home, Ctrl+End, Ctrl so šípkami (so Shiftom aj bez), Page Up, Page Down (so Shiftom aj bez), Backspace a Delete. Posúvajú a mažú pri všetkých kurzoroch, okrem Page Up a Page Down: tie posúvajú jeden kurzor, ako klávesy bez makra. Stránka je toľko riadkov, koľko editor ukazuje pri prehratí makra, takže makro s Page Down sa v menšom okne posunie menej.
- Nájsť ďalšie a Nájsť predchádzajúce (F3, Shift+F3, Enter v lište hľadania) si s krokom uložia hľadaný text z lišty hľadania, takže makro nájde ten istý text aj pri neskoršom prehratí. Lištu hľadania otvorte a hľadaný text napíšte pred začiatkom nahrávania; bez hľadaného textu sa krok nenahrá.
- Nahradiť a Všetko v lište nahrádzania (príkazy Nahradiť ďalšie a Nahradiť všetko) si s krokom uložia celu lištu: hľadaný text, prepínače a náhradu. Makro pred krokom lištu nastaví na tieto hodnoty, takže výsledok nezávisí od toho, čo lišta ukazovala predtým. So zapnutým Výberom krok pracuje s výberom, ktorý makro má v okamihu kroku. Bez hľadaného textu sa krok nenahrá.
- Prehratie je jeden krok Späť. Keď krok neprebehne, makro sa tam zastaví a stavový riadok krok pomenuje; čo prebehlo predtým, zostáva jedným krokom Späť.
- Pri nahrávaní sa príkaz, ktorý makro nemôže prehrať, odmietne a stavový riadok to povie: všetko s dialógom, príkazy so súbormi, otvorenie lišty hľadania. Nahrávanie pokračuje. Kliknutia myšou sa nenahrávajú.
- Prehratie potrebuje upraviteľný textový dokument. Import makier PSPadu nie je k dispozícii.
- Predvolené skratky: Ctrl+K Ctrl+R nahráva, Ctrl+K Ctrl+Shift+R zastaví, Ctrl+K Ctrl+P prehrá posledné makro; na macOS ⌘ namiesto Ctrl. Vaše vlastné skratky v nastaveniach majú prednosť.
- Súbor uloženého makra väčší ako 1 MB sa nečíta; zoznam ho ohlási ako poškodený.

## [edit.json] Formátovanie JSON
commands: nks.edit.formatJson, nks.edit.previewFormatJson, nks.edit.minifyJson, nks.edit.sortJsonKeys, nks.edit.fixJsonCommas
1. Označte text JSON, alebo neoznačujte nič a príkaz sa vykoná nad celým dokumentom.
2. Ponuka Formát, Formátovať kód a dáta, Formátovať JSON, naformátuje označené časti (každý výber) alebo celý dokument. Všetky časti sú jeden krok Späť; text mimo nich zostane bajt po bajte rovnaký, vrátane koncov riadkov a kódovania.
3. Náhľad formátovania JSON ukáže zmenu najprv ako návrh. Použite ho z lišty nad editorom, alebo ho zahoďte.
4. Zbaliť JSON zapíše hodnotu na jeden riadok bez medzier a odstráni komentáre. Zoradiť kľúče JSON zoradí členy každého objektu podľa názvu (komentár sa presunie so svojím členom) a text rozvrhne ako Formátovať JSON. Odstrániť čiarky na konci JSON odstráni iba čiarky pred zatváracou zátvorkou a nič iné nezmení.
- Komentáre a čiarky na konci patria do súborov JSONC (.jsonc, tsconfig.json a podobné). Formátovať JSON aj Zoradiť kľúče JSON ich tam zachovajú. V bežnom súbore JSON sa ohlásia ako chyby; čiarky opraví Odstrániť čiarky na konci JSON.
- Chyba syntaxe sa ohlási s riadkom a stĺpcom v dokumente a nič sa nezmení. Text väčší ako limit alebo vnorený hlbšie ako limit sa odmietne so správou.
- Výber bez zalomenia riadku prevezme koniec riadku, ktorý má väčšina riadkov súboru.
- Ak sa dokument po spustení príkazu zmenil, príkaz sa zastaví a vyzve vás na opätovné spustenie.

## [tools.stats] Štatistika dokumentu a hashe
commands: nks.tools.statistics, nks.tools.hash, nks.tools.hashCopy, nks.tools.hashCompare
1. Ponuka Nástroje, Text a výpočty, Štatistika dokumentu, spočíta bajty, znaky, slová, riadky a najdlhší riadok celého dokumentu, alebo označených častí dokopy, a vypíše najčastejšie znaky a slová.
2. Ponuka Nástroje, Text a výpočty, Vypočítať hash, sa opýta na algoritmus a vypočíta hash surových bajtov celého súboru alebo každej označenej časti. Zoznam je rovnaký ako v téme Hex: kontrolné súčty a hashe (každé CRC, Adler-32, súčty, xxHash32, xxHash64, XXH3, MD5, SHA-1, SHA-2). Výsledok sa ukáže v rovnakom dialógu ako kontrolné súčty hexového zobrazenia: hodnoty, po jednej pre každú označenú časť, s tlačidlami Kopírovať (všetky hodnoty, každá na riadku) a Porovnať, ktoré sa opýta na vloženú hodnotu a pri každej časti povie, či sa zhoduje, koľkokrát chcete. Vypočítať hash a skopírovať dá hash do schránky bez dialógu. Porovnať hash s vloženým sa opýta na hash a povie, či sa zhoduje; medzery, dvojbodky, 0x a veľkosť písmen nevadia. CRC-32, MD5, SHA-1, SHA-256, SHA-384 a SHA-512 sa poznajú podľa dĺžky vloženého hashu, pri inej dĺžke algoritmus vyberiete.
- Oba príkazy čítajú dokument po blokoch a vy môžete ďalej pracovať, ukazujú priebeh a dajú sa zrušiť. Žiadny nedrží celý súbor v pamäti, takže fungujú na súboroch ľubovoľnej veľkosti, aj v stránkovanom a hex zobrazení.
- Zrušená štatistika sa ukáže ako neúplná s počtom spočítaných bajtov. Zrušený hash výsledok nemá.
- Štatistika aj hash platia pre dokument, aký bol pri spustení príkazu; úpravy počas výpočtu ich nemenia.
- Slovo je súvislý rad písmen a číslic; slová sa počítajú malými písmenami. Zoznam slov drží obmedzený počet rôznych slov a povie, keď je plný. Viac označených častí sa počíta ako jeden text.

## [tools.calculate] Výpočet bloku, výrazy a číselné sústavy
commands: nks.tools.calculateBlock, nks.tools.evaluateExpression, nks.tools.insertExpression, nks.tools.convertBase
1. Vypočítať označený blok sčíta čísla v označení (blokové označenie, stĺpec čísel) a ukáže počet, súčet, najmenšie, najväčšie a priemer.
2. Vyhodnotiť výraz sa opýta na výraz, predvyplní označený text alebo riadok s kurzorom a ukáže výsledok. Vložiť výsledok výrazu zapíše " = výsledok" za označenie alebo riadok ako jeden krok späť, s desatinnou bodkou bez ohľadu na jazyk. Rozumie + - * / ^ ( ), MOD a funkciám ABS, ATAN, COS, EXP, LN, ROUND, SIN, SQRT, SQR a TRUNC. Čísla sa píšu s bodkou. Čokoľvek iné, napríklad volanie príkazu systému, sa odmietne a nič sa nespustí.
3. Previesť číselnú sústavu sa opýta na celé číslo, desiatkovo, s predponou 0x, 0b či 0o, alebo rímsky, a ukáže ho desiatkovo, šestnástkovo, osmičkovo, dvojkovo, ako rímske číslo (1 až 3999) a ako dátum, ktorým je pri čítaní ako milisekundy od 1. 1. 1970.
- Program pozná, ako sú čísla v označení zapísané (čeština a slovenčina: 1 234,50, nemčina: 1.234,50, angličtina: 1,234.50). Keď vyhovuje viac zápisov, napríklad 1,234, vezme ten z jazyka programu. Výsledky sa ukážu vo formáte jazyka programu. Zmena jazyka dokument nezmení.
- Text v označení, ktorý nie je číslo, sa preskočí a spočíta. Prevod čísel funguje pre hodnoty od -9223372036854775808 do 18446744073709551615.
- Mocnina berie len kladný základ. Výpočet používa čísla s dvojitou presnosťou.

## [tools.colors] Farby
commands: nks.tools.pickColor, nks.tools.colorToHex, nks.tools.colorToRgb, nks.tools.colorToHsl, nks.tools.colorToOklch
1. V súboroch CSS, HTML, XML, JavaScript, TypeScript, PHP, Razor a Latte má každá hodnota farby (`#ff8800`, `rgb()`, `hsl()`, `oklch()`) pred sebou malú vzorku svojej farby. Vzorka nezaberá žiadny znak dokumentu.
2. Kliknite na vzorku, alebo dajte kurzor na hodnotu a zvoľte Nástroje, Farby, Vybrať farbu pri kurzore. Otvorí sa výber: posuvníky pre odtieň, sýtosť, svetlosť a krytie a pole s hodnotou, ktoré prijme aj farbu v inom zápise. Kliknutie mimo výberu zapíše farbu cez hodnotu v zápise, aký mala, ako jeden krok späť; Esc výber zavrie bez zmeny.
3. Nástroje, Farby, Previesť farbu na HEX, RGB, HSL alebo oklch prepíše hodnotu farby pri kurzore, alebo všetky v označení, do zvoleného zápisu. Farba zostane rovnaká osembitová farba; oklch sa píše na päť desatinných miest pri svetlosti a sýtosti a na dve pri odtieni.
- Farba mimo rozsahu sRGB sa do neho orezá. Krytie sa zachová, ako `/ alfa` alebo ako posledné dve hexadecimálne číslice.
- Text, ktorý len vyzerá ako farba, napríklad `rgb(var(--c))`, entita HTML `&#123;` alebo `#12345`, sa nechá byť.
- Súbor väčší než limit pluginu sa neprevádza; správa to povie.

## [tools.markdown] Náhľad Markdownu, tabuľky a obsah
commands: nks.tools.markdownPreview, nks.tools.markdownOutline, nks.tools.markdownFormatTable, nks.tools.markdownUpdateToc, nks.tools.markdownRepairTable, nks.markdown.nextCell, nks.markdown.previousCell, nks.markdown.newRow
1. Zobraziť, Náhľad Markdownu alebo HTML otvorí pod editorom panel náhľadu s aktuálnym súborom. Panel sleduje písanie: prekreslí sa chvíľu po poslednom klávese. Editor a panel sa posúvajú spoločne: keď posuniete jedno, druhé ide za ním.
2. Markdown sa ukáže ako stránka: nadpisy, zoznamy, citácie, kód, zvýraznenie a tabuľky s bunkami (dvojbodky v riadku pomlčiek určujú zarovnanie stĺpca). Blok kódu označený `mermaid` sa nakreslí ako vývojový diagram.
3. Súbor HTML sa ukáže tiež ako stránka, ale rozumie sa iba malej časti HTML: nadpisom, odsekom, zoznamom, tabuľkám, predformátovanému textu, kódu, odkazom, obrázkom a zvýrazneniu. Každá iná značka, každý komentár a všetko vnútri `script` a `style` sa ukáže ako text, ktorým je. Nič z toho súboru sa nespúšťa.
4. Zobraziť osnovu Markdownu otvorí panel Register so stromom nadpisov súboru (pozri Markdown: čítanie, úpravy a zdroj). Klik, alebo Enter na nadpise, presunie kurzor v editore na jeho riadok.
5. Nástroje, Markdown, Zarovnať tabuľku v Markdowne prepíše tabuľku pod kurzorom tak, aby mal každý stĺpec šírku najširšej bunky. Značky `:--`, `:-:` a `--:` zostanú a kratší riadok sa doplní prázdnymi bunkami. Späť to vráti jedným krokom.
6. Nástroje, Markdown, Aktualizovať obsah Markdownu zapíše odkazy na nadpisy medzi riadky `<!-- TOC -->` a `<!-- /TOC -->`. Mení sa iba text medzi nimi. Keď tam nie sú, pridajú sa na miesto kurzora. Kotvy sú malými písmenami, medzery sa menia na pomlčky a opakovaný nadpis dostane `-1`, `-2`.
7. V tabuľke Tab vyberie ďalšiu bunku a Shift+Tab predchádzajúcu; stĺpce sa pri tom zarovnajú. Tab v poslednej bunke pridá riadok. Mimo tabuľky obe klávesy fungujú ako predtým. Každý presun vráti Späť jedným krokom.
8. V tabuľke Shift+Enter pridá pod riadok s kurzorom prázdny riadok so správnym počtom buniek. Nástroje, Markdown, Opraviť tabuľku v Markdowne opraví rozbitú tabuľku: doplní chýbajúci riadok pomlčiek, doplní kratšie riadky, ponechá dvojbodky a zarovná stĺpce.
- Obrázok sa kreslí z adresy `data:` s obrázkom PNG, JPEG, GIF, BMP alebo WebP, z obrázka, ktorý priložil plugin (`preview:name`), a v náhľade vášho vlastného súboru zo súboru vedľa neho: z relatívnej cesty, ktorá zostáva v priečinku súboru. SVG, cesta mimo priečinka, súbor väčší než limit a obrázok s príliš mnohými bodmi sa ukážu ako poznámka s popisom.
- Obrázok z webu sa nenačíta, kým nepovolíte jeho server. Náhľad ukáže tlačidlo; po stlačení sa raz opýta na server a povolenie platí do zatvorenia okna. Požiadavka ide cez sieťové nastavenia Textidy vrátane proxy, presmerovania sa nesledujú a neúspešný obrázok sa po čase skúsi znova.
- Odkaz na web alebo e-mail sa najprv potvrdzuje; iný odkaz, napríklad `file:` alebo `javascript:`, je iba text.
- Mermaid: vývojové diagramy (`graph` alebo `flowchart`, smer TD, TB, BT, LR alebo RL) s uzlami ako `A[text]`, `A(text)`, `A{text}` alebo `A((text))` a spojeniami `-->`, `---`, `-.->` alebo `==>`, aj s popiskom, sa kreslia. Podgraf alebo iný druh diagramu sa ukáže ako zdroj. Čítačka obrazovky číta uzly a spojenia ako názov diagramu.
- Súbor dlhší než limit náhľadu sa nekreslí; stavový riadok to oznámi. Esc alebo Zavrieť náhľad ukončí. F6 presunie zameranie do náhľadu; šípky, Page Up, Page Down, Home a End ním posúvajú a Tab dosiahne na jeho odkazy a tlačidlá.
- V osnove sú iba nadpisy písané cez `#`. Šírka bunky tabuľky je šírka na obrazovke: široké východoázijské znaky sa počítajú za dva stĺpce. Zvislá čiara v bunke sa píše `\|` alebo musí byť v úryvku kódu.

## [view.markdownModes] Markdown: čítanie, úpravy a zdroj
commands: nks.view.cycleMode, nks.view.modeRead, nks.view.modeEdit, nks.view.modeSource, nks.view.toggleHeadingsPanel
V súbore Markdown (.md, .markdown) zobrazí Čítanie stránku na celej karte, Úpravy zobrazia zdroj aj náhľad a Zdroj iba text. V úzkom paneli sa náhľad presunie pod zdroj. Mapa súboru sa pri nedostatku miesta dočasne skryje. Tlačidlo Hex na lište nad dokumentom zobrazí bajty súboru. Do hexu a späť sa dostanete aj cez Ctrl+K a potom Ctrl+H.
1. Súbor Markdown sa otvorí v čítaní. Nastavenie Predvolený režim Markdownu (Nastavenia, Súbory) vyberie čítanie, úpravy alebo zdroj pre súbory otvorené odvtedy.
2. Stlačte tlačidlo v lište, použite Zobraziť, Režim zobrazenia, Markdown: čítanie, úpravy alebo zdroj, alebo stlačte Ctrl+K a potom Ctrl+V (Zobraziť, Režim zobrazenia, Prepnúť režim zobrazenia), čo prejde na ďalší režim: čítanie, úpravy, zdroj a zase čítanie. Stavový riadok aj čítačka obrazovky povedia, ktorý režim je zapnutý.
3. V úpravách sa stránka prekreslí chvíľu po poslednej klávese a posúva sa spolu s editorom; kreslí aj neuložené zmeny. Čítanie aj úpravy kreslia rovnakým bezpečným rendererom ako náhľad: nespustí sa žiadny skript a z webu sa nič nenačíta bez vášho súhlasu.
4. Zmena režimu drží miesto: stránka aj editor sa posunú na rovnaký riadok a po návrate do editora sa vráti kurzor a výber. Okno si režim súboru pamätá, kým sa nezatvorí.
- Súbor dlhší než limit náhľadu alebo otvorený ako veľký súbor sa otvorí ako zdroj a stavový riadok to povie; lišta potom neponúka čítanie ani úpravy.
- V čítaní presunie F6 fokus na stránku. Šípky, Page Up, Page Down, Home a End ju posúvajú. Kliknite pravým tlačidlom na blok a zvoľte Upraviť blok alebo stlačte F2 v danom bloku. Upravte jeho zdroj. Po potvrdení zmeny sa otvoria Úpravy. Zmenu môžete vrátiť príkazom Späť.
- Text stránky sa dá vyberať myšou ako na webe: ťahaním cez odseky, zoznamy, kód aj bunky tabuliek. Shift+klik výber rozšíri, dvojklik vyberie slovo a trojklik odsek; pri ťahaní za okraj sa stránka posúva. Ctrl+A vyberie všetko, Ctrl+C skopíruje text (bunky tabuľky oddelí tabulátor) a Ctrl+Shift+C alebo Kopírovať ako Markdown v miestnej ponuke skopíruje zodpovedajúcu časť zdroja. Tab prechádza medzi odkazmi a Enter odkaz otvorí. Dlhý riadok kódu sa nezalamuje, posúva sa Shift+kolieskom.
- Zobraziť, Panely, Register nadpisov (alebo Zobraziť osnovu Markdownu v palete príkazov, kláves Alt+8) otvorí vedľa dokumentu panel so stromom nadpisov H1 až H6. Zostáva otvorený v čítaní, úpravách aj zdroji, nadpis miesta, kde stojíte, je tučne, kliknutie alebo Enter nadpis ukáže hore v editore či na stránke a po písaní sa strom chvíľu po poslednej klávese obnoví. Tlačidlá 1 až 6 ukážu nadpisy do zvolenej úrovne a hlbšie zbalia, pole hore nechá len nadpisy, ktoré obsahujú zadaný text. Panel sa dá presunúť a skryť ako ostatné panely.
- Ctrl+K a potom Ctrl+V v súbore v hexe prejde do čítania. Príkazy Markdownu v ponuke Nástroje potrebujú editor, použite pre ne úpravy alebo zdroj.
- V režime Úpravy alebo Zdroj napíšte / na prázdny riadok. Šípkami vyberte blok a potvrďte ho klávesom Enter. Esc ponechá lomku. Na formátovanie vyberte text na jednom riadku myšou alebo po výbere stlačte Alt+Enter.

## [view.image] Obrázky
commands: nks.view.modeImage, nks.view.modeText
Súbor PNG, JPEG, GIF, BMP, WebP alebo ICO, ktorý sa spozná podľa prvých bajtov a nie podľa názvu, sa otvorí ako obrázok. Súbor SVG je text a má vlastný náhľad, pozri SVG: náhľad, úpravy a kód. Obrázok sa len prezerá; nič v ňom nejde upravovať.
1. Obrázok je prispôsobený karte. Kláves 0 ho znova prispôsobí, 1 ho ukáže v pôvodnej veľkosti, plus a mínus približujú a odďaľujú a šípky, Page Up, Page Down, Home a End ním posúvajú. Ctrl+koliesko približuje okolo ukazovateľa, ťahanie myšou obrázok posúva a to isté robia príkazy Zobraziť, Lupa, Priblížiť, Oddialiť a Pôvodná veľkosť; Pôvodná veľkosť obrázok prispôsobí karte.
2. Lišta nad obrázkom ponúka Zobraziť ako obrázok, Zobraziť ako text a Zobraziť ako hex. Paleta príkazov ponúka Zobraziť ako obrázok a Zobraziť obrázok ako text, Ctrl+K a potom Ctrl+V (Zobraziť, Režim zobrazenia, Prepnúť režim zobrazenia) prejde na ďalší režim a Ctrl+K a potom Ctrl+H prepína hex. Súbor sa nečíta znova, takže sa k obrázku môžete kedykoľvek vrátiť.
3. Stavový riadok ukazuje formát, rozmery v bodoch, veľkosť súboru a priblíženie. Čítačka obrazovky prečíta to isté pri otvorení obrázka a pri zmene priblíženia a lišta pomenuje zapnutý režim.
4. Nastavenie Súbory obrázkov (Nastavenia, Súbory) rozhoduje, či sa súbor obrázka otvorí ako obrázok, ako text alebo v hexe. Lišta je v každom prípade.
- Kde je obrázok priehľadný, presvitá šachovnica. Animovaný GIF ukáže len prvé políčko.
- Súbor väčší než limit prehliadača, obrázok s viac bodmi než je jeho limit, poškodený súbor a súbor, ktorý nie je obrázok, ukážu namiesto obrázka hlášku a lišta ponúkne text a hex. Editor nepadne a body takého súboru sa nevytvoria.
- Keď sa súbor na disku zmení, obrázok sa hneď načíta znova. Keď sa súbor zmaže, objaví sa obvyklá lišta chýbajúceho súboru.
- Bajty, ktoré zmeníte v hexe, obrázok ukáže po návrate, či sú uložené, alebo nie.

## [view.svg] SVG: náhľad, úpravy a kód
commands: nks.view.modeSvgPreview, nks.view.modeSvgEdit, nks.view.modeSvgCode
Súbor SVG (súbor s príponou `.svg`) sa otvorí ako kód s vykresleným obrázkom vedľa. Obrázok sa kreslí z textu v editore, takže ukazuje aj neuložené zmeny, a chvíľu po dopísaní sa nakreslí znova.
1. Na lište nad dokumentom zvoľte Náhľad pre obrázok na celej karte, Úpravy pre editor s obrázkom vedľa alebo Kód pre samotný text. Ctrl+K a potom Ctrl+V strieda tieto tri režimy. Tlačidlo Hex alebo Ctrl+K a potom Ctrl+H zobrazí bajty súboru. Okno si režim pamätá až do zatvorenia. V palete príkazov môžete zvoliť SVG: náhľad, SVG: úpravy alebo SVG: kód. Karta obnovená po spustení sa otvorí v režime Kód. Obrázok sa vykreslí po prepnutí režimu.
2. V obrázku kláves 0 obrázok prispôsobí karte, 1 ho ukáže v pôvodnej veľkosti, plus a mínus približujú a odďaľujú a šípky, Page Up, Page Down, Home a End ním posúvajú. Ctrl+koliesko približuje okolo ukazovateľa a ťahanie myšou obrázok posúva. Obrázok sa pre každé priblíženie nakreslí znova, takže zostáva ostrý. V Náhľade na obrázok pôsobia aj príkazy Zobraziť, Lupa, Priblížiť, Oddialiť a Pôvodná veľkosť.
3. V Náhľade stavový riadok ukazuje rozmery v bodoch, veľkosť súboru a priblíženie. Čítačka obrazovky prečíta režim, keď sa zmení, a v Náhľade aj v Úpravách obrázok, keď sa objaví, hlášku, keď sa nedá nakresliť, a priblíženie, keď sa zmení.
- Kreslenie nikdy neopustí dokument. Kreslia sa len prvky a atribúty, ktoré niečo kreslia; skripty, atribúty udalostí, animácie, vložený cudzí obsah a písma SVG sa zahodia a obrázok, štýl, písmo ani prvok z webu alebo z iného súboru sa nesťahuje ani nečíta. Odkazy vnútri dokumentu (`#id`) a vložené obrázky (`data:` s PNG, JPEG, GIF, BMP alebo WebP) sa kreslia.
- Text, ktorý nie je platné XML, ukáže namiesto obrázka hlášku s riadkom a stĺpcom chyby a kód zostáva v režimoch Kód a Úpravy. Hlášku ukáže aj obrázok, ktorý je vnorený príliš hlboko, odkazuje sám na seba, dá kresleniu príliš veľa práce (veľa odkazov, vzorov, textov alebo krokov filtra) alebo má viac bodov či dlhšiu stranu, než je limit.
- Súbor príliš veľký na náhľad sa otvorí ako kód s hláškou. Kde je obrázok priehľadný, presvitá šachovnica. Animácie sa neprehrávajú. Zo štýlov platia vlastnosti vzhľadu pod selektormi z názvov prvkov, tried a id; pravidlá so zavináčom (`@media`, `@import`), pseudotriedy, `var()` a štýl so spätnou lomkou sa ignorujú.

## [tools.keys] Cesty kľúčov v YAML a JSON
commands: nks.tools.copyKeyPath, nks.tools.showKeys, nks.tools.goToKey, nks.tools.compareKeys
1. V súbore YAML alebo JSON ukazuje stavový riadok cestu kľúča pod kurzorom, napríklad `cs.app.title`. Položky zoznamu sa píšu `items[0]` a kľúč s bodkou alebo zátvorkou sa píše `["a.b"]`. Cesta sa číta pre revíziu a kurzor, pre ktoré sa pýtalo: keď medzitým píšete alebo kurzor presuniete, odpoveď sa zahodí.
2. Nástroje, Dáta a schémy, Kopírovať cestu kľúča dá cestu do schránky.
3. Nástroje, Dáta a schémy, Prejsť na kľúč (alebo `@` v Prejsť na čokoľvek) vypíše kľúče súboru podľa cesty; Enter označí kľúč tak, ako je napísaný. Zobraziť osnovu kľúčov vypíše tie isté kľúče v paneli pluginu a kliknutie tam označí rovnaké bajty.
4. Nástroje, Dáta a schémy, Porovnať kľúče s iným súborom sa opýta na ďalší otvorený súbor YAML alebo JSON a do okna výstupu vypíše kľúče s hodnotou, ktoré každému súboru chýbajú.
- YAML v blokovom zápise sa číta: vnorené kľúče, zoznamy, kľúče v úvodzovkách a blokové skaláry. Hodnota v zložených alebo hranatých zátvorkách sa počíta za jednu hodnotu. JSON smie mať komentáre a čiarku na konci.
- Chyba syntaxe zastaví čítanie na tom mieste; kľúče pred ňou zostanú a správa uvedie riadok.

## [tools.outline] Osnova kódu a symboly
commands: nks.tools.showOutline, nks.tools.goToSymbol
1. Nástroje, Kód a jazyk, Zobraziť osnovu kódu vypíše symboly jazykov uvedených nižšie ako strom v paneli pluginu. Dvojklik alebo Enter na vybratej položke označí príslušný text v editore; pri HTML ide o otváraciu značku.
2. Nástroje, Kód a jazyk, Prejsť na symbol (alebo `@` v Prejsť na čokoľvek) vypíše tie isté symboly podľa mena; Enter označí rovnaký text v editore.
3. Osnova patrí ku konkrétnej revízii dokumentu. Po úprave sa sama obnoví; kým príde nová, zostane stará označená ako zastaralá a skok sa presunie cez vykonané úpravy, alebo sa odmietne, keď sa zmenil text, na ktorom symbol stál. Odpoveď pre staršiu revíziu sa nikdy nezobrazí ako aktuálna.
4. Keď sa proces pluginu zastaví, osnova sa po jeho obnovení načíta znova.
5. Kým má súbor osnovu, ukazuje stavový riadok symbol, v ktorom je kurzor, aj s nadradenými (napríklad `Trieda › metóda`); ide za kurzorom a pri zastaranej osnove sa skryje. Osnova ukazuje rovnakú položku tučne a čítačka obrazovky ju pomenuje „aktuálna položka“. Značka nie je výber a nebere vám klávesnicu; ide za kurzorom a pri obnove osnovy zostane pri svojej položke.
- Číta sa podľa jednoduchých pravidiel jazyka, bez jazykového servera a bez indexu projektu. Okrem jazykov nižšie: JavaScript a TypeScript (triedy, rozhrania, výčty, funkcie, šípkové funkcie, metódy), Python (triedy, funkcie, metódy podľa odsadenia), Rust (moduly, štruktúry, výčty, traity, bloky impl, funkcie, makrá), Dart (triedy, mixiny, výčty, rozšírenia, funkcie, metódy), C a C++ (menné priestory, štruktúry, triedy, výčty, funkcie, makrá), Bash (funkcie), CMake (funkcie, makrá, ciele), Makefile (ciele, `define`), Meson (ciele, testy, podadresáre). Kľúče YAML a JSON dáva osnova kľúčov. HTML (nadpisy, prvky s `id`, `main`, `nav`, `section` a podobné), PHP (menné priestory, triedy, rozhrania, traity, výčty, funkcie, metódy), CSS (pravidlá a @-pravidlá), C# (menné priestory, typy, metódy, konštruktory, vlastnosti), Markdown (nadpisy `#`).
- Komentáre a reťazce sa nečítajú. Čo pravidlá nepoznajú, sa preskočí.
- Súbor väčší než limit pluginu alebo s viac symbolmi, než osnova unesie, sa zobrazí skrátený a správa to povie. Veľký súbor v stránkovanom zobrazení sa číta na pozadí od začiatku až po limit; skok na symbol posunie stránkované zobrazenie na jeho miesto.

## [edit.carets] Viac kurzorov
commands: nks.edit.addNextOccurrence, nks.edit.skipOccurrence, nks.edit.selectAllOccurrences, nks.edit.addCaretAbove, nks.edit.addCaretBelow, nks.edit.clearCarets
1. Vyberte slovo; Ctrl+D pridá ďalší jeho výskyt do výberu. Opakujte pre ďalšie výskyty.
2. Ctrl+K a potom Ctrl+D preskočí posledný výskyt a vezme ďalší.
3. Ctrl+Shift+L vyberie všetky výskyty naraz.
4. Ctrl+Alt+šípka nahor a Ctrl+Alt+šípka nadol pridajú kurzor na riadok nad a pod.
5. Písaním sa menia všetky miesta naraz. Esc nechá jediný kurzor.
- Stavový riadok ukazuje počet kurzorov.
- Alt+ťahanie myšou vytvorí kurzor na každom riadku alebo blokový výber podľa nastavenia Alt+ťahanie.
- So vstupnou metódou (japončina, čínština, kórejčina) je rozpísaný text vidieť podčiarknutý pri každom kurzore. Po potvrdení sa zapíše do všetkých naraz ako jeden krok Späť; Esc ho zruší a kurzory nechá.
- Viac kurzorov má aj veľký súbor v stránkovanom režime, s rovnakými klávesmi a najviac 1000 kurzormi (téma Veľké súbory). Alt+ťahanie tam nefunguje.

## [edit.mark] Značka a výber po značku
commands: nks.edit.selectToMark
1. Nájdite príkaz Nastaviť značku / vybrať po značku v ponuke Úpravy.
2. Prvé použitie uloží značku na miesto kurzora.
3. Presuňte kurzor inam a príkaz použite znova: vyberie sa text od značky ku kurzoru a značka zmizne.
- Kláves F8 má tento príkaz len v profile správania PSPad; v predvolenom profile je F8 blokový výber.

## [edit.block] Blokový výber
commands: nks.edit.toggleBlockSelect
1. Stlačte F8 (v profile PSPad Ctrl+Shift+C).
2. Šípkami, Home alebo Shift so šípkami rozšírte obdĺžnik cez riadky a stĺpce.
3. Písaním alebo vložením sa text zmení na každom riadku bloku. Vloženie využije riadky schránky po jednom.
4. Ďalším stlačením F8 blok zrušíte.
- Blok sa dá vytvoriť aj ťahaním myši s Alt, keď to nastavenie Alt+ťahanie dovolí.
- V stránkovanom režime blokový výber nie je.

## [search.find] Hľadanie v dokumente
commands: nks.search.find, nks.search.findNext, nks.search.findPrevious, nks.search.findWord
1. Ctrl+F otvorí lištu hľadania dole. Napíšte text; počet zhôd sa ukáže vedľa poľa a zhody sa označia.
2. Enter nájde ďalší výskyt, Shift+Enter predchádzajúci. Rovnako fungujú F3 a Shift+F3.
3. Ctrl+F3 hľadá slovo pod kurzorom.
4. Esc lištu zavrie.
- Prepínače: Aa rozlišuje veľkosť písmen (Alt+C), .* je regulárny výraz (Alt+R), ab celé slová (Alt+W), Výber hľadá len vo vybranom texte.
- Keď hľadanie dôjde na koniec, pokračuje od začiatku a stavový riadok to ohlási.
- Neplatný výraz je vidieť pri počte zhôd. Príliš pomalý výraz hľadanie zastaví.
- Hľadanie funguje aj v stránkovanom režime; nahrádzanie tam nie.
- Vo veľkom súbore ukazuje lišta priebeh v percentách a tlačidlo Zrušiť hľadanie zastaví. Vypísať dá zhody do karty Výsledky hľadania; keď je zhôd viac, než sa vypíše, karta to napíše.
- Keď zapnete regulárny výraz, objaví sa tlačidlo Skúsiť (téma Skúška regulárneho výrazu).

## [search.replace] Nahradenie
commands: nks.search.replace, nks.search.replaceNext, nks.search.replaceAll
1. Stlačte Ctrl+H, alebo zvoľte Hľadať a Nahradiť. Lišta má navyše pole Nahradiť čím.
2. Napíšte hľadaný a náhradný text.
3. Enter v poli náhrady nahradí jednu zhodu, Ctrl+Alt+Enter všetky. To isté robia tlačidlá Nahradiť a Všetko.
4. Stavový riadok napíše, koľko zhôd sa nahradilo, alebo Nič sa nenahradilo.
- V regulárnej náhrade platí $1, $& a zmena veľkosti písmen \U \L \E \u \l.
- Nahradiť ďalšie a Nahradiť všetko sú aj príkazy (Paleta príkazov). Makro ich vie nahrať (téma Makrá).
- Nejde pri dokumente len na čítanie ani v stránkovanom režime.

## [search.inFiles] Hľadanie a nahrádzanie v súboroch
commands: nks.search.findInFiles, nks.search.replaceInFiles
1. Ctrl+Shift+F otvorí lištu s poľom Priečinok; Ctrl+Shift+H pridá pole náhrady.
2. Vyplňte hľadaný text a priečinok (tlačidlo Prehľadávať ho vyberie) a stlačte Enter alebo Hľadať.
3. Výsledky sa otvoria v karte Výsledky hľadania: súbory, riadky a počty. Enter alebo dvojklik otvorí zhodu. Šípkami nahor a nadol prechádzate zhody s náhľadom okolitých riadkov. Ctrl+Enter otvorí zdroj vedľa. Výsledky prepnete medzi súbormi, priečinkami a zoznamom. Skupiny zbalíte a rozbalíte šípkami vľavo a vpravo.
4. Pri nahrádzaní tlačidlo Náhľad ukáže navrhnuté zmeny. Odškrtnutím vyradíte súbor alebo jednu zmenu, Použiť vybrané zmeny ich zapíše.
- Hľadanie sa dá zrušiť tlačidlom Zrušiť alebo Esc. Pri príliš mnohých zhodách sa zastaví a napíše, koľko ich ukázalo.
- Pri nahrádzaní zostanú súbory s konfliktom bez zmeny: dokument sa po náhľade zmenil, súbor zmenil iný program, súbor zmizol, nový text sa nedá zapísať v kódovaní súboru alebo zmena už nesedí. Nový náhľad vytvorí náhľad znova.
- Pred zápisom do súborov program zapíše plán do žurnálu; po páde uprostred dávky ponúkne Dokončiť alebo Vrátiť späť.
- F1 v karte výsledkov otvorí túto tému.

## [search.regex] Skúška regulárneho výrazu
commands: nks.search.regexTester
1. Zvoľte Hľadať a Skúška regulárneho výrazu, alebo v lište hľadania s regulárnym výrazom stlačte Skúsiť.
2. Napíšte výraz, prípadne náhradu a vzorový text.
3. Okno ukáže zhody so skupinami, text po náhrade a po častiach vysvetlenie výrazu.
- Používa sa rovnaký stroj ako pri hľadaní (regulárne výrazy .NET). Syntax iných dialektov vysvetlenie označí ako nepodporovanú.
- Výraz so spätným odkazom, lookaroundom alebo atómovou skupinou beží v pomalšom klasickom engine a po limite z nastavenia Časový limit regulárneho výrazu (predvolene 2000 ms) sa zastaví; ostatné výrazy bežia v lineárnom čase bez limitu.
- Ak výraz beží príliš dlho, zastaví sa a okno to napíše. Vypíše sa najviac obmedzený počet zhôd.
- F1 v tomto okne otvorí túto tému.

## [search.gotoLine] Prejsť na riadok
commands: nks.search.gotoLine
1. Stlačte Ctrl+G, alebo zvoľte Hľadať a Prejsť na riadok.
2. Napíšte číslo riadka (120), riadok a stĺpec (120:5), percento (40 %) alebo bajt (@4096).
3. Potvrďte Enter. Kurzor skočí na miesto.
- Číslo väčšie ako počet riadkov skočí na posledný riadok.
- Neplatný zápis napíše „...“ nie je číslo riadka.
- Vo veľkom súbore, ktorého riadky sa ešte číslujú, ukáže stavový riadok: Index riadkov na túto pozíciu ešte nesiaha, skúste to o chvíľu. Bajtový offset (@4096) alebo percentá fungujú hneď; kým číslovanie nedobehne, je číslo riadka po takom skoku označené ≈.

## [search.gotoBracket] Prejsť na párovú zátvorku
commands: nks.search.gotoBracket
1. Dajte kurzor k zátvorke.
2. Stlačte Ctrl+Shift+spätná lomka, alebo zvoľte Hľadať a Prejsť na párovú zátvorku.
3. Kurzor skočí na protiľahlú zátvorku.
- Ak zátvorka nemá ekvivalent, stavový riadok napíše Zátvorka nemá ekvivalent.
- Keď kurzor stojí pri zátvorke a nič nie je vybrané, podfarbí sa zátvorka aj jej náprotivok. Zátvorky v reťazcoch a komentároch sa nepočítajú. Vypne to voľba Zvýrazniť párové zátvorky v nastaveniach.
- Vo veľkom súbore v stránkovanom režime príkaz nie je.

## [search.gotoAnything] Prejsť na čokoľvek
commands: nks.search.gotoAnything
1. Stlačte Ctrl+P.
2. Napíšte časť názvu alebo cesty súboru. Zoznam ukazuje súbory otvoreného priečinka, otvorené dokumenty a nedávne súbory.
3. Enter súbor otvorí. Ak napíšete :120, kurzor skočí na riadok 120 aktívneho dokumentu.
- Bez otvoreného priečinka sa vypíšu len otvorené a nedávne súbory.
- Súbor, ktorý už neexistuje, je označený ako chýba.
- Pod zoznamom je náhľad zvýrazneného súboru; binárny súbor sa nezobrazí. Hodnoty súboru `.env` sa v náhľade ukazujú ako `••••`.
- V súbore YAML alebo JSON vypíše `@` s časťou cesty kľúča všetky kľúče súboru (téma Cesty kľúčov v YAML a JSON).

## [search.jump] Miesta úprav a skoky
commands: nks.search.recentEdits, nks.search.jumpBack, nks.search.jumpForward
1. Ctrl+K a potom Ctrl+E otvorí zoznam miest, kde ste naposledy upravovali text, najnovšie prvé. Zaškrtnutím sa dá obmedziť na upravené dokumenty. Enter na miesto skočí.
2. Alt+šípka doľava sa vráti na miesto, odkiaľ ste skočili (po Prejsť na riadok, otvorení cesty, súvisiaceho súboru a podobne). Alt+šípka doprava ide znova dopredu.
- Ak niet kam skočiť, stavový riadok napíše Niet kam skočiť späť alebo dopredu. Zoznam bez úprav napíše Zatiaľ žiadne miesta úprav.
- Miesta sa posúvajú spolu s textom a prežijú zavretie dokumentu.

## [search.related] Súvisiaci súbor
commands: nks.search.relatedFile
1. V uloženom dokumente stlačte Alt+O, alebo zvoľte Hľadať a Prejsť na súvisiaci súbor.
2. Ak sa nájde jediný, otvorí sa. Ak ich je viac, vyberte zo zoznamu.
- Vstavané dvojice: .c a .h či .hpp, .cpp a .hpp či .h, .m a .h, súbor a jeho _test (Go, Python), Test.php, Tests.cs, .spec.ts a .test.ts, .xaml a .xaml.cs (rovnako axaml, razor).
- Vlastné dvojice zapíšete v nastavení Pravidlá súvisiacich súborov v tvare koncovka|koncovka, oddelené bodkočiarkami.
- Dokument bez súboru napíše: Dokument najprv uložte. Bez zhody: Pre názov nie je žiadny súvisiaci súbor.

## [search.bookmarks] Záložky
commands: nks.bookmarks.toggle, nks.bookmarks.next, nks.bookmarks.previous, nks.bookmarks.clear
1. Ctrl+F2 nastaví alebo zruší záložku na riadku s kurzorom; vľavo od čísel riadkov sa zobrazí bodka.
2. F2 skočí na ďalšiu záložku, Shift+F2 na predchádzajúcu; za poslednou sa pokračuje od prvej.
- Hľadať, Záložky, Zmazať záložky odstráni všetky záložky dokumentu.
- Záložka sa posúva s textom, keď nad ňou pribudnú alebo ubudnú riadky, a ukladá sa do relácie: po reštarte je späť.

## [view.wordwrap] Zalamovanie riadkov
commands: nks.view.toggleWordWrap
1. Stlačte Alt+Z, alebo zvoľte Zobraziť a Zalamovať riadky.
2. Dlhé riadky sa zalomia na okraji okna. Ďalším stlačením sa vrátia.
- Voľba sa uloží do nastavenia Zalamovanie riadkov.
- V stránkovanom režime príkaz nie je.
- V profile PSPad je skratka Ctrl+W.

## [view.zoom] Veľkosť písma
commands: nks.view.zoomIn, nks.view.zoomOut, nks.view.zoomReset
1. Ctrl+= zväčší písmo o jeden bod, Ctrl+- zmenší.
2. Ctrl+0 vráti predvolenú veľkosť.
- Veľkosť nemá pevný strop: rastie, kým sa do zobrazenia zmestí aspoň jeden riadok, najmenej je 6 bodov. Ukladá sa do nastavenia Veľkosť písma.
- V texte a na stránke Markdownu mení veľkosť aj Ctrl+koliesko myši, v hexe Ctrl+Shift+koliesko. Na stránke Markdownu sa s písmom zväčšia aj obrázky a diagramy.
- Stavový riadok ukazuje priblíženie textu v percentách predvolenej veľkosti písma (napríklad 114 %). Kliknutím na údaj vyberiete úroveň od 50 do 200 % alebo Pôvodnú veľkosť (100 %). Úroveň sa zaokrúhli na celé body písma, preto pri nej môže byť trochu iné číslo, než ste čakali. Pôvodnú veľkosť nájdete aj v ponuke Zobraziť > Lupa.

## [view.display] Skryté znaky, čísla riadkov a minimapa
commands: nks.view.toggleHiddenCharacters, nks.view.toggleLineNumbers, nks.view.toggleCurrentLine, nks.view.toggleRightMargin, nks.view.toggleLinks, nks.view.toggleMinimap
1. Zvoľte Zobraziť, Zobrazenie editora a Zobraziť skryté znaky (Ctrl+K, Ctrl+W): vykreslia sa medzery, tabulátory a konce riadkov CR, LF a CRLF. Dokument sa nemení.
2. Zobraziť čísla riadkov (Ctrl+K, Ctrl+N), Zvýrazniť aktuálny riadok, Zobraziť pravý okraj (zvislá čiara v stĺpci 80, nastavuje sa v nastavení Stĺpec pravého okraja) zapínajú a vypínajú zvyšok; Klikacie odkazy sú v palete príkazov.
3. Zobraziť minimapu (Ctrl+K, Ctrl+M) ukáže vpravo zmenšený obraz textu vo farbách zvýraznenia, log vo farbách úrovní. Kliknutím alebo ťahaním sa posúva. Pri dlhom súbore sa obraz posúva s polohou posunu a obdĺžnik prejde celú výšku mapy od prvého riadka k poslednému ako posuvník. Klik dá kliknutý riadok do stredu obrazovky a obraz zostane na mieste. Veľký súbor v stránkovanom režime sa ukáže ako vzorky z celého súboru podľa bajtovej polohy, takže ukazovateľ sa nehýbe, ani keď sa stavia index riadkov.
- Pri veľkom súbore (stránkovaný režim) je obraz vzorkovaný: krátke úseky riadkov zo začiatkov rovnako veľkých častí celého súboru, takže sa nikdy nečíta celý. Namiesto obdĺžnika ukazuje pozíciu tenká čiara. Pri indexovaní riadkov pokrýva obraz zatiaľ spočítané riadky, rovnako ako posuvník.
- Zhody z lišty hľadania sú označené v úzkom pruhu na pravom okraji minimapy. Riadky, ktoré ponechá filter živého pohľadu na log, sú v pruhu tiež: chybové červeno, varovania žlto, ostatné modro.
- Odkazy sa otvoria kliknutím s Ctrl a v stránkovanom režime nie sú k dispozícii.
- Riadok dlhší ako 50 000 znakov sa nikdy nezalomí: Prepnúť zalamovanie to povie v stavovom riadku. Stránkovaný režim nezalamuje nikdy.
- Znaky, ktoré hlavné písmo nemá, sa vykreslia písmami z nastavenia Náhradné písma.
- Ctrl a koliesko myši menia veľkosť písma ako príkazy zväčšenia.

## [view.secrets] Skryté hodnoty v súboroch .env
commands: nks.view.toggleSecrets
1. Súbory s názvom `.env`, `.env.*` alebo `*.env` ukazujú každú hodnotu premennej ako `••••`, v textovom editore, v stránkovanom režime aj v hexadecimálnom zobrazení. Zobraziť skryté hodnoty v palete príkazov ich ukáže v aktuálnej karte, ďalšie použitie ich zase skryje.
- V textovom editore sa po prejdení ukazovateľom myši na hodnotu ukáže len tá jedna.
- Text súboru sa nemení: uloženie zapíše rovnaké bajty.
- Skryté sú aj v minimape, v náhľadoch Prejsť na čokoľvek a Miesta úprav, vo výsledkoch hľadania a v exportoch s formátovaním (HTML, RTF). Kopírovanie dá do schránky `••••` namiesto skrytej hodnoty a Vystrihnúť skrytú hodnotu nezmaže.
- V hexadecimálnom zobrazení je skrytá hodnota bodka za každý bajt v oboch stĺpcoch. Kopírovať, Kopírovať ako, Exportovať, inšpektor dát, histogram, panel štruktúry, mapa bajtov a kontrolný súčet vidia na mieste tých bajtov `*` a stavový riadok hovorí, že hodnota je skrytá. Náhľady Nahradiť a neuložených zmien ukazujú pri rozsahu, ktorý sa hodnoty dotýka, hviezdičky.
- V stránkovanom režime čítačka obrazovky číta za každý znak skrytej hodnoty odrážku. Riadok dlhší než 16 KiB, ktorý hodnotu obsahuje, skryje všetko za svojou prvou časťou.
- Plugin číta namiesto každej skrytej hodnoty hviezdičky `*`. Skôr než sa na takom súbore spustí vstavaný príkaz, program sa opýta, či smie hodnoty prečítať.
- Nastavenie Tajné súbory obsahuje masky názvov súborov, ktorých hodnoty sa skrývajú, oddelené bodkočiarkou (`*` zastupuje ľubovoľný text).

## [view.toolbar] Lišta nástrojov
commands: nks.view.toggleToolbar, nks.view.editToolbar
Lišta nástrojov je rad tlačidiel pod ponukou pre príkazy, ktoré používate najčastejšie. V predvolenom stave je zapnutá.
1. Zvoľte Zobraziť a Lišta nástrojov a lišta sa skryje; ďalšou voľbou ju znova ukážete.
2. Kliknutím na tlačidlo spustíte jeho príkaz. Tlačidlo je stlmené, kým sa jeho príkaz s otvoreným dokumentom nedá použiť, napríklad Uložiť bez dokumentu. Keď na tlačidlo ukážete myšou, uvidíte jeho názov a skratku.
3. Tlačidlá zmeníte voľbou Zobraziť a Upraviť lištu nástrojov. Vľavo vyberte príkaz (zoznam zúžite písaním do poľa) a stlačte Pridať alebo Enter; príkaz sa zaradí za tlačidlo vybrané vpravo.
4. Vpravo vyberte tlačidlo a stlačte Odobrať (alebo Delete), aby z lišty zmizlo, Posunúť nahor alebo Posunúť nadol (alebo Alt+šípka nahor a Alt+šípka nadol), aby sa presunulo, alebo Pridať oddeľovač pre tenkú čiaru medzi dvoma skupinami.
5. Tlačidlom OK lištu uložíte; zmení sa vo všetkých oknách naraz. Zrušiť nechá všetko, ako to bolo; Predvolené tlačidlá vrátia prvú sadu.
- Pravým tlačidlom myši na lište, klávesom Menu alebo Shift+F10 na tlačidle otvoríte ponuku lišty: Upraviť lištu…, Skryť lištu, Odobrať toto tlačidlo (len nad tlačidlom), Obnoviť predvolené tlačidlá a Malé alebo Veľké ikony (16 alebo 24 px).
- Ikony lišty majú farbu podľa druhu príkazu: súbory modrú, priečinky žltú, späť a znova fialovú, hľadanie tyrkysovú, Git oranžovú. Voľba Farebné ikony v ponuke lišty alebo nastavenie Farebné ikony na lište nástrojov vo Vzhľade ich prepne na jednofarebné. Vo vysokom kontraste sú ikony vždy jednofarebné vo farbách systému.
- Prvá sada je Nový, Otvoriť, Uložiť, Uložiť všetko, Späť, Znova, Nájsť a Nahradiť a tlačidlá Git commit, pull a push, keď príkazy Gitu existujú. Tlačidlo, ktorého príkaz neexistuje, napríklad príkaz odobraného pluginu, sa nekreslí; zostáva v zozname a vráti sa spolu s príkazom.
- Lišta má najviac 40 položiek (tlačidiel a oddeľovačov); editor oznámi, že je lišta plná. Príkaz môže byť na lište iba raz.
- Tlačidlá sa ukladajú do súboru toolbar.json v priečinku profilu a sú v zálohe konfigurácie. Súbor, ktorý sa nedá prečítať, sa preskočí: ukáže sa prvá sada a dôvod stojí v stavovom riadku a v editore. Uložením sa zo súboru odstránia komentáre.
- Tlačidlo ukazuje ikonu svojho príkazu, a keď ju príkaz nemá, jeho názov. Ikony sa riadia motívom aj farbami vysokého kontrastu systému.

## [view.tabs] Prepínanie kariet
commands: nks.view.nextTab, nks.view.previousTab
1. Ctrl+Tab prepne na ďalšiu kartu skupiny, Ctrl+Shift+Tab na predchádzajúcu.
2. Po poslednej karte sa pokračuje prvou. Režimy dokumentu sú napravo od kariet. V úzkom okne ich nájdete pod názvom zvoleného režimu. Ak sa všetky karty nezmestia, tlačidlo s tromi riadkami na konci lišty otvorí ich zoznam.
- Karty sa dajú aj pretiahnuť myšou a zoradiť. V ponuke karty ju môžete pripnúť na začiatok skupiny. Príkaz Zavrieť ostatné pripnuté karty ponechá. Pri rovnakých názvoch sa zobrazí aj priečinok. Priečinok v stavovom riadku otvorí zoznam susedných súborov. Názov súboru otvorí rýchle hľadanie, pri podporovaných jazykoch zoznam symbolov. Pri posúvaní v kratšom súbore zostane navrchu posledný nadpis alebo symbol. Kliknutím sa naň vrátite.

## [view.documents] Zoznam otvorených dokumentov
commands: nks.view.toggleDocumentList
1. Ctrl+B otvorí alebo zavrie panel Otvorené dokumenty vľavo.
2. Šípkami vyberte dokument, Enter ho zobrazí. Neuložené dokumenty majú značku ●.
3. Pole hore zoznam filtruje.
- Esc panel zavrie.

## [view.files] Panel Súbory
commands: nks.view.toggleFilePanel, nks.files.toggleHidden
1. Ctrl+Shift+E otvorí alebo zavrie panel Súbory. Bez otvoreného priečinka ponúka Otvoriť priečinok.
2. Šípky prechádzajú strom, šípka doprava a doľava rozbalí a zbalí priečinok, Enter alebo dvojklik súbor otvorí. Kliknutie alebo medzerník otvorí dočasnú kartu označenú kurzívou. Ďalší náhľad ju nahradí. Dvojklik, Enter alebo prvá úprava ju zachová.
3. Pravé tlačidlo ponúka operácie so súbormi (téma Operácie so súbormi). F2 premenuje, Delete zmaže do koša, F5 obnoví. Pravým tlačidlom na súbore alebo priečinku zvoľte Skryť v projekte. Textida uloží voľbu pre tento koreňový priečinok do profilu a vynechá cestu aj v Ctrl+P, hľadaní a nahrádzaní v súboroch. Voľba Dočasne zobraziť vylúčené ich vráti na všetky tieto miesta. Natrvalo cestu vrátite pravým tlačidlom a voľbou Znova zahrnúť do projektu. Pravidlá .gitignore zostávajú v platnosti.
4. Zobraziť, Panely, Zobraziť skryté položky v paneli súborov skryje alebo ukáže položky, ktorých názov začína bodkou alebo ktoré majú atribút skrytý.
- Strom sleduje zmeny na disku sám.
- Každá položka má ikonu a farbu podľa typu: priečinok, text, zdrojový kód, značkovací jazyk, dáta, súbor štýlov, obrázok, archív alebo binárny súbor. Skryté položky sú stlmené.
- Pri priečinku v repozitári Git má názov farbu podľa stavu, ktorý Git súboru dáva, a za ním písmeno: M zmenené, N nové, D zmazané, I ignorované, ! konflikt. Priečinok ukáže najzávažnejší stav pod sebou. Nastavenie Stav Gitu v paneli súborov to vypne; mimo repozitára sa Git nespúšťa.
- Znak, ktorý žiadne písmo nekreslí, napríklad znak zo súkromnej oblasti, ktorý do názvu vložil iný nástroj, sa ukáže ako svoje číslo, napríklad ‹U+F03A›. Čítačka obrazovky prečíta typ položky, skrytie a stav Gitu.

## [view.panelLayout] Presun a veľkosť panelov
commands: nks.panel.dockLeft, nks.panel.dockRight, nks.panel.dockBottom, nks.panel.grow, nks.panel.shrink, nks.panel.hide, nks.panel.resetLayout, nks.view.toggleCommitPanel, nks.view.toggleHistoryPanel
Panely Otvorené dokumenty, Súbory, commit, lokálna história a panely pluginov môžu stáť vľavo, vpravo alebo dole v okne. Jedna strana ukazuje vždy jeden panel.
1. Veľkosť zmeníte ťahaním tenkého úchytu medzi panelom a textom, alebo na úchyt prejdite klávesnicou (Tab) a stlačte šípky; Shift urobí päť krokov, Home a End najmenšiu a najväčšiu veľkosť. Ctrl+K, Ctrl+= a Ctrl+K, Ctrl+- panel zväčšia a zmenšia.
2. Panel presuniete ťahaním jeho nadpisu k ľavému, pravému alebo dolnému okraju okna; značka ukáže, kam dopadne. Z klávesnice slúži Ctrl+K, Ctrl+Šípka doľava, Ctrl+K, Ctrl+Šípka doprava a Ctrl+K, Ctrl+Šípka nadol, alebo Zobraziť, Rozloženie panelov. To isté ponúka pravé tlačidlo na nadpise.
3. Panel skryjete jeho prepínačom, klávesom Esc alebo príkazom Skryť panel z palety príkazov.
4. Zobraziť, Panely, Vrátiť predvolené rozloženie panelov dá všetky panely späť doľava v predvolenej veľkosti.
- Rozloženie sa pamätá s oknom a po reštarte sa vráti; ktoré panely sú otvorené, sa nepamätá.
- Panel je široký najmenej 140 pixelov (dole vysoký 80) a najviac polovicu okna; na medzi to program oznámi.
- Čítačka obrazovky sa po každej zmene dozvie stranu a veľkosť.
- Každý panel ukotvený k okraju má tlačidlo v pruhu na tomto okraji; tlačidlo panel ukáže a skryje. Alt+0 ukáže panel commitu, Alt+9 lokálnu históriu a Alt+8 register nadpisov Markdownu a dajú do nich klávesnicu; stlačené znovu s klávesnicou vnútri panel skryjú.
- Príkazy pôsobia na panel, ktorý má klávesnicu, inak na naposledy otvorený; bez otvoreného panela sú vypnuté.

## [files.create] Nový súbor a nový priečinok
commands: nks.files.newFile, nks.files.newFolder
1. Otvorte priečinok a vyberte v paneli Súbory priečinok, do ktorého sa má vytvoriť.
2. Pravým tlačidlom zvoľte Nový súbor v priečinku alebo Nový priečinok, alebo príkaz nájdite v palete.
3. Napíšte názov a potvrďte.
- V stavovom riadku sa objaví Vytvorené a názov.
- Neplatný alebo existujúci názov sa odmietne (téma Chybové hlásenia) a nič sa nezmení.

## [files.manage] Duplikovať, premenovať, presunúť, zmazať
commands: nks.files.duplicate, nks.files.rename, nks.files.move, nks.files.delete
Vyberte súbor alebo priečinok v paneli Súbory. Operácie sú v kontextovej ponuke a v palete.
1. Vyberte súbor alebo priečinok v paneli Súbory (téma Panel Súbory).
2. Kliknite naň pravým tlačidlom, alebo v palete spustite Duplikovať, Premenovať, Presunúť či Zmazať do koša.
3. Odpovedzte na otázku príkazu: nový názov, cieľový priečinok, alebo potvrdenie zmazania.
- Duplikovať vytvorí kópiu vedľa pôvodného.
- Premenovať (F2): napíšte nový názov. Otvorené karty a zoznamy miest sa presunú s ním.
- Presunúť: napíšte cieľový priečinok.
- Zmazať do koša (Delete): program sa opýta a súbor ide do koša, odkiaľ ho vrátite. Ak je otvorený s neuloženými zmenami, karta zostane otvorená a zmeny si ponechá.
- Ak operácia zlyhá, nad dokumentom je lišta s dôvodom a Nič sa nezmenilo.
- Keď operácia zlyhá, odstráňte dôvod, ktorý lišta uvádza, a operáciu zopakujte (téma Chybové hlásenia: panel Súbory).

## [files.refresh] Obnoviť a ukázať súbor
commands: nks.files.refresh, nks.files.reveal
1. Stlačte F5 v paneli Súbory, alebo v palete spustite Obnoviť súbory. Strom sa znova načíta z disku.
2. Ak chcete vo strome vidieť súbor aktívnej karty, spustite Ukázať aktívny súbor v paneli.
- Obnoviť súbory (F5 v paneli) znova načíta strom podľa disku.
- Ukázať aktívny súbor v paneli otvorí panel a vyberie v ňom súbor aktívnej karty. Funguje pri otvorenom priečinku a otvorenom dokumente.
- Obnoviť súbory potrebuje otvorený priečinok; Ukázať aktívny súbor v paneli potrebuje otvorený priečinok a otvorený dokument. Bez nich sú príkazy stlmené.

## [workspace.projects] Projekty
commands: nks.project.save, nks.project.open, nks.project.addFolder, nks.project.delete, nks.project.settings
Projekt je pomenovaná sada priečinkov so súbormi, ktoré v nich boli otvorené. Uložený je v profile a prepína sa ako priečinok.
1. Otvorte priečinok projektu (Súbor a Otvoriť priečinok) a ak má projekt viac priečinkov, pridajte ich príkazom Pridať priečinok do panela.
2. Otvorte súbory, ktoré chcete nájsť znova, zvoľte Súbor, Projekty a relácie, Uložiť projekt a napíšte názov.
3. Na návrat zvoľte Súbor, Projekty a relácie, Otvoriť projekt a vyberte projekt.
- Pridať priečinok do panela ukáže v paneli ďalší priečinok popri existujúcich. Každý priečinok je horný riadok stromu.
- Uložiť projekt (Súbor, Projekty a relácie) uloží pod názvom priečinky panela a otvorené súbory, ktoré v nich ležia. Projekt rovnakého názvu sa prepíše.
- Otvoriť projekt ukáže priečinky v paneli a otvorí súbory, ktoré projekt mal otvorené. Priečinok alebo súbor, ktorý zmizol, sa uvedie v stavovom riadku; ostatné sa otvoria.
- Prepnutie na iný projekt ponechá otvorené karty. Projekt, ktorý opúšťate, si pamätá svoje súbory.
- Zmazať projekt odstráni len záznam. Priečinky a súbory ostanú.
- Upraviť nastavenia projektu otvorí súbor nastavení aktívneho projektu (rovnaký formát ako používateľské nastavenia). Hodnoty platia, kým je projekt aktívny, po novom otvorení projektu. Prejsť kamkoľvek prehľadáva len prvý priečinok.
- Najprv otvorte priečinok: projekt tvoria priečinky v paneli. Zvoľte Súbor a Otvoriť priečinok, potom Uložiť projekt.
- Žiadny z priečinkov projektu názov neexistuje. Priečinky boli presunuté alebo zmazané. Projekt zmažte príkazom Zmazať projekt, alebo priečinky obnovte.
- Projekt názov je otvorený. Nenájdené: názvy. Projekt sa otvoril; uvedené priečinky a súbory z disku zmizli, ostatné sa otvorili.
- Nastavenia projektu názov sa nedajú prečítať: dôvod. Hodnoty projektu sa neuplatnia, kým sa súbor nedá prečítať. Otvorte ho príkazom Upraviť nastavenia projektu a opravte ho.
- Nie je otvorený žiadny projekt. Najprv projekt otvorte alebo uložte. Upraviť nastavenia projektu pôsobí len na aktívny projekt.

## [workspace.favorites] Obľúbené
commands: nks.favorite.add, nks.favorite.open, nks.favorite.remove
1. Vyberte súbor alebo priečinok v paneli Súbory, alebo nechajte súbor otvorený v karte.
2. Zvoľte Súbor, Projekty a relácie, Pridať k obľúbeným.
3. Ak sa chcete k položke vrátiť, zvoľte v tej istej ponuke Obľúbené a vyberte ju; Odstrániť z obľúbených v palete príkazov jednu odstráni.
- Pridať k obľúbeným uloží vybraný riadok panela súborov, inak aktívny súbor, inak priečinok panela. Je aj v kontextovej ponuke panela.
- Obľúbené ich vypíše (aj z prázdneho panela). Enter otvorí priečinok v paneli a súbor v karte. Cesta, ktorá zmizla, je zobrazená stlmene s textom Nenájdené.
- Odstrániť z obľúbených ich vypíše a odstráni vybranú položku.
- Nie je čo pridať: najprv otvorte súbor alebo priečinok. Príkaz vezme vybraný riadok panela Súbory, inak aktívny súbor, inak priečinok panela.
- Už je medzi obľúbenými: cesta. Položka už v zozname je; nič sa nezmenilo.

## [workspace.sessions] Pomenované relácie
commands: nks.session.save, nks.session.open, nks.session.delete
1. Otvorte karty, ktoré chcete zachovať pokope.
2. Zvoľte Súbor, Projekty a relácie, Uložiť reláciu a napíšte názov.
3. Neskôr zvoľte Súbor, Projekty a relácie, Otvoriť reláciu a vyberte ju; Zmazať reláciu v palete príkazov jednu odstráni.
- Uložiť reláciu uloží otvorené karty pod názvom: skupiny, poradie, aktívnu kartu a výber každej karty. Karta s neuloženými zmenami alebo bez súboru si ponechá text. Relácia rovnakého názvu sa prepíše.
- Otvoriť reláciu otvorí karty vedľa tých, ktoré už sú otvorené. Súbory sa načítajú z disku a neuložený text relácie ich text nahradí, takže ho možno vrátiť späť alebo zahodiť. Súbor, ktorý zmizol, sa uvedie v stavovom riadku; jeho text, ak ho relácia mala, sa otvorí v nepomenovanom dokumente.
- Relácia je celá úloha: okrem kariet uchová všetky výbery každej karty (viac kurzorov), lištu hľadania s dotazom, náhradou, priečinkom a prepínačmi, filter zoznamu dokumentov, posledný recept úprav (takže Opakovať recept ho vykoná znova) a náhradu, ktorá čakala v náhľade. Pri otvorení sa táto náhrada naplánuje znova na súbory, aké sú teraz, takže náhľad vychádza z ich súčasnej revízie a súbor, ktorý sa medzitým zmenil, starý plán neprepíše.
- Zmazať reláciu sa najprv opýta, pretože relácia môže obsahovať neuložený text.
- Súbor relácie, ktorý sa nedá prečítať, sa preskočí a uvedie v lište; ostatné relácie fungujú.
- Veľké súbory otvorené v stránkovanom režime sa ukladajú len cestou.
- Nie je žiadna otvorená karta na uloženie. Relácia uchová karty so súborom alebo s neuloženým textom; zoznam výsledkov hľadania, karta pluginu a text zo zdroja sa neukladajú.
- Relácia názov je otvorená. Nenájdené: názvy. Uvedené súbory zmizli; ostatné sa otvorili.

## [format.encoding] Kódovanie
commands: nks.format.reread, nks.format.convert
Stavový riadok ukazuje kódovanie; kliknutím naň sa otvorí rovnaký výber. Ak je kódovanie odhad, je pri ňom percento istoty.
1. Zvoľte Formát a potom Previesť na. Ak chcete súbor znova prečítať v inom kódovaní, zvoľte Znova prečítať ako v ponuke Formát.
2. Vyberte kódovanie v zozname. Kódovanie, ktoré by znaky stratilo, je označené ako stratové s počtom znakov.
3. Skontrolujte okno Zmeny v bajtoch a potvrďte ho (téma Inšpektor bajtov). Stavový riadok povie Prevedené na kódovanie.
- Znova prečítať ako: súbor sa znova prečíta z disku v inom kódovaní. Použite, keď sa po otvorení ukážu zlé písmená.
- Previesť na: dokument sa prevedie do iného kódovania. Ktoré znaky by sa stratili, ukáže zoznam (stratové a počet) a okno s riadkom, stĺpcom a bajtom každého znaku. Nahradiť a previesť ich nahradí otáznikom.
- Predvolený zoznam kódovaní v nastaveniach: UTF-8 (s BOM aj bez), UTF-16 LE a BE, Windows-1250, Windows-1252, ISO-8859-2.
- Pri veľkom súbore v stránkovanom režime sú obe voľby nedostupné.
- N znakov nemožno zapísať v kódovaní kódovanie: znaky. Zvoľte iné kódovanie (napríklad UTF-8), alebo Nahradiť a previesť, čo na miesto každého znaku zapíše otáznik.
- Prevod na kódovanie sa nepodaril. Dokument sa neprevedol, napríklad preto, že sa zmenil pri otvorenom okne. Spustite príkaz znova.

## [format.eol] Konce riadkov
commands: nks.format.eolCrLf, nks.format.eolLf, nks.format.eolCr
1. Zvoľte Formát a Konce riadkov na CRLF, LF alebo CR, alebo kliknite na konce riadkov v stavovom riadku (pri zmiešaných je napísané zmiešané).
2. Ukáže sa náhľad zmeny: koľko koncov riadkov sa zmení. Použiť zmenu vykoná.
- Ak nie je čo meniť, stavový riadok napíše Nie je čo meniť.
- Dá sa to vrátiť klávesom Späť.
- Pri dokumente len na čítanie a v stránkovanom režime príkaz nie je.

## [format.normalize] Normalizácia Unicode
commands: nks.format.normalizeNfc, nks.format.normalizeNfd
Znaky s diakritikou môžu byť zapísané jedným znakom (NFC) alebo písmenom a samostatnou diakritikou (NFD). Vzhľad je rovnaký, ale hľadanie a porovnanie ich rozlišuje.
1. V palete príkazov zvoľte Normalizovať Unicode na NFC (alebo NFD).
2. Ukáže sa náhľad s počtom miest. Použiť zmenu vykoná.
- Ak by sa po normalizácii niektorý znak nedal zapísať v kódovaní súboru, program zmenu odmietne a napíše to.
- Ak nebolo čo meniť, stavový riadok napíše Nie je čo meniť.

## [format.inspector] Inšpektor bajtov
commands: nks.format.applyEditorConfig
Každá akcia, ktorá prepisuje bajty, ktoré ste neupravili, najprv ukáže, čo zmení, a nič nezapíše, kým ju nepotvrdíte: Previesť do kódovania, Konce riadkov, Normalizovať Unicode, Uložiť ako s iným kódovaním a Použiť EditorConfig.
1. Spustite akciu, ktorá prepisuje bajty, napríklad Formát a potom Previesť na alebo Použiť kódovanie a konce riadkov z EditorConfig.
2. Prečítajte si okno Zmeny v bajtoch: zmenené úseky, veľkosť pred a po, kódovanie a konce riadkov.
3. Potvrďte zápis zmeny, alebo okno zrušte; pred potvrdením sa nič nezapíše.
- Okno uvádza počet zmenených úsekov a bajtov, veľkosť pred a po, kódovanie a konce riadkov pred a po a jeden riadok na úsek: kde leží, pôvodná a nová dĺžka a prvé bajty (najviac 500 riadkov, zvyšok je započítaný).
- Keď cieľové kódovanie niektoré znaky nepojme, to isté okno vypíše každý z nich s riadkom, stĺpcom a bajtom a ponúkne tri odpovede: zrušiť (nič sa nezapíše), zmeniť kódovanie, alebo každý znak nahradiť otáznikom.
- Príkaz Použiť kódovanie a konce riadkov z EditorConfig v palete príkazov prevedie súbor na znakovú sadu a koniec riadka, ktoré nastavuje jeho .editorconfig; každý krok otvorí inšpektor. Vlastnosť, ktorú súbor nenastavuje, sa nechá tak.
- Úseky platia pre revíziu, ktorú ste videli; ak sa dokument medzitým zmení, akcia sa odmietne.
- Súbor a potom Zmeny pred uložením ukáže rovnaký výpis pre budúce uloženie.
- Žiadny bajt sa nezmení, mení sa len označenie kódovania. Potvrdenie zmení len označenie kódovania, bajty súboru zostanú.
- EditorConfig pre tento súbor nenastavuje kódovanie ani konce riadkov. Nie je čo použiť. Nastavte charset alebo end_of_line v .editorconfig priečinka, alebo vyberte kódovanie a konce riadkov ručne.
- Súbor už zodpovedá EditorConfig. Nie je čo meniť.

## [format.batchEncoding] Prevod kódovania viacerých súborov
commands: nks.file.convertEncodingBatch
1. V palete príkazov zvoľte Previesť kódovanie súborov v priečinku. Zvoľte priečinok, masky názvov súborov (napríklad *.txt;*.php, prázdne pole znamená všetky súbory) a cieľové kódovanie.
2. Program súbory prečíta a skôr než niečo zapíše, ukáže, koľko sa ich prevedie bez straty a ktoré súbory by prišli o znaky, s týmito znakmi a ich počtom. Súbory, ktoré sú binárne, už majú tieto bajty alebo majú kódovanie, ktoré program len odhaduje, sa preskočia a vypíšu sa s dôvodom.
3. Zvoľte Previesť N súborov (súbory, ktoré by stratili znaky, zostanú, ako sú), alebo Previesť všetko a stratené znaky nahradiť otáznikom.
4. Súhrn vypíše, čo sa previedlo, čo zostalo a čo sa zmenilo po náhľade.
- Prechádzanie priečinka dodržiava súbory ignorovania a vynecháva skryté súbory a súbory nad 64 MiB, rovnako ako hľadanie v súboroch. Otvorené dokumenty s neuloženými zmenami zostanú bokom.
- Každý súbor sa nahradí celý, alebo vôbec, a len keď má stále obsah, z ktorého vznikol náhľad. Beh sa zapisuje do žurnálu: keď sa program alebo počítač uprostred zastaví, ďalší štart ponúkne dokončenie dávky alebo vrátenie starých súborov.
- Súbor v kódovaní, ktoré je len odhad (nízke percento istoty), sa nikdy neprevádza; otvorte ho, zvoľte Znova otvoriť v kódovaní a preveďte ho odtiaľ.

## [format.language] Jazyk súboru
commands: nks.format.language
1. Zvoľte Formát a Jazyk súboru, alebo kliknite na jazyk v stavovom riadku. Vnútri okna sa otvorí zoznam s poľom hľadania.
2. Písaním zúžite zoznam podľa názvu alebo prípony (napríklad „pyth“ alebo „.md“), šípkami, Page Up a Page Down vyberiete jazyk a Enter ho použije; Esc zoznam zavrie.
- Hore je Automaticky podľa prípony, potom naposledy použité jazyky, jazyk zistený z prípony a nakoniec všetky jazyky abecedne. Pri každom jazyku sú jeho prípony a aktuálna voľba je označená.
- Automaticky podľa prípony zruší ručnú voľbu: jazyk znova určuje názov súboru, aj po uložení pod iným názvom.
- Jazyk určuje nastavenia platné len pre tento jazyk (napríklad zalamovanie riadkov alebo odsadenie) a pravidlá zvýrazňovania.
- Pri otvorení sa jazyk určí podľa prípony súboru.
- Blade zafarbí kód medzi `@php` a `@endphp` ako PHP; `@php(...)` na jednom riadku je direktíva. Visual Basic zafarbí literály XML (element, komentár, sekciu CDATA alebo dokument `<?xml ?>`) za `=`, `Return`, `Yield`, `Await` alebo `In`, s `<%= ... %>` ako kódom Visual Basicu, a `Imports <xmlns:...>`. Literál, ktorý začína na riadku po `=`, a vlastnosti `x.<name>` a `x.@name` sa ako XML nezafarbia.
- Vlastné zvýrazňovače sú dáta: contributes.grammars v nkspad-plugin.json uvádza súbory gramatík (JSON, formatVersion 1, popísané v grammar.schema.json): id, name, extensions, fileNames, comments, keywords a rules. Pravidlo je match (regulárny výraz), words, operators, include, alebo oblasť s begin a end, ktorá môže vnoriť iný jazyk.
- Zvýrazňovač môže zahrnúť a vnoriť vstavané jazyky, napríklad "embed": "javascript". Súbor, ktorý končí jednou z jeho prípon alebo má jeden z jeho fileNames, sa otvorí v tomto jazyku; id zvýrazňovača je jazyk v nastaveniach jazyka.
- Zvýrazňovač so zlým regulárnym výrazom, neznámou vlastnosťou, neznámym include alebo embed, alebo s id vstavaného jazyka sa pri načítaní pluginu odmietne. Plugin sa preskočí a stavový riadok povie, ktorý súbor a ktoré pravidlo.
- V príliš dlhom riadku nechá zvýrazňovač z pluginu riadok bez farieb.

## [window.new] Nové okno
commands: nks.window.new
1. Stlačte Ctrl+Shift+N, alebo zvoľte Okno a Nové okno.
2. Otvorí sa druhé okno programu. Dokumenty a karty má každé okno vlastné.
- Pri zavretí okna zostane neuložená práca v žurnále a vráti sa pri ďalšom spustení.

## [window.otherWindow] Súbor alebo karta v novom okne
commands: nks.files.openInNewWindow
1. Kliknite pravým tlačidlom na kartu a zvoľte Otvoriť v novom okne. Súbor sa otvorí v novom okne a pôvodná karta zostane.
2. Ak chcete kartu preniesť aj s neuloženými zmenami, zvoľte v ponuke karty Presunúť do nového okna. Karta zo starého okna zmizne a v novom okne je ten istý dokument: text, kurzor, výber aj história Späť. Na disk sa nič nezapíše. Ak má dokument viac pohľadov, presunie sa celý a v novom okne má jeden.
3. V paneli Súbory kliknite pravým tlačidlom na súbor a zvoľte Otvoriť v novom okne. Pri priečinku položka nie je.
- Každé okno číta súbor z disku samo. Pri karte s neuloženými zmenami sa preto Otvoriť v novom okne neponúka, kópia by zmeny nemala. Použite Presunúť do nového okna.
- Presunúť nemožno výsledky hľadania, porovnanie, kartu z pluginu, kartu, ktorá sa práve ukladá alebo ktorú používa porovnanie či iná karta, ani jediný dokument okna. Položka potom v ponuke nie je.
- Zdieľanie karty s asistentom a živý pohľad na log sa presunom končia; zapnite ich v novom okne znova.
- V Prieskumníku majú súbory vedľa položky Otvoriť v Textide aj položku Otvoriť v Textide v novom okne, vo Finderi je rovnomenná rýchla akcia. Pridávajú a odoberajú sa spolu s položkou Otvoriť v Textide. Z príkazového riadka to isté urobí `textida --new-window súbor`.
- Súbor s neuloženými zmenami, ktorý pošlete do nového okna z Prieskumníka alebo z príkazového riadka, zostane v okne, kde je, a stavový riadok povie prečo.
- Keď súbor nemožno prečítať, nové okno sa neotvorí a dôvod je v stavovom riadku.

## [window.split] Rozdelené zobrazenie
commands: nks.window.splitView, nks.window.moveToOtherGroup
1. Ctrl+\ ukáže druhý pohľad toho istého dokumentu v skupine vpravo. Oba pohľady majú spoločný text a históriu Späť.
2. Presunúť kartu do inej skupiny ju presunie do druhej skupiny (príkaz je v ponuke Okno).
3. Hranicu skupín sa dá ťahať myšou.
- Karty sa dajú preťahovať aj medzi skupinami.
- Skupina sa zruší, keď v nej nezostane karta.

## [settings.theme] Motív
commands: nks.settings.theme.system, nks.settings.theme.light, nks.settings.theme.dark
1. Zvoľte Nastavenia, Nastavenia a vo Vzhľade Motív, alebo v palete príkazov Motív podľa systému, Svetlý motív či Tmavý motív.
2. Zmena sa prejaví hneď a zapamätá sa.
- Podľa systému znamená, že sa program riadi nastavením systému.

## [settings.language] Jazyk rozhrania
commands: nks.settings.language.cs, nks.settings.language.en, nks.settings.language.sk, nks.settings.language.de, nks.settings.language.zh-CN
1. Otvorte Nastavenia (Ctrl+čiarka), kategóriu Vzhľad, a v Jazyku rozhrania vyberte Podľa systému, Čeština, English, Slovenčina, Deutsch alebo 简体中文.
2. Ponuky, hlásenia aj tento pomocník sa prepnú hneď.
- Predvolená voľba je podľa systému (nastavenie Jazyk rozhrania). Keď Textida jazyk systému nemá, spustí sa po anglicky. Zjednodušenú čínštinu dostane len systém so zjednodušeným písmom. Pomocník sa v čínskom rozhraní ukazuje po anglicky.

## [settings.profile] Profil správania
commands: nks.settings.profile.default, nks.settings.profile.pspad
1. Zvoľte Nastavenia, Nastavenia, Editor, Písanie a Profil správania, alebo v palete príkazov Profil správania: predvolený či Profil správania: PSPad.
- Profil PSPad mení: Home a End preskakujú medzi prvým znakom a krajom riadka, Backspace v odsadení maže po tabulačnú zarážku, Alt+ťahanie robí blokový výber, párové znaky sa dopĺňajú podľa PSPadu a niekoľko skratiek (Odstrániť riadok Ctrl+Y, Späť Alt+Backspace, Zalamovanie Ctrl+W, F8 značka, Ctrl+Shift+C blokový výber, Odsadenie Ctrl+Shift+I a U).
- Vlastné skratky v nastaveniach majú prednosť pred profilom.

## [settings.backup] Záloha konfigurácie
commands: nks.settings.backup, nks.settings.restore
1. Zvoľte Nastavenia a potom Zálohovať konfiguráciu a pomenujte súbor. Súbor ZIP má v názve dátum. Obsahuje nastavenia, klávesové skratky, používateľské premenné, externé nástroje, akcie pri uložení, pohľady na logy, makrá, recepty, klipy a dátové pluginy, pracovné priestory, vzdialené pripojenia a proxy.
2. Na inom počítači alebo po preinštalovaní zvoľte Nastavenia a potom Obnoviť konfiguráciu a vyberte súbor. Súbory sa vrátia pri ďalšom spustení: zvoľte Ukončiť a obnoviť, alebo Pri ďalšom spustení.
- Záloha neobsahuje heslá ani tokeny. Heslá zostávajú v systémovej kľúčenke. Hodnota v súboroch, ktorá obsahuje uložené heslo alebo ktorej názov hovorí, že ide o heslo, token alebo kľúč, sa vynechá a stavový riadok povie koľko. Po obnovení zadajte heslá znova (Vzdialené pripojenia a potom Nastaviť heslo).
- Obnovenie nahradí len súbory, ktoré záloha obsahuje. Konfigurácia z doby predtým sa najprv uloží do priečinka config-backups v profile.
- V zálohe nie je: žurnál, miestna história, zálohy súborov, kópie vzdialených súborov, relácie, logy a nainštalované pluginy.
- Zálohu z novšej verzie programu program odmietne.

## [view.output] Okno výstupu
commands: nks.view.toggleOutput
Okno výstupu je pruh pod editorom, do ktorého zapisujú úlohy a hľadania. Predvolene je skryté.
1. Stlačte Ctrl+Shift+Y, alebo zvoľte Zobraziť a Výstup.
2. Záložky Úlohy a Hľadanie prepínajú kanál. Súhrn hľadania v súboroch sa zapíše aj do kanála Hľadanie.
3. Tlačidlo Vymazať kanál vyprázdni, Zavrieť (alebo Esc) okno schová.
- Text sa dá vybrať a skopírovať. Prázdny kanál napíše Do tohto výstupu sa zatiaľ nič nezapísalo.
- Výstup sa číta zo súborov v profile, takže po páde programu, ktorý ho písal, zostane viditeľný.

## [view.pluginPanels] Panely pluginov
commands: nks.view.pluginPanels
Panel pluginu je zoznam alebo strom, ktorý plugin pošle editoru. Editor ho ukáže v ľavom stĺpci.
1. Zvoľte Zobraziť, Panely a Panely pluginov, alebo príkaz nájdite v palete. Zoznam ukáže panely, ktoré pluginy práve majú, a pri každom názov pluginu.
2. Vyberte panel a stlačte Enter. Otvorí sa s vybranou prvou položkou.
3. Šípky hore a dole prechádzajú položky, šípka vpravo a vľavo rozbalí a zbalí vetvu. Enter alebo dvojklik položku otvorí.
4. Esc v paneli ho zavrie a vráti vás do textu. Keď píšete v texte, panel zostane otvorený.
- Zásuvný modul, ktorý ešte nebeží, ale panel uvádza (aktivačná udalosť onPanel), je v zozname tiež, s riadkom „Spustí zásuvný modul, ten potom panel ukáže“. Keď ho vyberiete, modul sa spustí a panel sa otvorí, hneď ako ho pošle.
- Keď plugin položky obnoví, vybraná položka zostane vybraná.
- Úlohu pluginu zrušíte tlačidlom Zrušiť v stavovom riadku. Riadok potom pri úlohe píše, že sa ruší. Keď ju plugin čoskoro sám neukončí, ukončí ju editor a uvoľní jej miesto.
- Keď proces pluginu skončí, zmiznú jeho panely, položka stavového riadku aj úlohy.

## [view.fullscreen] Celá obrazovka
commands: nks.view.fullScreen
1. Stlačte F11, alebo zvoľte Zobraziť a Celá obrazovka.
2. Zmizne rám okna; zostane ponuka, karty, editor a stavový riadok. Písanie ide ďalej do editora.
3. Ďalšie F11 vráti predchádzajúci stav, aj maximalizované okno.
- Na macOS používa F11 systém; použite ponuku Zobraziť.

## [hex.open] Hex: otvorenie a pohyb
commands: nks.view.hex, nks.file.openAsHex
Na lište nad bežným súborom môžete prepínať medzi tlačidlami Text a Hex. Tlačidlo Hex nájdete aj pri súboroch Markdown, SVG, tabuľkách CSV a TSV a súboroch s dátovým stromom. Každý riadok v hexe ukazuje pozíciu v súbore, bajty v šestnástkovej sústave a príslušné znaky. Textida číta iba viditeľné riadky.
1. Stlačte Ctrl+K a potom Ctrl+H alebo zvoľte Zobraziť → Režim zobrazenia → Prepnúť hex a text. Opakovaním skratky sa z hexu vrátite. Pri bežnom súbore zostane história úprav rovnaká a výber sa prevedie podľa pozície bajtov.
2. Príkaz Súbor → Osobitné otvorenie → Otvoriť v hex zobrazí priamo bajty vybraného súboru. Z príkazového riadka použite --hex, prípadne s --offset.
3. Súbor, ktorý vyzerá binárne (nulový bajt v prvých 8 000 bajtoch), ponúkne lišta nad dokumentom: Otvoriť v hex, alebo Nechať ako text.
- Šípky, PageUp a PageDown, Home a End (na riadku), Ctrl+Home a Ctrl+End (celý súbor). Shift rozširuje výber. Tab prepína medzi stĺpcom bajtov a znakov.
- Vystrihnúť, Kopírovať a Vložiť pracujú s bajtmi; medzi dvoma hexmi sa prenesú presne.

## [hex.find] Hex: hľadanie a skok na offset
- Ctrl+F otvorí vyhľadávací panel v režime bajtov (označený Hex, bez prepínačov pre text). Zadajte bajty šestnástkovo (50 4B ?? 04, ?? je ľubovoľný bajt), text v úvodzovkách, číslo s typom (0x1F40 i32) alebo regulárny výraz medzi lomkami. Pri písaní počítadlo hovorí, aká dlhá môže byť zhoda, alebo prečo je zadanie odmietnuté. Enter nájde ďalšiu zhodu, Shift+Enter predchádzajúcu, Esc panel zavrie. Prepnutie na kartu, ktorá nie je hex (alebo naopak), panel zavrie. Ctrl+H ďalej otvára okná nahradenia.
- F3 a Shift+F3 nájdu ďalšiu a predchádzajúcu zhodu, s panelom otvoreným aj zavretým. Stavový riadok aj počítadlo panela napíšu Zhoda 1 z 4, alebo Aspoň N zhôd, keď hľadanie došlo na limit.
- Ctrl+G otvorí Prejsť na offset. Zápis: 0x1F40, +0x100 (od kurzora), end-512, 50%, 4K, sel (začiatok výberu), val (štvorbajtová hodnota pod kurzorom).
- Nenájdené: zhoda nie je. Neplatný vzor alebo Neplatný výraz: opravte zápis. Offset leží mimo súboru: zadajte menšiu hodnotu. Súbor sa medzitým zmenil na disku, výsledok hľadania sa zahodil: hľadanie zopakujte.
- Zástupný znak *: 50 4B * 04 znamená 0 až N bajtov medzi 4B a 04. N je nastavenie Najdlhší zástupný znak * v hex hľadaní; kým je 0 (nezvolené), platí vstavená predvolená hodnota 256 bajtov. *{2,8} zapíše vlastný rozsah a nastavenie nepotrebuje.
- Vzor medzi lomkami je regulárny výraz nad bajtmi, napríklad /\x50\x4B[\x01-\x08]/. Bajt je znak 0 až 255, . je jeden ľubovoľný bajt (aj 0A a 0D), \xHH je bajt a [...] množina bajtov. Skupiny, |, ? * + {n,m} a \n \r \t \0 \d \w \s fungujú; ^ a $ sú začiatok a koniec súboru (pri nahrádzaní výberu); \b, spätné odkazy a lookaround nie, pretože bajty nemajú riadky ani slová. Otvorené opakovanie (.*, +, {n,}) siaha najviac na N bajtov. Zhoda potrebuje aspoň jeden bajt a zhody sa smú prekrývať.
- Ctrl+H nahrádza bajty: najprv vzor (rovnaké tvary ako Hľadať), potom náhradu hexom, textom v úvodzovkách alebo číslom; prázdna náhrada zhody zmaže. Ak je niečo vybrané, hľadá sa len vo výbere.
- Náhľad vypíše každú zhodu s pôvodnými a novými bajtmi a upozorní, keď sa zmení dĺžka súboru. Nahradiť všetko zapíše všetko jedným krokom späť. Ak sa súbor po náhľade zmenil, nenahradí sa nič. Zhody, ktoré sa prekrývajú s predchádzajúcou, sa vynechajú.
- V režime prepisovania musí mať náhrada dĺžku zhody; dĺžku zmeníte po zapnutí režimu vkladania (kláves Insert).

## [hex.edit] Hex: úpravy
commands: nks.hex.toggleInsert
1. Kláves Insert (na macOS ⌥⌘I) prepína medzi PREPIS a VKLADANIE; stav je vidieť v stavovom riadku.
2. V prepise sa bajty prepisujú a dĺžka súboru sa nemení. Na konci súboru program napíše, že prepis nemení dĺžku súboru, a nech zapnete vkladanie.
3. Delete a Backspace v prepise sa opýtajú: Vynulovať (dĺžka zostane), alebo Zmazať (súbor sa skráti).
4. Ak vložíte viac bajtov, než zostáva do konca súboru, program sa opýta: Predĺžiť súbor, alebo Vložiť len to, čo sa zmestí.
- Znak v stĺpci znakov, ktorý kódovanie nezapíše, program odmietne: Znak nejde zapísať v kódovaní.
- Späť a Znova fungujú. Zmenené bajty sú podfarbené a podčiarknuté.
- Keď sa súbor práve ukladá, úpravy počkajú na koniec ukladania.

## [hex.inspector] Hex: inšpektor dát
commands: nks.hex.inspector
1. Ctrl+K a potom Ctrl+I otvorí alebo zavrie panel Inšpektor dát vpravo (len v hexe).
2. Ukáže hodnotu od kurzora ako rôzne typy: čísla, dátum, GUID, znak. Prepínač LE a BE volí poradie bajtov.
3. Hodnotu prepíšete v riadku: Enter ju zapíše, Esc zruší.
- Hodnota na konci súboru, ktorej chýbajú bajty, je neúplná a nedá sa prepísať. Neplatný zápis a hodnota mimo rozsahu typu sa ohlásia (napríklad Mimo rozsahu typu, Neplatný GUID, Dátum a čas v tvare RRRR-MM-DD HH:MM:SS).
- Hodnota, ktorá zaberie iný počet bajtov, než koľko prepisuje, vyžaduje režim vkladania.

## [hex.layout] Hex: vzhľad mriežky
commands: nks.hex.charset, nks.hex.layout, nks.hex.bytesPerRow8, nks.hex.bytesPerRow16, nks.hex.bytesPerRow24, nks.hex.bytesPerRow32, nks.hex.bytesPerRow48, nks.hex.bytesPerRow64, nks.hex.offsetFormat
Príkazy sú dostupné v hexe, v ponuke Hex, v stavovom riadku a v palete.
1. Otvorte súbor v hexe (téma Hex: otvorenie a pohyb).
2. Zvoľte Hex a potom Rozloženie hex: bajtov na riadok, zoskupenie, alebo v palete príkazov Kódovanie znakového stĺpca, prípadne kliknite na položku v stavovom riadku.
3. Vyberte hodnotu; mriežka sa prekreslí a ďalšie hex zobrazenie si voľbu pamätá.
- Kódovanie stĺpca znakov: výber kódovania, ktorým sa bajty ukazujú ako znaky.
- Rozloženie: bajtov na riadok (8, 16, 24, 32, 48, 64), zoskupenie po bajtoch a formát offsetov. Každá veľkosť má aj vlastný príkaz.
- Ctrl+koliesko myši nad hexom pridá alebo uberie jeden blok bajtov v riadku (jedno zoskupenie, najmenej 8) a riadok s kurzorom zostane na mieste. Strop nie je pevný, len šírka okna: keď sa ďalší blok nezmestí, koliesko nič neurobí.
- Podľa šírky okna: počet bajtov v riadku sleduje šírku okna a zaokrúhľuje sa nadol na násobok zoskupenia. Ručná voľba veľkosti alebo Ctrl+koliesko to vypne.
- Ctrl+Shift+koliesko mení veľkosť písma aj v hexe, rovnako ako Ctrl+=, Ctrl+- a Ctrl+0.
- Prepnúť offsety desiatkovo a hexadecimálne.
- Voľby si ďalšie hex zobrazenie pamätá.
- Mimo hexu sú príkazy stlmené.

## [hex.save] Hex: uloženie a zmeny pred uložením
commands: nks.hex.inspectChanges
1. Ctrl+S uloží hex. Ukladá sa na pozadí a okno ostáva použiteľné; Esc uloženie zruší skôr, než sa zapíšu dáta (Ukladanie zrušené, súbor zostal bez zmeny).
2. Súbor a Zmeny pred uložením ukáže, čo uloženie zapíše: zmenené úseky so starými a novými bajtmi a spôsob zápisu.
- Ak sa menia len hodnoty bajtov, uloží sa na mieste (Uložené na mieste, zmenených N B) a pôvodné bajty sa najprv zapíšu do žurnálu, aby sa uloženie po páde dalo dokončiť alebo vrátiť.
- Ak sa mení dĺžka, uloží sa nový súbor, ktorý sa atomicky vymení.
- Pred prepísaním menšieho súboru vznikne záloha; ak sa nepodarí, súbor zostane bez zmeny.

## [hex.copyAs] Hex: kopírovanie, vkladanie a export ako
commands: nks.hex.copyAs, nks.hex.pasteAs, nks.hex.exportSelection
1. Hex, Kopírovať výber ako dá vybrané bajty do schránky ako text: hex reťazec, pole pre C, C#, Javu, Python, Rust, Go, JavaScript alebo Pascal, Base64, Intel HEX, Motorola S-record alebo hexdump.
2. Hex: Vložiť ako prečíta schránku ako hex text, Base64 alebo pole zo zdrojového kódu a vloží bajty rovnako ako Ctrl+V.
3. Hex: Exportovať výber zapíše výber do súboru, binárne alebo v jednej z textových podôb. Beží na pozadí a Esc ho zruší.
- Intel HEX, S-record a hexdump nesú ako adresu offset každého bajtu v súbore; Intel HEX a S-record majú 32-bitové adresy, takže výber za 4 GiB sa odmietne.
- Výber, ktorého text by sa do schránky nezmestil, sa odmietne s radou ho exportovať.
- Pole vložené zo zdrojového kódu môže obsahovať čísla desiatkovo, hex v tvare 0x aj $ a binárne v tvare 0b; číslo mimo -128 až 255 vloženie zastaví.

## [hex.fill] Hex: vyplnenie a operácie nad výberom
commands: nks.hex.fill, nks.hex.operate
1. Hex: Vyplniť výber vyplní výber vzorom z hex bajtov alebo textu, zopakuje výber za sebou, zapíše náhodné bajty alebo čísla s krokom. Bez výberu vyplní vzor s * a počtom toľko bajtov pri kurzore (v režime vkladania ich vloží).
2. Hex: Operácie nad výberom vykonajú XOR, AND, OR, NOT, pripočítanie, posun alebo rotáciu o 1 až 7 bitov (pri každom bajte) alebo prehodenie poradia bajtov po 2, 4 alebo 8. Operandy sa opakujú po celom výbere.
3. Dialóg pred potvrdením ukáže, koľko bajtov sa zmení. Každé vyplnenie aj operácia je jeden krok späť a vyplnené bajty zostanú vybrané.
- Vyplnenie väčšie než 256 MiB sa drží ako vzor a dĺžka, nie ako bajty, takže ani 5 GiB nestojí pamäť ani čas; uloženie ho zapíše ako nový súbor. Vrátenie takého vyplnenia aj krokov pred ním trvá do uloženia cez súbor.
- Náhodné bajty, čísla s krokom a operácie držia výber v pamäti a odmietnu viac než 2 GiB.

## [hex.checksum] Hex: kontrolné súčty a hashe
commands: nks.hex.checksum
1. Hex: Kontrolné súčty a hashe počíta nad výberom, alebo nad celým súborom, keď nie je nič vybrané: CRC-16, CRC-32, CRC-64 vo viacerých variantoch, CRC s vlastným polynómom, Adler-32, Sum-8/16/32, xxHash32, xxHash64, XXH3-64, XXH3-128, MD5, SHA-1, SHA-256, SHA-384 a SHA-512. Ponuka Nástroje, Text a výpočty, Vypočítať hash ponúka rovnaký zoznam pre textový pohľad.
2. Výpočet beží na pozadí a postup ukazuje stavový riadok; Esc ho zruší.
3. Výsledok sa dá skopírovať alebo porovnať s vloženou hodnotou; na medzerách, dvojbodkách, 0x a veľkosti písmen nezáleží. Textové zobrazenie ukazuje svoje hashe v tom istom dialógu.
- Každý variant CRC má pevný polynóm a parametre (šírka, začiatočná hodnota, zrkadlenie vstupu a výsledku, koncové xor) podľa katalógu algoritmov CRC.
- CRC s vlastným polynómom vezme šírku v bitoch a hex polynóm (nepárny), začiatočnú hodnotu, dva príznaky zrkadlenia (0 alebo 1) a koncové xor.

## [hex.bookmarks] Hex: záložky a farebné oblasti
commands: nks.hex.bookmarks.panel, nks.hex.bookmarks.edit, nks.hex.bookmarks.export, nks.hex.bookmarks.import
Záložka v hexe označí oblasť bajtov menom, farbou, poznámkou a typom, ako bola prečítaná v inšpektore dát.
1. Ctrl+F2 označí výber (bez výberu hodnotu, ktorú inšpektor dát ukazuje pri kurzore, alebo jeden bajt) a odstráni najužšiu záložku pod kurzorom, ak nejaká je. F2 a Shift+F2 skočia na ďalšiu a predchádzajúcu záložku.
2. Hex: vlastnosti záložky otvorí meno, farbu, poznámku a typ záložky pod kurzorom (bez nej vznikne nová).
3. Hex: panel záložiek (Ctrl+K a potom Ctrl+B) vypíše záložky s filtrom, ktorý hľadá v mene, poznámke a type. Enter alebo dvojklik vyberie oblasť, Delete ju odstráni.
4. Hex: exportovať záložky zapíše CSV (meno, farba, poznámka, typ, počiatočný a koncový offset) alebo, keď názov súboru končí na .json, JSON. Hex: importovať záložky prečíta obe formy a pridá oblasti, ktoré sa do súboru zmestia; prázdna oblasť, oblasť mimo súboru alebo už existujúca sa preskočí a stavový riadok ich spočíta.
- Oblasť je vykreslená vo farbe záložky s prúžkom hore, takže farba nie je jediné znamenie; stavový riadok pomenuje záložku pod kurzorom.
- Oblasti sledujú bajty: bajty vložené pred oblasť ju posunú, bajty vložené dovnútra ju predĺžia, úprava cez jej okraj sa do nej zahrnie, späť a znova ju vrátia. Oblasť, ktorej bajty boli všetky zmazané, zaniká.
- Záložky sa ukladajú do relácie (po reštarte sú späť), nikdy do súboru. Zmazať záložky odstráni všetky.

## [hex.map] Hex: mapa súboru a štatistika bajtov
commands: nks.hex.minimap, nks.hex.minimap.mode, nks.hex.statistics
Mapa je prúžok vedľa posuvníka, ktorý ukazuje celý súbor naraz v bunkách s výškou asi štyri pixely. Obdĺžnik označuje časť na obrazovke; klik alebo ťahanie tam posunie mriežku.
1. Hex: mapa súboru (Ctrl+K a potom Ctrl+G) mapu ukáže alebo skryje. Hex: mapa podľa entropie alebo druhu bajtov prepína, čo bunky ukazujú: entropiu bajtov (svetlá pre usporiadané dáta, výrazná pre komprimované alebo šifrované), alebo druh bajtu, ktorý tvorí väčšinu bunky (nulové bajty, text, riadiace bajty, vysoké bajty, FF).
2. Úzky pruh pri pravom okraji označuje zhody posledného hľadania, záložky v ich farbách a miesta zmenené od posledného uloženia.
3. Hex: štatistika bajtov (Ctrl+K a potom Ctrl+S) otvorí panel s histogramom výberu, alebo celého súboru, keď nie je nič vybrané: koľko zo 256 hodnôt bajtu sa vyskytuje, entropia v bitoch na bajt, najčastejšie hodnoty a podiely tried bajtov.
- Súbor do 1 GiB sa číta celý na pozadí. Pri väčšom súbore mapa najprv ukáže vzorku, pár blokov z každej bunky, a spresňuje sa, ako program číta ďalej, celkom najviac 1 GiB; bunka, ktorá sa ešte nečítala, je svetlá.
- Štatistika celého súboru nad 1 GiB sa nepočíta naraz: vyberte úsek.
- Mapa aj počítanie bežia vedľa okna a pri zmene súboru sa robia znova.

## [hex.template] Hex: šablóna štruktúry
commands: nks.hex.template, nks.hex.template.open
Panel štruktúry číta súbor podľa šablóny a ukáže jeho polia ako strom. Výber poľa označí jeho bajty v mriežke a posun kurzora v mriežke vyberie pole, ktoré ho obsahuje.
1. Hex: Šablóna štruktúry (Ctrl+J) panel otvorí, alebo zatvorí, keď už má fokus. Šablóna sa vyberie podľa magického čísla, potom podľa prípony súboru; zoznam nad stromom dovolí zvoliť inú a voľba sa pamätá pre danú príponu (nastavenie hex.structureTemplates, zapísané prípona=šablóna).
2. Pole s časťami (štruktúra alebo zoznam) sa číta až pri rozbalení, takže veľký súbor sa otvorí hneď. Dlhý zoznam sa ukáže ako rozsahy (položky[0..255]), ktoré sa rozbalia na prvky, a zoznam, ktorého prvky majú všetky rovnakú veľkosť, napríklad trojuholníky 3D modelu, môže mať milióny prvkov a otvorí sa aj tak hneď. Riadok ukazuje meno, hodnotu a sivo offset a dĺžku v bajtoch. Šípky hore a dole prechádzajú riadky, doprava a doľava polia otvárajú a zatvárajú, Enter vráti fokus do mriežky s označenými bajtmi poľa, Esc ho vráti bez označenia.
3. Pole, ktoré sa nedá prečítať, je červené s dôvodom, napríklad že presahuje koniec údajov alebo sa líši od očakávaných bajtov. Polia za ním sa nezobrazia, lebo ich miesto nie je známe.
4. Hex: Otvoriť súbor šablóny štruktúry vyzve na výber súboru .ksy (to isté robí tlačidlo pod zoznamom) a ponúkne jeho šablónu v zozname. Šablóna, ktorú nemožno použiť, sa pomenuje v poznámke pod zoznamom aj s riadkom, napríklad „nepodporované: process custom“. Takto otvorené šablóny zostanú v zozname do konca behu programu.
- Pribalené šablóny: hlavička BMP (s veľkosťou riadka), bloky PNG (IHDR, gAMA, tEXt), sekcie archívu ZIP, hlavičky Windows PE, hlavičky ELF (32 aj 64 bit, obe poradia bajtov, sekcia dynamic) a binárne STL. Súbor pinned.yaml vedľa šablón pri každej uvádza verziu, licenciu a použité konštrukcie. Napísali sme ich pre Textida a majú licenciu MIT ako program; šablóna iného projektu sa nekopíruje. Panel ukazuje súbor, verziu a licenciu použitej šablóny.
- Šablóny sú podmnožina formátu Kaitai Struct .ksy: celé čísla (u1 až u8, s1 až s8), desatinné čísla (f4, f8), celé čísla po bitoch (b1 až b64; za sebou, neopakujú sa), reťazce (str, strz), surové bajty, pevné bajty (contents), výčty (aj vnútri typu), vnorené typy, size, size-eos, repeat (eos, expr alebo until), if, switch-on s cases (kľúč _ je predvolená vetva), instances s pos (a io: _root._io) alebo value, meta endian (aj so switch-on a cases) a bit-endian a výrazy. Výrazy sú povolené v size, repeat-expr, repeat-until, if, pos, io, value a switch-on. Počítajú 64-bitové celé čísla, desatinné čísla, true/false a reťazce: + - * / %, << >> & | ^ ~, < <= > >= == !=, and or not, a ? b : c, zátvorky, čísla (desiatkovo, 0x, 0b a desatinné ako 1.5 alebo 2.5e-3), reťazce v úvodzovkách, mená skorších polí a inštancií, a.b, zoznam[i], enum::člen a typ::enum::člen, _parent, _root, _index, _ (posledný prvok v repeat-until), _io.pos, _io.size, _io.eof, .as<typ> (bez prevodu), .to_i pri reťazci, desatinnom čísle a pravdivostnej hodnote, .length pri reťazci, .size, .first a .last pri zozname. Desatinné číslo nikdy nie je size ani počet (použite .to_i) a % a bitové operátory berú len celé čísla. pos sa počíta od začiatku prúdu štruktúry (štruktúra so size je vlastný prúd). Reťazec alebo surové bajty môžu mať process: zlib pri reťazci alebo surových bajtoch so size (pole sa rozbalí; riadok ukáže prvé rozbalené bajty, reťazec sa smie rozbaliť najviac na 64 KiB, poškodený prúd je chyba poľa a zlib sa nedá spojiť s contents), process: xor(kľúč) s kľúčom 0 až 255, rol(bity) alebo ror(bity) s 0 až 7 bitmi; argument je výraz a môže pomenovať skoršie pole alebo _index. Riadok ukazuje bajty po procese a jeho rozsah sú stále bajty súboru; kľúč alebo počet bitov mimo rozsahu je chyba na poli. Process štruktúry alebo poľa, ktorého typ závisí od switch-on, nejde. Polia v zápise, iné metódy, iný process (vlastný) a všetko ostatné, čo nie je uvedené, sa odmietne s riadkom šablóny, napríklad „nepodporované: process custom“. Delenie nulou, chýbajúce pole alebo zlý druh hodnoty dá chybu na danom poli; obrovský size alebo počet skončí chybou limitu. Inštancie sú vypísané za poľami.
- Čítanie skončí hláškou, keď šablóna vnára príliš hlboko, opakuje jedno pole príliš často, číta reťazec, množstvo práce alebo množstvo pamäte nad pevným limitom, alebo jeden uzol trvá príliš dlho (3 sekundy). Uzly sa čítajú na pozadí: kým uzol trvá dlhšie než chvíľku, jeho riadok hovorí „Číta sa...“ a okno zostáva použiteľné.

## [hex.compare] Hex: binárne porovnanie
commands: nks.hex.compare.file, nks.hex.compare.saved
Dve hex mriežky vedľa seba, ktoré sa posúvajú spoločne, s rozdielmi podfarbenými a vypísanými dole.
1. Hex: porovnať so súborom sa spýta na súbor a porovná ho s dokumentom aktívnej karty (aj s jeho neuloženými zmenami). Hex: porovnať s uloženým súborom porovná dokument s jeho vlastným súborom na disku, takže vidíte presne, čo by budúce uloženie zmenilo.
2. So zarovnaním (predvolené) hľadá bajty, ktoré jeden súbor vložil alebo zmazal, takže vložený blok sa ukáže ako vloženie a bajty za ním sa nehlásia ako zmenené. Bajt po bajte porovnáva každý offset s rovnakým offsetom v druhom súbore, čo sa hodí na súbory s pevným rozložením. Použije sa pri každom súbore nad 256 MiB, ktorý režim so zarovnaním nečíta.
3. Zoznam pomenuje každý rozdiel: zmenené, vložené alebo zmazané, s jeho rozsahom v ľavom a v pravom súbore. Enter na riadku, F8 a Shift+F8 (alebo tlačidlá) skočia na ďalší a predchádzajúci rozdiel v oboch mriežkach.
- Posun jednej mriežky posunie druhú na rovnaké miesto v druhom súbore; pri vložených bajtoch je to zodpovedajúce miesto, nie rovnaký offset.
- Mriežky sú len na čítanie. Mapa vedľa každej mriežky označuje rozdiely.
- Zoznam končí na 1 000 000 rozdieloch (okno to povie); dva nesúvisiace súbory by inak zaplnili pamäť.
- Dve revízie súboru z miestnej histórie sa v hexe porovnať nedajú. Porovnať v miestnej histórii porovnáva text (téma Miestna história).

## [hex.access] Hex: klávesnica a čítačka obrazovky
commands: nks.hex.toggleColumn, nks.hex.selectTo, nks.hex.minimap.focus
Všetko v hexe sa dá ovládať klávesnicou. Táto téma uvádza, čo nie je zrejmé, a čo dostane čítačka obrazovky. Overené je cez prístupnostný strom programu, s NVDA ani VoiceOverom samotným zatiaľ nie.
1. Hex: prepnúť medzi stĺpcom hex a stĺpcom znakov (Tab v mriežke) presunie kurzor medzi stĺpec bajtov a stĺpec znakov. Mriežka si ponechá klávesnicu a zmena sa oznámi.
2. Hex: vybrať po offset (Ctrl+K a potom Ctrl+A) sa opýta na offset a vyberie bajty od kurzora po neho: +0x100 vyberie 256 bajtov, end vyberie do konca súboru. Zápis je rovnaký ako pri príkaze Prejsť na offset (Ctrl+G); offset mimo súboru sa odmietne.
3. Hex: prejsť na mapu súboru (Ctrl+K a potom Ctrl+F) dá klávesnicu na mapu: šípky hore a dole posunú kurzor o obrazovku, Page Up a Page Down o desatinu súboru, Home a End na konce, Esc späť do mriežky.
### Klávesnica
- Šípky sa posúvajú o bajt alebo riadok, Ctrl+Left a Ctrl+Right o skupinu, PageUp a PageDown o obrazovku, Home a End v rámci riadku, Ctrl+Home a Ctrl+End po celom súbore. Shift rozširuje výber. Ctrl+A vyberie všetko.
- Tab prepína medzi stĺpcom bajtov a stĺpcom znakov a zostáva v mriežke (to isté z palety robí Hex: prepnúť medzi stĺpcom hex a stĺpcom znakov). F6 opustí mriežku a prejde na ďalšiu časť okna, Shift+F6 vracia. V paneli vedľa mriežky sa Tab pohybuje medzi jeho ovládacími prvkami a Esc vracia do mriežky.
- Ctrl+G prejde na offset. Hex: vybrať po offset (Ctrl+K a potom Ctrl+A) vyberie bajty od kurzora po offset: +0x100 vyberie 256 bajtov, end vyberie do konca súboru. Ctrl+F hľadá bajty a F3 pokračuje.
- Kláves Insert prepína medzi prepisom a vkladaním (na macOS ⌥⌘I). Každá akcia hexu je v palete príkazov (Ctrl+Shift+P) a, ak ju má, aj v ponuke.
- Panely sa otvárajú z klávesnice: Inšpektor dát klávesmi Ctrl+K a potom Ctrl+I, záložky Ctrl+K a potom Ctrl+B, šablóna štruktúry Ctrl+J, mapa súboru Ctrl+K a potom Ctrl+G. Ctrl+K a potom Ctrl+F dá klávesnicu na mapu: šípky hore a dole posunú kurzor o obrazovku, Page Up a Page Down o desatinu súboru, Home a End na konce, Esc späť do mriežky.
### Čítačka obrazovky
- Mriežka je jeden upraviteľný prvok. Jeho hodnotou je bajt pod kurzorom: offset, bajt hexadecimálne, jeho hodnota desiatkovo a znak; výber pridá svoju dĺžku a prvý a posledný offset, bajt zmenený od posledného uloženia sa označí ako zmenený. Popis uvádza riadok, pozíciu v riadku, stĺpec a režim úprav.
- Skrytá hodnota súboru .env sa číta ako skrytá hodnota, nikdy ako bajty.
- Zmena režimu alebo stĺpca, výsledok hľadania a úprava odmietnutá, pretože zobrazenie je len na čítanie, sa oznámia bez toho, aby sa pohla klávesnica.
- Mapa je posuvník, ktorého hodnotou je miesto mriežky v súbore v percentách. Popis hovorí, čo bunky ukazujú a koľko zhôd, záložiek a zmenených miest mapa označuje.
### Vysoký kontrast
- Zmenené bajty sú podfarbené a podčiarknuté, záložka má nad sebou prúžok a mapa si ponecháva rámik. Vo vysokom kontraste sa druhy bajtov líšia nielen farbou: 00 je podčiarknutá, FF tučná a riadiaci bajt kurzívou.

## [tools.run] Nástroje: spustenie externého programu
commands: nks.tools.run, nks.tools.stop
1. Nástroje, Spúšťanie nástrojov, Spustiť nástroj ponúkne nástroje zapísané v súbore tools.json v priečinku profilu. Posledný riadok ten súbor otvorí; prvýkrát do neho zapíše prázdny, ktorý doplníte.
2. Nástroj má id, title, executable a args (zoznam: jedna položka je jeden argument). Voliteľné sú cwd (adresár, kde pobeží; bez neho priečinok aktuálneho súboru), timeoutSeconds (bez neho nie je žiadny časový limit) a logPattern (pozri Vzor LOGu). Príklad: {"externalTools": [{"id": "build", "title": "Build", "executable": "dotnet", "args": ["build", "${File}"], "cwd": "${FileDir}", "timeoutSeconds": 120}]}
3. V executable, args a cwd zastupujú premenné ${File} (úplná cesta), ${FileDir}, ${FileName}, ${FileBase}, ${FileExt}, ${Line} a ${Column} aktuálny dokument; ${Selection} je vybraný text (môže mať viac riadkov), ${Word} slovo pod kurzorom a ${ProjectRoot} najbližší priečinok nad súborom (alebo jeho vlastný), ktorý má .textida alebo .git; $$ je znak dolára. Argument zostane jedným argumentom, nech hodnota obsahuje čokoľvek, aj medzery a úvodzovky: žiadny shell sa nepoužíva. Neznáma premenná alebo taká, ktorá sa nehodí (${File} pri dokumente bez súboru, ${Selection} bez výberu, ${Word} mimo slova), zastaví spustenie skôr, než sa čokoľvek začne. Platia tu aj premenné klipov a receptov (file.path, date, datetime, selection, user.name a vaše vlastné premenné) s rovnakou hodnotou ako tam. Vlastná premenná rovnakého mena má prednosť aj pred ${File} a ďalšími. Keď sa súbor vlastných premenných nedá prečítať, nástroj sa nespustí a výstup povie prečo.
4. Nástroj, ktorého príkaz a adresár ešte nebežali, sa ukáže s oboma a spustí sa až po vašom potvrdení. Potvrdenie platí, kým sa nezmení definícia alebo program, na ktorý vedie.
5. Výstup ide riadok po riadku na kartu Úlohy v okne výstupu, nakoniec s kódom ukončenia a časom. Tlačidlo Zastaviť v tom okne alebo príkaz Zastaviť bežiaci nástroj ukončí program aj všetko, čo spustil; to isté urobí časový limit.
- Dávkové súbory (.bat, .cmd) sa spúšťajú cez cmd.exe a každý argument sa preň uzavrie do úvodzoviek, takže medzery, úvodzovky a znaky ako & | < > ^ % prejdú bez zmeny. Argument s koncom riadka alebo iným riadiacim znakom sa odmietne pred spustením; rovnako argument s !, keď dávka zapína oneskorené rozvinutie.
- Názov programu bez cesty sa hľadá len v PATH, nikdy v pracovnom adresári.
- Výstup sa číta ako UTF-8, ak nástroj neuvádza iné kódovanie ("outputEncoding": "windows-1250") alebo nie je zadané nastavenie Predvolené kódovanie výstupu nástrojov. Nástroj bez timeoutSeconds dostane nastavenie Predvolený časový limit nástrojov (0: bez limitu). Beží vždy len jeden nástroj.

## [tools.logPattern] Vzor LOGu: kliknutie na chybu vo výstupe
commands: nks.tools.logPattern
1. Vzor LOGu pre výstup otvorí skúšku vzoru s posledným výstupom nástrojov ako ukážkou. Každý riadok ukážky ukáže súbor, riadok a stĺpec, ktoré v ňom vzor našiel, alebo že nenašiel nič.
2. Maska sa porovnáva zľava a bez ohľadu na veľkosť písmen. * preskočí ľubovoľný text až po ďalšiu pevnú časť masky. %F je názov súboru, až po ďalšiu pevnú časť. %D je disk (C: nasledované lomkou) pred ním. %L je riadok a %C stĺpec (číslice). %S preskočí medzery a tabulátory. %E ukončí masku. Maska potrebuje %L; bez %F mieri na súbor, ktorý bol otvorený. Príklady: %F:%L:%C:* pre main.c:12:5: error, *] %F(%L) pre [Error] a.pas(346): text.
3. Druhý jazyk je regulárny výraz so skupinami line (povinná), file a column.
4. Použiť pre výstup zariadi, že vzor platí pre riadky v okne výstupu: kliknutie na riadok alebo Enter otvorí súbor na tom riadku. Relatívny názov súboru sa hľadá v adresári, kde nástroj bežal, potom v priečinku súboru, ktorý bol otvorený pri spustení, potom medzi otvorenými dokumentmi podľa názvu.
- Nástroj môže mať vzor vlastný: v tools.json "logPatterns": [{"id": "gcc", "title": "gcc", "syntax": "mask", "pattern": "%F:%L:%C:*"}] a v nástroji "logPattern": "gcc". Bez "syntax" je vzor regulárny výraz.

## [tools.edit] Nástroje: úprava definícií, typované premenné, nástroje z priečinka
commands: nks.tools.edit
1. Nástroje, Spúšťanie nástrojov, Upraviť definície nástrojov otvorí jeden editor nástrojov zo súboru tools.json. Nový, Uložiť a Zmazať zapisujú súbor hneď. Riadok pod formulárom ukáže príkaz presne tak, ako by sa spustil pre otvorený súbor, alebo prečo sa teraz nedá spustiť. Editor aj Spustiť nástroj berú rovnakú definíciu, takže nástroj sa z oboch spustí s rovnakými argumentmi.
2. Definícia môže deklarovať premenné, jednu na riadok: Názov:text alebo Názov:path, prípadne s =hodnota (hodnota smie používať ďalšie premenné, napríklad Out:path=${FileDir}/out). Bez hodnoty sa vezme používateľská alebo vstavaná premenná rovnakého mena. Poradie je: deklarovaná hodnota, premenné projektu (Upraviť premenné projektu), vaše vlastné premenné (Upraviť používateľské premenné), vstavané. V executable, args a cwd ju použijete ako ${Názov}.
3. Text je jeden riadok. Cesta je jeden neprázdny riadok bez znakov * ? " < > | . Hodnota zlého typu zastaví spustenie skôr, než čokoľvek začne, a výstup menuje premennú.
4. Priečinok otvoreného súboru alebo priečinok nad ním môže obsahovať .textida/tools.json s nástrojmi rovnakého tvaru. Ukážu sa v Spustiť nástroj, ale spustia sa až po potvrdení príkazu a adresára, aj keď rovnaký text máte vo vlastnom súbore. Ak sa definícia zmení vrátane premenných, opýtame sa znova. Tieto nástroje sa v editore upraviť nedajú.
- Prázdny argument sa v editore napísať nedá. Uloženie zahodí komentáre v tools.json.
- Pole Kódovanie výstupu pomenúva kódovanie, v ktorom sa výstup číta (utf-8, windows-1250, ibm852); meno, ktoré systém nepozná, sa odmietne. Prázdne: predvolené z nastavení.

## [tools.make] Makefile: spustenie cieľa
commands: nks.tools.makeTargets, nks.tools.makeRepeat
1. Nástroje, Spúšťanie nástrojov, Spustiť cieľ Makefile vypíše ciele Makefile k otvorenému súboru: samotný súbor, keď je Makefile (Makefile, GNUmakefile, *.mk, *.mak), inak najbližší GNUmakefile, makefile alebo Makefile v jeho priečinku alebo v priečinkoch nad ním. Hľadanie končí v koreni projektu (priečinok s .textida alebo .git). Ak je Makefile otvorený, ciele sa čítajú z textu karty. Vybraný cieľ spustí ako make -f s týmto súborom a cieľom v priečinku Makefile.
2. Zopakovať posledný cieľ Makefile spustí naposledy spustený cieľ znova.
3. Beh ide cez spúšťač nástrojov: príkaz sa ukáže a prvýkrát sa potvrdzuje, výstup ide do karty Úlohy, Zastaviť ukončí make aj všetko, čo spustil.
4. Riadok výstupu, ktorý menuje súbor a riadok (main.c:12:5: error, Makefile:7:), otvorí to miesto klikom alebo Enterom. Rekurzívny make hlási „Entering directory“ a „Leaving directory“; relatívny názov súboru za takým riadkom sa hľadá v tom priečinku.
- Make musí byť nainštalovaný a v PATH, alebo uvedený v nastavení Program make (napríklad mingw32-make). Zvláštne ciele (.PHONY), vzorové pravidlá a názvy s premennou alebo zástupným znakom sa nevypisujú. Potvrdenie sa viaže na príkaz a na obsah Makefile na disku (v otázke je začiatok jeho SHA-256): keď sa súbor zmení, otázka príde znova a starý súhlas platí zase, keď sa bajty vrátia k pôvodným. Súbory, ktoré Makefile vkladá, sa nehliadajú, ani zmena po položení otázky. Text neuloženej karty nie je to, čo make spustí.

## [packages.registry] Manifesty balíkov: názvy, verzie a značka novšej verzie
commands: nks.packages.lookup, nks.packages.refresh, nks.packages.revoke
1. V súboroch package.json, composer.json, requirements.txt, .csproj, go.mod, Cargo.toml, Gemfile, pubspec.yaml, pom.xml, build.gradle a build.gradle.kts sa editor vie opýtať registra balíkov (npm, Packagist, PyPI, NuGet, proxy Go, crates.io, RubyGems, pub.dev, Maven Central) na názvy a verzie. V pom.xml sa dopĺňajú len verzie (skupina a artefakt sú dva prvky); v súbore Gradle sa dopĺňa aj celé skupina:artefakt. Novšia verzia sa hľadá len pri verzii napísanej celej, nie pri rozsahu, premennej ako ${project.version} ani chýbajúcej verzii. Bez vášho súhlasu sa nič neposiela: Nástroje, Dáta a schémy, Skontrolovať verzie balíkov ukáže servery a opýta sa raz pre každý register.
2. Po súhlase ponúkne Ctrl+J v názve položky názvy z registra a vo verzii verzie toho balíka, od najnovšej. PyPI a proxy Go nemajú vyhľadávanie: názov sa ponúkne len vtedy, keď napísaný text je celý názov.
3. Položka s presne zadanou verziou (1.2.3, ==1.2.3, v1.2.3), pre ktorú existuje novšie vydanie, dostane informačnú značku na verzii. Rozsahy (^, ~, >=) sa neznačia. Predbežná verzia sa za novšiu neberie, kým existuje vydanie. Kontrola beží, keď prestanete písať.
4. Odpovede sa držia v cache v pamäti, najviac do limitu veľkosti (najstaršie odpadnú prvé), len obmedzený čas a najdlhšie do zatvorenia editora. Ponuka alebo značka z cache to hovorí („cache“). Obnoviť verzie balíkov zahodí cache toho registra a opýta sa znova.
5. Zakázať dotazy na registre a sťahovanie schém vezme späť všetky súhlasy a zahodí cache. Použije sa sieťový proxy z príkazu Sieťový proxy. S používateľským menom idú dotazy cez editor, ktorý sa prihlási uloženým heslom. Keď proxy prihlásenie odmietne alebo používateľské meno nemá uložené heslo, kontrola to povie a nič sa nepýta.
- Nič sa nesťahuje ani neinštaluje, nehľadajú sa zraniteľnosti a go mod download sa nikdy nespúšťa. K registru sa dostanú len názvy balíkov, napísaný text a vaša sieťová adresa.
- Register, ktorý zlyhá, nič neponúkne; Skontrolovať verzie balíkov napíše chybu do stavového riadka.

## [tools.schema] Schémy pre JSON, YAML a TOML: kontrola, dopĺňanie a popisy
commands: nks.schemas.allow
1. Súbor JSON, JSONC, TOML alebo YAML sa kontroluje podľa schémy, ktorá mu patrí. Súbor môže schému pomenovať sám („$schema“ na začiatku súboru JSON, komentár „# yaml-language-server: $schema=ADRESA“ v YAML, „#:schema ADRESA“ v TOML); inak rozhoduje názov súboru (package.json, Cargo.toml, workflow GitHubu, súbory Claude Code, MCP a Codexu a krátky zoznam bežných konfiguračných súborov). Stavový riadok ukáže názov schémy, alebo „bez schémy“. Nález je podčiarknutý a jeho bublina hovorí miesto, pri syntaktickej chybe aj riadok a stĺpec.
2. Ctrl+J ponúkne kľúče, ktoré schéma v objekte okolo kurzora dovoľuje, a tam, kde sa píše hodnota, aj povolené hodnoty (hodnoty enum, true a false). Keď myš chvíľu stojí na kľúči alebo hodnote, ukáže sa, čo o nej schéma hovorí: popis, typ, povolené hodnoty a predvolená hodnota.
3. Schémy package.json, Cargo.toml, workflow GitHubu a súborov agentov sú súčasťou editora. Schéma iného známeho súboru a schéma, ktorú súbor pomenuje adresou, sa stiahne až po vašom súhlase. Dovtedy stavový riadok hovorí „stiahnutie nie je povolené“ a Nástroje, Dáta a schémy, Povoliť stiahnutie schémy ukáže server a opýta sa raz pre každý server. Zakázať dotazy na registre a sťahovanie schém vezme späť všetky súhlasy. Schéma, ktorú súbor pomenuje cestou, sa číta z disku a súhlas nepotrebuje.
4. Stiahnutá schéma sa ukladá do tohto počítača, najviac do limitu veľkosti (najstaršie sa mažú prvé), a kým je čerstvá, použije sa bez dotazu. Keď server neodpovie, použije sa uložená kópia a stavový riadok to hovorí. Použije sa sieťový proxy z príkazu Sieťový proxy, aj s používateľským menom (dotazy idú cez editor).
5. Syntaktická chyba v súbore JSON, JSONC, TOML alebo YAML sa podčiarkne aj vtedy, keď žiadna schéma neplatí. YAML s kotvami, tagmi alebo zložitými kľúčmi sa čítať nedá: taký súbor sa nekontroluje a stavový riadok to hovorí.
6. Vlastné pravidlá: nastavenie Mapovanie schém (Nastavenia, hľadajte „schéma“) priraďuje súborom schémy. Zapíšte MASKA=SCHÉMA, oddelené bodkočiarkami alebo zalomením riadka, napríklad `*.cfg=package.json; config/**=https://example.test/a.json as yaml`. MASKA je názov súboru, koniec cesty alebo priečinok s /**. SCHÉMA je id známej schémy, adresa alebo cesta k súboru; koncovka as json, jsonc, toml, yaml alebo markdown určuje, ako sa súbor číta. Prvé vyhovujúce pravidlo má prednosť pred schémami, ktoré editor pozná; pred pravidlom vyhráva len $schema zapísané v súbore. Pravidlo zapísané inak sa preskočí a stavový riadok ho menuje. Zmena sa na otvorené súbory prejaví hneď.
- Rozumie sa podmnožine JSON Schema: typy, enum, required, properties, items, oneOf, anyOf, allOf, if/then, $ref a pattern. $ref môže pomenovať iný súbor schémy v tomto počítači (od súboru schémy) alebo adresu; adresa sa stiahne až po vašom súhlase s jej serverom, ako je napísané vyššie, a schéma, ktorá prišla zo siete, nikdy nečíta súbor. Dokument sa číta raz, takže odkazy do kruhu skončia; dĺžka reťazca dokumentov aj ich počet sú obmedzené. Odkaz, ktorý nejde sledovať, nič nepožaduje; ak chýba len súhlas so serverom, stavový riadok hovorí „stiahnutie nie je povolené“. Kotvy (#názov) sa nesledujú.

## [packages.scripts] Skripty balíka: npm a Composer
commands: nks.packages.script
1. S otvoreným súborom package.json alebo composer.json vypíše Nástroje, Dáta a schémy, Spustiť skript balíka jeho skripty. Vybraný sa spustí ako npm run názov alebo composer run-script názov v priečinku súboru.
2. Ide to cez spúšťač nástrojov ako nástroj z projektového priečinka: príkaz, priečinok a súbor, z ktorého skript pochádza, sa ukážu a treba ich potvrdiť. Potvrdenie je viazané na text skriptu, takže zmenený skript sa opýta znova. Výstup ide do karty Úlohy; Zastaviť ho ukončí.
- npm alebo Composer musí byť nainštalovaný. Na Windows sú obidva dávkové súbory; editor spustí Node s npm-cli.js, alebo PHP s composer.phar, z priečinka dávkového súboru, takže funguje aj názov skriptu s koncom riadka alebo s !. Bez tohto štandardného usporiadania sa dávka spustí cez cmd.exe.

## [plugins.manager] Správca pluginov: inštalácia, aktualizácia, návrat a odobratie pluginov
commands: nks.plugins.manage
1. Nástroje, Správca pluginov vypíše pluginy dodávané s editorom aj tie, ktoré ste nainštalovali, a oprávnenia každého z nich. Príkazom Nainštalovať plugin zo ZIP sa pridá ďalší.
2. ZIP sa rozbalí do prípravného priečinka a skontroluje skôr, než čokoľvek z neho beží: každá cesta musí zostať v priečinku pluginu, odkazy sa odmietajú, veľkosť aj počet súborov sú obmedzené, manifest nkspad-plugin.json musí ležať v koreni ZIP a byť platný a ID nesmie patriť vstavanému pluginu. Každý problém má vlastné hlásenie a nič sa neinštaluje.
3. Potom editor ukáže oprávnenia, o ktoré plugin žiada, a čaká na vašu odpoveď. Kým nepovolíte, nič z pluginu nebeží. Oprávnenie upravovať a vytvárať súbory v pracovných priečinkoch (workspace.files) udeľuje tu používateľ, rovnako ako každé iné. Ak bol ZIP stiahnutý (na Windows značka Mark of the Web), dialóg to povie.
4. Po výbere nainštalovaného pluginu ho môžete zapnúť alebo vypnúť, aktualizovať z novšieho ZIP, vrátiť na predchádzajúcu verziu, zmeniť jeho oprávnenia alebo odinštalovať. Nová verzia sa rozbalí vedľa starej a aktívna je, až keď sa načíta; stará zostane pre návrat. Aktualizácia sa pýta len na oprávnenia, na ktoré ste sa ešte nepýtali; skoršie odpovede platia ďalej.
5. Odobraté oprávnenie hneď zastaví nové požiadavky pluginu a zruší tie, ktoré čakajú. Plugin bez oprávnenia dostane chybu, nie prázdny výsledok. Vypnutie ukončí proces; odinštalácia zmaže len priečinok daného pluginu.
6. Príkaz nainštalovaného pluginu, ktorý smie čítať alebo upravovať dokumenty, pracuje s aktívnou kartou. Plugin ten dokument vidí len počas príkazu. Zmenu, ktorú navrhne, ukáže kontrola zmien a zapíše sa, až ju použijete. Priama úprava (document.edit.direct) je jeden krok späť. Keď plugin skončí skôr, než sa rozhodnete, jeho návrh zmizne a nič sa nezapíše.
- Oprávnenia sú záznam toho, čo ste povolili, nie izolácia: plugin je program, ktorý beží s právami vášho používateľa. Inštalujte len pluginy, ktorým dôverujete. Podpisy sa zatiaľ nekontrolujú. Príkazy, položky ponúk, klávesy a nastavenia pluginu sa objavia, keď ho nainštalujete alebo zapnete, a zmiznú, keď ho vypnete alebo odstránite; aktualizácia ich nahradí, reštart nie je potrebný. Plugin s procesom môže priniesť aj klipy, prevodníky a externé nástroje; tie bežia bez spustenia procesu.
- Zmena pracovného priestoru od pluginu (úpravy, nové súbory, premenovanie a mazanie vo viacerých súboroch) sa skontroluje ako celok skôr, než ju uvidíte, a ako celok sa odmietne, keď jedna časť nie je povolená. Menuje cestu mimo pracovných priečinkov (aj keď z nich vedie von odkaz v ceste), súbor, ktorého obsah alebo revízia nie je to, čo plugin videl, ten istý súbor dvakrát alebo súbor s tajomstvami; alebo dávka obsahuje viac než 200 zmien či viac než 67108864 bajtov nového textu a nových súborov dokopy.
- Plugin môže priniesť klávesy a nastavenia. Jeho klávesy (contributes.keybindings, voliteľne s podmienkou "when") fungujú ako klávesy editora, ale kláves editora, profilu alebo vášho keymap.json vždy vyhrá nad klávesom pluginu; kolízia sa vypíše pri plugine v Správcovi pluginov. Jeho nastavenia (contributes.settings, kľúče začínajú id pluginu) sú v Nastaveniach pod názvom pluginu, s predvolenou hodnotou z manifestu, a bežiaci plugin dostane hodnoty pri štarte a potom znova ako udalosť settings.changed. Príkaz, ktorý v manifeste pomenuje nástroj (contributes.externalTools), ho spustí bez kódu pluginu, až po vašom potvrdení príkazu a adresára.
- Príkaz pluginu môže mať ikonu: položka "icon" pri príkaze v contributes.commands je názov vstavanej ikony (napríklad "save"), slovo "text" pre príkaz bez obrázka, alebo cesta k súboru .svg v priečinku pluginu (bez .. a bez lomky na začiatku). Súbor smie obsahovať iba tvary (path, circle, ellipse, rect, line, polyline, polygon, g), štvorcový viewBox od 0 0 a najviac 64 tvarov; fill a stroke smú byť iba none alebo currentColor, farby berie z motívu a class="accent" označí časť farbou zvýraznenia. Skript, odkaz na iný súbor, štýl alebo iná farba plugin odmietne aj s názvom súboru. Najväčšia veľkosť súboru je 16384 bajtov.
- Každý plugin beží ako samostatný proces. Keď skončí alebo prestane odpovedať, editor ho ukončí, lišta povie, o ktorý plugin ide a kedy sa znova spustí; po opakovaných pádoch zostane vypnutý. Tlačidlo Zobraziť výstup na lište otvorí okno výstupu s poslednými chybovými riadkami pluginu. Plugin, ktorý čaká na vašu odpoveď (kontrolu zmien, otázku), sa pre neodpovedanie neukončí. Príkaz, ktorý práve bežal, sa po reštarte nezopakuje, takže sa nič nezapíše ani nenahrá dvakrát.

## [plugins.lifecycle] Procesy pluginov: kedy sa spúšťajú, ako ich vidno a ako končia
1. Plugin s vlastným programom sa spustí, až keď oň niečo požiada. Žiadajú udalosti aktivácie v nkspad-plugin.json (main.activationEvents): onCommand:id (spustí sa príkaz), onLanguage:id (zobrazí sa dokument v danom jazykovom režime), onFileType:.prípona (zobrazí sa súbor s touto príponou), workspaceContains:vzor (otvorený priečinok obsahuje súbor zodpovedajúci vzoru), onStartup (editor sa spustil) a onPanel:id. Bez activationEvents sa plugin spustí pri prvom príkaze.
2. Nástroje, Správca pluginov ukazuje stav procesu každého pluginu: beží, spúšťa sa, nebeží (spustí sa, keď bude potrebný), prestal bežať a čaká na reštart, alebo je vypnutý. Po výbere pluginu ponúkne akcie, ktoré sa hodia: Spustiť, Zastaviť, Reštartovať. Spustiť pri vypnutom plugine zmaže jeho pády a skúsi to znova; Zastaviť pri plugine, ktorý čaká na reštart, reštart zruší.
3. Zastaviť aj Reštartovať požiadajú plugin, aby skončil, zatvoria mu vstup a proces ukončia, ak neskončí v časovej rezerve. Zastavený plugin nie je pád: neobjaví sa upozornenie a znova sa spustí pri ďalšej udalosti aktivácie. Volanie, ktoré pri zastavení bežalo, skončí chybou a nezopakuje sa.
4. Plugin sa môže v úvodnej výmene správ prihlásiť na ukončenie, keď nemá prácu. Editor potom jeho proces po pokojovej dobe ukončí, ibaže plugin ukazuje panel, úlohu, virtuálnu kartu alebo zdroj, alebo beží volanie, a pri ďalšej udalosti aktivácie ho spustí znova.
5. Pri zatvorení editora dostanú všetky pluginy naraz žiadosť, aby skončili. Čo po krátkom čase stále žije, sa ukončí násilne podľa čísla procesu, takže žiadny program pluginu nezostane.
- Vzor workspaceContains bez lomky zodpovedá názvu súboru v ľubovoľnej hĺbke, vzor s lomkou koncu cesty pod priečinkom; hľadanie je obmedzené počtom položiek a hĺbkou a preskakuje .git a node_modules.

## [tools.lint] Lintery: podčiarknutie nálezov PHPStanu, Psalmu, golangci-lint, Clippy, clang-tidy, RuboCopu, ESLintu, Ruffu, ShellChecku, SQLFluffu a dart analyze
commands: nks.tools.lint
1. Nástroje, Kód a jazyk, Skontrolovať súbor linterom spustí linter, ktorý sa na otvorený súbor hodí: PHPStan alebo Psalm pre PHP, golangci-lint pre Go, Clippy pre Rust (potrebuje Cargo.toml v priečinku súboru alebo nad ním), clang-tidy pre C a C++, RuboCop pre Ruby, ESLint pre JavaScript a TypeScript, Ruff pre Python, ShellCheck pre skripty shellu, SQLFluff pre SQL a dart analyze pre Dart. Keď súbor spracúvajú dva lintery, použije sa prvý, ktorého konfiguračný súbor (phpstan.neon, psalm.xml) sa nájde, inak prvý nainštalovaný.
2. Linter kontroluje súbor na disku, takže najprv uložte: dokument s neuloženými zmenami sa nekontroluje. Nálezy sú v texte podčiarknuté (hlásenie sa ukáže po nabehnutí) a vypísané na karte Úlohy, jeden na riadok; klik alebo Enter otvorí miesto. Ďalší beh toho istého linteru ich nahradí, takže opravený problém po ňom zmizne. Keď súbor počas kontroly upravíte, nálezy sa posunú s textom a tie, ktorých text ste zmenili, zmiznú.
3. Ak chcete kontrolovať po každom uložení, zapnite v Akcie pri uložení (paleta príkazov) položku „Skontrolovať nástrojom PHPStan“ (alebo iného linteru), alebo napíšte do saveActions.json {"kind": "lint", "id": "phpstan"}. Linter sa nikdy nespúšťa pri zmene. Identifikátory sú phpstan, psalm, golangci-lint, clippy, clang-tidy, rubocop-lint, eslint, ruff, shellcheck, sqlfluff a dart-analyze. Kontrola spustená uložením čaká pol sekundy na ďalšie uloženie toho istého súboru; novšie uloženie ju nahradí.
- Program sa hľadá v ceste, ktorú zadáte, potom vo vendor/bin, node_modules/.bin a .venv (od priečinka súboru smerom nahor) a v PATH; nič sa nesťahuje. Cestu zadáte v saveActions.json profilu: "toolPaths": {"phpstan": "C:\\nastroje\\phpstan.phar"} (súbor, alebo priečinok, kde program je). Platí aj pre formátovače a súbor projektu ju nastaviť nemôže. Cesta, ktorá neexistuje, sa ohlási a nenahradí sa hľadaním. Prvé spustenie vás požiada o potvrdenie príkazu.
- Bez lintTimeoutSeconds v saveActions.json má linter limit 60 sekúnd. Linter, ktorý limit prekročí, sa zastaví a ohlási; editor medzitým zostáva použiteľný a nálezy predchádzajúceho behu zostanú.
- PHPStan hlási riadok a žiadny stĺpec, preto sa podčiarkne text celého riadku. Program, ktorý je dávkový súbor (phpstan.bat, eslint.cmd), sa spustí cez cmd.exe, rovnako ako pri každom nástroji.
- So skutočným programom bol overený len dart analyze (Dart 3.12.2); ostatné lintery sa čítajú podľa zdokumentovaného formátu výstupu.
- Každý linter okrem Clippy a clang-tidy má rozsah verzií, pre ktoré sú napísané jeho prepínače a čítanie výstupu (napríklad golangci-lint 2.x: starší nepozná prepínač, ktorý editor odovzdáva). Raz pre súbor programu, po vašom potvrdení, editor program spustí s --version (najviac 10 sekúnd) a odpoveď porovná. Verzia mimo rozsahu sa uvedie vedľa výsledku behu a pri zlyhaní behu aj v dôvode; beh sa nezastaví. Program, ktorý číslo verzie nevypíše, sa neporovnáva, a povie sa to len pri zlyhaní behu. Rozsahy vychádzajú z dokumentácie nástrojov a nie sú rozhodnuté hodnoty.

## [file.saveActions] Akcie pri uložení: formátovať, spustiť nástroj, nahrať
commands: nks.file.saveActions
1. Akcie pri uložení v palete príkazov vypíše, čo beží okolo uloženia: formátovanie, nástroj, nahratie na server. Riadok akciu zapne alebo vypne; riadok pod ním prepína „len pri ručnom uložení“. Formátovač sa ponúkne len vtedy, keď jeho konfigurácia leží v priečinku súboru alebo vyššie, a je vypnutý, kým ho nezapnete: gofmt (go.mod), rustfmt (rustfmt.toml), clang-format (.clang-format), RuboCop (.rubocop.yml), Prettier (.prettierrc), Biome (biome.json), Ruff (ruff.toml, pyproject.toml), shfmt (.editorconfig), SQLFluff (.sqlfluff), StyLua (stylua.toml), dart format (analysis_options.yaml).
2. Poradie je dané: najprv formátovače, potom uloženie, potom nástroje a nahratie. Formátovač pracuje na kópii textu a po uplynutí časového limitu sa zastaví. Keď vyprší, skončí chybou (napríklad syntaktickou) alebo nie je nainštalovaný, súbor sa uloží tak, ako je, a stavový riadok aj karta Úlohy povedia prečo. Text, ktorý ste medzitým napísali, sa nikdy neprepíše. Formátuje sa len dokument s neuloženými zmenami.
3. Nahratie pošle presne bajty, ktoré toto uloženie zapísalo, nikdy staršie ani novšie. Ak sa súbor na disku po uložení zmenil, nič sa neodošle. Súbor otvorený zo servera ide na ten istý server, súbor z disku na predvolený server svojho projektu (bod 6).
4. Autosave spúšťa akcie, ktoré nie sú označené „len pri ručnom uložení“. Uloženie z pluginu nespustí žiadnu akciu, takže akcia, ktorá ukladá, nespôsobí slučku. Uložiť ako je ručné uloženie: spustí akcie priečinka, do ktorého ukladáte.
5. Akcie sú v saveActions.json v profile (Otvoriť súbor akcií pri uložení) a pre projekt v .textida/saveActions.json v priečinku súboru alebo vyššie. Položka projektu nahradí položku profilu s rovnakým druhom a identifikátorom. Príklad: {"formatTimeoutSeconds": 10, "actions": [{"kind": "format", "id": "gofmt"}, {"kind": "tool", "id": "lint", "onlyManual": true}, {"kind": "upload"}]}. Nástroj je jeden z ponuky Spustiť nástroj, podľa identifikátora.
6. Predvolený server projektu sa píše do .textida/saveActions.json projektu: {"kind": "upload", "server": "Web", "remoteFolder": "/var/www/web"}. Server je názov uloženého pripojenia, remoteFolder je priečinok na serveri, ktorý zodpovedá priečinku projektu (tomu, v ktorom leží .textida). Súbor src/a.php tak ide do /var/www/web/src/a.php. Súbory z priečinka .textida sa nenahrávajú a v profile server zapísať nejde.
- Súbor projektu prichádza s projektom, preto sa prvé nahratie opýta, či súbory projektu na ten server smú. Súhlas platí pre tento priečinok, pripojenie a priečinok na serveri. Po autosave sa nikto neopýta a nič sa neodošle.
- Editor si pamätá verziu, ktorú projekt na server naposledy poslal. Keď sa súbor na serveri odvtedy zmenil, alebo ho tam projekt nikdy neposlal a je iný, nič sa neprepíše: ručné uloženie ponúkne rozdiely alebo nahratie aj tak, po autosave to ohlási stavový riadok. Rovnaký súbor na serveri sa len zapamätá.
- Bez formatTimeoutSeconds má formátovač dočasný limit 10 sekúnd; definitívna hodnota zatiaľ nie je rozhodnutá. Hodnota v príklade je len príklad. Program formátovača sa hľadá v PATH alebo sa vezme z toolPaths v saveActions.json profilu a nič sa nesťahuje.
- clang-format naformátuje aj kód, ktorý nejde preložiť, a chybu hlási len pri poškodenej konfigurácii. dart format pri kóde, ktorý nejde prečítať, skončí kódom 65 a súbor sa uloží neformátovaný.
- Po autosave nemá kto odpovedať: nástroj, ktorý nebol nikdy potvrdený, sa nespustí, a novšia verzia na serveri sa ukáže v lište karty namiesto dialógu.
- Prepnutie akcie v zozname zmení v saveActions.json v profile len tú jednu hodnotu, alebo pridá akciu na koniec zoznamu. Komentáre a zvyšok súboru zostanú. Akcie z projektu sa vypíšu, ale menia sa v súbore projektu.
- Akcie pri uložení ponúkajú aj „Skontrolovať nástrojom ...“ pre lintery, ktoré súbor spracúvajú; je vypnutá, kým ju nezapnete. Kontrola beží po uložení a neblokuje ho; jej časový limit je lintTimeoutSeconds (bez neho 60 sekúnd).
## [file.configFiles] Konfiguračné súbory súboru
commands: nks.file.configFiles
1. Stavový riadok ukazuje konfiguračné súbory, ktoré platia pre otvorený súbor: .editorconfig, .clang-format, .clang-tidy, .rubocop.yml, rustfmt.toml, .golangci.yml a konfigurácie jazyka (napríklad ruff.toml, stylua.toml, .shellcheckrc). Pri každej je to najbližší súbor v priečinku súboru alebo nad ním. Kliknite na položku, alebo použite Nastavenia, Konfiguračné súbory tohto súboru.
2. Zo zoznamu otvoríte vybraný súbor. Chýbajúcu konfiguráciu možno vytvoriť z minimálnej šablóny; zapíše sa do najbližšieho nadradeného priečinka s .git, inak do priečinka súboru, a existujúci súbor sa nikdy neprepíše.
- Prechádzajú sa len priečinky: žiadny nástroj sa nespúšťa, zoznam teda ukazuje, čo je na disku, nie čo by nástroj použil. Zoznam sa načíta znova pri otvorení, uložení a premenovaní súboru, takže súbor vytvorený mimo editora sa ukáže po ďalšom uložení.
## [log.mode] Režim logu: úrovne a ďalšia chyba
commands: nks.log.nextError, nks.log.previousError, nks.log.levels
1. Dokument v jazyku Log (súbory .log, alebo Formát, Jazyk) zafarbí každý riadok podľa jeho úrovne: chyba, varovanie, informácia alebo ladenie. Rozhoduje najzávažnejšia úroveň nájdená v riadku.
2. Log: ďalšia chyba a Log: predchádzajúca chyba skočia od kurzora na ďalší alebo predchádzajúci riadok úrovne chyba. Súbor sa číta po blokoch a hľadanie skončí pri prvom náleze, takže funguje v súbore akejkoľvek veľkosti; stavový riadok ukazuje priebeh a Esc hľadanie zruší.
3. Log: úrovne vyberie pravidlá pre dokument. Predvolené pravidlá hľadajú veľkými písmenami napísané slová ERROR, ERR, FATAL, CRITICAL, SEVERE, WARN, WARNING, INFO, DEBUG a TRACE ako celé slová. Vlastné pravidlá prídu z tools.json: "logPatterns": [{"id": "mine", "title": "Môj log", "levels": {"error": "\\|E\\|", "warning": "\\|W\\|"}}]. Kľúče sú error, warning, info a debug; každá hodnota je regulárny výraz. Príkaz tiež zapne režim logu pre dokument.
- Pravidlá platia, kým je dokument otvorený, a neukladajú sa.
- Riadok dlhší ako 8192 znakov sa v editore posudzuje podľa prvých 8192 znakov.

## [log.live] Živý log: sledovanie, uložené pohľady, rotácia
commands: nks.log.follow, nks.log.saveView, nks.log.views, nks.log.nextMatch, nks.log.previousMatch
1. Log: sledovať číta súbor znova, kedykoľvek pribudnú riadky, a dá kurzor na jeho koniec. Funguje pri súbore akejkoľvek veľkosti, aj v stránkovanom režime. Potrebuje dokument uložený ako súbor bez neuložených zmien; pri neuložených zmenách sa zastaví a stavový riadok to povie. Ďalším spustením príkazu sledovanie skončí.
2. Log: uložiť pohľad sa opýta na názov, regulárny výraz a úrovne na ponechanie (error, warning, info, debug; prázdne znamená všetky). Pohľad sa uloží do logviews.json v profile spolu s pravidlami úrovní dokumentu a pozíciou kurzora a stane sa živým pohľadom dokumentu.
3. Log: pohľady vypíše uložené pohľady. Vybraný nastaví pravidlá úrovní, filter a pozíciu kurzora a raz prečíta súbor, aby našiel vyhovujúce riadky. Ak bol pohľad uložený pre iný súbor, pozícia sa nepoužije.
4. Log: ďalšia zhoda pohľadu a Log: predchádzajúca zhoda pohľadu skáču medzi riadkami, ktoré filter ponechal. Keď súbor rastie, skúmajú sa len pribudnuté riadky; skôr prečítaná časť sa znova nečíta. Posledný riadok bez konca riadka sa vezme, až keď skončí.
5. Keď iný program log skráti alebo ho vymení (rotácia: súbor sa premenuje a pod starým menom vznikne nový), povie to stavový riadok, skoršie zhody sa zahodia a čítanie začne znova od začiatku nového obsahu. Chýbajúci súbor sa ohlási raz a čaká sa naň.
- Rotácia sa pozná podľa prvých 4096 bajtov súboru, podľa 4096 bajtov tesne pred doteraz prečítaným miestom a vo Windows aj podľa času vzniku. Nový súbor, ktorý začína rovnakými bajtmi a nie je kratší ako starý, sa pozná podľa bajtov pred prečítaným miestom, takže to funguje aj v macOS a Linuxe. Vymenený súbor rovnakej dĺžky sa prezrie znova len vtedy, keď sa zmenil čas posledného zápisu. Nový súbor, ktorý má všetky bajty až po prečítané miesto rovnaké, sa nepozná.
- Súbor sa kontroluje raz za sekundu. Táto hodnota ani 4096 bajtov nie sú rozhodnuté hodnoty.
- V pamäti sa drží najviac 1 000 000 zhôd pohľadu. Nad ňu sa najstaršie zhody zahodia, až na tri štvrtiny hranice, a stavový riadok povie koľko; najnovšie ostanú pre Ďalšiu a Predchádzajúcu zhodu.
- Log: uložiť pohľad sa pýta aj na text na zvýraznenie (regulárny výraz; prázdne nezvýrazní nič). Po použití pohľadu majú zhody výrazu v každom riadku pozadie, v editore aj v stránkovanom režime. Hľadá sa len v prvých 8192 znakoch riadku a riadok, ktorého hľadanie trvá príliš dlho, zostane bez značky.

## [export.highlight] Export a kópia so zvýraznením
commands: nks.file.exportHtml, nks.file.exportRtf, nks.file.exportTex, nks.edit.copyFormatted, nks.edit.copyHtmlSource
1. Súbor, Tlač a export, Exportovať ako HTML, Exportovať ako RTF a Exportovať ako LaTeX zapíšu výber, alebo celý dokument, keď nič nie je označené, do súboru, ktorý zvolíte. Farby sú farby editora v aktuálnej svetlej alebo tmavej téme: rovnaké tokeny gramatiky dokumentu a v logu farby úrovní. Farba stránky a textu editora je v exporte.
2. Úpravy, Schránka, Kopírovať so zvýraznením dá do schránky text, HTML a RTF naraz. Vloženie do textového procesora alebo pošty zachová farby, vloženie do editora dá obyčajný text. Kopírovať ako zdroj HTML dá do schránky samotné HTML ako text.
- Zafarbí sa celý dokument a výber sa z neho vyreže, takže výber začínajúci vnútri komentára je zafarbený ako v editore. Pri viacerých kurzoroch alebo bloku sa berie len označený text a farbí sa od svojho začiatku. Pri veľkom súbore (stránkovaný režim) sa výber zafarbí ako v celom dokumente: prečíta sa text pred ním na jeho prvom riadku a farby na začiatku tohto riadka sa zistia čítaním súboru až k nemu, čo pri výbere hlboko vo veľmi veľkom súbore chvíľu trvá (okno zostáva použiteľné, stavový riadok ukazuje, kam čítanie došlo, a kláves Esc ho zruší: export sa potom neurobí a nič sa nezapíše). Číslovanie riadkov musí k výberu dôjsť, inak správa vyzve na opakovanie. Časť riadka dlhšia ako 32 MiB pred výberom sa nečíta a výber sa farbí od svojho začiatku. Keď sa farby na začiatku riadka zistiť nedajú (pred ním leží riadok príliš dlhý na zafarbenie, téma Veľké súbory (stránkovaný režim)), gramatika sa na tom riadku berie ako čerstvo začínajúca.
- Text nad 8388608 znakov sa odmietne správou, označte jeho časť. Práca beží na pozadí, okno zostáva použiteľné.
- HTML je UTF-8. RTF je ASCII: spätná lomka, zložené zátvorky a každý znak mimo ASCII (napríklad české písmená) sa zapíšu ako escape. LaTeX je dokument v UTF-8, ktorý sa preloží pdfLaTeXom, XeLaTeXom aj LuaLaTeXom (balíky xcolor, fancyvrb a geometry); text je v bloku Verbatim, takže znak, ktorý zvolené písmo nemá (napríklad čínština v pdfLaTeXu), vyžaduje XeLaTeX alebo LuaLaTeX.

## [log.full] Plný režim logu: zbalenie, stack trace, heatmapa, farby ANSI
commands: nks.log.fold, nks.log.unfold, nks.log.openFrame, nks.log.showRaw
1. Log: Zbaliť nezaujímavé riadky sa opýta na úroveň (ostanú riadky aspoň tejto úrovne: error, warning, info, debug) a na regulárny výraz (ostanú riadky, ktoré mu vyhovujú). Každý úsek ostatných riadkov sa zmení na jeden zástupný riadok, ktorý sa kliknutím otvorí. Riadok bez slova úrovne, napríklad riadok stack trace, patrí k záznamu nad ním. Log: Zobraziť všetky riadky všetko znova otvorí. V stránkovanom (veľmi veľkom) súbore sa riadky zbaliť nedajú; riadky, ktoré by sa zbalili, sa namiesto toho kreslia tlmene.
2. Ctrl+kliknutie na riadok stack trace z .NET, Javy, Pythonu, PHP alebo Node.js otvorí súbor na danom riadku; Log: Otvoriť súbor riadku stack trace to urobí pre riadok s kurzorom. Relatívna cesta sa hľadá v priečinku logu, potom v priečinkoch pracovného priestoru; holé meno súboru (Java) sa hľadá pod nimi.
3. Pruh pri pravom okraji minimapy ukazuje, kde sú husto chybové riadky (červeno) a varovania (žlto). Počíta sa na pozadí. Súbor do 256 MiB sa číta celý, väčší sa vzorkuje, takže obraz je odhad. Tieto medze nie sú rozhodnuté hodnoty.
4. Escape sekvencie ANSI v logu sa skryjú a kreslia sa ako farby (16, 256 aj true color), tučné písmo a podčiarknutie. Súbor sa nikdy nemení, takže uloženie escape sekvencie zachová. Log: Zobraziť escape sekvencie ANSI nespracované prepína medzi farbami a holými sekvenciami. Štýl, ktorý riadok nechá otvorený, pokračuje v ďalších riadkoch, kým ho nejaký kód nezmení, ako v termináli; aby ho našiel, program sa pozerá späť cez obmedzený počet riadkov (štýl otvorený dlhšie sa za touto vzdialenosťou ukáže vo východiskovom štýle) a riadok skrátený pre zobrazenie sa číta len tak ďaleko, ako je vidieť.
- Pod kurzorom nie je súbor a riadok zo stack trace. Dajte kurzor na riadok s cestou a číslom riadka framu, alebo na frame kliknite s Ctrl.
- Súbor cesta sa nenašiel vedľa logu ani v priečinkoch pracovného priestoru. Otvorte priečinok so zdrojom (Súbor a Otvoriť priečinok) alebo ho pridajte príkazom Pridať priečinok do panela, potom príkaz zopakujte.
- Touto voľbou sa neskrýva žiadny riadok. Zvoľte vyššiu úroveň alebo iný regulárny výraz.
- Riadky, ktoré by sa zbalili, sú zobrazené tlmene (stránkovaný súbor zbaliť nemožno). Log nad prahom veľkých súborov sa zbaliť nedá (téma Veľké súbory (stránkovaný režim)).

## [view.options] Zobrazenie editora
commands: nks.view.toggleHiddenCharacters, nks.view.toggleLineNumbers, nks.view.toggleCurrentLine, nks.view.toggleRightMargin, nks.view.toggleLinks, nks.view.toggleMinimap
Príkazy sú v ponuke Zobraziť a v palete. Každý prepína jedno nastavenie; dajú sa zmeniť aj v nastaveniach.
- Zobraziť skryté znaky (Ctrl+K a potom Ctrl+W): vykreslí medzery a tabulátory. Zodpovedá nastaveniu Zobraziť biele znaky.
- Zobraziť čísla riadkov (Ctrl+K a potom Ctrl+N): stĺpec s číslami riadkov vľavo (nastavenie Čísla riadkov).
- Zvýrazniť aktuálny riadok: podfarbí riadok s kurzorom (nastavenie Zvýrazniť aktuálny riadok).
- Zobraziť pravý okraj: zvislá čiara za stĺpcom z nastavenia Stĺpec pravého okraja; hodnota 0 čiaru vypína.
- Klikateľné odkazy: webová adresa sa otvorí kliknutím so stlačeným Ctrl (nastavenie Klikateľné odkazy). Vo veľkom súbore v stránkovanom režime príkaz nie je.
- Zobraziť minimapu (Ctrl+K a potom Ctrl+M): zmenšený obraz textu vpravo, ťahaním sa posúva (nastavenie Minimapa).
- Príkazy sú stlmené bez otvoreného dokumentu.

## [bookmarks] Záložky
commands: nks.bookmarks.toggle, nks.bookmarks.next, nks.bookmarks.previous, nks.bookmarks.clear
Záložka označí riadok, na ktorý sa chcete vrátiť.
1. Ctrl+F2 nastaví záložku na riadku s kurzorom, na riadku, ktorý ju už má, ju odstráni. Stavový riadok napíše Záložka nastavená na riadku N, alebo Záložka na riadku N odstránená.
2. F2 skočí na ďalšiu záložku, Shift+F2 na predchádzajúcu. Po poslednej sa pokračuje od prvej.
3. Zmazať záložky (v palete) odstráni všetky záložky dokumentu; stavový riadok napíše Záložky odstránené.
- Ak dokument nemá žiadne záložky, stavový riadok napíše Dokument nemá žiadne záložky.
- Karta výsledkov hľadania záložky nemá. V hexe tie isté príkazy označujú oblasti bajtov (pozri Hex: záložky). Vo veľkom súbore, ktorého riadky sa ešte číslujú, príkaz napíše, že index riadkov ešte na to miesto nesiaha.

## [recovery] Obnova po páde
Program priebežne zapisuje neuložený text do žurnálu, najneskôr do dvoch sekúnd od zmeny. Neuložený dokument sa tak nestratí, ani keď program spadne alebo vypnete počítač.
1. Spustite program znova.
2. Karty sa vrátia vrátane neuloženého textu. Nad dokumentom je lišta Po neočakávanom ukončení sa vrátili karty a v zátvorke počet kariet s neuloženými zmenami.
3. Tlačidlo Podrobnosti vypíše každý dokument: obnovené vrátane neuložených zmien, znova otvorené zo súboru, súbor sa medzitým zmenil, súbor už neexistuje, alebo nepodarilo sa obnoviť s dôvodom.
- Ak sa súbor medzitým zmenil na disku, zmeny zostanú v žurnále a nič sa neprepíše.
- Žurnál leží v priečinku profilu. Iný priečinok určuje nastavenie Priečinok žurnálu, náhradný Náhradný priečinok žurnálu.
- Ktoré karty sa vrátia po bežnom zatvorení, určuje nastavenie Karty pri spustení. Len po páde alebo výpadku (predvolené) vráti karty len po neočakávanom ukončení, Vždy ako pri zatvorení ich vráti zakaždým a Nikdy nevráti žiadnu. Pri voľbách Len po páde a Nikdy sa zatvorenie okna opýta na neuložené zmeny: Uložiť, Neukladať, Nechať v žurnále alebo Zrušiť. Práca nechaná v žurnáli sa vráti pri každej voľbe; s voľbou Nikdy sa po páde vrátia len karty s neuloženými zmenami. Pri ukončení kvôli aktualizácii alebo vypnutiu počítača sa program nepýta a neuložená práca zostane v žurnáli.
- Ak sa žurnál nedá zapisovať do žiadneho priečinka, lišta povie: Obnova po páde je vypnutá. Neuložený text potom zostáva len v kartách; ukladajte ručne. Keď prestane fungovať za prevádzky: Žurnál prestal fungovať, obnova už neplatí, ukladajte ručne.
- Ak sa použije náhradný priečinok, lišta napíše, ktorý.
- Prerušená dávka zmien v súboroch (nahradenia v súboroch aj súbory, ktoré úprava pluginu naprieč pracovným priestorom vytvára, premenúva alebo maže) sa po štarte ponúkne: Dokončiť, alebo Vrátiť späť. Súbor, ktorý medzitým zmenil niekto iný, zostane, ako je.
### Veľké zmeny
- Keď sú neuložené zmeny jedného dokumentu väčšie ako limit obnovy (64 MiB), napríklad Nahradiť všetko alebo veľké vloženie vo veľkom súbore, jeho karta sa sama nevráti. Lišta napíše súbor, veľkosť zmien a kedy vznikli a ponúkne Obnoviť zmeny a Zahodiť zmeny. Kým nevyberiete, z žurnálu sa nečíta nič a súbor sa nedotkne.
- Obnoviť zmeny číta žurnál na pozadí, takže program ďalej pracuje, a potom otvorí kartu s neuloženými zmenami ako po každej inej obnove. Ak sa to nepodarí (súbor sa medzitým zmenil, časť žurnálu chýba alebo je poškodená, nestačí pamäť), lišta povie prečo a zmeny zostanú v žurnále.
- Zahodiť zmeny sa ešte raz opýta, pretože zmeny už nič nevráti; potom sa zmažú zo žurnálu. Súbor na disku sa žiadnou z volieb nemení.
- Zatvorenie lišty nič nerozhoduje: lišta sa vráti pri ďalšom spustení.
- Veľké vloženie (stovky megabajtov a viac) sa na pozadí zapíše na disk a skontroluje skôr, než ho žurnál zaznamená, takže písanie v iných kartách sa nezdržuje a dvojsekundová medza pre ne platí. Keď sa program medzitým zabije, karta sa vráti tak, ako bola pred vložením, a to, čo sa v nej po vložení napísalo, chýba. Poškodená časť veľkého vloženia, aj jediný zmenený bajt vnútri, sa nájde pri obnove zmien; lišta povie, že sa dáta líšia od zaznamenaných, a súbor na disku sa nedotkne. Zmeny zaznamenané staršou verziou programu sa kontrolujú len na koncoch.
- Nahradiť všetko s veľmi mnohými zhodami sa do žurnálu zapíše ako zoznam v samostatnom súbore, nikdy ako jeden obrovský záznam, takže žurnál funguje, koľko zhôd je. Poškodený alebo chýbajúci zoznam zastaví len návrat toho dokumentu, s dôvodom.

## [paged] Veľké súbory (stránkovaný režim)
Súbor väčší ako hranica veľkého súboru (nastavenie Hranica veľkého súboru, predvolene 6 MiB) sa otvorí v stránkovanom režime. Ak chcete súbor prechádzať a upravovať po bajtoch bez týchto obmedzení, otvorte ho v hexe (téma Hex: otvorenie a pohyb). Program číta len riadky na obrazovke, takže súbor sa otvorí rýchlo a nezaberie pamäť. Časti súboru, ktoré už prečítal (napríklad pri číslovaní riadkov), vracia systému, takže obsadená pamäť nerastie s veľkosťou súboru.
Stavový riadok potom ukazuje Veľký súbor, jeho veľkosť a revíziu.
### Čo ide
- Prechádzať šípkami, PageUp, PageDown, Home, End a Ctrl+Home a Ctrl+End. Prejsť na riadok, na percento alebo na bajt (Ctrl+G).
- Písať, mazať (Backspace a Delete), Enter a Tab na mieste kurzora. Späť a Znova. Uložiť.
- Viac kurzorov: Ctrl+D, Ctrl+K a potom Ctrl+D, Ctrl+Shift+L, Ctrl+Alt+šípka nahor a Ctrl+Alt+šípka nadol, Alt+klik a Esc fungujú ako v textovom editore (téma Viac kurzorov). Šípky, Home a End posunú všetky kurzory. Písanie, Backspace, Delete, Enter, Tab, Vystrihnúť, Kopírovať, Vložiť a Späť pôsobia na všetky naraz ako jeden krok. Kreslia sa len kurzory na obrazovke. Veľký súbor má najviac 1000 kurzorov; nad ním to stavový riadok povie.
- Uloženie (Ctrl+S) beží na pozadí: okno zostáva použiteľné, stavový riadok ukazuje, koľko percent nového súboru je zapísaných, a Esc uloženie zruší skôr, ako sa dáta potvrdia (súbor zostane bez zmeny). Môžete medzitým písať ďalej: do súboru sa zapíše text, aký bol v okamihu stlačenia Uložiť, neskoršie úpravy zostanú neuložené a karta ich ukazuje ako neuložené zmeny. Späť a Znova fungujú počas ukladania aj po ňom. Uloženie, ktoré len prepisuje bajty rovnakej dĺžky, zapíše len tieto bajty a počas svojho krátkeho trvania úpravy neprijíma. Súbor väčší ako 1 GiB sa uloží bez kópie starej verzie v priečinku záloh; starý súbor zostane nedotknutý, kým nie je nový celý.

- Späť a Znova fungujú aj po uložení: kroky urobené pred uložením sa dajú ďalej vrátiť a ďalšie uloženie zapíše stav po vrátení. Napísané slovo bez presunu kurzora je jeden krok.
- Hľadať (Ctrl+F). Hľadanie v súboroch.
- Výber (Shift so šípkami, myš, Ctrl+A), Kopírovať, Vystrihnúť a Vložiť. Výber väčší ako limit kopírovania (256 MiB) sa neskopíruje a stavový riadok to povie. Dlhý výber sa číta na pozadí a vystrihnutie zmaže len vtedy, keď sa text medzitým nezmenil.
- Vložiť prijme najviac 32 Mi znakov; dlhší text sa nevloží a stavový riadok to povie. Text nad 1 Mi znakov sa pripraví na pozadí a vloží sa tam, kde je kurzor, keď bude hotovo.
- Riadok dlhší ako 16 KiB posuniete do strán posuvníkom pod textom. Vzdialená časť riadku sa na chvíľu ukáže ako …, kým sa nenačíta. Farby v nej pribudnú, keď program prečíta riadok až po ňu.
- Riadok s desiatkami či stovkami MiB sa upravuje na mieste: písanie, Backspace, Delete, Enter, Tab, vloženie, výber aj Späť čítajú len text okolo kurzora, nikdy celý riadok, takže pamäť nerastie s dĺžkou riadku. Prvý presun kurzora do vzdialenej časti takého riadku musí napočítať znaky až po ňu, čo chvíľu trvá; počet si program pamätá pre ďalšie presuny. Riadok dlhší ako 1 GiB sa neupravuje; stavový riadok to povie a dokument sa nezmení.
### Čo nejde
- Blokový výber a Alt+ťahanie.
- Príkazy nad riadkami, odsadením, veľkosťou písmen, nahradenie.
- Prejsť na párovú zátvorku, zalamovanie riadkov.
- Prevod a opätovné čítanie kódovania, zjednotenie koncov riadkov, normalizácia.
- Uložiť ako len v rovnakom kódovaní.
### Hlásenia
- Číslovanie riadkov ešte beží, úpravy pôjdu o chvíľu: počkajte, kým sa súbor dočíta.
- Znak sa nedá zapísať v kódovaní súboru: napíšte iný znak.
- Výber (veľkosť) je väčší ako limit kopírovania (hranica). Schránka sa nezmenila. Vyberte menej. Hranica je 256 MiB.
- Úprava je príliš veľká na to, aby sa dala vrátiť späť; dokument sa nezmenil. Odoberte alebo vložte naraz menej textu.
- Riadok L má N, čo je viac ako M, ktoré sa v stránkovanom režime upravujú. Dokument sa nezmenil. Upravte ho v hexe. Hranica je 1 GiB.
- Text v schránke (veľkosť znakov) je väčší ako limit vloženia (hranica znakov). Dokument sa nezmenil. Vložte ho po častiach. Hranica je 32 Mi znakov.
- Kódovanie dokumentu sa zmenilo, kým sa text pripravoval; vložte ho znova. Dokument sa nezmenil.
- Veľký súbor má najviac 1000 kurzorov, ďalšie sa nepridali: vyberte menej miest; kurzory zostali, ako boli.
- Výber je príliš dlhý na hľadanie ďalších výskytov: vyberte kratší text (limit je 64 KiB).
- Text pre všetky kurzory by bol nad limitom: vložte menej textu alebo použite menej kurzorov; dokument sa nezmenil.
- Veľký súbor v kódovaní ... sa zatiaľ nedá otvoriť: súbor sa neotvorí; iné kódovanie vo veľkom súbore program zatiaľ neprečíta.
- Súbor sa práve ukladá, skúste to po skončení ukladania: skúšali ste niečo počas ukladania, ktoré prepisuje bajty na mieste, alebo ste súbor načítali znova počas akéhokoľvek ukladania.
- Zatvorenie karty alebo okna počas ukladania počká na koniec ukladania; Esc ukladanie zruší.

## [conflict] Zmena súboru zvonku
Ak súbor zmení iný program, nad dokumentom sa ukáže lišta Súbor sa na disku zmenil.
- Znova načítať zahodí vaše zmeny a načíta súbor z disku.
- Ponechať moje nechá vaše zmeny; ďalšie uloženie sa opýta, než súbor prepíše.
- Porovnať ukáže rozdiely medzi vašou kartou a súborom na disku (téma Porovnať s diskom).
Ak je súbor zmazaný alebo premenovaný, lišta napíše, že už nie je. Ponechať nechá kartu, Zavrieť kartu ju zavrie.
Pri uložení dostanete tú istú otázku v okne Súbor sa zmenil: Prepísať súbor, Porovnať, Zrušiť. Nič sa neprepíše bez súhlasu.

## [statusbar] Stavový riadok
Dole je vidieť riadok a stĺpec kurzora (pri výbere počet znakov, pri viacerých kurzoroch ich počet), odsadenie, kódovanie, konce riadkov a jazyk. Správy o výsledku príkazu sa ukážu na rovnakom mieste.
- Kliknutie na odsadenie ponúkne medzery alebo tabulátory a veľkosť.
- Kliknutie na kódovanie otvorí výber kódovania (téma Kódovanie).
- Kliknutie na konce riadkov ich zjednotí (téma Konce riadkov).
- Kliknutie na jazyk otvorí výber jazyka (téma Jazyk súboru).
- Zvýraznenie sa dopočítava: pri dlhom súbore zvýraznenie dobieha, text je použiteľný. Riadok je príliš dlhý na zvýraznenie: takýto riadok zostane bez farieb.
- Pri súbore, na ktorý sa vzťahuje .editorconfig, je vidieť položka .editorconfig; kliknutím sa súbor otvorí.

## [errors.file] Chybové hlásenia: súbory
- Súbor sa nepodarilo otvoriť: cesta (dôvod). Skontrolujte, že súbor existuje, že naň máte oprávnenie a že ho nedrží iný program.
- Uloženie sa nepodarilo: dôvod. Obsah zostáva v karte. Uložte inam (Uložiť ako) alebo opravte príčinu (miesto na disku, oprávnenia) a uložte znova.
- Záloha sa nepodarila, súbor zostal bez zmeny: príčinu opravte (zvyčajne miesto na disku) a uložte znova.
- Uložené, ale záloha sa nepodarila: súbor je v poriadku, chýba len záloha predchádzajúcej verzie.
- Súbor sa zmenil alebo Súbor už na disku nie je: pozri tému Zmena súboru zvonku.
- Znaky, ktoré kódovanie nepodporuje: vyberte iné kódovanie (napríklad UTF-8), alebo zvoľte Nahradiť a uložiť, čím sa znaky nahradia otáznikom.
- Po normalizácii by znaky nešlo zapísať v kódovaní: zmeňte kódovanie súboru, normalizáciu potom zopakujte.
- Zmena sa nepodarila, text sa medzitým zmenil: príkaz zopakujte.
- Orezanie medzier pri ukladaní sa nepodarilo: súbor sa uloží bez orezania; vypnite orezanie medzier v nastaveniach, alebo súbor zmenšite.
- Veľký súbor v kódovaní ... sa zatiaľ nedá otvoriť: pozri tému Veľké súbory.
- Súbor názov má otvorený iný program a nedovoľuje ostatným zapisovať, preto sa otvoril len na čítanie. Zatvorte druhý program a potom zvoľte v lište Skúsiť znova (téma Zamknuté súbory).
- Súbor názov je otvorený na úpravy v inom okne Textidy, preto sa otvoril len na čítanie. Zatvorte súbor v druhom okne a potom zvoľte v lište Skúsiť znova, alebo Aj tak upraviť (téma Zamknuté súbory).
- Súbor názov je otvorený na úpravy v inej Textide (proces N), preto sa otvoril len na čítanie. Zatvorte súbor v tej Textide a potom zvoľte v lište Skúsiť znova, alebo Aj tak upraviť (téma Zamknuté súbory).
- Súbor názov je stále zamknutý. Skúsiť znova našlo zámok stále na mieste; najprv zatvorte druhý program alebo okno.
- V tejto karte nečaká na kontrolu žiadna zmena zvonka. Má čo ukázať, keď iný program zmení súbor karty bez neuložených úprav (téma Kontrola zmien zvonka).
- Skorší obsah sa nepodarilo uložiť do miestnej histórie, zmeny preto nejde skontrolovať. Použite Načítať znova.
- V karte vrátené, ale neuložené: dôvod. Súbor na disku sa nezmenil. Odstráňte dôvod a kartu uložte znova.
- Iná kontrola je otvorená. Najprv ju dokončite, potom zvoľte Skontrolovať zmeny zvonka.
- Nie je to súbor: cesta. Vyberte súbor, nie priečinok (téma Osobitné otvorenie).
- Systém nedokázal otvoriť cesta. Skontrolujte, že je tomuto typu súboru v systéme priradený program.
- Nie je žiadna zatvorená karta na opätovné otvorenie. Znova otvoriť poslednú zatvorenú kartu zatiaľ nemá žiadny súbor na otvorenie (téma Osobitné otvorenie).

## [errors.files] Chybové hlásenia: panel Súbory
Pri nepodarenej operácii so súborom je nad dokumentom lišta Operácia zlyhala a dôvod, a vždy Nič sa nezmenilo.
- cesta neexistuje: obnovte strom (F5), súbor medzitým zmizol.
- cesta už existuje: zvoľte iný názov.
- Pre cestu chýba oprávnenie: zmeňte oprávnenia v správcovi súborov systému.
- cestu používa iný program: zavrite ten program a skúste to znova.
- Na disku nie je dosť miesta: uvoľnite miesto.
- názov nie je platný názov: odstráňte znaky, ktoré systém v názvoch zakazuje.
- S cestou to na tomto systéme takto nejde: použite správcu súborov systému.
- Priečinok sa nedá otvoriť: vyberte iný priečinok alebo skontrolujte oprávnenia.

## [errors.search] Chybové hlásenia: hľadanie
- Neplatný výraz: dôvod. Opravte regulárny výraz alebo vypnite .*; tlačidlo Skúsiť ukáže, ako sa výraz číta.
- Výraz je príliš pomalý a hľadanie ho zastavilo: zjednodušte výraz, najmä vnorené opakovania, alebo zvýšte nastavenie Časový limit regulárneho výrazu.
- Najprv vyberte text, v ktorom sa má hľadať: prepínač Výber je zapnutý bez výberu; vyberte text, alebo prepínač vypnite.
- Priečinok neexistuje: opravte cestu v poli Priečinok.
- Nič sa nenašlo: zhoda nie je; skontrolujte prepínače Aa, .* a ab.
- Zobrazených je prvých N zhôd, hľadanie sa zastavilo: zúžte hľadanie.
- Hľadanie bolo zrušené: spustite ho znova.
- Súbory s konfliktom ostali bez zmeny: pozri tému Hľadanie a nahrádzanie v súboroch.
- Žurnál obnovy nie je k dispozícii: nahrádzanie v súboroch sa vykoná bez istoty, že sa po páde dá dokončiť alebo vrátiť; radšej ho spustite, keď žurnál funguje.
- „...“ nie je číslo riadka: v okne Prejsť na riadok napíšte číslo, riadok:stĺpec, percento alebo @bajt (téma Prejsť na riadok).

## [errors.remote] Chybové hlásenia: vzdialené súbory a zdroje
Hlásenie o vzdialenom súbore alebo zdroji sa objaví v stavovom riadku, v lište nad textom alebo v dialógu. Každý riadok cituje hlásenie a hovorí, čo robiť.
- Nie je možné sa pripojiť k názov: dôvod. Skontrolujte názov servera, port, používateľa, heslo alebo kľúč aj svoju sieť. Ak používate proxy, skontrolujte aj ju (téma Sieťový proxy). Ak starý server SFTP odmieta kľúč, alebo s ním nemáte spoločný kľúčový algoritmus, pozri Starý podpis RSA (ssh-rsa) v téme Vzdialené pripojenia.
- POZOR: identita servera server nie je tá, ktorej ste predtým uverili. Program sa nepripojí, kým novú identitu nepotvrdíte. Opýtajte sa správcu servera, či server nebol preinštalovaný, a pripojte sa len vtedy, keď viete, prečo sa zmenila (téma Vzdialené pripojenia).
- Port musí byť číslo od 1 do 65535. Napíšte celé číslo od 1 do 65535, alebo nechajte pole prázdne a použije sa obvyklý port protokolu.
- Pripojenie sa neuložilo: dôvod. Dôvod hovorí, čo zlyhalo: priečinok profilu (oprávnenia, miesto na disku) alebo systémové úložisko prihlasovacích údajov (téma Čo táto verzia nevie). Opravte to a uložte znova.
- cesta na serveri neexistuje. Skontrolujte cestu. Cesta k priečinku ukáže jeho obsah, takže k súboru môžete prejsť od /.
- Súbor cesta nie je možné otvoriť: dôvod. Nič sa neotvorilo. Odstráňte dôvod (oprávnenie na serveri, prerušené pripojenie) a otvorte súbor znova.
- Nahranie súboru názov zlyhalo: dôvod. Server si ponecháva predchádzajúcu verziu, vaše zmeny zostávajú uložené tu. Odstráňte dôvod a zvoľte znova Nahrať na server; čiastočne odoslaný súbor sa doplní (téma Nahrať na server).
- Kontrola so serverom zlyhala: dôvod. Nič sa nestiahlo ani nezmenilo. Keď bude pripojenie fungovať, zvoľte v lište Skontrolovať znova, alebo Skontrolovať verziu na serveri.
- Miestna kópia súboru cesta bola zmazaná. Otvorte súbor zo servera znova (Otvoriť vzdialený súbor).
- Súbor nie je použiteľný zoznam pripojení: dôvod. Zvoľte súbor vytvorený príkazom Exportovať pripojenia (téma Záloha pripojení).
- Adresu adresa neobsluhuje žiadny plugin. Porovnajte schému na začiatku adresy so zoznamom v Otvoriť zo zdroja pluginu. Vypnutý plugin nič neposkytuje (téma Správca pluginov: inštalácia, aktualizácia, návrat a odobratie pluginov).
- Nemožno otvoriť adresa: dôvod. Nič sa neotvorilo. Odstráňte dôvod a skúste to znova.
- Nemožno uložiť názov: dôvod. Váš text zostáva v karte. Odstráňte dôvod a uložte znova, alebo použite Uložiť ako a zapíšte kópiu na disk; tým sa spojenie so zdrojom preruší.
- Zdroj názov zápis neprijíma. Tento zdroj len číta. Pomocou Uložiť ako si ponechajte kópiu na disku; tým sa spojenie so zdrojom preruší.
- názov neprijal názov: dôvod. Zmeny zostali v karte. Odstráňte dôvod a uložte znova. Plugin musí bežať (téma Karty, ktoré dodá plugin).
- Táto karta je len na čítanie, pretože je súbor zamknutý. Použite na lište Aj tak upraviť, alebo Uložiť ako. Zvoľte v lište Aj tak upraviť: každé uloženie potom najprv skontroluje súbor na disku. Alebo použite Uložiť ako (téma Zamknuté súbory).
- Zatiaľ nie je žiadne pripojenie. Vytvorte ho v príkaze Vzdialené pripojenia. Zvoľte Súbor, Vzdialené súbory, Vzdialené pripojenia a Nové pripojenie (téma Vzdialené pripojenia).
- Súbor názov na serveri už nie je verzia, ktorú ste otvorili. Nič sa nenahralo. Súbor na serveri sa po otvorení zmenil. Zvoľte Zobraziť rozdiely, zlúčte, čo potrebujete, uložte a nahrajte znova; Aj tak nahrať prepíše práve tú verziu servera, ktorú ste videli (téma Nahrať na server).
- Súbor názov bol na serveri zmazaný. Nič sa nenahralo. Súbor zo servera zmizol. Aj tak nahrať tam vašu kópiu vráti; Zrušiť nechá všetko, ako je.
- Certifikát servera server nevydala dôveryhodná autorita alebo nesedí na meno. Dôverujte mu, len ak tento server poznáte. Okno Identita servera ukáže odtlačok. Zvoľte Dôverovať a pripojiť len vtedy, keď server poznáte; inak okno zrušte a opýtajte sa správcu (téma Vzdialené pripojenia).
- Žiadny plugin neponúka súbory z adries s vlastnou schémou. Otvoriť zo zdroja pluginu vypíše zdroje, ktoré pluginy ponúkajú, a vypnutý plugin žiadny neponúka. Spustite alebo zapnite plugin v Správcovi pluginov (téma Správca pluginov: inštalácia, aktualizácia, návrat a odobratie pluginov).
- Súbor názov sa v zdroji názov zmenil od otvorenia. Nič sa nezapísalo a váš text zostal bez zmeny. Zvoľte Zobraziť rozdiely na porovnanie, Prepísať na nahradenie práve nájdenej verzie, alebo Zrušiť (téma Otvoriť zo zdroja pluginu).
- Súbor názov už v zdroji názov nie je. Nič sa nezapísalo a váš text zostal bez zmeny. Prepísať zapíše váš text do zdroja znova; Zrušiť ponechá text v karte a Uložiť ako zapíše kópiu na disk.
- Zdroj nie je dostupný, jeho verziu nemožno zobraziť. Zobraziť rozdiely potrebuje odpoveď zdroja. Uložte znova, keď odpovie.
- Pre „slová“ sa v názov nič nenašlo. Skúste iné slová, alebo napíšte adresu, ktorá začína schémou zdroja.
- Hľadanie v názov zlyhalo: dôvod. Nič sa neotvorilo. Odstráňte dôvod a hľadajte znova; záznam je na karte Vzdialené v okne výstupu.

## [errors.plugins] Chybové hlásenia: pluginy
Plugin, ktorý nejde nainštalovať alebo nebeží, sa ohlási v dialógu, v lište nad textom alebo v stavovom riadku. Každý riadok cituje hlásenie a hovorí, čo robiť.
- Súbor nie je čitateľný ZIP. Nič sa nenainštalovalo. Stiahnite ZIP pluginu znova alebo požiadajte autora o nový.
- ZIP obsahuje cestu, ktorá by sa zapísala mimo priečinka pluginu. Nič sa nenainštalovalo. Autor musí plugin zabaliť znova.
- ZIP sa rozbalí na viac, než je povolené. Nič sa nenainštalovalo. Požiadajte autora o menší balíček.
- ZIP nemá v koreni súbor nkspad-plugin.json. Súbor musí ležať priamo v koreni ZIPu, nie v podpriečinku.
- Manifest je odmietnutý: Riadky za ním hovoria, ktorá položka je zlá; autor musí opraviť nkspad-plugin.json.
- ID pluginu patrí vstavanému pluginu. Id vstavaného pluginu nejde použiť; autor musí zvoliť iné id.
- Rovnaká alebo novšia verzia tohto pluginu už je nainštalovaná. Nič sa nenainštalovalo. Správca sa vie vrátiť len na predchádzajúcu verziu, ktorú si ponechal.
- Tento ZIP obsahuje iný plugin (id), nie aktualizáciu vybraného pluginu. Zvoľte plugin, ktorému ZIP patrí, alebo ho nainštalujte ako nový plugin príkazom Nainštalovať plugin zo ZIP.
- Plugin sa nepodarilo nainštalovať: Dôvod nasleduje za hlásením. Nič sa nenainštalovalo.
- Zásuvný modul názov sa nepodarilo spustiť: dôvod. Prečítajte si dôvod. Ak program pluginu zmizol, nainštalujte plugin znova z jeho ZIPu.
- Zásuvný modul názov prestal bežať (dôvod). Znova sa spustí o N s. Počkajte: plugin sa spustí sám znova. Zobraziť výstup v lište otvorí posledné chybové riadky pluginu.
- Zásuvný modul názov prestal bežať (dôvod). Po opakovaných pádoch je vypnutý. Zostane vypnutý. Zobraziť výstup v lište povie prečo; plugin aktualizujte alebo nainštalujte znova a zapnite ho v Správcovi pluginov.
- Karta názov sa zavrela: jej zásuvný modul ju zavrel alebo skončil. Neuložené zmeny sú stratené. Kartu uložte skôr, než sa plugin zastaví: Uložiť pošle text pluginu (téma Karty, ktoré dodá plugin).
- ZIP obsahuje symbolický odkaz. Nič sa nenainštalovalo. Autor musí plugin zabaliť znova bez symbolických odkazov.
- ZIP má viac súborov, než je povolené. Nič sa nenainštalovalo. Požiadajte autora o balík s menej súbormi.
- ZIP obsahuje rovnaký súbor dvakrát. Nič sa nenainštalovalo. Autor musí plugin zabaliť znova, každý súbor raz.
- Plugin názov sa nespustil: dôvod. Prečítajte si dôvod; posledné riadky pluginu sú vo výstupe Úlohy. Zvoľte v Správcovi pluginov znova Spustiť alebo Reštartovať (téma Procesy pluginov: kedy sa spúšťajú, ako ich vidno a ako končia).
- klávesy pre príkaz nič nerobí: rovnaké klávesy má príkaz (pôvod). Vstavaná väzba, väzba profilu alebo používateľa na rovnakých klávesoch má prednosť pred pluginom. Dajte príkazu pluginu iné klávesy v súbore klávesových skratiek, alebo zmeňte druhú väzbu.
- klávesy (príkaz) je začiatok klávesy (príkaz), takže dlhšiu skratku nejde zadať. Zmeňte klávesy jedného z dvoch príkazov tak, aby žiadna postupnosť nebola začiatkom druhej.
- Nedá sa načítať: dôvod. Nainštalujte plugin znova z jeho ZIP, alebo ho odoberte (téma Správca pluginov: inštalácia, aktualizácia, návrat a odobratie pluginov).
- Táto karta ukazuje dáta, ktoré dodal zásuvný modul. Je len na čítanie a nedá sa uložiť. Uložiť aj Uložiť ako to povedia v stavovom riadku. Čo potrebujete, skopírujte do vlastnej karty (téma Karty, ktoré dodá plugin).
- Táto karta patrí zásuvnému modulu. Uložiť ju pošle modulu, do súboru ju uložiť nejde. Uložiť pošle text pluginu; Uložiť ako pri tejto karte nie je k dispozícii.

## [errors.agents] Chybové hlásenia: MCP, /ide a agenti
Hlásenia servera MCP, mosta /ide a agentov sa objavujú v stavovom riadku, v dialógoch a v paneli agenta. Každý riadok cituje hlásenie a hovorí, čo robiť. Nič sa na vaše karty nepoužije bez vášho potvrdenia, takže nepodarený krok ich nechá, ako boli.
- Server MCP sa nepodarilo spustiť: dôvod. Odstráňte dôvod a zvoľte Server MCP znova. Zatiaľ sa nič nezdieľa.
- Najprv zapnite server MCP (Nástroje, Agenti a AI, Server MCP). Server zapnite a kartu potom zdieľajte znova (téma Editor ako server MCP).
- Túto kartu nemožno zdieľať. Zdieľať ide len textové karty. Porovnanie ani zoznam výsledkov hľadania nie.
- Výber je väčší ako N B. Vyberte menej, alebo zdieľajte celú kartu. Vyberte menej, alebo zdieľajte celú kartu.
- Most /ide sa nepodarilo spustiť: dôvod. Odstráňte dôvod a zvoľte Most /ide znova.
- Most /ide bol vypnutý: dôvod. Agent hovorí verziou protokolu, ktorú Textida nepozná. V kartách sa nič nezmenilo. Použite verziu Claude Code, ktorá hovorí protokolom, ktorý Textida pozná, a most potom zapnite znova (téma Most /ide pre Claude Code).
- K mostu /ide nie je pripojený žiadny agent. Spustite /ide v Claude Code v termináli v priečinku tohto okna.
- názov sa nepodarilo vyskúšať: dôvod. Dôvod uvádza chybu a posledné riadky, ktoré program napísal na štandardný chybový výstup. Opravte nastavenie servera v súbore jeho agenta (Textida ten súbor nikdy nemení) a skúste to znova.
- Bez odpovede do N s. Serveru bolo povedané, aby ten požiadavok ukončil. Overte, že server mimo Textidy štartuje a odpovedá, a skúste to znova.
- Úryvok pre agent neprešiel kontrolou formátu: dôvod. Nič sa nezapísalo. Položka používa niečo, čo formát druhého agenta nevie; opravte ju v jej zdrojovom súbore a preveďte znova.
- názov zlyhal: dôvod. Zoznam sa zavrie. Posledné riadky programu sú vo výstupe Úlohy.
- Pre názov nebola zadaná hodnota, nič sa nespustilo. Pripojte sa znova a hodnotu napíšte; uloží sa do úložiska prihlasovacích údajov a nikam inam.
- názov odmietol kľúč. Uložená hodnota premenné bola zabudnutá, spýtam sa znova. Keď sa vás program opýta, napíšte nový kľúč.
- názov odmietol kľúč. Nepochádza z úložiska prihlasovacích údajov Textidy (je v prostredí alebo priamo v konfigurácii), zmeňte ho tam. Zmeňte kľúč tam, kde je, v prostredí alebo v konfiguračnom súbore; Textida ho tam nemení.
- Nie je to objekt JSON. Argumenty napíšte ako objekt JSON, napríklad {"name": "value"}; {} znamená žiadne.
- Zobrazených je prvých N z N znakov. Zvyšok je odrezaný. Požiadajte nástroj o menej (téma Servery MCP agentov).
- agent sa nepodarilo spustiť: dôvod. Overte, že je program nainštalovaný a spustí sa v termináli; Textida žiadnych agentov neinštaluje.
- Najprv otvorte súbor alebo priečinok; agent pracuje v jeho priečinku. Najprv otvorte súbor alebo priečinok a potom agenta spustite.
- Agent už beží. Najprv ho zastavte príkazom Zastaviť agenta.
- Najprv spustite agenta. Spustite agenta príkazom Spustiť agenta a potom kartu zdieľajte (téma Agent cez ACP).
- Túto kartu nemožno s agentom zdieľať. Agent pomenúva súbor cestou: kartu najprv uložte. Porovnanie ani zoznam výsledkov hľadania zdieľať nejde.
- Ťah ešte beží. Najprv ho zrušte. Zvoľte Zrušiť ťah agenta, alebo počkajte, kým ťah skončí.
- Agent neodpovedal včas: dôvod. Ťah skončil. Pošlite správu znova, alebo agenta zastavte a spustite znova.
- Agent zlyhal: dôvod. Prečítajte si dôvod v paneli; ak agent už nebeží, spustite ho znova.
- V súboroch Claude Code, Cursoru, Codexu a OpenCode nie sú žiadne servery MCP. Príkaz číta konfiguračné súbory týchto agentov. Pridajte server do súboru jedného agenta a príkaz spustite znova (téma Servery MCP agentov).
- Nepodarilo sa prečítať: súbory. Uvedené súbory sa preskočia a ostatné sa vypíšu. Opravte uvedený súbor tam, kde ho agent drží; Textida ho nikdy nemení.
- názov neponúka žiadne nástroje ani zdroje dát. Server odpovedal, ale neponúka nič na volanie. Skontrolujte jeho nastavenie v súbore jeho agenta.
- nástroj hlási chybu, jej text je v novej karte. Volanie server dostal a server hlási chybu. Prečítajte si text v novej karte a nástroj zavolajte znova s inými argumentmi.
- Hodnotu názov sa nepodarilo uložiť (dôvod); použije sa len pre toto spojenie. Ďalšie pripojenie sa na hodnotu opýta znova. Odstráňte príčinu uvedenú v dôvode.
- Most /ide tohto okna je vypnutý. Zapnete ho v ponuke Nástroje, Agenti a AI, Most /ide. Potom príkaz zopakujte (téma Most /ide pre Claude Code).
- agent verzia N (tabuľka uvádza M). Je to poznámka v paneli agenta, nie chyba: agent sa napriek tomu spustí, ale táto verzia nie je overená (téma Agent cez ACP).
- agent: verziu sa nepodarilo zistiť (dôvod). Neoverené. Aj to je poznámka v paneli agenta: agent sa napriek tomu spustí, ale jeho verzia nie je overená.

## [errors.tools] Chybové hlásenia: nástroje, lintery, jazykové servery a Git
Tieto hlásenia pochádzajú z programov, ktoré editor spúšťa za vás. Objavujú sa v stavovom riadku, vo výstupe Úlohy alebo v lište nad textom. Každý riadok cituje hlásenie a hovorí, čo robiť.
- názov ešte beží. Najprv ho zastavte. Beží vždy len jeden nástroj. Počkajte na neho, alebo zvoľte Zastaviť bežiaci nástroj.
- názov sa nedá spustiť: dôvod. Dôvod uvádza premennú alebo program. Neznáma premenná, alebo taká, ktorá pre tento dokument neplatí, zastaví beh skôr, než čokoľvek začne (téma Nástroje: spustenie externého programu).
- Zastavené: uplynul časový limit N s. Zvýšte timeoutSeconds v definícii nástroja, alebo nastavenie Predvolený časový limit nástrojov.
- názov nebežal: program sa nenašiel vo vendor/bin, node_modules/.bin, .venv ani v PATH. Nainštalujte ho tam alebo uveďte jeho cestu v toolPaths v saveActions.json. Nainštalujte program, alebo uveďte jeho cestu ako toolPaths v saveActions.json (téma Lintery).
- názov nedobehol za N s a bol zastavený. Nálezy zo skoršieho behu zostávajú. Zvýšte lintTimeoutSeconds v saveActions.json.
- Uložené bez formátovania: dôvod. Súbor sa uložil, ako bol. Odstráňte dôvod a uložte znova, alebo formátovanie vypnite (téma Akcie pri uložení: formátovať, spustiť nástroj, nahrať).
- Nástroj ešte nebol potvrdený; spustite ho raz ručne cez Spustiť nástroj. Spustite nástroj raz príkazom Spustiť nástroj a potvrďte jeho príkaz a priečinok; potom môže bežať pri uložení.
- Nahrávanie súborov z folder na názov nie je povolené; uložte súbor projektu ručne a povoľte ho. Uložte súbor projektu ručne: program sa opýta a nahrávanie pre ten projekt môžete povoliť.
- Dotazy na register nie sú možné: nie sú povolené. Zvoľte Nástroje, Dáta a schémy, Skontrolovať verzie balíkov a pre register súhlaste. Ak je príčinou sieťový proxy, kontrola povie, čo robiť: proxy žiada prihlásenie, odmietol uložené prihlásenie, používateľské meno nemá uložené heslo alebo sa nedá prečítať sieťové nastavenie (téma Sieťový proxy).
- schéma názov: stiahnutie nie je povolené. Zvoľte Nástroje, Dáta a schémy, Povoliť stiahnutie schémy a pre server súhlaste (téma Schémy pre JSON, YAML a TOML: kontrola, dopĺňanie a popisy).
- Vedľa otvoreného súboru ani v nadradených priečinkoch nie je Makefile. Otvorte súbor v priečinku, ktorý má Makefile, alebo priamo Makefile (téma Makefile: spustenie cieľa).
- Jazykový server pracuje len s textovými dokumentmi, nie s veľkými súbormi zobrazenými po stránkach. Súbor v stránkovanom režime sa jazykovému serveru nikdy nepredá (téma Veľké súbory (stránkovaný režim)).
- Jazykový server pre jazyk sa nenašiel: program. Nainštalujte server tak, aby sa jeho program našiel v PATH alebo v priečinku projektu, alebo nastavte jeho cestu ako „lsp:“ a jazyk v toolPaths v saveActions.json (téma Jazykový server: definícia, odkazy, premenovanie, dopĺňanie a diagnostika).
- Jazykový server pre jazyk sa nepodarilo spustiť: dôvod. Prečítajte si dôvod, odstráňte ho a spustite príkaz tej skupiny znova.
- Jazykový server pre jazyk neočakávane skončil (podrobnosť). Editor ho spustí znova sám. Keď upozornenie hovorí, že to vzdal, spustite ľubovoľný príkaz tej skupiny znova: server sa spustí a dostane otvorené dokumenty znova.
- Jazykový server pre jazyk sa ani po počet pokusoch nepodarilo udržať spustený. Editor ho už sám nespúšťa. Spustite ľubovoľný príkaz tej skupiny a skúsi to znova.
- Program git sa nepodarilo spustiť: dôvod. Program git musí byť nainštalovaný a nájdený v PATH (téma Git: stav, porovnanie a príprava úseku).
- Súbor nie je v repozitári Git. Otvorte súbor z repozitára Git.
- Index súboru súbor sa zmenil od posledného načítania (iným programom). Nič sa nezapísalo. Skontrolujte zmeny a pripravte úsek znova.
- Súbor má nevyriešený konflikt zlučovania. Vyriešte ho a až potom pripravujte úseky. Vyriešte konflikt príkazom Git: konflikt, vziať naše zmeny / vziať ich zmeny / vziať obe strany, súbor uložte a potom zvoľte Git: označiť súbor ako vyriešený.
- Otvorený súbor nie je manifest balíkov. Otvorte manifest balíka a príkaz zvoľte znova (téma Manifesty balíkov: názvy, verzie a značka novšej verzie).
- Otvorený súbor nie je package.json ani composer.json. Otvorte package.json alebo composer.json a príkaz zvoľte znova (téma Skripty balíka: npm a Composer).
- V súbore súbor nie sú žiadne skripty. Pridajte do súboru sekciu scripts, alebo otvorte iný súbor.
- register nedal použiteľnú odpoveď: dôvod. Nič sa nezmenilo. Skúste to neskôr; chyba môže byť v registri alebo v sieťovom proxy (téma Sieťový proxy).
- Manifest je príliš veľký na kontrolu. Skontrolujte menší manifest.
- Dokument práve používa iný príkaz. Skúste to znova. Počkajte, kým druhý príkaz skončí.
- Otvorený súbor sa podľa schémy nekontroluje. Povoliť stiahnutie schémy pôsobí na súbor, ktorý sa kontroluje podľa schémy (téma Schémy pre JSON, YAML a TOML: kontrola, dopĺňanie a popisy).
- Žiadne stiahnutie schémy tohto súboru nečaká na váš súhlas. Povoliť stiahnutie schémy sa pýta len vtedy, keď kontrola súboru potrebuje schému zo servera, ktorý ste ešte nepovolili.
- schéma názov: nenačítané. Schému sa nepodarilo prečítať, bola príliš veľká alebo neplatná; súbor sa podľa nej nekontroluje. Opravte alebo nahraďte schému.
- schéma názov: nekontrolované (tvar YAML nie je podporovaný). Súbor sa podľa tejto schémy nekontroluje; v súbore sa nič nemení.

## [limits] Čo táto verzia nevie
Pomocník opisuje len to, čo táto verzia vie. Tieto veci v nej nie sú a tu je, čo robiť namiesto nich:
- Aktualizácie: Automatické aktualizácie vyžadujú nastavený podpisový kľúč. Windows potrebujú miestny NTFS s podporou transakcií; macOS overuje podpis aplikácie a notarizáciu. Inštalácie Linuxu z .deb sa aktualizujú cez apt.
- Uložené heslá: Windows (Správca poverení), macOS (Kľúčenka) a Linux (Secret Service cez libsecret). Úložiská pre macOS a Linux zatiaľ nikto nevyskúšal na skutočnom systéme. Ak systémové úložisko chýba, program heslo nikam neukladá a pýta si ho pri každom pripojení (téma Vzdialené pripojenia).
- Pluginy: plugin je program, ktorý beží s právami vášho používateľa. Jeho oprávnenia sú záznam toho, čo ste povolili, nie izolácia, a podpisy pluginov sa nekontrolujú (téma Správca pluginov: inštalácia, aktualizácia, návrat a odobratie pluginov). Inštalujte len pluginy, ktorým dôverujete.
- Asistenti: most /ide a agent cez ACP nie sú overené so skutočnými programami (témy Most /ide pre Claude Code a Agent cez ACP). Pripojenie, ktoré nejde, program ohlási s dôvodom v stavovom riadku alebo vo výstupe Úlohy.
- Veľké súbory: úpravy v stránkovanom režime sú obmedzené (téma Veľké súbory (stránkovaný režim)). Jazykový server, formátovanie a väčšina príkazov, ktoré menia text, tam nefungujú. Bajty súboru akejkoľvek veľkosti zmeníte v hexe.
- Hex: dve revízie z miestnej histórie nejde porovnať bajt po bajte a šablóny štruktúry sú podmnožina formátu .ksy (téma Hex: šablóna štruktúry).
- Programy, ktoré editor len spúšťa (git, lintery, formátovače, jazykové servery, make, npm, Composer, HTML Tidy): musia byť nainštalované a nájdené v PATH. Editor žiadny z nich nesťahuje.
- Ponuka Prieskumníka a priradenie súborov: len Windows.
- Jazyky rozhrania: čeština, angličtina, slovenčina, nemčina a zjednodušená čínština. Staré preklady PSPadu sa prevziať nedajú.

## [edit.clips] Klipy
commands: nks.edit.insertClip, nks.edit.clipFromSelection, nks.clips.editVariables, nks.clips.editProjectVariables, nks.snippet.next, nks.snippet.previous, nks.snippet.end
Klip je kus textu s miestami pre premenné a kurzory. Klipy dodávajú dátové pluginy v priečinku plugins v profile; jeden podpriečinok na plugin, so súborom nkspad-plugin.json a bez programu.
1. Zvoľte Úpravy, Vkladanie, Vložiť klip. Zoznam ukazuje klipy s náhľadom textu, ktorý by sa vložil.
2. Vyberte klip. Ak má formulár, vyplňte ho: náhľad sleduje, čo píšete, zlá hodnota je označená a OK zostane zošedlé, kým každá hodnota nesedí so svojím typom.
3. Text sa vloží do každého kurzora a nahradí každý výber, ako jeden krok Späť. Kurzory skončia tam, kde má klip značku $|.
- Uložiť výber ako klip sa opýta na názov a pridá označený text do vašej vlastnej knižnice (plugin user.clips, priečinok user-clips). Text sa uloží doslovne, takže dolár v ňom zostane dolárom. Klip je v zozname hneď.
- Jazyk šablón: ${name} je premenná, $| značí kurzor (koľko chcete), $$ je znak dolára. Konce riadkov sa zmenia na koniec riadka dokumentu.
- Snippety: klip (a volanie pluginu snippet/insert s "format": "template") smie používať číslované zástupné miesta: $1, ${1:predvolený text}, ${1|jedna,dva,tri|}, $0 (konečný kurzor). Rovnaké číslo na viacerých miestach sa upravuje spoločne. Po vložení je vybrané prvé miesto; Tab skočí na ďalšie, Shift+Tab na predchádzajúce a po poslednom ide kurzor na $0. Esc alebo klik mimo snippetu ho ukončí. Miesto so zoznamom hodnôt otvorí zoznam na výber. Pri viacerých kurzoroch má každý svoj snippet a miesta sa prechádzajú spoločne.
- Riadky snippetu za prvým dostanú odsadenie riadka, na ktorom snippet začína; tabulátory v jeho vlastnom odsadení sa zmenia na odsadenie dokumentu (tabulátory alebo medzery). Klip bez číslovaných miest sa vkladá tak, ako je.
- V snippete $| nie je kurzor a dolár pred číslicou je zástupné miesto: dolár napíšte $$ alebo \$. Okrem ${name} fungujú premenné TM_SELECTED_TEXT, TM_FILENAME, TM_FILENAME_BASE, TM_DIRECTORY, TM_FILEPATH, UUID a CURRENT_YEAR, CURRENT_YEAR_SHORT, CURRENT_MONTH, CURRENT_DATE, CURRENT_HOUR, CURRENT_MINUTE, CURRENT_SECOND (aj ako $NAME). Text, ktorý do syntaxe nezapadá, zostane, ako je.
- Predvolený text môže obsahovať ďalšie zástupné miesta: ${1:for (${2:i} = 0)}. Tab navštevuje miesta ako zvyčajne podľa čísel; miesto, ktoré obsahuje ďalšie, sa upravuje tam, kde stojí, a ostatné výskyty jeho čísla ukazujú text bez zmeny. Transformácia ukáže miesto so zmeneným textom: ${1/regex/formát/voľby} pre zástupné miesto (výskyt sleduje, čo píšete do miesta 1) a ${NAME/regex/formát/voľby} pre premennú. Formát má $1, ${1:/upcase}, ${1:/downcase}, ${1:/capitalize}, ${1:/camelcase}, ${1:/pascalcase}, ${1:+text ak}, ${1:?text ak:text inak} a ${1:-text inak}; voľby sú g (každá zhoda, inak len prvá), i, m a s. Lomku v regulárnom výraze aj vo formáte napíšte \/; výraz má syntax .NET. Miesta vnorené hlbšie, než povoľuje limit, zostanú ako text; snippet, ktorý prerastie limit dĺžky alebo ktorého transformácia beží príliš dlho, sa odmietne so správou.
- Odkiaľ premenná berie hodnotu, od najsilnejšieho: 1. hodnota napísaná vo formulári klipu, 2. premenné projektu, 3. vaše vlastné premenné (Upraviť používateľské premenné v palete príkazov otvorí súbor variables.json v profile: jeden objekt JSON s menom a textom), 4. vstavané. Rovnaké meno dá rovnakú hodnotu v klipe, recepte aj externom nástroji.
- Premenné projektu: Upraviť premenné projektu v palete príkazov otvorí súbor .textida/variables.json projektu otvoreného súboru, v rovnakom tvare ako variables.json v profile. Projekt je najbližší priečinok nad súborom, ktorý takýto súbor má; keď žiadny nemá, súbor sa vytvorí v najbližšom priečinku s priečinkom .textida alebo .git. Jeho mená platia len pre súbory toho projektu a majú prednosť pred vašimi premennými rovnakého mena. Poškodený súbor zastaví klipy, recepty aj nástroje v tom projekte a v správe sa menuje. Externý nástroj, ktorého príkaz používa premennú projektu, sa po zmene jej hodnoty pýta na potvrdenie znova, rovnako ako po zmene definície.
- Vstavané premenné: file.path, file.dir, file.name, file.base, file.ext (neuložený dokument file.* nemá), date (rrrr-MM-dd), time (HH:mm:ss), datetime (nastavenie Formát dátumu a času), guid (pre každý kurzor nový), selection (text vybraný pri tomto kurzore), user.name. Meno bez hodnoty vloženie zastaví a stavový riadok ho vypíše.
- Polia formulára: name, label, type, default, choices, required. Typy: text, integer (celé číslo), number (desatinná bodka), color (#RGB, #RGBA, #RRGGBB, #RRGGBBAA), date (rrrr-MM-dd), file (existujúci súbor), choice (jedna z hodnôt choices). Predvolená hodnota smie používať premenné, napríklad ${date}.
- V nkspad-plugin.json je klip {"id": "box", "title": "Box", "text": "<div>$|</div>", "fields": [...]} v contributes.clips; klip s "command" dostane aj príkaz toho mena.
- Problémy s pluginom (poškodený súbor, program v dátovom plugine) sa ukážu v stavovom riadku a plugin sa preskočí.
- Klipy nefungujú v dokumente len na čítanie ani v stránkovanom režime (téma Veľké súbory).

## [file.templates] Nový súbor zo šablóny
commands: nks.file.newFromTemplate
1. Zvoľte Súbor, Nový zo šablóny a vyberte šablónu. Šablóna s formulárom sa pýta na hodnoty rovnako ako klip.
2. Otvorí sa nová karta s textom šablóny a kurzormi na jej značkách $| (na začiatku, keď žiadnu nemá).
- Šablóny sú tiež dáta: contributes.templates v nkspad-plugin.json, s id, title, text, fields a voliteľne command. Používajú jazyk šablón a premenné z témy Klipy; nový súbor nemá premenné file.*.

## [edit.convert] Prevod textu
commands: nks.edit.convert
Prevod zmení text všetkých výberov naraz, alebo celého súboru, keď nič nie je označené. Nový text zostane označený.
1. Zvoľte Úpravy, Prevody a recepty, Previesť. Zoznam ukáže prevody s náhľadom na označenom texte (keď nič nie je označené, na prvej vzorke prevodníka).
2. Vyberte jeden. Všetky výbery sa zmenia jedným krokom Späť. Keď sa niektorý nedá previesť, nič sa nezmení a stavový riadok povie prečo.
- Zopakovať posledný príkaz spustí posledný prevod bez zoznamu.
- Prevodníky sú dáta: contributes.converters v nkspad-plugin.json, s id, title, rules a voliteľne samples a command. Pravidlo je {"find": "&", "replace": "&amp;", "regex": false, "ignoreCase": false}. Pravidlá bežia v poradí, každé nad výsledkom predchádzajúceho. So zapnutým regex platí dialekt hľadania: replace smie používať $1, ${name}, $& a kódy veľkosti písmen \U \L \E \u \l.
- Vzorka je {"input": "...", "expected": "..."}. Pri čítaní pluginu sa každá vzorka prevedie. Prevodník, ktorého vzorka dá iný text, ktorý nemá pravidlá, má prázdne find alebo chybný regulárny výraz, sa odmietne a plugin sa preskočí s dôvodom v stavovom riadku.
- Prevodník s "command" dostane aj príkaz toho mena, ktorý prevádza hneď, bez zoznamu.
- Špeciálne prevody samotného editora sú v tom istom zozname (téma Špeciálne prevody).

## [edit.specialConversion] Špeciálne prevody
commands: nks.edit.convert.decToHex, nks.edit.convert.hexToDec, nks.edit.convert.urlEncode, nks.edit.convert.urlDecode, nks.edit.convert.quotedPrintableEncode, nks.edit.convert.quotedPrintableDecode, nks.edit.convert.base64Encode, nks.edit.convert.base64Decode, nks.edit.convert.removeAccents, nks.edit.convert.tabsToSpaces
Prevody, ktoré má editor sám. Každý je príkaz v palete aj v ponuke Úpravy, Prevody a recepty a je aj v zozname Previesť. Zmení text všetkých výberov naraz jedným krokom Späť, alebo celého súboru, keď nič nie je označené. Nový text zostane označený.
1. Označte text na prevod, alebo nič neoznačujte a prevedie sa celý súbor. Viac výberov sa prevedie naraz.
2. Zvoľte Úpravy, Prevody a recepty a potom prevod, alebo ho spustite z palety.
3. Nový text nahradí starý jedným krokom Späť a zostane označený.
- Desiatkové číslo na šestnástkové a späť: výber musí byť jedno celé číslo od 0 do 18446744073709551615 (FFFFFFFFFFFFFFFF), šestnástkové smie začínať 0x. Medzery a konce riadkov okolo čísla zostanú. 255 dá FF, ACE dá 2766.
- Text na URL kódovanie zapíše všetko okrem písmen A až Z, číslic a znakov - _ . ~ ako %XX bajtov UTF-8, medzeru ako %20 a koniec riadku ako %0D%0A, alebo %0A v súbore s koncami riadkov LF. URL kódovanie na text číta %XX späť; % bez dvoch šestnástkových číslic zostane, ako je.
- Text na quoted-printable nechá tlačiteľné znaky ASCII a medzery, ostatné bajty UTF-8 vrátane koncov riadkov a znaku = zapíše ako =XX. Quoted-printable na text číta =XX a vynechá = na konci riadku; iné = prevod odmietne.
- Text na Base64 kóduje bajty UTF-8. Base64 na text preskočí medzery a konce riadkov vnútri a odmietne text, ktorý nie je Base64 alebo ktorého bajty nie sú UTF-8.
- Odstrániť diakritiku zloží z písmen dĺžne, mäkčene, krúžky a prehlásky (č na c, ô na o). Písmená bez rozkladu (ł, ø, ß) a značky iných písiem zostanú.
- Tabulátory na medzery nahradí každý tabulátor medzerami po ďalšiu zarážku podľa veľkosti tabulátora dokumentu. Počíta sa od stĺpca, kde výber začína.
- Keď prevod niektorý výber neprečíta, nezmení sa nič a stavový riadok to povie. Zopakovať posledný príkaz spustí ten istý prevod znova.
- Prevod názov nebehol: text nemá tvar, ktorý tento prevod číta. Nič sa nezmenilo. Označte text v tvare, ktorý prevod číta, napríklad pri Desiatkové číslo na šestnástkové jedno celé číslo.
- Nie je čo meniť. Prevod by dal rovnaký text.

## [edit.recipes] Recepty úprav
commands: nks.edit.runRecipe
Recept vyberie časti otvoreného súboru, zmení ich a pred zápisom ukáže výsledok.
1. Zvoľte Úpravy, Prevody a recepty, Spustiť recept úprav. Zoznam ukáže každý recept so zmenami, ktoré by v tomto súbore urobil.
2. Vyberte jeden. Okno náhľadu vypíše každú zmenu: riadok, stĺpec, starý a nový text. Tlačidlom Použiť ich zapíšete.
3. Všetky zmeny sú jeden krok Späť; Späť vráti súbor presne do pôvodného stavu. Zmenené časti zostanú označené. Nič sa nezapíše, keď sa súbor medzitým zmenil alebo recept nejde spustiť (premenná bez hodnoty, príliš pomalý vzor).
- Recept pracuje s výbermi, alebo s celým súborom, keď nič nie je označené. Zopakovať posledný príkaz použije posledný recept bez náhľadu.
- Recepty sú dáta: contributes.recipes v nkspad-plugin.json, s id, title, steps a voliteľne command. Kroky, ktoré vyberajú, idú prvé. {"kind": "matches", "find": "...", "regex": false, "ignoreCase": false, "wholeWord": false} ponechá zhody vo vnútri doterajších častí. {"kind": "columns", "from": 3, "to": 5} ponechá stĺpce 3 až 5 každého riadku (počíta sa v znakoch od 1; to 0 alebo vynechané znamená do konca riadku; kratší riadok nedá nič).
- Kroky, ktoré menia: {"kind": "convert", "converter": "id"} (prevodník rovnakého pluginu), {"kind": "replace", "find": "...", "replacement": "...", "regex": false} a {"kind": "set", "text": "..."}, ktorý nahradí časť textom v jazyku šablón klipov. V ňom je ${selection} samotná časť a premenné majú rovnaké hodnoty ako v klipe (téma Klipy); kurzory $| sa ignorujú.
- Recept bez krokov, s neznámym druhom, chybným vzorom, neznámym prevodníkom, vyberajúcim krokom po meniacom alebo bez meniaceho kroku sa pri čítaní pluginu odmietne.

## [edit.recipeFiles] Recepty nad súbormi
commands: nks.edit.runRecipeFiles
Uložený recept sa pustí znova nad inou sadou súborov. Každú zmenu uvidíte vopred; nič sa nezapíše, kým ju nepoužijete.
1. V palete príkazov zvoľte Spustiť recept nad súbormi a vyberte recept: z dátového pluginu, alebo súbor v priečinku recipes v profile.
2. Vyberte súbory: priečinok s maskou súborov (napríklad *.cs;*.txt; platia ignorovacie súbory hľadania), otvorené karty, alebo súbory z výsledkov hľadania.
3. Karta Výsledky hľadania ukáže zmeny po súboroch s rovnakými začiarkavacími políčkami ako Replace in Files. Použiť zapíše začiarknuté. Súbor, ktorý po náhľade zmenil niekto iný, sa neprepíše: ohlási sa ako konflikt a ostatné súbory sa zapíšu. Otvorené dokumenty dostanú jeden krok Späť.
- Súbor s receptom je JSON s id, title a steps, rovnaké polia ako recept v nkspad-plugin.json, a voliteľne version a zoznam converters (prevodníky, ktoré menujú kroky convert). Súbor bez version je verzia 1, formát prvých receptov, a načíta sa ako predtým. Súbor novšej verzie sa odmietne so správou.
- Kroky: matches, columns, convert, replace a set fungujú ako v Receptoch úprav (každý súbor je celý svojím textom). Krok {"kind": "format", "formatter": "id"} pustí formátovač z Akcií pri uložení nad výsledkom predchádzajúcich krokov; musí byť posledný, jeho časový limit je formatTimeoutSeconds v saveActions.json (bez neho dočasných 10 sekúnd) a pracuje so súbormi s názvom a príponou, ktorú ten formátovač pozná. Súbor, kde krok nejde vykonať, sa vynechá a ohlási s dôvodom.
- Každý súbor si drží svoje kódovanie a konce riadkov; nový znak, ktorý kódovanie neunesie, sa ukáže ako zmena, ktorú nejde použiť. Krok format sa nad jedným súborom v Spustiť recept úprav nespustí.

## [edit.aiContext] Kopírovať ako kontext pre AI
commands: nks.edit.copyAiContext
Vloží do schránky výber, súbor, otvorené karty alebo otvorený priečinok ako jeden blok v Markdowne alebo XML, ktorý vložíte do AI asistenta. Nič sa nikam neposiela.
1. Zvoľte Úpravy, Schránka, Kopírovať ako kontext pre AI a vyberte, čo kopírovať: Výber (všetky výbery), Tento súbor, Otvorené karty alebo Otvorený priečinok.
2. Náhľad ukáže, koľko súborov sa vloží, veľkosť ako Markdown a ako XML a čo bolo vynechané s dôvodom. Zvoľte Kopírovať ako Markdown alebo Kopírovať ako XML.
- Pri každom súbore je cesta, riadky, jazyk, kódovanie a revízia. Súbor s neuloženými zmenami je označený a text je ten, ktorý je teraz v editore.
- Vynechané a pomenované: súbory .env (ich hodnoty sa nikdy nekopírujú, ani keď sú v editore zobrazené), súbory a priečinky vylúčené súbormi ignorovania, skryté, binárne súbory, súbory nad limitom veľkosti pri prechádzaní priečinka a súbory, ktoré sa nedajú prečítať.
- Veľký súbor v stránkovanom režime sa nikdy nekopíruje celý: len jeho výber. Bez výberu je uvedený ako vynechaný.
- Súbor alebo výber, ktorý sa nezmestí do zvyšku limitu veľkosti celého kontextu, sa vynechá a je uvedený aj s limitom; menší súbor za ním sa ešte môže zmestiť.

## [edit.fragment] Úprava reťazca ako JSON, SQL alebo HTML
commands: nks.edit.fragmentJson, nks.edit.fragmentSql, nks.edit.fragmentHtml, nks.edit.fragmentWriteBack
Reťazec v súbore PHP alebo JavaScript sa otvorí v samostatnej karte vo zvolenom jazyku a vracia sa späť do reťazca s escapovaním podľa jeho druhu.
1. Dajte kurzor do reťazca a zvoľte v palete príkazov Upraviť reťazec ako JSON, Upraviť reťazec ako SQL alebo Upraviť reťazec ako HTML. Nová karta ukáže text, ktorý reťazec predstavuje, bez úvodzoviek a escape znakov.
2. Text upravte. Zvoľte v palete príkazov Zapísať fragment späť do reťazca: text sa escapuje pre reťazec a nahradí jeho obsah. Karta zostane otvorená, takže môžete zapísať znova.
- Druhy: reťazce PHP v jednoduchých a dvojitých úvodzovkách, heredoc a nowdoc; reťazce JavaScript v jednoduchých a dvojitých úvodzovkách a šablóny v spätných apostrofoch. V reťazci v dvojitých úvodzovkách a v heredoc dostane každý znak dolára spätnú lomku, takže sa omylom nevytvorí premenná.
- S hlásením sa odmietne: reťazec s premennými alebo výrazmi (`$name`, `{$x}`), šablóna JavaScript s `${...}`, escape, ktorý nie je text (bajt nad 127, osmičkový zápis) a pri zápise riadok, ktorý by ukončil heredoc alebo nowdoc.
- Karta sleduje reťazec pri úpravách súboru inde. Ak sa súbor vnútri reťazca zmenil po otvorení karty, nič sa neprepíše bez opýtania: dialóg ponúkne Prepísať alebo Zrušiť.
- Keď sa súbor zatvorí, karta fragmentu zostane otvorená ako odpojený text. Názov to hovorí a Zapísať fragment späť do reťazca nič nezapíše.

## [tools.emmet] Skratky Emmet
commands: nks.tools.emmetPreview, nks.tools.emmetWrap
1. V súbore HTML alebo CSS napíšte skratku a stlačte Tab. Z `ul>li*3` vznikne zoznam s tromi položkami a kurzorom v prvej z nich; každý ďalší Tab skočí na ďalšiu položku.
2. Tab odsadzuje ako predtým, keď pred kurzorom nie je žiadna skratka, keď je niečo označené, keď je kurzor vo vnútri otvorenej značky alebo keď skratka nie je platná.
3. Nástroje, Kód a jazyk, Náhľad skratky Emmet ukáže, čím by skratka pred kurzorom bola (`|` označuje miesta, kam Tab skáče), a po potvrdení ju rozbalí.
4. Nástroje, Kód a jazyk, Obaliť skratkou Emmet (len HTML) sa opýta na skratku a obalí ňou každý výber. Text príde do najvnútornejšieho posledného prvku; holá `*` na tom prvku (`ul>li*`) urobí jeden prvok na riadok.
5. Každé rozbalenie ide do všetkých kurzorov naraz a je jeden krok Späť.
- HTML: `name#id.class[attr=value]{text}*3`; `>` potomok, `+` súrodenec, `^` o úroveň vyššie, `( )` skupina; v názvoch, triedach a texte je `$` číslo opakovania (`$$` doplní nuly, `$@-` počíta nadol, `$@3` začína od 3). Samotné slovo sa rozbalí, len keď je to názov značky HTML alebo krátky názov z pluginu (`bq`, `btn`, `a:link`, `input:checkbox`, `!` pre kostru stránky). Vo vnútri prvku sa chýbajúci názov doplní na `li`, `tr`, `td`, `option`, `span` alebo `div`, podľa rodiča.
- CSS: `m10-20` je `margin: 10px 20px;`, `w100p` je `width: 100%;`, `c#f00`, `pos:a`, `dn`, koncový `!` pridá `!important`, `+` spojí viac deklarácií. Celé číslo dostane `px`, zlomok `em`; písmená `p`, `e`, `x`, `r` za číslom znamenajú `%`, `em`, `ex`, `rem`. Funguje len vo vnútri bloku `{ }`.
- Krátke názvy sú vlastná tabuľka pluginu so bežnými vlastnosťami a značkami, nie úplná sada Emmet.
- Rozbalenie je snippet: Tab prechádza jeho prázdne miesta postupne, najprv prázdne prvky, potom prázdne hodnoty atribútov, napríklad `href` pri `a` (v kostre stránky `!` titulok po tele). Pri viacerých kurzoroch má každé rozbalenie svoje miesta a kurzory sa posúvajú spoločne. Po poslednom mieste kurzor skočí na koniec rozbaleného textu. Kým Tab prechádza miesta, nikdy nerozbaľuje: názov značky napísaný do miesta zostane taký, aký je. Shift+Tab ide späť, Esc chodenie ukončí.
- Nastavenie Emmet klávesom Tab vypne rozbaľovanie Tabom pre všetky jazyky alebo len pre jeden; oba príkazy fungujú ďalej.
- Proces Emmet sa spustí prvým Tabom v súbore HTML alebo CSS.

## [tools.git] Git: stav, porovnanie a príprava úseku
commands: nks.git.status, nks.git.diffIndex, nks.git.diffHead, nks.git.stageHunk, nks.git.unstageHunk, nks.git.conflictOurs, nks.git.conflictTheirs, nks.git.conflictBoth, nks.git.markResolved, nks.git.conflictDelete, nks.git.nextChange, nks.git.previousChange, nks.git.showChange, nks.git.revertHunk
1. Otvorte súbor z repozitára Git a v ponuke Nástroje zvoľte Git: stav súborov. Panel ukáže, čo `git status` hlási pre celý repozitár: čo je v indexe a čo je zmenené v strome. Panel aj stavový riadok sa po zmene zvonka obnovia samy krátko po poslednej zmene. Sleduje sa každý repozitár, ktorý má otvorený súbor, aj keď sú otvorené súbory z viacerých repozitárov; sledovanie repozitára skončí, keď sa zavrie jeho posledný otvorený súbor. Stavový riadok ukazuje repozitár posledného príkazu Git alebo poslednej zmeny zvonka; panel zostáva pri repozitári posledného stavu súborov.
2. Git: porovnať s indexom a Git: porovnať s HEAD otvoria kartu porovnania otvoreného textu s verziou v indexe alebo v HEAD. Úseky sú rovnaké ako v `git diff`.
3. Git: pripraviť úsek pod kurzorom pridá do indexu iba zmenu, v ktorej stojí kurzor. Ostatné zmeny súboru ostanú len v strome. Súbor na disku sa nemení.
4. Ak sa index medzitým zmenil iným programom, nič sa nezapíše. Plugin index načíta znova a oznámi konflikt; skontrolujte zmeny a príkaz zopakujte.
- Plugin zapisuje do repozitára iba keď pripravíte alebo vrátite úsek, alebo vyriešite konflikt. Stav a porovnanie iba čítajú a nemenia ani súbor index.
- Pripravuje sa text otvorený v editore, aj keď nie je uložený. Súbor s nevyriešeným konfliktom zlučovania sa nepripravuje.
5. Git: vrátiť úsek pod kurzorom z indexu vezme späť do HEAD iba pripravenú zmenu, v ktorej kurzor stojí (alebo na ňu v súbore ukazuje). Ostatné pripravené zmeny zostanú.
6. Pri konflikte zlučovania umiestnite kurzor do bloku medzi `<<<<<<<` a `>>>>>>>` a zvoľte Git: konflikt, vziať naše zmeny / ich zmeny / obe strany. Blok sa nahradí zvolenou stranou. Keď nezostane žiadny blok a súbor je uložený, zvoľte Git: označiť súbor ako vyriešený; súbor sa pridá do indexu.
7. Panel stavu otvorí súbor dvojklikom alebo Enterom. V stavovom riadku je vetva a počty: `+` v indexe, `~` zmenené, `?` nesledované, `!` konflikty; aktualizuje sa po každom príkaze Git.
8. V súbore z repozitára Git značí ľavý okraj riadky, ktoré sa líšia od indexu: pásik pri pridaných riadkoch, pásik s medzerou pri zmenených riadkoch, trojuholník tam, kde riadky ubudli (vo svetlej a tmavej téme zeleno, modro a červeno, vo vysokom kontraste jednou farbou). Zmena, ktorá už je v indexe, má značku len s obrysom. Rovnaké zmeny sú označené pri ľavom okraji minimapy vedľa riadkov, ktorým patria, a pri posuvníku. Nastavenie Značky zmien Gitu porovnávať s volí index (predvolený) alebo posledný commit (HEAD). Nastavenie Značky zmien Gitu v ľavom okraji značky vypne. Súbor nad limitom veľkosti a súbor so skrytými hodnotami (.env) značky nemá.
9. Karty Git: porovnať s indexom a Git: porovnať s HEAD majú tlačidlá Pripraviť úsek a Vrátiť úsek z indexu pre rozdiel, na ktorom karta stojí (z klávesnice rovnako fungujú príkazy Porovnanie: prvá a druhá akcia zásuvného modulu v ponuke Nástroje). Po tlačidle sa porovnanie otvorí znova na mieste karty.
10. Konflikt, v ktorom jedna strana súbor zmazala (panel píše „konflikt: zmazané nami“ alebo „zmazané nimi“) alebo ho obe pridali a nedá sa zlúčiť, nemá žiadne značky. Git: konflikt, vziať naše zmeny / ich zmeny / obe strany to vtedy povie. Súbor ponecháte príkazom Git: označiť súbor ako vyriešený, zmažete ho príkazom Git: konflikt, zmazať súbor. Súbor zmazaný oboma stranami („konflikt: zmazané oboma“, napríklad po premenovaní, ktoré každá strana urobila inak) nemá súbor, ktorý by sa otvoril: dvojklik alebo Enter naň v paneli stavu sa opýta, či ho odobrať z indexu, a Áno vyrieši konflikt príkazom `git rm`. Zmazaný súbor, ktorý nie je konflikt, sa len označí za chýbajúci.
11. Bloky konfliktu sa nájdu aj v súboroch uložených ako UTF-16 a UTF-32.
12. S `core.autocrlf` (alebo atribútom `eol`) sa úsek súboru s koncami riadkov CRLF uloží s LF, ako ho ukladá `git add`.
13. Kliknutie na značku otvorí zmenu hneď pod ňou: staré riadky červeno, nové zeleno, zmenené slová vnútri riadka sú označené. Tlačidlá sú Vrátiť späť (staré riadky sa vrátia na miesto nových, jeden krok späť), Pripraviť alebo Vrátiť z indexu (to, čo predtým robilo kliknutie na značku), Predchádzajúca a Ďalšia (prechádzajú zmeny súboru dokola) a Zavrieť. Náhľad zavrie Esc aj úprava textu. Kurzor sa nehýbe.
14. Git: ďalšia zmena (Alt+F3) a Git: predchádzajúca zmena (Alt+Shift+F3) presunú kurzor na ďalšiu alebo predchádzajúcu zmenu súboru a otvoria jej náhľad. Git: ukázať zmenu pod kurzorom (Ctrl+K, Ctrl+C) otvorí náhľad zmeny, v ktorej kurzor stojí, a dá do neho klávesnicový fokus, takže tlačidlá sa dosiahnu klávesom Tab. Git: vrátiť zmenu pod kurzorom urobí to isté ako tlačidlo Vrátiť späť, bez náhľadu.
15. Stavový riadok ukazuje, kto naposledy zmenil riadok pod kurzorom: autora, dátum a predmet commitu; bublina má commit a celý predmet. Riadok, ktorý nie je v žiadnom commite, to povie. Git sa pýta, až keď kurzor chvíľu stojí na riadku. Nastavenie Ukázať, kto zmenil riadok pod kurzorom to vypne.
- Vrátiť späť sa nenúka pri zmene, ktorá je v indexe, pri dokumente len na čítanie a pri zmene s viac riadkami, než náhľad pojme; náhľad to povie.
- Značky, náhľad a riadok s autorom sú len pre textové karty. Veľký súbor v stránkovanom režime ich nemá.
- Commit, stiahnutie zmien, aktualizácia, odoslanie, vetvy, odložené zmeny a história sú v téme Git: commit, aktualizácia, odoslanie, vetvy a história.
- Proces Git sa spustí prvým príkazom, alebo keď sa otvorí súbor a značky v ľavom okraji sú zapnuté. Program `git` musí byť v PATH.

## [tools.gitCommit] Git: commit, aktualizácia, odoslanie, vetvy a história
commands: nks.git.commit, nks.git.changes, nks.git.fetch, nks.git.pull, nks.git.push, nks.git.switchBranch, nks.git.createBranch, nks.git.deleteBranch, nks.git.stashSave, nks.git.stashApply, nks.git.stashDrop, nks.git.logFile, nks.git.logRepo
1. Zvoľte Nástroje, Git, Git: commit (alebo tlačidlo Commit na paneli nástrojov). Panel commitu sa otvorí ako nástrojové okno dolu (ako každý panel ho možno ukotviť k okraju) a ukazuje jeden repozitár. Zoznam vľavo obsahuje všetky zmenené súbory s poľom: zaškrtnutý súbor je v indexe Gitu a pôjde do commitu, pole s pomlčkou znamená, že v indexe je len časť súboru. Zaškrtnutím alebo odškrtnutím poľa pridáte celý súbor do indexu alebo ho z indexu vrátite; pole hore to urobí pre všetky súbory. Súbor v konflikte pole nemá: najprv ho vyriešte. Nové súbory sú osobitne, pod Nesledované súbory.
2. Vyberte súbor a vpravo uvidíte jeho zmeny: hore časť, ktorá je v indexe (HEAD proti indexu), dole časť, ktorá v indexe nie je (index proti súboru). Tlačidlo každého porovnania pridá do indexu (alebo z neho vráti) zmenu, na ktorej porovnanie stojí, takže commit môže obsahovať len časť súboru. Každá zmena porovnania má nad ním aj vlastné pole: zaškrtnutím zmenu pridáte do indexu samu, odškrtnutím ju vrátite. Tlačidlo Všetky zmeny Gitu otvorí obe časti všetkých súborov na jednej karte iba na čítanie. Súbor zbalíte kliknutím na jeho názov alebo medzerníkom. Alt+↑ a Alt+↓ prechádzajú medzi zmenami. Enter otvorí pracovný súbor. Po úprave použite Obnoviť.
3. Napíšte správu do poľa a zvoľte Commit, alebo v poli stlačte Ctrl+Enter. Commit a odoslať najprv urobí commit a potom sa opýta na odoslanie. Upraviť posledný commit (amend) nahradí posledný commit obsahom indexu a správou (prázdne pole sa vyplní starou správou). Zoznam skorších správ pole vyplní znova. Zaškrtnuté polia Uložiť všetky súbory a Formátovať otvorené súbory z commitu prebehnú pred commitom; súbor, ktorý zmenili, sa do indexu pridá znova, a keď niektoré zlyhá, nič sa necommituje.
4. Git: stiahnuť zmeny, Git: aktualizovať a Git: odoslať komunikujú so vzdialeným repozitárom, a to len keď ich zvolíte. V stavovom riadku sa ukáže úloha s ukazovateľom priebehu a tlačidlom Zrušiť, ktoré git zastaví. Git: aktualizovať sa opýta, ako nové commity zapracovať (zlúčiť, alebo preskladať); nastavenie Git: aktualizácia vetvy spája zmeny pomocou to určí raz navždy. Aktualizácia, ktorá sa zastaví na konfliktoch, ich ukáže v paneli stavu. Git: odoslať ukáže commity, ktoré odídu, a pred odoslaním sa opýta; vetva bez sledovanej vzdialenej vetvy sa pošle s `--set-upstream`.
5. Vetva v stavovom riadku otvorí zoznam vetiev. Git: prepnúť vetvu, Git: nová vetva a Git: zmazať vetvu pracujú s vetvami; prepnutie so zmenami v pracovnom strome sa najprv opýta a nezlúčená vetva sa zmaže až po druhej otázke. Vetva vzdialeného repozitára sa stane miestnou vetvou, ktorá ju sleduje.
6. Git: odložiť zmeny odloží zmeny (aj nesledované súbory), Git: použiť odložené zmeny ich vráti a ponechá v zozname, Git: zahodiť odložené zmeny jedny zmaže po otázke.
7. Git: história súboru a Git: história repozitára vypíšu commity do panela vľavo. Otvorením commitu sa jeho zmena ukáže v porovnaní; pri histórii repozitára najprv vyberiete súbor z commitu.
- Heslá sa v editore nikdy nezadávajú ani neukladajú. Git sa pýta svojho pomocníka pre prihlasovacie údaje (`git config credential.helper`); keď sa ani tak neprihlási, správa to povie. Adresy v správach sa ukazujú bez používateľského mena a hesla.
- Git beží bez terminálu: otázka, ktorá by ho potrebovala (heslo, kľúč servera), skončí správou a nič sa nezmení.
- Odoslanie, ktoré vzdialený repozitár odmietne, lebo má commity, ktoré nemáte, to povie; najprv vetvu aktualizujte. Odosiela sa len aktuálna vetva; otázka menuje ďalšie vetvy s neodoslanými commitmi.
- Panel porovnáva súbory do veľkosti jednej odpovede pluginu; väčší súbor, binárny súbor a súbor v konflikte sa len pomenujú. Pridanie časti súboru do indexu vyžaduje súbor, ktorý nie je v konflikte.
- Commit vyžaduje user.name a user.email v nastaveniach Gitu; keď chýbajú, správa to povie.
- Taký príkaz beží vždy len jeden; stavový riadok povie, že iný ešte beží.

## [tools.lsp] Jazykový server: definícia, odkazy, premenovanie, dopĺňanie a diagnostika
commands: nks.lsp.start, nks.lsp.goToDefinition, nks.lsp.findReferences, nks.lsp.rename, nks.lsp.restart, nks.lsp.stop, nks.lsp.format, nks.lsp.codeActions, nks.lsp.signatureHelp, nks.lsp.documentSymbols, nks.lsp.workspaceSymbols, nks.lsp.inlayHints, nks.lsp.semanticTokens
1. Otvorte textový dokument a zvoľte Nástroje, Kód a jazyk, Jazykový server, Jazykový server: spustiť pre tento dokument. Spustí sa server pre jazyk dokumentu a dostane jeho text. Odvtedy mu ide každá úprava a to, čo server označí za chybu, sa podčiarkne.
2. Jazykový server: prejsť na definíciu skočí na definíciu slova pod kurzorom, aj do iného súboru. Jazykový server: nájsť odkazy vypíše všetky miesta v paneli vľavo; Enter alebo dvojklik na položku ju otvorí.
3. Jazykový server: premenovať symbol sa opýta na nový názov slova pod kurzorom. Zmeny servera vo všetkých súboroch, vrátane vytvorenia, premenovania a zmazania súborov, ktoré žiada, sa ukážu spoločne v náhľade zmien; čo prijmete, sa použije ako jeden krok. Nový súbor sa ukáže prvými riadkami ako pridaný text. Karta otvoreného súboru sa pri premenovaní presunie s ním; karta zmazaného súboru sa zavrie, a ak má neuložené zmeny, editor sa opýta, či ju zavrieť, alebo nechať otvorenú. Súbor otvorený v inej karte sa zmení cez túto kartu, ako ďalší krok jej histórie Späť, keď karta nemá neuložené zmeny; s neuloženými zmenami sa premenovanie odmietne celé s upozornením a nič sa nezmení.
4. Ctrl+J (Úpravy, Vkladanie, Doplniť slovo alebo klip) ponúkne aj to, čo bežiaci server ponúka pri kurzore. Výber takej položky vykoná v tom istom kroku Späť aj ďalšie zmeny, ktoré server žiada, napríklad pridanie importu. Odpoveď, ktorá príde po zmene textu, sa nezobrazí.
5. Keď server skončí sám, upozornenie to oznámi a podčiarknutia, ktoré nakreslil, zmiznú. Editor ho potom spustí znova sám, po čakaní, ktoré je s každým pokusom dlhšie, a odovzdá mu všetky otvorené dokumenty tak, ako sú teraz. Po niekoľkých pokusoch za sebou to vzdá a upozornenie to oznámi; server, ktorý pred koncom nejaký čas bežal, dostane pokusy späť. Jazykový server: reštartovať (alebo iný príkaz tejto skupiny) ho spustí hneď, aj keď to editor vzdal. Jazykový server: zastaviť ho vypne a zruší čakajúce spustenie. Reštart aj zastavenie platia pre server projektu, do ktorého patrí aktuálny dokument; servery iných projektov bežia ďalej.

6. Jazykový server: formátovať dokument pošle serveru celý dokument a zmeny, ktoré vráti, ukáže v kontrole zmien; čo prijmete, použije sa jedným krokom Späť. Server, ktorý formátovanie neohlásil, to povie a nič sa nezmení.
7. Jazykový server: akcie a rýchle opravy sa opýta servera, čo ponúka na mieste kurzora alebo výberu, spolu s chybami, ktoré tam server ohlásil. Vyberiete jednu akciu a jej zmeny sa ukážu v kontrole zmien. Akcie, ktoré len spustia príkaz servera, sa neponúkajú, pretože editor príkazy servera nespúšťa.
8. Jazykový server: nápoveda k parametrom ukáže pri kurzore malé okno s podpisom volania, v ktorom kurzor stojí; parameter, na ktorom kurzor je, je tučne, a keď kurzor prejde k ďalšiemu argumentu, tučný text ide s ním. Okno zatvorí Esc, odchod kurzora z volania a prechod do iného okna. Server, ktorý nápovedu k parametrom neohlásil, to povie.
9. Jazykový server: osnova dokumentu načíta od servera symboly dokumentu. Osnova v paneli vľavo ich potom vypíše a Prejsť na čokoľvek (@) na ne skočí; symboly servera majú prednosť pred osnovou podľa pravidiel jazyka. Po úprave sa osnova označí ako zastaraná, kým príkaz nespustíte znova.
10. Jazykový server: nájsť symbol v projekte sa opýta na názov, nechá server prehľadať projekt a miesta vypíše v paneli vľavo; Enter alebo dvojklik na položku ju otvorí. Jediné miesto v dokumente sa rovno označí.
11. Jazykový server: načítať vložené nápovedy vezme od servera nápovedy pre celý dokument (napríklad mená parametrov) a ukáže ich sivo kurzívou medzi znakmi. Nápoveda nie je súčasťou textu: nekopíruje sa, neukladá sa a nemení pozície. Posúva sa s textom a zmizne, keď upravíte miesto, pri ktorom stojí; príkaz spustite znova, aby sa načítali nové.
12. Jazykový server: načítať sémantické farby vezme od servera druh každého slova v dokumente (trieda, funkcia, parameter a podobne) a zafarbí slová farbami zvýraznenia syntaxe. Mení sa len farba textu. Farby sa posúvajú s textom a zmiznú pri upravenom mieste; príkaz spustite znova, aby sa načítali nové.
- Editor žiadny server sám nespúšťa: kým nezvolíte prvý príkaz tejto skupiny, nič nebeží a server o súbore nič nevie.
- Veľké súbory zobrazené po stránkach a súbory nad limitom veľkosti sa serveru nikdy neodovzdajú.
- Editor vie spustiť server pre každý jazyk svojej tabuľky: C# (Microsoft.CodeAnalysis.LanguageServer, potom csharp-ls), JavaScript a TypeScript (typescript-language-server), HTML a CSS (vscode-html-language-server, vscode-css-language-server), SQL (sqls), Python (pyright-langserver), shell (bash-language-server), Java (jdtls), C a C++ (clangd), PHP (phpactor), Go (gopls), Rust (rust-analyzer), Kotlin (kotlin-lsp), Lua (lua-language-server), Swift (sourcekit-lsp), Ruby (ruby-lsp) a Dart (dart language-server). Žiadny nenainštaluje ani nestiahne. Príkazové riadky sú z dokumentácie serverov a žiadny zatiaľ nebol spustený proti skutočnému serveru.
- Server sa hľadá v ceste, ktorú zadáte, potom vo vendor/bin, node_modules/.bin a .venv (od priečinka súboru nahor) a v PATH. Cestu zadáte v saveActions.json profilu: "toolPaths": {"lsp:python": "C:\\tools\\pyright-langserver.cmd"} (súbor, alebo priečinok, kde je program; kľúč je `lsp:` a jazyk dokumentu). Súbor projektu ju nastaviť nemôže. Cesta, ktorá neexistuje, sa oznámi a nič sa nespustí. Server nájdený v priečinku projektu (nie vo vašej ceste ani v PATH) je program, ktorý priniesol projekt, preto editor ukáže jeho príkaz a raz sa opýta, než sa spustí; opýta sa znova, keď sa súbor zmení. Keď sa žiadny server nenájde, upozornenie pomenuje program, ktorý sa hľadal.
- Stavový riadok ukazuje LSP: beží, LSP: nenájdený alebo LSP: vypnutý pre server posledného príkazu; popis pri položke pomenuje jeho jazyk a priečinok projektu.
- Server beží pre jeden priečinok projektu. Je to najbližší priečinok nad súborom, v ktorom je súbor so značkou jazyka (C#: najprv riešenie `.sln` alebo `.slnx`, potom `.csproj`; Rust: `Cargo.toml`; PHP: `composer.json`; Dart: `pubspec.yaml`; JavaScript a TypeScript: `tsconfig.json` alebo `package.json`; C a C++: `compile_commands.json` alebo `CMakeLists.txt`), inak najbližší priečinok s `.git` alebo `.textida`, inak priečinok súboru. Značka nad repozitárom sa nepočíta. Nahor sa prehľadáva len obmedzený počet priečinkov. Dokumenty dvoch projektov majú dva procesy servera, dokumenty jedného projektu zdieľajú jeden.
- Premenovanie mení aj súbory na disku. Súbor sa číta v kódovaní, ktoré pre neho editor spozná (značka poradia bajtov, UTF-8, UTF-16 alebo UTF-32 bez značky, alebo 8-bitová znaková sada), a zapíše sa späť v rovnakom kódovaní. Súbor, ktorého bajty sa v tomto kódovaní nevrátia bez zmeny, alebo ktorý obsahuje znaky NUL, sa odmietne celý.
- Zatiaľ chýba: ručná voľba priečinka projektu.

## [tools.lspPlugin] Jazykové servery z pluginu
1. Plugin uvedie svoje servery v `languageServers` v `nkspad-plugin.json` a požiada o oprávnenie `language.server`. Každý server má `id`, `languages` (id jazykových režimov, aspoň jedno), voliteľné `globs` (napríklad `*.foo` alebo `src/**/*.fx`), `command`, `args`, voliteľné `initializationOptions` (objekt, ktorý server dostane v `initialize`) a `locate`.
2. `locate` je `path` (predvolené): `command` je holé meno programu hľadané v PATH. Pri `plugin` je `command` cesta vnútri priečinka pluginu.
3. Pri inštalácii pluginu editor oprávnenie ukáže a čaká na vašu odpoveď. Bez neho sa server nikdy nespustí.
4. Server používajú príkazy skupiny Jazykový server pre každý dokument, ktorého jazyk je uvedený alebo ktorého meno súboru zodpovedá maske. Server z pluginu má prednosť pred serverom dodaným s editorom.
- Pre jeden jazyk, priečinok projektu a nastavenie servera (program, argumenty, prostredie a `initializationOptions`) beží jeden proces servera, spoločný všetkým otvoreným dokumentom projektu. Dokument, ktorý zodpovedá len maskou, obsluhuje server ako prvý jazyk zo zoznamu.
- Keď program chýba alebo sa nespustí, jedno oznámenie ho pomenuje a úpravy pokračujú. Keď skončí sám, editor ho spustí znova, ako popisuje téma Jazykový server; keď to vzdal, spustite ľubovoľný príkaz skupiny.
- Server bez otvoreného dokumentu svojho projektu sa po čase zastaví a ďalší príkaz ho spustí znova. Servery iných projektov bežia ďalej.
- Keď sa server opýta na nastavenie (`workspace/configuration`), dostane tú časť `initializationOptions`, ktorú pomenúva požadovaná sekcia: `a.b` je objekt `b` vnútri `a`, dopyt bez sekcie dostane celý objekt. Na všetko ostatné sa odpovie `null`.
- Manifest s chybným záznamom sa odmietne celý, aj s dôvodom.

## [edit.complete] Dopĺňanie slov a klipov
commands: nks.edit.complete
1. Stlačte Ctrl+J (Úpravy, Vkladanie, Doplniť slovo alebo klip). Zoznam ponúkne slová, ktoré pokračujú slovo pred kurzorom, a potom klipy, ktoré sa hodia pre jazyk dokumentu.
2. Vyberte položku. Slovo nahradí slovo pred každým kurzorom; klip sa vloží ako v téme Klipy a nahradí toto slovo. Je to jeden krok Späť.
- Slová sa berú zo všetkých otvorených textových kariet. Slovo, ktoré práve píšete, sa neponúka, a slovo sa ponúka, len keď je dlhšie než napísaný začiatok. Najprv idú slová z upravovaného dokumentu, z nich tie najbližšie ku kurzoru (v obmedzenom počte znakov na každú stranu), potom tie častejšie.
- Klipy sú z knižnice z témy Klipy. Klip bez jazyka sa hodí do každého dokumentu; klip s jazykom len do dokumentov toho jazyka.
- Hodnoty tajného súboru (`.env`) sa neponúkajú, kým sú skryté. Ponúkajú sa len v tom istom súbore a len keď sú zobrazené.
- Zoznam drží obmedzený počet slov; zúžite ho písaním do poľa. Položky bežiaceho jazykového servera pribudnú, pozri tému Jazykový server.

## [edit.sql] SQL: dialekt a formátovanie
commands: nks.edit.formatSql, nks.edit.previewFormatSql, nks.tools.sqlDialect
1. Formát, Formátovať kód a dáta, Formátovať SQL usporiada výbery, alebo celý súbor, keď nie je nič vybrané: klauzula na samostatnom riadku, každá položka výberu na riadku, poddotazy odsadené, kľúčové slová jedným typom písma. Je to jeden krok späť a nič mimo výberu sa nezmení.
2. Formát, Formátovať kód a dáta, Náhľad formátovania SQL ukáže rovnaký výsledok najprv v náhľade zmien.
3. Dialekt určuje farby a to, ktoré slová sú kľúčové. Platí prvý nastavený z týchto: Nástroje, Kód a jazyk, Dialekt SQL (len tento súbor); `sql_dialect = mysql` v súbore `.editorconfig` (každý súbor SQL v tom priečinku a pod ním); nastavenie Predvolený dialekt SQL. Bez nich je dialekt Generic a nič sa nehlási ako chyba.
- Dialekty: generic, mysql, postgres, sqlite, tsql. Editor sa k žiadnej databáze nepripája.
- Reťazce, ohraničené názvy a komentáre sa prepíšu bez zmeny. Ďalšie formátovanie výsledku nič nezmení.
- Výber väčší ako limit pluginu sa odmietne so správou.
- Odsadenie (4 medzery) a veľkosť kľúčových slov (veľké) sú zatiaľ pevné; nastavenie to ešte nie je.

## [edit.html] HTML: entity a HTML Tidy
commands: nks.edit.htmlEncode, nks.edit.htmlEncodeAll, nks.edit.htmlDecode, nks.edit.htmlTidy, nks.edit.htmlCloseTag, nks.edit.htmlMatchTag, nks.edit.htmlSelectElement, nks.edit.htmlRemoveTag, nks.edit.htmlWrapTag, nks.edit.htmlStripTags, nks.edit.htmlInsertImage, nks.edit.htmlInsertLink
1. Úpravy, Prevody a recepty, Previesť na entity HTML nahradí v označených častiach (v celom súbore, keď nie je nič vybrané) znaky & < > " ' entitami. Previesť z entít HTML prečíta pomenované, desiatkové aj šestnástkové entity späť. Zakódovaný text prevedený späť dá pôvodný text. Každé je jeden krok späť.
2. Formát, Formátovať kód a dáta, Formátovať pomocou HTML Tidy pošle HTML programu HTML Tidy a výsledok ukáže v náhľade zmien. Správy Tidy idú do okna výstupu.
3. Tidy je samostatný program. Editor ho hľadá na ceste z nastavenia Program HTML Tidy, v priečinku `tidy` vedľa pluginu formátovačov, v priečinku `tools/tidy` aplikácie a v priečinkoch z PATH. Keď ho nenájde, správa vypíše všetky miesta.
- Tidy nie je súčasťou tohto zostavenia: nainštalujte ho a nastavte cestu, alebo ho dajte na niektoré z tých miest.
- Čísla riadkov v správach sa počítajú od začiatku textu, ktorý sa Tidy poslal.
- Previesť na entity HTML vrátane znakov mimo ASCII zapíše aj každý znak mimo ASCII ako číselnú entitu (`&#233;`); prevod späť dá text znova.
4. Nástroje na tagy (súbory HTML, XML a PHP; ponuka HTML sa ukáže len pri nich): HTML, Zatvoriť otvorený tag zapíše koncový tag najbližšieho tagu, ktorý je pri kurzore ešte otvorený. Prejsť na párový tag presunie kurzor na pár tagu pri kurzore. Vybrať element vyberie element okolo výberu; opakovaním sa vyberie ďalší nadradený. Odstrániť tag zmaže začiatočný a koncový tag elementu pri kurzore a obsah nechá. Obaliť tagom sa spýta na názov a obalí ním každý výber. Odstrániť všetky tagy zmaže z označených častí všetky tagy a komentáre (z celého súboru, keď nie je nič vybrané).
- Tagy sa párujú podľa vnorenia. Komentáre a obsah `script` a `style` tagy neobsahujú. Nepovinné koncové tagy HTML (`li`, `p`) sa nedomýšľajú, taký tag sa teda počíta ako otvorený.
5. HTML, Vložiť obrázok sa spýta na súbor s obrázkom a na miesto každého výberu zapíše `<img src="…" width="…" height="…" alt="">`. Adresa je voči dokumentu (súbor na inom disku alebo neuložený dokument dostane adresu `file:///`). Šírka a výška sa čítajú z hlavičky súborov PNG, GIF, JPEG, BMP a WebP; pri inom súbore, napríklad SVG, tag rozmer nemá. Vybraný text na jednom riadku sa stane alternatívnym textom; keď nie je nič vybrané, kurzor stojí v prázdnom alt.
6. Vložiť odkaz sa spýta na adresu a okolo každého výberu zapíše `<a href="…">`. Keď nie je nič vybrané, odkaz ukáže adresu, alebo pri súbore s obrázkom obrázok so šírkou a výškou. Adresa, ktorá je cestou k existujúcemu súboru, sa zapíše voči dokumentu.

## [help.language] Pomocník k jazyku
commands: nks.help.languageHelp
1. Dajte kurzor na slovo, napríklad názov funkcie, a stlačte Alt+F1.
2. Editor slovo vyhľadá v zdrojoch pomocníka nastavených pre jazyk súboru. Súbor pluginu sa otvorí v editore. Webová adresa sa najprv ukáže a v prehliadači sa otvorí až po potvrdení.
3. Keď je pre jazyk viac zdrojov, vyberiete jeden.
- Zdroje sú dáta. Plugin bez programu ich vypíše v `languageHelp` v `nkspad-plugin.json`, každý s `id`, `title`, `language` (id jazyka, napríklad `php`), `kind` (`url` alebo `file`) a `target`. Vo webovej adrese `${word}` znamená slovo a `${language}` id jazyka. Cieľ súboru je cesta vnútri priečinka pluginu.
- Prijímajú sa len adresy `http` a `https`; plugin s inou adresou sa pri načítaní odmietne.
- Žiadne zdroje zatiaľ nie sú pribalené. Keď pre jazyk žiadny nie je, stavový riadok to povie.

## [table.view] Tabuľka pre CSV a TSV
commands: nks.view.table, nks.table.dialect
Súbor CSV alebo TSV možno zobraziť ako tabuľku: jeden riadok súboru je jeden riadok tabuľky, jedno pole je jedna bunka. Je to ten istý dokument ako v textovom zobrazení, s rovnakou históriou Späť; nič sa neprevádza a úprava bunky zmení len bajty tej bunky.
1. Ctrl+K a potom Ctrl+T (Zobraziť → Režim zobrazenia → Prepnúť tabuľku a text) prepína medzi tabuľkou a textom. Tlačidlo Hex na lište zobrazí bajty súboru. Súbor .tsv alebo .tab sa delí podľa tabulátorov, ostatné súbory podľa čiarok.
2. Zobraziť, Tabuľka, Oddeľovač a záhlavie tabuľky vyberie čiarku, bodkočiarku, tabulátor alebo zvislú čiaru ako oddeľovač, či úvodzovky ohraničujú hodnoty a či je prvý riadok záhlavie. Kým nevyberiete, oddeľovač sa rozpozná z prvých riadkov súboru (keď sú nejasné, rozhodne prípona). Bunka v úvodzovkách so zalomením riadka patrí k svojmu riadku a riadok utrhnutý koncom preskúmanej časti dlhého súboru sa vynechá.
- Veľký súbor sa otvorí hneď: riadky sa počítajú na pozadí a rozsah posuvníka rastie, ako sa súbor číta. Kým sa nedôjde na koniec, stavový riadok ukazuje počet riadkov s plusom, napríklad 12+.
- Šípky, Tab, PageUp a PageDown, Home a End (v rámci riadku), Ctrl+Home a Ctrl+End presúvajú aktuálnu bunku; Shift rozširuje výber. Kliknutie na záhlavie stĺpca vyberie stĺpec, kliknutie na číslo riadku vyberie riadok.
- Bunka v úvodzovkách môže obsahovať zalomenie riadku; tabuľka ukáže jej prvý riadok a značku ↵.
- Kopírovať dá vybrané bunky do schránky ako text oddelený tabulátormi; Vložiť zapíše text oddelený tabulátormi od aktuálnej bunky.

## [table.edit] Tabuľka: úpravy a filter
commands: nks.table.insertRow, nks.table.deleteRow, nks.table.insertColumn, nks.table.deleteColumn, nks.table.filter, nks.table.clearFilter
1. Enter alebo F2 (alebo jednoducho písanie) upraví aktuálnu bunku. Enter uloží a posunie sa nadol, Shift+Enter vloží zalomenie riadku, Esc zruší. Bunka, ktorá bola v úvodzovkách, v nich zostane; iná hodnota sa uvedie do úvodzoviek len vtedy, keď obsahuje oddeľovač, úvodzovku alebo zalomenie riadku.
2. Zobraziť, Tabuľka, Vložiť riadok pridá prázdny riadok za aktuálny. Vložiť stĺpec sa spýta na názov stĺpca a pridá ho za aktuálny. Zmazať riadok a Zmazať stĺpec odstránia vybrané riadky alebo stĺpce. Každá akcia je jeden krok Späť.
3. Zobraziť, Tabuľka, Filtrovať riadky ukáže len riadky, ktorých aktuálny stĺpec obsahuje zadaný text (na veľkosti písmen nezáleží). Zrušiť filter ukáže všetky riadky. Filter súbor nikdy nemení a čísla riadkov zostávajú číslami riadkov v súbore.
- Delete vymaže vybrané bunky. Krátky riadok dostane chýbajúce oddeľovače, keď sa vyplní bunka za jeho koncom.
- Keď je znak úvodzoviek vypnutý v Oddeľovač a záhlavie tabuľky, hodnota s oddeľovačom alebo zalomením riadku sa odmietne.
- Kým je zapnutý filter, nemožno pridať riadok.

## [json.pretty] Formátovaný JSON
commands: nks.view.jsonPretty, nks.json.goToKey, nks.json.expandValue, nks.json.copySource
Súbor JSON, aj stovky MiB až GiB veľký a celý na jednom riadku, možno zobraziť formátovane: každý kľúč, hodnota a zátvorka na vlastnom riadku, odsadené podľa hĺbky. Je to len zobrazenie toho istého dokumentu, súbor sa neprepisuje a uloženie bez zmien nezmení jediný bajt.
1. Ctrl+K a potom Ctrl+J (ponuka Zobraziť, Režim zobrazenia, Prepnúť formátovaný JSON a text) prepína medzi formátovaným pohľadom a textom. Kurzor zostane na tom istom mieste súboru.
2. Kliknutie na trojuholník pri čísle riadku alebo Ctrl+Shift+[ zbalí objekt či pole, Ctrl+Shift+] ho znova rozbalí.
3. Zobraziť, Režim zobrazenia, Prejsť na kľúč JSON sa spýta na názov kľúča a presunie kurzor na jeho ďalší výskyt; stavový riadok ukazuje cestu ku kľúču pri kurzore, napríklad $.items[3].name.
- Súbor sa prechádza na pozadí, prvá obrazovka je hneď. Kým sa nedôjde na koniec, stavový riadok ukazuje, koľko percent je prejdených, a zbaliť možno len blok, ktorého koniec je už načítaný („Koniec tohto bloku ešte nebol načítaný“).
- Písať možno len do kľúčov a hodnôt; zmenia sa len ich bajty. Na odsadenie, zátvorky a čiarky sa písať nedá („Sem nemožno písať“), štruktúru meňte v textovom pohľade.
- Od miesta, kde JSON prestáva byť platný, sa ukazuje pôvodný text a v rohu hlásenie „Neplatný JSON od bajtu…“ s miestom chyby.
- Súbory .jsonc a známe súbory s komentármi (tsconfig.json, nastavenia VS Code v priečinku .vscode, appsettings.json a ďalšie) sa čítajú ako JSONC: každý komentár má vlastný riadok (aj komentár medzi kľúčom a hodnotou, kľúč potom stojí na riadku nad ním) a čiarka pred uzatváracou zátvorkou nevadí. V obyčajnom súbore JSON je komentár chyba.
- Kľúč alebo hodnota dlhšia ako 4 KiB sa ukáže skrátená s tromi bodkami. Kliknutie na tri bodky, kláves End alebo Ctrl+K a potom Ctrl+Y (Rozbaliť alebo zbaliť dlhú hodnotu JSON) zalomí riadok podľa šírky okna, takže sa dá prečítať aj upraviť celý; dlhý kľúč je prvý a v jeho poslednom riadku začína hodnota. Zalomený je vždy len jeden riadok.
- Text sa označuje myšou alebo klávesom Shift so šípkami. Ctrl+C skopíruje označené riadky tak, ako ich pohľad ukazuje, dlhé hodnoty celé. Kopírovať ako pôvodný JSON skopíruje zodpovedajúci kus súboru bez zmeny. Ctrl+A vyberie celý súbor do 16 MiB; viac sa z pohľadu naraz nekopíruje. Vystrihnúť a vložiť sa dá len vnútri jedného kľúča alebo hodnoty a vložený text nesmie obsahovať zalomenie riadka.
- Formátovaný pohľad vie len UTF-8 a jednobajtové kódovania.

## [table.copyAs] Kopírovanie buniek ako Markdown, SQL, JSON alebo HTML
commands: nks.table.copyAs
Označte bunky v tabuľkovom zobrazení a zvoľte Zobraziť, Tabuľka, Kopírovať tabuľku ako a potom podobu. Do schránky sa uložia označené stĺpce a riadky v tej podobe.
1. Otvorte súbor CSV alebo TSV v tabuľkovom zobrazení (téma Tabuľka pre CSV a TSV) a označte bunky.
2. Zvoľte Zobraziť, Tabuľka, Kopírovať tabuľku ako a potom Tabuľka Markdown, SQL INSERT, JSON alebo Tabuľka HTML. SQL INSERT sa najprv spýta na názov tabuľky.
3. Stavový riadok podobu pomenuje, napríklad Vybrané bunky sú skopírované ako Tabuľka Markdown. Vložte ich tam, kde ich potrebujete.
- Tabuľka Markdown: tabuľka s oddeľovačmi zvislíc, s hlavičkou (alebo s písmenami stĺpcov A, B, ... bez hlavičky). Zvláštne znaky, napríklad zvislica, spätná lomka, hviezdičky, podčiarkovníky a špicaté zátvorky, dostanú spätnú lomku a koniec riadka v bunke sa zmení na `<br>`.
- SQL INSERT: jeden príkaz na riadok, hodnoty ako text v jednoduchých úvodzovkách (úvodzovka sa zdvojí). Názvy stĺpcov sú z hlavičky. Program sa spýta na názov tabuľky, ponúkne názov súboru.
- Úvodzovanie určuje dialekt SQL: `sql_dialect` v `.editorconfig` priečinka, inak nastavenie Predvolený dialekt SQL (téma SQL: dialekt a formátovanie). MySQL dá názvy do spätných apostrofov a spätnú lomku v hodnote zdvojí; T-SQL dá názvy do hranatých zátvoriek a hodnoty píše ako N'...'; ostatné dialekty dajú názvy do dvojitých úvodzoviek a spätnú lomku nechajú, ako je.
- JSON: pole objektov pomenovaných podľa hlavičky, alebo pole polí, keď hlavička chýba, má prázdny názov alebo sa názov opakuje. Všetky hodnoty sú text.
- Tabuľka HTML: prvok table s entitami pre `& < > " '`; schránka drží HTML ako zdrojový text aj ako HTML na vloženie do dokumentu.
- Skrytá hodnota súboru .env sa skopíruje ako hviezdičky, nie ako jej text. Kopírovanie a vystrihnutie klávesmi Ctrl+C a Ctrl+X dá na jej miesto tiež zástupný znak a vystrihnutie, ktoré sa jej dotkne, nič nezmaže.
- Ak sa súbor počas príkazu zmení, nič sa neskopíruje a oznámenie vyzve na nové spustenie.
- Vlastná podoba je prevodník dátového pluginu s "table": true (téma Prevod textu). Objaví sa pod vstavanými podobami. Dostane označené bunky tak, ako ich zapíše Kopírovať: oddelené tabulátorom, riadok tabuľky na riadok textu, riadok hlavičky, keď je označený, a hodnota s tabulátorom, úvodzovkou alebo koncom riadka v dvojitých úvodzovkách. Výsledok ide do schránky; keď prevod zlyhá, schránka sa nezmení.
- Tabuľka je nad limitom: do schránky sa zmestí najviac N znakov jednej podoby. Nič sa neskopírovalo, schránka zostala bez zmeny. Hranica je 1 Mi znakov. Označte menej riadkov.
- Prevodník názov nebehol: dôvod. Schránka zostala bez zmeny. Zlyhala vlastná podoba, prevodník dátového pluginu. Opravte prevodník alebo použite vstavanú podobu.

## [table.region] Úprava vybraného textu ako tabuľky
commands: nks.table.editRegion
Vyberte časť textu, napríklad blok riadkov oddelených čiarkami v poznámke alebo v logu, a zvoľte Zobraziť, Tabuľka, Upraviť výber ako tabuľku.
1. Dialóg sa spýta na oddeľovač (čiarka, bodkočiarka, tabulátor alebo zvislá čiara), či úvodzovky ohraničujú hodnoty a či je prvý vybraný riadok záhlavie. Náhľad ukáže prvé riadky ako bunky.
2. Vybraný text sa stane tabuľkou. Zvyšok súboru zostane textom: úprava bunky zmení len bajty tej bunky a nič mimo výberu sa nečíta ani nemení.
- Funguje v ňom všetko z tabuľky: pohyb, úpravy, pridávanie a mazanie riadkov a stĺpcov, filter, kopírovanie a vkladanie. Stavový riadok hovorí, že tabuľkou je len vybraný text.
- Riadky pridané na koniec patria do výberu. Prepnúť tabuľku a text vráti text; ďalšie Prepnúť tabuľku a text ukáže ako tabuľku celý súbor.

## [compare.text] Porovnanie textov
commands: nks.compare.clipboard, nks.compare.file, nks.compare.texts, nks.compare.ignoreWhitespace, nks.compare.ignoreCase, nks.compare.action1, nks.compare.action2, nks.compare.action3, nks.compare.action4
Dva texty sa porovnajú po riadkoch v samostatnej karte. Rovnaké riadky stoja oproti sebe, zmenený blok je na oboch stranách podfarbený a označený v strednom pruhu a lišta hore hovorí, koľko je rozdielov.
1. Porovnať so schránkou (ponuka Nástroje, Porovnanie alebo kontextová ponuka editora) porovná kartu s textom v schránke. Ak je v editore vybraný text, porovná sa len výber.
2. Porovnať so súborom sa opýta na súbor a porovná s ním kartu. Porovnať s diskom je v ponuke Súbor a porovná kartu s jej súborom.
3. Porovnať dva texty otvorí dve prázdne strany. Tlačidlá Vložiť ľavý text a Vložiť pravý text vložia do strany obsah schránky.
- Z príkazového riadka otvorí textida --diff ľavý pravý porovnanie dvoch súborov: ľavý súbor sa otvorí v karte a môže prijímať bloky z pravého, ktorý je len na čítanie.
- Zásuvný modul môže otvoriť porovnanie ľubovoľných dvoch zdrojov (revízia dokumentu, súbor, virtuálny dokument alebo text, ktorý sám dodá) a pridať do neho tlačidlá (Git pridáva Pripraviť úsek a Vrátiť úsek z indexu). Tlačidlo pôsobí na rozdiel, na ktorom karta stojí. Z klávesnice stlačte číslicu 1 až 9, keď má porovnanie fokus (tip tlačidla hovorí, aký kláves má), alebo použite príkazy Porovnanie: prvá až štvrtá akcia zásuvného modulu v ponuke Nástroje. Tlačidlá fungujú, kým sa dokumenty a súbory porovnania od jeho vzniku nezmenili; inak porovnanie otvorte znova. Keď zásuvný modul porovnanie obnoví, nová karta prevezme miesto starej a zostane na rovnakom rozdiele. Strana väčšia, než editor zásuvným modulom dovolí, sa odmietne.
- Strana s kartou je samotný dokument: keď sa zmení, porovná sa znova po krátkej pauze. Schránka, výber a súbor na disku sú strany len na čítanie.
- Iný koniec riadku (CR, LF, CRLF) riadok nezmení. Medzery a veľkosť písmen áno, kým v ponuke Nástroje, Porovnanie nezapnete Nerozlišovať medzery alebo Nerozlišovať veľkosť písmen. Potom sú rovnaké riadky, ktoré sa líšia len medzerami a tabulátormi (kdekoľvek v riadku), alebo len veľkosťou písmen. Voľba platí pre všetky porovnania, otvorené sa hneď porovnajú znova a lišta hore ju pripomenie. Rovnaké riadky sa potom nepodfarbia, aj keď sa v medzerách líšia, a kopírovanie doľava aj doprava prenáša riadky tak, ako sú.
- Veľký súbor v stránkovanom režime sa porovnáva bez načítania: čítajú sa len riadky na obrazovke.
- Každá strana môže mať medzi spoločným začiatkom a spoločným koncom až 16 miliónov riadkov; viac je jeden zmenený blok. Až 10 000 zmenených riadkov sa nájde presne; pri väčšom počte lišta napíše, že výsledok nie je minimálny, a zmenené riadky sa zlúčia do väčších blokov. Výsledok je stále správny.

## [compare.navigate] Prechod medzi rozdielmi a ich kopírovanie
commands: nks.compare.next, nks.compare.previous, nks.compare.copyToRight, nks.compare.copyToLeft
1. F7 skočí na ďalší rozdiel a Shift+F7 na predchádzajúci (aj v ponuke Nástroje, Porovnanie). Aktuálny rozdiel má rámik.
2. V strednom pruhu má prvý riadok každého rozdielu dve šípky. Ľavá skopíruje blok pravej strany doľava, pravá skopíruje blok ľavej strany doprava. To isté pre aktuálny rozdiel robia tlačidlá nad stranami a príkazy Skopírovať rozdiel doprava a doľava.
3. Kópia je jedna úprava dokumentu, takže Späť ju vráti jedným krokom.
- Blok môže prijať len strana, ktorá je otvorený dokument. Súbor na disku, schránka a výber šípku nemajú.
- Keď sa dokument po porovnaní zmenil, nič sa neskopíruje; porovná sa znova a skopírujete to ešte raz.
- Keď kódovanie cieľa nepojme znaky bloku, nič sa neskopíruje a stavový riadok to napíše.
- Koliesko myši posúva obe strany spolu, Shift a koliesko posúva do strán.

## [view.syncScroll] Synchronizované posúvanie
commands: nks.view.syncScroll
Dve karty sa posúvajú spolu, takže rovnaký text dvoch súborov zostáva oproti sebe.
1. Zobrazte oba súbory vedľa seba: v ponuke karty zvoľte Presunúť do inej skupiny, aby mal každý súbor svoju skupinu.
2. Zvoľte Zobraziť a potom Synchronizovať posúvanie. Aktívna karta a aktívna karta ďalšej skupiny sa sledujú. Ďalším zvolením príkazu to vypnete.
- Riadky sa priraďujú porovnaním z témy Porovnanie textov: druhý súbor sa posunie na zodpovedajúci riadok, aj cez vložené alebo odobraté bloky. Kým sa porovnanie dopočíta, platí rovnaké číslo riadka.
- Skončí, keď sa zavrie jedna z dvoch kariet. Hexadecimálny a tabuľkový pohľad sa nezúčastňujú.

## [tools.mcp] Editor ako server MCP
commands: nks.tools.mcpServer, nks.tools.mcpShareTab, nks.tools.mcpShareSelection, nks.tools.mcpTools, nks.tools.mcpClients
Asistent s umelou inteligenciou, ktorého na tomto počítači spustíte (napríklad programovací agent), môže Textidu používať cez Model Context Protocol. Vidí len karty, ktoré mu zdieľate, a nikdy nezapisuje: každý návrh uvidíte ako náhľad zmien a rozhodnete vy.
1. Zvoľte Nástroje, Agenti a AI, Server MCP. Dialóg vypíše, čo asistent dostane. Zapnutím sa server spustí; ďalším zvolením príkazu sa vypne a všetky karty sa odvolajú.
2. Asistenta nastavte tak, aby spúšťal program textida-mcp.exe z priečinka mcp vedľa editora (celú cestu ukáže stavový riadok). S editorom komunikuje cez miestnu rúru, žiadny sieťový port sa neotvára.
3. Otvorte kartu a zvoľte v palete príkazov Zdieľať kartu s MCP. Rovnakým príkazom kartu odvoláte. Karta, ktorá nie je zdieľaná, nie je ani vypísaná.
4. Ak chcete asistentovi dať len časť karty, vyberte text a zvoľte v palete príkazov Zdieľať výber s MCP. Vybraný text sa otvorí ako kópia len na čítanie vo vlastnej karte: nesleduje originál a asistent k nej nemôže navrhovať zmeny. Zatvorením tej karty ju odvoláte.
5. Voľbou Nástroje, Agenti a AI, Nástroje MCP zapnete alebo vypnete jednotlivé nástroje. Výber nástroja v zozname zmení jeho stav, Escape zoznam zavrie.
- Asistent číta text tak, ako je v editore, aj neuložený, hľadá v ňom, zisťuje, kde máte kurzor a výber, číta chyby a varovania pluginov a kontroly kódu, žiada osnovu, kódovanie a konce riadkov, hľadá riadky danej úrovne v logu ľubovoľnej veľkosti a číta alebo hľadá bajty (najviac 64 KiB naraz).
- Zmena je návrh pre jednu revíziu textu. Ak sa text medzitým zmenil, návrh sa odmietne a asistent si musí text prečítať znova. Návrh uvidíte ako iné zmeny celého dokumentu a zvolíte, či ho použiť; asistent sa môže opýtať, ako dopadol.
- Hodnoty v súboroch .env vidí asistent ako *. Pri zdieľaní takej karty sa opýtame, či smie vidieť skutočné hodnoty; odpoveď platí len pre tú kartu.
- Odvolanie karty alebo vypnutie servera zastaví požiadavky, ktoré práve bežia, a návrh, ktorý ešte čaká na vaše rozhodnutie, sa stiahne a počíta sa ako zamietnutý. Odvolá ju aj opätovné načítanie súboru.
- Na vaše rozhodnutie môže čakať len obmedzený počet návrhov naraz; ďalší sa odmietne, kým nerozhodnete. Výsledok väčší ako limit veľkosti sa odmietne a asistent sa dozvie, že má chcieť menej.
- Program pre asistenta hovorí aktuálnou verziou MCP (2026-07-28) a pre asistentov, ktorí ešte začínajú príkazom initialize, verziou 2025-11-25.
- Klienti MCP (paleta príkazov, Klienti MCP...) určujú, ktorý program smie používať server MCP. Klient sa pozná podľa názvu, ktorý uvedie pri pripojení. Nový klient nesmie nič, kým to nepovolíte v otázke, ktorá sa ukáže pri jeho prvom pripojení; dovtedy nevidí žiadny nástroj a každé jeho volanie je odmietnuté. V zozname klientov možno oprávnenie jednému klientovi odobrať (je odpojený) alebo vrátiť, alebo rozhodnutie zabudnúť, aby sa editor nabudúce opýtal znova. Názov si klient volí sám, takže nie je dôkazom totožnosti: oprávnenie bráni len tomu, aby sa neznámy program sám dostal k zdieľaným kartám.

## [tools.ide] Most /ide pre Claude Code
commands: nks.tools.ideBridge, nks.tools.ideDisconnect, nks.tools.ideMention
Claude Code bežiaci v termináli na tomto počítači sa príkazom /ide pripojí k oknu Textidy. Agent potom vie, kde máte výber a ktorý súbor je otvorený, a zmeny, ktoré chce v sprístupnenej karte urobiť, sa zobrazia v kontrole zmien. Vidí len karty, ktoré sprístupníte, a Textida použije len to, čo potvrdíte.
1. Najprv zapnite server MCP (Nástroje, Agenti a AI, Server MCP) a sprístupnite kartu (Zdieľať kartu s MCP v palete príkazov). Most používa tie isté sprístupnené karty.
2. Zvoľte Nástroje, Agenti a AI, Most /ide. Dialóg povie, čo agent dostane. Až po potvrdení Textida otvorí port, len na tomto počítači (127.0.0.1), a zapíše súbor zámku s tokenom a priečinkami okna do ~/.claude/ide (alebo do priečinka ide v CLAUDE_CONFIG_DIR). Opätovná voľba príkazu port zavrie a súbor zmaže.
3. V termináli v priečinku tohto okna spustite v Claude Code príkaz /ide. Program bez tokenu zo súboru zámku sa odmietne.
4. Stavový riadok ukazuje pripojeného agenta. Kliknutím, alebo príkazom Most /ide: odpojiť agenta z palety príkazov ho odpojíte. Port zostane otvorený, takže sa agent môže príkazom /ide pripojiť znova; ak tomu chcete zabrániť, most vypnite.
- Každé okno má svoj most s vlastným portom a tokenom, rovnako ako každá inštancia Textidy. Agent pripojený k oknu vidí len karty sprístupnené v tomto okne. Súbor zámku, ktorý po sebe nechala spadnutá inštancia, sa zmaže pri spustení ďalšieho mosta.
- Agent sa dozvie výber a cestu sprístupnenej karty pri každej zmene výberu aj pri prepnutí na kartu. Karta, ktorá nie je sprístupnená alebo ešte nemá súbor, sa nehlási. Hodnoty z .env sú skryté ako pri každom inom čítaní. Odvolanie karty to okamžite zastaví.
- Zmena, ktorú Claude Code navrhne pre sprístupnenú kartu, sa otvorí v kontrole zmien (karta Výsledky hľadania). Použitie celej zmeny odpovie FILE_SAVED, odmietnutie DIFF_REJECTED; použitie len niektorých úsekov odpovie chybou, aby si agent súbor prečítal znova. Textida použije v karte to, čo potvrdíte, a súbor neuloží. Súbor, ktorý nie je v okne otvorený alebo sprístupnený, a súbor .env sa odmietnu.
- getDiagnostics vracia chyby a varovania sprístupnených kariet. getOpenEditors vypíše sprístupnené karty s názvom, jazykom a príznakom neuložených zmien; checkDocumentDirty odpovie to isté pre jeden súbor; getWorkspaceFolders vracia priečinky okna, tie zo súboru zámku.
- openFile otvorí súbor v karte a môže v ňom vybrať text. Funguje len pre súbor v niektorom priečinku okna alebo v sprístupnenej karte, nikdy pre sieťovú alebo relatívnu cestu. Súbor, ktorý otvorí, sa agentovi nesprístupní: agent dostane odpoveď „Opened file“ a nič o obsahu. Agentovi sa opíše len sprístupnená karta (jazyk, počet riadkov) a text, ktorý pomenuje, sa v súbore .env nehľadá.
- Príkazom palety Most /ide: poslať výber agentovi ako kontext odovzdáte agentovi súbor aktívnej sprístupnenej karty a riadky výberu (@-zmienka). Bez výberu odíde len súbor. Agent dostane cestu a čísla riadkov, nie text.
- Neoverené: Claude Code tento protokol nešpecifikuje. Most sa riadi oficiálnou stránkou o vstavanom serveri IDE a popisom komunity (coder/claudecode.nvim) a žiadna verzia Claude Code zatiaľ nebola potvrdená ako funkčná. Nerealizované: ukladanie cez most (most nikdy nezapisuje súbor) a spúšťanie buniek notebookov.

## [tools.agent] Agent cez ACP
commands: nks.agent.start, nks.agent.panel, nks.agent.shareTab, nks.agent.cancel, nks.agent.stop
1. Nástroje, Agenti a AI, Spustiť agenta... spustí programovacieho agenta, ktorý komunikuje Agent Client Protocolom (ACP): Gemini CLI, Codex, Claude, Junie, GitHub Copilot alebo OpenCode. Dialóg ukáže presný príkaz a priečinok, v ktorom pobeží; bez potvrdenia sa nespustí nič. Agent musí byť nainštalovaný a nájdený v PATH. Dávkový súbor (.cmd, .bat), obvyklá podoba agenta nainštalovaného cez npm na Windows, sa spúšťa cez cmd.exe a každý argument sa preň uzavrie do úvodzoviek. Zoznam pri každom agentovi hovorí, či je jeho program nájdený v PATH; pri chýbajúcom správa povie, odkiaľ ho nainštalovať, a nič sa nespustí. Dialóg ukáže úplnú cestu programu, ktorý pobeží. Po potvrdení Textida program spustí s --version a verziu zapíše do panela vedľa verzie z tabuľky; program, ktorý žiadnu nevypíše, sa len poznačí.
2. Na karte Čet v paneli agenta otvorte priečinok a vyberte agenta. Spustenie neodošle rozpísanú správu. Enter ju odošle, Shift+Enter vloží nový riadok. Prehľad prístupov nájdete pod tlačidlom Oprávnenia. Cez MCP zdieľate karty s externým programom. Most /ide slúži pre Claude Code v termináli. Tieto voľby nespúšťajú čet. Zrušiť ťah zruší aktuálnu požiadavku aj otvorené žiadosti o oprávnenia. Zastaviť agenta ukončí proces.
3. Agent číta iba karty, ktoré zdieľate: Zdieľať kartu s agentom. Dostane text tak, ako je v editore, vrátane neuložených zmien; hodnoty súborov .env zostanú skryté. Zastavením agenta sa všetky zdieľané karty vezmú späť.
4. Keď agent zapíše do zdieľaného súboru, zmena sa zobrazí po úsekoch v kontrole zmien (karta Výsledky hľadania) a zapíše sa, až ju použijete. Ak ju odmietnete, agent dostane chybu. Súbor, ktorý nie je zdieľaný alebo otvorený, sa cez editor nezapisuje.
5. Keď agent žiada o oprávnenie, dialóg ukáže voľby, ktoré agent ponúka. Zrušenie alebo zatvorenie dialógu odpovie „zrušené“. Pri nástroji, ktorý agent spúšťa sám (príkaz, zmazanie, presun, stiahnutie), dialóg povie, že to editor nemôže ani skontrolovať, ani vrátiť, a upozorní, že voľbu označenú „vždy“ si pamätá agent, nie editor.
6. Keď sa oprávnenie týka zmeny zdieľaného súboru (agent pošle zmenu spolu s otázkou), zmena sa zobrazí v kontrole zmien, kým dialóg čaká. Rozhoduje dialóg, nie kontrola: ak zmenu povolíte, agent súbor zapíše sám, a ak súbor potom obsahuje presne túto zmenu, karta súbor prevezme a kontrola sa zatvorí, bez kontroly zmien zvonka. Ak zmenu odmietnete alebo zrušíte, kontrola sa zatvorí a nič sa nezapíše. Zmena, ktorú nejde zobraziť po úsekoch, alebo súbor, ktorý nie je zdieľaný, dostane len dialóg.
- Kde záruka končí: editor riadi len to, čo ide cez neho. Vlastné nástroje agenta môžu meniť súbory, spúšťať programy a používať sieť bez editora a editor žiadnemu agentovi nenastavuje režim oprávnení (každý si ponechá vlastný predvolený). Čo smie agent robiť, nastavte v nastaveniach samotného agenta. Panel to ukazuje pod nadpisom: režim oprávnení, ktorý editor nastavuje (žiadny), čo smú vlastné nástroje agenta, a priebežné počty. „Cez editor“ je to, čo editor sám obslúžil: čítania, návrhy, o ktorých ste rozhodli, a tie, ktoré ste použili. „Mimo editora“ je len to, čo agent o svojich nástrojoch ohlásil (príkazy, zmazania, presuny, sťahovania), skutočný počet teda môže byť vyšší; také riadky nástrojov sú v konverzácii označené.
- Textida pre agentov neukladá žiadne kľúče ani heslá a tabuľka agentov obsahuje len názvy programov a prepínače. Prihláste sa programom samotného agenta; agent dostane prostredie, v ktorom Textida beží. Verzia v tabuľke je tá, ktorú uvádza verejný register ACP, nie vyskúšaná.
- Každý agent je v zozname ako „neoverené“: žiadny beh so skutočným programom zatiaľ neprešiel skúšobnými scenármi. Ťah, v ktorom agent príliš dlho nič nepovie ani sa nespýta, skončí ako vypršaný.
- Plugin môže v tom istom paneli viesť vlastnú konverzáciu (oprávnenie agent.panel). Panel sa dá ovládať klávesnicou: otvorí sa s kurzorom v poli správy, Enter odošle, Tab prechádza tlačidlá Odoslať, Zrušiť ťah, Zastaviť agenta a Zavrieť, medzerník alebo Enter tlačidlo stlačí a Esc panel zavrie a vráti do editora. Zrušiť ťah agenta a Zastaviť agenta sú aj príkazy v ponuke a v palete. Čítačka obrazovky dostane názov panela, konverzácie, poľa správy, stavu a každého tlačidla a zmena stavu (štartuje, pripravený, pracuje, skončil) sa ohlási. Overené stromom prístupnosti programu, zatiaľ nie skutočnou čítačkou obrazovky.

## [tools.hooks] Editor hookov agenta
commands: nks.agent.hooks
Upravuje hooky Claude Code (settings.json, settings.local.json, hooks.json pluginu) a Codexu (hooks.json) vo formulári. Žiadny hook nikdy nespustí: hook je príkaz a nič tu žiadny príkaz nespúšťa.
1. Otvorte súbor s nastaveniami v karte a zvoľte v palete príkazov Upraviť hooky agenta... Strom ukazuje udalosti, skupiny filtrov a obsluhy súboru. Vyberte obsluhu, ak ju chcete zmeniť, alebo skupinu, ak do nej chcete obsluhu pridať.
2. Vyplňte formulár: udalosť, filter, typ obsluhy a jej príkaz (alebo adresu URL, zadanie, server MCP a nástroj), prípadne časový limit, stavovú správu, podmienku (if) a čo sa stane, keď hook zlyhá. Použiť v zozname zmení zoznam len v tomto okne.
3. Skúška bez spustenia ukáže, čo by hook dostal na štandardnom vstupe (vzorka z verejnej dokumentácie produktu), či filter pre zadanú hodnotu vyhovie a čo na danej udalosti urobí ktorý návratový kód. Pri Claude Code je kód 1 neblokujúca chyba a kód 2 blokuje tam, kde sa udalosť dá zablokovať. Pri Codexe sa ukáže len to, čo uvádza jeho dokumentácia.
4. Navrhnúť zmeny pošle nový text do revízie zmien (karta Výsledky hľadania). Zmeny uvidíte ako úseky a použijete ich jedným krokom späť; súbor potom uložíte ako zvyčajne. Editor návrh odmietne, kým má zoznam chyby, a keď sa karta po otvorení okna zmenila.
- Nálezy: súbor sa kontroluje schémou JSON vytvorenou z verejnej dokumentácie produktu. Udalosť, ktorú produkt nemá, chýbajúci príkaz alebo pole zlého typu je chyba. Pole, ktoré dokumentácia neuvádza, je varovanie; rovnako nastavenie, ktoré podľa dokumentácie nemá žiadny účinok (filter pri udalosti bez filtrov, podmienka pri udalosti, ktorá nie je udalosťou nástroja).
- Súbor je prísny JSON: komentár v ňom je chyba syntaxe. Mení sa len položka hooks a miesta, ktoré upravíte; zvyšok súboru zostane bajt po bajte.
- Codex drží hooky aj v tabuľkách [hooks] súboru config.toml; tie editor nemení. Tabuľky návratových kódov vychádzajú z dokumentácie prečítanej v deň, ktorý uvádza skúška, a nepredpokladá sa, že platia pre iné verzie ani pre druhý produkt.

## [tools.transcript] Prepisy agentov
commands: nks.agent.transcript
Otvorí prepis relácie agenta (súbor .jsonl, pri Claude Code v priečinku ~/.claude/projects, pri Codexe v priečinku ~/.codex/sessions) ako zoznam ťahov. Je len na čítanie: do súboru sa nikdy nezapisuje a nič sa nikam neposiela.
1. Zvoľte Nástroje, Agenti a AI, Agent, Otvoriť prepis agenta... a vyberte súbor, alebo súbor .jsonl najprv otvorte v karte a príkaz spustite. Okno vypisuje ťahy, kým sa súbor indexuje; súbor s mnohými gigabajtmi sa otvorí hneď a zoznam rastie, ako index vzniká.
2. Vyberte ťah a uvidíte zadanie, odpovede, volania nástrojov s riadkami, ktoré zmenili (červene a zelene), a výsledky. Záhlavie ukazuje riadky ťahu a odhad jeho tokenov.
3. Hľadanie prechádza celý prepis, aj keď sa ešte indexuje, a vypíše nájdené riadky. Vyberte nález a skočíte na jeho ťah a riadok. Riadok príliš dlhý na prečítanie celý sa neprehľadáva; stavový riadok hovorí, koľko ich bolo preskočených.
4. Súbory v tomto ťahu uvádza súbory, ktoré agent čítal, zapísal alebo upravil; Otvoriť súbor otvorí vybraný v editore. Otvoriť surový riadok otvorí riadok za vybraným radom ako dokument, ktorý sa nedá uložiť.
- Záznamy, ktoré nie sú správa používateľa, odpoveď ani volanie nástroja, a bloky, ktoré čítačka nepozná, sa ukážu ako surový JSON. Súbor Claude Code sa číta len podľa toho, čo definuje verejná dokumentácia Messages API a Agent SDK, pretože Claude Code uvádza, že formát jeho súboru je interný a medzi verziami sa mení. Formát súboru Codexu nemá žiadnu textovú dokumentáciu; jeho riadky sa čítajú podľa open-source definícií protokolu Codexu, a to len riadky typu response_item: správy (bloky input_text a output_text), zhrnutia uvažovania, volania funkcií, volania shellu a volania vlastných nástrojov ako apply_patch a ich výstupy. Udalosti, údaje o relácii a kontexty ťahov v súbore Codexu sa ukážu ako surový JSON. Ťah začína správou používateľa, takže pokyny, ktoré Codex sám pridáva ako správy používateľa, tvoria ťahy samy osebe, a súbory ťahu sú tie, ktoré menujú značky volania apply_patch.
- Hodnoty súborov .env sú skryté (téma Skryté hodnoty) v riadkoch, v surových riadkoch, v názvoch ťahov aj v nálezoch. Editor sa ich učí z tajných súborov otvorených kariet a otvoreného priečinka a z prepisu samotného, keď agent taký súbor číta. Hodnotu, ktorú prepis ukáže skôr, než ju prvýkrát prečíta, už v tom, čo sa ukázalo, skryť nejde. V súbore Codexu sa volanie počíta za čítanie alebo zápis tajného súboru, keď ho menuje ktorýkoľvek text jeho argumentov, a hodnota sa skryje aj v argumentoch neskoršieho volania, kde je JSON zapísaný vnútri JSONu.
- Riadok dlhší než limit sa určí podľa začiatku a ukáže sa skrátený. Index nikdy nedrží viac než svoj limit pamäte: riadok, ktorý by sa nezmestil, sa nezapíše a stavový riadok povie, že zoznam je useknutý.

## [tools.tokens] Odhad tokenov
commands: nks.agent.tokens
Ukáže, aký veľký je text v tokenoch: pri výbere, dokumente alebo kópii pre AI asistenta. Číslo je vždy odhad (značka ≈) vypočítaný na tomto počítači; žiadny text sa nikam neposiela.
1. Kým je niečo vybrané, ukazuje stavový riadok jeho odhad, napríklad „≈ 1 240 tokenov“. Kliknutím zvolíte pravidlo: všeobecné 4 znaky na token, alebo zverejnené pravidlo OpenAI, Gemini či Claude (pred Opus 4.7 a po ňom).
2. Nástroje, Agenti a AI, Agent, Odhadnúť tokeny... ukáže výber a dokument s pravidlom a jeho zdrojom. V stránkovanom režime sa počíta iba výber.
3. Kopírovať ako kontext pre AI ukáže v náhľade odhad pre text v Markdowne aj v XML.
- Pravidlá sú orientačné pravidlá pre anglický text, ktoré zverejňujú výrobcovia, nie tokenizéry modelov. Iné jazyky a kód sa môžu veľmi líšiť. Presný počet vyžaduje tokenizér modelu alebo službu výrobcu; tento editor nežiada ani jedno.
- Pravidlo platí do zatvorenia okna.

## [tools.mcpAgents] Servery MCP agentov
commands: nks.tools.mcpServers
Jeden zoznam serverov MCP, s ktorými sú nastavení vaši programovací agenti. Textida číta Claude Code (.mcp.json, ~/.claude.json), Cursor (.cursor/mcp.json), Codex (~/.codex/config.toml) a OpenCode (opencode.json, opencode.jsonc). Súbory projektu hľadá v priečinku aktívneho súboru a v nadradených priečinkoch. Súbory iba číta, nikdy do nich nezapisuje.
1. Zvoľte Nástroje, Agenti a AI, MCP, Servery MCP agentov. Každý riadok ukazuje server, agenta a súbor, odkiaľ pochádza, a jeho príkaz alebo adresu so skrytými tajnými hodnotami.
2. Vyberte server a potom Vyskúšať. Okno ukáže presný príkaz, priečinok a premenné s hodnotami skrytými (***). Pri serveri s adresou ukáže namiesto toho adresu a mená hlavičiek. Nič sa nespustí a nič sa neodošle, kým nestlačíte Spustiť (pri adrese Pripojiť).
3. Potom Textida program spustí alebo sa pripojí na adresu, opýta sa na nástroje (MCP verzie 2026-07-28 a 2025-11-25 pri programe, 2025-11-25 pri adrese) a spojenie ukončí. Výsledok povie, koľko nástrojov server ponúka, alebo ukáže chybu a posledné riadky, ktoré program napísal na chybový výstup. Rovnaké riadky sú vo výstupe Úlohy.
4. Voľba Pripojiť slúži na použitie servera. Zoznam ukáže jeho nástroje a zdroje dát. Zdroj dát sa otvorí v novej karte iba na čítanie. Pri nástroji sa opýta na argumenty ako objekt JSON (pri písaní sa ukazuje schéma nástroja) a potom samostatná otázka ukáže server, nástroj, argumenty a to, či server uvádza, že nástroj iba číta. Nič sa neodošle, kým nestlačíte Zavolať; predvolené tlačidlo je Zrušiť. Odpoveď sa otvorí v novej karte iba na čítanie a výstup Úlohy zaznamená, že nástroj bol zavolaný a koľko znakov mali argumenty, nie argumenty samotné.
5. Voľba Previesť záznam pre iného agenta otvorí záznam vo formáte toho agenta v novej karte. Úryvok sa najprv skontroluje podľa toho formátu. Hodnoty premenných a hlavičiek sú nahradené ***, doplňte ich, kým úryvok vložíte do súboru toho agenta.
- ${NAME} v príkaze, argumente, premennej, adrese alebo hlavičke sa nahradí z prostredia Textidy, ${NAME:-text} dá predvolenú hodnotu. Meno, ktoré tam nie je, sa hľadá v Správcovi poverení Windows pod textida:mcp:env:NAME. Meno, ktoré nie je ani tam, sa vypýta (písanie je skryté) a uloží sa do Správcu poverení a nikam inam; keď úložisko poverení nie je dostupné, hodnota sa použije len pre toto spojenie. Zrušenie otázky nič nespustí.
- Server s adresou dostáva kľúče v hlavičkách, preto musí mať adresu https://, ak nie je na tomto počítači. Textida hovorí Streamable HTTP (MCP 2025-11-25). Záznam typu sse sa pripojí starším prenosom s oddeleným kanálom udalostí (MCP 2024-11-05): Textida otvorí adresu ako prúd udalostí a správy posiela na adresu, ktorú tam server uvedie a ktorá musí byť na tom istom počítači ako prúd. Rovnako sa skúsi adresa bez typu, ktorej server odmietne prvú správu stavom HTTP 4xx iným než 401 a 403. Platí sieťový proxy programu. Kľúč, ktorý server odmietne (HTTP 401 alebo 403), sa zabudne v Správcovi poverení a raz sa opýta znova; kľúč z prostredia alebo zapísaný priamo v konfiguračnom súbore Textida nemení a správa to povie. npx a npm sa spúšťajú ako node so skriptom zástupcu Node.js, takže medzi editorom a serverom nestojí cmd.exe. Iný dávkový súbor sa spúšťa cez cmd.exe.
- Medze: odpoveď alebo zdroj dát dlhší ako 262144 znakov sa orezá a stavový riadok povie, aký dlhý bol. Zoznam, volanie alebo čítanie, ktoré trvá dlhšie ako 120 sekúnd, skončí správou a server sa vyzve, aby požiadavku zastavil. Program, ktorý skončí alebo je zastavený, sa ohlási s kódom ukončenia a poslednými riadkami chybového výstupu a zoznam sa zatvorí.
- Tajné hodnoty sú skryté v zozname, v okne, vo výstupe aj v úryvkoch, tiež keď sa objavia vnútri argumentu alebo v chybovom výstupe programu. Hodnoty kratšie ako 4 znaky sa v texte nehľadajú.

## [tools.shell] Ponuka Prieskumníka a asociácie súborov
commands: nks.tools.shellMenuAdd, nks.tools.shellAssociate, nks.tools.shellRemove
Len Windows. Textida sa vie pridať do kontextovej ponuky Prieskumníka vášho používateľa a do zoznamu Otvoriť v programe. Nič nevyžaduje práva správcu a zapisujú sa len kľúče Textidy pod HKEY_CURRENT_USER\Software\Classes. Kľúče iných programov, vrátane PSPadu, sa nečítajú ani nemenia. Oba príkazy fungujú v nainštalovanej Textida.exe.
1. Zapnite ju na stránke Systém v okne nastavení, alebo v palete príkazov zvoľte Pridať Textidu do ponuky Prieskumníka. Súbory dostanú položku Otvoriť v Textide; spustí Textidu so súborom, alebo súbor odovzdá už bežiacej Textide. Vo Windows 11 je položka pod Zobraziť ďalšie možnosti. Vedľa nej pribudne položka Otvoriť v Textide v novom okne, ktorá súbor otvorí v novom okne.
2. Na stránke Systém v okne nastavení, alebo v palete príkazov Asociácie súborov, vyberte prípony. Voľba prípony v zozname pridá alebo odoberie Textidu v jej zozname Otvoriť v programe; Escape zoznam zavrie. Kým príponu nevyberiete, žiadna asociácia sa nevytvorí.
3. Aby bola Textida predvoleným programom prípony, použite v Prieskumníku Otvoriť v programe, Vybrať inú aplikáciu. Túto voľbu si Windows drží sám.
4. V palete príkazov zvoľte Odobrať Textidu z Prieskumníka: zmaže položku ponuky a všetky asociácie, ktoré Textida pridala. To isté urobí odinštalátor.
5. Rovnaké prepínače sú v Nastaveniach v oddiele Integrácia so systémom (hľadajte „integrácia“ alebo „zástupca“): položka v ponuke Prieskumníka, typy súborov, zástupca v ponuke Štart a na ploche a tlačidlo, ktoré vo Windows otvorí stránku s predvolenými aplikáciami. Prepínač zapíše register hneď a ukazuje, čo v registri je.
- Položka Otvoriť v Textide ako projekt v kontextovej ponuke priečinka aj na pozadí otvoreného priečinka otvorí okno, v ktorom je priečinok koreňom projektu: panel súborov, Git a hľadanie v priečinku pracujú s ním. Má vlastný prepínač v Nastaveniach aj v inštalátore (`--folder-menu`, `--no-folder-menu`). Z príkazového riadka to isté urobí `textida --project priečinok` alebo `textida priečinok`; okno, ktoré priečinok už má, sa len prepne do popredia.
- V Linuxe je táto položka súbor textida-project.desktop: v správcovi súborov ju nájdete pri priečinku pod Otvoriť pomocou. Zapne a vypne ju inštalátor (`install.sh --no-folder-action`) aj prepínač na stránke Systém v Nastaveniach, ktorý píše do vášho priečinka aplikácií (`~/.local/share/applications`). Položku z balíka .deb vypnutie len skryje pre vás, pretože systémový priečinok smie meniť len správca.
- Inštalátor TextidaSetup.exe ponúka tie isté voľby pri inštalácii a pri odinštalovaní ich vráti.
- Text položky ponuky je v jazyku Textidy v okamihu pridania. Po zmene jazyka ju pridajte znova.
- Presun Textida.exe do iného priečinka necháva v položkách starú cestu. Pridajte položku znova, alebo ju najprv odoberte.

## [tools.macIntegration] macOS: príkaz v termináli, akcia vo Finderi a typy súborov
commands: nks.tools.macIntegration, nks.tools.macRemove
Len pre macOS, v nainštalovanej Textide (Textida.app). Textida nepridá do Macu nič, kým položku nezapnete, a zapisuje len do vašich vlastných priečinkov; žiadna zmena nežiada o heslo správcu.
1. V palete príkazov zvoľte Integrácia s macOS. Okno ukáže tri položky; prepínač sa prejaví hneď a ukáže, čo hovorí Mac. Rovnaké prepínače sú na stránke Systém v okne nastavení.
2. Príkaz textida je odkaz menom textida na program, v /usr/local/bin, keď tam smiete zapisovať, inak v ~/bin. V termináli `textida subor.txt` otvorí súbor v bežiacej Textide, `textida --wait subor.txt` počká, kým sa jeho karta zatvorí, `textida --diff a b` porovná dva súbory. Keď terminál príkaz nenájde, okno ukáže riadok, ktorý patrí do ~/.zprofile.
3. Rýchla akcia Otvoriť v Textide je súbor v ~/Library/Services. Vo Finderi kliknite pravým tlačidlom na súbor alebo priečinok, potom Rýchle akcie a Otvoriť v Textide. Ak tam akcia nie je, zapnite ju v Nastaveniach systému, Súkromie a zabezpečenie, Rozšírenia, Finder. S ňou sa zapíše rýchla akcia Otvoriť v Textide v novom okne, ktorá je len pri súboroch a otvorí ich v novom okne.
4. Typy súborov: Textida sa stane aplikáciou, ktorá otvára prípony, ktoré zaškrtnete. Skôr než sa ňou stane, Mac si zapamätá aplikáciu, ktorú prípona mala; vypnutie prípony ju vráti. Súbory sa otvárajú v už bežiacej Textide.
5. V palete príkazov zvoľte Odobrať Textidu z macOS (alebo Odobrať všetko v okne) a zmažete odkaz, rýchlu akciu aj všetky priradenia, ktoré Textida pridala.
- Odkaz alebo akcia sa odoberie len vtedy, keď je naozaj od Textidy: príkaz textida, ktorý vedie k inému programu, a akcia, ktorú Textida nenapísala, zostanú.
- Typ, ktorý žiadna iná aplikácia neotvára, zostane po vypnutí Textide, pretože Mac nemá komu ho vrátiť.
- Rýchla akcia Otvoriť v Textide ako projekt je len pri priečinkoch a otvorí priečinok ako koreň projektu v okne Textidy, rovnako ako `textida --project priečinok`. Zapína sa vlastným prepínačom.
- Rýchla akcia a typy súborov vyžadujú, aby Textida bežala z Textida.app; program spustený z priečinka zostavenia ponúkne len príkaz.
- Zmazanie Textida.app odstráni len program. Najprv zvoľte Odobrať, aby zmizol aj odkaz, akcia a typy súborov; nastavenia zostanú, kým nezmažete priečinok Textida v ~/Library/Application Support.

## [install.mac] Inštalácia Textidy na macOS
Textida pre macOS sa dodáva ako obraz disku (.dmg) a ako ZIP s rovnakou aplikáciou: Textida-<verzia>-osx-arm64 pre Macy s čipom Apple a Textida-<verzia>-osx-x64 pre Macy s Intelom. Beží na macOS 14 a novšom. Balíky zatiaľ neprešli notarizáciou u Applu a majú len ad-hoc podpis, takže prvé spustenie chce jeden krok navyše.
1. Otvorte obraz disku a presuňte Textidu do priečinka Aplikácie. Obraz vysuňte.
2. Otvorte Textidu z priečinka Aplikácie. macOS povie, že nemôže overiť, či aplikácia neobsahuje škodlivý softvér (macOS 14: nedá sa otvoriť, lebo vývojára nemožno overiť). Nepresúvajte ju do koša.
3. Na macOS 14 podržte Control, kliknite na Textidu v priečinku Aplikácie, zvoľte Otvoriť a potvrďte tlačidlom Otvoriť. Na macOS 15 zavrite správu tlačidlom Hotovo, otvorte Nastavenia systému, Súkromie a zabezpečenie, zísťte k časti Zabezpečenie, pri Textide zvoľte Napriek tomu otvoriť a potvrďte heslom alebo Touch ID.
4. Od tej chvíle sa Textida spúšťa ako každá iná aplikácia. Ak rozbalíte ZIP, presuňte Textida.app najprv do priečinka Aplikácie. Súbor stiahnutý z internetu nesie značku karantény; v termináli ju odstráni `xattr -dr com.apple.quarantine /Applications/Textida.app`.
5. Ak chcete Textidu odstrániť, najprv v palete príkazov zvoľte Odobrať Textidu z macOS, ak ste pridali príkaz v termináli, rýchlu akciu alebo typy súborov, a potom presuňte Textida.app do koša. Vaše nastavenia sú v ~/Library/Application Support/Textida a zostanú, kým tento priečinok nezmažete.
- Obraz disku obsahuje Textida.app a odkaz na priečinok Aplikácie; ZIP obsahuje len Textida.app. Oba vyrába tools/BuildMacPackage.cs, ktorý beží na Macu.
- Balík pre čip Apple a balík pre Intel sa sťahujú osobitne; univerzálny balík neexistuje. Mac s Intelom potrebuje verziu x64.
- Podpis Developer ID a notarizácia zatiaľ nie sú hotové. Keď budú, krok navyše pri prvom spustení odpadne.
- Pribalené pluginy a program textida-mcp sa spúšťajú zvnútra aplikácie. Zmena súborov vnútri Textida.app poruší podpis a macOS ju potom môže odmietnuť spustiť.

## [help.updates] Aktualizácie a návrat na predchádzajúcu verziu
commands: nks.help.updateCheck, nks.help.updateReturn
Aktualizácie podporujú inštaláciu Windows na miestnom NTFS s podporou transakcií, aplikáciu macOS a rozbalený balík Linuxu. Inštaláciu .deb aktualizujte cez apt. Aktualizácia aj návrat odmietnu prenosný profil vnútri Textida.app; použite profil mimo podpísaného balíka. Textida sa na novšiu verziu opýta niekoľko sekúnd po štarte a potom raz denne, kým beží; nastavenie Zisťovať aktualizácie automaticky to vypne. Zistenie je jedna požiadavka na malý podpísaný súbor; neposiela sa nič iné, žiadny identifikátor vás ani počítača. Zlyhané zistenie alebo chýbajúce pripojenie nič neukáže. Novšia verzia ukáže v stavovom riadku odznak Nová verzia a pre každú verziu raz lištu; obe spustia inštaláciu.
1. Zvoľte Pomocník, Zistiť aktualizácie. Ak sa ponúka novšia verzia, Textida sa pred čímkoľvek opýta.
2. Nainštalovať a reštartovať stiahne balík, overí jeho kontrolný súčet podľa podpísaného súboru a rozbalí ho vedľa súčasnej verzie. Až potom sa Textida zatvorí, priečinky sa prepnú a Textida sa spustí znova s vašimi kartami. Neuložený text drží žurnál; pri vypnutom žurnáli dokumenty najprv uložte alebo zatvorte. Lišta ukazuje sťahovanie v megabajtoch a percentách a tlačidlo Zrušiť ho zastaví a zmaže nedotiahnutý súbor. Keď server 30 sekúnd nepošle nič alebo spojenie spadne, sťahovanie pokračuje od už prijatých bajtov (spolu najviac štyri pokusy). Po reštarte lišta uvedie, z akej verzie ste aktualizovali, a ponúkne poznámky k vydaniu.
3. Ak čokoľvek nesedí (podpis, kontrolný súčet, balík, ktorý nezodpovedá), nič sa nenainštaluje a súčasná verzia beží ďalej.
4. Pomocník, Vrátiť sa na predchádzajúcu verziu vás vráti na verziu, ktorá bola nainštalovaná pred poslednou aktualizáciou. Novšia verzia sa potom stane tou, na ktorú sa dá vrátiť.
- Nastavenia Textidy a žurnál zostávajú, priečinok prenosného profilu sa prenesie.
- Tento build zisťuje aktualizácie len vtedy, ak má adresu aktualizácií a podpisový kľúč; build bez nich to povie.
### Hlásenia
- Automatické aktualizácie nie sú pre túto inštaláciu dostupné.
- Tento build nemá nastavenú adresu aktualizácií ani podpisový kľúč, aktualizácie preto nemožno zistiť. Použite zostavenie, ktoré má adresu aktualizácií a podpisový kľúč, alebo novú verziu nainštalujte sami.
- Aktualizácia zlyhala: dôvod. Nič sa nenainštalovalo a beží ďalej súčasná verzia. Dôvod uvádza príčinu (nesedí podpis alebo kontrolný súčet, balík, ktorý nesúhlasí, chyba siete); skúste to neskôr. Lišta s chybou má tlačidlo Stiahnuť zo stránky vydania a podrobnosti sú vo výstupe Úlohy.
- Najprv uložte alebo zatvorte dokumenty s neuloženými zmenami: žurnál je vypnutý, aktualizácia by ich mohla stratiť. Dokumenty uložte, alebo zapnite obnovu po páde (téma Obnova po páde), a potom aktualizáciu zvoľte znova.
- Nie je žiadna predchádzajúca verzia, na ktorú by sa dalo vrátiť. Predchádzajúca verzia existuje len po aktualizácii.

## [review.external] Kontrola zmien zvonka
commands: nks.review.open, nks.review.folder, nks.review.next, nks.review.previous
Keď iný program (skript, asistent, nástroj zostavenia) zmení súbor karty bez neuložených úprav, panel ponúkne Skontrolovať zmeny.
1. Zvoľte Skontrolovať zmeny. Karta prevezme nový obsah, skorší obsah zostane v miestnej histórii a po dobu kontroly sa nezmaže a karta Výsledky hľadania vypíše zmeny po riadkoch.
2. Zaškrtnite zmeny, ktoré chcete ponechať. Nezaškrtnuté, alebo celý súbor s nezaškrtnutým poľom, sa po voľbe Použiť vrátia na skorší obsah.
3. Použiť zapíše vrátený text do karty ako jeden krok späť a súbor uloží; bajty mimo vrátených zmien zostanú bez zmeny.
- Karta ukazuje štítok s počtom čakajúcich zmien. Voľbou Súbor, Lokálna história a Skontrolovať zmeny zvonka zoznam otvoríte znova; vráti sa aj po reštarte.
- Alt+F7 a Alt+Shift+F7 skočia na ďalšiu a predchádzajúcu zmenu zvonka.
- Ak počas kontroly v karte píšete, zmeny sa ukážu znova z nového textu.
- Súbory s tajnými hodnotami (.env) a súbory s neuloženými úpravami zostávajú pri staršom paneli: Načítať znova, Ponechať moje, Porovnať.
- S voľbou Ponechať zmeny zvonka bez kontroly v nastaveniach karta prevezme nový obsah hneď. V predvolenom stave je vypnutá.
- Sledujú sa aj súbory otvoreného priečinka, ktoré žiadna karta neukazuje. Keď taký súbor zmení iný program a miestna história má jeho skorší obsah (súbor sa tu raz otvoril alebo uložil), tento obsah sa uchová ako základ a súbor čaká na kontrolu. Súbor, Lokálna história a Skontrolovať zmeny zvonka v priečinku vypíše čakajúce súbory; vybraný sa otvorí so štítkom a zmenami po úsekoch, ako vyššie. Čakajúce súbory prežijú reštart.
- Súbor, ktorý iný program v priečinku vytvorí, čaká na kontrolu ako pridanie celého obsahu: základ je prázdny, takže každý riadok je zmena, a odškrtnutím všetkého zostane súbor prázdny. Zmenený súbor, ktorého obsah história nepozná (tu sa nikdy neotvoril ani neuložil), prevezme obsah pri prvom zbadaní ako základ a stavový riadok to povie; ďalšia zmena sa meria voči tomuto obsahu. Ponechaním všetkých zmien kontroly sa ponechaný obsah stane základom ďalšej kontroly.
- Sledovanie vynechá .git, .codegraph, čo ignorujú súbory .gitignore a .ignore v priečinku (ignorovaný priečinok vezme so sebou svoj obsah) a prepisy agentov (priečinok projects pod .claude* a priečinok sessions pod .codex*). Vynechá aj súbory s tajnými hodnotami (.env), súbory príliš veľké pre kartu, binárne súbory, súbory, ktorých nový obsah história už pozná, a súbory, ktoré editor zapísal sám, niekoľko sekúnd po Nahradiť v súboroch, po dávke kódovania alebo po operácii súborového panela.
- Naraz čaká najviac 200 súborov a jedno prezretie zahrnie najviac 500 súborov; stavový riadok povie, keď sa hranica dosiahne. Tieto hranice, pol sekundy pred prezretím zmeneného súboru a niekoľko sekúnd po vlastných zápisoch editora nie sú rozhodnuté hodnoty.

## [edit.jsonTypes] JSON na typy v kóde
commands: nks.edit.jsonToGo, nks.edit.jsonToCSharp, nks.edit.jsonToTypeScript
Príkazy v palete príkazov vytvoria z JSONu štruktúru Go, triedu C# alebo rozhranie TypeScript v novej karte.
1. Označte JSON, alebo nechajte výber prázdny pre celý dokument.
2. V palete príkazov spustite JSON na štruktúru Go, JSON na triedu C# alebo JSON na rozhranie TypeScript.
- Objekty v poli sa zlúčia do jedného typu; pole, ktoré niektorý z nich nemá alebo má null, je voliteľné (v Go ukazovateľ a omitempty, v C# nullable, v TypeScripte otáznik).
- Celé číslo, ktoré sa zmestí do 64 bitov, je int64 (long, number), iné číslo float64 (double, number). Pole bez známeho typu (len null, prázdne pole, zmiešané hodnoty) dostane otvorený typ jazyka.
- Meno koreňového typu je meno súboru; text, ktorý nie je JSON, sa odmietne s dôvodom v stavovom riadku.

## [edit.loremInspect] Lorem ipsum a inspektor znaku
commands: nks.edit.insertLoremParagraphs, nks.edit.insertLoremSentences, nks.edit.insertLoremWords, nks.edit.inspectCharacter
Príkazy v ponuke Úpravy, Vkladanie a v palete príkazov vložia ukážkový text a povedia, čo je znak pod kurzorom.
1. Zvoľte Úpravy, Vložiť a Lorem ipsum: odseky, vety alebo slová a zadajte počet.
2. Pre znak pod kurzorom zvoľte v palete príkazov Inspektor znaku.
- Text je zakaždým rovnaký a začína klasickým „Lorem ipsum dolor sit amet“; odsek má štyri až šesť viet, počet je 1 až 10 000. Vloží sa na každý kurzor, výber sa nahradí, je to jeden krok Späť.
- Inspektor ukáže kódový bod, meno, kategóriu a bajty znaku v UTF-8, v UTF-16 a v kódovaní súboru. Na konci textu sa skúma znak pred kurzorom. Mená sú z Unicode 15.

## [edit.keywordCase] Veľkosť kľúčových slov
commands: nks.edit.keywordsUpper, nks.edit.keywordsLower, nks.edit.keywordsAsDefined
Príkazy v palete príkazov zmenia veľkosť písmen len pri kľúčových slovách jazyka.
1. Označte časť textu, alebo nechajte výber prázdny pre celý dokument.
2. Zvoľte Úpravy, Previesť a Kľúčové slová veľkými, malými alebo podľa gramatiky.
- Mení sa len slová zo zoznamov kľúčových slov gramatiky, nie reťazce, komentáre ani identifikátory. Funguje to len pri jazykoch, ktoré veľkosť písmen nerozlišujú (napríklad SQL, Visual Basic, dávky); pri ostatných editor nič nezmení a povie prečo.
- „Podľa gramatiky“ použije pravopis zo zoznamu gramatiky. Je to jeden krok Späť.

## [tools.httpClient] Požiadavky HTTP z textu
commands: nks.tools.httpSend, nks.tools.httpEnvironment, nks.tools.httpCopyCurl, nks.tools.curlToHttp
Súbory .http a .rest obsahujú požiadavky; príkazy v ponuke Nástroje požiadavku pošlú a odpoveď otvoria v novej karte.
1. Napíšte požiadavku: riadok GET adresa, pod ním hlavičky, prázdny riadok a telo. Ďalšie požiadavky oddeľte riadkom ###.
2. Dajte kurzor do požiadavky a zvoľte Nástroje a Poslať požiadavku HTTP. Pri prvej požiadavke na server editor požiada o súhlas.
- Premenné: riadok @meno = hodnota definuje premennú súboru, {{meno}} ju použije; systémové sú {{$guid}}, {{$timestamp}}, {{$isoTimestamp}} a {{$randomInt}}. Požiadavka s neznámou premennou sa neposiela.
- Prostredia: vedľa súboru leží http-client.env.json (zdieľaný) a http-client.private.env.json (súkromný, s heslami, nedávajte ho do repozitára). Prostredie vyberiete príkazom Prostredie požiadaviek HTTP; súkromné hodnoty prepíšu zdieľané a nikdy sa nezapíšu do zdieľaného súboru ani do stavového riadka.
- Požiadavka ide cez sieťové nastavenia editora (proxy). Súhlas s hostom sa pamätá a berie sa späť príkazom na zrušenie súhlasov so sieťou. Skripty odpovedí (riadky začínajúce >) sa nespúšťajú.
- Skopírovať požiadavku ako curl dá požiadavku s doplnenými premennými do schránky (vrátane súkromných hodnôt). Previesť curl na požiadavku HTTP urobí z označeného príkazu curl požiadavku v novej karte.

## [tools.interpreter] Poslať text do interpretu
commands: nks.tools.sendToInterpreter, nks.tools.stopInterpreters
Príkaz v ponuke Nástroje pošle výber alebo riadok s kurzorom do interpretu, ktorý zostane otvorený; výstup je v paneli Výstup.
1. Otvorte súbor Python, PHP, JavaScriptu alebo SQL a označte kód, alebo dajte kurzor na riadok.
2. Zvoľte Nástroje a Poslať do interpretu. Interpret sa pri prvom použití spustí v priečinku súboru.
- Používa sa python, php -a, node a psql. Ak je v priečinku súboru alebo nad ním .venv (alebo node_modules/.bin), použije sa program odtiaľ. Pripojenie psql určujú jeho premenné prostredia (PGHOST, PGDATABASE a ďalšie).
- Interpret zostáva spustený a pamätá si, čo ste mu poslali. Ukončí ho príkaz Ukončiť interprety, zatvorenie okna alebo on sám (napríklad exit()). Odoslaný text sa vo výstupe opakuje za znakom >.

## [tools.compareFolders] Porovnať dva priečinky
commands: nks.tools.compareFolders
Príkaz v ponuke Nástroje porovná dva priečinky aj s podpriečinkami a výsledok otvorí ako správu v novej záložke.
1. Zvoľte Nástroje a Porovnať priečinky. Pre každú zo dvoch strán vyberte miestny priečinok, alebo priečinok na uloženom serveri (FTP, FTPS, SFTP).
2. Vyberte, podľa čoho sa súbory porovnajú: veľkosť, čas zmeny, alebo obsah.
3. Ak chcete jednu stranu skopírovať na druhú, zvoľte smer. Uvidíte zoznam súborov, ktoré sa zapíšu, a kopírovanie začne až po vašom potvrdení.
- Čas zmeny: rozdiel do 2 sekúnd sa nepočíta (FAT a FTP ukladajú čas nepresne); strana, ktorá čas nepozná, sa porovná podľa veľkosti. Obsah: súbory rovnakej veľkosti sa porovnajú podľa odtlačku, na serveri sa preto celé stiahnu.
- Kopírovanie nič nemaže: súbory, ktoré má len cieľová strana, zostanú. Skopírovaný súbor dostane čas zmeny zdroja. Priečinok, ktorý na serveri chýba, sa pred zápisom súboru vytvorí (FTP MKD, SFTP mkdir); súbor, ktorý sa nepodarí zapísať, sa vypíše vo Výstupe.

## [hex.templateJson] Hex: strom šablóny do JSON
commands: nks.hex.template.exportJson
Príkaz otvorí v novej záložke JSON so stromom polí, ktoré šablóna v súbore našla.
1. Otvorte súbor v režime Hex a zvoľte šablónu v paneli štruktúry.
2. Zvoľte Zobrazenie, Hex, Exportovať strom šablóny do JSON.
- Každý uzol má name, type, start a length (bajty v súbore), value ako text, prípadne error a children. Hodnoty skryté v hexe sa vyexportujú ako hviezdičky.
- Strom sa číta celý naraz, najviac do 50 000 uzlov, 64 úrovní a 10 sekúnd. Uzly, ktoré sa do limitu nezmestili, majú "truncated": true a stavový riadok to povie.

## [tools.agentFiles] Čo agent načíta v tomto priečinku
commands: nks.tools.agentFiles, nks.tools.agentPlans
Príkaz v ponuke Nástroje ukáže súbory, ktoré agent pre aktívny súbor načíta: pokyny, pravidlá a skills, každý s veľkosťou a odhadom tokenov.
1. Zvoľte Nástroje a Čo agent načíta v tomto priečinku. Enter otvorí vybraný súbor, vedľa zoznamu je jeho začiatok.
2. Plány agentov (Nástroje) alebo + v poli Prejsť na čokoľvek ukážu plány, ktoré agenti zanechali, od najnovšieho.
- Pokyny sú AGENTS.md, CLAUDE.md, CLAUDE.local.md a GEMINI.md z každého priečinka od koreňa po priečinok aktívneho súboru, a ~/.claude/CLAUDE.md. Pravidlá sú .claude/rules, .cursor/rules a .github/copilot-instructions.md, skills sú .claude/skills/*/SKILL.md. Ktorý agent čo číta, určuje každý produkt sám; zoznam ukazuje, čo by súbory týchto mien priniesli.
- Pravidlo, ktoré má v hlavičke paths alebo globs, platí len pre súbory, ktoré vzoru zodpovedajú; pre ostatné je v zozname sivé s dôvodom a do súčtu sa nepočíta. Tokeny sú odhad podľa pravidla zo stavového riadka, nič sa neposiela do siete.

## [file.openUrl] Otvoriť z internetu
commands: nks.file.openUrl
Príkaz Otvoriť z internetu v ponuke Súbor stiahne text z adresy http alebo https do novej záložky.
1. Zvoľte Súbor a Otvoriť z internetu. Ak je označená adresa, je predvyplnená.
2. Pri prvom použití servera potvrďte, že sa s ním editor smie spojiť. Súhlas platí pre server aj pre požiadavky súborov .http a dá sa odvolať tam, kde sa spravujú súhlasy nástrojov.
- Obsah sa zobrazí len ako text v novej, neuloženej záložke. Nič sa nespustí, nevykreslí ani neuloží; stránka HTML sa ukáže ako zdrojový kód. Jazyk záložky sa určí podľa prípony adresy, inak podľa typu obsahu.
- Neotvorí sa odpoveď s chybovým stavom, odpoveď väčšia ako 16 MB ani obsah, ktorý nie je text; dôvod je v stavovom riadku. Požiadavka ide cez nastavenia siete editora (proxy).

## [tools.webLinks] Hľadanie na webe a adresa súboru
commands: nks.tools.searchWeb, nks.tools.openMappedUrl
Dva príkazy v ponuke Nástroje otvoria prehliadač: hľadanie označeného textu cez vašu adresu a adresu, na ktorej sa aktívny súbor obsluhuje.
1. V nastavení web.searchUrl zapíšte adresu hľadania, kde {query} znamená hľadaný text, napríklad adresu vyhľadávača, ktorý používate. Potom označte text (alebo dajte kurzor na slovo) a zvoľte Nástroje a Hľadať výber na webe.
2. V nastavení web.pathMap zapíšte pravidlá v tvare priečinok=>adresa, oddelené bodkočiarkami, napríklad priečinok webu na disku a adresa jeho lokálneho servera. Potom zvoľte Nástroje a Otvoriť súbor na jeho adrese.
- Text sa na web pošle len príkazom a len na adresu, ktorú ste zapísali; editor žiadnu predvolenú adresu nemá. Zo súboru s tajnými hodnotami sa nič nehľadá. Hľadaný text má najviac 1000 znakov.
- Pravidlo s najdlhším priečinkom, ktorý súbor obsahuje, vyhráva; zvyšok cesty sa pripojí k adrese. Editor žiadny webový server nespúšťa, len otvorí adresu. Adresy musia byť http alebo https.

## [files.assembly] Zostavenia .NET ako C#
commands: nks.file.open
Pri zapnutej dekompilácii sa zostavenie .NET (.dll, .exe alebo .winmd) otvorí ako kód v C#. Na lište nad dokumentom môžete prepínať medzi tromi zobrazeniami.
1. Otvorte súbor príkazom Otvoriť alebo ho presuňte myšou do okna. Zobrazenie C# (dekompilované) ukáže kód po dokončení dekompilácie. Text zobrazí pôvodné bajty súboru ako znaky, Hex ako šestnástkové hodnoty. Príkaz Otvoriť v hex vás prenesie rovno k pôvodným bajtom. K výpisu sa vrátite tlačidlom C# (dekompilované).
- Vo všetkých troch zobrazeniach je súbor len na čítanie. Textida kód zostavenia nespúšťa. Odkazované knižnice hľadá vedľa súboru a v priečinku behového prostredia. Zo siete ich nesťahuje.
- Zostavenie s viac ako 300 typmi sa spracuje po jednotlivých typoch. Po dosiahnutí 8 miliónov znakov alebo 60 sekúnd sa výpis môže skrátiť. Upozornenie nájdete na konci výpisu. Súbory väčšie ako 256 MiB sa nedekompilujú. Keď vypnete files.decompileAssemblies, zostavenie sa otvorí ako bežný binárny súbor.

## [tools.astGrep] Štrukturálne hľadanie a prepis
commands: nks.tools.structuralSearch
Príkaz v ponuke Nástroje hľadá kód podľa jeho stromu, nie podľa znakov, a vie nájdené prepísať. Používa program ast-grep, ktorý musíte mať nainštalovaný.
1. Otvorte súbor v jazyku, ktorý ast-grep pozná (JavaScript, TypeScript, Python, Go, Rust, Java, C#, C, C++, Kotlin, Lua, PHP, Ruby, Swift, HTML, CSS, JSON, YAML, Shell, Dart), a zvoľte Nástroje a Štrukturálne hľadanie.
2. Zadajte vzor, kde $A je premenná, napríklad console.log($A), a prepis, napríklad logger.info($A). Prázdny prepis len hľadá a zhody vypíše do karty Úlohy.
3. Prepis sa objaví v prehľade zmien ako návrh. Odškrtnite, čo nechcete, a použite. Súbor, ktorý sa medzitým zmenil, sa neupraví a hlási sa ako konflikt.
- Program sa hľadá v node_modules/.bin, .venv a v PATH (nič sa nesťahuje) a pred prvým behom ho musíte potvrdiť. Beží za proxy editora, takže na sieť nedosiahne, kým ju proxy nepustí. Hľadá sa v priečinku panela súborov, inak v priečinku otvoreného súboru.
- Otvorené karty priečinka sa nečítajú z disku: ich text, aj neuložený, ide programu na štandardný vstup. Plánujú sa len súbory a karty v UTF-8 (ast-grep počíta bajty UTF-8); iné kódovanie sa preskočí s dôvodom v karte Úlohy. Hľadanie sa zastaví po 5000 zhodách alebo po 120 sekundách.

## [remote.sendChanges] Odoslanie zmien viacerých súborov
commands: nks.remote.sendChanges
Príkaz v ponuke Súbor, Vzdialené odošle zmeny viacerých uložených súborov z FTP, FTPS alebo SFTP naraz, s náhľadom rozdielov a kontrolou, že na serveri nie je novšia verzia.
1. Zvoľte Súbor, Vzdialené a Odoslať zmeny viacerých súborov. Ak sú neodoslané súbory z viacerých pripojení, vyberte pripojenie.
2. Každý riadok je jeden súbor so stavom jeho verzie na serveri. Riadok označí alebo odznačí súbor. Ukázať rozdiely otvorí porovnanie súboru so serverom.
3. Zvoľte Odoslať vybrané súbory. Každý súbor sa pošle bezpečne cez dočasný názov a až potom nahradí starý.
- Súbor, ktorý sa na serveri zmenil alebo zmizol, nejde označiť, kým neukážete jeho rozdiely (pri zmazanom súbore potvrdíte, že sa má vytvoriť znova). Odoslanie potom čaká práve na tú verziu, ktorú ste videli; ak je na serveri už ďalšia, súbor sa neodošle a ohlási sa.
- Karta s neuloženými zmenami sa neposiela, pretože súbor na disku nie je to, čo vidíte; najprv ju uložte. Kontrola verzie má aj na serveri nepatrnú medzeru medzi kontrolou a nahradením, pretože FTP ani SFTP nemajú podmienený zápis.

## [tools.textMate] Import gramatík TextMate
commands: nks.tools.importTextMate
Príkaz v palete príkazov prevedie gramatiku TextMate na gramatiku editora, takže jazyk bez vstavanej gramatiky dostane farby. Farbí vlastný engine editora; nič z TextMate ani Oniguruma nebeží.
1. Zvoľte Nástroje a Importovať gramatiku TextMate. Vyberte súbor .tmLanguage, .tmLanguage.json, .plist, zabalený .tmbundle (zip), alebo priečinok .tmbundle.
2. Importované gramatiky sa uložia ako vlastný doplnok (priečinok textmate-… v priečinku doplnkov) a objavia sa ako jazyky; vyberiete ich ako každý iný jazyk, alebo sa zvolia podľa prípony súboru.
- Prevádza sa: názvy rozsahov na druhy farieb podľa predpony (keyword, string, comment, constant.numeric a ďalšie), pravidlá match, oblasti begin a end cez viac riadkov, include (#názov, $self a iné gramatiky zo rovnakého zväzku) a regulárne výrazy Oniguruma prepísané pre .NET (\h, triedy POSIX, \R, vlastnosti Unicode, privlastňujúce kvantifikátory ako bežné).
- Neprenáša sa a hlási sa jednotlivo v karte Úlohy: pravidlá while, \G a \K, spätné odkazy vo vzore match alebo begin (v end sa nahradia slovom), farby dielčích skupín pri begin a end, vnorené a pretínané triedy znakov, operátor (?~…), include gramatík mimo zväzku. Pravidlo, ktoré .NET po prepise odmietne, sa vynechá. Prípony, ktoré už obsluhuje vstavaná gramatika, sa nepreberajú.

## [view.terminal] Terminál
commands: nks.view.toggleTerminal
Panel Terminál pod editorom spúšťa shell. Používa pseudoterminál (ConPTY vo Windows, pty v macOS a Linuxe), takže fungujú aj programy na celú obrazovku, farby a editácia riadka.
1. Zvoľte Zobraziť a Terminál (Ctrl+`). Shell sa spustí v priečinku panela súborov, inak v priečinku otvoreného súboru.
2. Shell sa vyberá v nastavení terminal.shell: názov programu alebo cesta, prípadne s argumentmi ("C:\Program Files\Git\bin\bash.exe" --login). Prázdne nastavenie znamená PowerShell vo Windows a premennú $SHELL inde.
- Zatvorenie panela, zatvorenie okna aj koniec editora ukončí shell a všetko, čo spustil. Ak skončí shell sám, zostane na obrazovke jeho posledný výstup a tlačidlo Spustiť znova. Zmena veľkosti panela zmení veľkosť terminálu.
- Klávesy idú do shellu, okrem Ctrl+` a F6, ktoré patria oknu. Ctrl+Shift+C (⌘C v macOS) kopíruje označený text, Ctrl+Shift+V, Shift+Insert a ⌘V vkladajú, Shift+PageUp a PageDown a koleso myši listujú históriou výstupu (5000 riadkov). Vložený text ide do programu ako vložený, keď o to program požiada.

## [tools.screenColor] Kvapkadlo: farba z obrazovky
commands: nks.tools.pickScreenColor
Príkaz v ponuke Nástroje otvorí malé okno, ktoré ukazuje farbu pixelu pod ukazovateľom myši kdekoľvek na obrazovke. Vybraná farba sa vloží do dokumentu ako #rrggbb, alebo ide do schránky.
1. Zvoľte Nástroje a Kvapkadlo. Presuňte myš na farbu v ľubovoľnom programe; okno farbu a súradnice ukazovateľa priebežne aktualizuje.
2. Stlačte Enter (alebo medzerník, alebo tlačidlo Vybrať). Farba sa vloží na miesto kurzora, a ak niet kam, je v schránke. Esc kvapkadlo zruší.
- Windows: pixel sa číta z obrazovky bez oprávnenia. macOS: od verzie 10.15 smie obrazovku čítať len program s oprávnením Nahrávanie obrazovky (Nastavenia systému, Súkromie a zabezpečenie); Textida oprávnenie požiada pri prvom použití a bez neho kvapkadlo neotvorí. Číta sa len jeden pixel a nič sa neukladá. Linux: funguje v relácii X11 alebo XWayland; okná čistého Waylandu sa tam čítajú ako čierne a bez X11 sa kvapkadlo neponúkne.

## [edit.clipboardMonitor] Sledovanie schránky
commands: nks.edit.toggleClipboardMonitor
Zoznam schránky normálne obsahuje len to, čo skopírujete v editore. Príkaz Zbierať kópie z iných programov doň pridáva aj texty, ktoré skopírujete inde.
1. Zapnite nastavenie Zbierať kópie z iných programov v Editor, Písanie, alebo zvoľte rovnaký príkaz v palete príkazov. Rovnakým príkazom sledovanie vypnete.
2. Texty sa objavia v zozname schránky (Úpravy, Schránka, História schránky).
- Sledovanie je v predvolenom stave vypnuté a zapína ho len používateľ. Po zapnutí sa text, ktorý už na schránke bol, nezbiera; zbierajú sa len kópie vzniknuté od zapnutia. Po vypnutí sa všetko zabudne, takže to, čo ste skopírovali pri vypnutom sledovaní, sa nikdy nezozbiera dodatočne.
- Zoznam je len v pamäti a nič sa neukladá na disk ani neposiela. Skopírované heslo však na zozname zostane, kým ho nevytlačia novšie položky (počet položiek určuje nastavenie editor.clipboardHistorySize), preto sledovanie zapínajte len, keď ho potrebujete.

## [tools.formatReview] Formátovanie s náhľadom (PHP CS Fixer a ďalšie)
commands: nks.format.withReview
Príkaz Formát, Formátovať kód a dáta spustí formátovač projektu na kópii súboru a výsledok neuloží, ale ukáže v prehľade zmien. Vy zaškrtnete, čo sa má použiť.
1. Formátovač sa ponúkne len tam, kde projekt má jeho konfiguráciu: pre PHP súbor .php-cs-fixer.dist.php (alebo .php-cs-fixer.php, .php_cs, .php_cs.dist) v priečinku súboru alebo nad ním. Platí to aj pre gofmt, Prettier, rustfmt a ostatné formátovače katalógu.
2. Zvoľte Nástroje a Formátovať súborovým formátovačom s náhľadom. Zmeny sa objavia v karte výsledkov; použijú sa jedným krokom späť a len ak sa dokument medzitým nezmenil.
- PHP CS Fixer sa hľadá v projekte (vendor/bin), potom v PATH; ak tam nie je, spustí php súbor php-cs-fixer.phar z projektu (priečinok súboru a nadradené: tools, bin, vendor/bin) alebo z PATH. Nič sa nesťahuje. Cestu možno zadať aj v súbore saveActions.json (toolPaths).
- Ten istý formátovač môže bežať aj pri uložení ako akcia Formátovať (Súbor, Akcie pri uložení); tá výsledok použije hneď, ako jeden krok späť, bez náhľadu.

## [tools.callers] Kto to volá
commands: nks.tools.showCallers
Príkaz v ponuke Nástroje ukáže funkcie, ktoré volajú symbol pod kurzorom, podľa grafu programu CodeGraph. Len číta, nič neindexuje.
1. V projekte musí byť priečinok .codegraph (vytvorí ho codegraph init -i). Dajte kurzor na meno funkcie alebo ho označte a zvoľte Nástroje a Kto to volá. Enter na riadku otvorí miesto volajúceho, vedľa zoznamu je jeho okolie.
- Príkaz sa ponúkne len tam, kde priečinok .codegraph existuje nad súborom; editor graf nevytvára ani neaktualizuje (to robia codegraph init a codegraph sync). Program sa hľadá v node_modules/.bin, .venv a PATH, pred prvým behom ho potvrdíte a beží za proxy editora. Graf je stav súborov v čase indexovania: pri karte s neuloženým textom to lišta hovorí.

## [hex.plugins] Hex: doplnky
commands: nks.hex.pluginHash, nks.hex.pluginExport, nks.hex.pluginTemplates
Nainštalovaný doplnok s oprávnením hex.read môže hex pohľadu pridať dekodér do inšpektora dát, súčet, výpis bajtov ako text a zdroj šablón štruktúry.
1. Dekodéry sa objavia ako ďalšie riadky inšpektora dát pod zabudovanými typmi; riadok ukáže tri bodky, kým doplnok neodpovie.
2. Súčet doplnkom v palete príkazov spočíta súčet výberu (bez výberu celého súboru) a ukáže ho tým istým oknom ako zabudované súčty.
3. Vypísať doplnkom ako text otvorí výber ako text v novom dokumente, ktorý nie je súbor. Šablóny od doplnku pridajú jeho šablóny .ksy do zoznamu panela Štruktúra.
- Doplnok dostane len kópiu bajtov a vracia len text: nič nezapisuje do súboru ani do dokumentu. Skrytá hodnota súboru s tajomstvom sa mu posiela ako hviezdičky. Doplnok, ktorý chce bajty meniť, to urobí cez API dokumentu, kde jeho úprava príde ako návrh na schválenie v prehľade zmien.
- Doplnok dostane najviac 16 MiB, na odpoveď má 15 s a text odpovede je obmedzený. Ponúkajú sa len doplnky, ktorým ste oprávnenie hex.read dali pri inštalácii.

## [file.print] Tlač a PDF
commands: nks.file.print, nks.file.exportPdf
Súbor, Tlač vytlačí výber alebo celý dokument s farbami zvýraznenia, číslami riadkov a hlavičkou s menom a číslom strany.
1. Na Windows sa otvorí tlačový dialóg systému: zvolíte tlačiareň, jej nastavenia a počet kópií. Strany sa prispôsobia zvolenej tlačiarni.
2. Súbor, Exportovať, Ako PDF uloží rovnaké strany do súboru PDF. Na macOS a Linuxe je to cesta k tlači: Avalonia nemá tlačové API, takže Tlač tam uloží PDF a vytlačíte ho v prehliadači.
- Papier je biely, preto sa tlačia farby svetlej témy, aj keď editor beží v tmavej. Vytlačí sa výber, bez výberu celý dokument; skrytá tajná hodnota sa tlačí ako zástupný text.
- PDF používa písmo Courier, ktoré má každá čítačka, a vie len znaky Windows-1252 a bežné stredoeurópske písmená (č, ě, ř, ů, ł a podobne); iné znaky sa vytlačia ako otáznik. Tlač na Windows používa písmo Consolas a znaky bez takéhoto obmedzenia.

## [plugins.catalog] Katalóg doplnkov
commands: nks.plugins.catalog, nks.plugins.catalogRefresh
Nástroje, Katalóg doplnkov ukáže doplnky z repozitára Git, ktorý určíte v nastavení plugins.catalogUrl. Nainštaluje len doplnok, ktorého ZIP a podpis vydavateľa zodpovedajú katalógu.
1. Zadajte adresu https repozitára (alebo priečinok) do plugins.catalogUrl. Katalóg sa stiahne programom git (plytký klon); potvrdíte program aj server. Znova stiahnuť katalóg načíta najnovší stav.
2. Vyberte doplnok. Pri prvom doplnku od nového vydavateľa porovnáte odtlačok jeho kľúča a potvrdíte dôveru. Potom sa overí SHA-256 balíka a podpis a otvorí sa bežné potvrdenie inštalácie s oprávneniami.
- Katalóg je súbor index.json s vydavateľmi (id, meno, verejný kľúč ECDSA P-256) a doplnkami (id, verzia, balík, SHA-256, oprávnenia, podpis). Podpis kryje id, verziu, hash a oprávnenia, takže zmena ktoréhokoľvek z nich ho zneplatní. Balík je cesta v repozitári alebo adresa https.
- Aktualizácia, ktorá chce viac oprávnení, než malo nainštalované vydanie, ich ukáže ako nové a vyžaduje nový súhlas. ZIP, ktorý žiada viac, než podpísaná položka uvádza, sa odmietne. Ak vydavateľ zmení kľúč, nič od neho sa neinštaluje, kým starý kľúč neodstránite.

## [import.pspad] Import z PSPadu
commands: nks.file.importPspad
Súbor, Importovať z PSPadu prevezme vaše vlastné dáta z priečinka inštalácie PSPadu, na ktorý ukážete: spojenia FTP, projekty, klipy, makrá, vlastné zvýrazňovače a klávesy. Priečinok sa len číta.
1. Zvoľte priečinok s PSPad.exe (prenosná inštalácia) alebo priečinok s nastaveniami PSPadu. Editor najprv ukáže, čo našiel a čo sa nepreberie; až po potvrdení sa zapíše do profilu.
2. Heslá spojení FTP sa nečítajú, ak na druhú otázku neodpoviete áno: PSPad ich ukladá len zakódované a editor ich po potvrdení uloží do úložiska prihlasovacích údajov systému. Obyčajné spojenie FTP sa prevezme, ale zostane odmietnuté, kým ho v jeho nastaveniach výslovne nepovolíte.
- Zvýrazňovače a klipy dodané s PSPadom sa neprebierajú: berie sa len súbor, ktorý je novší než PSPad.exe, teda váš alebo vami zmenený. Zvýrazňovač sa prevedie na gramatiku editora (slová, komentáre, reťazce, predprocesor); nastavenia, ktoré gramatika nemá, preview vypíše. Klip s interaktívnym makrom a makro s príkazom, ktorý editor nepozná, sa nepreberú.
- Klávesy sa prenášajú len pre príkazy editora, ktoré majú v editore ekvivalent (pohyb kurzora, výber, mazanie, kopírovanie); ostatné mená z KeyMap.ini sa vypíšu ako nepreberané. Kláves z PSPadu prebíja zabudovaný kláves na rovnakom akorde.

## [tools.agentAsk] Opýtať sa agenta na výber
commands: nks.agent.askSelection
Nástroje, AI, Opýtať sa agenta na výber pošle označený úsek a vaše zadanie agentovi, ktorého ste spustili cez ACP. Bežná úprava textu to nikdy nepotrebuje.
1. Spustite agenta (Nástroje, AI, Spustiť agenta), označte úsek v súbore, zvoľte príkaz a napíšte zadanie. Editor pred odoslaním ukáže, čo presne sa pošle, a pýta sa na potvrdenie.
2. Agent odpovedá v paneli. Ak chce úsek zmeniť, zapíše súbor cez editor a zmena sa ukáže v prehľade zmien; použije sa až po vašom potvrdení. Zmena textu mimo označeného úseku sa odmietne.
- Úsek nesmie byť dlhší než 24 000 znakov a súbor musí byť uložený na disku (agent súbory pomenúva cestou). Skryté tajné hodnoty sa neposielajú. Čo agent robí svojimi vlastnými nástrojmi mimo editora, editor nehliadne; hranice sú v paneli agenta.

## [elevate] Chránené cesty a práva správcu
commands: nks.file.openProtected
Editor beží s právami vášho účtu. Súbor, ktorý tento účet nesmie zapísať alebo prečítať, možno napriek tomu uložiť či otvoriť pomocou malého pomocníka, ktorého povolíte systému.
1. Uloženie: keď systém uloženie odmietne (súbor v chránenom priečinku), editor sa opýta, či ho smie zapísať pomocník s právami správcu. Po vašom súhlase systém zobrazí svoju výzvu (UAC na Windows, okno overenia na macOS) a pomocník zapíše súbor.
2. Otvorenie: Súbor, Otvoriť chránený súbor (alebo odpoveď áno po neúspešnom otvorení) nechá pomocníka súbor skopírovať do dočasného priečinka vášho účtu. Editor kópiu prečíta, zmaže ju a otvorí dokument s cestou pôvodného súboru; uloženie sa opýta znova.
- Žiadny zoznam chránených súborov neexistuje: vždy sa najprv skúsi bežný prístup a pomocník príde na rad, len keď systém povedal nie. Pomocník je ten istý program s jedinou úlohou; skontroluje SHA-256 súboru, ktorý mu editor odovzdal, a zapíše ho priamo cez cieľ, takže si cieľ ponechá vlastníka a práva. Zápis nie je atomický. Súbor väčší než 64 MiB sa tak neotvorí a veľké dokumenty a hex sa takto neukladajú.

## [spelling] Pravopis
commands: nks.spell.toggle, nks.spell.chooseDictionary, nks.spell.download, nks.spell.suggest, nks.spell.next, nks.spell.diacritics
Nástroje, Pravopis kontroluje komentáre a reťazce vo zdrojových súboroch, Markdown a čistý text podľa slovníka Hunspell. Nič nie je zapnuté vopred: kontrolu zapnete a slovník zvolíte sami.
1. Zvoliť slovník vezme súbor .dic (súbor .aff rovnakého mena leží vedľa neho). Ak chcete slovník stiahnuť, Stiahnuť slovník LibreOffice ukáže odkiaľ a pýta sa na súhlas; slovník sa uloží do profilu. Zapnutá kontrola podčiarkne chyby bodkovanou čiarou.
2. Návrhy pravopisu ukážu náhrady pre slovo pri kurzore a ponúknu pridať slovo do vlastných slov; Ďalšia chyba skočí na nasledujúce podčiarknuté slovo.
3. Doplniť diakritiku nájde slová bez diakritiky (výber, inak celý dokument), ktoré slovník pozná len s diakritikou práve jedným spôsobom, a ukáže zmeny v prehľade zmien. Použije sa len to, čo potvrdíte.
- V zdrojovom súbore sa kontrolujú len komentáre a reťazce; názvy, skratky vo veľkých písmenách, slová s veľkým písmenom vnútri (camelCase), slová pri číslicach, podčiarkovníkoch, lomkách a adresách sa nekontrolujú. V Markdown sa nekontroluje kód a odkazy. Editor žiadny slovník nedodáva, každý má vlastnú licenciu. Vlastné slová sú v súbore spell-words.txt v profile.
- Nastavenie spell.autocorrect (predvolene vypnuté) doplní diakritiku slova, ktoré ste práve dopísali, keď ho ukončíte znakom, ktorý nie je písmeno, a slovník pozná jedinú podobu s diakritikou. Späť vráti slovo tak, ako bolo napísané.

## [converters] Prevodníky typov súborov
commands: nks.file.openConverted
Súbor, Otvoriť cez prevodník ukáže súbor iného typu ako text a pri uložení ho prevedie späť. Zabudovaný prevodník ukáže CSV ako TSV; dokument Word (.docx) sa číta ako text cez program pandoc, ak je v počítači.
1. CSV sa zobrazí s tabulátormi medzi poľami; oddeľovač (čiarka alebo bodkočiarka), kódovanie a konce riadkov súboru sa pri uložení zachovajú. Tabulátor, koniec riadka a spätná lomka vo vnútri poľa sa v texte píšu \t, \n, \r a \\.
2. Pred zápisom sa uložené bajty prečítajú späť; musia dať rovnaký text. Ak nie, alebo keď prevodník ohlási stratu (napríklad znak, ktorý kódovanie súboru nemá), súbor sa prepíše až po vašom výslovnom súhlase s týmto uložením. Prevodník len na čítanie otvorí kartu len na čítanie.
- Prevodník je program s jasným vstupom a výstupom: číta bajty a vracia text, prípadne z textu vracia bajty; na disk, sieť ani do editora nesiaha. Externý prevodník dostane kópiu súboru v súkromnom dočasnom priečinku a po 30 s sa ukončí.

## [tools.wsh] Windows Script Host
commands: nks.tools.runWsh
Nástroje, Spustiť vo Windows Script Host spustí uložený skript .js (JScript), .vbs (VBScript), .wsf alebo .wsh pomocou cscript.exe z Windows a jeho výstup ukáže v okne výstupu na karte Úlohy. Len vo Windows.
1. Pred prvým spustením skriptu (a po každej zmene jeho obsahu) sa editor opýta, pretože skript smie všetko, čo smiete vy. Beh sa ukončí po 60 s.
- Je to most k hostiteľovi, ktorý už vo Windows je, nie interpret editora: jazykom skriptu je to, čo Windows Script Host v počítači vie. Editor netvrdí žiadnu zhodu s JavaScriptom ani VBScriptom inde a skripty pre editor (pluginy) tadiaľ nejdú.

## [tools.script] Skripty v editore (prototyp)
commands: nks.tools.runScript
Prototyp: súbor JavaScriptu s funkciou transform(text) sa spustí v editore (Jint) na výbere a výsledok je zmena v prehľade zmien. Vypnuté, kým nezapnete nastavenie scripting.enabled.
1. Skript vidí len text, ktorý dostane, a funkciu log(text), ktorá píše do okna výstupu. Nemá prístup k .NET, súborom ani sieti a beh je obmedzený časom (3 s), pamäťou (32 MiB), počtom príkazov a hĺbkou rekurzie.
- Označené ako prototyp: slúži na meranie a skúšanie, nie ako rozhranie pre pluginy. Pluginy vo vlastnom procese zostávajú cestou, ako editor rozširovať.

## [view.iconSkin] Sada ikon
commands: nks.view.iconSkin, nks.view.iconSkinOff
Nastavenia, Vzhľad, Sada ikon: voľba Vlastné z priečinka… nahradí vstavané vektorové ikony príkazov obrázkami z priečinka, ktorý zvolíte; Vstavané (vektorové) ich vráti. Pod voľbou je náhľad ikon a popis toho, čo má priečinok obsahovať. Ikona, pre ktorú sada obrázok nemá, zostane vektorová. Voliteľné; predvolene sa kreslia vektorové ikony.
1. Obrázok pomenovaný podľa ikony (save.png; aj .bmp, .gif, .jpg) je bitmapa tej ikony. Súbor skin.json môže pridať map (iný názov súboru pre ikonu) a strips: vodorovný pás štvorcových buniek, ktorého výška je veľkosť bunky, a mená ikon v poradí buniek. S transparent: corner je priehľadná farba pixelu vľavo dole, ako v pásoch PSPadu.
- Pás nenesie mená ikon, takže ich poradie určuje sada; editor neprebiera z PSPadu žiadne mapovanie. Neznáme meno sa preskočí a započíta do upozornení. Sada sa použije pri ikonách vytvorených po zvolení (panel nástrojov sa obnoví hneď, ponuky pri ďalšom otvorení).

## [lsp.textResults] Textové výsledky jazykového servera
commands: nks.lsp.expandMacro, nks.lsp.syntaxTree
Nástroje, Kód a jazyk, Jazykový server: rozbaliť makro a syntaktický strom pošlú serveru požiadavky rust-analyzera (rust-analyzer/expandMacro a rust-analyzer/viewSyntaxTree) a ukážu odpoveď ako text v karte len na čítanie.
1. Server, ktorý požiadavku nepozná, odpovie, že metódu nepozná, a editor povie, že to neponúka. Výsledok je kópia: karta nemá súbor a nič sa z nej neuloží.
- Mená požiadaviek sú rozšírenia rust-analyzera; s iným serverom príkaz nič neurobí. S rust-analyzerom som to na tomto počítači neoveril (nie je nainštalovaný), len na skúšobnom serveri, ktorý odpovedá rovnakými požiadavkami.

## [plugins.mcpTools] Príkazy modulov ako nástroje MCP
Modul môže vo svojom manifeste v časti mcpTools ponúknuť príkaz ako nástroj servera MCP. Nástroj sa volá plugin_ a id z manifestu. Ponúka sa len klientom, ktorých ste povolili v Nástroje, MCP, Klienti, a len kým modul má oprávnenie mcp.tool, ktoré udeľujete v správcovi modulov.
1. Volanie nesie objekt arguments podľa schémy z manifestu. Voliteľné pole document musí byť id dokumentu, ktorý ste asistentovi zdieľali; príkaz potom pracuje s týmto dokumentom a smie ho čítať a navrhovať zmeny len podľa oprávnení, ktoré modul má.
2. Keď oprávnenie mcp.tool odoberiete, nástroj zmizne zo zoznamu a volanie sa odmietne hneď, bez reštartu servera.
- Manifest bez oprávnenia mcp.tool, bez procesu (main) alebo s príkazom, ktorý modul nemá, sa pri inštalácii odmietne.

## [plugins.sandbox] Obmedzenie procesov zásuvných modulov
Nastavenie Moduly, Obmedziť procesy zásuvných modulov spúšťa moduly pod obmedzením operačného systému. Je predvolene vypnuté a prejaví sa pri ďalšom štarte modulu.
1. Windows: proces modulu príde do objektu úlohy bez práce so schránkou, so zmenami obrazovky a systémových parametrov, bez prepínania plôch a bez okien iných procesov. Moduly mimo Git, jazykových serverov, formátovačov, JSON a wiki k tomu nesmú spúšťať ďalšie programy.
2. macOS: proces sa spúšťa cez sandbox-exec; úroveň Contained zakazuje počúvajúce sokety, úroveň Strict aj odchádzajúce spojenia a vytváranie procesov.
- Obmedzenie nechráni súbory: čítanie súborov sa nijako neobmedzuje. Na to by bol potrebný AppContainer alebo App Sandbox s právami, ktoré program spúšťaný cestou nedostane.
