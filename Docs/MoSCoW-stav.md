# STOPA · stav MoSCoW v2

Stav k 8. 12. 2026. ID, priority a skupiny vychádzajú z tímovej matice z 26. 11. 2026. **DONE** označuje funkciu doloženú v pracovnej verzii alebo hotový projektový výstup. **ČIASTOČNE** označuje zvyšné kritériá. **OTVORENÉ** označuje položku bez implementácie. **BLOKOVANÉ** označuje chýbajúcu licenciu, oprávnenie alebo inú závislosť.

## Rýchle výhry

| ID | Priorita | Požiadavka | Stav | Dôkaz alebo ďalší krok |
|---|---|---|---|---|
| M02 | Must | WebGL build | BLOKOVANÉ | Unity 6000.3.29f1 aj WebGL modul sú nainštalované. Dávkový build zastavila chýbajúca licencia Unity (exit 198). |
| M04 | Must | Súkromie, všetko lokálne | ČIASTOČNE | Scenáre, tréning a nastavenia spracúva hra lokálne. Samostatné úvodné vysvetlenie merania a exportu z auditu zostáva otvorené. |
| M05 | Must | Pred/po, zmena nastavenia a opakované meranie | ČIASTOČNE | Obrazovky Pred a Po a zvýraznenie rozdielu. JavaScript most overený v Chromium pri zmene okna. Overenie v zostavenej hre čaká na M02. |
| M08 | Must | Kamarát pýta 2FA kód | **DONE** | `M08Run.cs` a telefón/notebook. Overenie, odmietnutie, nátlak a potvrdenie odoslania. |
| M09 | Must | Falošná prihlasovacia stránka | ČIASTOČNE | Porovnanie domén, dôkaz, animovaný následok a únik v prehľade. Herná vetva obnovy účtu po úniku zostáva otvorená. |
| M10 | Must | Hlasovka „mám nové číslo“ | **DONE** | Hrateľná hlasovka s reakciami, overením na pôvodnom čísle a následkom. |
| M11 | Must | AI chatbot „kamarát“ | **DONE** | Štyri fiktívne žiadosti o údaje, overenie profilu, uložený rozhovor a dôsledky v prehľade únikov. |
| M12 | Must | AI obrázok / fake news | **DONE** | Ilustrovaný príspevok sa porovná s dnešným školským oznamom. Zdieľanie má odlišné následky pri pravom ozname a fáme. |
| M13 | Must | Lupa na odkaz | ČIASTOČNE | Tréning a porovnanie domén v M09 fungujú a hra varuje pred verdiktom bez overenia. Fiktívny vek domény zostáva otvorený. |
| M15 | Must | Karty „Ako sa chrániť“ a overené zdroje | ČIASTOČNE | Karty kódu, odkazov, hesiel a PIN-u fungujú v hre. Ďalšie koncové karty a karta o vydieraní podľa auditu zostávajú otvorené. |
| M16 | Must | Lokálna kontrola sily hesla | **DONE** | `SafetyLab.cs`, vytvorenie a zopakovanie fiktívnej frázy, lokálne hodnotenie a animovaný výsledok. |
| M17 | Must | Lokalizácia SK + EN | **DONE** | Obe jazykové verzie aktuálneho prototypu, prepínač v nastaveniach. Chat sa v SK aj EN volá Snapchat. |
| M18 | Must | Lokálny export telemetrie | **DONE** | Windows export obsahuje iba ID a body kategórií 2 až 5. Stiahnutie v Chromium overené na JavaScript moste. |
| M19 | Must | Hlasovky, prehrávač a titulky | **DONE** | SK/EN zvuk, prepínateľné titulky a prehrávanie s pauzou. |
| M25 | Must | Evidencia využitia AI | **DONE** | [Evidencia AI](AI-Development-Log.md) obsahuje záznamy o zadaní, použití a overení. Pri ďalšej práci ju priebežne dopĺňať. |
| M26 | Must | Projektové riadenie (Trello + GitHub, R45) | ČIASTOČNE | Kanban v Trelle (Backlog → To Do → In Progress → Testing → Done), screenshot nástenky v `Docs/zapisnice/` (šprint 4, 5), PR šablóna `.github/pull_request_template.md`. Šablóny Issues `uloha.md`, `bug.md` (O6), Milestones Prototyp a Finál a labels Must/Should/Could na GitHube zatiaľ nie sú. |

## Veľké projekty

| ID | Priorita | Požiadavka | Stav | Dôkaz alebo ďalší krok |
|---|---|---|---|---|
| M01 | Must | Simulovaný telefón | ČIASTOČNE | Telefón má plochu, chat, SMS, prípady, tréning a report. Samostatný feed, prehliadač a AI chat ako aplikácie podľa v3 zostávajú po prototype. |
| M03 | Must | „Čo o tebe vie každá stránka“, WebGL sken | ČIASTOČNE | Sken číta veľkosť okna, UTC posun a dotyk. Funkcie prehliadača overené. Overenie v zostavenej hre čaká na M02. |
| M06 | Must | Vetviaci engine scenárov z JSON | **DONE** | `ScenarioDefinition.cs` validuje graf. `m08.json` riadi uzly, voľby a štyri konce existujúceho scenára na oboch zariadeniach. |
| M14 | Must | Záverečný report „Tvoja STOPA“ a osobný kyberindex | ČIASTOČNE | Report ukazuje úlohy, skóre a pôvod prezradených údajov. Finálne zosúladenie ukazovateľov a veta o NCSI podľa v3 zostávajú otvorené. |
| M20 | Must | Grafika klonov platforiem | ČIASTOČNE | Vlastné rozhrania chatu, hlasovky, náhľadu webu a Fotochatu. Feed, stories a video podľa v3 zostávajú po prototype. |
| M21 | Must | Dokumentácia a odovzdávky | ČIASTOČNE | PDF GDD/ADD/TDD, testovací protokol, krátky opis, trailer a dotazník na tlač. Zostávajú platformové buildy, overenie na čistom účte a školské odovzdanie. |
| M22 | Must | Cieľové testovanie a dotazník | ČIASTOČNE | Trasa pilotu a anonymný dotazník pripravené. Výsledky cieľovej skupiny vzniknú po hraní v triede. |
| M07 | Should | Android APK | OTVORENÉ | APK a test na telefóne neboli doložené. |
| M23 | Should | Android sken bez povolení | ČIASTOČNE | Systém, veľkosť herného okna a hustota displeja. Android vetva skompilovaná, zostáva APK a kontrola na zariadení. |
| S01 | Should | Žiadosti o povolenia ako herná situácia | **DONE** | Hráč porovná fotoaparát alebo kontakty s otvorenou funkciou. Rozhodnutie a dôkaz overené vo Windows náhľade. |
| S02 | Should | Fotka prezradí viac | ČIASTOČNE | Hráč rozhoduje podľa GPS. Tri samostatné stopy podľa v3 zostávajú po prototype. |
| S09 | Should | Učiteľský súhrn triedy, offline HTML | **DONE** | [Triedny súhrn](overenie/triedny-suhrn.html) spracuje viac exportov a zobrazí priemery aj počty. Overené s odpojenou sieťou. |

## Doplnky

| ID | Priorita | Požiadavka | Stav |
|---|---|---|---|
| M24 | Should | Simulovaná odpoveď servera | **DONE** · lokálna animovaná žiadosť SK/EN a dve rôzne odpovede. Overené cez telefón a notebook. |
| S07 | Should | Rozšírená kontrola hesla | **DONE** · po zopakovaní frázy hra rozpozná bežné výrazy, opakovanie a sekvencie v oboch smeroch a ukáže konkrétnu radu. |
| S11 | Should | Hudba a zvukové efekty | **DONE** · ambientná slučka a samostatné prepínače hudby a efektov. Overené vo Windows náhľade. |
| S12 | Should | Prístupnosť | ČIASTOČNE · navigácia Tab a Shift+Tab, viditeľný fokus a režim Menej pohybu overené vo Windows náhľade. Zostáva kontrola v prehliadači a na Androide. |
| S13 | Should | Uloženie postupu | **DONE** · vetvy, fajky, skóre a tréning odkazov prežili reštart Windows hry. Nová hra vymaže postup. |
| S14 | Should | AI ukážka klonovaného hlasu | OTVORENÉ |
| C02 | Could | Android, root | OTVORENÉ |
| C03 | Could | Zastaraný prehliadač | OTVORENÉ |
| C05 | Could | Scenár ClickFix | OTVORENÉ |
| C06 | Could | Scenár falošná celebrita / investícia | OTVORENÉ |
| C08 | Could | Odznaky a achievementy | **DONE** · šesť odznakov s podmienkami a počtom získaných v Tréning → Odznaky. Odznaky vychádzajú z uloženého postupu. |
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
