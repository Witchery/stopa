# STOPA · stav MoSCoW v2

Stav k 30. 11. 2026. ID, priority a skupiny vychádzajú z tímovej matice z 26. 11. 2026. **DONE** označuje funkciu doloženú v aktuálnom prototype alebo hotový projektový výstup. **ČIASTOČNE** označuje zvyšné kritériá. **OTVORENÉ** označuje položku bez implementácie. **NEOVERENÉ** označuje stav, ktorý z dostupných podkladov nevieme potvrdiť.

## Rýchle výhry

| ID | Priorita | Požiadavka | Stav | Dôkaz alebo ďalší krok |
|---|---|---|---|---|
| M02 | Must | WebGL build | OTVORENÉ | V Releases je Windows balík. Vytvoriť a spustiť WebGL build v prehliadači. |
| M04 | Must | Súkromie, všetko lokálne | **DONE** | Aktuálne scenáre, tréning a nastavenia spracúva hra lokálne. Nastavenia sú v `PlayerPrefs`. Tréning a karty fungujú priamo v hre. |
| M05 | Must | Pred/po, zmena nastavenia a opakované meranie | OTVORENÉ | Chýba východiskové a opakované meranie. |
| M08 | Must | Kamarát pýta 2FA kód | **DONE** | `M08Run.cs` a telefón/notebook. Overenie, odmietnutie, nátlak a potvrdenie odoslania. |
| M09 | Must | Falošná prihlasovacia stránka | OTVORENÉ | Lupa na odkaz je samostatný tréning M13. |
| M10 | Must | Hlasovka „mám nové číslo“ | OTVORENÉ | Pripraviť scenár a audio. Závisí od M19. |
| M11 | Must | AI chatbot „kamarát“ | OTVORENÉ | Chýba hrateľný scenár. |
| M12 | Must | AI obrázok / fake news | OTVORENÉ | Chýba hrateľný scenár. |
| M13 | Must | Lupa na odkaz | **DONE** | Praktický tréning ukazuje hostiteľa fiktívnej URL, spätnú väzbu a skóre. |
| M15 | Must | Karty „Ako sa chrániť“ a overené zdroje | **DONE** | Karty kódu, odkazov a hesiel fungujú offline na telefóne aj notebooku. Odkazy na zdroje boli z hry odstránené na žiadosť tímu. |
| M16 | Must | Lokálna kontrola sily hesla | **DONE** | `SafetyLab.cs`, vytvorenie a zopakovanie fiktívnej frázy, lokálne hodnotenie a animovaný výsledok. |
| M17 | Must | Lokalizácia SK + EN | **DONE** | Obe jazykové verzie aktuálneho prototypu, prepínač v nastaveniach. Chat je Bodkruh v SK a DotLoop v EN. |
| M18 | Must | Lokálny export telemetrie | OTVORENÉ | Implementovať anonymný export ukazovateľov z kategórií 2–5. |
| M19 | Must | Hlasovky, prehrávač a titulky | OTVORENÉ | K dispozícii sú zvuky UI. Treba audio scenára, ovládanie a lokalizované titulky. |
| M25 | Must | Evidencia využitia AI | **DONE** | [Evidencia AI](AI-Development-Log.md) obsahuje záznamy o zadaní, použití a overení. Pri ďalšej práci ju priebežne dopĺňať. |
| M26 | Must | Projektové riadenie v GitHub Projects | NEOVERENÉ | Na čítanie GitHub Projects chýba oprávnenie `read:project`. |

## Veľké projekty

| ID | Priorita | Požiadavka | Stav | Dôkaz alebo ďalší krok |
|---|---|---|---|---|
| M01 | Must | Simulovaný telefón | **DONE** | Domovská plocha, oznam, chat, SMS, tréning a nastavenia. |
| M03 | Must | „Čo o tebe vie každá stránka“, WebGL sken | OTVORENÉ | Najprv sprevádzkovať M02. |
| M06 | Must | Vetviaci engine scenárov z JSON | ČIASTOČNE | M08 sa vetví cez `M08Run.cs`. JSON obsahuje preklady. Uzly a voľby treba načítať ako dáta. |
| M14 | Must | Záverečný report „Tvoja STOPA“ a osobný kyberindex | ČIASTOČNE | M08 má čiastkový výsledok ukazovateľa 2.1. Chýba päť kategórií, súhrn 0–100 a odporúčania. |
| M20 | Must | Grafika klonov platforiem | ČIASTOČNE | Chat, SMS a notebook majú vlastnú grafiku. Vizuály pre ostatné scenáre pribudnú s ich implementáciou. |
| M21 | Must | Dokumentácia a odovzdávky | ČIASTOČNE | GDD, ADD, TDD, testy a checklist existujú. Zostáva dokončiť odovzdávky, buildy a povinné výstupy z checklistu. |
| M22 | Must | Cieľové testovanie a dotazník | ČIASTOČNE | Testovacie prípady a Adamove poznámky k prototypu existujú. Výsledky dotazníka cieľovej skupiny chýbajú. |
| M07 | Should | Android APK | OTVORENÉ | APK a test na telefóne neboli doložené. |
| M23 | Should | Android sken bez povolení | OTVORENÉ | Chýba Android implementácia. |
| S01 | Should | Žiadosti o povolenia ako herná situácia | OTVORENÉ | Chýba hrateľný scenár. |
| S02 | Should | Fotka prezradí viac | OTVORENÉ | Chýba hrateľný scenár. |
| S09 | Should | Učiteľský súhrn triedy, offline HTML | OTVORENÉ | Závisí od exportu M18. |

## Doplnky

| ID | Priorita | Požiadavka | Stav |
|---|---|---|---|
| M24 | Should | Simulovaná odpoveď servera | OTVORENÉ |
| S07 | Should | Rozšírená kontrola hesla | ČIASTOČNE · dĺžka, sekvencie, opakovania a bežné vzory v `SafetyLab.cs` |
| S11 | Should | Hudba a zvukové efekty | ČIASTOČNE · zvuky kliknutia a notifikácie, bez hudby |
| S12 | Should | Prístupnosť | ČIASTOČNE · ovládanie klávesnicou a fokus, chýba úplná kontrola na cieľových platformách |
| S13 | Should | Uloženie postupu | ČIASTOČNE · spoločný postup zariadení v rámci relácie, po reštarte pretrvá jazyk a zvuk |
| S14 | Should | AI ukážka klonovaného hlasu | OTVORENÉ |
| C02 | Could | Android, root | OTVORENÉ |
| C03 | Could | Zastaraný prehliadač | OTVORENÉ |
| C05 | Could | Scenár ClickFix | OTVORENÉ |
| C06 | Could | Scenár falošná celebrita / investícia | OTVORENÉ |
| C08 | Could | Odznaky a achievementy | ČIASTOČNE · emblémy výsledkov M08, bez zbierky achievementov |
| C09 | Could | Report ako obrázok / PDF | OTVORENÉ |
| C10 | Could | QR kód pre export telemetrie | OTVORENÉ |
| C11 | Could | Ďalšie klony Discord, Roblox, Minecraft | OTVORENÉ |
| C12 | Could | Ďalšie údaje zo zariadenia vo WebGL | OTVORENÉ |
| S03 | Could | QR nálepka | OTVORENÉ |
| S04 | Could | Falošná AI appka | OTVORENÉ |
| S05 | Could | Prepojenie zariadenia | OTVORENÉ |
| S10 | Could | Robux/Minecoins zadarmo | OTVORENÉ |

## Neoplatí sa podľa matice

| ID | Priorita | Požiadavka | Stav |
|---|---|---|---|
| C01 | Could | Android, čas v appkách | OTVORENÉ |
| C04 | Could | Scenár mikrotransakcie | OTVORENÉ |
| C07 | Could | Minihra dvojková sústava | OTVORENÉ |
| S06 | Could | Detektívny nástroj pôvod obrázka | OTVORENÉ |
| S08 | Could | Dve úrovne náročnosti | OTVORENÉ |
