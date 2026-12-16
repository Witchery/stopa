# STOPA v0.7.0 – WebGL a mobilný chat

16. 12. 2026 · Alex · `feature/platformy` · Unity 6000.3.29f1 · Windows

## Zostavenie a spustenie

Prvý pokus skončil kódom 198. Po aktivácii Unity Personal v Hube Editor úspešne zostavil revíziu `5fcacfc` príkazom `-buildTarget WebGL -executeMethod Stopa.Editor.StopaWebBuild.Build`. Verzia v Player Settings zostala `0.6.0`, preto na rozlíšenie používame Git revíziu. Lokálny build obsahuje modely z `StopaPrivate` určené na osobné použitie. Na verejné nasadenie treba zostaviť čistý checkout bez tohto priečinka.

1. V Editore s WebGL Build Support prepnúť na Web a zvoliť **STOPA → Build WebGL**.
2. V koreni repozitára spustiť `Play-STOPA-WebGL.cmd` (Windows, Python 3). Otvorí sa lokálny server len pre `Builds/WebGL/`. Zastavenie cez Ctrl+C. Pri inom systéme použiť `python3 Unity/Tools/Serve-STOPA-WebGL.py`.

## Výsledok po opravách

Lokálny build z `e9e3884` skončil úspešne, návratový kód 0. Test cez Playwright a vizuálnu kontrolu snímok. Časy sú od otvorenia stránky po zmiznutie načítavacej lišty na localhoste.

| Prehliadač | Čas | Overené |
|---|---|---|
| Chrome 158.0.8127.108 | 6,9 s | PIN, pohľadnica, otvorenie a vyčistenie lišty, banner, kopírovanie SMS, „píše…“, odoslanie Enterom, zachovanie konceptu pri príchode odpovede, prázdny koncept po reštarte, blokovanie a 2/3. |
| Edge 159.0.4402.55 | 10,3 s | PIN, chat bez blokovania, ukončenie rána a návrat do chatu. Zmizli menu s blokovaním, hovor aj vstupné pole. |
| Chrome 158.0.8127.108, emulovaný Android 844 × 390 | 9,7 s | Dotykové odomknutie, vstup HTML, odoslanie cez Enter, šípku aj OK. Ťuknutie mimo poľa zachovalo koncept aj po otvorení a zatvorení lišty potiahnutím. |

V týchto troch priechodoch sa už neobjavili chyby chýbajúcich kolízií. V samostatnom pokuse s Chromium 159.0.8154.6 (8,6 s) pri rýchlom zadávaní PIN-u s odstupom približne 350 ms zostali vyplnené len dve zo štyroch pozícií. V Chrome s dlhším odstupom a čakaním na vykreslenie sa telefón odomkol. Na fyzickom mobile treba preveriť rýchle ťukanie a viditeľnosť chatu s klávesnicou. Firefox a verejný hosting sa netestovali.

## Prvý priechod vo WebGL

Chrome 158.0.8127.108, plocha hry 960 × 600, a Chromium 159.0.8154.6 s dotykovou emuláciou Androidu 844 × 390. Od navigácie po zmiznutie načítavacej lišty ubehlo lokálne 6,7 s a 9,2 s. Tieto časy nemerajú interaktivitu ani sťahovanie z internetu. Tabuľka zachytáva stav pred opravami.

| Test | Stav | Pozorovanie |
|---|---|---|
| T08 – vlastná odpoveď | Čiastočne | Chrome prijal text, šípka odoslala správu raz. Enter ponechal text v poli. Pri opakovaní rána zostal koncept. Emulácia Androidu otvorila HTML pole, potvrdenie klávesnice zachovalo koncept, šípka ho odoslala a prišla odpoveď. |
| TC-V07-05 | Čiastočne | Banner Dominika otvoril vlákno. SMS nasledovala bez prekrytia. Kopírovanie zobrazilo potvrdenie a ponuku vloženia kódu. Bez presného merania 4 s a bez všetkých kombinácií obrazoviek. |
| TC-V07-06 | Čiastočne | Potiahnutie myšou od stavového riadka na ploche otvorilo lištu s prepínačmi, konverzáciami a SMS. Klik na Dominikovu notifikáciu otvoril chat. Na zámke sa lišta neotvorila. Zostáva dlhý zoznam a fyzický dotyk. |
| TC-V07-14 | Čiastočne | Pred prvou správou Dominika bolo v zozname „píše…“. V otvorenom chate sa pred odpoveďou ukázal rovnaký stav v hlavičke aj bublina s bodkami. |
| TC-V07-11 a R39 | Čiastočne | Zablokovanie zobrazilo potvrdenie, ďalšia nátlaková správa po 45 s neprišla, hodnotenie 2/3. V samostatnom priechode bez blokovania po konci rána zmizlo menu s blokovaním aj hovor. Zostáva samostatné nahlásenie. |
| T09 | Čiastočne | Otočenie karty ukázalo obe strany. Na PIN klávesnici boli štyri odtlačky. Odomknutie fungovalo cez klávesnicu aj ťuknutím v emulácii. V SK sa prianie dotýkalo známky. |

## Druhý priechod po opravách

Revízia `1d6f055`, rovnaký Chrome. Načítavacia lišta zmizla po 7,3 s.

- **T08.** Enter odoslal „ahoj“ práve raz. Počas prichádzajúcej odpovede sa dalo dopísať „kon“ na „koncept“. Po voľbe „Skúsiť situáciu znova“ bolo pole prázdne.
- **TC-V07-05, 06, 14.** Banner otvoril Dominikov chat, tlačidlo SMS skopírovalo kód. Lišta zobrazila konverzácie aj SMS. „Vymazať všetko“ vyčistilo lištu aj odznaky aplikácií. Po opätovnom otvorení sa prázdna lišta zatvorila potiahnutím nahor. „píše…“ bolo viditeľné v zozname aj v chate.
- **TC-V07-11.** Samostatné nahlásenie účtu zobrazilo „Účet bol nahlásený.“ a hodnotenie 2/3.
- **T09.** Slovenské prianie je po úprave pod známkou. Dátum a podpis sú čitateľné.

## Zistenia

- Prvé dva buildy hlásili chýbajúce typy MeshCollider, SphereCollider a CapsuleCollider pri vytváraní primitívnych objektov. Izba aj telefón fungovali. Samotné zachovanie typov v C# nestačilo. Po zachovaní väzieb v `link.xml` obsahoval `UnityClassRegistration.cpp` všetky tri triedy.
- Softvérové vykresľovanie hlásilo tri nepodporované skryté shadery URP. Vizuálne boli izba, telefón a chat vykreslené. Chrome hlásil aj neúspešný zápis dát do cache a zisťovanie dĺžky ešte nenačítaného zvuku. Zvuk nebol potvrdený posluchom.

## Čo sa podarilo skontrolovať mimo hry

- Roslyn z Unity skompiloval skripty s definíciami pre WebGL, Editor a Android. Použité boli knižnice Editora, WebGL Support a balíkov zo staršieho Windows prehrávača. Kontrola nepokrýva import projektu, IL2CPP, beh hry ani klávesnicu prehliadača.
- Samostatný test `M08Run` a `ScenarioDefinition` nad aktuálnym `m08.json` prešiel všetkými 18 kontrolami. Pokryl doručovanie v 4., 5., 8. a 45. sekunde, zrušenie správ po blokovaní a nahlásení, skóre, diakritiku v relácii, neprítomnosť skúšobnej vety v snímke stavu a odmietnutie akcií po konci rána.
- Overené rozmery 29 obrázkov, priehľadnosť odtlačku a ikon, 5 mono WAV pri 44,1 kHz bez orezania amplitúdy, jedinečnosť GUID 36 nových súborov `.meta` a Git LFS.

## Ďalšie kontroly pre Adama

- Otočiť pohľadnicu v SK aj EN, skontrolovať čitateľnosť dátumu a podpisu. Porovnať odtlačky na PIN klávesnici bez lampy, s lampou a po stmavnutí displeja.
- Pri zapnutých aj vypnutých Efektoch vyskúšať príchod správy mimo vlákna, odoslanie, telefonát, zloženie a novú pozvánku M09 na notebooku. Vypnutie počas zvonenia má hovor stíšiť. Vibrácia je zvukový efekt.
- Po zapojení grafiky do Matúšovej plochy skontrolovať ikony, tapetu, avatarov a galériu. Nová Pošta môže pri doručení zavolať `PlayNewMail()` namiesto súčasného zvuku pri začatí M09.
- M07 vyžaduje aj Android Build Support, SDK, NDK a OpenJDK. Modul v tomto Editore chýba. Po prepnutí na Android príkaz **STOPA → Build Android APK** cieli na `Builds/Android/STOPA.apk`. APK zatiaľ nevzniklo.
