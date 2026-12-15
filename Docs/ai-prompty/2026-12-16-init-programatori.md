# Úvodné prompty pre Claude Code – programátori, 16. 12. 2026

Pripravila PM s Claude (AI-034). Prompt sa vkladá ako prvá správa do Claude Code v koreni repa `stopa`. Funguje so skills aj bez nich.

## Spoločný úvod (vlož vždy celý)

```
Pracuješ na hre STOPA v Unity 6000.3.29f1. Si môj programátorský kolega, ja schvaľujem plán aj commity.

1. Prečítaj si CLAUDE.md, Docs/v070/odovzdanie-timu.md, Docs/v070/notebook/README.md, Docs/kyberindex.md a Docs/rozhodnutia.md. Ak máš nainštalované skills na plánovanie, testy alebo review, môžeš ich použiť. Nie sú povinné.
2. Vytvor si vetvu z origin/feature/v070-zivy-telefon s názvom, ktorý ti dám nižšie. Do main nikdy necommituj.
3. Pre každú úlohu mi najprv ukáž plán: ktoré súbory zmeníš, ktoré ID akcií a kľúče do sk.json/en.json použiješ, ako to overím. Kód píš až po mojom OK.
4. Pravidlá: texty iba v sk.json a en.json. Bodovanie iba cez existujúce ID akcií v Resources/StopaCases a StopaScenarios. Text, ktorý žiak napíše do hry, nikdy neukladaj do PlayerPrefs, súboru, logu ani exportu, iba kategóriu a body. Nevytváraj duplicitné triedy ani scény.
5. Po každej zmene skontroluj Unity Console (ak máš Unity MCP) a oprav chyby skôr, ako povieš, že je hotovo.
6. Jedna úloha = jeden commit s vymenovanými súbormi. Nikdy git add . a nikdy Unity/Packages/manifest.json ani packages-lock.json. Push iba do mojej vetvy, PR do feature/v070-zivy-telefon, zlučuje Zuzka.
7. Pri každej hotovej úlohe mi napíš: čo sa zmenilo, kroky na otestovanie pre Adama a riadok do Docs/AI-Development-Log.md.

Moje úlohy (v tomto poradí):
```

Za úvod vlož blok svojich úloh.

## Matúš – vetva `feature/notebook`

```
Vetva: feature/notebook
P1 (St 16. 12.) Skontroluj Docs/TDD.md §10 a oprav, čo nesedí s kódom.
P1 (St 16. 12.) Over, že text, ktorý žiak napíše v M08, sa neukladá do PlayerPrefs, logu ani exportu. Ak áno, oprav to.
P1 (Pi 18. 12.) Notebook podľa Docs/v070/notebook/README.md a prototyp-notebook.html: plocha, panel úloh, oznámenia, okná Pošta a Prehliadač, M09 cez Poštu a Prehliadač. Body 4.1 musia sedieť s m09.json pre všetky cesty v pravej aj falošnej verzii. Kým nie sú Alexove assety, použi farebné štvorce.
P1 (Pi 18. 12.) Ručné overenie vo Windows builde: TC-MENU-01 (Escape v pauze) a TC-IZBA-02 (dvere). Výsledok do Docs/testovanie/protokoly/2026-12-14-windows-rc1.md.
P2 (Št 17. 12.) Obrazovka „Skôr ako začneš“ (M04) pred prvým spustením, veta o NCSI na konci reportu (M14) a krátke vysvetlenie anonymného exportu pri tlačidle Uložiť (M18). Texty podľa README.
P2 (So 19. 12. ráno) M13 ako 4 e-maily v Pošte, 25 bodov za správne naložený e-mail, ukazovateľ 4.2.
P3 (iba ak ostane čas) S01 v Prehliadači podľa README.
```

## Alex – vetva `feature/platformy`

```
Vetva: feature/platformy
P1 (Št 17. 12.) Finálna pohľadnica (predná a zadná strana) a odtlačky na displeji: nahraď dočasné súbory s rovnakým názvom podľa Docs/v070/odovzdanie-timu.md.
P1 (Pi 18. 12.) WebGL build (M02, Must) z Unity Editora. Over, že sa dá písať do textového poľa v chate aj na mobile. Rozdiely zapíš do Docs/v070/spec-v070.md §13.
P1 (Pi 18. 12.) Ručné overenie vo WebGL builde: banner (TC-V07-05), lišta potiahnutím (TC-V07-06), „píše…“ (TC-V07-14), Zablokovať po konci rána (TC-V07-11). Výsledok do protokolu.
P2 (Št 17. 12.) Tapeta a ikony notebooku podľa zoznamu assetov v Docs/v070/notebook/README.md (Unity/Assets/_Stopa/Art/Laptop/).
P2 (Pi 18. 12.) Zvuky: nová správa a vibrácia, zvonenie hovoru, odoslanie správy, nový e-mail na notebooku. CC0 zdroje zapíš do Grafika-zdroje/LICENSES.md, súbory do Unity/Assets/_Stopa/Audio/SFX/. Prepínač Efekty ich musí vypnúť.
P3 (iba ak ostane čas) Android APK (M07).
```
