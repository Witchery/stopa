# STOPA – denník rozhodnutí
 
Každé rozhodnutie, ktoré mení rozsah, technológiu, architektúru alebo spôsob práce. Nové riadky sa pridávajú na koniec tabuľky. Riadky s `[doplní PM]` treba doplniť alebo potvrdiť. Spätne doplnené riadky (pred 5. 12. 2026) vychádzajú z git histórie, AI logu a projektových súborov.
 
| # | Dátum | Rozhodnutie | Dôvod | Dotknuté ID / dokumenty | Zdroj | Schválila |
|---|---|---|---|---|---|---|
| R01 | [doplní PM] | Koncept hry STOPA (hra v telefóne, údaje zo zariadenia žiaka, hlasovky) schválený profesorom | Inovatívny prístup namiesto kvízu | GDD | e-mail / konzultácia s profesorom | profesor |
| R02 | [doplní PM] | Telemetria iba ako lokálny anonymný export, nič sa neodosiela | Požiadavka profesora + GDPR pri deťoch | M18, S09, W02 | MoSCoW v1 – hárok Rozhodnutia | Zuzka |
| R03 | 16. 11. 2026 | Osobný kyberindex podľa NCSI: 5 kategórií, body 1–3, priemer percent kategórií | Návrh profesora využiť NCSI | M14, `kyberindex.md` | dokument „STOPA – Osobný kyberindex“ | Zuzka |
| R04 | 22. 11. 2026 | MoSCoW v1; hrateľný prototyp na scenári M08 | Najnižšia technická náročnosť, väzba na ukazovateľ 2.1 | M08, MoSCoW v1 | AI-001 | Zuzka |
| R05 | 22. 11. 2026 | ADD = Art Design Document; architektúra patrí do TDD | Zadanie predmetu | ADD, TDD | AI-001 | Zuzka |
| R06 | 23. 11. 2026 | Unity 6.3 LTS (6000.3.29f1), šablóna Universal 2D, VS Code; Unity 6.6 odmietnutá | Stabilná LTS verzia | TDD, README | AI-002, commit STOPA-01 | Zuzka |
| R07 | 27. 11. 2026 | MoSCoW v2 + matica priorít; v3 final (M07, M23, M24 → Should; nové M25, M26, S14, C10–C12, W11) | Must zúžený na 51 % kapacity | `MoSCoW.md` | odovzdané súbory v3 a matica | Zuzka |
| R08 | 28. 11. 2026 | Interaktívna 3D izba (GLB modely, glTFast) namiesto čisto 2D rozhrania; 6. 12. 2026 potvrdené, izba v hre ostáva | Izba je užitočná a hru spestruje | M01, ADD, TDD | AI-005, AI-006, stretnutie 6. 12. 2026 | Zuzka |
| R09 | 28. 11. 2026 | Modely s licenciou na osobné použitie (Free3D) mimo gitu, v `StopaPrivate/` | Licenčné podmienky | `Grafika-zdroje/LICENSES.md` | AI-006 | [na schválenie PM] |
| R10 | 2. 12. 2026 | M08 presunutý na JSON engine scenárov (M06), ďalšie prípady v rovnakom formáte | Dátovo riadené scenáre | M06, M08–M12, S01, S02 | AI-016 | [doplní PM] |
| R11 | 5. 12. 2026 | Kanban zostáva v Trelle; GitHub pre kód, Issues, PR a Milestones; prepojenie cez Power-Up | Programátor pokračuje v Trelle, PM používa oba nástroje | M26 (zmena znenia) | rozhodnutie PM | Zuzka |
| R12 | 5. 12. 2026 | Spätné šprintové záznamy Š1–Š3 z git histórie, Trella a AI logu; od Š4 pravidelné krátke stretnutie každý týždeň | Doplnenie chýbajúcej evidencie šprintov | `zapisnice/` | rozhodnutie PM | Zuzka |
| R13 | 6. 12. 2026 | Programátor označí v Trelle karty na otestovanie; tester ich po otestovaní presunie do Done | Jasné odovzdanie práce na testovanie | README (Kanban) | stretnutie 6. 12. 2026 | Zuzka |
| R14 | 6. 12. 2026 | Chatovacia appka Bodkruh (EN DotLoop) premenovaná na Snapchat | Z pôvodného názvu nebolo jasné, o akú appku ide | M08, `sk.json`, `en.json`, GDD | stretnutie 6. 12. 2026 | Zuzka |
| R15 | 6. 12. 2026 | Nedostatky z pilotného testovania odstráni programátor | Pilotné testovanie | `testovanie/protokoly/` | stretnutie 6. 12. 2026 | Zuzka |
| R16 | 6. 12. 2026 | Bodovanie kyberindexu: dokumentácia sa upraví podľa bodovania v hre (TDD §6); rieši O1 | Bodovanie je už implementované v hre | M14, `kyberindex.md`, TDD, MoSCoW v3 (stĺpec Kyberindex) | stretnutie 6. 12. 2026 | Zuzka |
| R17 | 12. 12. 2026 | Verzia v0.7.0 vznikne z tagu `v0.6.0` zlúčeného s `main`, kód na vetve `feature/v070-zivy-telefon`. Rozsah: telefón ako Android a živý telefón (A), odpoveď vlastným textom v M08 (A11), odomknutie telefónu pozorovaním (C). Údaje zo zariadenia (B, M03) presunuté do v0.8.0. Merge a tag robí PM, termín 19. 12. 2026 | Ukážka vyučujúcemu 21. 12. 2026, kapacita PM asi 22 h | M01, M03, M06, M08 | plán v0.7.0 (Claude Doc), konzultácia PM s Claude 12. 12. 2026 (AI-027) | Zuzka |
| R18 | 12. 12. 2026 | Princíp 6: nič neprezrádza hru. Na obrazovke telefónu nie sú misie, úlohy, body ani nápovedy; útočník používa pozornosť, pozorovanie a sociálne inžinierstvo, nie hádanky | Herné skratky (lístok s PIN-om, otáčanie modelu) žiaci považujú za primitívne a nič nové ich nenaučia | GDD §1, `CLAUDE.md` | plán v0.7.0 (Claude Doc), konzultácia PM s Claude 12. 12. 2026 (AI-027) | Zuzka |
| R19 | 12. 12. 2026 | M08: žiak odpovedá vlastným textom, hra neponúka navrhované odpovede. Ukazovateľ 2.1: kód v niektorej správe = 0 b, iná odpoveď alebo žiadna = 2 b, overenie hovorom cez Kontakty bez poslania kódu = 3 b | Navrhované odpovede prezrádzajú, čo je správne | M06, M08, `kyberindex.md` 2.1, GDD | plán v0.7.0 (Claude Doc), konzultácia PM s Claude 12. 12. 2026 (AI-027) | Zuzka |
| R20 | 12. 12. 2026 | Odomknutie telefónu pozorovaním: telefón patrí staršiemu súrodencovi, PIN sa zistí z odtlačkov na displeji a z pohľadnice s dátumom narodenín; zámka bez nápovedy (5 pokusov, potom 30 s). Lístok s PIN-om, otáčanie modelu a lekcia „Kam patrí PIN?“ sa rušia | Princíp 6 (R18) | M01, GDD | plán v0.7.0 (Claude Doc), konzultácia PM s Claude 12. 12. 2026 (AI-027) | Zuzka |
| R21 | 12. 12. 2026 | Telefón sa správa ako Android: Roboto, Material Symbols, zamknutá obrazovka, notifikačná lišta, odznaky neprečítaných správ, animácie a gestá. Karta „Prvá situácia“ zmizne, *Pokračovať na popoludnie* a *Tvoja STOPA* sa presunú mimo obrazovky telefónu | Audit realizmu (Top 5, bod 2), princíp 6 | M01, GDD | plán v0.7.0 (Claude Doc), konzultácia PM s Claude 12. 12. 2026 (AI-027) | Zuzka |
 
## Otvorené rozhodnutia
 
| # | Otázka | Možnosti | Termín |
|---|---|---|---|
| O2 | WebGL build (M02, Must) blokovaný licenciou Unity v dávkovom režime | aktivovať Unity Personal v Hube a zostaviť z Editora | [doplní PM] |
| O3 | Rozdelenie dokumentácie: MoSCoW v3 M21 (GDD Adam, ADD Alex, TDD + README Zuzka) vs. `Docs/README.md` (GDD Zuzka + tím, TDD Matúš) | zjednotiť podľa toho, kto programuje | [doplní PM] |
| O4 | M08: kód napísaný slovami („štyri osem dva…“) alebo iba jeho časť („482“) hra za únik nepovažuje | a) stačí rozpoznať číslice (návrh pre v0.7.0); b) rozšíriť o slová a časti kódu | pred implementáciou A11 |
| O5 | Zvyšky kvízu v rozpore s princípmi 3 a 6: varovanie „rozhoduješ naslepo“ (M13), karty ochrany s dvoma voľbami (M15), odznaky a fajky (C08), appky Prípady a Tréning v doku (D3) | preformulovať kritériá vo v0.8.0; vo v0.7.0 iba presun Prípadov a Tréningu na druhú stranu plochy | po 21. 12. 2026 |
 