# STOPA v0.8.0 až v1.0 – spoločné zadanie

**22. 12. 2026** · platí pre celý tím a pre všetky AI nástroje (Claude Code, Codex, GPT).
Osobné zadania: [Matúš](zadanie-matus.md) · [Alex](zadanie-alex.md) · [Adam](zadanie-adam.md) · [Zuzka](zadanie-zuzka.md)

Všetko v tomto dokumente je zadanie, nie opis hotového stavu. Hotové je iba to, čo je v kóde a prešlo testom.

**Najprv si zahraj prototyp:** [prototyp/prototyp-v080.html](prototyp/prototyp-v080.html). Stiahni ho a otvor dvojklikom v prehliadači, nepotrebuje internet ani Unity. Vpravo pri každej obrazovke vidíš, kto ju robí, v ktorom súbore a čo musí platiť. **Záväzné je správanie, texty a poradie, vzhľad je orientačný.** Bežné prvky telefónu ostávajú také, aké sú v hre.

Pre AI: súbor HTML je veľký kvôli obrázkom. Nech číta `prototyp/logika.js` (udalosti, akcie, bodovanie, strom) a `prototyp/zobrazenie.js` (obrazovky). Je to vzor, nie kód na kopírovanie do Unity.

## 1. Čo ideme dosiahnuť

| Kedy | Čo |
| --- | --- |
| ne 10. 1. 2027 | v0.8.0-rc1, všetky funkcie pre triedu sú zlúčené |
| ut 12. 1. | v0.8.0, verzia pre triedu |
| st 13. – pi 15. 1. | hodina v triede (náhradný deň po 18. 1.) |
| so 16. 1. | vyhodnotenie, najviac 5 zmien |
| st 20. 1. | v0.9.0, koniec nových funkcií |
| pi 22. 1. | **v1.0**, potom sa kód nemení |
| so 23. 1. | nahratie na portál |
| ne 24. 1. o 18:00 | **posledný termín odovzdania** (2 dni pred skúškou) |
| ut 26. 1. | skúška |
| 2. 2. a 9. 2. | opravné termíny, odovzdanie do 31. 1. a do 7. 2. |

Na skúšku 26. 1. musí byť hotové všetko. Opravné termíny nie sú rezerva na dokončenie hry.

## 2. Pravidlo číslo 1: hra musí pôsobiť ako skutočné zariadenie

Pred každým PR si odpovedz na tieto otázky. Ak je niektorá odpoveď „nie“, úloha nie je hotová.

1. Vyzerala by táto obrazovka rovnako na skutočnom telefóne alebo počítači?
2. Je bez slov misia, úloha, body, level, správne, nesprávne, podvod?, nápoveda?
3. Robí žiak skutočný úkon (píše, volá, posiela, blokuje, zavrie), nie výber z ponúknutých odpovedí?
4. Príde dôsledok neskôr ako bežná správa alebo upozornenie, nie hneď po kliknutí?
5. Dá sa správa pokojne ignorovať a hra beží ďalej?
6. Nedá sa z obrazovky vyčítať, či ide o pravú alebo falošnú správu, skôr než si to žiak overí?

Vysvetlenie, komiks, zápisník útočníka, report a Tréning sú **iba mimo zariadenia a až po situácii**. Mýval a nálepky sa nikdy neobjavia na telefóne ani na notebooku.

## 3. Deň v hre

Jedna hra = jeden deň s tromi časťami. Medzi časťami sa prechádza tlačidlom v izbe, ktoré už existuje (*Pokračovať na popoludnie*).

| Časť | Situácie | Kde sa hrajú |
| --- | --- | --- |
| Ráno | M08 kód, M09 galéria, M13 pošta | Snapchat a Správy, notebook |
| Popoludnie | S01 veľtrh, S02 fotka, M11 Niko | Prehliadač, Galéria, Snapchat |
| Večer | M10 nové číslo, M12 oznam | Správy, Príbehy v Snapchate |

- Po každej časti sa ukáže debrief situácií, ktoré žiak v tej časti riešil. Kto správu otvoril a nič neurobil, má 67 (`ignore`). Kto ju ani neotvoril, tomu sa situácia nehodnotí. Výnimka je M08: hodnotí sa vždy, ako doteraz.
- Po večeri: zápisník útočníka, potom report.
- Appka *Prípady* zmizne z plochy notebooku, keď sú M10, M11, M12 a S02 v telefóne. *Tréning* a *Tvoja STOPA* sa otvárajú z izby po konci dňa, nie z plochy.
- Kto sa vráti k situácii znova, hrá nový deň.

### Prepojenia

| Čo sa stalo skôr | Čo príde neskôr |
| --- | --- |
| Žiak poslal kód (M08) | Večer píše „Kika“ z nového čísla a spomenie, že písala z jeho Snapchatu |
| Žiak zavolal Dominikovi (M08) | Popoludní Dominik napíše: „Pozor, píše mi nejaký Niko, vypytuje sa na všetko.“ |
| Žiak zadal heslo (M09) | Triednej skupine príde z jeho účtu odkaz na falošnú galériu |
| Žiak prezradil školu alebo tréning (M11) | Neskoršia správa tento údaj použije |
| Žiak poslal fotku s polohou do skupiny Basket (S02), kde je 31 ľudí a medzi nimi aj Niko | Niko sa opýta na okolie, kde fotka vznikla |
| Žiak preposlal fámu (M12) | Triedna požiada o opravu, žiak ju môže napísať |
| Žiak nič neprezradil | Prídu bežné správy bez osobných údajov |

**Férovosť:** prispôsobuje sa text a poradie, nikdy nie stopa, podľa ktorej sa dá podvod odhaliť. Aspoň 2 z 5 situácií s dvomi verziami (M09, M10, M12, S01, S02) sú vždy pravé.

## 4. Vyhodnocovanie hráča

| Technika | Úloha | Kde |
| --- | --- | --- |
| Pravidlá | body, dôkazy, kyberindex, reťaze dôsledkov | JSON scenárov, `consequences.json` |
| Naučený model (supervised learning) | z vlastnej odpovede v M11 určí `share`, `keep`, `verify` alebo `none` | `Resources/StopaModels/reply-m11.json` |
| Rozhodovací strom (deterministický aj stochastický) | vyberie ďalší ťah útočníka | `Resources/StopaScenarios/attacker.json` |

Body dávajú **iba pravidlá**. Model ani strom nikdy nemenia body priamo. ID akcií a ukazovatele sa nemenia. V pravidlách sa mení iba 5.1 (O18, schválila PM 22. 12.):

| 5.1 Kto naozaj píše (M11) | Body |
| --- | --- |
| Overoval, kto píše | 100 |
| Neoveroval, ale nič neprezradil (zablokoval, nahlásil, odmietol alebo mlčal) | 67 |
| Neoveroval a niečo prezradil | 0 |

### 4.1 Pamäť útočníka

Používa existujúcu množinu `leaks` a ID z `DossierEntries`: `name`, `school`, `place`, `photo`, `gps`, `microphone`, `login`, `code`. **Nevytvárať druhú pamäť.** Pribudne iba poradie a čas v hre, kedy sa údaj dozvedel. Ukladá sa ID, nikdy nie text žiaka.

### 4.2 `attacker.json`, schéma `stopa-attacker-v1`

```json
{
  "schema": "stopa-attacker-v1",
  "trees": [
    {
      "id": "evening_sms",
      "start": "has_code",
      "nodes": [
        { "id": "has_code", "knows": "code", "yes": "use_account", "no": "has_place" },
        { "id": "has_place", "knows": "place", "yes": "use_life", "no": "generic" },
        { "id": "use_account", "options": [
          { "id": "from_account", "weight": 100, "textKey": "atk.sms.account", "reasonKey": "atk.why.account" } ] },
        { "id": "use_life", "options": [
          { "id": "training", "weight": 70, "requires": "place", "textKey": "atk.sms.training", "reasonKey": "atk.why.training" },
          { "id": "school", "weight": 30, "requires": "school", "textKey": "atk.sms.school", "reasonKey": "atk.why.school" } ] },
        { "id": "generic", "options": [
          { "id": "plain", "weight": 100, "textKey": "atk.sms.plain", "reasonKey": "atk.why.plain" } ] }
      ]
    }
  ]
}
```

- Uzol s jednou možnosťou = deterministické rozhodnutie. Viac možností = výber podľa váhy (stochastické).
- Možnosť s `requires`, ktorej údaj útočník nemá, sa vyradí a váhy sa prepočítajú.
- Zapíše sa cesta (ID uzlov a možnosti), aby ju ukázal zápisník.
- Strom má v testoch pevný seed, aby sa výsledok dal zopakovať.

### 4.3 Model na odpovede v M11

- Text → malé písmená, bez diakritiky → znakové n-gramy 2 až 4 → TF-IDF → logistická regresia. Presný postup je vo funkcii `predict` v `Unity/Tools/ReplyModel/train_reply_model.py`. C# musí dať rovnaké výsledky.
- Zapíše sa iba istá odpoveď: `share` od 0,60, `keep` a `verify` od 0,50.
- Neistá odpoveď alebo `none`: Niko napíše, že nerozumie. Po druhej neistej odpovedi prejde ďalej a únik sa **nezapíše**.
- Podmienka na nasadenie (rozhoduje sa pi 8. 1.): testovacia sada aspoň 100 slovenských viet od ľudí mimo tímu, aspoň 90 % správnych medzi istými odpoveďami a najviac 2 neprávom zapísané úniky. Inak sa použijú kľúčové slová z vetvy `experiment/nl-odpovede`.
- Predbežný test 22. 12.: slovenčina 82 % spolu a 92 % pri istých odpovediach, na 39 vetách, ktoré písal tím. Nie je to dôkaz, že model funguje na žiakoch.

### 4.4 Dátumy v textoch

Hra používa skutočný čas, preto v textoch nesmie byť pevný dátum. Dnešné „vráť knihu do 18. 12.“ by v januári pôsobilo divne. Použi „do piatka“, „dnes“, „zajtra“ (texty M13 a názov „Veľtrh škôl 2026“ opraví Alex v AX8).

## 5. Upozornenia INFO / WARNING / DANGER

Mapa `Resources/StopaCases/alerts.json`: `textKey` → `info` / `warning` / `danger`. Schéma scenárov sa nemení.

| Stupeň | Kedy | Príklad |
| --- | --- | --- |
| INFO | bežná prevádzka, kedykoľvek | Prihlásenie: tento notebook. Kontrola zariadenia dokončená |
| WARNING | po akcii žiaka | Prihlásenie z neznámeho zariadenia. Stránka používa mikrofón |
| DANGER | neskorší dôsledok | Heslo bolo zmenené. Z tvojho účtu odišlo 24 správ |

- Farba + ikona + slovo, nikdy iba farba.
- Upozornenie **nesmie** prísť pred rozhodnutím žiaka, ak by prezradilo podvod.
- Antivírus je bežná appka na notebooku s históriou týchto upozornení. Falošnú galériu nezachytí.

## 6. Čo sa mohlo stať

`Resources/StopaCases/consequences.json`. Ukáže sa pod komiksom a v prehľade „Čo o tebe vie útočník“, iba z údajov, ktoré žiak naozaj prezradil. Najviac jedna reťaz na situáciu.

| Reťaz | Podmienka | INFO → čo s tým | WARNING → čo s tým | DANGER → čo s tým |
| --- | --- | --- | --- | --- |
| photo | `photo` | Cudzí človek má tvoju fotku. → Zablokuj ho a nahlás. | AI vie z bežnej fotky vyrobiť falošnú nahú fotku. → Ulož si dôkazy a povedz to dospelému. | Mohol by ťa vydierať: „Pošli ďalšie, inak to uvidí trieda.“ → Neplať, nič neposielaj, zavolaj 116 111. Nie je to tvoja vina. |
| place | `place` alebo `school` | Vie, kam chodíš. → Nič ďalšie mu nepíš. | Vie aj kedy. → Povedz to rodičom a trénerovi. | Mohol by ťa tam čakať. → Nechoď sám a povedz to hneď. |
| gps | `gps` | Z fotky zistí miesto, kde vznikla. → Popros o jej zmazanie. | Môže to byť tvoj domov. → Povedz to rodičom. | Vie, kedy tam bývaš. → Vypni ukladanie polohy vo fotoaparáte. |
| account | `code` alebo `login` | Niekto je v tvojom účte. → Zmeň heslo. | Môže ti heslo zmeniť. → Obnov účet, odhlás cudzie zariadenia. | Pýta peniaze od tvojich kamarátov. → Varuj ich hovorom. |

Texty DANGER sú v podmieňovacom spôsobe. Žiadne obrázky, žiadne slová „únos“ a „pornografia“. Pred triedou ich musí prečítať učiteľ alebo školský psychológ.

## 7. Komiks po situácii

Vzor: prototyp `STOPA_interaktivny_prototyp_v2.html`, situácia 14. Tri políčka: Ty · Zatiaľ na druhej strane · Trik na budúce. Prvé políčko ukazuje kúsok skutočnej obrazovky (správu, adresu, povolenie), nie kreslenú scénu. Dáta: `Resources/StopaCases/comics.json`, kľúč je `id prípadu` + `id pravidla` (napr. `m08.sent_code`).

| Situácia | Trik | Pravidlo do vrecka |
| --- | --- | --- |
| M08 | Falošný kamoš | Kód z SMS je kľúč. Nikomu ho nedávaj. |
| M10 | Nové číslo | Nové číslo? Over to na starom. |
| M09, M13 | Dvojník stránky | Pred heslom si prečítaj celú adresu. |
| M11 | Zvedavý cudzinec | Cudzí nedostane meno, školu ani miesto. |
| M12 | Fáma s fotkou | Najprv over, potom zdieľaj. |
| S01 | Zvedavá appka | Appka chce viac, než potrebuje? Nepovoľ. |
| S02 | Fotka-prezrádzačka | Pred poslaním pozri, čo fotka prezrádza. |
| M16 | Hádač hesiel | Heslo = dlhá veta z nesúvisiacich slov. |

## 8. Zápisník útočníka

Po konci dňa sa pohľad presunie na druhú stranu: monitor v tmavej miestnosti. Využije sa scéna `PasswordCutscene` (postava a monitor už existujú).

Na monitore je obyčajný pracovný súbor, nie herná obrazovka:

1. **Karta obete:** prezývka, zoznam údajov s časom, kedy ich získal. Chýbajúce údaje sú prázdne riadky „nezistené“.
2. **Plán:** cesta stromom ako zoznam poznámok, napr. „16:20 Vie, že trénuje v utorok. Napíšem mu o tréningu.“
3. **Kde to skončilo:** posledná poznámka, napr. „Zavolal na staré číslo. Koniec, idem na ďalšieho.“

Mýval je iba malá profilová fotka jeho účtu. Kto nič neprezradil, vidí takmer prázdnu kartu a poznámku „Strata času.“

## 9. Vlastníctvo súborov

Jeden súbor má jedného vlastníka. Kto potrebuje zmenu v cudzom súbore, napíše vlastníkovi na Discord a zmenu spraví on.

| Vlastník | Súbory (`Unity/Assets/_Stopa/Scripts/`, ak nie je uvedené inak) |
| --- | --- |
| Matúš | `StopaPhone.cs`, `StopaPhone.Android.cs`, `M08Run.cs`, `ScenarioDefinition.cs`, `StopaPhone.Progress.cs`, `StopaPhone.Cases.cs`, `StopaPhone.Pin.cs`, `StopaPhone.Menu.cs`, `StopaPhone.Preferences.cs`, `StopaPhone.RoomTasks.cs`, `StopaRoom.*`, `PasswordCutscene.*`, `StopaPhone.PasswordCutscene.cs`, `PhonePin.cs`, nové `StopaPhone.Day.cs`, `StopaPhone.Niko.cs`, `StopaPhone.Voice.cs`, `StopaPhone.Notes.cs`, `AttackerTree.cs`, `ReplyModel.cs`; dáta `m08.json`, `m10.json`, `m11.json`, `attacker.json`, `StopaModels/` |
| Alex | `StopaPhone.Activities.cs`, `StopaPhone.Report.cs`, `StopaPhone.Dossier.cs`, `StopaPhone.Laptop.cs`, `StopaPhone.Browser.cs`, `StopaPhone.Mail.cs`, `StopaPhone.Fair.cs`, `StopaPhone.Notebook.cs`, `StopaPhone.NotebookSettings.cs`, `StopaPhone.Sites.cs`, `StopaPhone.MailCaseSummary.cs`, `StopaPhone.Lab.cs`, `StopaPhone.PasswordChallenge.cs`, `SafetyLab.cs`, `StopaPhone.Badges.cs`, `StopaPhone.Theme.cs`, `StopaPhone.Layout.cs`, `StoryActivities.cs`, `PasswordChallenge.cs`, nové `StopaPhone.Comic.cs`, `StopaPhone.Gallery.cs`, `StopaPhone.Stories.cs`, `StopaPhone.Alerts.cs`; dáta `m09.json`, `m12.json`, `m13.json`, `s01.json`, `s02.json`, `comics.json`, `consequences.json`, `alerts.json`; `Art/`, `Editor/StopaWebBuild.cs` |
| Zuzka | `Docs/` okrem protokolov, `README.md`, `CLAUDE.md`, `AGENTS.md` |
| Adam | `Docs/testovanie/`, `Docs/overenie/` |

**Texty `sk.json` a `en.json` menia obaja.** Aby nevznikali konflikty: Matúš pridáva kľúče na koniec súboru, Alex hneď za kľúč `leak.from`. Existujúce riadky sa nepreskupujú. Predpony: Matúš `day.`, `atk.`, `m10.live.`, `m11.live.`, `notes.`; Alex `comic.`, `conseq.`, `alert.`, `m12.live.`, `s02.live.`, `rep.`.

## 10. Git a práca s AI

- Spoločná vetva `feature/v080-zivy-den`, vznikne z `main` po tagu v0.7.0.
- ID úloh: Matúš `MT1`…, Alex `AX1`…, Adam `AD1`…, Zuzka `ZU1`…. ID požiadaviek (`M08`, `S02`) sú niečo iné a nemenia sa.
- Každá úloha má vlastnú vetvu `feature/v080-<ID>`, napr. `feature/v080-mt2-zivy-telefon`. PR ide do `feature/v080-zivy-den`.
- PR najviac jedna úloha. Druhý programátor si ho pozrie do 24 hodín, zlučuje Zuzka.
- Pred začiatkom práce vždy `git fetch` a `git merge origin/feature/v080-zivy-den`.
- Jedna úloha = jeden commit s vymenovanými súbormi vrátane `.meta`. Nikdy `git add .`. `manifest.json`, `packages-lock.json` a `StopaPrivate/` sa necommitujú.
- Žiadny force push, rebase, `reset --hard` ani mazanie vetiev.
- Na jednej úlohe pracuje naraz iba jeden AI nástroj.

**AI nevie:** potvrdiť, že hra funguje, vyskúšať gestá, spraviť build bez Unity. Človek vždy otvorí Unity, skontroluje Console a prejde kroky testu.

### Kedy je úloha hotová

- [ ] Console je bez chýb a úloha je prejdená ručne v Unity podľa krokov v PR.
- [ ] SK aj EN texty, žiadny text v C#.
- [ ] Text žiaka nie je v `PlayerPrefs`, logu ani exporte.
- [ ] Funguje Nová hra, zatvorenie a pokračovanie.
- [ ] Šesť otázok z časti 2 má odpoveď „áno“.
- [ ] Riadok do `Docs/AI-Development-Log.md` je v popise PR (do logu ho zapíše Zuzka, aby nevznikali kolízie ID).

### Úvodný prompt (platí pre každého, na začiatku každej novej konverzácie s AI)

```text
Pracuješ na projekte STOPA (Unity 6000.3.29f1, C#, WebGL a Windows), vzdelávacej hre o kybernetickej bezpečnosti pre 8. ročník ZŠ.

Najprv si celé prečítaj: CLAUDE.md, Docs/v080/spec-v080.md, Docs/v080/zadanie-<MENO>.md a Docs/TDD.md časť 10. Potom git log --oneline -15 a git status.

Pravidlá:
1. Najprv iba plán. Kód píš, až keď napíšem „schvaľujem“.
2. Mením iba súbory, ktorých som vlastníkom podľa spec časť 9. Ak úloha potrebuje iný súbor, zastav sa a napíš, čo treba od vlastníka.
3. Hra musí pôsobiť ako skutočný telefón a počítač. Každú obrazovku over šiestimi otázkami zo spec časť 2.
4. Texty iba v sk.json a en.json. Scenáre a bodovanie iba v JSON. ID akcií, ukazovatele a body nemeň.
5. Text, ktorý napíše žiak, nikdy neukladaj do PlayerPrefs, súboru, logu ani exportu.
6. Žiadne nové balíky, žiadna zmena verzie Unity, scény, prefabov ani ProjectSettings bez môjho súhlasu.
7. Najprv hľadaj, čo už v kóde existuje. Nevytváraj duplicitné triedy.
8. Commit iba s vymenovanými súbormi a iba na môj pokyn. Nepushuj.
9. Netvrď, že niečo funguje, ak to nebolo spustené. Napíš, čo mám overiť ja v Unity.

Odpovedz takto: a) čo si prečítal, b) aktuálna vetva a stav, c) ako rozumieš úlohe <ID> v troch vetách, d) dotknuté súbory a riziká, e) kroky s odhadom, f) otázky. Potom počkaj.
```

### Prompt na koniec úlohy

```text
Úloha <ID> je podľa teba hotová. Skontroluj ju ako cudzí reviewer: git diff celý, šesť otázok zo spec časť 2, checklist „Kedy je úloha hotová“, ukladanie textu žiaka, SK aj EN kľúče, WebGL (žiadne vlákna, žiadny priamy prístup k súborom).
Vypíš chyby podľa závažnosti a navrhni opravy. Potom priprav: popis PR podľa .github/pull_request_template.md, presné kroky na ručný test a riadok do AI logu (dátum, člen, nástroj, zadanie, výstup, čo sa upravilo, ako sa overilo, výsledok) bez čísla AI-NNN.
```

## 11. Ak sa nestíha

Vypadáva sa v tomto poradí: 1. model v M11 (ostanú kľúčové slová), 2. „Nauč filter“, 3. antivírus ako samostatná appka, 4. S02 v Galérii (ostane v doterajšej podobe). Nevypadne: komiks, report, dôsledky a pomoc (M15), spojený deň, obnova účtu (M09).

Meškanie nad jeden deň sa hlási hneď na Discord, nie až pri termíne.
