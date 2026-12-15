# Prompty – Claude Code – 2026-12-15

Automatický záznam promptov (hook UserPromptSubmit). Odpovede: export relácie cez /export.

## 00:03 · witchery · relácia 6968bd0f

<pasted_content id="3e1a">
Rozhodnutia PM:
- O10, M11: platí R16 (dokumentácia sa prispôsobuje bodovaniu v hre). TC-M11-01 a TC-T10-01 nechaj, uprav kyberindex.md pre M11 podľa kódu (0–100, ochrana 100 − 25 za údaj, overenie 100/0) a túto časť O10 uzavri.
- O10, M09: TC-T04-01 až 04 označ ako zrušené (voľba verdiktu nie je v kóde), TC-M09-01 prepíš na akcie podľa m09 a O10 uzavri. Zapíš do R38 alebo nového R.
- Zablokovať po konci rána: oprava schválená (skryť menu aj tlačidlo hovoru v hlavičke chatu po konci rána, StopaPhone.cs:698). Samostatný commit fix:, doplň do protokolu ako nález s nízkou závažnosťou.
- Závažnosť v protokole: Zablokovať po konci rána = nízka; Escape, lišta potiahnutím a dvere = „čaká na ručné overenie“. Pri Escape doplň zistenie z kódu (dvojité stlačenie pauzu znova otvorí).
- QualitySettings.asset: vráť (git restore) a zisti, čo antiAliasing na 4 nastavuje (skript v repe, balík, Unity pri otvorení). Nič nemeň, iba mi napíš príčinu.
- Commitni aj Docs/ai-prompty/2026-12-14-claude-code.md.

Potom ukáž git status. Push všetkých commitov schvaľujem, ak git status ukáže iba manifest.json a packages-lock.json.
</pasted_content id="3e1a">

## 00:09 · witchery · relácia 6968bd0f

<pasted_content id="3e1a">
Rozhodnutia PM:
- QualitySettings.asset: commitni antiAliasing 4 pre Ultra, aby súbor sedel s URP assetom (samostatný commit, zapíš ako R). Zníženie MSAA v UniversalRP.asset rieši programátor pri WebGL/Android buildoch.
- O11: prepíš tabuľky v kyberindex.md podľa kódu a TDD §6 (R16). Jeden commit. Na konci mi daj prehľadnú tabuľku „ukazovateľ – bolo – je – prípad“, ktorú dám do zápisnice a ukážem na prezentácii. O11 uzavri.
- Opravu Zablokovať (d14a36a) over v Unity cez MCP: Console čistá, ráno → Pokračovať na popoludnie → chat s Dominikom bez menu a hovoru. Výsledok zapíš do protokolu.
Push po mojom súhlase.
</pasted_content id="3e1a">

## 00:23 · witchery · relácia 6968bd0f

Push 4 commitov schvaľujem.
O12: doplň do sekcie Zmeny po odovzdaní v MoSCoW.md riadky so zmeneným priradením ukazovateľov podľa R41 (ID požiadaviek nemeň). Do Docs/v070/handoff alebo odovzdanie-timu.md pridaj tabuľku „bolo – je“ z kyberindexu a vetu, že kategória 1 sa hodnotí až po implementácii merania zariadenia (v0.8.0, M23, M05). Commit lokálne, push po mojom súhlase.
Potom dnes končíme.

## 19:03 · witchery · relácia a5dcdeb4

<ide_opened_file>The user opened the file d:\UsersData\Documents\UCM_TT\3.rocnik\Multimedialne_Systemy\Projekt\stopa-start\stopa\Docs\zapisnice\sprint-05-2026-12-15.md in the IDE. This may or may not be related to the current task.</ide_opened_file>
V Docs/zapisnice/sprint-05-2026-12-15.md premenuj R42 → R43 a R43 → R44 (R42 v rozhodnutia.md je MoSCoW). Obe doplň do Docs/rozhodnutia.md v rovnakom formáte ako R41. Commitni iba tieto 2 súbory, push po mojom odsúhlasení.
