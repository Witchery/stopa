# Testovacie prípady

| ID | Oblasť | Predpoklad | Kroky | Očakávaný výsledok | Platforma |
|---|---|---|---|---|---|
| TC-01 | Spustenie | čisté zariadenie | 1. spustiť hru | zobrazí sa úvodná obrazovka do 10 s | WebGL, Android |
| TC-02 | Jazyk | hra spustená | 1. prepnúť na EN | všetky texty sú v angličtine | všetky |
| TC-M08-01 | Overenie | nová situácia | Otvoriť chat → Over iným kanálom → varovať spolužiakov | Účet je chránený, kontakt overený, zobrazí sa reakcia spolužiačky | Windows |
| TC-M08-02 | Nahlásenie | nová situácia | Overiť kontakt cez SMS → nahlásiť a zablokovať | Výsledok zobrazí potvrdenie nahlásenia | Windows |
| TC-M08-03 | Nátlak | nová situácia | Dvakrát odmietnuť poslať kód | Po prvej voľbe príde ďalšia správa. Po druhej je účet chránený a kontakt neoverený | Windows |
| TC-M08-04 | Odoslanie | nová situácia | Poslať kód → Aj tak pokračovať | Zobrazí sa prevzatie účtu a sekcia s dôsledkami | Windows |
| TC-M08-05 | Obnovenie hry | zobrazený výsledok | Otvoriť kartu ochrany → vrátiť sa → Hrať odznova | Karta a výsledok sú dostupné. Nová hra začína prvou správou a bez starých rozhodnutí | Windows |
| TC-M08-06 | Nastavenia | domovská plocha | Prepnúť na EN, vypnúť zvuk a vrátiť sa do hry | Menu, rozhodnutia aj výsledok sú v angličtine. Voľby zvuku a jazyka pretrvajú po opätovnom spustení | Windows |

| TC-IZBA-01 | Kamera | spustiť STOPU | Kliknúť na biele svetlo, potom na telefón, vrátiť sa cez Escape a kliknúť na notebook | Kamera plynulo prejde k obom zariadeniam a otvorí domov alebo tréning | Windows |
| TC-IZBA-02 | Predmety | otvorená izba | Dvakrát prepnúť okno, dvere, závesy a lampu. Kliknúť na posteľ a prebudiť sa | Predmety sa zmenia a vrátia do pôvodného stavu. Po zobudení je dostupná tá istá izba | Windows |
| TC-M13-01 | Lupa na odkaz | otvorený tréning | Skontrolovať štyri odkazy. Pri podvrhoch vybrať, že vedú inam | Zobrazí sa skutočný hostiteľ, spätná väzba a pri správnych voľbách výsledok 4/4 | Windows |
| TC-M16-01 | Sila hesla | otvorený tréning | Vyskúšať tri ukážky, napísať vlastný fiktívny text a pole vymazať | Ukážky zobrazia slabú, strednú a silnejšiu frázu. Vstup je skrytý a po vymazaní sa zobrazí stav bez zadania | Windows |
| TC-M15-01 | Karty ochrany | otvorený tréning | Otvoriť karty a posunúť sa nadol | Dostupné sú rady o kódoch, odkazoch a heslách | Windows |

| TC-IZBA-03 | Návrat na bod | hráč sa presunul aspoň raz | Kliknúť na O bod späť | Kamera sa vráti na predchádzajúce miesto a obnoví jeho smer pohľadu | Windows |
| TC-IZBA-04 | Notebook | otvorená izba | Otvoriť notebook a vybrať Správy | Zobrazí sa široká pracovná plocha s bočnou navigáciou a spoločným herným stavom | Windows |