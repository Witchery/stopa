# Klikací prototyp M08 – v0.7.0 (referencia pre implementáciu)

**Na prezretie: otvor `prototyp.html` dvojklikom v prehliadači** (Chrome, Edge, Firefox). Nepotrebuje Unity ani internet; bez internetu sa namiesto písma Roboto použije systémové písmo. Hra sa ovláda myšou: lampa a pohľadnica v izbe, telefón v strede, vpravo panel pre programátorov s časovou osou a bodmi.

Záväzný je stav v hre na vetve `feature/v070-zivy-telefon`. Prototyp neobsahuje neskoršie doplnky z hry (stmavnutie displeja po 20 s, pohľadnicu pri priblíženom telefóne, animácie z T11).

`Prototyp.dc.html` je zdroj klikacieho prototypu z Design plátna „STOPA v0.7.0 – telefón po úpravách“ (artboard 7). Nie je to kód hry a do Unity sa nekopíruje. Slúži ako záväzný vzor správania a orientačný vzor vzhľadu pre implementáciu v Unity/C#.

## Čo je kde v súbore

| Časť | Kde v súbore | Čo z nej prevziať |
|---|---|---|
| Časová os udalostí (A4) | funkcia `initial()`, pole `queue` | udalosti so sekundou `at`, kanálom a textom; v Unity ich nesie `m08.json` |
| Vlastná odpoveď (A11) | metóda `send()` | rozpoznanie kódu: zo všetkých správ Dominikovi sa odstránia medzery, bodky a pomlčky a hľadá sa `482913`; reakcie Dominika (časť kódu → „A zvyšok?“, 1. odmietnutie → nátlak, 2. → „Tak nič.“, kód → reťaz následkov) |
| Bodovanie 2.1 | `renderVals()`, premenná `score` | kód v správe = 0 b, overenie hovorom cez Kontakty bez kódu = 3 b, inak 2 b |
| Banner (A2) | `tick()`, `banner`, `bannerQ` | 4 s, ďalší čaká vo fronte, nezobrazí sa v otvorenej konverzácii |
| „píše…“ (A5) | funkcia `typDur()`, `isTyping()` | 0,8 s + 0,03 s na znak, max. 3 s pred správou |
| Odznaky (A3) | `unreadOf()`, `readUntil` | počet neprečítaných na ikone, vynuluje sa otvorením konverzácie |
| Zamknutá obrazovka, PIN (A0b, C) | `lockNotifs`, `pressKey()`, `keys` | obsah SMS skrytý na zámke, PIN 1904, odtlačky na 1, 9, 0, 4 vždy jemne viditeľné, pri zapnutej lampe zreteľné (R32), 5 zlých pokusov → 30 s |
| Notifikačná lišta (A0h) | `shadeOpen`, `tiles`, `shadeNotifs` | rýchle prepínače iba vizuálne, ťuk na notifikáciu otvorí konverzáciu |
| Hovor (overenie) | `call`, `tick()` | Kontakty → Dominik → po 2,5 s spojenie a jeho reakcia; hovor cez Snapchat nikto nezdvihne |
| Debrief | `dbWhat`, `dbEffect`, `dbPin` | 3 časti + otočenie pohľadu pri PIN-e, text žiaka ako dôkaz |
| Vzhľad | HTML nad skriptom | farby, rozmery (telefón 390 × 844), písmo Roboto, poradie prvkov |

Texty sú návrh. V hre patria do `sk.json` a `en.json`, nie do kódu.

Panel pre programátorov a izba v prototype sú pomôcky na ukážku. V hre je izba 3D a panel neexistuje.

Súvisiace: `Docs/v070/plan-v070.md` (špecifikácie A, A11, C a akceptačné kritériá), `Grafika-zdroje/mockupy-v070/` (6 statických obrazoviek).
