# GDD – Game Design Document: STOPA

**Verzia:** 0.1 · **Dátum:** · **Autori:**

## 1. Zmysel a filozofia hry
<!-- Čo má žiak po hre vedieť / urobiť inak. Prečo hra, nie kvíz. -->

## 2. Cieľová skupina a väzba na ŠVP
- Ročník: 8. ročník ZŠ, gymnázium
- Predmet: informatika
- Obsahový a výkonový štandard: <!-- doplniť konkrétne body z inovovaného ŠVP -->
- Použitie: vyučovacia hodina, dĺžka hrania: <!-- min -->

## 3. Platformy a jazyky
WebGL, Android (APK) · SK, EN

## 4. Ako hra funguje (prehľad)
<!-- Priebeh jednej hry od spustenia po výsledok. -->

### Hrateľný prototyp M08 – Kód od kamaráta

Na domovskej ploche simulovaného telefónu hráč otvorí Bodkruh (EN DotLoop), SMS, tréning alebo nastavenia. V chate môže poslať fiktívny kód, odmietnuť alebo si správu overiť na známom čísle. Odmietnutie vyvolá ďalšiu správu s časovým nátlakom. Pri odoslaní sa zobrazí potvrdzujúce upozornenie s možnosťou overenia. Po overení hráč vyberie medzi varovaním spolužiakov a nahlásením účtu.

Výsledok ukáže dôsledok v troch animovaných scénach. Pri poslaní kódu sa kód presunie k podvodníkovi, ten prevezme účet a z účtu odchádzajú ďalšie správy. Ostatné vetvy ukazujú ochranu účtu, varovanie spolužiakov alebo nahlásenie. Hráč si určuje tempo a môže si scénu prehrať znova, prejsť na karty ochrany alebo zopakovať príbeh. Rozhodnutia zostávajú v pamäti aktuálneho hrania.

### Interaktívna izba a tréning

Hra začína hlavným menu s voľbami Začať hru, Nastavenia a Ukončiť hru. Na WebGL sa z pauzy dá prejsť do hlavného menu. Po štarte sa hráč ocitne v izbe. Biele svetlá a klávesy 1–4 presúvajú hráča medzi dverami, stolom, oknom a posteľou. Tlačidlo O bod späť a Backspace vracajú hráča na predchádzajúce miesto. Pravým tlačidlom myši sa dá rozhliadnuť.

Telefón má stavový riadok, upozornenie na Dominikovu správu a štyri appky v spodnej lište. Notebook sa otvára na pracovnej ploche. Ikony, panel úloh a ponuka Štart otvárajú appky vo vlastnom okne. Tlačidlo − okno skryje a jeho ikona v paneli úloh ho obnoví. Tlačidlo × okno zavrie. Obe zariadenia zdieľajú rozhodnutia a výsledky.

Bodkruh pri prvom otvorení pýta herný PIN. Tlačidlo Otočiť zobrazí zadnú stranu s ručne písaným lístkom. V 3D pohľade môže hráč telefón otáčať ťahom pri podržaní pravého tlačidla. Tlačidlom Displej sa vráti k zadaniu PIN-u. Po správnom zadaní sa uloží stav odomknutia pre telefón aj notebook. Voľba Nová hra v menu odomknutie vymaže.

Escape alebo tlačidlo Menu otvára pauzu aj v appkách a počas spánku. Pokračovať obnoví rovnakú hernú situáciu. Tlačidlo Späť do izby zavrie zariadenie. F11 prepína režim obrazovky vo Windows.

M13 – Lupa na odkaz: hráč preskúma štyri fiktívne odkazy, rozlíši očakávanú doménu a získa vysvetlenie aj výsledné skóre. Adresy z príkladov zostávajú v hre.

M16 – Hra s heslom: hráč vymyslí frázu, potvrdí ju a zapíše ju znova spamäti. Hra vyhodnotí silu až pri zhode. Silná fráza dokončí úlohu. Slabá fráza spustí 3D scénu. Kamera príde k postave v kapucni, prestrihne na ruky a potom na monitor so zadanou skúšobnou frázou. Scénu možno preskočiť alebo prehrať znova. Vstup sa spracuje iba v pamäti a odchod ho vymaže.

M15 – Karty ochrany: každá karta ukáže ilustráciu, situáciu a dve voľby. Po odpovedi sa prehrá krátka reakcia s jednou radou. Hráč skúša ochranu kódov, overovanie kontaktov a podľa režimu aj obnovu účtu, odkazy a heslá. Karty sa celé prejdú v hre. Fajky pri dokončených tréningoch zdieľa telefón a notebook. Zostanú uložené do voľby Nová hra.

## 5. Herné mechaniky
### 5.1 Hlavná (core) mechanika
### 5.2 Vedľajšie mechaniky
### 5.3 Zvyšovanie náročnosti

## 6. Príbeh a dejová línia
<!-- Hlavná postava, pomocník (helper), nepriateľ (enemy), vetvenie deja. -->

## 7. Herné prostredie a lokácie

## 8. Ovládanie a UI tok
<!-- Zoznam obrazoviek a prechody medzi nimi. -->

## 9. Telemetria a súkromie
Údaje zostávajú iba v zariadení (lokálny anonymný export), nič sa neodosiela, výsledky vidí iba žiak.
<!-- Čo presne sa zaznamenáva a v akom formáte. -->

## 10. Rozsah (MoSCoW)
[Stav požiadaviek z MoSCoW v2](MoSCoW-stav.md)
