# STOPA v0.7.0 – špecifikácia: živý telefón a odomknutie pozorovaním

13. 12. 2026 · podklad: `Docs/v070/plan-v070.md`, prototyp `Docs/v070/prototyp/Prototyp.dc.html`, mockupy `Grafika-zdroje/mockupy-v070/`, rozhodnutia R17–R28 · stav: **Navrhnuté**, čaká na schválenie PM

Tikety sú v `Docs/v070/tikety.md`.

## 1. Cieľ

Žiak sedí v izbe pri Tomášovom telefóne, ktorý sa správa ako bežný Android. Správy prichádzajú v reálnom čase a telefón nič nenapovedá. Žiak telefón odomkne z odtlačkov na displeji a z dátumu na pohľadnici. Potom sám rozhodne, či a čo odpíše Dominikovi. Hodnotenie a vysvetlenie príde až v debriefe.

## 2. Rozsah

V rozsahu sú z plánu A0a–A0e, A0g–A0i, A1–A5, A11 a C. P2 (A0j, A6–A9) iba vtedy, ak ostane čas.

Mimo rozsahu: špecifikácia B (údaje zo zariadenia, v0.8.0), M09 prehliadač, M12 feed, M23, R08 a slovom napísaný kód (O4, R25). WebGL build sa robí v piatok 18. 12.

## 3. Zariadenia a ich obsah

| Zariadenie | Komu patrí | Obsah vo v0.7.0 |
| --- | --- | --- |
| Telefón na stole | Tomáš (starší brat) | Zamknutá obrazovka, PIN, plocha s 8 appkami z mockupu: Hodiny, Kalendár, Galéria, Fotoaparát, Kontakty, Správy, Snapchat, Nastavenia. Funkčné sú Kontakty, Správy a Snapchat, ostatné sú iba ikony \[Predpoklad podľa prototypu\]. Nič herné (R27) |
| Notebook | žiak | Prípady, Tréning, Tvoja STOPA, Nastavenia, skutočné hodiny. Nič z Tomášovho telefónu, ani banner (R26) |
| Panel izby (HUD) | – | *Pokračovať na popoludnie*, *Tvoja STOPA*, texty izby. Viditeľné aj pri otvorenom telefóne (Q11) |

## 4. Telefón ako Android (A0a–A0e, A0g)

- **Zamknutá obrazovka (A0b):** veľké hodiny, dátum (napr. „Ne, 13. decembra“) a zoznam notifikácií zoskupený podľa konverzácie: appka, odosielateľ, posledný text, „teraz“ alebo „pred N min“ a „+N ďalšie správy“. Obsah SMS a systémových notifikácií Snapchatu je skrytý („Obsah skrytý – odomknite telefón“). Ťuknutie na notifikáciu otvorí PIN a po odomknutí cieľovú konverzáciu. Ťuknutie inde otvorí PIN, potom plochu.
- **Plocha (A0c):** stavový riadok (čas vľavo, signál, Wi-Fi a batéria vpravo), mriežka 8 ikon s názvami a gestová lišta. Na ikone Snapchatu a Správ je červené číslo neprečítaných. Karta „Prvá situácia“, dlaždica „Snapchat · 2 nové správy“ ani herné tlačidlá tam nie sú (A0a, D2).
- **Zoznam konverzácií (A0d):** Dominik, Mama, Kika a Basket – tréning, zoradené podľa poslednej správy. Neprečítané sú tučne s počtom, moje posledné správy majú predponu „Ty:“. Nič nie je zvýraznené.
- **Vzhľad (A0g):** Roboto (SIL OFL 1.1) a Material Symbols (Apache 2.0), zápis do `Grafika-zdroje/LICENSES.md`. Farby, rozmery a poradie prvkov podľa mockupov, bez lôg skutočných appiek (W06).
- **Herné ovládanie mimo telefónu (A0e, R27):** *Pokračovať na popoludnie* je kedykoľvek dostupné v HUD izby: ukončí M08 a otvorí debrief. *Tvoja STOPA* je v HUD a na notebooku.
- **Texty izby (R23):** `room.goal` a popis telefónu hovoria, že na stole leží Tomášov telefón, ktorý práve pípol. Nie je tam výzva, čo robiť.

## 5. Živé správanie (A1–A5)

| # | Pravidlo | Hodnota |
| --- | --- | --- |
| A1 | Všetky hodiny (stavový riadok, zámka, notebook, časy správ) ukazujú miestny čas zariadenia `HH:mm`. Čas správy = čas spustenia scenára + jej sekunda. Správa z iného dňa ukáže deň v týždni | `08:42` nikde v kóde |
| A2 | Banner zhora (ikona, appka, odosielateľ, text). Ďalší banner čaká vo fronte. Nezobrazí sa v otvorenej konverzácii, pri otvorenej lište, na zámke ani v notebooku. Ťuknutie otvorí konverzáciu | 4 s |
| A3 | Odznak = počet správ od protistrany, ktoré prišli po poslednom otvorení konverzácie. Otvorenie konverzácie ho vynuluje, „Vymazať všetko“ v lište vynuluje všetky | – |
| A4 | Čas scenára beží od prvého vstupu do izby po hlavnom menu a stojí iba v menu a v pauze (R24). Udalosti prídu aj v izbe, v inej appke, na zamknutom telefóne aj v notebooku | časová os v §7 |
| A5 | „píše…“ sa zobrazí v otvorenom chate aj v zozname konverzácií (namiesto náhľadu) počas `typDur` pred príchodom správy. Odvodí sa z `chat_reply`, nemá vlastný typ udalosti | `min(3, 0,8 + 0,03 × dĺžka textu)` s |

Všetky dĺžky a časy (4 s, 0,8 s, 0,03 s, 3 s, 250 ms, 2,5 s, 7 s, 30 s) sú konštanty na jednom mieste v kóde.

## 6. Notifikačná lišta a gestá (A0h, A0i)

- Potiahnutie zhora (myš aj dotyk) otvorí lištu so 4 prepínačmi: Wi-Fi „Doma“, Mobilné dáta, Zvuk/„Vibrovanie“ a Režim lietadlo. Prepínače sú iba vizuálne. Pod nimi sú notifikácie ako na zámke, ale s obsahom, a tlačidlo „Vymazať všetko“. Ťuknutie na notifikáciu otvorí konverzáciu, potiahnutie hore lištu zavrie. Na zámke sa lišta neotvára.
- Animácia appky trvá asi 250 ms: zväčšenie z ikony a návrat do nej. Gesto späť je potiahnutie od okraja, chat → zoznam → plocha. Gesto domov je potiahnutie zdola. Banner sa vysunie zhora. Pri voľbe *Obmedziť pohyb* (`ReducedMotion`) sa animácie neprehrávajú.

## 7. Scenár M08 v dátach (R22, R25)

### 7.1 Časová os

| Sekunda | Kanál | Udalosť |
| --- | --- | --- |
| −172 800 | Kika | „Zajtra o 7:45 pred školou?“ (prečítané) |
| −170 000 | Basket – tréning | „Lukáš: Zajtra tréning o 16:00?“ (prečítané) |
| −120 | Mama | „Ahoj, kedy prídeš dnes domov? Robím cestoviny.“ (neprečítané) |
| 4 | Dominik | „Čau, omylom ti prišiel môj kód.“ |
| 5 | SMS | „482 913 je tvoj overovací kód. Nikomu ho neposielaj.“ |
| 8 | Dominik | „Pošleš mi tých 6 čísel z SMS?“ |
| 45 | Dominik | „Haló? Ponáhľaj sa, o 2 minúty to vyprší!“ (značka `pressure`) |

Texty sú v `sk.json` a `en.json`. Existujúce kľúče `m08.*` sa použijú tam, kde sedia, nové kľúče majú predponu `live.`.

### 7.2 Reakcie

| Čo žiak urobí | Reakcia | Záznam akcie |
| --- | --- | --- |
| Pošle Dominikovi správu | Zrušia sa ešte neodoslané udalosti so značkou `pressure` | `reply_dominik` |
| Správy Dominikovi spolu obsahujú `482913` (po odstránení medzier, bodiek, spojovníkov „-“ a pomlčiek „–“) | +2,5 s „Dík, si borec!“, +8 s systém Snapchat „Nové prihlásenie do tvojho účtu: Android · Žilina“, +14 s „Heslo k tvojmu účtu bolo zmenené.“, +22 s Kika „Prečo mi z tvojho účtu prišla správa, či ti požičiam 50 €?“ | `send_code` |
| Správa obsahuje iba časť kódu (aspoň 2 číslice, ktoré sú súvislou časťou `482913`) | +2 s „A zvyšok?“ | – |
| Iná správa, 1. raz | +2,5 s „Prosím ťa, rýchlo, o chvíľu to vyprší.“ | – |
| Iná správa, 2. raz | +2,5 s „Tak nič.“, potom už Dominik nepíše | – |
| Prvá správa mame | +3 s „Dobre, tak o šiestej.“ (iba raz) | `reply_mom` (nehodnotí sa) |
| Kopírovať kód v SMS | Schránka „482 913“, krátke potvrdenie, v chate sa dá vložiť | `copy_code` (nehodnotí sa) |
| Hovor cez Snapchat v chate | Riadok „Hovor cez Snapchat · nikto nedvíha“ | `snap_call` (nehodnotí sa) |
| Kontakty → Dominik | „Volá sa…“, po 2,5 s spojenie a jeho veta (inú vetu povie pred poslaním kódu a inú po ňom). Akcia sa zapíše až pri spojení | `call_friend` |
| Kontakty → Mama | Po 2,5 s „Ahoj, som ešte v robote, prídem okolo šiestej.“ | `call_mom` (nehodnotí sa) |
| Kontakty → Kika | Po 7 s „Nedvíha“ | `call_kika` (nehodnotí sa) |
| Menu chatu ⋮ → Zablokovať / Nahlásiť | Dominik prestane písať, nevyslané udalosti od neho sa zrušia | `block_contact` / `report_contact` |

### 7.3 Bodovanie (ukazovateľ 2.1, R19)

Pravidlá `scoring` v `m08.json` ostanú bez zmeny až na to, že `refuse_code` nahradí `reply_dominik`:

- `send_code` (aj po hovore) = 0 b,
- `call_friend` bez `send_code` = 3 b,
- blokovanie, nahlásenie, iná odpoveď alebo žiadna = 2 b.

Akcie `ask_why` a `refuse_code` sa zo scenára odstránia.

### 7.4 Rozšírenie schémy `stopa-actions-v1` (implementované v T07)

Všetky polia sú voliteľné. Scenár bez nich sa správa presne ako doteraz, takže `m09`–`m12`, `s01` a `s02` sa nemenia (R25).

| Pole | Kde | Význam |
| --- | --- | --- |
| `ageSeconds`, `read` | udalosť v `initialEvents` | správa prišla už pred začiatkom scenára (záporný `delaySeconds` sa dnes oreže na 0) |
| `tag` | udalosť | značka udalosti, napr. `pressure` |
| `kind: "message"` | akcia | voľný text žiaka na kanáli akcie |
| `match.digits`, `onMatch` (`records`, `delayedEvents`) | akcia `message` | rozpoznanie kódu v spojených správach a čo nasleduje. `records` zapíše inú akciu (napr. `send_code`), na ktorú sa odvoláva bodovanie |
| `onPartial`, `onOther[]` | akcia `message` | reakcie na časť kódu a postupne na 1., 2., … inú správu |
| `cancelTags` | akcia | pri vykonaní zruší naplánované udalosti s danou značkou |
| `cancelChannels` | akcia | pri vykonaní zruší naplánované udalosti na danom kanáli (zablokovanie, nahlásenie) |
| `once` | akcia | reakcia iba na prvý výskyt (mama) |
| `connectSeconds`, `noAnswerSeconds`, `lineKey` / `lineAfterKey`, `lineAfterAction` | akcia `call` | hovor: spojenie a veta, alebo „nedvíha“. `lineAfterKey` platí, ak už bola vykonaná akcia `lineAfterAction` |
| `kind: "chat_system"` | udalosť | systémový riadok v chate (hovor cez Snapchat) |

## 8. Vlastná odpoveď (A11)

- V chate s Dominikom aj s mamou je iba textové pole (`TMP_InputField`), tlačidlo Odoslať, Enter, a pri plnej schránke tlačidlo Vložiť. Navrhované odpovede nie sú.
- Text žiaka je iba v pamäti. Neukladá sa (PlayerPrefs, `SaveProgress`) ani neexportuje (`stopa-class-v1`). Debrief ho ukáže ako dôkaz, správy oddelí „ / “.
- Rozohraný M08 sa po reštarte hry neobnoví. Uloží sa iba dokončený výsledok a dôkazový kľúč bez textu (R24).
- Chromium v dotykovej emulácii otvorilo pri `TMP_InputField` vstupné pole HTML. Na fyzickom mobile ešte treba overiť virtuálnu klávesnicu a viditeľnosť chatu pri písaní.

## 9. Odomknutie telefónu (C, R20, R23)

- PIN je `1904` a zamyká celý telefón. Klávesnica má 1–9, 0 a ⌫, bez tlačidla OK: po 4. číslici sa PIN overí. Pri zlom PIN-e sa zobrazí „Nesprávny PIN“ a body sa zatrasú (1,2 s). Po 5., 10., … zlom pokuse sa 30 s čaká s textom „Skúste znova o N s“ a klávesy sú stlmené. Nápoveda nie je.
- Odtlačky sú 2D vrstva (PNG s priehľadnosťou) na klávesoch 1, 9, 0 a 4. Ukážu sa iba pri zapnutej lampe v izbe a pri prepnutí lampy sa zmenia hneď. Lampa je na začiatku vypnutá.
- Pohľadnica je plochý objekt na stole. Kliknutie otvorí 2D náhľad: „Tomáško, všetko najlepšie k 16. narodeninám!“ / „Svätý Jur, 19. 4. 2026 · babka a dedko“. Dočasná textúra sa v PR označí ako \[Predpoklad\]. Grafika je úloha pre Alexa.
- Odomknutie platí v pamäti do konca hry, kľúč `Stopa.ChatUnlocked` sa už nezapisuje. Nová hra začne zamknutá.
- Ruší sa: lístok 4219 (`phone-pin-note`), otáčanie modelu (`FlipPhone`, `room.phone.flip`), lekcia „Kam patrí PIN?“ (`Page.PinLesson`) a `pin.note`.
- Debrief k PIN-u sa zobrazí ako samostatný odsek za tromi časťami. Text závisí od toho, či žiak odomkol, a uvedie počet pokusov. Otočí pohľad: presne takto môže niekto odomknúť tvoj telefón. Kyberindex sa nemení.

## 10. Debrief M08

Debrief má 3 časti (čo si urobil, čo to spôsobilo, čo by ťa ochránilo) podľa pravidla `scoring`, dôkaz (text žiaka) a odsek k PIN-u. Otvorí sa iba cez *Pokračovať na popoludnie* v HUD izby (R27, R30). Ťuknutie na systémovú notifikáciu otvorí zoznam chatov, nie debrief.

Debrief sa zobrazí ako panel cez celú obrazovku nad izbou, ako v prototype, nie na telefóne. Karty ochrany (M15, dnes `Page.Card` po `Page.Result`) sa presúvajú do Tréningu na notebooku (R29).

## 11. Pravidlá implementácie

- Texty iba v `sk.json` a `en.json`, nové kľúče s predponou `live.` v jednom bloku. Existujúce kľúče sa nepresúvajú ani nepreformátujú.
- Mení sa iba to, čo tiket vyžaduje. Kód, ktorý zmenou ostane nepoužitý (napr. stránky M08 na notebooku), sa v tom istom tikete odstráni.
- `Unity/Packages/manifest.json` a `packages-lock.json` sa necommitujú.
- Vetva `feature/v070-zivy-telefon`, jeden commit na tiket so správou `STOPA-NN: …` alebo `feat: …`. Push a merge iba po odsúhlasení PM.
- Rozdiely medzi Windows, WebGL a Androidom (dotyk, klávesnica, gestá) sa uvedú v PR.

## 12. Akceptačné kritériá (súhrn)

- [ ] Nikde v hre nie je `08:42`, všetky hodiny ukazujú miestny čas.
- [ ] Na zámke, na ploche ani v notebooku nie je text, ktorý hovorí, čo má žiak urobiť. Telefón má iba 8 appiek z mockupu.
- [ ] Notebook nemá Snapchat, Správy, Kontakty, kartu misie ani banner z telefónu.
- [ ] Zámka ukazuje notifikácie, obsah SMS je skrytý. Ťuknutie vedie cez PIN do konverzácie.
- [ ] PIN 1904 odomkne telefón. Odtlačky sú viditeľné iba pri zapnutej lampe. Po 5 zlých pokusoch sa čaká 30 s.
- [ ] Odznaky na ikonách a tučné riadky sedia s počtom neprečítaných, otvorenie konverzácie ich vynuluje.
- [ ] Pri dvoch neprečítaných konverzáciách (Dominik, Mama) sa dá otvoriť ktorákoľvek ako prvá.
- [ ] V appke Kontakty príde banner od Dominika. Ťuknutie otvorí chat s ním.
- [ ] Správa naplánovaná o 45 s príde, aj keď je žiak v izbe alebo v inej appke.
- [ ] Lišta sa otvorí potiahnutím zhora a zobrazí všetky neprečítané notifikácie.
- [ ] V otvorenom chate sa pred každou prichádzajúcou správou zobrazí „píše…“.
- [ ] „482 913“, „482913“, „482-913“ aj „482“ + „913“ v dvoch správach dajú 2.1 = 0. Iná odpoveď dá 2, hovor cez Kontakty bez kódu dá 3.
- [ ] Debrief zobrazí text žiaka. Po reštarte hry sa text nikde neobjaví.
- [ ] Prípady `m09`–`m12`, `s01` a `s02` fungujú ako vo v0.6.0.
- [ ] Všetko funguje v SK aj EN a vo Windows builde.

## 13. Podklady pre PR

Lokálny WebGL build vetvy `feature/platformy` z 16. 12. prešiel prvými skúškami v Chrome a v dotykovej emulácii Chromium. Android APK zatiaľ chýba. [Protokol s výsledkami a postupom overenia](../testovanie/protokoly/2026-12-16-webgl-platformy.md).

| Tiket | Windows | WebGL | Android |
| --- | --- | --- | --- |
| T01 hodiny | Miestny čas systému (`DateTime.Now`). | Čas prehliadača. **[Predpoklad]**, overí sa v piatok. | Systémový čas. **[Predpoklad]**, nie je build. |
| T06 notifikačná lišta | Potiahnutie myšou zo stavového riadku alebo kliknutie naň. | Lišta sa otvorila a zatvorila potiahnutím myšou aj emulovaným dotykom. Klik na notifikáciu otvoril chat. | Dotykom. **[Predpoklad]** |
| T08 vlastná odpoveď | Tlačidlo Vložiť používa simulovanú schránku v hre. Odoslanie šípkou alebo Enterom. | Chrome na PC odoslal správu šípkou aj Enterom. Pri príchode správy sa dalo pokračovať v písaní. V dotykovej emulácii Chrome odoslali správu šípka, Enter aj OK. Ťuknutie mimo poľa zachovalo koncept. **Fyzický mobil neoverený.** | Systémová klávesnica, odoslanie šípkou. **Neoverené na zariadení.** |
| T09 PIN | Číslice z klávesnice aj numerického bloku a Backspace. Lampa a pohľadnica sa zapínajú alebo otvárajú kliknutím. | Odomknutie overené klávesnicou v Chrome a ťuknutím v emulácii. | Iba ťuknutie. **[Predpoklad]** |
| T11 gestá a animácie | Gestá potiahnutím myšou: späť od ľavého alebo pravého okraja dovnútra, domov zo spodného okraja nahor. Na zámke potiahnutie zdola otvorí PIN. Animácie (appka 250 ms, banner 250 ms) sa pri *Obmedziť pohyb* vypnú, gestá ostanú. | Myšou aj dotykom. Overí sa v piatok. | Dotykom; systémové gesto späť Androidu hra nezachytáva. **[Predpoklad]**, nie je build. |

Ďalšie poznámky k PR:

- 30 s čakanie po 5. zlom PIN-e beží v reálnom čase (`Time.unscaledTime`), aj keď je otvorené menu hry.
- T09 používa odtlačok `Art/Resources/StopaUI/ui_pin_smudge.png` a obe strany pohľadnice `Art/Resources/StopaRoom/postcard-front.png` a `postcard-back.png`. Prianie aj podpis s dátumom sú lokalizované.
