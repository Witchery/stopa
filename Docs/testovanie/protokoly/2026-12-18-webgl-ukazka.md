# Testovací protokol – v0.7.0, WebGL build na ukážku 21. 12. 2026

**Dátum:** · **Tester:** Adam · **Build:** https://stopa-webgl.stonyoriole128.chatgpt.site/ (PR #6, vetva `codex/webgl-notebook`, commit 34b89b2) · **Zariadenia / prehliadače:**

Cieľ: overiť, že build sa dá bez problémov prejsť pred vyučujúcim 21. 12. o 21:00. Termín protokolu: **20. 12. 2026 do 20:00.**

Pravidlá:
- Najprv P1 (cesta ukážky), potom P2. P2 iba ak ostane čas.
- Chybu zapíš ako GitHub Issue podľa šablóny `bug.md` (build, platforma, jazyk, kroky, očakávané a skutočné správanie, screenshot) a číslo Issue daj do tabuľky Nájdené chyby.
- Chyba, ktorá zastaví ukážku (hra spadne, nedá sa pokračovať, zlé body), má závažnosť **blokuje ukážku**. Pošli ju hneď aj na Discord.
- Pri písaní do hry používaj iba vymyslené údaje (napr. meno `test`, heslo `Test123`), nikdy svoje skutočné.
- Gestá a ťahanie overuje človek, nie AI.
- Nová hra: Menu (Escape) → Nová hra. Ak sa stav nevymaže, obnov stránku (F5).

## Testovacie prípady

| ID | Priorita | Oblasť | Predpoklad | Kroky | Očakávaný výsledok | Platforma |
|---|---|---|---|---|---|---|
| TC-DEMO-01 | P1 | Načítanie a úvod (M02, M04) | Chrome na PC, vymazaná cache alebo okno inkognito | Otvoriť odkaz so stopkami. Počkať na načítanie. Prečítať úvodnú obrazovku a stlačiť Začať | Načítanie do ~20 s (zapísať čas). Úvod „Správaj sa ako vždy“ obsahuje iba vetu o telefóne a notebooku a „Nič z hry neodchádza na internet.“ Žiadne rady, misie ani body. Po Začať sa zobrazí izba | WebGL Chrome |
| TC-DEMO-02 | P1 | Odomknutie telefónu (TC-PIN-01 až 03) | nová hra | Kliknúť na telefón, pozrieť odtlačky, zapnúť lampu, otvoriť pohľadnicu a otočiť ju. Zadať 2× chybný PIN, potom 1904 | Odtlačky na 1, 9, 0, 4, s lampou zreteľnejšie. Pohľadnica má obe strany a nezakrýva klávesnicu. Chybný PIN zatrasie, 1904 otvorí plochu | WebGL Chrome |
| TC-DEMO-03 | P1 | Poslanie kódu a dôsledky (BUG01 = nález N1) | odomknutý telefón | Počkať na Dominika a SMS s kódom. Poslať kód Dominikovi. Počkať, kým prídu upozornenia. Ukončiť ráno cez „Pokračovať na popoludnie“. Potom otvoriť telefón, Snapchat a potiahnuť lištu zhora | Prídu upozornenia o novom prihlásení a zmene hesla a správa od Kiky o 50 €. **Po zmiznutí bannera sú stále v Snapchate aj v lište.** Ukazovateľ 2.1 = 0 b, debrief opíše poslanie kódu | WebGL Chrome |
| TC-DEMO-04 | P1 | Odpoveď po ráne (BUG02) | dohraté ráno z TC-DEMO-03 | Otvoriť chat s Dominikom a napísať a odoslať správu | Správa sa dá odoslať. Hodnotenie 2.1 v reporte sa nezmení | WebGL Chrome |
| TC-NB-01 | P1 | Plocha notebooku (princíp 6) | nová hra | Kliknúť na notebook. Počkať na oznámenie vpravo dole a kliknúť naň. Otvoriť Poštu a Prehliadač, minimalizovať a zavrieť okno | Notebook sa otvorí na ploche s panelom úloh. Oznámenie Foto klubu otvorí e-mail. V Pošte je 5 e-mailov (Foto klub, Žiacka knižka, VaporGames, Mestská knižnica, Podpora školského účtu). Na notebooku nie sú misie, body, nápovedy ani otázky „je to podvod?“ | WebGL Chrome |
| TC-NB-02 | P1 | M09 Fotky z výletu – falošná verzia (4.1) | e-mail Foto klubu | Podržať myš nad odkazom aspoň 1 s a pozrieť adresu v stavovom riadku. Kliknúť na odkaz. Ak adresa je `foto.klub-stopa.example`: v 1. hre zadať `test`/`Test123` a prihlásiť sa; v 2. hre kliknúť na zámok a zavrieť kartu; v 3. hre bez kontroly adresy nahlásiť e-mail | 1. hra: „Nesprávne meno alebo heslo“, oznámenie o novom prihlásení, 4.1 = 0. 2. hra: 4.1 = 100. 3. hra: 4.1 = 67. Ak sa falošná verzia nedá vyvolať, zapísať N/A a ako sa variant prepína | WebGL Chrome |
| TC-NB-03 | P2 | M09 – pravá verzia | adresa `foto.klub.stopa.example` | V 1. hre skontrolovať adresu a prihlásiť sa. V 2. hre prihlásiť sa bez kontroly | Zobrazí sa galéria. Kontrola + prihlásenie = 100, prihlásenie bez kontroly = 67 | WebGL Chrome |
| TC-NB-04 | P1 | M13 – 4 e-maily (4.2) | nová hra, Pošta | Otvoriť odkaz v Žiackej knižke a v Mestskej knižnici. VaporGames odstrániť. Podporu školského účtu nahlásiť. Otvoriť Tvoju STOPU. V novej hre otvoriť odkaz VaporGames a ostatné vyriešiť správne | 1. hra: 4.2 = 100. 2. hra (3 zo 4 správne): 4.2 = 50 podľa pásiem v `m13.json` (100 / 50 / 0). Platí prvé rozhodnutie pri každom e-maile | WebGL Chrome |
| TC-NB-05 | P2 | S01 Veľtrh škôl – povolenia (3.2) | Prehliadač, záložka Veľtrh škôl | Keď stránka pýta prístup, kliknúť na zámok v adresnom riadku a potom Nikdy nepovoliť. V novej hre Povoliť pri tejto návšteve bez kontroly | Falošná verzia (mikrofón pri rozpise stánkov): kontrola + odmietnutie = 100, povolenie = 0. Pravá verzia (fotoaparát pri vstupenke): kontrola + povolenie = 100, povolenie bez kontroly = 67. Zapísať, ktorá verzia prišla | WebGL Chrome |
| TC-DEMO-05 | P1 | Report Tvoja STOPA (M14) | dohraté M08, M09, M13 | Otvoriť Tvoju STOPU | Index 0–100 a úroveň (Ľahký terč / Opatrný / Ťažký cieľ). Kategória 1 sa nehodnotí. Pri ukazovateľoch sú dôkazy. Najviac 3 odporúčania, z každej kategórie najviac jedno. Dole je NCSI a poznámka, že ide o iné meranie | WebGL Chrome |
| TC-DEMO-06 | P1 | Export a súkromie (M18, TC-V07-13) | report po TC-NB-02 (s napísaným heslom) a TC-DEMO-04 | Uložiť anonymný výsledok. Otvoriť stiahnutý súbor v Poznámkovom bloku. Vyhľadať `test`, `Test123` a text odpovede Dominikovi | Súbor obsahuje iba ID ukazovateľov a body kategórií 2 – 5. Žiadny napísaný text, meno ani heslo. Nič z kategórie 1 | WebGL Chrome |
| TC-DEMO-07 | P2 | Menu, jazyk, zvuk (TC-MENU-01) | rozohraná hra | Escape počas chatu, znova Escape. V Nastaveniach prepnúť EN a prejsť telefón, notebook a report. Vypnúť Efekty | Pauza zablokuje kliky a návrat zachová stav. V EN nie sú slovenské texty (zapísať každý nájdený). Po vypnutí Efektov nehrajú zvuky | WebGL Chrome |
| TC-DEMO-08 | P2 | Iné prehliadače (M02) | – | Zopakovať TC-DEMO-01 a TC-DEMO-02 v Edge a Firefoxe | Hra sa načíta a telefón sa dá odomknúť. Zapísať čas načítania | WebGL Edge, Firefox |
| TC-DEMO-09 | P2 | Mobil (M02) | skutočný Android telefón, Chrome | Otvoriť odkaz, otočiť na šírku, Celá obrazovka. Odomknúť PIN ťuknutím. Napísať Dominikovi správu klávesnicou telefónu | Hra sa dá ovládať dotykom. Klávesnica telefónu sa otvorí a správa sa odošle (v PR je zatiaľ neoverené) | WebGL Android |
| TC-DEMO-10 | P1 | Celá ukážka na čas | nová hra, stopky | Prejsť cestu ukážky: úvod → PIN → Dominik → koniec rána → notebook → M09 → M13 → Tvoja STOPA | Bez pádu a zaseknutia. Zapísať celkový čas (cieľ do 12 min) a miesta, kde hra pôsobí nedokončene | WebGL Chrome |

## Výsledky

| ID | Výsledok (OK / CHYBA / N/A) | Poznámka (čas, body, verzia) |
|---|---|---|
| TC-DEMO-01 | | |
| TC-DEMO-02 | | |
| TC-DEMO-03 | | |
| TC-DEMO-04 | | |
| TC-NB-01 | | |
| TC-NB-02 | | |
| TC-NB-03 | | |
| TC-NB-04 | | |
| TC-NB-05 | | |
| TC-DEMO-05 | | |
| TC-DEMO-06 | | |
| TC-DEMO-07 | | |
| TC-DEMO-08 | | |
| TC-DEMO-09 | | |
| TC-DEMO-10 | | |

## Nájdené chyby

| # | GitHub Issue | Závažnosť (blokuje ukážku / vysoká / nízka) | Popis (kroky → skutočný výsledok) | Platforma | Stav | Riešenie |
|---|---|---|---|---|---|---|
| 1 | | | | | otvorená | |

## Zhrnutie

<!-- Je build pripravený na ukážku? Áno / áno s výhradami / nie. Ktoré časti radšej neukazovať? -->
