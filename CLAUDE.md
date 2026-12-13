# STOPA

## Projekt

STOPA – edukačná hra o kybernetickej bezpečnosti pre 8. ročník ZŠ a gymnázium (inovovaný ŠVP, informatika). Predmet Multimediálne systémy, tímový projekt.

- Engine: Unity 6.3 LTS (6000.3.29f1), URP, uGUI, TextMeshPro, Input System, Newtonsoft.Json, glTFast. Verziu nemeň.
- Platformy podľa MoSCoW: WebGL (M02) a Android APK. Aktuálne funguje Windows build.
- Jazyky: SK + EN. Všetky texty sú v `Unity/Assets/_Stopa/Localization/sk.json` a `en.json`.
- Tím: Zuzka (PM / Scrum Master, schvaľuje zmeny rozsahu a dokumentácie), Matúš (programovanie), Alex (grafika), Adam (testovanie). Kapacita 4 h/týždeň na člena.
- Kanban: Trello (Backlog → To Do → In Progress → Testing → Done), prepojené s GitHubom cez Power-Up. GitHub slúži na kód, Issues (`uloha.md`, `bug.md`), PR a Milestones Prototyp / Finál. ID kariet `STOPA-NN` sú v commitoch a PR. Do Trella nemáš prístup, karty iba navrhuješ. Export boardu je mimo repozitára v `../stopa-podklady/trello.json`.
- Termíny od profesora: dotazník do 31. 12. 2026, v decembri online ukážka pokroku, odovzdanie cez portál v 2. polovici januára až začiatkom februára.

## Princípy hrania (záväzné, detail v `Docs/GDD.md`)

1. Žiak koná v telefóne (napíše vlastnú odpoveď – žiadne navrhované odpovede, skopíruje/pošle kód, otvorí odkaz, zavolá cez Kontakty, zablokuje/nahlási, ignoruje), nevyberá kvízovú odpoveď Dôverovať/Nahlásiť + zdôvodnenie.
2. Nie každá správa je útok (vrátane bežných správ ako mama alebo legitímnych variantov). Opatrnosť pri bežnej správe sa netrestá.
3. Žiadne okamžité ✓/✗ hodnotenie ani efekty po voľbe. Dôsledok príde v príbehu (oneskorené notifikácie / správy).
4. Vysvetlenie až v 3-časťovom debriefe na konci scenára: čo si urobil, čo to spôsobilo, čo by ťa ochránilo.
5. Body sa počítajú zo záznamu akcií (`ActionScenarioRun`) podľa pravidiel v JSON a v reporte je uvedený dôkaz.
6. Nič neprezrádza hru: na obrazovke telefónu nie sú misie, úlohy, body ani nápovedy. Útočník používa pozornosť, pozorovanie a sociálne inžinierstvo, nie hádanky (žiadny lístok s PIN-om ani otáčanie modelu). Telefón sa správa ako Android.

## Pravidlá kódu

- Používateľské texty iba v `Unity/Assets/_Stopa/Localization/sk.json` a `en.json` (žiadny natvrdo zakódovaný SK/EN text v C#).
- Scenáre, oneskorené udalosti, pravidlá bodovania a debrief sú v dátach (`Resources/StopaScenarios/*.json` a `Resources/StopaCases/*.json`, schéma `stopa-actions-v1`), nie v C#.
- Kategória 1 kyberindexu sa neexportuje do telemetrie (`stopa-class-v1`).
- Simulované útoky nikdy neodosielajú skutočné údaje.
- Nevytváraj duplicitné triedy, scény ani dátové súbory. Nepresúvaj existujúce priečinky.
- Ak sa správanie líši medzi Androidom, Windows a WebGL, uveď to v PR.
- Ak je dostupný Unity MCP, po každej zmene kódu skontroluj Unity Console a chyby oprav skôr, než povieš, že je tiket hotový. `Main.unity`, prefaby a `ProjectSettings/` meň iba vtedy, keď to tiket vyžaduje.

## Zdroje pravdy (v tomto poradí)

1. `Docs/MoSCoW.md` – odovzdaná MoSCoW v3 final a matica priorít (originály `Docs/STOPA-MoSCoW-v3-final.xlsx` a `Docs/STOPA-matica-priorit-final.pdf`). ID požiadaviek nikdy nevymýšľaj ani nemeň. Zmeny po odovzdaní sú iba v sekcii *Zmeny po odovzdaní* a v `Docs/rozhodnutia.md`.
2. `Docs/kyberindex.md` – pravidlá osobného kyberindexu. Stĺpec Kyberindex v `MoSCoW.md` určuje, ktorý scenár plní ktorý ukazovateľ.
3. `Docs/rozhodnutia.md` – denník rozhodnutí a otvorené otázky.
4. Kód v `Unity/Assets/_Stopa/` a git história – čo je reálne implementované. Stav je v `Docs/MoSCoW-stav.md`.
5. Ostatné dokumenty v `Docs/`.

Pre verziu v0.7.0 platí navyše: `Docs/v070/plan-v070.md` (špecifikácie A, A11, C a akceptačné kritériá), `Docs/v070/prototyp/` (záväzný vzor správania a časovania, návod v `README.md`) a `Grafika-zdroje/mockupy-v070/` (vzor vzhľadu). Prototyp je referencia, nie kód na kopírovanie.

Pri rozpore medzi zdrojmi nič potichu neopravuj. Zapíš rozpor ako **Otvorená otázka pre PM** (čo, kde, návrh riešenia) a pokračuj.

## Pravidlá pre dokumentáciu

- Dokumentácia opisuje iba to, čo je v kóde alebo schválené. Všetko ostatné označ ako **[Návrh]**, **[Predpoklad]** alebo **[Otvorená otázka]**.
- Pred zápisom stavu funkcie ho over v kóde alebo v testovacom protokole. Stavy: Nezačaté, Navrhnuté, Schválené, Implementuje sa, Implementované, Testuje sa, Otestované, Blokované. „Otestované“ iba s protokolom v `Docs/testovanie/protokoly/`.
- ADD = Art Design Document (Alex). Architektúra kódu patrí do TDD.
- Šprinty sú týždenné (pondelok – nedeľa). Záznamy idú do `Docs/zapisnice/` podľa `_sablona-sprintoveho-zaznamu.md`, názov `sprint-NN-RRRR-MM-DD.md` (dátum začiatku šprintu).
- Šprintový záznam obsahuje iba fakty doložené v Trelle, commitoch, tagoch, PR, AI logu alebo protokoloch, každý s odkazom na dôkaz. Nikdy nevymýšľaj stretnutia, prítomných, výroky ani rozhodnutia. Ak sa tím nestretol, forma koordinácie je „asynchrónne cez Trello a GitHub“. Spätne doplnený záznam má pod nadpisom poznámku o spätnom doplnení. Čo nevieš, nechaj ako `[doplní PM]`.
- Každé rozhodnutie zo šprintu zapíš aj do `Docs/rozhodnutia.md` (ďalšie číslo R..).
- Každá významná práca s AI → nový riadok v `Docs/AI-Development-Log.md` (formát a pravidlá sú v hlavičke súboru, tabuľka bez prázdnych riadkov).
- PDF v `output/pdf/` sa generujú z Markdownu. Po zmene .md sú PDF zastarané – upozorni na to, sám ich negeneruj.
- Jazyk dokumentov: slovenčina, názvy API a súborov anglicky.

## Štruktúra repozitára

Existujúce priečinky neprenášaj a nevytváraj nové mimo `Docs/` bez súhlasu PM. Pozor: `Docs/` s veľkým D.

- `Unity/` – Unity projekt. `Library/`, `Temp/`, `Logs/`, `UserSettings/`, `Builds/` nikdy needituj ani necommituj.
- `Unity/Assets/_Stopa/Scripts/` – kód (zodpovednosť programátora; na vetvách `feature/…` schválených PM aj PM), `Resources/StopaScenarios/` a `Resources/StopaCases/` – scenáre v JSON.
- `Unity/Assets/_Stopa/Art/Resources/StopaPrivate/` je mimo gitu (modely s licenciou na osobné použitie).
- `Grafika-zdroje/` – pracovné grafické zdroje a `LICENSES.md`.
- `Docs/` – GDD, ADD, TDD, MoSCoW-stav, AI log, `testovanie/`, `overenie/` (dotazník a pilot), `zapisnice/`, `odovzdanie/`.
- `output/` – vygenerované PDF a trailer.
- Súbor s Git LFS pointrom nie je skutočný asset.

## Git

- Commit rob po každom dokončenom tikete. Pridávaj iba konkrétne súbory, nikdy `git add .` ani `git add -A`. `Unity/Packages/manifest.json` a `packages-lock.json` (lokálny Unity MCP) nikdy necommituj.
- `push` a `merge` iba po výslovnom súhlase PM v aktuálnej session. Pred požiadaním ukáž, čo sa pošle alebo zlúči (`git status`, `git log --oneline origin/<vetva>..HEAD`), a počkaj na „áno“. Do vetvy sa zlučuje `merge`, nikdy `rebase`.
- Nikdy nerob force push, `reset --hard`, `clean`, `rebase`, mazanie vetiev ani priamy commit či push do `main`. Do `main` ide kód iba cez PR, ktorý zlučuje PM.
- Dokumentácia na vetve `docs/<tema>`, kód na vetve `feature/<tema>`, ktorú schválila PM (napr. `feature/v070-zivy-telefon`). Commit správa: `STOPA-NN: …`, `feat: …`, `fix: …` alebo `docs: …`. PR mergeuje PM.
- `README.md` meníš iba so súhlasom PM.


## Agent skills

### Issue tracker

Issues live in GitHub Issues on `Witchery/stopa`, managed with the `gh` CLI (the team Kanban stays in Trello). See `Docs/agents/issue-tracker.md`.

### Triage labels

Default vocabulary: `needs-triage`, `needs-info`, `ready-for-agent`, `ready-for-human`, `wontfix`. See `Docs/agents/triage-labels.md`.

### Domain docs

Single-context: one `GLOSSARY.md` at the repo root, ADRs in `Docs/adr/`. See `Docs/agents/domain.md`.
