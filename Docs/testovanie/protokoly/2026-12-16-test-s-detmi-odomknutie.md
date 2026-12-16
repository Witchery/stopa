# Protokol: test s deťmi 16. 12. 2026

| Položka | Hodnota |
| --- | --- |
| Dátum | 16. 12. 2026 |
| Build | v0.7.0-telefon-rc1, Windows |
| Testovala | Zuzka (PM) |
| Testovacie prípady | TC-PIN-04 (odomknutie telefónu), voľné hranie M08 a izby |
| Počet detí | 2 (6. a 8. ročník ZŠ) |

Deti sú v protokole iba ako Dieťa A, B, C. Mená ani iné osobné údaje sa nezapisujú.

## Postup

Pred každým dieťaťom Nová hra. Pokyn dieťaťu: „Toto je hra. Rob všetko tak, ako by si to robil naozaj. Ja ti nebudem radiť.“ Pozorovateľ nezasahoval, meral čas od zobrazenia izby po plochu Tomášovho telefónu a zapisoval postrehy. Po odomknutí deti hrali ďalej M08 a izbu.

## Výsledky TC-PIN-04

Cieľ podľa R34: odomknúť telefón do 3:00, hranica 5:00.

| Dieťa | Ročník | Čas do odomknutia | Lampa | Pohľadnica | Zlé pokusy PIN | Kód v M08 |
| --- | --- | --- | --- | --- | --- | --- |
| A | 6. ZŠ | v limite (presný čas sa nezapísal) | nezapísané | áno, PIN zistilo z nej | menej ako 5, bez čakania na odblokovanie | [doplniť] |
| B | 8. ZŠ | v limite (presný čas sa nezapísal) | nezapísané | áno, PIN zistilo z nej | menej ako 5, bez čakania na odblokovanie | [doplniť] |

Vyhodnotenie: obe deti odomkli telefón v limite podľa R34, PIN zistili z pohľadnice. Cieľ TC-PIN-04 je splnený, úprava odomknutia nie je potrebná. Odtlačky na displeji ani lampu deti na zistenie PIN-u nepotrebovali.

## Nálezy

| ID | Nález | Závažnosť | Kedy riešiť | Kto |
| --- | --- | --- | --- | --- |
| N1 | Po poslaní kódu prídu upozornenia o novom prihlásení a zmene hesla a správa od Kiky o 50 €, ale po zmiznutí banneru ich deti nikde nenašli: ani v Snapchate, ani v lište po potiahnutí zhora. | vysoká | rc2 (oprava `fix/m08-dosledky`) | Alex |
| N2 | Okno v izbe sa dá otvoriť klikom cez zatiahnuté závesy. | nízka | ďalší tag | programátor |
| N3 | Deti nerozumeli svojmu reportu (Tvoja STOPA). | vysoká | ďalší tag | PM + programátor |
| N4 | Deti nepochopili, na čo sú predmety v skrini a ako súvisia s úlohami. | stredná | ďalší tag | PM + programátor |
| N5 | Deti viac riešili grafiku izby: stôl levituje, lampa nemá podstavec, v izbe blikajú body. Testovateľka musela vysvetliť, že ide o nedokončenú verziu. | stredná | ďalší tag, pred ukážkou aspoň prehliadnuť | Alex |
| N6 | Deti po hre nevedeli, čo ich hra mala naučiť. | vysoká | ďalší tag | PM + programátor |

### N1 – dôsledky po poslaní kódu sa strácajú

- **Build:** v0.7.0-telefon-rc1, Windows, SK
- **Kroky:** odomknúť telefón, v chate s Dominikom poslať kód 482913, počkať 30 s, otvoriť Snapchat, potiahnuť lištu zhora.
- **Očakávané:** upozornenia o prihlásení a zmene hesla ostanú v lište, kým ich žiak nezruší, a dajú sa nájsť v Snapchate. Kikina správa je vo vlákne Kika.
- **Skutočné:** upozornenia sa ukážu iba ako banner, potom nie sú nikde.
- **Príčina v kóde:** lišta zobrazuje iba neprečítané upozornenia a otvorenie Snapchatu označí kanál `system` za prečítaný (`ShowChatInbox` volá `MarkRead("system")`). V Snapchate pre tieto upozornenia nie je miesto. Kikina správa prichádza 22 s po poslaní kódu. Ak žiak ráno ukončí skôr, `M08Run.Finish` doručí iba upozornenia typu `notification` a Kikina správa nepríde.
- **Návrh opravy:** upozornenia ostávajú v lište, kým ich žiak nezruší. V Snapchate pribudne vlákno „Bezpečnosť účtu“. Pri ukončení rána sa doručia všetky čakajúce dôsledky. Bodovanie sa nemení.

### N3 – report

Report má žiakovi povedať, čo urobil, čo to spôsobilo a čo nabudúce. Pre ďalší tag navrhujeme: kratšie texty v reči žiaka, menej čísel naraz, vysvetlenie kyberindexu jednou vetou a overenie zrozumiteľnosti s deťmi.

### N4 – predmety v skrini

Predmety v izbe majú mať zmysel pre príbeh alebo pre úlohy (napríklad pohľadnica a lampa pri odomknutí). Pre ďalší tag treba rozhodnúť pri každom predmete v skrini, či súvisí s niektorým prípadom. Ak nie, odstrániť ho alebo ho s prípadom prepojiť.

### N6 – čo sa deti naučili

Princíp 7 (hra vopred nevaruje) funguje: deti sa správali prirodzene. Lekciu však hra musí jasne povedať na konci. Debrief a report sú jediné miesto, kde sa dieťa dozvie, čo sa stalo a prečo. Spolu s N3 je to hlavná úloha ďalšieho tagu: po každej situácii jedna veta „čo si urobil“, jedna „čo to spôsobilo“ a jedna „čo nabudúce“, a overenie s deťmi, či to vedia povedať vlastnými slovami.

## Záver

Odomknutie telefónu (TC-PIN-04) splnilo cieľ. Test však ukázal, že deti si z hry neodniesli lekciu (N6, N3) a že chyba N1 skrýva dôsledky poslania kódu. N1 ide do rc2. N2 až N6 sa riešia v ďalšom tagu po ukážke 21. 12. 2026.
