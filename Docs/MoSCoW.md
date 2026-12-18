# STOPA – MoSCoW požiadavky v3 (final) a matica priorít

> **Zdroj pravdy pre rozsah projektu.** Prepis odovzdaných súborov `STOPA-MoSCoW-v3-final.xlsx` a `STOPA-matica-priorit-final.pdf` (matica 27. 11. 2026). ID a priority sa menia iba schválenou zmenou – zápis do sekcie *Zmeny po odovzdaní* a do `Docs/rozhodnutia.md`. Aktuálny stav implementácie je v `MoSCoW-stav.md`.

## Súhrn

| Priorita | Počet | Zuzka (h) | Alex (h) | Adam (h) | Spolu (h) | % zo 160 h |
|---|---|---|---|---|---|---|
| Must | 23 | 36 | 18 | 28 | 82 | 51 % |
| Should | 11 | 20 | 7 | 9 | 36 | 22 % |
| Could | 18 | 27 | 15 | 21 | 63 | 39 % |
| Won't | 11 | – | – | – | – | – |

Matica priorít: prínos × náročnosť (skóre 1–10), hranice kvadrantov prínos 5,5 a náročnosť 4,5. Kvadranty: **Rýchle výhry** (rob ako prvé), **Veľké projekty** (plánuj a rozdeľ na kroky), **Doplnky** (len ak zostane čas), **Neoplatí sa** (vyhni sa alebo zjednoduš).

## Must

| ID | Požiadavka | Akceptačné kritérium | Zmena oproti v1 | Fáza | Zuzka | Alex | Adam | Spolu (h) | Kyberindex | Zdroj | Kvadrant |
|---|---|---|---|---|---|---|---|---|---|---|---|
| M01 | Simulovaný telefón (UI rámec hry) | Domovská obrazovka + 5 appiek postavených na JEDNEJ parametrizovanej šablóne (chat, feed, prehliadač, AI chat, Sken); notifikácia; myš aj dotyk. | zjednodušené (12→4 h) | Prototyp | 2 | 2 | 0 | 4 | – | Predmet: funkčnosť, použiteľnosť | Veľké projekty |
| M02 | WebGL build | Spustí sa v Chrome, Edge, Firefoxe na školskom PC aj mobile; nasadený na GitHub Pages; načítanie do ~20 s. | + GitHub Pages | Prototyp | 1 | 0 | 1 | 2 | – | Predmet: spustiteľný build | Rýchle výhry |
| M03 | „Čo o tebe vie každá stránka“ (WebGL sken) | Cez .jslib bez povolenia: OS, prehliadač, jazyk, časové pásmo, rozlíšenie, GPU, počet jadier, cookies, GPC/DNT + odtlačok (hash). Ku každému údaju veta, čo z neho zistí útočník. Ostatné údaje z v1 → C12. | zúžené (10→5 h) | Finál | 4 | 0 | 1 | 5 | (zobrazenie, nebodované) | Koncept STOPA | Veľké projekty |
| M04 | Súkromie: všetko lokálne | Žiadny server ani analytika. Úvodná obrazovka povie, čo hra číta a že nič neodosiela. | bez zmeny | Prototyp | 1 | 0 | 0 | 1 | – | GDPR (deti) | Rýchle výhry |
| M05 | Pred/po: zmeň nastavenie a zmeraj znova | Hra navrhne 2 zmeny (anonymné okno, blokovanie sledovania). Žiak spustí sken znova, hra ukáže rozdiel aj to, čo ostalo (odtlačok). | iba WebGL zmeny (5→3 h) | Finál | 2 | 0 | 1 | 3 | 1.5, 1.6 | Koncept STOPA | Rýchle výhry |
| M06 | Vetviaci engine scenárov (JSON) | Scenár = uzly so 2–3 voľbami, dôsledkom a vysvetlením; zapisuje premenné pre kyberindex; nový scenár bez zásahu do kódu. | bez zmeny rozsahu | Prototyp | 5 | 0 | 1 | 6 | všetky z kat. 2–5 | Predmet: JSON, vetvenie | Veľké projekty |
| M08 | Scenár 2: Kamarát pýta 2FA kód | Správa na chat-klone; voľba „over iným kanálom“ je uzol scenára (nie samostatný nástroj). | prototypový scenár | Prototyp | 0 | 1 | 2 | 3 | 2.1 | Koncept STOPA | Rýchle výhry |
| M09 | Scenár 3: Falošná prihlasovacia stránka | Podobná doména s HTTPS; žiak číta doménu sprava; vetva „po úniku“ (zmena hesla, 2FA). | bez zmeny | Finál | 0 | 1 | 2 | 3 | 2.3, 4.1, 4.2 | Koncept STOPA | Rýchle výhry |
| M10 | Scenár 4: Hlasovka „mám nové číslo“ | 1 hlasovka nahratá členom tímu + titulky; riešenie: overiť na starom čísle / rodinné heslo. | bez AI klonu (→ S14) | Finál | 0 | 0 | 2 | 2 | 5.1, 5.2 | Koncept STOPA; predmet: audio | Rýchle výhry |
| M11 | Scenár 5: AI chatbot „kamarát“ | AI-klon postupne pýta meno, školu, polohu, fotku; žiak rozhoduje, čo zdieľa. | bez zmeny | Finál | 0 | 1 | 2 | 3 | 3.1, 3.2 | Koncept STOPA | Rýchle výhry |
| M12 | Scenár 6: AI obrázok / fake news | Virálny príspevok s AI obrázkom; zdieľať / overiť / označiť ako AI. Bez videa. | bez zmeny | Finál | 0 | 2 | 1 | 3 | 4.3, 5.3 | Koncept STOPA | Rýchle výhry |
| M13 | Detektívne overovanie – Lupa na odkaz | Lupa ukáže skutočnú doménu a jej vek (fiktívny WHOIS). Rozhodnutie bez Lupy prejde s varovaním „rozhoduješ naslepo“. „Over iným kanálom“ = voľba v M08/M10. | 1 nástroj (8→3 h) | Finál | 2 | 1 | 0 | 3 | 4.2, 4.4 | Koncept STOPA | Rýchle výhry |
| M14 | Záverečný report „Tvoja STOPA“ – osobný kyberindex | Index 0–100, 5 kategórií, dôkazy, 3 odporúčania, porovnanie s NCSI; WebGL 1.1–1.4 „nemeria sa“; texty v sk/en.json. | KYBERINDEX | Prototyp (základ) / Finál | 4 | 1 | 1 | 6 | celý index | Profesor: NCSI | Veľké projekty |
| M15 | Karty „Ako sa chrániť“ + overené zdroje | Koncový uzol každého scenára; info karta o vydieraní; odkazy HIBP, ESET, 116 111, stopline.sk. | texty v JSON (4→2 h) | Finál | 0 | 0 | 2 | 2 | tipy odporúčaní | ŠVP: ochrana seba a iných | Rýchle výhry |
| M16 | Kontrola sily hesla (lokálne) | Upozornenie, maskovaný vstup, nič sa neukladá; slabé/stredné/silné; odkaz na HIBP. | bez zmeny | Finál | 2 | 0 | 0 | 2 | 2.2 | Koncept STOPA | Rýchle výhry |
| M17 | Lokalizácia SK + EN | Všetky texty v sk.json / en.json, prepínač jazyka, žiadny text v grafike. | EN preklad s AI + kontrola | Prototyp | 2 | 0 | 1 | 3 | – | Predmet: SK + EN, JSON | Rýchle výhry |
| M18 | Lokálny export telemetrie | Anonymný JSON: scenáre, voľby, čas, použitie Lupy, body kat. 2–5. Bez kat. 1 a bez mena; stiahnutie súboru. | bez QR (→ C10) | Finál | 2 | 0 | 1 | 3 | export kat. 2–5 | Profesor: telemetria | Rýchle výhry |
| M19 | Hlasovky – prehrávač + titulky | Prehrávač v chate, 1–2 nahrávky hlasom tímu, titulky SK/EN. | iba pre M10 (5→2 h) | Finál | 1 | 0 | 1 | 2 | – | Predmet: audio | Rýchle výhry |
| M20 | Grafika klonov platforiem | Chat (Snapchat-klon), IG-klon, TikTok-klon, AI chat – jedna šablóna UI, líšia sa ikonou, farbou, názvom; bez skutočných lôg. | 4 klony (8→5 h) | Prototyp (chat) / Finál | 0 | 5 | 0 | 5 | – | Ochranné známky | Veľké projekty |
| M21 | Dokumentácia a odovzdávky | GDD (Adam), ADD + trailer do 1 min (Alex), TDD + README + opis (Zuzka); všetko na GitHube. | rozdelené medzi 3 ľudí | Priebežne / Finál | 3 | 4 | 2 | 9 | – | Predmet: GDD, ADD, TDD, README, trailer | Veľké projekty |
| M22 | Testovanie a dotazník cieľovej skupiny | Black-box + F&F testy, bug log v GitHub Issues (bug.md); Google Forms s Likertom a otvorenými otázkami do 31. 12. | bez zmeny | Priebežne | 0 | 0 | 7 | 7 | testy indexu | Predmet: testovanie, dotazník | Veľké projekty |
| M25 | Evidencia využitia AI | Docs/AI-Development-Log.md: dátum, kto, nástroj, zadanie, čo sa prijalo/upravilo, ako sa overilo. Kód píše Zuzka s Claude → povinný dôkaz. | NOVÉ | Priebežne | 2 | 0 | 0 | 2 | – | Predmet: využitie AI | Rýchle výhry |
| M26 | Projektové riadenie v GitHub Projects | Kanban Backlog→To Do→In Progress→Testing→Done; Issues zo šablón uloha.md/bug.md; labels Must/Should/Could; Milestones Prototyp a Finál; screenshot tabule do Docs/zapisnice/ po každom šprinte. | NOVÉ (Trello → GitHub) | Prototyp | 3 | 0 | 0 | 3 | – | Predmet: Kanban, GitHub | Rýchle výhry |

## Should

| ID | Požiadavka | Akceptačné kritérium | Zmena oproti v1 | Fáza | Zuzka | Alex | Adam | Spolu (h) | Kyberindex | Zdroj | Kvadrant | Poradie |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| S09 | Učiteľský súhrn triedy (offline HTML) | HTML stránka načíta exportované JSON a ukáže súhrn triedy bez jednotlivcov; nič neodosiela. | povýšené v poradí | Finál | 3 | 0 | 1 | 4 | kat. 2–5 | Profesor: telemetria | Veľké projekty | 1 |
| S13 | Uloženie postupu | localStorage, pokračovanie po zatvorení + „vymaž moje údaje“. | bez zmeny | Finál | 2 | 0 | 0 | 2 | – | Použiteľnosť | Doplnky | 2 |
| S12 | Prístupnosť | Väčšie písmo, kontrast, bez časových limitov. | bez zmeny | Finál | 0 | 1 | 1 | 2 | – | Použiteľnosť | Doplnky | 3 |
| S11 | Hudba a zvukové efekty | Hudba na pozadí + SFX z licencovaných zdrojov (LICENSES.md). | bez zmeny | Finál | 0 | 3 | 0 | 3 | – | Predmet: audio | Doplnky | 4 |
| M24 | Simulovaná odpoveď servera | Simulovaná IP, mesto, poskytovateľ – jasne označené ako ukážka. | Must → Should | Finál | 1 | 1 | 0 | 2 | – | ŠVP: siete | Doplnky | 5 |
| M07 | Android build (APK) | Ten istý obsah ako WebGL, Android 11+; povolenie neznámych zdrojov ako súčasť lekcie. | Must → Should | Finál | 3 | 0 | 1 | 4 | – | Pôvodné rozhodnutie tímu | Veľké projekty | 6 |
| M23 | Android sken bez povolení | Výrobca, model, verzia Androidu, vek bezpečnostnej aktualizácie, zámka obrazovky, USB ladenie, služby zjednodušeného ovládania. Zoznam appiek (package visibility) vypadol. | Must → Should, bez zoznamu appiek | Finál | 6 | 0 | 2 | 8 | 1.1–1.4 | Koncept STOPA | Veľké projekty | 7 |
| S14 | AI ukážka klonovaného hlasu | 1 nahrávka označená ako AI, s písomným súhlasom člena tímu. | NOVÉ (vyčlenené z M19) | Finál | 0 | 0 | 1 | 1 | – | ŠVP: riziká AI | Doplnky | 8 |
| S02 | Scenár 7: Fotka prezradí viac | Fotka s 3 únikmi (škola, dres, geotag); žiak ich nájde. | bez zmeny | Finál | 1 | 2 | 1 | 4 | 3.3 | Koncept STOPA | Veľké projekty | 9 |
| S01 | Žiadosti o povolenia ako herná situácia | Hra požiada o polohu/mikrofón; dá sa odmietnuť a hra pokračuje. | bez zmeny | Finál | 3 | 0 | 1 | 4 | 3.4 | Koncept STOPA | Veľké projekty | 10 |
| S07 | Rozšírená kontrola hesla | Lokálny zoznam ~1 000 hesiel + vzory. | bez zmeny | Finál | 1 | 0 | 1 | 2 | 2.2 | Koncept STOPA | Doplnky | 11 |

## Could

| ID | Požiadavka | Akceptačné kritérium | Zmena oproti v1 | Fáza | Zuzka | Alex | Adam | Spolu (h) | Kyberindex | Zdroj | Kvadrant |
|---|---|---|---|---|---|---|---|---|---|---|---|
| C07 | Mini-hra dvojková sústava | Pôvodný nápad na zvyšovanie náročnosti. | bez zmeny | — | 4 | 1 | 1 | 6 | – | ŠVP: kódovanie | Neoplatí sa |
| C10 | QR kód exportu telemetrie | QR vyžaduje externú knižnicu v Unity – iba ak zostane čas. | NOVÉ (vyčlenené z M18) | — | 2 | 0 | 0 | 2 | – | Profesor: telemetria | Doplnky |
| C11 | Ďalšie klony: Discord, Roblox, Minecraft | Potrebné iba pre S10 a C04. | NOVÉ (vyčlenené z M20) | — | 0 | 3 | 0 | 3 | – | Koncept STOPA | Doplnky |
| C12 | Ďalšie údaje zo zariadenia vo WebGL | Batéria, RAM, typ pripojenia, kamery/mikrofóny, blokovač reklám, tmavý režim, Client Hints model. | NOVÉ (vyčlenené z M03) | — | 2 | 0 | 1 | 3 | – | Koncept STOPA | Doplnky |
| S06 | Detektívny nástroj 3: pôvod obrázka | Fiktívne spätné vyhľadanie obrázka. | Should → Could | — | 3 | 1 | 0 | 4 | – | ŠVP: manipulácia | Neoplatí sa |
| S08 | Dve úrovne náročnosti | Ľahšia a ťažšia verzia scenára. | Should → Could | — | 3 | 0 | 3 | 6 | – | Diferenciácia ZŠ/gym. | Neoplatí sa |
| S03 | Scenár 8: QR nálepka | Falošná platba cez QR. | Should → Could | — | 0 | 1 | 2 | 3 | – | ŠVP: phishing | Doplnky |
| S04 | Scenár 9: Falošná AI appka | AI appka mimo obchodu žiada všetky povolenia. | Should → Could | — | 0 | 1 | 2 | 3 | – | ŠVP: malvér | Doplnky |
| S05 | Scenár 10: Prepojenie zariadenia | Naskenuj kód → útočník prepojí zariadenie. | Should → Could | — | 0 | 1 | 2 | 3 | – | Gym.: zabezpečenie komunikácie | Doplnky |
| S10 | Scenár: Robux/Minecoins zadarmo | Falošný generátor cez Discord-klon (potrebuje C11). | Should → Could | — | 0 | 1 | 2 | 3 | – | ŠVP: scam | Doplnky |
| C01 | Android: čas v appkách | Usage Access (potrebuje M07). | bez zmeny | — | 6 | 0 | 2 | 8 | – | ŠVP: digitálna hygiena | Neoplatí sa |
| C02 | Android: root | Heuristika rootu (potrebuje M23). | bez zmeny | — | 2 | 0 | 0 | 2 | – | – | Doplnky |
| C03 | Zastaraný prehliadač | Porovnanie s tabuľkou verzií. | bez zmeny | — | 2 | 0 | 0 | 2 | – | ŠVP: kyberbezpečnosť | Doplnky |
| C04 | Scenár: mikrotransakcie | Loot box a odpočet ponuky. | bez zmeny | — | 0 | 2 | 2 | 4 | – | ŠVP: online hry | Neoplatí sa |
| C05 | Scenár: ClickFix | Skôr pre gymnázium. | bez zmeny | — | 0 | 1 | 2 | 3 | – | ŠVP: malvér | Doplnky |
| C06 | Scenár: falošná celebrita / investícia | Statický AI obrázok + text. | bez zmeny | — | 0 | 1 | 2 | 3 | – | ŠVP: riziká AI | Doplnky |
| C08 | Odznaky a achievementy | Za Lupu a bezpečné rozhodnutia. | bez zmeny | — | 1 | 2 | 0 | 3 | – | Motivácia | Doplnky |
| C09 | Report ako obrázok / PDF | Stiahnutie reportu pre seba. | bez zmeny | — | 2 | 0 | 0 | 2 | – | – | Doplnky |

## Won't

| ID | Požiadavka | Dôvod | Zmena oproti v1 |
|---|---|---|---|
| W01 | Deepfake video | Vyradené tímom. | bez zmeny |
| W02 | Serverová telemetria, účty žiakov, online dashboard | GDPR pri deťoch; náhrada: M18 + S09. | bez zmeny |
| W03 | História prehliadania, cookies iných stránok, zoznam appiek vo WebGL | Sandbox prehliadača. | bez zmeny |
| W04 | Kontrola úniku hesla cez API | Iba odkaz na HIBP. | bez zmeny |
| W05 | Prihlásenie skutočnými účtami | Hra nikdy nepýta skutočné údaje. | bez zmeny |
| W06 | Skutočné logá a názvy platforiem | Iba klony (M20). | bez zmeny |
| W07 | iOS build | Mimo kapacity. | bez zmeny |
| W08 | Sextortion ako level | Iba info karta v M15. | bez zmeny |
| W09 | Skutočný dopyt na IP/geolokačnú službu | Simulované (M24). | bez zmeny |
| W10 | Dotazník o vlastnom správaní | Rozpor s konceptom. | bez zmeny |
| W11 | Zoznam nainštalovaných appiek na Androide (QUERY_ALL_PACKAGES) | Package visibility od Androidu 11 – vysoké riziko, malý prínos; vypadlo z M23. | NOVÉ |

## Zmeny po odovzdaní

| Dátum | ID | Zmena | Dôvod | Schválila |
|---|---|---|---|---|
| 15. 12. 2026 | M26 | Kanban zostáva v Trelle (vývoj); GitHub = kód, Issues (uloha.md, bug.md), PR, Milestones. Trello karty prepojené s GitHubom cez Power-Up. | Programátor pokračuje v Trelle; PM používa oba nástroje. R11, R45 | schválené PM |
| 12. 12. 2026 | M01 | Kritérium doplnené: telefón sa správa ako Android – zamknutá obrazovka so skutočným časom a notifikáciami, notifikačná lišta, odznaky neprečítaných správ, animácie a gestá; na obrazovke telefónu nie sú misie, body ani nápovedy. PIN sa zistí pozorovaním (odtlačky na displeji, osobný údaj v izbe), bez lístka a otáčania modelu. Päť appiek z pôvodného kritéria ostáva cieľom. | Audit realizmu (Top 5, bod 2); R18, R20, R21 | Zuzka |
| 12. 12. 2026 | M06 | Kritérium preformulované: scenár = udalosti v čase, akcie žiaka v telefóne vrátane vlastnej textovej odpovede, oneskorené dôsledky a 3-časťový debrief; pravidlá bodovania v JSON (`stopa-actions-v1`); nový scenár bez zásahu do kódu. Pôvodné „uzly so 2–3 voľbami“ platí iba pre staršie scenáre. | v0.6.0 (AI-026), princípy hrania v GDD; R19 | Zuzka |
| 12. 12. 2026 | M08 | Kritérium preformulované: správa na chat-klone, žiak odpovedá vlastným textom a hra neponúka odpovede. Kód v správe = 0 b, iná odpoveď alebo žiadna = 2 b, overenie hovorom cez Kontakty bez poslania kódu = 3 b (ukazovateľ 2.1). „Over iným kanálom“ je akcia v telefóne, nie uzol s voľbou. | Pilotné testovanie, princíp 1; R19 | Zuzka |
| 15. 12. 2026 | M05 | Stĺpec Kyberindex: 1.5, 1.6 → – (kategória 1 sa hodnotí až po implementácii merania zariadenia vo v0.8.0, R42) | Tabuľky ukazovateľov v `kyberindex.md` prepísané podľa bodovania v hre (R16, R41) | Zuzka |
| 15. 12. 2026 | M09 | Stĺpec Kyberindex: 2.3, 4.1, 4.2 → 4.1 (falošné prihlásenie, 3 / 2 / 0) | Tabuľky ukazovateľov v `kyberindex.md` prepísané podľa bodovania v hre (R16, R41) | Zuzka |
| 15. 12. 2026 | M10 | Stĺpec Kyberindex: 5.1, 5.2 → 2.3 (hlasovka z nového čísla, 3 / 2 / 0) | Tabuľky ukazovateľov v `kyberindex.md` prepísané podľa bodovania v hre (R16, R41) | Zuzka |
| 15. 12. 2026 | M11 | Stĺpec Kyberindex: 3.1, 3.2 → 3.1 (ochrana údajov, 100 − 25 za údaj), 5.1 (overenie profilu, 100 / 0) | Tabuľky ukazovateľov v `kyberindex.md` prepísané podľa bodovania v hre (R16, R41) | Zuzka |
| 15. 12. 2026 | M12 | Stĺpec Kyberindex: 4.3, 5.3 → 5.2 (školský oznam s AI fotkou, 3 / 2 / 0) | Tabuľky ukazovateľov v `kyberindex.md` prepísané podľa bodovania v hre (R16, R41) | Zuzka |
| 15. 12. 2026 | M13 | Stĺpec Kyberindex: 4.2, 4.4 → 4.2 (podiel správnych odpovedí v Lupe na odkaz, 0 – 100) | Tabuľky ukazovateľov v `kyberindex.md` prepísané podľa bodovania v hre (R16, R41) | Zuzka |
| 15. 12. 2026 | M23 | Stĺpec Kyberindex: 1.1–1.4 → – (kategória 1 sa hodnotí až po implementácii merania zariadenia vo v0.8.0, R42) | Tabuľky ukazovateľov v `kyberindex.md` prepísané podľa bodovania v hre (R16, R41) | Zuzka |
| 15. 12. 2026 | S01 | Stĺpec Kyberindex: 3.4 → 3.2 (povolenie pre appku, 2 / 1 / 0) | Tabuľky ukazovateľov v `kyberindex.md` prepísané podľa bodovania v hre (R16, R41) | Zuzka |
