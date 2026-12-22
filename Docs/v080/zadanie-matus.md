# Zadanie: Matúš

Najprv [spoločné zadanie](spec-v080.md). Ty robíš **živý telefón, deň, útočníka a model**. Odhady sú čas s AI.

| ID | Úloha | Termín PR | Hodiny | Závisí od |
| --- | --- | --- | --- | --- |
| MT1 | Kostra dňa a prázdne obrazovky pre Alexa | **ut 29. 12.** | 2 | tag v0.7.0 |
| MT2 | Živý telefón pre viac scenárov naraz (V08-01) | so 2. 1. | 4 | MT1 |
| MT3 | M11 Niko v Snapchate s vlastnou odpoveďou | ut 5. 1. | 3 | MT2 |
| MT4 | M10 hlasovka v Správach | št 7. 1. | 2 | MT2 |
| MT5 | Model na odpovede | pi 8. 1. | 2 | MT3, vety od Adama |
| MT6 | Útočníkov strom a prepojené správy | so 9. 1. | 3 | MT3, MT4 |
| MT7 | Zápisník útočníka | ne 10. 1. do 18:00 | 3 | MT6 |
| MT8 | Opravy z rc1 | po 11. 1. | 1 | test Adama |
| MT9 | „Nauč filter“, plná verzia | st 20. 1. | 5 | hodina v triede |
| MT10 | Finálne buildy s Alexom, kontrola TDD | pi 22. 1. | 2 | všetko |

Do 10. 1. je to asi 19 h, teda viac ako dohodnuté 4 h týždenne. Ak to nevyjde, povedz to do 28. 12.

## Začni dnes

1. Zahraj si prototyp ako opatrný aj ako dôverčivý žiak. Potom prečítaj spec, najmä časti 3, 4, 8 a 9.
2. Napíš Zuzke, koľko hodín máš do 3. 1. a do 10. 1.
3. Počkaj na tag v0.7.0 a vetvu `feature/v080-zivy-den` (najneskôr 27. 12.), potom:

```powershell
git fetch origin
git switch feature/v080-zivy-den
git pull
git switch -c feature/v080-mt1-kostra
```

4. Otvor AI nástroj v koreni repozitára, vlož úvodný prompt zo spec (`<MENO>` = matus, `<ID>` = MT1) a potom prompt MT1.

## MT1 – Kostra dňa

**Prečo prvá:** Alex na nej stavia. Musí byť malá a rýchla.

**Hotové, keď:** hra sa hrá presne ako v0.7.0, kompiluje sa a Alex má kam kresliť.

```text
Úloha MT1: kostra pre v0.8.0, bez zmeny správania hry.

1. Nový súbor StopaPhone.Day.cs: enum DayPart { Morning, Afternoon, Evening, Night }, aktuálna časť dňa, prechod na ďalšiu časť, zoznam situácií každej časti podľa spec časť 3. Zatiaľ iba Morning -> Afternoon cez existujúce FinishM08AndShowDebrief. Ukladanie a obnova v StopaPhone.Progress.cs (staré uložené hry bez tohto údaja sa musia načítať).
2. Do enum Page pridaj Gallery a Stories. Vytvor súbory StopaPhone.Gallery.cs a StopaPhone.Stories.cs s prázdnymi metódami DrawPhoneGallery() a DrawStories(), zavolaj ich zo ShowPhonePage. Tieto dva súbory ďalej vlastní Alex.
3. Na Android ploche: ikona Galéria otvorí Page.Gallery. V spodnej lište Snapchatu položka Príbehy otvorí Page.Stories. Obe zatiaľ iba za konštantou DayFeatures = false, aby hra ostala bez zmeny.
4. Metóda pre Alexa: internal bool RecordCaseAction(string caseId, string actionId). Použi existujúcu cestu z StopaPhone.Cases.cs (RecordAction + leaks + dôkaz + skóre + SaveProgress), neduplikuj ju.
5. Pri zápise do leaks ulož aj poradie a čas v hre: jedna metóda LearnFact(string id, string caseId), nahraď ňou všetky priame volania leaks.Add. V Progress ukladaj iba ID a poradie.

V pláne ukáž každé miesto, kde dnes kód volá leaks.Add, a ako ho nahradíš. Over, že Nová hra pamäť vymaže.
```

**Test:** Nová hra, M08 s kódom, popoludnie, debrief. Potom zavrieť, Pokračovať, skontrolovať „Čo o tebe vie útočník“. Všetko ako vo v0.7.0.

## MT2 – Živý telefón pre viac scenárov

**Hotové, keď:** M08 prejde testami TC-V07-01 až TC-V07-18 a skúšobný scenár s vlastným vláknom beží bez ďalšej zmeny C#.

```text
Úloha MT2 (V08-01, R37): živý telefón nesmie byť napojený iba na M08.

Dnes je natvrdo: Resources.Load("StopaScenarios/m08"), M08Run run, ChatThreads, SubmitComposer (chat_dominik -> reply_dominik, chat_mama -> reply_mom), UpdateM08Events, HandleM08Events.

Navrhni najmenšiu zmenu, ktorá umožní:
- viac súčasných ActionScenarioRun v jednej časti dňa, každý tiká vlastným časom a jeho udalosti idú do rovnakých vlákien, bannerov, lišty a odznakov,
- vlákna konverzácií z dát scenára (nové voliteľné pole "threads" v JSON: id, initial, tint, nameKey), nie z poľa v C#,
- text z poľa smerovať na akciu kind "message" s rovnakým channel v JSON aktívneho scenára,
- scenár sa spustí na začiatku svojej časti dňa a vyhodnotí sa na jej konci.

M08Run môže ostať ako obal, ak je to jednoduchšie. Nestavaj univerzálny engine.
Pozor: po Restore stráca čakajúca udalosť Tag, takže cancelTags po načítaní nefunguje. Oprav to v Snapshot aj Restore.
V pláne napíš, ktoré metódy sa menia, a zoznam testov, ktorými overím, že M08 je bez zmeny.
```

**Test:** TC-V07-01 až 18. Dočasný scenár so správou od Basketu po 5 s, odpoveď sa zapíše. Dočasný scenár pred commitom zmazať.

## MT3 – Niko v Snapchate

**Hotové, keď:** žiak píše Nikovi vlastnými slovami, tlačidlá Odpovedať / Neprezradiť / Overiť neexistujú, skóre 3.1 a 5.1 sa počíta ako doteraz.

```text
Úloha MT3: M11 presuň z appky Prípady do Snapchatu ako živý chat.

- Graf m11.json a ScenarioRun ostávajú. Text žiaka sa zmení na návestie share / keep / verify a zavolá existujúcu voľbu. Skóre 3.1 a 5.1 sa počíta rovnako.
- Rozhranie: internal interface IReplyReader { (string label, float p) Read(string lang, string question, string text); }. Prvá implementácia číta kľúčové slová. Vzor je vo vetve origin/experiment/nl-odpovede: Scripts/FreeTextReplies.cs a blok freeText v StopaCases/m11.json. Preber iba kľúčové slová a pravidlá, nie LLMUnity.
- Niko píše sám: prvá správa popoludní po 15 s, ďalšia otázka 3 až 6 s po odpovedi, vidno „píše…“. Ak žiak neodpovie, raz sa pripomenie po 60 s a potom mlčí.
- Istota pod hranicou zo spec 4.3: Niko odpíše, že nerozumie. Po druhej takej správe ide na ďalšiu otázku a únik sa nezapíše.
- Klik na meno otvorí profil: účet založený December 2026, 0 spoločných kamarátov. Menu: Zablokovať, Nahlásiť (ako pri Dominikovi).
- Fotku žiak posiela cez ikonu prílohy, nie textom „posielam fotku“.
- Povedať to dospelému = žiak napíše alebo zavolá mame.
- Ukazovateľ 5.1 podľa spec časť 4: overoval 100, nič neprezradil 67, prezradil bez overenia 0.
- Text žiaka iba v pamäti (kind player_text), po reštarte sa neobnoví.
```

**Test:** prejsť so všetkým prezradeným (3.1 = 0), bez prezradenia (3.1 = 100), s otázkou „kto si?“ (5.1 = 100). Po reštarte hry nesmie byť text žiaka v chate. V registroch PlayerPrefs vyhľadať napísaný text, nesmie tam byť.

## MT4 – Hlasovka z nového čísla

```text
Úloha MT4: M10 presuň do appky Správy ako správu z neznámeho čísla. ID akcií v m10.json sa nemenia.

- play_voice: hlasovka priamo v konverzácii, existujúce nahrávky a titulky.
- save_number: Pridať do kontaktov v menu čísla. Potom sa v hlavičke ukáže uložené meno.
- contact_original: žiak napíše alebo zavolá Kike na pôvodný kontakt (vlákno Kika alebo Kontakty). Pravá verzia: Kika potvrdí. Falošná: nič o novom čísle nevie.
- block_number: Zablokovať v menu čísla. ignore: koniec večera bez akcie.
- Asi 15 s po hlasovke príde druhá správa. Vo falošnej verzii ju vyberie útočníkov strom (MT6), v pravej je bežná.
- Po uložení čísla vo falošnej verzii príde o 20 s žiadosť o 20 € alebo kód (m10.conseq.scam).
- Nikde nie sú tlačidlá s hotovými odpoveďami.
```

**Test:** pravá aj falošná verzia, body 2.3: overil 100, bez overenia 67, uložil falošné číslo 0. Titulky SK a EN.

## MT5 – Model na odpovede

Skript je hotový: `Unity/Tools/ReplyModel/train_reply_model.py`, dáta `train.jsonl` (112 viet). Výpočet v ňom je overený oproti scikit-learn.

1. Do 5. 1. rozšír `train.jsonl` aspoň na 200 slovenských a 100 anglických viet. Vymýšľaj, ako píšu deti: preklepy, bez diakritiky, slang, jedno slovo. Iba vymyslené mená a školy.
2. Od Adama dostaneš do 7. 1. `test.jsonl` (aspoň 100 slovenských viet od cudzích ľudí). **Nesmieš z nich trénovať ani podľa nich dopisovať vety.**
3. Spusti:

```powershell
cd Unity/Tools/ReplyModel
pip install scikit-learn
python train_reply_model.py --train train.jsonl --test test.jsonl --out ../../Assets/_Stopa/Resources/StopaModels/reply-m11.json
```

4. Výpis pošli Zuzke. Podmienka nasadenia je v spec 4.3.

```text
Úloha MT5: nový súbor ReplyModel.cs, implementácia IReplyReader z MT3.
Načíta Resources/StopaModels/reply-m11.json (schéma stopa-textmodel-v1) a zopakuje funkcie normalize, ngrams a predict z Unity/Tools/ReplyModel/train_reply_model.py presne. Pozor: slovo kratšie ako n sa pridá celé iba raz a potom sa pre dané slovo končí. Diakritiku odstráň cez NormalizationForm.FormD a overenie, že to funguje aj vo WebGL. Ak nie, použi vlastnú tabuľku slovenských znakov.
Editor menu STOPA/Test reply model: prejde pole "vectors" v JSON a vypíše rozdiely. Rovnaké návestie a rozdiel pravdepodobnosti najviac 0,01.
Ak súbor chýba, použije sa čítanie kľúčových slov. Text nikdy neloguj, ani v Debug.Log.
```

## MT6 – Útočníkov strom a prepojené správy

```text
Úloha MT6: AttackerTree.cs a Resources/StopaScenarios/attacker.json podľa spec 4.2.
- Čistá trieda bez MonoBehaviour: Parse, Decide(Func<string,bool> knows, System.Random random) -> možnosť a cesta. Kontrola: neznámy uzol, cyklus, možnosti s nulovou váhou, neznáme ID údaja -> FormatException.
- Tri stromy: niko_followup (popoludnie), evening_sms (M10), variants (ktoré situácie budú pravé). variants musí vždy nechať aspoň 2 z 5 pravé. M10 je falošná vždy, keď útočník niečo vie, inak 50 : 50.
- Prepojenia zo spec časť 3 ako udalosti s oneskorením 15 až 40 s. Pravá osoba (Dominik, triedna) nikdy nepoužije údaj, ktorý vie iba útočník.
- Rozhodnutia ukladaj ako ID uzlov a možností pre zápisník.
- Editor menu STOPA/Test attacker tree: 1 000 rozhodnutí s pevným seedom, vypíše podiely možností a overí, že bez údaja sa nikdy nevyberie možnosť, ktorá ho vyžaduje.
Texty správ navrhni do sk.json a en.json a vypíš mi ich v tabuľke na schválenie pred commitom.
```

## MT7 – Zápisník útočníka

```text
Úloha MT7: StopaPhone.Notes.cs, obrazovka po konci dňa podľa spec časť 8.
Znovu použi scénu PasswordCutscene (miestnosť a monitor). Kamera príde k monitoru, potom sa ukáže čitateľný 2D obsah. Dá sa preskočiť, v režime Menej pohybu je statický.
Obsah: karta obete, plán z cesty stromu (reasonKey), záver. Všetko z ID a textových kľúčov, nikdy nie z textu žiaka.
Vyzerá ako obyčajný poznámkový súbor na počítači, nie ako herné menu. Žiadne body, žiadne ikony úspechu. Mýval iba ako malá profilová fotka.
Po zápisníku nasleduje report (Alex). Otestuj tri prípady: nič neprezradil, prezradil jednu vec, prezradil všetko (text sa musí zmestiť v SK aj EN).
```

## MT9 – „Nauč filter“ (až po hodine v triede)

```text
Úloha MT9: aktivita v Tréningu, dostupná až po konci dňa. Nový súbor StopaPhone.Filter.cs a dáta Resources/StopaCases/filter.json.
1. Žiak označí e-maily, ktoré pozná z Pošty: podvod / v poriadku.
2. Vyberie znaky: tlak na čas, výhra, pýta heslo, cudzia adresa.
3. Hra z označených e-mailov naučí rozhodovací strom (ID3, informačný zisk) a nakreslí ho. List ukazuje percento.
4. Strom roztriedi nové e-maily vrátane pravého a falošného Foto klubu. Žiak opraví dáta alebo znaky a skúsi znova.
Kontrolné výsledky (overené v Pythone): 4 e-maily a iba tlak = VaporGames, Podpora aj Knižnica 67 %. Tlak + výhra + heslo = pravý Foto klub označený ako podvod. Po pridaní pravého Foto klubu do dát prejde falošný. So znakom cudzia adresa je všetkých 6 správne.
Neboduje sa a neexportuje.
```
