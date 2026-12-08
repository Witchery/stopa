# GDD – Game Design Document: STOPA

**Pracovná verzia** · **3. 12. 2026** · **Tím STOPA**

## 1. Zmysel a filozofia hry
Žiak skúša rozhodnutia v simulovanom telefóne a notebooku. Pri podozrivej správe sa učí spomaliť, preveriť zdroj a chrániť účet aj súkromné údaje. Dôsledok vidí priamo v príbehu a môže skúsiť inú voľbu.

## 2. Cieľová skupina a väzba na ŠVP
- Ročník: 8. ročník ZŠ, gymnázium
- Predmet: informatika
- Použitie: vyučovacia hodina. Na pilot vyhradiť 20 minút hrania a päť minút na dotazník.

## 3. Platformy a jazyky
Windows prototyp · SK, EN. Cieľové platformy WebGL a Android (APK).

## 4. Ako hra funguje (prehľad)
Hráč vstúpi do izby, otvorí zariadenie a vyberie správu, prípad alebo tréning. Prípady dávajú hráčovi krátke voľby a ilustrované dôsledky. Priebeh si môže zopakovať. V appke Prípady nájde výsledkovú obrazovku **Tvoja STOPA**.

### Hrateľný prototyp M08 – Kód od kamaráta

Na domovskej ploche simulovaného telefónu hráč otvorí Snapchat, SMS, tréning alebo nastavenia. V chate môže poslať fiktívny kód, odmietnuť alebo si správu overiť na známom čísle. Odmietnutie vyvolá ďalšiu správu s časovým nátlakom. Pri odoslaní sa zobrazí potvrdzujúce upozornenie s možnosťou overenia. Po overení hráč vyberie medzi varovaním spolužiakov a nahlásením účtu.

Výsledok ukáže dôsledok v troch animovaných scénach. Pri poslaní kódu sa kód presunie k podvodníkovi, ten prevezme účet a z účtu odchádzajú ďalšie správy. Ostatné vetvy ukazujú ochranu účtu, varovanie spolužiakov alebo nahlásenie. Hráč si určuje tempo a môže si scénu prehrať znova, prejsť na karty ochrany alebo zopakovať príbeh. Rozhodnutia zostávajú v pamäti aktuálneho hrania.

### Interaktívna izba a tréning

Hra začína hlavným menu s voľbami Začať hru, Nastavenia a Ukončiť hru. Na WebGL sa z pauzy dá prejsť do hlavného menu. Po štarte sa hráč ocitne v izbe. Biele svetlá a klávesy 1–4 presúvajú hráča medzi dverami, stolom, oknom a posteľou. Tlačidlo O bod späť a Backspace vracajú hráča na predchádzajúce miesto. Pravým tlačidlom myši sa dá rozhliadnuť.

Telefón má stavový riadok, upozornenie na Dominikovu správu a päť appiek v spodnej lište. Notebook sa otvára na pracovnej ploche. Ikony, panel úloh a ponuka Štart otvárajú appky vo vlastnom okne. Tlačidlo − okno skryje a jeho ikona v paneli úloh ho obnoví. Tlačidlo × okno zavrie. Obe zariadenia zdieľajú rozhodnutia a výsledky.

Snapchat pri prvom otvorení pýta herný PIN. Tlačidlo Otočiť telefón je priamo na PIN obrazovke. Zobrazí ručne písaný lístok na zadnej strane modelu a tlačidlo Displej vráti klávesnicu. Správny PIN funguje aj bez prezretia lístka. Po odomknutí nasleduje jednorazová lekcia o bezpečnom uložení PIN-u. Nová hra resetuje odomknutie aj lekciu.

Escape alebo tlačidlo Menu otvára pauzu aj v appkách a počas spánku. Pokračovať obnoví rovnakú hernú situáciu. Tlačidlo Späť do izby zavrie zariadenie. F11 prepína režim obrazovky vo Windows.

M13 – Lupa na odkaz: hráč preskúma štyri fiktívne odkazy, rozlíši očakávanú doménu a získa vysvetlenie aj výsledné skóre. Adresy z príkladov zostávajú v hre.

M16 – Hra s heslom: hráč vymyslí frázu, potvrdí ju a zapíše ju znova spamäti. Hra vyhodnotí silu až pri zhode. Silná fráza dokončí úlohu. Slabá fráza spustí 3D scénu. Kamera príde k postave v kapucni, prestrihne na ruky a potom na monitor so zadanou skúšobnou frázou. Scénu možno preskočiť alebo prehrať znova. Vstup sa spracuje iba v pamäti a odchod ho vymaže.

M15 – Karty ochrany: každá karta ukáže ilustráciu, situáciu a dve voľby. Po odpovedi sa prehrá krátka reakcia s jednou radou. Hráč skúša ochranu kódov, overovanie kontaktov a podľa režimu aj obnovu účtu, odkazy a heslá. Karty sa celé prejdú v hre. Fajky pri dokončených tréningoch zdieľa telefón a notebook. Zostanú uložené do voľby Nová hra.

## 5. Herné mechaniky

| Prípad | Čo hráč spraví |
|---|---|
| M09 Fotky z výletu | Otvorí simulovanú pozvánku, porovná celé domény a rozhodne, či do galérie vstúpi alebo pozvánku nahlási. |
| M10 Zmena čísla | Prehrá hlasovku, porovná informácie z pôvodného a nového čísla a rozhodne, či kontakt uloží. |
| M11 Stretnutie po škole | Niko_17 postupne pýta meno, školu, miesto a čas tréningu a fotku. Hráč si pri každej správe vyberie, čo prezradí, alebo profil overí. |
| M12 Oznam zo školy | Porovná príspevok s aktuálnym oznamom školy a rozhodne, či ho prepošle. |
| S01 Appka žiada prístup | Porovná požadované povolenie s otvorenou funkciou. Fotoaparát má zmysel pri skenovaní vstupenky, kontakty pri čítaní rozpisu odmietne. |
| S02 Fotka prezradí viac | Otvorí detaily ukážkovej fotky. Podľa GPS stopy zdieľa pôvodnú verziu alebo pripraví kópiu bez polohy. |

Päť prípadov s variantmi začína s dvomi legitímnymi a tromi rizikovými situáciami. M11 je samostatný vetvený chat. Pravidlá vysvetlia, že hráč môže najprv skontrolovať stopu. Správny verdikt s dôkazom dá 100 bodov a fajku, bez správneho dôkazu 30 bodov. Chybný verdikt má 0 bodov. Opatrné odmietnutie pri legitímnom S01 a S02 dá 50 bodov. **Nová správa** výslovne oznámi nový pokus a znovu losuje variant.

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
