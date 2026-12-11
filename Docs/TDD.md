# TDD – Technical Design Document: STOPA

**Pracovná verzia** · **3. 12. 2026** · **Tím STOPA**

## 1. Vývojové prostredie
- Unity 6.3 LTS · 6000.3.29f1.
- URP 17.3.0, uGUI, TextMeshPro a Unity Input System.
- Git, Git LFS a GitHub.

## 2. Cieľové platformy
| Platforma | Min. požiadavky | Poznámky |
|---|---|---|
| Windows | Windows prehrávač | Lokálny JSON v priečinku dát aplikácie. |
| WebGL | Prehliadač s WebGL 2 | Kompresia vypnutá pri zostavení cez STOPA/Build WebGL. |
| Android | Cieľová platforma | APK a sken zariadenia čakajú na overenie. |

## 3. Architektúra
<!-- scény, hlavné skripty/manažéri, tok dát; ideálne diagram -->

### Vetvenie a akčný engine scenárov (M06)

Engine v `ScenarioDefinition.cs` podporuje dve dátové schémy bez zásahu do C# kódu pri úprave obsahu:

1. **Akčná schéma `stopa-actions-v1`** (používajú `Resources/StopaScenarios/m08.json` a `Resources/StopaCases/m09.json`, `m10.json`, `m12.json`, `s01.json`, `s02.json`):
   - `schema`: `"stopa-actions-v1"`, `id`, `indicator` (ID ukazovateľa kyberindexu), `maxPoints`.
   - `initialEvents`: počiatočné a časované udalosti pri štarte scenára (`delaySeconds`, `kind`, `channel`, `app`, `textKey`).
   - `actions`: zoznam reálnych akcií v telefóne (`id`, `channel`, `kind`, `labelKey`, voliteľne `replyKey`, `leak`, `graded`, `endsScenario`, `delayedEvents`).
   - `scoring`: usporiadané pravidlá (prvé zhodné platí) s podmienkami `legitimate` (voliteľné), `whenAll`, `whenAny`, `whenNone`, výslednými `points`, `score` (0–100), `ending`, `evidenceKey` (dôkaz do reportu) a 3-časťovým `debrief` (`didKey`, `causedKey`, `protectKey`).
   - `ActionScenarioDefinition.Parse` validuje unikátnosť akcií, odkazy na akcie v pravidlách bodovania a prítomnosť kľúčov debriefu.
   - `ActionScenarioRun` zaznamenáva poradie akcií (`Evidence`), riadi oneskorené udalosti (`Tick`, `FlushPending`), vyhodnocuje `scoring` až na konci a serializuje celý stav do `Stopa.Progress.v1`.
2. **Grafová schéma uzlov** (`ScenarioDefinition` / `ScenarioRun`, používa `Resources/StopaCases/m11.json`):
   - Uzol má `id`, `view`, `choices` (s voliteľnými `leaks`) alebo `ending`.

`M08Run` obaľuje `ActionScenarioRun` pre scenár M08 vrátane chat vlákien (Dominik + nehodnotená Mama), skopírovania kódu v SMS, hovoru cez Kontakty a oneskorených bezpečnostných notifikácií. Obe zariadenia (telefón aj notebook) zdieľajú rozohrané situácie, dôkazy aj zhrnutia.

### Uloženie postupu (S13)

`Stopa.Progress.v1` v `PlayerPrefs` obsahuje uzly scenárov, varianty, fajky, skóre a rozrobenú Lupu na odkaz. Pri načítaní hra kontroluje ID uzlov a rozsahy skóre. Tréningové frázy, údaje zo skenu a ukážkové súradnice sa do uloženia postupu nezapisujú.

Stav izby uchováva zatiahnutie závesov a prezretie dvoch predmetov v skrini. Dokončenie oboch úloh sa zapisuje medzi úlohy tréningu. Simulovaný hovor používa kameru v scéne a textúru s náhľadom okna z 3D izby.

Hra odvodzuje stav odznakov z fajok prípadov a dokončených tréningov. Nastavenia `Stopa.Music`, `Stopa.Sound` a `Stopa.ReducedMotion` sú samostatné hodnoty v `PlayerPrefs` a pretrvajú aj po novej hre.

## 4. Použité balíčky a knižnice
| Balíček | Verzia | Na čo |
|---|---|---|
| Unity Input System | 1.20.1 | Vstup z klávesnice, myši a dotyku |
| Newtonsoft.Json | 3.2.2 (Unity balíček) | Lokalizácia, validácia scenárov a export |
| glTFast | 6.16.0 | Import modelov GLB |

## 5. Lokalizácia (SK/EN)
Texty a titulky sú v `Assets/_Stopa/Localization/sk.json` a `en.json`. Jazyk sa vyberá v nastaveniach. Hlasovka sa podľa jazyka skladá z troch častí. Každá časť ovláda príslušný titulok.

## 6. Dáta a telemetria
Export JSON `stopa-class-v1` nesie objekt `indicators`. Kľúč je ID ukazovateľa kategórie 2 až 5. Hodnota je celé skóre 0 až 100. Príklad `{"schema":"stopa-class-v1","indicators":{"2.1":100,"4.1":75}}`. Chýbajúci ukazovateľ je bez merania. Export sprístupňuje iba vyhodnotené výsledky, bez vstupu z heslového tréningu a bez surových údajov prehliadača.

| ID | Zdroj pracovného bodovania |
|---|---|
| 2.1 | 2FA, výsledok scenára M08 |
| 2.2 | Hra s heslom, sila zopakovanej frázy |
| 2.3 | Hlasovka, výsledok scenára M10 |
| 3.1 | M11, 25 bodov dole za každý zo štyroch prezradených skúšobných údajov |
| 3.2 | Rozhodnutie podľa povolenia a otvorenej funkcie S01 |
| 3.3 | Rozhodnutie podľa polohy v detailoch fotky S02 |
| 4.1 | Falošné prihlásenie, výsledok scenára M09 |
| 4.2 | Podiel správnych odpovedí v Lupe na odkaz |
| 5.1 | M11, 100 bodov za overenie profilu, 0 bez overenia |
| 5.2 | Preverenie AI fotky M12 |

Skóre kategórie je priemer vyhodnotených ukazovateľov. Index je priemer vyhodnotených kategórií. Pri opakovaní platí posledný dokončený pokus. Odporúčania vyberajú najviac tri kategórie so stratou bodov, pri rovnosti v poradí kategórií.

Vetvy M11 označujú skúšobné odovzdanie údaja pomocou `leaks` v JSON. Stav odlišuje zdieľanie v aktuálnom rozhovore od histórie ôsmich typov únikov. História slúži pre obrazovku s dôsledkami a zostáva v lokálnom uložení. Export pre triedu obsahuje iba skóre.

## 7. Optimalizácia

Šesť ilustrácií používa dve spoločné textúry. Scenár sa načíta pri prvom otvorení prípadu alebo obnovení jeho uloženého stavu. Hlasovky sa načítavajú až pri prehratí. Pauza a minimalizácia zastavia prehrávanie.

## 8. Build a nasadenie
1. V Editore spustiť **STOPA → Build WebGL**. Výstup je predvolene `Builds/WebGL`. V dávkovom režime použiť `-buildTarget WebGL -executeMethod Stopa.Editor.StopaWebBuild.Build`.
2. WebGL výstup otestovať cez HTTP. V appke Prípady spustiť sken, zmeniť okno prehliadača, zopakovať meranie a stiahnuť anonymný report.
3. Android APK zostaviť po pridaní Android Build Support a overiť na reálnom zariadení.

## 9. Známe obmedzenia

Samostatná tímová tabuľka ukazovateľov a maxím kyberindexu nie je v repozitári. Bodovanie nových ukazovateľov je pracovné. Zhoda s finálnou tabuľkou vyžaduje kontrolu tímu.
