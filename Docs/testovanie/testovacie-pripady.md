# Testovacie prípady

| ID | Oblasť | Predpoklad | Kroky | Očakávaný výsledok | Platforma |
|---|---|---|---|---|---|
| TC-01 | Spustenie | čisté zariadenie | 1. spustiť hru | zobrazí sa úvodná obrazovka do 10 s | WebGL, Android |
| TC-02 | Jazyk | hra spustená | 1. prepnúť na EN | všetky texty sú v angličtine | všetky |
| TC-M08-01 | Overenie | nová situácia | Otvoriť chat → Over iným kanálom → varovať spolužiakov | Účet je chránený, kontakt overený, zobrazí sa reakcia spolužiačky | Windows |
| TC-M08-02 | Nahlásenie | nová situácia | Overiť kontakt cez SMS → nahlásiť a zablokovať | Výsledok zobrazí potvrdenie nahlásenia | Windows |
| TC-M08-03 | Nátlak | nová situácia | Dvakrát odmietnuť poslať kód | Po prvej voľbe príde ďalšia správa. Po druhej je účet chránený a kontakt neoverený | Windows |
| TC-M08-04 | Odoslanie | nová situácia | Poslať kód → Aj tak pokračovať | Zobrazí sa prevzatie účtu a sekcia s dôsledkami | Windows |
| TC-M08-05 | Obnovenie hry | zobrazený výsledok | Prejsť tri scény → otvoriť karty → vrátiť sa → Hrať odznova | Karty a výsledok sú dostupné. Scenár začína prvou správou a bez starých rozhodnutí | Windows |
| TC-M08-06 | Nastavenia | domovská plocha | Prepnúť na EN, vypnúť zvuk a vrátiť sa do hry | Menu, rozhodnutia aj výsledok sú v angličtine. Voľby zvuku a jazyka pretrvajú po opätovnom spustení | Windows |
| TC-M08-08 | Návrat z potvrdenia | odomknutý Bodkruh, nová situácia | Poslať kód → Späť → odmietnuť → pri nátlaku poslať kód → Späť | Prvý návrat ukáže pôvodnú žiadosť. Druhý ukáže nátlak a dovolí odmietnuť druhýkrát. | Windows |
| TC-M09-01 | Pravá a falošná galéria | otvorené Prípady | Zobraziť pozvánku, porovnať doménu, zvoliť verdikt a konkrétny dôkaz. Zopakovať s opačným variantom. | Pravosť závisí od domény. Pri správnom verdikte aj dôkaze 100 bodov. Tipnutie bez kontroly najviac 30 bodov. Chybné nahlásenie pravej správy dá 0. | Windows, WebGL |
| TC-M10-01 | Hlasovka | otvorený prípad M10 | Prehrať → skryť titulky → obnoviť titulky → pauza → obnoviť → minimalizovať okno → obnoviť → napísať na pôvodné číslo | Ukáže sa text práve prehrávanej časti. Minimalizácia pozastaví zvuk. Pôvodný kontakt príde s potvrdením alebo odmietnutím. | Windows, WebGL |
| TC-M11-01 | AI profil | otvorený prípad M11 | Spýtať sa na miesto, porovnať odpoveď s posledným stretnutím a zvoliť verdikt. Skúsiť ďalšiu správu. | Pravý profil pozná dohodnuté miesto. Falošný ho nevie potvrdiť. | Windows, WebGL |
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
| TC-PIN-01 | Otočenie telefónu | nová hra | Otvoriť Bodkruh, kliknúť na Otočiť, v 3D pohľade telefón otočiť ťahom pri podržaní pravého tlačidla a prečítať lístok. Použiť Displej a zadať PIN | PIN je čitateľný na zadnej strane 3D modelu. Po správnom PIN sa otvorí Dominikov chat | Windows |
| TC-PIN-03 | Písanie pri otvorenom telefóne | hra s heslom na telefóne | Napísať písmeno R do poľa. Kliknúť na Otočiť a stlačiť R znovu. Kliknúť na Displej | R sa zapíše do hesla a pohľad zostane otvorený. Otočiť a Displej prepínajú pohľad. Pôvodný vstup sa po návrate zachová | Windows |
| TC-PIN-02 | Odomknutie | nová hra | Skúsiť PIN bez prezretia lístka a potom zadať zlý PIN. Zadať správny PIN po prezretí lístka. Znovu otvoriť appku a potom zvoliť Nová hra | Prvé dva pokusy sa odmietnu. Po úspechu zostane appka odomknutá aj po opätovnom spustení. Voľba Nová hra znovu aktivuje PIN | Windows |
| TC-M08-07 | Animované dôsledky | odomknutý Bodkruh | Poslať kód, potvrdiť, prejsť všetky tri scény, potom Prehrať animáciu | Kód sa presunie, účet prevezme podvodník a správy sa rozletia. Prehratie začne opäť prvou scénou | Windows |
