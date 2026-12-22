# Testovací protokol – v0.7.0, WebGL build na ukážku 21. 12. 2026

**Dátum:** 18. 12. 2026 · **Tester:** Adam · **Build:** https://stopa-webgl.stonyoriole128.chatgpt.site/ (PR #6, vetva `codex/webgl-notebook`, commit 34b89b2) · **Zariadenia / prehliadače:** Windows, WebGL v prehliadači ChatGPT; tester potvrdil Chrome, Edge a Firefox. Verzie neuvedené.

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
| TC-DEMO-01 | CHYBA | Tester potvrdil Chrome s čistou cache. ZIP 10 s, server 40 s. Server prekročil cieľ približne 20 s. Možný vplyv internetového pripojenia zatiaľ nebol overený. Asistent predtým pozoroval načítanie približne 27 s alebo dlhšie. Úvod a prechod do izby fungovali. |
| TC-DEMO-02 | OK | PIN 1904 odomkol telefón, dva nesprávne PIN boli odmietnuté. Odtlačky s lampou a obe strany pohľadnice fungovali. Tester ručne potvrdil pohľadnicu a PIN. |
| TC-DEMO-03 | OK | Kód poslaný Dominikovi, oznámenia a správa od Kiky v Snapchate overené, 2.1 = 0. Tester ručne potvrdil gesto lišty aj prítomnosť upozornení v nej. Pri priechode bez odoslania kódu bola lišta prázdna. |
| TC-DEMO-04 | OK | Správa test sa odoslala, 2.1 zostalo 0. |
| TC-NB-01 | OK | Plocha a päť očakávaných e-mailov fungujú. Tester potvrdil oznámenie Foto klubu po skúške kliknutia, ako aj minimalizovanie a zatváranie okien. Plocha obsahuje aj Prípady a Tréning, čo sa líši od opisu protokolu. |
| TC-NB-02 | OK | Falošná doména, chybné prihlásenie 0, kontrola zámku a zavretie 100, nahlásenie bez kontroly 67. Variant sa mení pri novej hre. |
| TC-NB-03 | OK | Pravá doména otvorila galériu, kontrola a prihlásenie 100, bez kontroly 67. |
| TC-NB-04 | CHYBA | M13 správne 4/4 = 100. Pri 3/4 správne hra uviedla 75, protokol a pásmo v m13.json očakávajú 50. Zopakované. |
| TC-NB-05 | OK | Falošný mikrofón po kontrole odmietnutý 100, pravá kamera povolená bez kontroly 67. |
| TC-DEMO-05 | OK | Zopakované po M08, M09, M13 a dvoch ďalších prípadoch. Index 42/100, úroveň Ľahký terč, dôkazy a poznámka NCSI viditeľné. Odporúčania boli v troch kategóriách. Kód obmedzuje odporúčania na tri kategórie; štyri súčasne oprávnené kategórie sa v tomto priechode netestovali. |
| TC-DEMO-06 | OK | Tester poskytol STOPA-vysledok.json. Platný JSON obsahuje schému stopa-class-v1 a iba ID ukazovateľov 2.1, 3.3, 4.1, 4.2, 5.2 s číselným skóre. Bez mien, hesiel, správ a kategórie 1. Pôvodný pokus asistenta o zachytenie stiahnutia zlyhal; obsah bol overený z dodaného súboru. |
| TC-DEMO-07 | OK | Escape pozastavil hru a obnovil chat, EN bolo overené na telefóne, ploche a reporte. Efekty sa dali vypnúť a tester sluchovo potvrdil zvuky. Nastavenia vrátené na SK a zapnuté efekty. |
| TC-DEMO-08 | OK | Tester potvrdil fungovanie v Edge aj Firefoxe. Edge sa načítal do 20 s. Presný čas Edge, čas Firefoxu a verzie prehliadačov neboli uvedené. |
| TC-DEMO-09 | N/A | Fyzický Android nebol dostupný. |
| TC-DEMO-10 | OK | Jedna cesta od Začať po report približne 124 s vrátane kontrolných krokov. Bez pádu, pod cieľom 12 minút. Čas zahŕňa interakcie pri testovaní. |

## Nájdené chyby

| # | GitHub Issue | Závažnosť | Popis | Platforma | Stav | Riešenie |
|---|---|---|---|---|---|---|
| 1 | [#7](https://github.com/Witchery/stopa/issues/7) | blokuje ukážku | M13: pri 3/4 správnych e-mailoch report ukáže 75/100, podľa pásma m13.json má byť 50/100. | Windows / WebGL, SK | otvorená | Po oprave zopakovať TC-NB-04. |
| 2 | nezaložené | nízka (predbežne) | TC-DEMO-01: Chrome s čistou cache, server 40 s oproti cieľu približne 20 s. ZIP 10 s. Edge do 20 s. Vplyv pripojenia neoverený. | Windows / WebGL | na opakovanie | Zmerať Chrome pri porovnateľnom pripojení. |

### Dôkazy M13

Súhrn potvrdil 3 zo 4 správnych e-mailov. V tej istej hre report ukázal 4.2 = 75/100. Žiacka knižka a Mestská knižnica boli otvorené, Podpora školského účtu nahlásená a VaporGames otvorený.

![Súhrn 3 zo 4](https://github.com/user-attachments/assets/cdc68b9f-4d32-4c1e-b148-e636a054f446)

![Report 4.2 so skóre 75](https://github.com/user-attachments/assets/ab179dcb-01e0-48a3-901a-e0f87f227042)

## Zhrnutie

Zatiaľ nie. Ukážka sa dá prejsť, ale podľa kritérií protokolu zlé bodovanie M13 blokuje ukážku. Po oprave zopakovať TC-NB-04. Fyzický Android nebol overený. Čas Firefoxu nebol zaznamenaný. Pri TC-DEMO-05 sa limit troch odporúčaní overil aj v kóde, štyri súčasne oprávnené kategórie sa v priechode netestovali. Discord nebol odoslaný.

