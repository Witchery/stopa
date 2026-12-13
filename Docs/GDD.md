# GDD – Game Design Document: STOPA

**Pracovná verzia** · **3. 12. 2026** · **Tím STOPA**

## 1. Zmysel a filozofia hry
Žiak skúša rozhodnutia v simulovanom telefóne a notebooku. Pri podozrivej správe sa učí spomaliť, preveriť zdroj a chrániť účet aj súkromné údaje. Dôsledok vidí priamo v príbehu a môže skúsiť inú voľbu.

### Princípy rozhodovania hráča
1. **Žiak koná, nevyberá odpoveď.** V simulovanom telefóne robí reálne akcie: napíše vlastnú odpoveď (hra neponúka navrhované odpovede), skopíruje kód z SMS, otvorí odkaz, zavolá kamarátovi cez Kontakty, zablokuje/nahlási účet alebo správu ignoruje a prejde na ďalšiu časť dňa.
2. **Nie každá správa je útok.** Súčasťou hry sú aj bežné nehodnotené správy (napr. správa od mamy v M08) a legitímne varianty prípadov. Opatrnosť pri bežnej správe nie je trestaná nulou.
3. **Žiadne okamžité ✓/✗ hodnotenie po voľbe.** Počas scenára sa nezobrazuje kvízová spätná väzba; dôsledok príde v príbehu (napr. oneskorená notifikácia o prihlásení z neznámeho zariadenia).
4. **Vysvetlenie až na konci scenára (debrief).** Debrief má tri časti: *Čo si urobil*, *Čo to spôsobilo*, *Čo by ťa ochránilo*, spolu so zoznamom zaznamenaných krokov.
5. **Body podľa dôkazov.** Hra zaznamenáva vykonané akcie a z dátových pravidiel v JSON vyhodnotí ukazovateľ kyberindexu aj dôkaz zobrazený v reporte „Tvoja STOPA“.
6. **Nič neprezrádza hru.** Na obrazovke telefónu nie sú misie, úlohy, body ani nápovedy. Útočník v hre nepoužíva sofistikované nástroje ani hádanky, ale pozornosť, pozorovanie správania a sociálne inžinierstvo. Herné skratky (lístok s PIN-om, otáčanie modelu) sa nahrádzajú situáciami, ktoré žiak pozná zo života. *(doplnené 12. 12. 2026, R18)*

## 2. Cieľová skupina a väzba na ŠVP
- Ročník: 8. ročník ZŠ, gymnázium
- Predmet: informatika
- Použitie: vyučovacia hodina. Na pilot vyhradiť 20 minút hrania a päť minút na dotazník.

## 3. Platformy a jazyky
Windows prototyp · SK, EN. Cieľové platformy WebGL a Android (APK).

## 4. Ako hra funguje (prehľad)
Hráč vstúpi do izby, otvorí zariadenie a vyberie správu, prípad alebo tréning. Prípady dávajú hráčovi krátke voľby a ilustrované dôsledky. Priebeh si môže zopakovať. V appke Prípady nájde výsledkovú obrazovku **Tvoja STOPA**.

### Hrateľný prototyp M08 – Kód od kamaráta

Na domovskej ploche simulovaného telefónu (a notebooku) hráč otvorí Snapchat, Správy (SMS), Kontakty, Prípady, Tréning alebo Nastavenia. V Snapchate má zoznam konverzácií: **Dominik** pýta 6-miestny SMS kód a **Mama** píše bežnú nehodnotenú správu o príchode domov. V SMS môže kód skopírovať; v chate s Dominikom má prirodzené návrhy odpovedí („Jasné, tu je: 482 913“, „Na čo ti je?“, „Nepošlem“) *[vo v0.7.0 ich nahradí vlastná odpoveď, pozri časť Zmeny vo v0.7.0]* a menu kontaktu (`⋮`) na zablokovanie alebo nahlásenie. V appke **Kontakty** môže priamo zavolať Dominikovi, Mame alebo Kike.

Počas scenára hra neukazuje okamžité ✓/✗. Po odoslaní kódu prídu s oneskorením notifikácie o prihlásení z neznámeho zariadenia, zmene hesla a spame kamarátom. Kedykoľvek môže hráč prejsť tlačidlom *Pokračovať na popoludnie* na 3-časťový debrief (*Čo si urobil*, *Čo to spôsobilo*, *Čo by ťa ochránilo*), kde sa podľa zaznamenaných akcií vyhodnotí ukazovateľ 2.1 (3/3 = zavolal a kód neposlal; 2/3 = neposlal bez overenia vrátane ignorovania či blokovania; 0/3 = poslal kód, aj keby predtým volal). Dôkaz sa uloží do reportu *Tvoja STOPA*.

### Zmeny vo v0.7.0 (schválené 12. 12. 2026, implementuje sa)

Rozsah a akceptačné kritériá sú v pláne v0.7.0 (špecifikácie A a C). Rozhodnutia R17–R21.

- **Telefón ako Android (A0, R21).** Zamknutá obrazovka so skutočným časom a notifikáciami, plocha s ikonami a červenými číslami neprečítaných správ, zoznam konverzácií bez zvýraznenia „správnej“ konverzácie. Písmo Roboto, ikony Material Symbols, notifikačná lišta stiahnutím zhora, animácie otvorenia appky a gestá späť a domov. Z plochy zmizne karta „Prvá situácia“; *Pokračovať na popoludnie* a *Tvoja STOPA* sa presunú mimo obrazovky telefónu.
- **Živý telefón (A1–A5).** Skutočný čas zariadenia, notifikačný banner v ktorejkoľvek appke, udalosti bežia v čase aj mimo chatu, indikátor „píše…“.
- **Odpoveď vlastným textom v M08 (A11, R19).** V chate s Dominikom nie sú navrhované odpovede, iba pole na vlastnú správu. Ukazovateľ 2.1: niektorá správa obsahuje kód (aj s medzerami, pomlčkami alebo po častiach) = 0 bodov; akákoľvek iná odpoveď alebo žiadna = 2 body; kód neposlal a overil si to hovorom cez Kontakty = 3 body. Dominik text nechápe, iba reaguje: kód → poďakovanie a reťaz notifikácií o úniku, inak nátlak. Text žiaka sa neukladá ani neexportuje, v debriefe sa zobrazí ako dôkaz.
- **Odomknutie telefónu pozorovaním (C, R20).** Telefón patrí staršiemu súrodencovi. PIN nie je na lístku: na displeji sú proti svetlu lampy viditeľné odtlačky na štyroch číslach a poradie prezradí pohľadnica k narodeninám na stole. Zámka nedáva nápovedu, po 5 zlých pokusoch sa čaká 30 s. Debrief otočí pohľad: presne takto môže niekto odomknúť tvoj telefón. Lístok, otáčanie modelu a lekcia „Kam patrí PIN?“ zmiznú.

### Interaktívna izba a tréning

Hra začína hlavným menu s voľbami Začať hru, Nastavenia a Ukončiť hru. Na WebGL sa z pauzy dá prejsť do hlavného menu. Po štarte sa hráč ocitne v izbe. Biele svetlá a klávesy 1–4 presúvajú hráča medzi dverami, stolom, oknom a posteľou. Tlačidlo O bod späť a Backspace vracajú hráča na predchádzajúce miesto. Pravým tlačidlom myši sa dá rozhliadnuť.

Telefón má stavový riadok, upozornenie na Dominikovu správu a päť appiek v spodnej lište. Notebook sa otvára na pracovnej ploche. Ikony, panel úloh a ponuka Štart otvárajú appky vo vlastnom okne. Tlačidlo − okno skryje a jeho ikona v paneli úloh ho obnoví. Tlačidlo × okno zavrie. Obe zariadenia zdieľajú rozhodnutia a výsledky.

Snapchat pri prvom otvorení pýta herný PIN. Tlačidlo Otočiť telefón je priamo na PIN obrazovke. Zobrazí ručne písaný lístok na zadnej strane modelu a tlačidlo Displej vráti klávesnicu. Správny PIN funguje aj bez prezretia lístka. Po odomknutí nasleduje jednorazová lekcia o bezpečnom uložení PIN-u. Nová hra resetuje odomknutie aj lekciu.

Escape alebo tlačidlo Menu otvára pauzu aj v appkách a počas spánku. Pokračovať obnoví rovnakú hernú situáciu. Tlačidlo Späť do izby zavrie zariadenie. F11 prepína režim obrazovky vo Windows.

M13 – Lupa na odkaz: hráč preskúma štyri fiktívne odkazy, rozlíši očakávanú doménu a získa vysvetlenie aj výsledné skóre. Adresy z príkladov zostávajú v hre.

M16 – Hra s heslom: hráč vymyslí frázu, potvrdí ju a zapíše ju znova spamäti. Hra vyhodnotí silu až pri zhode. Silná fráza dokončí úlohu. Slabá fráza spustí 3D scénu. Kamera príde k postave v kapucni, prestrihne na ruky a potom na monitor so zadanou skúšobnou frázou. Scénu možno preskočiť alebo prehrať znova. Vstup sa spracuje iba v pamäti a odchod ho vymaže.

M15 – Karty ochrany: každá karta ukáže ilustráciu, situáciu a dve voľby. Po odpovedi sa prehrá krátka reakcia s jednou radou. Hráč skúša ochranu kódov, overovanie kontaktov a podľa režimu aj obnovu účtu, odkazy a heslá. Karty sa celé prejdú v hre. Fajky pri dokončených tréningoch zdieľa telefón a notebook. Zostanú uložené do voľby Nová hra.

## 5. Herné mechaniky

| Prípad | Čo hráč spraví (akcie bez kvízových tlačidiel) |
|---|---|
| M09 Fotky z výletu | Otvorí odkaz z pozvánky, môže skontrolovať adresu Lupou, prihlásiť sa do galérie, zavrieť stránku alebo pozvánku nahlásiť. |
| M10 Zmena čísla | Prehrá hlasovku s titulkami, môže napísať Kike na staré číslo, uložiť nové číslo, zablokovať ho alebo ignorovať. |
| M11 Stretnutie po škole | Niko_17 postupne pýta meno, školu, miesto a čas tréningu a fotku. Hráč pri každej správe rozhodne, čo napíše, alebo profil preverí a zakončí 3-časťovým debriefom. |
| M12 Oznam zo školy | Môže skontrolovať oficiálny oznam školy, preposlať príspevok triede, označiť ho ako nepravdivý / AI alebo ho nezdieľať. |
| S01 Appka žiada prístup | Môže skontrolovať, na akú funkciu appka prístup žiada, a povolenie udeliť iba teraz alebo odmietnuť. |
| S02 Fotka prezradí viac | Môže otvoriť detaily fotky (GPS), poslať pôvodnú fotku, poslať kópiu bez polohy alebo fotku neposlať. |

Päť prípadov s variantmi (`m09`, `m10`, `m12`, `s01`, `s02`) používa rovnakú akčnú schému `stopa-actions-v1` ako M08: žiadny výber zdôvodnenia ani okamžité ✓/✗. Variant losuje zmes pravých a rizikových správ; opatrnosť pri bežnej/legitímnej správe sa netrestá nulou. Na konci každého prípadu nasleduje 3-časťový debrief a zápis bodov aj dôkazu do *Tvojej STOPY*. **Nová správa** vylosuje čerstvý variant.

Sken prehliadača ukazuje veľkosť okna, časový posun a dotyk. Žiak zmení veľkosť okna alebo priblíženie a porovná nové meranie s prvým.

V lokálnej simulácii servera hráč zmení jazyk žiadosti z SK na EN a porovná odpovede. Androidová obrazovka po kliknutí ukáže verziu systému, herné rozlíšenie a približnú hustotu displeja.

## 6. Príbeh a dejová línia
Hráč je spolužiak Dominika a Kiky. Neznáme profily, preposlaná hlasovka a falošný školský oznam tvoria krátke samostatné príbehy.

## 7. Herné prostredie a lokácie
Izba, telefón a notebook. Izba je bezpečný priestor medzi prípadmi. Správy, webový náhľad, hlasovka a oznamy sú simulované v obrazovkách zariadení.

- **Klubová obálka.** V skrini je obálka s tromi symbolmi. Hráč si zapamätá poradie a zadá ho v **Tréning → Úlohy v izbe**.
- **Pred videohovorom.** Skúšobná fotka v skrini upozorní na výhľad z okna. Hráč skontroluje záber izby, zatiahne závesy a spustí simulovaný hovor. Záber vykresľuje hra z 3D izby.

## 8. Ovládanie a UI tok
Hlavné menu → izba → telefón alebo notebook → appka → prípad → výsledok. Výsledok umožní zopakovanie alebo návrat do zoznamu. Hráč sa z appiek vráti do izby aj bez dokončenia prípadu.

Úvodný chat vedie cez tri scény výsledku ku kartám ochrany. Dokončené karty otvoria Tréning, ktorý odporučí prvú nesplnenú z úloh Lupa na odkaz a Hra s heslom. Z Tréningu sa dá prejsť priamo do Prípadov.

Domovské plochy odporúčajú ďalší krok. Telefón a notebook si počas hry pamätajú vlastnú poslednú obrazovku. V **Tréning → Odznaky** je šesť odmien za overovanie prípadov a splnené úlohy. Tab a Shift+Tab presúvajú fokus v aktívnej obrazovke. Nastavenia obsahujú samostatnú hudbu, efekty a režim Menej pohybu.

Po potvrdení slabého tréningového hesla sa automaticky prehrá scéna s hackerom. V režime Menej pohybu má dva pevné zábery a búrka v scéne nebliká.

## 9. Telemetria a súkromie
Kyberindex zobrazuje päť kategórií a pracuje s priemerom vyhodnotených kategórií. Kategória zariadenia je bez známky. Lokálny export obsahuje iba ID vyhodnotených ukazovateľov kategórií 2 až 5 a body. Učiteľ vie spojiť ručne odovzdané súbory v offline HTML.

Tvoja STOPA ukazuje zdroj a stav každého hodnoteného výsledku vrátane tréningov s odkazmi a heslom. V prehľade **Čo o tebe vie útočník** sú dôsledky rozhodnutí z M08, M09, M11, S01 a S02. Opakovaný pokus môže zlepšiť skóre, prezradené údaje ostávajú do novej hry.

Hra priebežne ukladá vetvy prípadov, fajky, body a tréning odkazov na zariadení. Pokračovanie je dostupné zo štartovacieho menu. Nová hra obnoví úvodné situácie.

## 10. Rozsah (MoSCoW)
[Stav požiadaviek z MoSCoW v2](MoSCoW-stav.md)
