# STOPA – evidencia využitia AI

Tento súbor dokladá, ako tím pri vývoji používal AI: čo AI navrhla, čo tím prijal, upravil alebo odmietol a ako sa správnosť overila. Návrh AI nie je správny len preto, že ho vytvorila AI; za výsledok zodpovedá tím.

## Pravidlá

- Jeden riadok = jedna významná práca s AI (kód, texty, grafika, testy, plánovanie). Drobné otázky sa nezapisujú.
- Každý člen zapisuje svoje použitie AI sám, najneskôr do konca týždňa.
- Commit s kódom alebo obsahom od AI má v správe ID záznamu, napr. `AI-012`.
- Pri kóde sa uvádza, kto ho preveril a akým testom. Bez testu je výsledok „neoverené“.
- Odmietnuté návrhy sa zapisujú tiež, aj s dôvodom.
- Plné zadanie (prompt) sa uloží ako odkaz na konverzáciu alebo ako príloha v `Docs/`; v tabuľke je len skratka.

## Záznamy

| ID | Dátum | Člen | Nástroj | Zadanie (skrátene) | Výstup AI | Prijaté / upravené / odmietnuté | Ako overené | Výsledok |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| AI-001 | 22. 11. 2026 | Zuzka | Claude (claude.ai, projekt STOPA) | Analýza projektových dokumentov: požiadavky MoSCoW, riziká, prototyp, architektúra, harmonogram, prvé úlohy | Dokument „STOPA – Úvodná analýza a plán na schválenie“ | Prijaté: prototyp na M08, opatrenia na kapacitu programátora a zúženie R1 – R5, doplnenie pravidiel kyberindexu, definícia exportu telemetrie. Upravené: verzia Unity 6.3 LTS, ADD = Art Design Document. Odmietnuté: harmonogram na Whiteboard (nepotrebný popri Trelle). | Kontrola PM proti MoSCoW tabuľke a dokumentu kyberindexu; údaj NCSI overený na ncsi.ega.ee | Schválené PM 22. 11. 2026 |
| AI-002 | 22. – 23. 11. 2026 | Zuzka | Claude (claude.ai, projekt STOPA) | STOPA-01: postup inštalácie Unity a založenia projektu v repozitári | Postup krok za krokom (verzia, moduly, umiestnenie projektu, kontrola .gitignore a LFS) | Prijaté: Unity 6.3 LTS (6000.3.29f1), šablóna Universal 2D, VS Code namiesto Visual Studia. Odmietnuté: Unity 6.6, ktorú Hub ponúkol ako predvolenú; Unity Version Control a GitHub provider v Hube; vypnutie Smart App Control | `git status` po vytvorení projektu: žiadne Library/, Temp/, Logs/ | OK, prvý commit projektu |
| AI-003 | 22. 11. 2026 | Zuzka | Claude (claude.ai, projekt STOPA) | STOPA-09: texty scenára M08 v SK a EN, karta „Ako sa chrániť“, dôkazy a tip pre ukazovateľ 2.1 | `m08-sk.json` a `m08-en.json`, 50 kľúčov | Prijaté na kontrolu tímu. Vynechaný odkaz bezpecnenanete.eset.com (nepodarilo sa ho overiť) | Kontrola platnosti JSON a zhody kľúčov SK/EN skriptom; Linka detskej istoty 116 111 overená vo verejných zdrojoch | Čaká na kontrolu tímu do 26. 11. |

| AI-004 | 28. 11. 2026 | Matúš – na overenie tímom | Codex | Hrateľný prototyp STOPA a doplnenie tímovej grafiky | uGUI telefón, vetvenie M08, SK/EN, karta ochrany, tri PNG odznaky, Windows build | M08 podľa schváleného prototypu. Nové obrazovky a odznaky čakajú na kontrolu tímu. | 8 kontrol vetvenia v C#, kontrola 86 kľúčov SK/EN, ručný prechod vetvami v aplikácii pre Windows | Windows zostavený a spustený. WebGL a Android zatiaľ neoverené. |

| AI-005 | 28. 11. 2026 | Matúš – na overenie tímom | Codex | Ďalšie úlohy MoSCoW a realistickejšia interaktívna izba | M13, M16, karty ochrany, 3D pohľad z výšky očí, biele pulzujúce svetlá, CC0 modely a materiály | Zdrojové modely a textúry sú zapísané v Grafika-zdroje/LICENSES.md. | 12 kontrol domény a sily hesla, 8 kontrol vetvenia M08, kontrola zhody 156 kľúčov SK/EN a Windows build | Automatizované kontroly prešli. WebGL a Android čakajú na overenie. |

| AI-006 | 28. 11. 2026 | Matúš – na overenie tímom | Codex | Široké rozhranie notebooku, navigácia po izbe a vydanie prototypu pre Windows | Aplikácie notebooku, návrat o bod, tapeta a knihy s atribúciou, spúšťač z klonu | Verejná verzia používa modely s licenciou CC0 a CC BY 4.0. Modely Free3D na osobné použitie zostali v lokálnom priečinku. | Kliknutie na notebook a otvorenie SMS boli overené v hre. | WebGL a Android čakajú na overenie. |

## Súhrn (doplní Zuzka na konci projektu)

Počet záznamov podľa člena tímu a typu práce (kód, texty, grafika, testy, plánovanie).
