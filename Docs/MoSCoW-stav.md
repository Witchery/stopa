# STOPA · stav MoSCoW v3

Stav k 15. 12. 2026 (vetva `feature/v070-zivy-telefon`, build [`v0.7.0-telefon-rc1`](https://github.com/Witchery/stopa/releases/tag/v0.7.0-telefon-rc1) a oprava `d14a36a`). ID, priority a skupiny podľa kvadrantov vychádzajú z MoSCoW v3 a matice priorít z 27. 11. 2026 ([MoSCoW.md](MoSCoW.md)), zmenené kritériá podľa sekcie *Zmeny po odovzdaní*. Protokol: [2026-12-14-windows-rc1.md](testovanie/protokoly/2026-12-14-windows-rc1.md). **DONE** označuje kritérium doložené commitom, protokolom alebo testovacím prípadom (TC). **ČIASTOČNE** označuje zvyšné kritériá. **OTVORENÉ** označuje položku bez implementácie. **BLOKOVANÉ** označuje chýbajúcu licenciu, oprávnenie alebo inú závislosť.

## Rýchle výhry

| ID | Priorita | Požiadavka | Stav | Dôkaz alebo ďalší krok |
|---|---|---|---|---|
| M02 | Must | WebGL build | BLOKOVANÉ | Unity 6000.3.29f1 aj WebGL modul sú nainštalované. Dávkový build zastavila chýbajúca licencia Unity (exit 198, O2). Na šprint 6 build z Editora (Matúš / Alex). |
| M04 | Must | Súkromie, všetko lokálne | ČIASTOČNE | Scenáre, tréning a nastavenia spracúva hra lokálne, čo sa neukladá a neexportuje opisuje TDD §10.6. Úvodná obrazovka o tom, čo hra číta a že nič neodosiela, zostáva otvorená (zadanie v `Docs/v070/notebook/`, AI-034). |
| M05 | Must | Pred/po, zmena nastavenia a opakované meranie | ČIASTOČNE | Obrazovky Pred a Po a zvýraznenie rozdielu, JavaScript most overený v Chromium. Overenie v zostavenej hre čaká na M02 (TC-M05-01 mimo rozsahu Windows testu). Kyberindex kategórie 1 až vo v0.8.0 (R42). |
| M08 | Must | Kamarát pýta 2FA kód | **DONE** | Vlastná odpoveď textom, rozpoznanie kódu aj po častiach, hovor cez Kontakty, nátlak a oneskorené dôsledky (`m08.json`, `M08Run.cs`, commity T07 `5a18dfc`, T08 `3397465`). Protokol rc1: TC-V07-03, TC-V07-09, TC-V07-10, TC-V07-12 PASS; TC-V07-11 opravený v `d14a36a`. |
| M09 | Must | Falošná prihlasovacia stránka | ČIASTOČNE | `m09.json` (`stopa-actions-v1`): kontrola domény, prihlásenie, nahlásenie, podvrh aj pravá stránka; TC-M09-01 ČIASTOČNE (3/3, 0/3, 2/3). Herná vetva obnovy účtu po úniku (zmena hesla, 2FA) zostáva otvorená. |
| M10 | Must | Hlasovka „mám nové číslo“ | **DONE** | TC-M10-01: hlasovka, titulky, pauza a overenie na pôvodnom čísle (3/3). Minimalizácia okna sa v rc1 neoverila. |
| M11 | Must | AI chatbot „kamarát“ | **DONE** | TC-M11-01: postupné žiadosti o údaje, overenie profilu, nahlásenie a zablokovanie, odmietnutie všetkých údajov. Bodovanie podľa R39. Presné čiastkové body treba zopakovať po R38. |
| M12 | Must | AI obrázok / fake news | ČIASTOČNE | `m12.json`: zdieľať, overiť v škole, označiť ako AI, ignorovať; varianty pravý oznam a fáma. TC-M12-01 ČIASTOČNE: pravý oznam overený (3/3, 2/3), variant s fámou sa v rc1 nezobrazil. |
| M13 | Must | Lupa na odkaz | ČIASTOČNE | TC-M13-01 PASS (4/4 domény). Fiktívny vek domény (WHOIS) v kóde nie je. Varovanie pred rozhodnutím bez overenia rieši O5. |
| M15 | Must | Karty „Ako sa chrániť“ a overené zdroje | ČIASTOČNE | TC-M15-01 PASS, linka 116 111 v texte. Karta o vydieraní a odkazy HIBP, ESET a stopline.sk v kóde nie sú. |
| M16 | Must | Lokálna kontrola sily hesla | ČIASTOČNE | `SafetyLab.cs`, TC-M16-01 PASS (skrytý vstup, slabá/silná fráza). Odkaz na HIBP v kóde ani v textoch nie je. TC-M16-02 až 04 v rc1 neotestované. |
| M17 | Must | Lokalizácia SK + EN | **DONE** | Texty v `sk.json` a `en.json`, prepínač jazyka v nastaveniach. TC-02 ČIASTOČNE: telefón, Správy a HUD v EN overené, ostatné obrazovky neprejdené. |
| M18 | Must | Lokálny export telemetrie | **DONE** | Export obsahuje iba ID a body kategórií 2 až 5 (`stopa-class-v1`). TC-M18-01: anonymný JSON sa uloží do LocalLow. Krok Triedny súhrn bol z prípadu odstránený (R38). |
| M19 | Must | Hlasovky, prehrávač a titulky | **DONE** | TC-M10-01: SK/EN hlasovka, titulky po častiach, pauza a pokračovanie. |
| M25 | Must | Evidencia využitia AI | **DONE** | [AI-Development-Log.md](AI-Development-Log.md) po AI-034. Pri ďalšej práci priebežne dopĺňať. |
| M26 | Must | Projektové riadenie (Trello + GitHub, R45) | ČIASTOČNE | Kanban v Trelle, screenshot nástenky v `Docs/zapisnice/` (šprint 4, 5), šablóny `.github/ISSUE_TEMPLATE/uloha.md` a `bug.md` (R46), PR šablóna. Milestones Prototyp a Finál a labels Must/Should/Could na GitHube zatiaľ nie sú. |

## Veľké projekty

| ID | Priorita | Požiadavka | Stav | Dôkaz alebo ďalší krok |
|---|---|---|---|---|
| M01 | Must | Simulovaný telefón | ČIASTOČNE | Telefón ako Android (commity T01 až T11, `c8b9988` až `e3c0213`): skutočný čas, zamknutá obrazovka, PIN pozorovaním, plocha s odznakmi, banner, notifikačná lišta, „píše…“, gestá. TC-V07-03 a TC-V07-15 PASS. Notifikačná lišta (TC-V07-06) a „píše…“ (TC-V07-14) čakajú na ručné overenie. Feed, prehliadač a AI chat ako appky podľa v3 zostávajú. |
| M03 | Must | „Čo o tebe vie každá stránka“, WebGL sken | ČIASTOČNE | Sken číta veľkosť okna, UTC posun a dotyk. Overenie v zostavenej hre čaká na M02. |
| M06 | Must | Vetviaci engine scenárov z JSON | ČIASTOČNE | `ActionScenarioDefinition` v `ScenarioDefinition.cs` a schéma `stopa-actions-v1` (`27e8112`, `5a18dfc`): akcie, oneskorené udalosti, bodovanie a debrief v JSON pre M08, M09, M10, M12, S01, S02. Živý telefón je napojený iba na M08, nový scenár s vlastnou odpoveďou vyžaduje C# (TDD §10.5, R37, úloha V08-01 pre v0.8.0). |
| M14 | Must | Záverečný report „Tvoja STOPA“ a osobný kyberindex | ČIASTOČNE | Report s dôkazmi, kyberindex zarovnaný s hrou: 10 ukazovateľov v kategóriách 2 až 5 (R41, `kyberindex.md`). Veta o porovnaní s NCSI v textoch chýba. Kategória 1 až vo v0.8.0 (R42). |
| M20 | Must | Grafika klonov platforiem | ČIASTOČNE | Vlastné rozhrania chatu (androidový vzhľad v0.7.0), hlasovky, náhľadu webu a Fotochatu. Feed, stories a AI chat podľa v3 zostávajú. |
| M21 | Must | Dokumentácia a odovzdávky | ČIASTOČNE | PDF GDD/ADD/TDD, protokol rc1, TDD §10 architektúra v0.7.0 ako [Návrh] (R36, kontrola Matúš), rozcestník `Docs/v070/odovzdanie-timu.md`. Zostávajú platformové buildy, aktualizované PDF a školské odovzdanie. |
| M22 | Must | Cieľové testovanie a dotazník | ČIASTOČNE | Testovacie prípady v0.7.0 (TC-V07, TC-PIN), protokol rc1, šablóna `bug.md`, dotazník pripravený. Test s deťmi podľa TC-PIN-04 a výsledky cieľovej skupiny zostávajú. |
| M07 | Should | Android APK | OTVORENÉ | APK a test na telefóne neboli doložené. |
| M23 | Should | Android sken bez povolení | ČIASTOČNE | Systém, veľkosť herného okna a hustota displeja. Android vetva skompilovaná, zostáva APK a kontrola na zariadení. Kyberindex kategórie 1 až vo v0.8.0 (R42). |
| S01 | Should | Žiadosti o povolenia ako herná situácia | **DONE** | `s01.json`, TC-T08-01: odmietnutie povolenia Kontakty (2/2) a appka pokračuje. Zobrazenie na notebooku sa v rc1 neoverilo. |
| S02 | Should | Fotka prezradí viac | ČIASTOČNE | `s02.json`, TC-T07-01: GPS a čas na fotke, odoslanie bez polohy (3/3). Tri samostatné stopy podľa v3 zostávajú. |
| S09 | Should | Učiteľský súhrn triedy, offline HTML | **DONE** | [Triedny súhrn](overenie/triedny-suhrn.html) spracuje viac exportov a zobrazí priemery aj počty. Overené s odpojenou sieťou. Nie je súčasťou hry (R38). |

## Doplnky

| ID | Priorita | Požiadavka | Stav |
|---|---|---|---|
| M24 | Should | Simulovaná odpoveď servera | **DONE** · lokálna animovaná žiadosť SK/EN a dve rôzne odpovede. Overené cez telefón a notebook (v0.6.0). |
| S07 | Should | Rozšírená kontrola hesla | **DONE** · po zopakovaní frázy hra rozpozná bežné výrazy, opakovanie a sekvencie a ukáže konkrétnu radu (v0.6.0). TC-M16-02 až 04 v rc1 neotestované. |
| S11 | Should | Hudba a zvukové efekty | **DONE** · ambientná slučka a samostatné prepínače hudby a efektov. Overené vo Windows náhľade. |
| S12 | Should | Prístupnosť | ČIASTOČNE · navigácia Tab a Shift+Tab, viditeľný fokus a režim Menej pohybu overené vo Windows náhľade. Zostáva kontrola v prehliadači a na Androide. |
| S13 | Should | Uloženie postupu | **DONE** · TC-MENU-02: po ukončení a opätovnom spustení Pokračovať vráti hru do izby. Nová hra vymaže postup. |
| S14 | Should | AI ukážka klonovaného hlasu | OTVORENÉ |
| C02 | Could | Android, root | OTVORENÉ |
| C03 | Could | Zastaraný prehliadač | OTVORENÉ |
| C05 | Could | Scenár ClickFix | OTVORENÉ |
| C06 | Could | Scenár falošná celebrita / investícia | OTVORENÉ |
| C08 | Could | Odznaky a achievementy | **DONE** · šesť odznakov s podmienkami v notebooku (`StopaPhone.Badges.cs`). Súlad s princípmi hrania rieši O5. |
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
