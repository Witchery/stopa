# Prompty – Claude Code – 2026-12-17

Automatický záznam promptov (hook UserPromptSubmit). Odpovede: export relácie cez /export.

## 23:44 · witchery · relácia 967a17af

<pasted_content id="7468">
Pracuj na vetve codex/webgl-notebook, iba v Docs/. Kód nemeň. Najprv ukáž plán.
1. Z Docs/testovanie/protokoly/2026-12-18-webgl-ukazka.md prepíš definície TC-DEMO-01 až 10 a TC-NB-01 až 05 na koniec Docs/testovanie/testovacie-pripady.md v rovnakom formáte tabuľky (ID, Oblasť, Predpoklad, Kroky, Očakávaný výsledok, Platforma). Commit 1: protokol + testovacie-pripady.md.
2. Do Docs/rozhodnutia.md over posledné R a O (má byť R53 a O15) a pridaj na koniec tabuliek:
R54 | 17. 12. 2026 | Ukážka 21. 12. sa robí z verejného WebGL buildu z vetvy codex/webgl-notebook (PR #6, 34b89b2). Do ukážky sa do vetvy pridáva iba dokumentácia. feature/notebook a feature/platformy sú zmrazené a nemergujú sa. | Build obsahuje telefón, notebook aj WebGL opravy a spustí sa bez inštalácie, zmrazenie chráni ukážku | M02, M09, M13, S01, PR #6 | audit vetiev 17. 12. 2026 | Zuzka
R55 | 17. 12. 2026 | Platí implementácia notebooku z feature/notebook. Alternatíva z feature/platformy sa nepreberá. Po ukážke sa z feature/platformy prenesú iba Escape pre všetky klávesnice, Build Windows x64, WebGL spúšťač, ScenarioTests a protokol WebGL. | Notebook vznikol dvakrát paralelne, PR #6 stavia na feature/notebook | M09, M13, S01, TDD §10 | PR #6 | Zuzka
R56 | 17. 12. 2026 | v0.7.0 ide do main cez PR #6 po ukážke, po teste podľa protokolu 2026-12-18 a doplnení AI logu, potom tag v0.7.0. feature/v070-zivy-telefon sa uzatvára. Uzatvára O2. | PR #6 obsahuje celú feature/v070-zivy-telefon | M02, README | PR #6 | Zuzka
O16 | Licencie a značky modelov vo verejnom WebGL builde: sú v ňom modely s Free3D Personal Use License (Modern Bed, Modern Chair 11)? Sú viditeľné logá ASUS alebo Apple? | a) nahradiť CC0 modelmi, b) stiahnuť build z verejného webu po ukážke, c) potvrdiť, že sa nepoužívajú | 20. 12. 2026
O17 | WebGL build je na stopa-webgl.stonyoriole128.chatgpt.site, M02 požaduje GitHub Pages | a) presunúť na GitHub Pages do odovzdania, b) zmeniť M02 v Zmenách po odovzdaní | po ukážke
O2 označ ako uzavretú rovnako, ako boli uzavreté skoršie otázky (odkaz na R56). Commit 2: rozhodnutia.md.
3. Do Docs/AI-Development-Log.md over posledné ID (má byť AI-036) a pridaj:
| AI-037 | 17. 12. 2026 | Zuzka | Claude (Opus 5.5, claude.ai, projekt STOPA) | Audit vetiev po pushoch 17. 12., výber verzie na ukážku, testy pre ukážku, plán do 21. 12. | Porovnanie 5 vetiev, zoznam častí chýbajúcich z feature/platformy, riziká (licencie, hosting, AI log), protokol 2026-12-18-webgl-ukazka.md, správy na Discord | Prijaté: ukážka z PR #6, R54–R56, O16–O17. Opravené: AI najprv uviedla, že chýba úvodná obrazovka M04, pri kontrole sa ukázalo, že je v builde (menu.intro.*) | Kontrola git histórie a diffov v klone repa, PM prešla verejný build v prehliadači | R54–R56, protokol pre testera |
Commit 3: AI-Development-Log.md.
Každý commit s vymenovanými súbormi, nikdy git add . Nepushuj.
Unity/Packages/manifest.json a packages-lock.json sú lokálne zmenené, nikdy ich necommituj ani nevracaj.
</pasted_content id="7468">

## 23:45 · witchery · relácia 967a17af

<pasted_content id="7468">
Súhlasím, začni podľa plánu s týmito úpravami:
- O2 uzavri rovnako ako O6, teda odstráň riadok z Otvorených rozhodnutí.
- V commite 2 oprav aj R51 až R53 na 7 stĺpcov: Zdroj zvlášť, Schválila = [doplní PM]. Text rozhodnutí nemeň.
- Docs/ai-prompty/2026-12-17-claude-code.md teraz necommituj. Po 3 commitoch ho pridaj ako samostatný commit 4: "docs: prompty Claude Code 17. 12. 2026".
- PDF v output/pdf negeneruj.
Nepushuj.
</pasted_content id="7468">
