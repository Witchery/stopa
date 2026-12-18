# Prompty – Claude Code – 2026-12-14

Automatický záznam promptov (hook UserPromptSubmit). Odpovede: export relácie cez /export.

## 23:50 · witchery · relácia 6968bd0f

<pasted_content id="3e1a">
Prišiel výsledok testu v0.7.0 (Adam s ChatGPT agentom, build rc1, 14. 12.). Urob:

1. Testovacie prípady (Docs/testovanie/testovacie-pripady.md) – aktualizuj zastarané očakávania:
   - bodové škály 100/50/30 v TC-M09-01, TC-M11-01, TC-T04-01, TC-T04-02, TC-T04-04, TC-T07-01, TC-T10-01 prepíš na aktuálnu škálu 3/2/0 (R16),
   - TC-T09-01 a TC-T12-01: Úlohy a Tvoja STOPA už nie sú na telefóne (R27), uprav kroky na notebook a HUD,
   - TC-M18-01: odstráň krok „Triedny súhrn“ (nie je v hre ani vo v0.6.0, M18 = export), ak je súhrn v inej požiadavke, odkáž na ňu,
   - TC-IZBA-05 a 06 označ „iba s lokálnymi modelmi StopaPrivate, nie v release builde“.
2. Protokol Docs/testovanie/protokoly/2026-12-14-windows-rc1.md podľa _sablona-protokolu.md: build rc1, tester Adam (ChatGPT agent), výsledky po TC-ID. TC-V07-15 zapíš ako PASS – overil ručne Matúš 14. 12. Pri FAIL TC-V07-06, TC-MENU-01, TC-IZBA-02 a čiastočnom TC-V07-11 uveď „čaká na ručné overenie“. Pridaj poznámku, že agent nevie spoľahlivo testovať ťahanie myšou, krátke animácie a časovanie.
3. Skontroluj v kóde dve podozrenia a povedz, či ide o chybu:
   - TC-MENU-01: zatvorí Escape pauzové menu? (StopaRoom.cs ToggleMenu, zmeny klávesov z T08)
   - TC-V07-11: po Zablokovať sa zobrazí „Kontakt bol zablokovaný.“, zmizne pole a menu už neponúka Zablokovať?
   Nič neopravuj, kým ti nepotvrdím.
4. AI-Development-Log.md: riadok za testovanie s ChatGPT agentom (Adam) – čo otestoval, čo nezvládol, ako sa to overilo.
Commit lokálne, push po mojom súhlase.
</pasted_content id="3e1a">
