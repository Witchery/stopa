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
