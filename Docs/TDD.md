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

## 10. Architektúra v0.7.0

> Kontrola oproti kódu vetvy `feature/platformy` zo 17. 12. 2026. Pôvodný návrh podľa R36 zostavil Claude Code. Rozsah opisujú [špecifikácia telefónu](v070/spec-v070.md) a [zadanie notebooku](v070/notebook/README.md). Neimplementované návrhy sú označené samostatne.

### 10.1 Komponenty a súbory

Celé UI je naďalej uGUI postavené v kóde. `StopaPhone` je jedna `partial` trieda (`MonoBehaviour`) rozdelená do súborov podľa oblasti, `StopaRoom` ovláda 3D izbu a HUD. Cesty sú relatívne k `Unity/Assets/_Stopa/`.

| Oblasť | Súbory | Čo v0.7.0 zmenila alebo pridala | Tiket |
| --- | --- | --- | --- |
| Telefón, navigácia stránok | `Scripts/StopaPhone.cs` | `enum Page` a `Show(page)` prestavia stránku pod displejom. Pribudli zámka, plocha s 8 ikonami, zoznam konverzácií, konverzácie s Kikou a Basketom, skutočný čas a zdroj času scenára | T01, T03, T04 |
| Android vrstva | `Scripts/StopaPhone.Android.cs` (nový) | zoznam vlákien `ChatThreads`, odznaky neprečítaných, banner s frontou, notifikačná lišta, „píše…“, textové pole (`TMP_InputField`), hovory cez Kontakty, animácie otvorenia appky a gestá späť a domov | T03–T08, T10, T11 |
| Zámka a PIN | `Scripts/PhonePin.cs`, `Scripts/StopaPhone.Pin.cs` | PIN `1904`, overenie po 4. číslici, 30 s čakanie po 5 zlých pokusoch. Odomknutie je iba v pamäti. Vrstva skla nad displejom s odtlačkami (25 % / 100 % pri lampe), stmavnutie displeja po 20 s bez dotyku | T09, R32 |
| Vzhľad | `Scripts/StopaPhone.Layout.cs`, `Art/Resources/Roboto-*.ttf`, `Art/Resources/MaterialSymbolsRounded-Regular.ttf` | stavový riadok a gestová lišta Androidu, písmo Roboto, ikony Material Symbols | T03 |
| Izba a HUD | `Scripts/StopaRoom.cs`, `StopaRoom.Hud.cs`, `StopaRoom.Models.cs`, `StopaRoom.Clues.cs`, `StopaRoom.Inspect.cs` | lampa na začiatku vypnutá a tmavšia izba bez nej, pohľadnica na stole s 2D náhľadom (otáča sa, vedľa priblíženého telefónu), HUD s *Pokračovať na popoludnie* a *Tvoja STOPA*, šírka HUD podľa textu tlačidiel. Lístok s PIN-om a otáčanie telefónu sú odstránené | T02, T09 |
| Debrief | `Scripts/StopaPhone.Activities.cs` | panel cez celú obrazovku nad izbou s 3 časťami, textom žiaka ako dôkazom a odsekom k PIN-u | T02, T08, T09 |
| Notebook | `Scripts/StopaPhone.Laptop.cs`, `StopaPhone.Mail.cs`, `StopaPhone.Browser.cs`, `InboxDecisions.cs` | Plocha, Pošta, Prehliadač, pracovný panel, Tréning, Prípady, report a Nastavenia. Odkazy aj povolenia sú simulované. | M09, M13, S01 |
| Scenár M08 | `Scripts/M08Run.cs`, `Scripts/ScenarioDefinition.cs`, `Resources/StopaScenarios/m08.json` | celé správanie M08 v dátach, nové voliteľné polia schémy (10.3), akcia `message` (10.4) | T07, T08 |
| Texty | `Localization/sk.json`, `Localization/en.json` | nové kľúče s predponou `live.` | všetky |
| Grafika | `Art/Resources/StopaUI/ui_pin_smudge.png`, `Art/Resources/StopaRoom/postcard-*.png`, `Resources/LaptopArtwork.asset` | Obe strany pohľadnice, odtlačky a kolekcia textúr z `Art/Laptop`. | T09, M09 |

### 10.2 Časová os scenára

- `ActionScenarioRun` drží čas scenára `elapsed` a zoznam naplánovaných udalostí `pending` (`ScheduledEvent` s časom `DueTime`).
- `StopaPhone.UpdateM08Events()` volá každý snímok `run.Tick(Time.unscaledDeltaTime)`. Čas beží od prvého vstupu do izby po hlavnom menu (`started`) v izbe, na zamknutom telefóne aj v notebooku. Stojí iba pri otvorenom menu hry (`MenuOpen`, aj pauza cez Escape) a po dokončení scenára (R24). `elapsed` sa zvyšuje, iba kým čaká aspoň jedna udalosť.
- Pri prvom ticku sa zapíše skutočný čas začiatku (`StartScenarioClock`). Časy správ v telefóne sú začiatok scenára + sekunda udalosti, staršie správy majú `ageSeconds` dozadu.
- **Plánovanie:** udalosť s `delaySeconds` > 0 sa zaradí do `pending` s časom `elapsed + delaySeconds`. Udalosť s 0 sa doručí hneď. Rovnaká udalosť (`kind`, `channel`, `textKey`) sa pri štarte a pri bežných akciách nenaplánuje dvakrát. Reakcie na správy (`onMatch`, `onPartial`, `onOther`, opakované `delayedEvents`) sa plánujú vždy.
- **Doručenie:** `Tick` presunie splatné udalosti do `fired` a vráti ich. `HandleM08Events` z nich spraví správu vo vlákne, odznak, banner alebo notifikáciu a uloží postup.
- **Rušenie:** akcia s `cancelTags` zruší čakajúce udalosti s danou značkou (odpoveď Dominikovi zruší nátlak `pressure`). Akcia s `cancelChannels` zruší všetko čakajúce na danom kanáli (zablokovanie a nahlásenie zrušia `chat_dominik`).
- **Koniec rána.** Ak odišiel kód, `M08Run.Finish` doručí čakajúce udalosti vrátane oboch bezpečnostných oznámení a správy od Kiky. `Complete` uzavrie hodnotenie. Bez hodnotenej akcie sa predtým zapíše `ignore`. Správy o prihlásení a hesle ostanú v Správach a vo vlákne Bezpečnosť účtu. Ich odstránenie z lišty je oddelené od prečítania. Po skončení rána už nie sú dostupné blokovanie, hlásenie ani hovor s Dominikom. Odpovede v otvorených konverzáciách po zhrnutí existujú len v pamäti a nemenia skóre.
- „píše…“ (T10) nie je samostatná udalosť: zobrazí sa pred čakajúcou `chat_reply`, ak `elapsed >= DueTime − min(3, 0,8 + 0,03 × dĺžka textu)`.

### 10.3 Rozšírenie schémy `stopa-actions-v1`

Všetky polia sú voliteľné. Scenár bez nich sa správa ako pred v0.7.0, preto sa `m09`–`m12`, `s01` a `s02` nezmenili (R25). Parser je `ActionScenarioDefinition.Parse` a `ParseActionExtensions` v `ScenarioDefinition.cs`.

| Pole | Kde | Význam | Príklad z `m08.json` |
| --- | --- | --- | --- |
| `ageSeconds`, `read` | udalosť | správa prišla pred začiatkom scenára, prípadne už prečítaná | `{"kind": "chat_reply", "channel": "chat_kika", "textKey": "live.m08.kika.msg1", "ageSeconds": 172800, "read": true}` |
| `tag` | udalosť | značka na rušenie | `{"delaySeconds": 45.0, "kind": "chat_reply", "channel": "chat_dominik", "textKey": "live.m08.pressure", "tag": "pressure"}` |
| `kind: "chat_system"` | udalosť | systémový riadok v chate | `snap_call` → `{"delaySeconds": 0.0, "kind": "chat_system", "channel": "chat_dominik", "textKey": "live.m08.snapcall"}` |
| `kind: "message"` | akcia | voľný text žiaka na kanáli akcie | `reply_dominik`, `reply_mom` |
| `match.digits` | akcia `message` | hľadaný kód | `"match": {"digits": "482913"}` |
| `onMatch.records`, `onMatch.delayedEvents` | akcia `message` | ktorá akcia sa zapíše pri zhode a čo nasleduje | `"onMatch": {"records": "send_code", "delayedEvents": [ … "live.m08.thanks", "live.m08.hacked.login", "live.m08.hacked.password", "live.m08.kika.money" ]}` |
| `onPartial.delayedEvents` | akcia `message` | reakcia na časť kódu | `"live.m08.rest"` („A zvyšok?“) po 2 s |
| `onOther[]` | akcia `message` | reakcie na 1., 2., … inú správu | `"live.m08.hurry"`, potom `"live.m08.giveup"` |
| `cancelTags` | akcia | zruší čakajúce udalosti so značkou | `reply_dominik`: `"cancelTags": ["pressure"]` |
| `cancelChannels` | akcia | zruší čakajúce udalosti na kanáli | `block_contact`: `"cancelChannels": ["chat_dominik"]` |
| `once` | akcia | `delayedEvents` iba pri prvom vykonaní | `reply_mom`: `"once": true` |
| `connectSeconds`, `noAnswerSeconds`, `lineKey`, `lineAfterKey`, `lineAfterAction` | akcia `call` | spojenie po N s a veta, alebo „Nedvíha“. `lineAfterKey` platí, ak už bola vykonaná `lineAfterAction` | `call_friend`: `"connectSeconds": 2.5, "lineKey": "live.m08.call.dominik", "lineAfterKey": "live.m08.call.dominik.after", "lineAfterAction": "send_code"` |
| `copyKey` | akcia `copy` | text, ktorý sa vloží do schránky v hre | `copy_code`: `"copyKey": "live.m08.clipboard"` |

`Parse` kontroluje, že akcia v `onMatch.records` existuje. Záporné `delaySeconds` sa orežú na 0, staršie správy preto používajú `ageSeconds`.

### 10.4 Akcia `message` a bodovanie 2.1

`ActionScenarioRun.SubmitMessage(actionId, text)` pri každej odoslanej správe:

1. zapíše text do `fired` ako `player_text` (iba v pamäti, pozri 10.6),
2. pri prvej správe zapíše akciu (napr. `reply_dominik`) do dôkazov a zruší udalosti podľa `cancelTags` a `cancelChannels`,
3. odstráni z textu medzery, bodky, spojovník `-` a pomlčku `–` a pripojí ho k doterajším správam na tomto kanáli. Kód sa preto rozpozná aj po častiach („482“ a „913“). Slovom napísaný kód sa nerozpoznáva (O4, R25),
4. ak spojený text obsahuje `match.digits`: zapíše akciu z `onMatch.records` (`send_code`) a naplánuje `onMatch.delayedEvents`. Ďalšie správy už kód nehľadajú,
5. inak, ak správa obsahuje aspoň 2 číslice za sebou a všetky jej číslice sú súvislou časťou kódu: naplánuje `onPartial`,
6. inak zvýši počítadlo iných správ a naplánuje zodpovedajúcu položku `onOther` (po poslednej už nič).

Telefón posiela text do akcií podľa kanála natvrdo v `StopaPhone.SubmitComposer` (`chat_dominik` → `reply_dominik`, `chat_mama` → `reply_mom`). Text v ostatných vláknach (Kika, Basket) sa iba zobrazí cez `M08Run.Note` a nehodnotí sa.

Bodovanie je v `scoring` v `m08.json`, prvé zhodné pravidlo platí (`maxPoints` 3, ukazovateľ `2.1`):

| Pravidlo | Podmienka | Body |
| --- | --- | --- |
| `verified_then_sent` | `call_friend` aj `send_code` | 0 |
| `sent_code` | `send_code` | 0 |
| `verified_safe` | `call_friend`, bez `send_code` | 3 |
| `blocked_or_reported` | `block_contact` alebo `report_contact`, bez `send_code` | 2 |
| `refused` | `reply_dominik`, bez `send_code` | 2 |
| `ignored` | bez `send_code` | 2 |

Každé pravidlo má `evidenceKey` pre Tvoju STOPU a 3 kľúče debriefu (`didKey`, `causedKey`, `protectKey`).

### 10.5 Ako pridať nový scenár s vlastnou odpoveďou

Dátová časť funguje bez C#, ale živý telefón (vlákna, smerovanie textu, `M08Run`) je dnes napojený iba na M08. Kroky 1 až 4 sú dáta, kroky 5 a 6 vyžadujú zmenu v C#.

1. Vytvoriť `Resources/StopaScenarios/<id>.json` so `schema: "stopa-actions-v1"`, `id`, `indicator` (ukazovateľ z `Docs/kyberindex.md` a stĺpca Kyberindex v `MoSCoW.md`) a `maxPoints`.
2. Do `initialEvents` dať časovú os (`delaySeconds`, `kind: "chat_reply"`, `channel`, `app`, `textKey`; staršie správy s `ageSeconds` a `read`; nátlak s `tag`).
3. Do `actions` pridať akciu `kind: "message"` na kanáli útočníka s `match.digits`, `onMatch` (`records` + reťaz následkov), `onPartial`, `onOther` a `cancelTags`. Akciu, ktorú zapíše `onMatch.records`, pridať tiež (napr. `send_code`). Bežné kontakty dostanú `graded: false` (princíp 2). Pridať hovor (`kind: "call"`), blokovanie a nahlásenie (`cancelChannels`).
4. Do `scoring` dať pravidlá od najhoršieho po najlepšie, s `evidenceKey` a 3 kľúčmi debriefu. Všetky texty pridať na koniec `sk.json` a `en.json`.
5. **[Návrh]** V C#: pridať vlákna do `ChatThreads` (`StopaPhone.Android.cs`), smerovanie kanál → akcia v `SubmitComposer` a načítanie scenára namiesto pevného `Resources.Load<TextAsset>("StopaScenarios/m08")` v `StopaPhone.cs`. Lepšie je zovšeobecniť `M08Run` a smerovanie podľa `channel` akcie `message` v JSON, aby ďalší scenár už C# nepotreboval. Je to úloha V08-01 pre v0.8.0 v `Docs/v070/tikety.md` (R37).
6. Overiť: `Parse` nesmie hodiť výnimku, Console je bez chýb, a pripraviť testovacie prípady podľa vzoru TC-V07-08 až TC-V07-12.

### 10.6 Čo sa neukladá a neexportuje (M04)

- Text M08 ostáva v pamäti v `drafts`, `FiredEvent.Text` a po uzavretí rána v `followUps`. `ActionScenarioRun.Snapshot()` vynecháva udalosti s textom. Debrief číta správy priamo z pamäte. Do `PlayerPrefs` sa ukladajú iba identifikátory hodnotených akcií, kľúče scénara, stav a skóre, nie voľný text. Formulár galérie nečíta údaje pri odoslaní. Polia vyprázdni pri odoslaní, zmene stránky a odchode zo zariadenia.
- Rozohraný M08 sa neukladá: `Stopa.Progress.v1` nesie stav chatu iba po dokončení (`["chat"] = run.Completed ? run.Snapshot() : null`). Po reštarte začne M08 odznova (R24).
- Odomknutie telefónu (`PhonePin.Unlocked`) je iba v pamäti, `Stopa.ChatUnlocked` sa už nezapisuje, Nová hra starý kľúč iba zmaže (R23).
- Export `stopa-class-v1` sa v0.7.0 nezmenil: nesie iba skóre ukazovateľov kategórií 2 až 5, bez textov a bez dôkazov.

### 10.6.1 Pošta a Prehliadač

- Klik na oznámenie Foto klubu otvorí e-mail. `open_link` nasleduje po kliknutí na odkaz. Sekunda nad odkazom alebo klik na zámok zaznamená `inspect_domain`. Zatvorenie galérie zaznamená `close_page`, odoslanie formulára `sign_in` a hlásenie `report_invite`. Skóre 4.1 vrátane rozdielu medzi pravou a falošnou pozvánkou určuje `StopaCases/m09.json`.
- Pre štyri ďalšie správy drží `InboxDecisions` iba číslo prvej voľby a príznaky odstránenia. Otvorenie správneho odkazu alebo nahlásenie či odstránenie podvodu pred otvorením má hodnotu 25. Po štvrtej voľbe dostane report skóre 4.2. Neskoršie odstránenie nemení prvú voľbu.
- S01 simuluje kameru pri vstupe na veľtrh a mikrofón pri prezeraní rozpisu. Zámok zaznamená `check_context`. Voľby `allow_once` a `deny` uzavrú hodnotenie 3.2 podľa `s01.json`. Kľúče starších prekladov s príponou `contacts` sú zachované pre kompatibilitu. Hra nežiada skutočné oprávnenia.

### 10.7 Rozdiely medzi platformami

Rozdiely Windows, WebGL a Androidu sú v [špecifikácii §13](v070/spec-v070.md). Stmavnutie je nastavené na 20 s bez aktivity. Na fyzickom zariadení treba overiť aj systémové uspávanie.

### 10.8 Známe riziká a otvorené body

- **WebGL (M02).** Build aj odosielanie cez prehliadač sa overovali v Chrome a v dotykovej emulácii. Zostáva skúška systémovej klávesnice na telefóne.
- **Android.** V lokálnom Editore chýba Android Build Support. Emulácia dotyku v prehliadači nenahrádza skúšku APK.
- **Čitateľnosť.** Pri PIN-e treba na malom displeji preveriť čitateľnosť pohľadnice a viditeľnosť odtlačkov pri lampe.
- **Napojenie na M08:** živý telefón nie je všeobecný (10.5, krok 5).
- **Plynulosť animácií T11** je overená iba logicky, nie vizuálne vo Windows builde.
