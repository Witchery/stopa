# STOPA v0.7.0 – tikety

13. 12. 2026 · podľa `Docs/v070/spec-v070.md` · stav: T01–T11 **Implementované** na vetve `feature/v070-zivy-telefon` (pozri Stav k 13. 12. 2026) · GitHub Issues zatiaľ nezaložené

Formát podľa zadania PM: Čo, Pre koho, Výsledok, Kedy je hotové, Dotknuté súbory, Odhad. Šablóna `uloha.md` v repozitári chýba (O6). ID `STOPA-NN` doplní PM pri založení kariet v Trelle; dovtedy sa používa `T01`–`T11`. Cesty sú relatívne k `Unity/Assets/_Stopa/`.

Položky plánu, ktoré nie sú v poradí PM, sú zaradené takto: A0c a A0g do T03, A0d do T04, A4 do T07.

| Tiket | Plán | Odhad | Závisí od |
| --- | --- | --- | --- |
| T01 | A1 skutočný čas | 1 h | – |
| T02 | A0a + A0e + notebook a appky (R26, R27) + debrief nad izbou a karty ochrany (R29) | 4 h | T01 |
| T03 | A0b zamknutá obrazovka + A0c plocha + A0g vzhľad | 3,5 h | T02 |
| T04 | A3 odznaky + A0d zoznam konverzácií | 2 h | T03 |
| T05 | A2 banner | 1,5 h | T04 |
| T06 | A0h notifikačná lišta | 2 h | T04 |
| T07 | Rozšírenie `m08.json` a schémy + A4 čas scenára | 3 h | T04 |
| T08 | A11 vlastná odpoveď | 3 h | T07 |
| T09 | C odomknutie pozorovaním | 3,5 h | T03 |
| T10 | A5 „píše…“ | 1 h | T07 |
| T11 | A0i animácie a gestá | 2 h | T03, T06 |
| **Spolu** | | **26,5 h** | |

Odhad 26,5 h je o 4,5 h vyšší ako kapacita v pláne (22 h). Škrtá sa podľa „čiary“ v pláne: najprv P2, potom T11, potom T10, potom 30 s čakanie v T09.

### Stav k 13. 12. 2026

Stav **Implementované** znamená: kód je na vetve `feature/v070-zivy-telefon` (pushnutý), PM ho overila v Unity Editore a AI cez Unity MCP (kompilácia, Console, testy v engine). Žiadny tiket nie je **Otestované**, lebo v `Docs/testovanie/protokoly/` zatiaľ nie je protokol v0.7.0. Windows, WebGL ani Android build v0.7.0 zatiaľ nie je.

| Tiket | Stav | Commit | Ostáva overiť |
| --- | --- | --- | --- |
| T01 | Implementované | `c8b9988` | čas vo Windows builde; WebGL (čas prehliadača) v piatok |
| T02 | Implementované | `c42d736` | Windows build |
| T03 | Implementované | `51bdac0` | Windows build; zhoda s mockupmi 01 a 03 (Alex) |
| T04 | Implementované | `ed2f773` | Windows build; šípka späť ostáva (R33) |
| T05 | Implementované | `7b8ed2c` | Windows build |
| T06 | Implementované | `f5a3e64` | ovládanie dotykom (WebGL na mobile, Android) |
| T07 | Implementované | `5a18dfc` | Windows build; dohranie všetkých prípadov m09–m12, s01, s02 testerom |
| T08 | Implementované | `3397465`, `6b34b58`, `6e8fef1` | virtuálna klávesnica pri `TMP_InputField` vo WebGL na mobile a na Androide |
| T09 | Implementované | `6c9d31d`, `88136e6` | TC-PIN-01 až TC-PIN-03 testerom; TC-PIN-04 pri teste s deťmi; finálna grafika od Alexa |
| T10 | Implementované | `95a7dac`, `6e8fef1` | Windows build |
| T11 | Implementované | `e3c0213` | plynulosť animácií vo Windows builde (v editore bez fokusu ju AI overiť nevedela); gestá dotykom |

---

## T01 – Skutočný čas (A1)

- **Čo:** Nahradiť `08:42` miestnym časom zariadenia `HH:mm` na všetkých 7 miestach (stavový riadok, plocha, notebook, časy správ a SMS). Pridať jeden zdroj času scenára: začiatok scenára + sekunda udalosti. Pre správu z iného dňa zobraziť deň v týždni. Formát dňa a mesiaca ide cez `sk.json` / `en.json`.
- **Pre koho:** žiak (telefón pôsobí skutočne), Adam (test).
- **Výsledok:** Hodiny všade ukazujú skutočný čas a minúty sa menia počas hrania.
- **Kedy je hotové:** `grep 08:42` v `Scripts/` nič nenájde. Čas v hre sedí s hodinami Windows v SK aj EN. Konzola je bez chýb.
- **Dotknuté súbory:** `Scripts/StopaPhone.cs`, `Scripts/StopaPhone.Layout.cs`, `Scripts/StopaPhone.Laptop.cs`, `Localization/sk.json`, `Localization/en.json`.
- **Odhad:** 1 h.

## T02 – Plocha bez herných prvkov, herné ovládanie mimo telefónu, notebook žiaka (A0a, A0e, R26, R27)

- **Čo:**
  - Z plochy telefónu odstrániť kartu misie, dlaždicu notifikácie a tlačidlá *Pokračovať na popoludnie* a *Tvoja STOPA*.
  - Z telefónu úplne odstrániť appky Prípady a Tréning.
  - Z notebooku odstrániť Snapchat, Správy, Kontakty, kartu misie, *Pokračovať na popoludnie* a stránky M08 (`LaptopChat`, `LaptopMessages`, `LaptopContacts`, `LaptopCall`, `LaptopPin`). Ostanú Prípady, Tréning, Tvoja STOPA a Nastavenia.
  - Do HUD izby pridať *Pokračovať na popoludnie* (ukončí M08 a otvorí debrief) a *Tvoja STOPA*.
  - Zmeniť `room.goal` a popis telefónu na Tomášov telefón bez výzvy.
  - Debrief M08 zobraziť ako panel cez celú obrazovku nad izbou, nie na telefóne. Karty ochrany presunúť z telefónu do Tréningu na notebooku (R29, spec §10).
- **Pre koho:** žiak (princíp 6), PM (ukážka 21. 12.).
- **Výsledok:** Telefón ani notebook nenapovedajú. Herné ovládanie je iba v paneli izby a na notebooku.
- **Kedy je hotové:**
  - Na ploche telefónu nie je text úlohy ani misie.
  - Notebook nemá nič z M08.
  - Z HUD sa dá kedykoľvek ukončiť M08 a otvoriť Tvoja STOPA.
  - Prípady a Tréning na notebooku fungujú ako vo v0.6.0.
  - Debrief sa otvorí ako panel nad izbou. Karty ochrany sú dostupné v Tréningu na notebooku a na telefóne nie sú.
  - Konzola je bez chýb, SK aj EN.
- **Dotknuté súbory:** `Scripts/StopaPhone.cs` (`ShowHome`, `DrawMissionCard`, `OpenDevice`, `OpenChat`), `Scripts/StopaPhone.Laptop.cs`, `Scripts/StopaRoom.Hud.cs`, `Scripts/StopaPhone.Activities.cs` (debrief, karty ochrany), `Scripts/StopaPhone.Lab.cs` (karty v Tréningu), `Localization/sk.json`, `Localization/en.json`.
- **Odhad:** 4 h (pôvodne 2,5 h, +1,5 h za debrief a karty ochrany podľa R29).

## T03 – Zamknutá obrazovka, plocha s ikonami, androidový vzhľad (A0b, A0c, A0g, R23)

- **Čo:**
  - Pridať stránku zámky: veľké hodiny, dátum a notifikácie zoskupené podľa konverzácie, so skrytým obsahom SMS a systémových notifikácií.
  - PIN zamyká celý telefón: zámka → PIN → cieľová konverzácia alebo plocha. Odomknutie platí iba v pamäti, `Stopa.ChatUnlocked` sa nezapisuje.
  - Nová plocha: mriežka 8 ikon s názvami (Material Symbols) a červené číslo na ikone (zatiaľ z existujúcich udalostí). Androidový stavový riadok a gestová lišta.
  - Písmo Roboto. Licencie zapísať do `Grafika-zdroje/LICENSES.md`.
- **Pre koho:** žiak, Alex (vizuálna kontrola proti mockupom 01 a 03).
- **Výsledok:** Telefón vyzerá a zamyká sa ako Android.
- **Kedy je hotové:**
  - Zhoda s mockupmi `01-zamknuta-obrazovka-A0b-A1.png` a `03-plocha-odznaky-A0a-A0c-A0g.png`.
  - Ťuknutie na notifikáciu na zámke vedie cez PIN do konverzácie.
  - Nová hra začne zamknutá.
  - Fonty a ikony majú zápis licencie.
  - Menu chatu s Dominikom má ikonu `more_vert` z Material Symbols, nie znak ⋮ (U+22EE), ktorý v LiberationSans SDF chýba. V Console nie je varovanie o chýbajúcom znaku.
  - Žiadny text telefónu sa nezobrazí ako □. Kontrola znakov: ⋮ nahradený ikonou, ↗ v Tvojej STOPE nahradený → (je v LiberationSans, Roboto ho preberá cez fallback), ⌫ a bodky „píše…“ sa overia v T09 a T10.
- **Dotknuté súbory:** `Scripts/StopaPhone.cs` (`Page`, `ShowPhonePage`, `OpenChat`), `Scripts/StopaPhone.Layout.cs` (`BuildPhoneStatus`, `AppTile`), `Scripts/StopaPhone.Pin.cs`, `Scripts/StopaPhone.Theme.cs`, `Scripts/StopaPhone.Menu.cs` (Nová hra), nové fonty a ikony v `Art/` (Roboto, Material Symbols), `Grafika-zdroje/LICENSES.md`, `Localization/*.json`.
- **Odhad:** 3,5 h.

## T04 – Odznaky neprečítaných a zoznam konverzácií (A3, A0d)

- **Čo:**
  - Počítať neprečítané správy po konverzácii (podľa času posledného otvorenia konverzácie). Číslo ukazovať na ikonách Snapchat a Správy.
  - Zoznam konverzácií: Dominik, Mama (Kika a Basket pribudnú v T07). Zoradenie podľa poslednej správy, tučné neprečítané s počtom a časom, predpona „Ty:“ pri mojej poslednej správe. Žiadne zvýraznenie.
  - Otvorenie konverzácie vynuluje jej počet.
- **Pre koho:** žiak.
- **Výsledok:** Žiak vidí, koľko správ čaká, a sám si vyberá, čo otvorí.
- **Kedy je hotové:**
  - Zhoda s mockupom `05-zoznam-konverzacii-A0d-A5.png`.
  - Každá nová správa zvýši číslo, otvorenie ho vynuluje.
  - Dá sa otvoriť Dominik aj Mama ako prvá.
  - V Správach nie je tlačidlo `mission.open.chat` (princíp 6).
- **Dotknuté súbory:** `Scripts/StopaPhone.cs` (`ShowChat`, `ShowMessages`), `Scripts/StopaPhone.Layout.cs`, `Scripts/M08Run.cs`, `Localization/*.json`.
- **Odhad:** 2 h.

## T05 – Notifikačný banner (A2)

- **Čo:** Nahradiť dnešný toast bannerom zhora: ikona, appka, odosielateľ, text. Banner zmizne po 4 s, ďalší čaká vo fronte. Nezobrazí sa v otvorenej konverzácii, pri otvorenej lište, na zámke ani v notebooku. Ťuknutie otvorí konverzáciu. Zvuk notifikácie ostáva podľa nastavení.
- **Pre koho:** žiak.
- **Výsledok:** Správy prerušujú žiaka ako na skutočnom telefóne.
- **Kedy je hotové:**
  - V appke Kontakty príde banner od Dominika a ťuknutie otvorí chat s ním.
  - Dva bannery idú za sebou a neprekrývajú sa.
  - V notebooku sa banner nezobrazí.
  - Zhoda s mockupom `06-chat-banner-pise-A2-A5.png`.
- **Dotknuté súbory:** `Scripts/StopaPhone.cs` (`ShowToast`, `ClearToast`, `HandleM08Events`), `Scripts/StopaPhone.Layout.cs`.
- **Odhad:** 1,5 h.

## T06 – Notifikačná lišta (A0h)

- **Čo:**
  - Potiahnutie zhora (myš aj dotyk) otvorí lištu so 4 vizuálnymi prepínačmi a notifikáciami s obsahom, s tlačidlom „Vymazať všetko“. Ťuknutie na notifikáciu otvorí konverzáciu, potiahnutie hore lištu zavrie.
  - Na zámke sa lišta neotvára.
  - Prepínač Zvuk (tichý režim) iba vizuálne. Vibrácia a zvuk z A0j sú P2.
- **Pre koho:** žiak.
- **Výsledok:** Žiak si môže pozrieť všetky notifikácie bez otvárania appiek.
- **Kedy je hotové:**
  - Zhoda s mockupom `04-notifikacna-lista-A0h.png`.
  - Lišta ukazuje všetky neprečítané notifikácie.
  - „Vymazať všetko“ vynuluje odznaky.
  - Funguje myšou aj dotykom.
- **Dotknuté súbory:** `Scripts/StopaPhone.cs`, `Scripts/StopaPhone.Layout.cs`, `Localization/*.json`.
- **Odhad:** 2 h.

## T07 – Rozšírenie `m08.json` a schémy, čas scenára (Q5, A4, R22, R24, R25)

- **Čo:**
  - Rozšíriť `stopa-actions-v1` o voliteľné polia (spec §7.4) v parseri aj v behu.
  - Prepísať `m08.json`: časová os podľa spec §7.1, akcie a reakcie podľa §7.2 vrátane hovorov a hovoru cez Snapchat, odstrániť `ask_why` a `refuse_code`.
  - Hodnotenie podľa §7.3.
  - Fronta udalostí tiká od prvého vstupu do izby a stojí iba v menu a v pauze.
  - Rozohraný M08 sa neobnovuje, uloží sa iba dokončený výsledok.
- **Pre koho:** Matúš (dáta namiesto C#), Adam (test bodovania).
- **Výsledok:** Celé správanie M08 je v dátach a beží v čase, aj keď je žiak inde.
- **Kedy je hotové:**
  - Správa v 45 s príde, aj keď je žiak v izbe alebo v inej appke.
  - Kika a Basket sú v zozname ako staršie prečítané konverzácie.
  - Prípady `m09`–`m12`, `s01` a `s02` sa načítajú a hrajú ako vo v0.6.0 (bez zmeny ich JSON).
  - Po reštarte hry začne M08 odznova.
  - Overenie odložené z T05: dva bannery za sebou (napr. Dominik a mama) idú postupne a neprekrývajú sa. SMS s kódom príde ako banner s tlačidlom „Kopírovať kód“, ktoré zaznamená `copy_code`.
  - Konzola je bez chýb.
- **Dotknuté súbory:** `Scripts/ScenarioDefinition.cs`, `Scripts/M08Run.cs`, `Scripts/StopaPhone.cs` (`UpdateM08Events`, `HandleM08Events`), `Scripts/StopaPhone.Progress.cs`, `Scripts/StopaPhone.Activities.cs` (hovory), `Scripts/StopaRoom.cs` (štart času), `Resources/StopaScenarios/m08.json`, `Localization/*.json`.
- **Odhad:** 3 h.

## T08 – Odpoveď vlastným textom (A11)

- **Čo:**
  - V chate s Dominikom a s mamou nahradiť tlačidlá odpovedí textovým poľom (`TMP_InputField`), tlačidlom Odoslať, Enterom a tlačidlom Vložiť zo schránky.
  - Odoslanie spustí akciu `message` z T07.
  - Text je iba v pamäti a debrief ho ukáže ako dôkaz. Neukladá sa ani neexportuje.
  - Menu ⋮ so Zablokovať a Nahlásiť ostáva.
- **Pre koho:** žiak (princíp 1), Adam.
- **Výsledok:** Žiak píše vlastnú odpoveď a hra z nej sama určí výsledok.
- **Kedy je hotové:**
  - V chate nie sú navrhované odpovede.
  - „482 913“, „482913“, „482-913“ aj „482“ + „913“ dajú 2.1 = 0. Iná odpoveď dá 2, hovor cez Kontakty bez kódu dá 3.
  - „482“ samo vyvolá „A zvyšok?“.
  - Debrief ukáže text. V PlayerPrefs a v exporte text nie je.
  - Číslo na ikone Snapchatu počíta aj systémové upozornenia Snapchatu z reťaze následkov (napr. „Nové prihlásenie do tvojho účtu“), ako na Androide a v prototype.
  - Po reťazi následkov (Kika a systémové upozornenia) sa všetky karty v notifikačnej lište zmestia, alebo sa dá lištou posúvať. Nič nie je orezané.
  - Textové pole je vo všetkých konverzáciách vrátane Kiky a Basketu, ako v skutočnom Snapchate. Kika a Basket nereagujú, ich správy sa nebodujú ani neukladajú.
- **Dotknuté súbory:** `Scripts/StopaPhone.cs` (`ShowChat`, `PerformM08`), `Scripts/StopaPhone.Layout.cs`, `Scripts/StopaPhone.Activities.cs` (debrief), `Scripts/StopaPhone.Report.cs` (kontrola exportu), `Localization/*.json`.
- **Odhad:** 3 h.

## T09 – Odomknutie pozorovaním (C, R20, R23)

- **Čo:**
  - PIN `1904`, klávesnica bez OK s overením po 4. číslici, „Nesprávny PIN“ so zatrasením a 30 s čakanie po každom 5. zlom pokuse.
  - 2D vrstva odtlačkov na klávesoch 1, 9, 0 a 4, viditeľná iba pri zapnutej lampe. Lampa na začiatku nesvieti.
  - Pohľadnica na stole s 2D náhľadom a dočasnou textúrou.
  - Odstrániť lístok 4219, otáčanie modelu a lekciu „Kam patrí PIN?“.
  - Odsek k PIN-u v debriefe s počtom pokusov.
- **Pre koho:** žiak, Alex (podklad: PNG odtlačkov a grafika pohľadnice).
- **Výsledok:** PIN sa dá zistiť iba pozornosťou k okoliu.
- **Kedy je hotové:**
  - Pri vypnutej lampe odtlačky nie sú, pri zapnutej sú na 1, 9, 0 a 4.
  - Pohľadnica ukazuje 19. 4.
  - 1904 odomkne telefón, 5 zlých pokusov zamkne klávesnicu na 30 s.
  - Kód lístka, otáčania a lekcie je odstránený.
  - Po odomknutí sa v telefóne neobjaví lekcia „Kam patrí PIN?“ (R20). PIN sa vysvetlí až v debriefe.
  - `pin.note` a `pin.prompt` nespomínajú lístok ani otáčanie telefónu.
  - V izbe nie je tlačidlo „Otočiť“ ani lístok s PIN-om.
  - Dočasná textúra je v PR označená \[Predpoklad\].
  - Zhoda s mockupom `02-pin-odtlacky-C.png`.
- **Dotknuté súbory:** `Scripts/PhonePin.cs`, `Scripts/StopaPhone.Pin.cs`, `Scripts/StopaRoom.Inspect.cs`, `Scripts/StopaRoom.cs` (lampa), `Scripts/StopaRoom.Models.cs` (pohľadnica), `Scripts/StopaRoom.Clues.cs` (náhľad), `Scripts/StopaPhone.Activities.cs` (debrief), dočasná textúra v `Art/` (odtlačky, pohľadnica), `Localization/*.json`.
- **Odhad:** 3,5 h.

## T10 – „píše…“ (A5)

- **Čo:** Pred každou prichádzajúcou správou zobraziť „píše…“ v otvorenom chate aj v zozname konverzácií namiesto náhľadu. Trvanie je `min(3, 0,8 + 0,03 × dĺžka)` s, odvodené z `chat_reply` bez nového typu udalosti.
- **Pre koho:** žiak.
- **Výsledok:** Konverzácia pôsobí živo.
- **Kedy je hotové:** Indikátor sa zobrazí pred každou správou Dominika aj mamy. Po zablokovaní a pri zrušených udalostiach sa nezobrazí.
- **Dotknuté súbory:** `Scripts/StopaPhone.cs`, `Scripts/M08Run.cs`, `Localization/*.json`.
- **Odhad:** 1 h.

## T11 – Animácie a gestá (A0i)

- **Čo:**
  - Otvorenie appky zväčšením z ikony a zatvorenie späť do nej (asi 250 ms).
  - Gesto späť (potiahnutie od okraja: chat → zoznam → plocha) a domov (potiahnutie zdola), myšou aj dotykom.
  - Vysunutie bannera zhora.
  - Pri *Obmedziť pohyb* bez animácií.
- **Pre koho:** žiak.
- **Výsledok:** Telefón sa ovláda ako Android.
- **Kedy je hotové:**
  - Animácie bežia plynulo vo Windows builde.
  - Gestá fungujú myšou aj dotykom. `ReducedMotion` ich vypne.
  - ~~Po zavedení gesta späť sa znova posúdi dočasná šípka späť v zozname konverzácií (T04).~~ Uzavreté R33: šípka ostáva.
- **Dotknuté súbory:** `Scripts/StopaPhone.cs` (`Show`, `Update`), `Scripts/StopaPhone.Layout.cs`.
- **Odhad:** 2 h.

---

## Úlohy pre v0.8.0

### V08-01 – Zovšeobecniť živý telefón (R37)

- **Čo:** Odstrániť napojenie živého telefónu na M08, aby nový scenár s vlastnou odpoveďou nepotreboval zmenu v C#:
  - vlákna konverzácií (`ChatThreads` v `Scripts/StopaPhone.Android.cs`) brať z dát scenára,
  - text z textového poľa smerovať na akciu `kind: "message"` podľa jej `channel` v JSON, nie natvrdo v `SubmitComposer` (`chat_dominik` → `reply_dominik`, `chat_mama` → `reply_mom`),
  - scenár načítať podľa ID namiesto pevného `Resources.Load<TextAsset>("StopaScenarios/m08")` v `Scripts/StopaPhone.cs` a zovšeobecniť `M08Run`.
- **Pre koho:** programátor, autori ďalších scenárov.
- **Výsledok:** Nový scenár s vlastnou odpoveďou vznikne iba z JSON a textov v `sk.json` / `en.json` (TDD §10.5, kroky 1–4).
- **Kedy je hotové:** M08 sa hrá rovnako ako vo v0.7.0 (TC-V07-01 až TC-V07-18 prejdú). Skúšobný scenár s vlastným vláknom a akciou `message` funguje bez zmeny C#. Console je bez chýb.
- **Dotknuté súbory:** `Scripts/StopaPhone.Android.cs`, `Scripts/StopaPhone.cs`, `Scripts/M08Run.cs`, `Scripts/ScenarioDefinition.cs`, `Docs/TDD.md` §10.5.
- **Odhad:** [doplní programátor].
