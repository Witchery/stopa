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

## 20:49 · witchery · relácia a5dcdeb4

<pasted_content id="72c8">
Pokračuj na vetve feature/v070-zivy-telefon. R43 a R44 sú hotové (f15c278). Urob 4 commity, každý iba s menovanými súbormi:

1. M26: v Docs/MoSCoW.md, sekcia Zmeny po odovzdaní, riadok M26 – dátum 15. 12. 2026, stav „schválené PM“. Do Docs/rozhodnutia.md pridaj R45 vo formáte R41: Kanban ostáva v Trelle (Backlog → To Do → In Progress → Testing → Done), GitHub slúži na kód, Issues, PR a Milestones; rieši M26. V Docs/MoSCoW-stav.md zmeň M26 z BLOKOVANÉ podľa R45.
2. Vytvor .github/ISSUE_TEMPLATE/uloha.md (názov, čo sa má vytvoriť, pre koho, výsledok, kedy je hotová) a bug.md (build, platforma, jazyk, kroky reprodukcie, očakávané správanie, skutočné správanie, screenshot). V rozhodnutia.md uzavri O6.
3. Docs/MoSCoW-stav.md aktualizuj k 15. 12. 2026 podľa MoSCoW v3 (Docs/MoSCoW.md) a stavu v0.7.0. DONE iba s dôkazom (commit, protokol, TC). M02 ostáva BLOKOVANÉ, M14 ČIASTOČNE (chýba veta o NCSI).
4. Do Docs/AI-Development-Log.md pridaj za AI-032 tieto dva riadky bez zmeny:

| AI-033 | 15. 12. 2026 | Zuzka | Claude (Opus 5.5, claude.ai, projekt STOPA) | Prehľad úloh pre PM, návrh reálneho notebooku (Pošta, Prehliadač, M09, M13, S01, M04) | Prehľad v Claude Docs, klikací prototyp a plocha v Design canvas, zadanie assetov pre Alexa, prompt na M26/O6/MoSCoW-stav | Prijaté; rozsah do 21. 12. = Pošta + Prehliadač + M09/M13 (rozhodnutie PM) | Logika bodovania overená skriptom proti m09.json a s01.json, vzhľad overený v náhľade | Pripravené na odovzdanie programátorom |
| AI-034 | 15. 12. 2026 | Zuzka | Claude (Opus 5.5, claude.ai, projekt STOPA) | Zadanie notebooku pre programátorov, úvodné prompty pre Claude Code, rozdelenie úloh do 21. 12. | Docs/v070/notebook/ (README, prototyp-notebook.html, Prototyp.dc.html), Docs/ai-prompty/2026-12-16-init-programatori.md, správy na Discord | Prijaté; PM zúžila obrazovku M04 na dve informácie bez rád o údajoch, z toho pravidlo: text žiaka sa neukladá ani neexportuje | Prototyp prejdený v prehliadači; oprava: overenie adresy sa počíta až po 1 s nad odkazom | Odoslané tímu, implementácia čaká |

Nepridávaj manifest.json ani packages-lock.json. Push až po mojom odsúhlasení.
</pasted_content id="72c8">
