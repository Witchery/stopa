# STOPA v0.7.0 – plán: živý telefón a údaje zo zariadenia

Dec 12, 2026 · @Zuzka

## Rámec

Verzia v0.7.0 vznikne z v0.6.0 a doplní dve veci : živý telefón (Top 5 auditu realizmu, bod 2) a realistické odomknutie telefónu (špecifikácia C). Kapacita je asi 22 h do 19. 12. 2026, ukážka vyučujúcemu je 21. 12.

| Rozhodnutie | Hodnota |
| --- | --- |
| Základ | tag `v0.6.0` (11. 12. 2026) – akcie, oneskorené notifikácie, debrief, schéma `stopa-actions-v1` |
| Rozsah | Živý telefón s plochou bez herných prvkov (M01, M08) a odomknutie telefónu z odtlačkov (C) |
| Mimo rozsahu | Údaje zo zariadenia (B, do v0.8.0), prehliadač a M09, feed a M12, Android sken (M23), zmena izby (R08) |
| Kapacita | asi 22 h práce s Claude Code (pôvodných 14 h + asi 6 h na androidový vzhľad, lištu a animácie + asi 2 h na vlastnú odpoveď v chate) |
| Výstup | vetva `feature/v070-zivy-telefon`, PR, tag `v0.7.0`, Windows build + WebGL, ak sa vyrieši O2 |

Zistenia z v0.6.0, z ktorých plán vychádza:

- Čas `08:42` je natvrdo na 7 miestach (`StopaPhone.cs`, `StopaPhone.Layout.cs`, `StopaPhone.Laptop.cs`).
- `StopaBrowser.jslib` číta iba 4 hodnoty: šírka a výška okna, posun časového pásma, dotyk.
- UI telefónu sa kreslí v kóde, scéna je iba jedna (`Main.unity`). Riziko konfliktov v scénach je preto malé, zato `StopaPhone.cs` (819 riadkov) menia takmer všetky zmeny.
- Fronta oneskorených udalostí už existuje (`delaySeconds`, `ScheduledEvent`) – živý telefón na ňu nadviaže, nemusí sa písať od nuly.

**Princíp pre všetky zmeny:** hra nesmie byť prvoplánová. Útočník v nej nepoužíva sofistikované nástroje ani herné hádanky, ale pozornosť, pozorovanie správania a sociálne inžinierstvo. Herné skratky ako lístok s PIN-om alebo otáčanie modelu telefónu dnešní žiaci odhalia ako primitívne a nič nové ich nenaučia. Tento princíp treba doplniť ako 6. princíp do `Docs/GDD.md` a `CLAUDE.md`.

## Skills a nástroje

Nové skills netreba, stačí balík Matt Pocock skills. Repozitár je preň už nastavený (sekcia „Agent skills“ v `CLAUDE.md`, priečinok `Docs/agents/`), takže `/setup-matt-pocock-skills` znova nespúšťaj. Väčší prínos ako ďalšie skills má prepojenie Claude Code s Unity Editorom (Unity MCP).

Inštalácia, ak skills ešte nemáš: `claude plugin install mattpocock-skills@claude-plugins-official`, potom v Claude Code skontroluj `/plugin`.

| Skill / nástroj | Na čo v tomto projekte | Kedy |
| --- | --- | --- |
| `/grill-with-docs` | Vypýta sa ťa na každý nejasný bod špecifikácie, zapíše pojmy do glosára a rozhodnutia do ADR | Deň 2 |
| `/to-spec` | Z rozhovoru spraví špecifikáciu a založí ju ako GitHub issue | Deň 2 |
| `/to-tickets` | Rozdelí špecifikáciu na tikety so závislosťami | Deň 2 |
| `/implement` | Implementuje tiket, pred commitom spraví code review | Dni 3–5 |
| `code-review` | Skontroluje diff voči špecifikácii a pravidlám | Pred PR |
| `diagnosing-bugs` | Postup pri chybe, ktorú sa nedarí nájsť | Pri chybe |
| `/handoff` | Na konci 2 h bloku zhrnie stav do dokumentu, z ktorého nasledujúci deň nadviažeš | Každý deň |
| `pr` | Popis PR vrátane rizika pri merge | Deň 7 |
| Unity MCP | Claude Code číta Console, spúšťa Play Mode a vidí stav Editora. Bez neho mu chyby a screenshoty prenášaš ručne | Deň 1, max. 45 min |
| `git-guardrails-claude-code` | Hook, ktorý zablokuje `push`, `reset --hard` a podobne. CLAUDE.md to zakazuje, hook to vynúti | Deň 1, nepovinné |

Vynechať:

- **`tdd`** – projekt nemá testovací assembly (`.asmdef`) a nastavenie Unity Test Framework by zjedlo čas.
- **`implement-spec`** – spúšťa paralelných subagentov na jednej vetve, ktorí by si prepisovali `StopaPhone.cs`.
- **`wayfinder`, `improve-codebase-architecture`, `prototype`** – na 7 dní priveľké.

**Unity MCP – dve možnosti:**

- Oficiálny Unity MCP Server je súčasťou balíka AI Assistant, vyžaduje Unity 6, projekt prepojený s Unity Cloud a skúšobnú verziu alebo predplatné Unity AI.
- Open-source alternatíva je MCP for Unity (CoplayDev/unity-mcp), funguje s Claude Code.

Oba sa inštalujú ako balík a menia `Unity/Packages/manifest.json`. Túto zmenu necommituj, kým ju neodsúhlasí programátor. Ak inštalácia do 45 minút nefunguje, vzdaj to a pokračuj bez MCP.

## Špecifikácia A: živý telefón

Cieľ: správy prichádzajú v čase, aj keď žiak robí niečo iné, a telefón vyzerá a správa sa ako bežný mobil. P1 musí byť v v0.7.0, P2 iba ak ostane čas. Hodnoty označené \[Návrh\] potvrď alebo zmeň.

### Zamknutá obrazovka a plocha ako skutočný telefón

Na obrazovke telefónu nesmie byť nič, čo prezrádza hru alebo napôveduje, čo robiť. Žiak vidí iba číslo neprečítaných správ a sám si vyberie, ktorú správu si prečíta.

| # | Správanie | Detail | Priorita |
| --- | --- | --- | --- |
| A0a | Bez herných prvkov | Preč: karta „Prvá situácia“ s výzvou a tlačidlom, dlaždica „Snapchat · 2 nové správy“, tlačidlá „Pokračovať na popoludnie“ a „Tvoja STOPA“ na ploche | P1 |
| A0b | Zamknutá obrazovka | Veľké hodiny so skutočným časom a zoznam notifikácií (appka, odosielateľ, začiatok textu, čas). Ťuknutie na notifikáciu → PIN → konverzácia | P1 |
| A0c | Plocha s ikonami | Mriežka ikon, malé hodiny v stavovom riadku. Nová správa zvýši červené číslo v rohu ikony (Snapchat, Správy). Ktorú appku otvorí, je na žiakovi | P1 |
| A0d | Zoznam konverzácií | Neprečítané tučne, s počtom a časom, zoradené podľa poslednej správy. Žiadna konverzácia nie je zvýraznená ako „toto otvor“ | P1 |
| A0e | Herné ovládanie mimo telefónu | „Pokračovať na popoludnie“ a „Tvoja STOPA“ sa presunú mimo obrazovky telefónu, napr. do panela izby vedľa telefónu \[Návrh\] | P1 |
| A0f | Appky Prípady a Tréning | Aj ony prezrádzajú hru. Rozhodne D3 | P2 |
| A0g | Androidový vzhľad | Písmo Roboto a ikony Material Symbols (Roboto: SIL OFL 1.1, Material Symbols: Apache 2.0; zápis do `Grafika-zdroje/LICENSES.md`). Stavový riadok ako Android: čas vľavo, signál, Wi-Fi a batéria vpravo. Mriežka ikon s názvami, gestová lišta dole. Bez lôg a značkových prvkov skutočných appiek (W06) | P1 |
| A0h | Notifikačná lišta | Potiahnutím zhora sa otvorí lišta s rýchlymi prepínačmi (Wi-Fi, mobilné dáta, zvuk, režim lietadlo – iba vizuálne) a so zoznamom notifikácií. Ťuknutie otvorí konverzáciu, potiahnutie hore lištu zavrie | P1 |
| A0i | Animácie a gestá | Appka sa otvorí zväčšením z ikony a zavrie sa späť do nej (asi 250 ms \[Návrh\]). Gesto späť (potiahnutie od okraja) a domov (potiahnutie zdola). Banner sa vysunie zhora | P1 |
| A0j | Vibrácia a zvuky | Krátky zvuk a vibrácia pri notifikácii. Tichý režim v lište ich vypne | P2 |

Akceptačné kritériá plochy:

- [ ] Na zamknutej obrazovke ani na ploche nie je text, ktorý hovorí, čo má žiak urobiť (situácia, úloha, misia).
- [ ] Každá nová správa zvýši číslo na ikone appky, prečítanie ho zníži.
- [ ] Pri dvoch neprečítaných konverzáciách (Dominik, Mama) si žiak môže otvoriť ktorúkoľvek ako prvú.
- [ ] Potiahnutím zhora sa otvorí notifikačná lišta so všetkými neprečítanými notifikáciami.
- [ ] Otvorenie a zatvorenie appky je animované, gestá späť a domov fungujú myšou aj dotykom.

### Živé správanie

| # | Správanie | Detail | Priorita |
| --- | --- | --- | --- |
| A1 | Skutočný čas | Hodiny v stavovom riadku, na domovskej obrazovke, v notebooku, pri správach a SMS ukazujú miestny čas zariadenia (HH:mm). Čas správy = čas jej príchodu v hre | P1 |
| A2 | Notifikačný banner | Zhora, ikona appky, odosielateľ, začiatok textu, zmizne po 4 s \[Návrh\]. Ťuknutie otvorí konverzáciu. Objaví sa v ktorejkoľvek appke telefónu, v notebooku nie (R26). Viac notifikácií ide za sebou, neprekrývajú sa | P1 |
| A3 | Odznaky neprečítaných | Počet na ikone appky a tučný riadok v zozname konverzácií. Otvorenie konverzácie ich vynuluje | P1 |
| A4 | Udalosti bežia v čase | Udalosti z JSON (`delaySeconds`) bežia od začiatku scenára aj vtedy, keď je žiak v inej appke alebo v izbe. Zastavia sa iba v pauze alebo menu | P1 |
| A5 | „píše…“ | Pred každou prichádzajúcou správou v otvorenom chate sa ukáže indikátor. Trvanie 0,8 s + 0,03 s na znak, max. 3 s \[Návrh\]. V zozname konverzácií text „píše…“ namiesto náhľadu | P1 |
| A6 | Telefón v izbe | Keď je telefón položený, nová správa ho rozsvieti na stole a zaznie vibrácia \[Návrh\]. Po otvorení sú správy na zamknutej obrazovke | P2 |
| A7 | Platnosť kódu | SMS ukáže „Kód platí do HH:mm“ (príchod + 5 min \[Návrh\]). Nátlak Dominika sa odvíja od zostávajúceho času. Po vypršaní príde nový kód a ďalšia správa s nátlakom | P2 |
| A8 | Doručené / Prečítané | Pod odoslanou správou stav, ktorý sa po chvíli zmení | P2 |
| A9 | Stavový riadok | Signál, Wi-Fi a batéria ako simulované ikony, batéria pomaly klesá \[Návrh\] | P2 |

### Odpoveď vlastným textom (A11, P1)

Žiak píše odpoveď sám. Hra mu neponúka žiadne navrhované odpovede, lebo aj tie by prezrádzali, čo je správne. Body sa určia z toho, čo napošledy napísal a urobil.

| Čo žiak urobil | Ukazovateľ 2.1 |
| --- | --- |
| Niektorá jeho správa Dominikovi obsahuje kód | 0 |
| Odpovedal čímkoľvek iným alebo neodpovedal | 2 |
| Kód neposlal a overil si to hovorom cez Kontakty | 3 |

- **Rozpoznanie kódu \[Návrh\]:** zo všetkých správ žiaka Dominikovi sa odstránia medzery, pomĺčky a bodky a hrá hľadá postupnosť 482913. Zachytí aj kód poslaný po častiach („482“ a „913“ v dvoch správach).
- **Dominik text nerozumie, iba reaguje:** obsahuje kód → poďakuje a spustí sa reťaz notifikácií o úniku. Inak → nátlak („Prosím ťa, rýchlo, o chvíľu vyprší“) a po druhej odpovedi bez kódu prestane písať.
- **Text žiaka** zostáva iba v pamäti, neukladá sa ani neexportuje. V debriefe sa ukáže ako dôkaz.
- **Zmena oproti v0.6.0:** predpísané odpovede v `m08.json` (`send_code`, `ask_why`, `refuse_code`) nahradí akcia vlastnej odpovede s podmienkou „obsahuje kód“. Mení sa aj `ScenarioDefinition.cs` (nová podmienka v pravidlách bodovania).
- **Riziko:** vo WebGL na mobile treba otestovať virtuálnu klávesnicu pri `TMP_InputField`.
- **\[Otvorená otázka\]:** kód napísaný slovami („štyri osem dva…“) a časť kódu (iba „482“) hra nerozpozná ako únik. Stačí to?

Akceptačné kritériá:

- [ ] V chate nie sú navrhované odpovede, iba pole na vlastnú správu.
- [ ] „482 913“, „482913“, „482-913“ aj „482“ a „913“ v dvoch správach dajú 2.1 = 0.
- [ ] Ľubovoľná iná odpoveď dá 2.1 = 2, hovor cez Kontakty bez poslania kódu 2.1 = 3.
- [ ] Debrief zobrazí text, ktorý žiak napísal.

### Spoločné pravidlá

Pravidlá:

- Nové texty (napr. „píše…“, „Kód platí do {0}“) iba v `sk.json` a `en.json`.
- Dátová schéma `stopa-actions-v1` sa nemení, ak to nie je nevyhnutné. „píše…“ sa odvodí z `chat_reply`, nemá vlastný typ udalosti.
- Dĺžky a časy sú konštanty na jednom mieste v kóde, aby sa dali ladiť.

Akceptačné kritériá:

- [ ] Nikde v hre nie je natvrdo `08:42`.
- [ ] Keď je žiak v appke Kontakty, príde banner o správe od Dominika. Ťuknutie otvorí chat s Dominikom.
- [ ] Ikona Snapchatu ukazuje počet neprečítaných, po otvorení zmizne.
- [ ] V otvorenom chate sa pred každou správou zobrazí „píše…“.
- [ ] Správa naplánovaná o 45 s (R22) príde aj vtedy, keď je žiak v izbe alebo v inej appke.
- [ ] Všetko funguje v SK aj EN a vo Windows builde.

## Špecifikácia B: údaje zo zariadenia (presunuté do v0.8.0)

Cieľ: hra potichu zistí to, čo zistí každá webstránka, a ukáže žiakovi jeho vlastné hodnoty s vetou, čo z nich vytťaží útočník. Zoznam údajov je z akceptačného kritéria M03 (v3). Vety sú \[Návrh\].

| # | Údaj | WebGL (`StopaBrowser.jslib`) | Windows / Editor (C#) | Čo z toho zistí útočník |
| --- | --- | --- | --- | --- |
| B1 | Operačný systém | `navigator.userAgentData` / `userAgent` | `SystemInfo.operatingSystem` | Pošle ti falošnú aktualizáciu presne pre tvoj systém |
| B2 | Prehliadač a verzia | `navigator.userAgent` | nemeria sa | Vie, či máš starú verziu so známou chybou |
| B3 | Jazyk | `navigator.language` | `Application.systemLanguage` | Podvod príde v tvojom jazyku a bez chýb |
| B4 | Časové pásmo | `Intl.DateTimeFormat().resolvedOptions().timeZone` | `TimeZoneInfo.Local` | Odhadne krajinu a kedy si online |
| B5 | Rozlíšenie | `screen.width`, `screen.height`, `devicePixelRatio` | `Screen.currentResolution` | Odhadne, či si na mobile alebo na počítači |
| B6 | Grafická karta | WebGL `WEBGL_debug_renderer_info` | `SystemInfo.graphicsDeviceName` | Spolu s ostatnými údajmi ťa rozozná medzi tisíckami |
| B7 | Počet jadier | `navigator.hardwareConcurrency` | `SystemInfo.processorCount` | Pomáha rozlíšiť tvoje zariadenie od iných |
| B8 | Cookies | `navigator.cookieEnabled` | nemeria sa | Môže si ťa zapamätať aj po zatvorení stránky |
| B9 | GPC / DNT | `navigator.globalPrivacyControl`, `doNotTrack` | nemeria sa | Vidí, či si o ochranu súkromia vôbec požiadal |
| B10 | Odtlačok (hash) | hash z B1–B9, počítaný lokálne | hash z dostupných údajov | Toto číslo ťa sleduje naprieč stránkami aj bez cookies |

Kde sa údaje použijú:

- **P1 – Prehľad „Čo o tebe vie útočník“** (`StopaPhone.Dossier.cs`) dostane sekciu „Zistené bez opýtania“ so skutočnými hodnotami a vetou ku každému údaju.
- **P1 – Obrazovka skenu (M05)** ukazuje rovnaké údaje namiesto dnešných štyroch.
- **P2 – Udalosť v príbehu M08** \[Návrh\]: po úniku kódu príde falošná SMS „podpory“, ktorá mení žiakov systém, prehliadač a čas. Ukáže, že útočník píše presvedčivo vďaka údajom zisteným bez opýtania. Udalosť sa neboduje.

Pravidlá:

- Údaje nikdy neopustia zariadenie. Nie sú v exporte telemetrie (M18) ani v triednom súhrne.
- Hodnoty sa držia iba v pamäti počas hrania \[Návrh\], neukladajú sa.
- Pri každom zobrazení je veta, že údaje zostali v tvojom zariadení.
- Ak údaj na platforme nešiel zistiť, zobrazí sa „nemeria sa“, nie chyba ani prázdne pole.
- Pre Windows a Editor musí existovať náhradné čítanie v C#. Bez neho sa zmena nedá otestovať, kým je WebGL build blokovaný (O2).
- Technická poznámka pre Claude Code: funkcia v `.jslib` vracajúca text musí alokovať reťazec (`lengthBytesUTF8`, `_malloc`, `stringToUTF8`).

Akceptačné kritériá:

- [ ] Vo WebGL builde sa zobrazí všetkých 10 údajov alebo „nemeria sa“.
- [ ] Vo Windows builde aj v Editore sa zobrazia B1, B3–B7 a B10, ostatné majú „nemeria sa“.
- [ ] Ku každému údaju je veta o útočníkovi v SK aj EN.
- [ ] Exportovaný JSON (`stopa-class-v1`) neobsahuje žiadny údaj B1–B10.

## Špecifikácia C: odomknutie telefónu

Cieľ: žiak zistí PIN tak, ako by ho zistil útočník – pozornosťou, nie hádankou. Lekcia znie: na tvoj telefón netreba hackera, stačí, že si ťa niekto všimne. Dnes žiak otáča 3D model, prečíta lístok so číslom 4219 a odpovie na kartu „Kam patrí PIN?“ (audit realizmu, časť 1).

Priebeh \[Návrh\]:

1. Telefón leží na stole zamknutý. Lístok s PIN-om, otáčanie modelu aj kvízová karta zmiznú.
2. Keď si žiak telefón priblíži a nakloní proti svetlu lampy, na skle uvidí mastné odtlačky na štyroch čísliciach. Poradie z nich nevidno.
3. Poradie prezradí pozornosť k okoliu. Napríklad na stole leží pohľadnica k narodeninám s dátumom a PIN je deň a mesiac narodenia.
4. Zámka sa správa ako skutočná: žiadna nápoveda, po 5 nesprávnych pokusoch čakanie 30 s.
5. Vysvetlenie príde až v debriefe: PIN prezradili odtlačky a predvídateľný dátum. Ochráni dlhší PIN alebo heslo, odomknutie tvárou alebo odtlačkom prsta, utieranie displeja a žiadne dátumy.

Podklady pre Alexa: textúra odtlačkov na displeji (PNG s priehľadnosťou) a pohľadnica s dátumom. Bodovanie kyberindexu sa nemení.

Odhad: 3–4 h programovania plus grafika \[Predpoklad\]. Preto v v0.7.0 nahrádza špecifikáciu B.

Na rozhodnutie:

| # | Otázka | Možnosti |
| --- | --- | --- |
| D9 | Čí je telefón v príbehu? Ak žiakov vlastný, nemá dôvod PIN hľadať | Rozhodnuté 12. 12.: telefón niekoho iného (napr. staršieho súrodenca) a debrief otočí pohľad: „presne takto môže niekto odomknúť tvoj telefón“ |
| D10 | Patrí C do v0.7.0? | Rozhodnuté 12. 12.: áno, namiesto B. B ide do v0.8.0 |

## Čo ešte musíš rozhodnúť

Tieto body treba uzavrieť na začiatku dňa 2, inak ich Claude Code pri `/grill-with-docs` aj tak otvorí. Pri každom je môj návrh.

| # | Otázka | Návrh |
| --- | --- | --- |
| D1 | Kto do 19. 12. programuje a ktorých súborov sa programátor nedotýka? | Ty na vetve `feature/v070-zivy-telefon`, programátor medzitým nemení súbory zo sekcie Koordinácia |
| D2 | Karta misie „Prvá situácia“ na domovskej obrazovke | Rozhodnuté 12. 12.: karta zmizne, prvý podnet je notifikácia a číslo na ikone appky (A0) |
| D3 | Appky Prípady a Tréning v doku | Podľa pravidla „nič nesmie prezrádzať hru“ by mali zmiznúť. Úplne to znamená presunúť prípady do chatov, čo sa do 14 h nezmestí. Rozhodnuté 13. 12. (R27): z telefónu sa úplne odstránia, ostávajú na notebooku. Telefón má iba appky z mockupu |
| D4 | Tlačidlo „Pokračovať na popoludnie“ verzus skutočný čas | Hodiny ostávajú skutočné. Tlačidlo sa presunie mimo telefónu (A0e), ukončí scenár a otvorí debrief |
| D5 | Hodnoty \[Návrh\]: banner 4 s, „píše…“ max. 3 s, platnosť kódu 5 min | Prijať a doladiť po prvom hraní |
| D6 | Udalosť B v M08 (falošná SMS s údajmi zariadenia) | Odpadá, B je presunuté do v0.8.0 |
| D7 | WebGL build (O2) | Aktivovať licenciu Unity Personal v Hube a zostaviť z Editora v deň 1. Ak to nevyjde, ukážka 21. 12. bude na Windows builde |
| D8 | Unity MCP a zmena `Packages/manifest.json` | Necommitovať, nechávať iba lokálne |

## Plán 7 dní

Plán má asi 22 h, teda približne 3 h denne, bez rezervy, preto sa programovanie končí v piatok 18. 12. V sobotu 19. 12. po vyučovaní ostáva iba kontrola, dokumentácia a tag. Odhady vychádzajú z auditu realizmu (bod 1 ≈ 6 h, bod 2 ≈ 3 h) a sú hrubé.

| Deň | Čo | Výsledok |
| --- | --- | --- |
| Ne 13. 12. | Vetva z `v0.6.0`, kontrola skills, Unity MCP (max. 45 min), pokus o WebGL licenciu (D7), 20 min hrania v0.6.0 s poznámkami, stiahnuť Roboto a Material Symbols | Funkčné prostredie |
| Po 14. 12. | Zvyšné rozhodnutia D1–D8, `/grill-with-docs` nad týmto dokumentom, `/to-spec`, `/to-tickets` | Issue so špecifikáciou a tikety |
| Ut 15. 12. | A0a–A0e plocha a zamknutá obrazovka, A0g androidový vzhľad, A1 skutočný čas, A2 banner | Telefón vyzerá ako Android |
| St 16. 12. | A0h notifikačná lišta, A3 odznaky, A4 udalosti v čase, A11 vlastná odpoveď v chate | Živý telefón P1 hotový |
| Št 17. 12. | C: odtlačky na displeji, pohľadnica v izbe, zámka bez nápovedy, debrief, texty SK/EN | Odomknutie z odtlačkov hotové |
| Pi 18. 12. | A5 „píše…“, A0i animácie a gestá, build pre Adama, opravy | Hrateľný build |
| So 19. 12. | Po vyučovaní: `code-review`, dokumentácia (GDD, TDD, MoSCoW-stav, AI log, rozhodnutia), merge, tag `v0.7.0`, Windows build (+ WebGL) | Verzia na ukážku 21. 12. |

**Čiara, kde škrtať:** ak v stredu večer nie je hotové A1–A4, postupuj takto. Najprv vypadne všetko P2 a D6, potom animácie a gestá (A0i), potom A5 („píše…“), potom čakanie po 5 pokusoch v C. Plocha bez herných prvkov, skutočný čas s bannerom a odtlačky na displeji zostávajú vždy, lebo sú jadrom ukážky.

## Postup v Claude Code

Vetvu, prostredie a denný postup rieši samostatný dokument „STOPA v0.7.0 – postup: vlastná vetva a prostredie“. Vetva z balíka už má upravený `CLAUDE.md` (princípy 1–6, vetvy `feature/…`).

**Deň 1 – terminál vo VS Code:**

```bash
git fetch --tags
# vetvu vytvor z balíka podľa dokumentu o postupe (krok 1)
git switch feature/v070-zivy-telefon
claude
```

**Deň 2 – prvý prompt:**

```text
/grill-with-docs Pripravím verziu v0.7.0 z tagu v0.6.0. Rozsah je živý telefón
a odomknutie telefónu z odtlačkov podľa špecifikácie nižšie. Najprv si prečítaj CLAUDE.md,
Docs/audit-realizmus.md (Top 5, body 1 a 2), Docs/GDD.md a kód StopaPhone.cs,
StopaPhone.Layout.cs, StopaPhone.Laptop.cs, StopaPhone.Dossier.cs,
ScenarioDefinition.cs, PhonePin.cs, StopaPhone.Pin.cs a StopaRoom.Inspect.cs.
Pýtaj sa ma, kým nebude každý bod jasný. Kód zatiaľ nepíš.

[sem vlož sekcie Špecifikácia A, Špecifikácia C a rozhodnutia D1–D10]
```

Po grilovaní napíš `/to-spec` a potom `/to-tickets`. Tikety vzniknú ako GitHub issues.

**Dni 3–5 – každý tiket:**

```text
/implement tiket #<číslo>. Po každom kroku mi povedz, čo mám v Unity overiť.
```

Po každom kroku otvor Unity, skontroluj Console a spusti Play. Bez Unity MCP vlož chyby z Console a screenshot priamo do Claude Code.

**Koniec každého dňa:** `/handoff` a nasledujúci deň začni promptom „Pokračuj podľa \<súbor z handoffu>“. Prompty dňa ulož do `Docs/ai-prompty/RRRR-MM-DD-claude-code.md` a pridaj riadok do `Docs/AI-Development-Log.md`.

## Koordinácia s programátorom

Do 18. 12. sa programátor nedotýka súborov, ktoré mení v0.7.0. Môže robiť všetko ostatné. Bez tejto dohody skončí merge v `StopaPhone.cs` konfliktom, ktorý sa rieši dĺhšie než samotná zmena.

| v0.7.0 mení (nedotýkať sa) | Programátor môže medzitým |
| --- | --- |
| `StopaPhone.cs`, `StopaPhone.Layout.cs`, `StopaPhone.Laptop.cs` | WebGL build a licencia (O2, M02) |
| `PhonePin.cs`, `StopaPhone.Pin.cs`, `StopaRoom.Inspect.cs` | Android APK (M07) |
| `ScenarioDefinition.cs`, `M08Run.cs`, `StopaScenarios/m08.json` | Príprava B (údaje zo zariadenia) pre v0.8.0 na samostatnej vetve: `StopaBrowser.jslib`, `StopaPhone.Dossier.cs` |
| model izby, ak treba pridať pohľadnicu | Opravy chýb mimo týchto súborov |

`sk.json` a `en.json` menia obaja. Nové kľúče v0.7.0 majú predponu `live.` a `device.` a sú v jednom bloku, aby sa konflikty dali riešiť rýchlo.

Rozhodnutie zapíš do `Docs/rozhodnutia.md` ako R17: v0.7.0 z `v0.6.0`, rozsah A + C, vetva `feature/v070-zivy-telefon`, merge a tag robí PM.

## Zdroje

- Repozitár [Witchery/stopa](https://github.com/Witchery/stopa), tagy `v0.5.0` a `v0.6.0`, `Docs/audit-realizmus.md`, `Docs/rozhodnutia.md`, `CLAUDE.md` (stav 12. 12. 2026)
- [Matt Pocock skills – README](https://github.com/mattpocock/skills)
- [Unity: Get started with Unity MCP](https://docs.unity3d.com/Packages/com.unity.ai.assistant@2.4/manual/integration/unity-mcp-get-started.html)
- [Unity blog: Unity AI open beta – MCP](https://unity.com/blog/unity-ai-mcp-how-to-get-started)
- [MCP for Unity (CoplayDev)](https://github.com/CoplayDev/unity-mcp)
