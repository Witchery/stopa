# STOPA v0.7.0 – WebGL a mobilný chat

16. 12. 2026 · Alex · `feature/platformy` · revízia `a17d152` · Unity 6000.3.29f1 na Windows

**Blokované pred zostavením.** WebGL Build Support je nainštalovaný. Editor volaný s `-buildTarget WebGL -executeMethod Stopa.Editor.StopaWebBuild.Build` skončil pri overení licencie s kódom 198 a hlásením `No valid Unity Editor license found. Please activate your license.` WebGL prehrávač nevznikol. Žiadny prehliadač ani mobil zatiaľ nebol otestovaný s hrou.

## Ručné overenie po zostavení

V licencovanom Editore prepnúť aktívnu platformu na Web a použiť **STOPA → Build WebGL**. Výstup `Builds/WebGL/` sprístupniť cez HTTP. Zaznamenať revíziu, zariadenie, systém, prehliadač, čas do spustenia a výsledok každého priechodu. Použiť Chrome, Edge a Firefox na PC aj mobilný prehliadač na fyzickom zariadení.

| Test | Stav | Kroky a očakávaný výsledok |
|---|---|---|
| T08 – vlastná odpoveď | Blokované | V chate napísať krátku skúšobnú vetu s diakritikou. Počas písania počkať na „píše…“ aj príchod správy. Pole má ostať aktívne a text zachovaný. Na mobile zavrieť klávesnicu bez odoslania, znova otvoriť pole a odoslať šípkou. Na PC vyskúšať aj Enter. Správa sa zobrazí práve raz. Prepnúť vlákno a skontrolovať oddelené koncepty. |
| TC-V07-05 | Blokované | V Kontaktoch počkať na Dominika a SMS. Bannery sa striedajú po 4 s bez prekrytia. Ťuknutie otvorí chat, Kopírovať kód prenesie kód do hernej schránky. Skúsiť aj otvorené vlákno odosielateľa, zámku a notebook, kde sa banner nemá zobraziť. |
| TC-V07-06 | Blokované | Potiahnuť zo stavového riadku nadol myšou aj prstom. Otvoriť notifikáciu, znova stiahnuť lištu, posúvať dlhý zoznam, vymazať všetko a zavrieť potiahnutím nahor. Odznaky majú zmiznúť. Na zámke sa lišta nesmie otvoriť. |
| TC-V07-14 | Blokované | V novej hre do 3 s odomknúť telefón a otvoriť zoznam konverzácií. Pred správou sa ukáže „píše…“. V chate Dominika aj mamy skontrolovať hlavičku a animované bodky najviac 3 s pred doručením. |
| TC-V07-11 a R39 | Blokované | Pred koncom rána zvlášť skúsiť Zablokovať a Nahlásiť. Dominik prestane písať, jeho čakajúce správy sa zrušia a hodnotenie je 2 z 3. V ďalšej hre ukončiť ráno bez blokovania a vrátiť sa do chatu. Menu s voľbou Zablokovať aj hovor majú byť skryté. |

## Čo sa podarilo skontrolovať mimo hry

- Roslyn z Unity skompiloval skripty s definíciami pre WebGL, Editor a Android. Použité boli knižnice Editora, WebGL Support a balíkov zo staršieho Windows prehrávača. Kontrola nepokrýva import projektu, IL2CPP, beh hry ani klávesnicu prehliadača.
- Samostatný test `M08Run` a `ScenarioDefinition` nad aktuálnym `m08.json` prešiel všetkými 18 kontrolami. Pokryl doručovanie v 4., 5., 8. a 45. sekunde, zrušenie správ po blokovaní a nahlásení, skóre, diakritiku v relácii, neprítomnosť skúšobnej vety v snímke stavu a odmietnutie akcií po konci rána.
- Overené rozmery 29 obrázkov, priehľadnosť odtlačku a ikon, 5 mono WAV pri 44,1 kHz bez orezania amplitúdy, jedinečnosť GUID 35 nových súborov `.meta` a Git LFS.

## Ďalšie kontroly pre Adama

- Otočiť pohľadnicu v SK aj EN, skontrolovať čitateľnosť dátumu a podpisu. Porovnať odtlačky na PIN klávesnici bez lampy, s lampou a po stmavnutí displeja.
- Pri zapnutých aj vypnutých Efektoch vyskúšať príchod správy mimo vlákna, odoslanie, telefonát, zloženie a novú pozvánku M09 na notebooku. Vypnutie počas zvonenia má hovor stíšiť. Vibrácia je zvukový efekt.
- Po zapojení grafiky do Matúšovej plochy skontrolovať ikony, tapetu, avatarov a galériu. Nová Pošta môže pri doručení zavolať `PlayNewMail()` namiesto súčasného zvuku pri začatí M09.
- M07 vyžaduje aj Android Build Support, SDK, NDK a OpenJDK. Modul v tomto Editore chýba. Po prepnutí na Android príkaz **STOPA → Build Android APK** cieli na `Builds/Android/STOPA.apk`. APK zatiaľ nevzniklo.
