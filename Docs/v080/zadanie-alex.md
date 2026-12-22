# Zadanie: Alex

Najprv [spoločné zadanie](spec-v080.md). Ty robíš **komiks, report, dôsledky, Galériu, Príbehy, upozornenia, grafiku a buildy**. Odhady sú čas s AI.

| ID | Úloha | Termín PR | Hodiny | Závisí od |
| --- | --- | --- | --- | --- |
| AX1 | Dotiahnuť chýbajúce časti z `feature/platformy`, riadky do AI logu | **ne 27. 12.** | 1,5 | tag v0.7.0 |
| AX2 | Komiks po situácii | so 2. 1. | 3 | nič |
| AX3 | Report v troch vrstvách | po 4. 1. | 3 | AX2 |
| AX4 | Grafika | ut 5. 1. | 2 | nič |
| AX5 | „Čo sa mohlo stať“ a karta o vydieraní (M15, Must) | st 6. 1. | 2 | AX2 |
| AX6 | S02 v Galérii | pi 8. 1. | 2 | MT1 |
| AX7 | M12 v Príbehoch | so 9. 1. | 2 | MT1 |
| AX8 | Stupne upozornení a antivírus | ne 10. 1. do 18:00 | 2 | nič |
| AX9 | Licencie modelov, build rc1 a v0.8.0 | 10. a 12. 1. | 2 | všetko |
| AX10 | Obnova účtu po úniku, zmena hesla (M09, M16, Must) | po 18. 1. | 3 | hodina v triede |
| AX11 | Nový trailer do 1 minúty | št 21. 1. | 2 | v0.9.0 |
| AX12 | Finálny build a GitHub Pages | pi 22. 1. | 1,5 | v1.0 |

Do 10. 1. je to asi 19 h, teda viac ako dohodnuté 4 h týždenne. Ak to nevyjde, povedz to do 28. 12.

## Začni dnes

1. Zahraj si prototyp v0.8.0 ako opatrný aj ako dôverčivý žiak. Je to vzor pre všetky úlohy AX2 až AX10. Potom prečítaj spec, najmä časti 2, 5, 6, 7 a 9.
2. Napíš Zuzke, koľko hodín máš do 3. 1. a do 10. 1.
3. Pošli Zuzke riadky do AI logu za prácu z 15. – 17. 12. (WebGL, Android, zvuky, notebook). Bez nich chýba dôkaz k M25.
4. Po tagu v0.7.0:

```powershell
git fetch origin
git switch feature/v080-zivy-den
git pull
git switch -c feature/v080-ax1-platformy
```

5. Codex číta `AGENTS.md`. Aj tak na začiatok vlož úvodný prompt zo spec (`<MENO>` = alex, `<ID>` = AX1).

Vetvy `feature/platformy` a `feature/notebook` sú zmrazené. Nemerguj ich, iba z nich čítaj.

## AX1 – Chýbajúce časti

```text
Úloha AX1 (R55): z vetvy origin/feature/platformy prenes ručne iba tieto časti, nič iné:
- Escape cez InputAction na všetkých klávesniciach (commit f7ee42c, StopaRoom.cs; súbor vlastní Matúš, táto jedna zmena je dohodnutá),
- menu STOPA/Build Windows x64 (6e598c1, StopaWebBuild.cs),
- WebGL spúšťač v Unity/Tools (c0de05d, 3670784),
- Unity/Tools/ScenarioTests (91a0999),
- protokol 2026-12-16-webgl-platformy.md.
Nepoužívaj merge ani cherry-pick celej vetvy. Pri každom súbore ukáž rozdiel oproti aktuálnej verzii. Ak ScenarioTests očakávajú starú implementáciu notebooku, uprav testy, nie hru.
```

**Test:** Escape v chate, vo Windows aj vo WebGL. Oba buildy sa vytvoria z menu.

## AX2 – Komiks

**Hotové, keď:** po rannej časti sa ukáže komiks pre každú situáciu, ktorú žiak riešil, v SK aj EN.

```text
Úloha AX2 (R57): nahraď tri odstavcové karty debriefu komiksom s tromi políčkami. Nový súbor StopaPhone.Comic.cs, zavolá sa z ShowDebrief a DrawOutcome v StopaPhone.Activities.cs a z miesta, kde sa kreslí debrief prípadov.
Dáta: Resources/StopaCases/comics.json, kľúč "<prípad>.<id pravidla scoring>", polia trickKey, meKey, meView (chat / address / permission / photo / voice), attackerKey, subKey, heroKey, ruleKey, ruleSticker, lost (bool). Pre M11 použi kľúče m11.clean, m11.leaked. Ak záznam chýba, ukáž doterajšie tri karty.
Políčko 1: kúsok skutočnej obrazovky. Pri M08 a M11 text žiaka iba z pamäte (player_text). Po obnovení uloženej hry text nie je, ukáž všeobecnú vetu.
Políčko 2: mýval a jedna veta útočníka. lost = false: mýval prehral.
Políčko 3: meno triku a pravidlo do vrecka zo spec časť 7, presné znenie.
Pod tým: zbalené „Čo hra zaznamenala“ a tlačidlo Ďalej. Bez bodov, bez fajok.
Viac situácií v jednej časti dňa = viac strán za sebou, najviac tri.
Texty navrhni podľa funkcie comic() v Docs/v080/prototyp/logika.js a vypíš ich v tabuľke SK/EN na schválenie pred commitom. Doplň vetvy, ktoré prototyp nemá (bez overenia bez škody, pravá verzia).
Menej pohybu: bez animácie.
```

**Test:** M08 poslaný kód, odmietnutý, overený hovorom. M09 pravá aj falošná verzia. Najdlhší anglický text sa zmestí.

## AX3 – Report

```text
Úloha AX3 (R57, R59): report v troch vrstvách podľa prototypu v0.8.0 (tlačidlo Koniec: dôverčivý, potom Tvoja STOPA). Súbor StopaPhone.Report.cs. Výpočet kyberindexu, odporúčania ani export sa nemenia.
Vrstva 1: kruh s číslom, úroveň, veta „Z X pokusov útočníka si Y zastavil.“ (X = vyhodnotené ukazovatele, Y = tie so skóre aspoň 67) a jedna veta, čo je kyberindex.
Vrstva 2: 5 kategórií, detský názov veľkým a oficiálny malým písmom, pruh a číslo. Kategória 1 „nemeria sa“. Potom „Čo zlepšiť“: 3 odporúčania ako pravidlá do vrecka.
Vrstva 3, zbalená: ukazovatele s dôkazmi, výpočet, NCSI, export.
Pridaj „Urob dnes“: tri úkony na vlastnom telefóne podľa najslabších kategórií (napr. pozri si prihlásené zariadenia, skontroluj povolenia mikrofónu, dohodni si doma overovacie slovo).
NCSI: 87,5 bodu, 19. miesto (stav 18. 8. 2026, overené 19. 12.). V sk.json je dnes 17. miesto, oprav SK aj EN.
Report nemá nálepky ani mývala. Vyzerá ako report.
```

**Test:** hra bez jedinej situácie, s jednou, so všetkými. Súčet v kruhu sa zhoduje s vrstvou 3. Export je rovnaký ako predtým.

## AX4 – Grafika

Pracovné súbory do `Grafika-zdroje/v080/`, hotové do `Unity/Assets/_Stopa/Art/Resources/StopaUI/`. Bez textu v obrázkoch, bez skutočných značiek, zdroj a licencia do `LICENSES.md`.

| Súbor | Rozmer | Čo |
| --- | --- | --- |
| `ui_alert_info.png`, `_warning`, `_danger` | 96 × 96 PNG | tri rôzne tvary, čitateľné aj čiernobielo: kruh, trojuholník, osemuholník |
| `ui_nb_antivirus.png` | 96 × 96 PNG | vymyslený štít, bez podobnosti so skutočným antivírusom |
| `comic_raccoon_lost.png` | 320 × 320 PNG | mýval, ktorý prehral, v štýle `comic-stickers.png` |
| `gal_photo_room.jpg` | 1280 × 960 JPG | izba s tromi stopami: školský znak ZŠ Slnečná, dres s menom klubu, výhľad z okna |
| `gal_photo_1.jpg` až `_5.jpg` | 640 × 480 JPG | bežné fotky do galérie: pes, jedlo, ihrisko, zošit, západ slnka |
| `story_school.jpg` | 1080 × 1920 JPG | vyrobený oznam školy ako príbeh, vyzerá dôveryhodne |

Na fotkách nie sú skutočné deti. Pri obrázkoch z AI zapíš nástroj a prompt.

## AX5 – Čo sa mohlo stať

```text
Úloha AX5 (M15, Must): Resources/StopaCases/consequences.json podľa spec časť 6 a jeho zobrazenie.
Schéma stopa-consequences-v1: chains[] s id, whenAny, whenAll (ID údajov z DossierEntries), steps[] s level, textKey, stopKey.
- Pod komiksom situácie rozbaľovací riadok „Čo sa mohlo stať“, najviac jedna reťaz, iba z údajov prezradených v tejto situácii.
- V StopaPhone.Dossier.cs všetky reťaze, ktoré platia.
- Stupeň vždy farba + ikona + slovo.
Karta „Keď ťa niekto vydiera“ v kartách ochrany: neplať, nič neposielaj, nemaž dôkazy, zablokuj, povedz to dospelému, 116 111. Overené zdroje s odkazmi: haveibeenpwned.com, stopline.sk, 116 111, bezpečnostné rady ESET. Odkazy otvára iba klik na kartu, nie simulovaný telefón. Pred commitom ich otvor a over, že fungujú.
Texty použi presne zo spec, nič nepridávaj. Kto nič neprezradil, reťaz nevidí.
```

## AX6 – S02 v Galérii

```text
Úloha AX6: StopaPhone.Gallery.cs. Galéria ako na Androide: mriežka fotiek, detail, Zdieľať, Upraviť, Informácie. ID akcií v s02.json sa nemenia, zapisujú sa cez RecordCaseAction (MT1).
- Popoludní Kika v skupine Basket (31 členov, je v nej aj Niko) poprosí o fotku nového dresu. Správu pridá Matúš, textKey s02.live.ask. Fotka sa posiela do tejto skupiny.
- inspect_exif = otvorenie Informácií (dátum, rozlíšenie, miesto na jednoduchej mape). send_original = Zdieľať bez úpravy. send_without_gps = v Informáciách odstrániť polohu a zdieľať. dont_send = koniec časti dňa bez zdieľania.
- Fotka má 3 stopy (znak školy, dres, výhľad). Hra na ne neupozorní. Orezanie je možné, ale bodovanie S02 sa nemení: orezanie sa iba spomenie v komikse.
- Žiadna otázka „je to bezpečné?“.
```

## AX7 – M12 v Príbehoch

```text
Úloha AX7: StopaPhone.Stories.cs. Príbehy v Snapchate: riadok krúžkov, príbeh na celú obrazovku, ťuk vpravo ďalší, ťuk vľavo späť, zavrieť. ID akcií v m12.json sa nemenia.
- 4 príbehy: Kika (pes), Basket (zápas), Zo života školy (oznam M12), Mestská knižnica. Oznam nie je nijako zvýraznený.
- share_class = Poslať do skupiny Trieda 8. A. check_school = žiak sám otvorí stránku školy v Prehliadači alebo oficiálny profil školy. mark_ai = Nahlásiť v menu príbehu (Nepravdivá informácia). ignore = nič neurobil do konca večera.
- Pravá aj falošná verzia vyzerajú rovnako.
- Po preposlaní fámy o 30 s napíše triedna do skupiny. Žiak môže napísať opravu vlastnými slovami, nehodnotí sa, iba sa spomenie v komikse.
```

## AX8 – Upozornenia a antivírus

```text
Úloha AX8 (O14, spec časť 5): StopaPhone.Alerts.cs a Resources/StopaCases/alerts.json (textKey -> info / warning / danger).
- Oznámenia na notebooku a upozornenia v lište telefónu dostanú ikonu a slovo stupňa ako v skutočnom systéme. Banner na telefóne kreslí StopaPhone.Android.cs (Matúš), priprav metódu AlertLook(textKey) a Matúš ju zavolá.
- m09.json a s01.json: delaySeconds 25 namiesto 0.
- Aspoň 2 bežné INFO za deň.
- Texty bez pevných dátumov (spec 4.4), SK aj EN.
- Appka Antivírus na ploche: stav „Zariadenie je chránené“, posledná kontrola, história upozornení. Falošnú galériu nezachytí.
- Skontroluj, že žiadne WARNING ani DANGER nepríde pred akciou žiaka.
Z plochy odstráň Prípady a Tréning (až keď sú zlúčené MT3, MT4, AX6 a AX7) a Tvoja STOPA (report sa otvára z izby). Odznaky skry.
```

## AX9 – Licencie a buildy

1. **Do 8. 1.:** posteľ a stolička (`Modern Bed`, `Modern Chair 11`) majú licenciu iba na osobné použitie (O16). Vo verejnom ani školskom builde nesmú byť. Nahraď ich CC0 modelmi a zapíš do `LICENSES.md`. Skontroluj, či na notebooku a telefóne nevidno logo.
2. Build bez priečinka `StopaPrivate/` musí vyzerať v poriadku.
3. **10. 1. o 20:00** WebGL a Windows build z `feature/v080-zivy-den`, tag `v0.8.0-rc1` dá Zuzka. **12. 1.** to isté pre `v0.8.0`.
4. WebGL: cieľ načítania do 20 s. V protokole z 18. 12. bol Chrome 40 s. Skontroluj kompresiu (Brotli) a veľkosť textúr.
5. Windows ZIP musí ísť spustiť z USB bez inštalácie.

## AX10 – Obnova účtu a zmena hesla

```text
Úloha AX10 (M09 a M16, Must): stránka ucet.zs-slnecna.example v Prehliadači, záložka „Môj účet“. Vzor je prototyp v0.8.0, Prehliadač, záložka Môj účet.
- Zabezpečenie: zmeniť heslo, aktívne prihlásenia (tento notebook, prípadne neznáme zariadenie), dvojstupňové overenie.
- Dostupná vždy, nie iba po úniku. Žiadna správa na ňu nenavádza odkazom.
- Zmena hesla použije existujúce hodnotenie frázy z PasswordChallenge a SafetyLab, ukazovateľ 2.2 sa počíta rovnako. Tréning ostáva na precvičenie.
- Obnova po úniku nemení skóre 4.1. Ak žiak účet neobnoví, večer príde triede odkaz z jeho účtu (udalosť pripraví Matúš v MT6).
- Do údajov o stránke (zámok) doplň vek domény: foto.klub-stopa.example 2 dni, ostatné roky (M13).
- Heslo iba v pamäti, po odoslaní sa zahodí.
```

## AX11 – Trailer

Do 60 sekúnd, 1920 × 1080, MP4, bez skutočných značiek, hudba z CC0. Je to prvé, čo hodnotiteľ uvidí.

1. 0 – 8 s: zamknutý telefón, príde správa od Dominika. Vyzerá to ako skutočný mobil.
2. 8 – 30 s: rýchly strih: kód, falošná galéria, Niko sa pýta na školu.
3. 30 – 45 s: pohľad na druhú stranu, zápisník útočníka.
4. 45 – 60 s: report, názov STOPA, cieľová skupina.
