# Zadanie: Zuzka

[Spoločné zadanie](spec-v080.md). Ty uvoľňuješ cestu ostatným: škola, rozhodnutia, zlučovanie, texty, dokumentácia, odovzdanie.

| ID | Úloha | Termín | Hodiny |
| --- | --- | --- | --- |
| ZU1 | Dohodnúť hodinu s kamarátkou učiteľkou | **do 27. 12.** | 0,5 |
| ZU2 | Zlúčiť PR #6, tag v0.7.0, vetva v080, nahrať zadania | **st 23. 12.** | 1 |
| ZU3 | Správa tímu na Discord | **st 23. 12.** | 0,2 |
| ZU4 | Rozhodnutia a zmeny MoSCoW do repozitára | ne 27. 12. | 1 |
| ZU5 | Registrácia na portáli a účty tímu | **do 5. 1.** | 1 |
| ZU6 | Schvaľovať texty a PR | priebežne do 24 h | 3 |
| ZU7 | Texty na kontrolu učiteľovi alebo psychológovi | st 6. 1. | 0,5 |
| ZU8 | Metodický list pre učiteľku a záznamový hárok | po 11. 1. | 1,5 |
| ZU9 | v0.8.0-rc1 a v0.8.0 | 10. a 12. 1. | 1 |
| ZU10 | Hodina v triede: vedie ju učiteľka, ty zoberieš poznámky a exporty | 13. – 15. 1. | 1 |
| ZU11 | Výber najviac 5 zmien | so 16. 1. | 1 |
| ZU12 | GDD, TDD, ADD, README, stav požiadaviek, PDF | 18. – 22. 1. | 5 |
| ZU13 | Odovzdanie na portál | **so 23. 1.** (posledná možnosť ne 24. 1. o 18:00) | 1,5 |
| ZU14 | Prezentácia a skúška | 25. – 26. 1. | 2 |

## ZU1 – Škola (cez kamarátku, ktorá učí informatiku)

Dohodni s ňou týchto šesť vecí, prvé tri hneď:

1. Deň a hodina medzi 13. a 15. januárom, náhradne 18. januára. Ktorý ročník a koľko žiakov.
2. Či treba súhlas riaditeľa a informáciu pre rodičov, a kto ich vybaví.
3. Že v hre sú vety o falošnej nahej fotke a vydieraní. Texty dostane do 6. 1. a rozhodne, či sú pre triedu vhodné, prípadne sa opýta školského psychológa.
4. Aké sú tam počítače a prehliadač, či idú slúchadlá a či pôjde spustiť Windows verzia z USB.
5. Skúška na jednom školskom počítači v utorok 12. 1.
6. Že žiakom vopred nepovie, o čom hra je. Stačí: „Vyskúšate hru, ktorú robia študenti. Správajte sa ako na svojom telefóne.“

## ZU2 – Základ pre tím

Hotové 22. 12. 2026: ukážka a protokol WebGL sú v `main` (PR #9), tag `v0.7.0`, vetva `feature/v080-zivy-den` so zadaniami a prototypom. Kroky neopakuj.

## ZU3 – Správa na Discord

```text
Ahojte, máme termíny aj plán. Skúška je 26. 1., odovzdať musíme do 24. 1. Medzi 13. a 15. 1. si hru zahrajú žiaci v triede, takže v0.8.0 musí byť hotová 12. 1.

ZAČNITE TÝMTO: Docs/v080/prototyp/prototyp-v080.html
Stiahnite, otvorte v prehliadači a zahrajte si celý deň, raz ako opatrný a raz ako dôverčivý žiak. Vpravo pri každej obrazovke vidíte, kto ju robí a čo musí platiť.

Čo sa mení:
• situácie sú jeden deň v telefóne a notebooku, appka Prípady zmizne
• čo žiak prezradí ráno, to útočník použije večer
• na konci uvidí, čo si o ňom útočník zapísal
• najdôležitejšie: musí to pôsobiť ako skutočný telefón, nie ako hra

Vaše zadania s termínmi a promptami (Claude aj GPT), vetva feature/v080-zivy-den:
• Docs/v080/spec-v080.md – spoločné, prečítajte ako prvé
• zadanie-matus.md, zadanie-alex.md, zadanie-adam.md

Prvé termíny:
• Alex 27. 12. – chýbajúce časti z feature/platformy
• Matúš 29. 12. – kostra dňa, Alex na ňu čaká
• Adam 30. 12. – doplniť 4 otázky do dotazníka, vety od 10 ľudí do 7. 1.

Do 28. 12. mi napíšte:
1. koľko hodín máte do 10. 1. (Matúš a Alex to majú asi na 19 h)
2. čo vám v prototype alebo zadaní nesedí

Každý mení iba svoje súbory (zoznam je v spec, časť 9). Keď sa niekde zaseknete alebo budete meškať viac ako deň, píšte hneď.
```

## ZU4 – Zápis rozhodnutí

Pred zápisom over posledné číslo v `Docs/rozhodnutia.md`. Prompt pre Claude Code:

```text
Vetva docs/v080-rozhodnutia z feature/v080-zivy-den. Zapíš do Docs/rozhodnutia.md tieto rozhodnutia PM (over najprv posledné číslo R a O, posun čísla, ak treba) a zodpovedajúce riadky do sekcie Zmeny po odovzdaní v Docs/MoSCoW.md. Najprv mi ukáž znenie, potom čakaj.

R57 19. 12. Debrief ako komiks s tromi políčkami, 8 pravidiel do vrecka, report v troch vrstvách (M14, M15).
R58 19. 12. Výber postavičky v komikse. 22. 12. odložené po obhajobe.
R59 19. 12. Detské názvy kategórií nad oficiálnymi.
R60 19. 12. M09 bez varovania prehliadača, platí R53.
R61 22. 12. Termíny: v0.8.0 12. 1., trieda 13. – 15. 1., v1.0 22. 1., odovzdanie do 24. 1., skúška 26. 1.
R62 22. 12. Vyhodnocovanie: body dávajú pravidlá, naučený model číta odpovede v M11, rozhodovací strom vyberá ďalší ťah útočníka (pripomienka vyučujúceho 21. 12.).
R63 22. 12. Situácie tvoria jeden deň a nadväzujú na seba. M10, M11, M12 a S02 sa presunú do telefónu, appka Prípady zmizne z plochy (nahrádza R49).
R64 22. 12. „Čo sa mohlo stať“ v troch stupňoch vrátane textu o falošnej nahej fotke a vydieraní. Pred triedou text skontroluje učiteľ alebo psychológ. W08 platí, vydieranie nie je level.
R65 22. 12. Upozornenia INFO / WARNING / DANGER iba tam, kde by boli aj na skutočnom zariadení, nikdy pred rozhodnutím žiaka.
R66 22. 12. „Nauč filter“ ako rozšírenie M13 v Tréningu, neboduje sa.
R67 22. 12. Vlastníctvo súborov a vetvy podľa Docs/v080/spec-v080.md, AGENTS.md pre Codex a GPT.
R68 22. 12. 3 zo 4 e-mailov v M13 = 75 bodov, Issue #7 nie je chyba.
O14 rieši oneskorenie 25 s. O15 rieši komiks.
R69 22. 12. Ukazovateľ 5.1: overoval 100, neoveroval a nič neprezradil 67, neoveroval a prezradil 0. Uprav aj Docs/kyberindex.md. Platí od v0.8.0.
Do CLAUDE.md doplň: vetvu v0.8.0, odkaz na Docs/v080/, Alex aj programuje, termíny.
```

## ZU6 – Ako zlučovať PR

Zlúč, iba ak platí všetko:

1. Druhý programátor napísal, že to videl.
2. PR mení iba súbory svojho vlastníka (spec časť 9).
3. Sú tam kroky na ručný test a autor ich naozaj prešiel.
4. Texty SK aj EN máš prečítané. Znejú ako od skutočných ľudí, nie ako poučka.

```powershell
gh pr list
gh pr diff <číslo> --name-only
gh pr merge <číslo> --merge
```

Každú nedeľu o 20:00: čo je zlúčené, čo mešká, čo vypadáva. AI log zapisuješ ty z popisov PR (posledné číslo je AI-037), aby si dvaja nedali rovnaké ID.

## ZU8 a ZU10 – Hodina v triede

Hodinu vedie učiteľka sama, nikto z tímu tam nie je. Do 11. 1. preto potrebuje:

- odkaz na hru, záložný Windows ZIP a odkaz na dotazník
- metodický list: priebeh hodiny, čo hra meria, čo je v exporte
- záznamový hárok (nižšie)
- telefón na človeka z tímu, ktorý počas hodiny odpovie na technický problém

Žiakom neradí a mená nezapisuje, stačí „žiak 1“, „žiak 2“. Po hodine pošle hárok a exporty Zuzke, tá ich v ten istý deň dá Adamovi (AD8).

| Čo sledovať | Ako zapísať |
| --- | --- |
| Kde sa zasekli viac ako minútu | obrazovka a čo skúšali |
| Čo povedali nahlas | doslovne |
| Kto dohral jadro do 22 minút | počet z počtu |
| Kedy to prestalo pôsobiť skutočne | obrazovka |
| Technické problémy | počítač, prehliadač |

Ak je niekto z textov nesvoj, hru ukončí a porozpráva sa s ním. Linka pomoci: 116 111.

## Rozhodovacie body

| Kedy | Otázka | Ak nie |
| --- | --- | --- |
| pi 8. 1. | Splnil model podmienky zo spec 4.3? | kľúčové slová |
| pi 8. 1. | Sú preč modely s licenciou na osobné použitie? | build bez nich |
| ne 10. 1. o 18:00 | Je zlúčené MT1 až MT7 a AX1 až AX8? | čo nie je, ide do v0.9.0, trieda hrá bez toho |
| po 11. 1. | Je TC-V08-01, 02, 15 a 20 v poriadku? | v utorok iba opravy, žiadne nové veci |
| st 20. 1. | Koniec nových funkcií | nedokončené sa vypne |

## ZU13 – Odovzdanie

Podľa `Docs/odovzdanie/checklist.md`:

- [ ] zdrojový kód (ZIP z tagu v1.0), WebGL a Windows build
- [ ] odkaz na GitHub Pages (M02, O17)
- [ ] GDD, ADD, TDD ako nové PDF, testovacie protokoly, README
- [ ] trailer do 1 minúty, krátky opis projektu
- [ ] výsledky dotazníka a čo sa podľa nich zmenilo
- [ ] AI log
- [ ] Adam stiahol balík z portálu a spustil ho na čistom počítači

Nahraj v sobotu, v nedeľu iba kontrola.

## Ak 26. 1. nevyjde na dobrú známku

Pripomienky zapísať v ten istý deň, 27. – 30. 1. opravy, odovzdať do 31. 1. na termín 2. 2. Druhá možnosť je do 7. 2. na termín 9. 2.
