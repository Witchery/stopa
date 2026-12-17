# Kontroly scenárov

Po otvorení projektu v Unity a obnovení balíkov spusti z koreňa repozitára s .NET SDK 10 príkaz `dotnet run --project Unity/Tools/ScenarioTests`. Testy používajú Newtonsoft.Json z Unity a čítajú rovnaké súbory JSON a zdrojové súbory C# ako hra.

- M08 – časovanie, blokovanie, nahlásenie, zámok hodnotenia, vynechanie textu hráča pri uložení a doručenie následkov po odoslaní kódu pri štyroch časoch ukončenia rána.
- M09 a S01 – obe verzie, s kontrolou aj bez nej, všetky koncové akcie.
- M13 – všetkých 81 kombinácií rozhodnutí, obnova a pokus o zmenu výsledku ďalším kliknutím.

Pri zlyhaní sa program zastaví pri prvej chybe. Úspešný beh vypíše 135 riadkov PASS. Rozloženie okien, klávesnicu, reálne načítanie modelov a ovládanie treba skúšať v zostavenej hre.
