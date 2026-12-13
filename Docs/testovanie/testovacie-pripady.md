# Testovacie prípady

| ID | Oblasť | Predpoklad | Kroky | Očakávaný výsledok | Platforma |
|---|---|---|---|---|---|
| TC-01 | Spustenie | čisté zariadenie | 1. spustiť hru | zobrazí sa úvodná obrazovka do 10 s | WebGL, Android |
| TC-02 | Jazyk | hra spustená | 1. prepnúť na EN | všetky texty sú v angličtine | všetky |
| TC-M08-01 | Overenie | nová situácia | Otvoriť chat → Over iným kanálom → varovať spolužiakov → prejsť na posledný záber | Účet je chránený a výsledok vysvetlí, prečo správa na známe číslo odhalila podvod | Windows |
| TC-M08-02 | Nahlásenie | nová situácia | Overiť kontakt cez SMS → nahlásiť a zablokovať | Výsledok zobrazí potvrdenie nahlásenia | Windows |
| TC-M08-03 | Nátlak | nová situácia | Dvakrát odmietnuť poslať kód → prejsť na posledný záber | Po prvej voľbe príde ďalšia správa. Výsledok vysvetlí ochranu účtu a možnosť overiť kontakt známym číslom | Windows |
| TC-M08-04 | Odoslanie | nová situácia | Poslať kód → Aj tak pokračovať | Zobrazí sa prevzatie účtu a sekcia s dôsledkami | Windows |
| TC-M08-05 | Pokračovanie po príbehu | zobrazený výsledok | Prejsť tri scény → dokončiť karty → Pokračovať na tréning → Otvoriť Prípady | Hra vedie do tréningu a potom do Prípadov. Po návrate do chatu je ďalším krokom tréning. | Windows |
| TC-M08-06 | Nastavenia | domovská plocha | Prepnúť na EN, vypnúť zvuk a vrátiť sa do hry | Menu, rozhodnutia aj výsledok sú v angličtine. Voľby zvuku a jazyka pretrvajú po opätovnom spustení | Windows |
| TC-M08-08 | Návrat z potvrdenia | odomknutý Snapchat, nová situácia | Poslať kód → Späť → odmietnuť → pri nátlaku poslať kód → Späť | Prvý návrat ukáže pôvodnú žiadosť. Druhý ukáže nátlak a dovolí odmietnuť druhýkrát. | Windows |
| TC-M09-01 | Pravá a falošná galéria | otvorené Prípady | Zobraziť pozvánku, porovnať doménu, zvoliť verdikt a dôkaz. Použiť Nová správa, kým nepríde opačný variant. | Správny verdikt s dôkazom dá 100 bodov. Tipnutie bez kontroly najviac 30 bodov. Chybný verdikt dá 0 a zobrazí konkrétnu stopu. | Windows, WebGL |
| TC-M10-01 | Hlasovka | otvorený prípad M10 | Prehrať → skryť titulky → obnoviť titulky → pauza → obnoviť → minimalizovať okno → obnoviť → napísať na pôvodné číslo | Ukáže sa text práve prehrávanej časti. Minimalizácia pozastaví zvuk. Pôvodný kontakt príde s potvrdením alebo odmietnutím. | Windows, WebGL |
| TC-M11-01 | AI profil | otvorený prípad M11 | Prezradiť meno a školu, overiť pri otázke na tréning, nahlásiť. Zopakovať bez prezradenia. | Ochrana údajov je 50 a overenie 100. Pokus bez prezradenia dá fajku. História prezradených údajov zostane. | Windows, WebGL |
| TC-M12-01 | Školský oznam | otvorený prípad M12 | Porovnať príspevok s aktuálnym školským oznamom. Preposlať alebo nahlásiť. Skúsiť druhý variant. | Nahlásenie správneho oznamu má iný následok než nahlásenie fámy. | Windows, WebGL |
| TC-M18-01 | Export | vyhodnotený prípad | Otvoriť Tvoju STOPU a uložiť súbor. Otvoriť Triedny súhrn a vybrať súbor. | Export obsahuje len udelené body s ID kategórií 2 až 5. Súhrn ukáže priemer a počet platných súborov. | Windows, WebGL |
| TC-M05-01 | Pred a po | WebGL cez HTTP | Zmerať prehliadač, zmeniť veľkosť okna, zmerať znova | Porovnanie vyznačí zmenu veľkosti. Merané údaje nie sú v exporte. | WebGL |

| TC-IZBA-01 | Kamera | spustiť STOPU, kliknúť na Začať hru | Kliknúť na biele svetlo, potom na telefón, použiť Späť do izby a kliknúť na notebook | Kamera plynulo prejde k obom zariadeniam a otvorí ich domovskú plochu | Windows |
| TC-IZBA-02 | Predmety | otvorená izba | Dvakrát prepnúť okno, dvere, závesy a lampu. Kliknúť na posteľ a prebudiť sa | Predmety sa zmenia a vrátia do pôvodného stavu. Po zobudení je dostupná tá istá izba | Windows |
| TC-M13-01 | Lupa na odkaz | otvorený tréning | Skontrolovať štyri odkazy. Pri podvrhoch vybrať, že vedú inam | Zobrazí sa skutočný hostiteľ, spätná väzba a pri správnych voľbách výsledok 4/4 | Windows |
| TC-M16-01 | Hra s heslom | otvorený tréning | Potvrdiť fiktívnu frázu, zopakovať ju s preklepom a potom presne | Prvý vstup je skrytý, druhé pole prázdne. Preklep zobrazí výzvu na opravu. Hodnotenie pribudne až po presnom zopakovaní | Windows |
| TC-M16-02 | Cutscéna hesla | otvorená hra s heslom | Zopakovať slabú frázu. Pozrieť záber na miestnosť, ruky a monitor. Prehrať scénu znova, pozastaviť cez Escape a potom preskočiť. Zopakovať silnú frázu | Monitor odhalí presnú slabú frázu až v poslednom zábere. Pauza zastaví obraz aj zvuk. Preskočenie vráti hráča na výsledok. Silná fráza pridá fajku v tréningu | Windows |
| TC-M16-03 | Posed v cutscéne | lokálny model cyberpunkovej postavy | Zopakovať slabú frázu a skontrolovať úvodný záber | Postava má nohy pri podlahe a sedí na sedáku. Odev neprechádza cez sedák, operadlo ani stôl. Stôl, monitor a klávesnica sú primerané postave | Windows |
| TC-M16-04 | Písanie v cutscéne | lokálny model cyberpunkovej postavy | Zopakovať slabú frázu a pozrieť detail klávesnice | Ruky sa striedajú a posúvajú. Ohyb prsta, pohyb klávesu a klik sú zosúladené | Windows |
| TC-M15-01 | Karty ochrany | otvorený tréning | Otvoriť karty, vybrať nesprávnu odpoveď, skúsiť znova a prejsť správnymi voľbami | Nesprávna odpoveď zobrazí krátku radu a opakovanie. Správne odpovede odomknú ďalšie obrázkové karty | Windows |

| TC-IZBA-03 | Návrat na bod | hráč sa presunul aspoň raz | Kliknúť na O bod späť | Kamera sa vráti na predchádzajúce miesto a obnoví jeho smer pohľadu | Windows |
| TC-IZBA-04 | Notebook | otvorená izba | Otvoriť notebook → Štart → Správy → − → Správy v paneli → × | Appka sa otvorí, minimalizuje, obnoví a zavrie. Domovská plocha ostáva dostupná | Windows |
| TC-MENU-01 | Začiatok a pauza | spustiť hru | Otvoriť Nastavenia, zmeniť jazyk, spustiť hru, v rozbehnutom chate stlačiť Escape, znovu Escape | Jazyk sa prepne, hra začne v izbe, pauza zablokuje kliky do chatu a návrat zachová vetvu | Windows |
| TC-MENU-02 | Ukončenie | notebook, telefón alebo izba | Menu → Ukončiť hru | Windows prehrávač sa zavrie bez navigácie cez notebook | Windows |
| TC-M15-02 | Hra bez prehliadača | otvorené karty ochrany | Prejsť karty na telefóne a notebooku | Všetky rady a voľby sú dostupné v hre. Tlačidlo na otvorenie zdroja sa nezobrazuje | Windows, Android, WebGL |
| TC-TRÉNING-01 | Dokončenie | nová hra | Prejsť 4 odkazy, úspešne zopakovať silnú frázu a vyriešiť 4 karty. Otvoriť tréning na notebooku a potom spustiť novú hru | Po každej úlohe sa zobrazí jej fajka. Notebook ukáže rovnaké fajky. Nová hra ich vymaže | Windows |
| TC-WIN-01 | Prvé spustenie | nový Windows balík z Releases, štandardný účet | Rozbaliť ZIP, dvojklik na STOPA.exe, zavrieť cez menu, znovu spustiť | Štart bez výzvy na účet správcu. Pri blokovaní zaznamenať presnú hlášku, verziu Windows a spôsob spustenia | Windows |
| TC-IZBA-05 | Lokálne modely | lokálne modely v `StopaPrivate` | Pozrieť stôl a posteľ, kliknúť na ASUS, iPhone a posteľ | Vidno ASUS, iPhone, knihy a posteľ zo SketchUpu. Funguje desktop, obrazovka telefónu a spánok | Windows |
| TC-IZBA-06 | Skriňa | lokálna skriňa v `StopaPrivate` | Stlačiť 5 alebo Skriňa, kliknúť na dvere, kliknúť na otvorené dvere | Kamera sa presunie ku skrini. Tri dvere sa otočia na pántoch a zavrú do pôvodnej polohy | Windows |
| TC-PIN-01 | Odtlačky a lampa | nová hra, lampa vypnutá | Kliknúť na Tomášov telefón a zo zámky prejsť na klávesnicu PIN. Pozrieť klávesy. Nabehnúť myšou na lampu, zapnúť ju a znova pozrieť klávesy. Lampu vypnúť | Na klávesoch 1, 9, 0, 4 sú odtlačky jemne viditeľné, pri zapnutej lampe zreteľné. Nad lampou sa zobrazí „Lampa“. Pri vypnutej lampe je izba tmavšia. Na telefóne ani v izbe nie je textová nápoveda | Windows |
| TC-PIN-03 | Stmavnutie displeja a pohľadnica | nová hra, lampa vypnutá | Nechať telefón na klávesnici PIN 20 s bez dotyku, potom ťuknúť na displej. Kliknúť na pohľadnicu na stole pri priblíženom telefóne, kliknúť na náhľad a zadať PIN pri otvorenom náhľade | Displej stmavne a odtlačky sú zreteľné aj bez lampy. Ťuknutie displej rozsvieti a nezadá číslicu. Náhľad pohľadnice je vľavo od telefónu a nezakrýva klávesnicu. Klik ho otočí medzi prednou stranou a zadnou stranou s dátumom 19. 4. 2026. PIN sa dá zadať aj s otvoreným náhľadom | Windows |
| TC-PIN-02 | Odomknutie a čakanie | nová hra | Zadať päťkrát chybný PIN. Skúsiť písať počas čakania. Po 30 s zadať 1904. Dohrať ráno a otvoriť debrief. Použiť Nová hra | Každý chybný PIN zobrazí „Nesprávny PIN“ so zatrasením, overenie prebehne po 4. číslici bez OK. Po 5. pokuse je klávesnica 30 s zablokovaná. 1904 otvorí plochu. Debrief uvedie počet pokusov. Po Novej hre je telefón znova zamknutý | Windows |
| TC-PIN-04 | Meranie pri teste s deťmi: odomknutie telefónu | nová hra, stopky, pozorovateľ do hry nezasahuje | Spustiť stopky pri zobrazení izby. Nechať žiaka hrať bez rád až po plochu Tomášovho telefónu. Zastaviť stopky pri odomknutí. Zapísať, či žiak zapol lampu (áno / nie, prípadne kedy) a či otvoril pohľadnicu | Zaznamenaný čas od začiatku po odomknutie telefónu (mm:ss), údaj o lampe a o pohľadnici. Cieľ: do 3 min, hranica 5 min. Ak väčšina žiakov prekročí 5 min, je to podnet na úpravu dizajnu, nie chyba hry (R34) | Windows |
| TC-M08-07 | Animované dôsledky | odomknutý Snapchat | Poslať kód, potvrdiť a prejsť tri scény tlačidlom Ďalšia scéna | Kód sa presunie, účet prevezme podvodník a správy sa rozletia. Posledná scéna ponúkne karty ochrany. | Windows |

### Regresia po pilotnom testovaní

| ID | Kroky | Očakávaný výsledok |
|---|---|---|
| TC-T01-01 | Nová hra → izba → telefón → M08 do konca → domov | Izba a obe zariadenia ukazujú cieľ. Misia vedie najprv k výsledku a kartám, potom k tréningu odkazov a Prípadom. |
| TC-T03-01 | Otvoriť Prípady, potvrdiť pravidlá, použiť ?, reštartovať | Pravidlá sa dajú znovu otvoriť a potvrdenie prežije reštart. M10 ukáže otázku nad prehrávačom. |
| TC-T04-01 | Verdikt pred overením → Overiť teraz → správny verdikt a dôkaz | Pred overením hra ponúkne dva zrozumiteľné kroky. Správny doložený verdikt má 100 bodov. |
| TC-T04-02 | Správny verdikt → Rozhodnúť bez dôkazu | 30 bodov s vysvetlením, že hráč správu neoveril. |
| TC-T04-03 | Po overení zvoliť dôkaz proti verdiktu → Zmeniť rozhodnutie | Hra zobrazí rozpor a vráti hráča k dôkazu. |
| TC-T04-04 | Pri správnom verdikte s nesprávnym dôkazom potvrdiť Ponechať | 30 bodov s vysvetlením nesprávneho dôkazu. |
| TC-T06-01 | V Prípadoch dokončiť výsledok a opakovane použiť Nová správa | Nový pokus je označený. Variant sa môže zopakovať a aktuálny sa pri uložení nemení. |
| TC-T07-01 | Odmietnuť potrebný fotoaparát alebo odstrániť polohu z fotky bez GPS | 50 bodov, vysvetlený neutrálny výsledok bez novej fajky. |
| TC-T08-01 | Prepnúť EN, otvoriť S01 na telefóne a notebooku, overiť, dokončiť | Vidno názov School Fair app aj účel prístupu. Úvod, overenie a výsledok sa zmestia. |
| TC-T09-01 | Otvoriť Úlohy v izbe na telefóne → zatiahnuť závesy v izbe → otvoriť telefón | Hra pokračuje v úlohe a skúšobný hovor je dostupný. |
| TC-T10-01 | V M11 prezradiť dva údaje, zavrieť a spustiť hru, overiť Nika | Prepis a oba údaje pretrvajú. Ochrana údajov 50, overenie 100. |
| TC-T11-01 | Prezradiť údaje v M08, M09, S01, S02 a M11 → otvoriť prehľad → reštart → Nová hra | Prehľad ukáže typy únikov, pôvod a dôsledok. Reštart ich zachová, Nová hra vymaže. |
| TC-T12-01 | Otvoriť report z plochy telefónu aj panela notebooku | Názvy zodpovedajú hrám. Pri každej úlohe vidno body alebo stav Nehrané. |
