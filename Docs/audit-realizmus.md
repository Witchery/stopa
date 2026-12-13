# STOPA – audit realizmu voči pôvodnému zámeru

**10. 12. 2026** · vypracované s Claude Code (AI-024) · na kontrolu PM

> **Iba analýza, nič nebolo opravené.** Audit nemení kód, MoSCoW, stav MoSCoW, kyberindex ani rozhodnutia. Návrhy sú podklad na rozhodnutie PM a tímu.

## Pôvodný zámer a otázka auditu

Hra má čo najvernejšie simulovať, ako žiaci 8. ročníka používajú vlastný mobil (Snapchat, TikTok, Instagram, Discord, Roblox, SMS, 2FA), a ukázať, čo útočník zistí bez námahy. Žiak má zadávať čo najmenej a údaje sa majú zisťovať automaticky. Hra nemá pôsobiť ako kvíz, ale ako bežný telefón.

Otázka znie: prečo hra aj po úpravách po testovaní pôsobí ako hra, a nie ako realita?

## Základ auditu

| Zdroj | Verzia | Poznámka |
|---|---|---|
| Kód, scenáre, `sk.json` | `origin/codex/stopa-v050`, commit `3a01944` (8. 12. 2026) | Zatiaľ nie je zlúčené do `main`, ktorý je na `43ce8bb`. Pracovná verzia v0.5.0 obsahuje úpravy po testovaní. |
| Rozhodnutia | `origin/docs/zapisnice-sprinty`, commit `4dc004b` | R08, R13–R16 zo stretnutia 6. 12. 2026. Zatiaľ nie sú v `main`. |
| Rozsah a pravidlá | `Docs/MoSCoW.md` (v3 final), `Docs/kyberindex.md`, `Docs/GDD.md` | |
| Testovanie | [Poznámky z testovania](overenie/poznamky-z-testovania.md) | Anonymizovaný prepis 3 ručne písaných strán. Dátum a verzia: [doplní PM]. |

Cesty ku kódu sú relatívne k `Unity/Assets/_Stopa/` na commite `3a01944`, ak nie je uvedené inak.

**Značenie:**

| Značka | Význam |
|---|---|
| **[Kód]** | Zistenie overené v kóde alebo JSON (súbor:riadok). |
| **[Dokument]** | Zistenie podľa projektového dokumentu. |
| **[Test]** | Doklad z poznámok z testovania. |
| **[Rozhodnuté Rxx]** | Schválené rozhodnutie z `rozhodnutia.md`, audit ho nespochybňuje. |
| **[Predpoklad]** | Odhad, ktorý nie je overený. |
| **[Návrh]** | Odporúčanie auditu, nie je schválené. |
| **[Otvorená otázka pre PM]** | Rozpor medzi zdrojmi, rozhodne PM. |

## Zhrnutie

1. **Hra nič nezisťuje automaticky a nič z toho nepoužíva.** [Kód]
   - WebGL sken číta 4 hodnoty (`Assets/Plugins/WebGL/StopaBrowser.jslib:2-9`), Android sken 3 hodnoty (`Scripts/StopaPhone.Report.cs:284-298`).
   - Žiadna z týchto hodnôt sa neobjaví v scenári ani v prehľade „Čo o tebe vie útočník“.
   - Všetko, čo hra o žiakovi „vie“, je vopred napísané. Prípady pracujú s fiktívnou Emou zo ZŠ Slnečná.
2. **Päť zo šiestich prípadov je ten istý kvíz:** preskúmaj → dôveruj/nahlás → vyber dôkaz → body 0/30/50/100. [Kód] Súbory `StopaCases/m09|m10|m12|s01|s02.json` majú identický graf. Prípady sú v appke „Prípady“ s pravidlami „1. Over si ju. 2. Rozhodni sa. 3. Vyber dôkaz“ a s náhodným variantom pri každom pokuse. Žiak to tak aj vníma. [Test]: „Náhodný generátor bodov“, „mal 100/100 a potom 0/100“, „Nechápe možnosti 1–2–3“.
3. **Telefón nežije.** [Kód]
   - Čas je natvrdo 08:42.
   - Jediná notifikácia je statická.
   - Nič nepríde v čase a chýba indikátor „píše…“.
   - Všetko čaká na klik.
4. **Chýbajú platformy zo zámeru.** Je iba chat (Snapchat podľa R14) a SMS. Feed, stories, video, Discord ani Roblox nie sú.
5. **Najbližšie k zámeru sú M08 (chat s nátlakom), M11 (postupné vyzvedanie údajov) a nový prehľad únikov.** Tieto tri prvky stoja za to rozvíjať.

## 1. Obrazovky a scenáre: hra vs. reálny mobil

| Obrazovka / scenár | Čo robí žiak v hre | Čo by robil na reálnom mobile | Rozdiel | Dopad |
|---|---|---|---|---|
| 3D izba [Rozhodnuté R08] | Po hlavnom menu chodí po izbe (biele svetlá, klávesy 1–5, pravé tlačidlo), klikne na telefón na stole. [Kód] `Scripts/StopaRoom.cs:214` | Telefón má stále v ruke, notifikácia ho vyruší pri inej činnosti. | Izba ostáva podľa R08. Pre realizmus je rozhodujúce, že telefón je cieľ v hernom svete, nie zariadenie, ktoré žiak práve používa. Zásahy sa týkajú iba toho, čo sa deje po otvorení telefónu. | stredný |
| PIN a lekcia o PIN-e | Otočí 3D model, prečíta lístok so 4219 a zadá ho. Potom odpovie na kartu „Kam patrí PIN?“. [Kód] `Scripts/PhonePin.cs:20`, `sk.json` `lesson.pin.*` | Telefón odomyká odtlačkom alebo tvárou, appky PIN zvyčajne nepýtajú. | Ide o hádanku, nie o odomknutie. Prínosom je lekcia o PIN-e. | stredný |
| Domovská obrazovka | Vidí hodiny 08:42, kartu misie „Ďalší krok“, tlačidlo „Tvoja STOPA“ a dok Snapchat, Správy, Prípady, Tréning, Nastavenia. [Kód] `Scripts/StopaPhone.cs:322-335` | Vidí reálny čas, appky a odznaky neprečítaných správ, nijakú „misiu“. | Misia, Prípady a Tréning sú herné prvky. Chýbajú appky zo zámeru. | vysoký |
| Notifikácie a tempo | Jedna statická karta „1 nová správa“, kým beží M08. Ostatné prichádza až po kliknutí. [Kód] `Scripts/StopaPhone.cs:324-325` | Správy chodia počas inej činnosti, objaví sa „píše…“ a viac notifikácií naraz. | Nič sa nedeje v čase. Nátlak „o 2 minúty vyprší“ je iba text bez odpočtu. | vysoký |
| M08 Kód od kamaráta (Snapchat + SMS) | V chate s Dominikom volí tlačidlami Poslať / Neposlať / Overiť. SMS s kódom je v appke Správy. Výsledok má 3 animované scény a karty. [Kód] `StopaScenarios/m08.json` | Píše odpoveď alebo kopíruje kód zo SMS, prípadne volá kamarátovi. | Štruktúra je realistická (nátlak, SMS, iný kanál). Odpovede sú tlačidlá, nie bubliny alebo klávesnica. | stredný |
| M09 Fotky z výletu | V prípade otvorí „pozvánku“, porovná adresu `foto.klub.stopa.example` s `foto.klub-stopa.example`, rozhodne a vyberie dôkaz. Prihlasovanie je iba „● ● ● ●“ bez zadania. [Kód] `Scripts/StopaPhone.Cases.cs:350-362` | Klikne na odkaz v chate, otvorí sa prehliadač s prihlásením a zadá údaje. | Chýba prehliadač, zadávanie aj vetva po úniku (zmena hesla, 2FA). Rozhodnutie má formu verdiktu. [Test]: „Fotky z výletu → nechápe, čo má vybrať“ | vysoký |
| M10 Zmena čísla | Prehrá hlasovku s titulkami, „napíše“ na pôvodné číslo (tlačidlo), rozhodne a vyberie dôkaz. [Kód] `Scripts/StopaPhone.Cases.cs:470-510` | Hlasovka príde do chatu, kontakt si uloží alebo zavolá na staré číslo. | Hlasovka je realistická. Je však vo „Prípade“, nie v chate, a končí verdiktom a dôkazom. Chýba rodinné heslo. | stredný |
| M11 Niko_17 + prehľad únikov | Niko postupne pýta meno, školu, miesto a čas tréningu a fotku. Žiak volí Odpovedať / Neprezradiť / Overiť. Odpovede sú vopred napísané („Som Ema.“, „Chodím na ZŠ Slnečná.“). [Kód] `StopaCases/m11.json`, `sk.json` `m11.a.*`, `Scripts/StopaPhone.Dossier.cs:79-140` | Rovnaké vyzvedanie, ale žiak píše vlastné údaje. | Mechanika je najbližšie k zámeru. Údaje však patria cudzej postave, takže dopad na žiaka je slabší. | stredný |
| M12 Oznam zo školy | V prípade s tagom „Fotochat“ porovná príspevok s oznamom školy, rozhodne a vyberie dôkaz. [Kód] `StopaCases/m12.json` | V stories alebo feede uvidí virálny príspevok a zdieľa ho alebo prejde ďalej. | Chýba feed, AI obrázok aj voľba „označiť ako AI“ (kritérium M12). | vysoký |
| S01 Appka žiada prístup | Karta „Žiadosť o povolenie“ s textom „Herná simulácia“, tlačidlá „Povoliť iba teraz / Odmietnuť“, potom dôkaz. [Kód] `Scripts/StopaPhone.Cases.cs:301-322`, `sk.json` `s01.preview` | Systémový dialóg „Povoliť pri používaní / Iba teraz / Nepovoliť“ sa objaví vo chvíli, keď spustí funkciu. | Nepodobá sa na systémový dialóg, žiadosť nemá kontext a nasleduje kvízový krok. [Test]: „nie je jasné, aká appka chce prístup ku kamere“ | vysoký |
| S02 Fotka prezradí viac | Otvorí textovú kartu „Detaily fotky“ s GPS `48.0000° N · 19.0000° E` (natvrdo v kóde) a zvolí Zdieľať alebo Odstrániť polohu. [Kód] `Scripts/StopaPhone.Cases.cs:324-329` | Zdieľa fotku z galérie. Úniky vidno na fotke (škola, dres) aj v metadátach. | Na fotke sa nič nehľadá. Chýbajú 2 z 3 únikov (kritérium S02). | stredný |
| M03/M05 Sken prehliadača | Stlačí „Zmerať“ a vidí veľkosť okna, časový posun a dotyk Pred/Po. [Kód] `Assets/Plugins/WebGL/StopaBrowser.jslib:2-9`, `Scripts/StopaPhone.Report.cs:309-333` | Žiadna appka o skenovaní nehovorí. Údaje zbiera potichu a zneužije ich neskôr. | Číta 4 z 10 údajov kritéria M03. Chýba veta „čo z toho zistí útočník“ a výsledok sa nikde nepoužije. [Test]: „The scanner → mätúca možnosť“ | vysoký |
| M23 Sken Androidu | Stlačí „Zmerať“ a vidí OS, rozlíšenie a dpi. [Kód] `Scripts/StopaPhone.Report.cs:284-298` | — | Chýba zámka obrazovky, vek aktualizácie, USB ladenie a zjednodušené ovládanie. Bez APK (M07) sa nedá overiť. | stredný |
| M24 Odpoveď servera | Prepne SK/EN a odošle žiadosť. Odpoveď je vopred napísaná. [Kód] `Scripts/StopaPhone.Report.cs:198-229` | — | Je to ukážka, nie situácia. Neprepája sa so skutočným jazykom prehliadača. | nízky |
| M13 Lupa na odkaz | Tréning so 4 odkazmi `portal.example`, odpovede Áno/Nie a skóre. [Kód] `Scripts/StopaPhone.Lab.cs:17-20, 143-144` | Dlho podrží odkaz a pozrie si adresu. | Samostatný kvíz mimo situácie. Kritérium „vek domény (fiktívny WHOIS)“ chýba. | stredný |
| M16 Hra s heslom + cutscéna | Zadá frázu dvakrát. Slabá fráza spustí 3D scénu s hackerom v kapucni. [Kód] `Scripts/PasswordCutscene.Set.cs:240-249` | Nastaví heslo pri registrácii a správca hesiel ponúkne silné heslo. | Hacker v kapucni je herné klišé. [Test]: „Nechápeme, či dané heslo bolo dostatočne silné“ | stredný |
| M15 Karty ochrany | Na kartách volí z dvoch odpovedí a dostane radu. [Kód] `sk.json` `lesson.*` | — | Kvízový formát, je však mimo simulácie, kde nevadí. | nízky |
| Tréning a odznaky (C08) | 6 odznakov (ZÍSKANÝ/UZAMKNUTÝ), fajky a počítadlo úloh, klubová šifra v skrini. [Kód] `Scripts/StopaPhone.Badges.cs:23-50`, `sk.json` `room.task.cipher*` | — | Typické herné odmeny. Patria do Could, implementované boli pred dokončením Must kritérií. | stredný |
| Report Tvoja STOPA | Index 0–100, kategórie, body pri každej úlohe („{0} / 100“, „Nehrané“), prehľad „Čo o tebe vie útočník“ (8 typov únikov). [Kód] `Scripts/StopaPhone.Report.cs:15-21`, `Scripts/StopaPhone.Dossier.cs:11-18` | — | Prehľad únikov napĺňa zámer „čo útočník zistí“, obsahuje však iba fiktívne herné údaje. Body pri úlohách posilňujú dojem testu. [Test]: „Nerozumela svojmu score“ | stredný |

## 2. Prvky, ktoré prezrádzajú „hru“

| Oblasť | Prvok | Doklad |
|---|---|---|
| **UI** | Appky „Prípady“ a „Tréning“ v doku, karta misie „Ďalší krok“, mriežka prípadov s fajkami, rámik „Herná simulácia“ pri povolení, tlačidlo „?“ s pravidlami. | [Kód] `Scripts/StopaPhone.cs:330-334`, `Scripts/StopaPhone.Cases.cs:139-157`. [Test]: „Netušila, či musela všetky úlohy“ |
| **UI** | Izba ako vstupná brána (svetlá, klávesy, skriňa so šifrou). Izba ostáva podľa [Rozhodnuté R08]. Uvedené iba pre úplnosť. | [Kód] `Scripts/StopaRoom.cs:214`. [Test]: „Textúra stoličky je rozmazaná“ |
| **Texty** | „Každá správa môže byť pravá alebo podvod. 1. Over si ju. 2. Rozhodni sa. 3. Vyber dôkaz… Plný počet bodov…“, „Vyber dôkaz“, „Ktorý dôkaz potvrdzuje tvoje rozhodnutie?“, „Rozhodnúť bez dôkazu“, „Nová správa. Môže byť pravá aj falošná.“, „Správy a kódy sú vymyslené.“ | [Kód] `sk.json` `cases.rules`, `cases.verdictTitle`, `cases.verdict`, `cases.decideBlind`, `cases.newMessage`, `ui.chat.hint` |
| **Texty** | Názov appky bol nejasný. Premenovanie Bodkruh → Snapchat je [Rozhodnuté R14] a v v050 je zapracované. | [Test]: „Dot Loop – čo to je?!“. [Kód] `sk.json` `app.chat.name` |
| **Odmeny** | Body 0/30/50/100 hneď po rozhodnutí, „Dôkaz · {0} zo 100 bodov“, 6 odznakov, fajky, „Prípady {0}/{1} · Tréning {2}/{3}“. | [Kód] `Scripts/StopaPhone.Cases.cs:410-417, 437`, `Scripts/StopaPhone.Badges.cs`. [Test]: „Bodovanie – nechápali, čo to má byť“, „Nevie, prečo má 0 bodov“ |
| **Tempo** | Nič sa nedeje bez kliknutia. Bez časovaných správ, bez „píše…“, čas natvrdo 08:42. Nátlak iba v texte. | [Kód] `Scripts/StopaPhone.cs:322, 402, 418` |
| **Voľby** | Každý prípad končí verdiktom dôverujem/nahlásim a výberom dôkazu z dvoch možností. Pri opakovaní sa náhodne prehodí pravý a falošný variant. | [Kód] `Scripts/StopaPhone.Cases.cs:53-70`, `StopaCases/*.json`. [Test]: „Náhodný generátor bodov“, „mal 100/100 a potom 0/100“, „Next msg = RESET?“, „Všetko kliká dookola, ale nechápe, čo sa deje“ |
| **Vstup** | Celé hranie si vyžaduje iba 4-miestny PIN a dvakrát frázu, všetko ostatné sú tlačidlá. Tým sa splnil zámer „zadávať čo najmenej“. Chýba však druhá polovica: „údaje sa zisťujú automaticky“. | [Kód] `Scripts/StopaPhone.PasswordChallenge.cs:59-71`, `Scripts/StopaPhone.Pin.cs` |
| **Obsah** | Údaje „žiaka“ v M11 patria cudzej postave (Ema, ZŠ Slnečná). GPS, čas fotky a hodiny sú natvrdo v kóde. | [Kód] `sk.json` `m11.a.*`, `Scripts/StopaPhone.Cases.cs:327-329` |

## 3. MUST/SHOULD požiadavky viazané na realizmus

Stav podľa MoSCoW je prevzatý z `Docs/MoSCoW-stav.md` na v050 (stav k 8. 12. 2026). M01, M03 a M20 sú doplnené nad zadanie, lebo realizmus priamo určujú.

| ID | Priorita | Akceptačné kritérium (v3) | Stav podľa MoSCoW-stav | Skutočný stav v kóde | Rozdiel |
|---|---|---|---|---|---|
| M08 | Must | Správa na chat-klone, „over iným kanálom“ je uzol scenára. | DONE | Splnené: `StopaScenarios/m08.json`, overenie cez SMS na známe číslo, nátlak, 4 konce. | Žiadny voči kritériu. Pre realizmus chýba čas a písanie. |
| M09 | Must | Podobná doména s HTTPS, čítanie domény sprava, vetva po úniku (zmena hesla, 2FA). | ČIASTOČNE | Porovnanie domén a únik „login“ v prehľade. Prihlásenie iba ako „● ● ● ●“, bez vetvy po úniku. [Kód] `Scripts/StopaPhone.Cases.cs:350-362` | Chýba vetva po úniku a zadanie údajov. Stav je uvedený správne. |
| M10 | Must | 1 hlasovka + titulky, riešenie: overiť na starom čísle / rodinné heslo. | DONE | Hlasovka SK/EN s titulkami, overenie na pôvodnom čísle. [Kód] `Scripts/StopaPhone.Cases.cs:470-510` | Rodinné heslo chýba. Kritérium hovorí „/“, preto je to iba [Otvorená otázka pre PM] OA2. |
| M11 | Must | AI-klon postupne pýta meno, školu, polohu, fotku; žiak rozhoduje, čo zdieľa. | DONE | Splnené: `StopaCases/m11.json`, 4 otázky s voľbou Odpovedať / Neprezradiť / Overiť. | Žiadny voči kritériu. Pre realizmus: odpovede sú cudzie, nie žiakove. |
| M12 | Must | Virálny príspevok s AI obrázkom; zdieľať / overiť / označiť ako AI. | DONE | Ilustrovaný oznam a porovnanie s oznamom školy. Chýba AI obrázok aj voľba „označiť ako AI“. [Kód] `StopaCases/m12.json` | **Nesplnené jadro kritéria.** [Otvorená otázka pre PM] OA2 |
| S01 | Should | Hra požiada o polohu/mikrofón; dá sa odmietnuť a hra pokračuje. | DONE | Fotoaparát alebo kontakty v karte prípadu s krokom dôkazu. [Kód] `Scripts/StopaPhone.Cases.cs:301-322` | Kritérium hovorí o polohe a mikrofóne, hra používa fotoaparát a kontakty. Nie je to „žiadosť hry“, ale prípad. Pre realizmus chýba systémový dialóg. |
| S02 | Should | Fotka s 3 únikmi (škola, dres, geotag); žiak ich nájde. | ČIASTOČNE | Iba GPS v textovej karte. [Kód] `Scripts/StopaPhone.Cases.cs:324-329` | Chýbajú 2 úniky a hľadanie na fotke. Stav je uvedený správne. |
| M07 | Should | Ten istý obsah ako WebGL, Android 11+. | OTVORENÉ | APK nie je doložené. | Bez APK nie je hra na vlastnom mobile žiaka. |
| M23 | Should | Výrobca, model, verzia Androidu, vek bezpečnostnej aktualizácie, zámka obrazovky, USB ladenie, zjednodušené ovládanie. | ČIASTOČNE | Iba `SystemInfo.operatingSystem`, rozlíšenie a dpi, bez volaní Android API. [Kód] `Scripts/StopaPhone.Report.cs:284-298` | Chýba 6 z 7 údajov. Ukazovatele 1.1–1.4 sa nedajú vyhodnotiť. |
| M01 *(kontext)* | Must | Domov + 5 appiek na jednej šablóne (chat, feed, prehliadač, AI chat, Sken); notifikácia. | ČIASTOČNE | Chat, SMS, Prípady, Tréning, Nastavenia. Feed, prehliadač, AI chat ani Sken nie sú samostatné appky. [Kód] `Scripts/StopaPhone.cs:330-334` | Chýbajú 4 z 5 appiek. Prípady a Tréning sú herné náhrady. |
| M03 *(kontext)* | Must | OS, prehliadač, jazyk, časové pásmo, rozlíšenie, GPU, jadrá, cookies, GPC/DNT + hash; ku každému veta o útočníkovi. | ČIASTOČNE | 4 hodnoty (okno, UTC posun, dotyk), bez vety o útočníkovi. [Kód] `Assets/Plugins/WebGL/StopaBrowser.jslib:2-9` | Toto je hlavná chýbajúca časť zámeru „údaje automaticky“. [Otvorená otázka pre PM] OA5 |
| M20 *(kontext)* | Must | Chat (Snapchat-klon), IG-klon, TikTok-klon, AI chat; jedna šablóna; bez skutočných lôg. | ČIASTOČNE | Chat, hlasovka, náhľad webu, tag „Fotochat“. Feed, stories ani video nie sú. | Chýbajú klony feedu a videa. |

**Zásada pre klony platforiem [Návrh]:** klon má napodobniť **rozloženie a správanie** platformy, nie jej logo, farbu ani iné značkové prvky. Pri Snapchate to sú stories v kruhoch, „streak“, miznúce správy a typ notifikácie, pri TikToku vertikálny feed s posúvaním, pri Instagrame feed a stories. Hranicu pri názve „Snapchat“ rieši OA1.

### Otvorené otázky pre PM

| # | Čo | Kde | Návrh riešenia |
|---|---|---|---|
| OA1 | R14 premenovalo chat na „Snapchat“. MoSCoW v3 má W06 „Skutočné logá a názvy platforiem – Won't“ a M20 „bez skutočných lôg“. | `rozhodnutia.md` R14, `MoSCoW.md` W06, M20 | Zapísať R14 do sekcie *Zmeny po odovzdaní* ako výnimku z W06 a určiť hranicu: iba názov, bez loga a značkových prvkov. Prípadne zvážiť popisný názov. |
| OA2 | M12 je v MoSCoW-stav „DONE“, hoci chýba AI obrázok aj „označiť ako AI“. M10 je „DONE“ bez rodinného hesla. | `MoSCoW-stav.md` (v050) | M12 zmeniť na ČIASTOČNE. Pri M10 rozhodnúť, či „/“ v kritériu znamená alebo, alebo obe riešenia. |
| OA3 | ID AI-022 je v AI logu použité dvakrát: Zuzka 6. 12. na `docs/zapisnice-sprinty` a Alex 8. 12. na `codex/stopa-v050`. AI-023 má Alex. | `AI-Development-Log.md` | Pri zlúčení prečíslovať jeden zo záznamov AI-022. Tento audit má AI-024. |
| OA4 | Zámer spomína Discord a Roblox. V MoSCoW sú iba v C11 (Could) ako závislosť pre S10 a C04. | `MoSCoW.md` C11 | Ak majú byť súčasťou zámeru, treba schválenú zmenu. Inak ich v komunikácii zámeru neuvádzať. |
| OA5 | M03 má 4 z 10 údajov a chýba veta o útočníkovi. Sken sa nedá overiť v builde, kým je WebGL blokovaný. | `MoSCoW-stav.md` M03, `rozhodnutia.md` O2 | Aktivovať licenciu (O2) a rozšíriť `.jslib` (Top 5, bod 1). |
| OA6 | Verzia v050 a rozhodnutia R13–R16 nie sú v `main`. Audit platí pre stav po ich zlúčení. | vetvy `codex/stopa-v050`, `docs/zapisnice-sprinty` | Zlúčiť PR a potom audit prípadne aktualizovať. |
| OA7 | Prepis testovania nemá dátum, verziu hry ani počet testerov. Protokol `2026-12-02-pripady.md` uvádza pilot ako „Čaká na vykonanie“. | `overenie/poznamky-z-testovania.md`, `testovanie/protokoly/` | Doplniť údaje a zapísať testovanie do protokolu. |

### Vstup pre úpravu `kyberindex.md` podľa R16

Podľa [Rozhodnuté R16] sa dokumentácia kyberindexu prispôsobí bodovaniu v hre. Toto **nie je rozpor na opravu kódu**, ale zoznam rozdielov, ktoré má úprava `kyberindex.md` zohľadniť. [Kód] `Scripts/StopaPhone.Report.cs:15-21`, `Scripts/StopaPhone.Cases.cs:383-397`

| Oblasť | `kyberindex.md` | Hra (v050) |
|---|---|---|
| Body | 1–3 za ukazovateľ | 0–100 za ukazovateľ, kategória = priemer |
| Ukazovatele, ktoré hra nepočíta | 3.4 (S01), 4.3 (M12), 4.4 (rozhodnutia naslepo), 5.3 (označenie AI) | — |
| 2.3 | reakcia po úniku v M09 | skóre prípadu M10 |
| 3.1 | M11, −1 bod za údaj | M11, 100 − 25 bodov za každý zo 4 údajov |
| 3.2 | M11, poslaná fotka | skóre prípadu S01 |
| 3.3 | S02, počet nájdených únikov | skóre prípadu S02 |
| 4.1 | M09, nezadal údaje | skóre prípadu M09 |
| 4.2 | Lupa pred rozhodnutím v M09 | tréning Lupa na odkaz, 100 × správne / 4 |
| 5.1 | M10, neposlal peniaze ani kód | M11, overenie profilu 100 / 0 |
| 5.2 | M10, overil na starom čísle | skóre prípadu M12 |
| Kategória 1 | 1.1–1.6 | prázdna, „Nemeria sa“ |

## 4. Top 5 zmien s najväčším prínosom k realizmu

**Kapacita [Predpoklad]:**
- 4 h týždenne na programovanie
- do online ukážky **21. 12. 2026** asi 1,5 týždňa, teda ≈ 6 h
- do 31. 1. 2027 ≈ 24 h po odpočítaní sviatkov

Odhady hodín sú [Predpoklad] a vychádzajú z rozsahu zmien v kóde, nie z tímových odhadov.

**Podmienka bez programovania:** aktivovať licenciu Unity a zostaviť WebGL (O2, M02). Bez toho sken nebeží a ukážka sa nedá spustiť v prehliadači.

Poradie je podľa prínosu na hodinu.

| # | Zmena [Návrh] | Dotknuté ID | Hlavné súbory | Odhad | Do ukážky 21. 12. |
|---|---|---|---|---|---|
| 1 | **Automatické údaje a ich použitie.** Rozšíriť `.jslib` podľa kritéria M03 (OS a prehliadač, jazyk, názov časového pásma, rozlíšenie, GPU, jadrá, cookies, GPC/DNT, hash) a ku každému údaju pridať vetu, čo z neho zistí útočník. Zistené hodnoty vložiť do scenárov a do prehľadu „Čo o tebe vie útočník“, napr. M08 „Nové prihlásenie z {OS}, {prehliadač}“. | M03, M05, M08 | `Assets/Plugins/WebGL/StopaBrowser.jslib`, `Scripts/StopaPhone.Report.cs`, `Scripts/StopaPhone.Dossier.cs`, `sk.json`, `en.json` | ≈ 6 h | **áno, čiastočne:** `.jslib` a vety o útočníkovi (≈ 3 h). Použitie v scenároch až po ukážke. |
| 2 | **Telefón žije v čase.** Hodiny podľa skutočného času zariadenia namiesto 08:42. Časovaná fronta notifikácií (Dominik, Niko, hlasovka od Kiky) a indikátor „píše…“ v chate. Izba ostáva [Rozhodnuté R08]. | M01, M08 | `Scripts/StopaPhone.cs`, `Scripts/StopaPhone.Layout.cs` | ≈ 3 h | **áno** (≈ 3 h) |
| 3 | **Zrušiť kvízový krok a viditeľné body v prípadoch.** Odstrániť „Vyber dôkaz“, „x zo 100“, pravidlá 1–2–3 a náhodné prepínanie variantu. Overenie sa zistí z toho, čo žiak spravil (otvoril adresu, napísal na pôvodné číslo), ako to kyberindex predpokladá pri 4.2 a 4.4. Odpovede v chate ako bubliny. Body iba v reporte. Nadväzuje na R15 a na [Test]. | M06, M13, M14 | `Scripts/StopaPhone.Cases.cs`, `StopaCases/*.json`, `sk.json`, `en.json` | ≈ 5 h | nie |
| 4 | **M09, M12 a M11 podľa kritérií v3.** M09: prihlásenie v simulovanom prehliadači s adresným riadkom a vetva po úniku (zmena hesla, 2FA). M12: príspevok vo feede s voľbami zdieľať / overiť / označiť ako AI. M11: odpovede ako výber z typov údajov („napíšem meno“) namiesto cudzích viet „Som Ema“. | M09, M11, M12 | `Scripts/StopaPhone.Cases.cs`, `Scripts/StopaPhone.Dossier.cs`, `StopaCases/m09.json`, `m11.json`, `m12.json`, `sk.json`, `en.json` | ≈ 6 h | nie |
| 5 | **S01 ako systémový dialóg, S02 s hľadaním na fotke.** Dialóg „Povoliť pri používaní / Iba teraz / Nepovoliť“ sa objaví v kontexte otvorenej funkcie, bez kvízového kroku. Na fotke sa klepnutím nájdu 3 úniky (škola, dres, geotag). Grafiku fotky dodá Alex. | S01, S02 | `Scripts/StopaPhone.Cases.cs`, `StopaCases/s01.json`, `s02.json`, `sk.json`, `en.json` | ≈ 4 h | nie |

**Spolu ≈ 24 h, čo je na hranici kapacity do konca januára.** Do ukážky sa zmestia body 1 (čiastočne) a 2. Ak kapacita nevyjde, vynechá sa ako prvý bod 5, lebo ide o Should.

**[Návrh] na grilovanie, v rozpore s [Rozhodnuté R08]:** hra by sa začínala priamo v telefóne a izba by bola voliteľná, napríklad cez tlačidlo „Odložiť telefón“. Zámer „bežný telefón“ to podporuje najsilnejšie, ale R08 potvrdilo izbu 6. 12. 2026. Návrh preto nie je v Top 5 ani v odhade hodín a otvoriť ho môže iba PM.

**Mimo Top 5:**
- **M07 + M23 (Android):** podľa MoSCoW 12 h, potrebuje APK a testovacie zariadenie. Do konca januára by zabrali takmer celú kapacitu.
- **Vzhľad klonov (feed, stories, video):** práca grafika (Alex, M20), nie programátora. Platí zásada z časti 3: rozloženie a správanie, nie logá.
- **Texty bez kódu** (napr. odstrániť „Správy a kódy sú vymyslené.“ z chatu, ak to pravidlo M04 dovolí inde): rieši sa v `sk.json` / `en.json` mimo programátorskej kapacity.

## Príloha: body z testovania a zistenia auditu

Zdroj: [Poznámky z testovania](overenie/poznamky-z-testovania.md). Časť bodov už rieši v050 (stĺpec „Stav v v050“ vychádza z kódu a `sk.json`).

| Bod z testovania | Zistenie auditu | Stav v v050 |
|---|---|---|
| „Náhodný generátor bodov“, „mal 100/100 a potom 0/100“, „Nevie, prečo má 0 bodov“ | Kvízové body a náhodný variant (časť 2, Odmeny a Voľby) | Pribudli pravidlá a text „Nová správa“. Princíp ostal. Top 5, bod 3. |
| „Nechápe možnosti 1 – 2 – 3“ | Verdikt a dôkaz ako kvíz | Pravidlá to teraz výslovne číslujú 1–2–3. Top 5, bod 3. |
| „Next msg = RESET?“, „Try another msg nefunguje správne“ | Náhodné prepínanie pri opakovaní | Premenované na „Nová správa“. Top 5, bod 3. |
| „Dot Loop – čo to je?!“ | Nejasný názov appky | Vyriešené premenovaním [Rozhodnuté R14]. OA1. |
| „nie je jasné, aká appka chce prístup ku kamere“, „V ENG je to rozmazané – PERMISSIONS“ | S01 bez systémového dialógu a kontextu | Pribudol názov „Veľtrh · školská appka“ a účel. Top 5, bod 5. |
| „The scanner → mätúca možnosť“ | Sken bez vysvetlenia a použitia | Bez zmeny. Top 5, bod 1. |
| „Password / challenge – nechápeme, či heslo bolo dostatočne silné“ | M16 ako herná výzva | Doplnené podmienky (15 znakov, 3 slová). Mimo Top 5. |
| „Fotky z výletu → nechápe, čo má vybrať“ | M09 ako verdikt namiesto prihlásenia | Upravené texty. Top 5, bod 4. |
| „Nerozumela svojmu score“, „Bodovanie – nechápali, čo to má byť“, „YOUR STOPA – úlohy sa volajú inak“ | Body pri úlohách v reporte | Pribudlo „Počíta sa z: …“. Top 5, bod 3 (body iba v reporte). |
| „Netušila, či musela všetky úlohy“, „Všetko kliká dookola, ale nechápe, čo sa deje“ | Herná štruktúra Prípady/Tréning namiesto situácií v čase | Pribudla karta „Ďalší krok“. Top 5, body 2 a 3. |
| „Zasekol sa a bol na main page, nie tam, kde skončil“ | Navigácia | V050: zariadenia si pamätajú poslednú obrazovku (GDD v050). |
| „Prehrať animáciu nešlo“ | Animácie výsledku M08 | V050: „Ďalšia scéna“ namiesto „Prehrať animáciu“. |
| „Textúra stoličky je rozmazaná“ | Grafika izby (mimo realizmu telefónu) | Mimo auditu, patrí Alexovi. |
