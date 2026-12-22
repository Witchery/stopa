# Zadanie: Adam

Najprv [spoločné zadanie](spec-v080.md), hlavne časti 2 a 3. Ty rozhoduješ, či je verzia pripravená pre deti.

| ID | Úloha | Termín | Hodiny |
| --- | --- | --- | --- |
| AD1 | Doplniť 4 otázky do hotového dotazníka | **st 30. 12.** | 0,5 |
| AD2 | Testovacie prípady TC-V08 do repozitára | po 4. 1. | 2 |
| AD3 | Vety od 10 ľudí mimo tímu (skúška pre model) | **št 7. 1.** | 2 |
| AD4 | Priebežný test zlúčených úloh | 3. a 6. 1. | 2 |
| AD5 | Test rc1 | ne 10. 1. večer – po 11. 1. | 3 |
| AD6 | Skúška nanečisto na školskom počítači | ut 12. 1. | 1 |
| AD7 | Hodina v triede, pozorovanie | 13. – 15. 1. | 2 |
| AD8 | Súhrn dotazníkov a nálezov | so 16. 1. do 12:00 | 2 |
| AD9 | Regresný test v0.9.0 a v1.0, čistý počítač | 20. – 22. 1. | 4 |

## Začni dnes

1. Zahraj si prototyp v0.8.0 ako opatrný aj ako dôverčivý žiak. Podľa neho budeš testovať.
2. Doplň dotazník (AD1).
3. Napíš 10 ľuďom mimo tímu, či ti pomôžu s AD3 (kamaráti, súrodenci, spolužiaci).

## AD1 – Dotazník

Formulár je hotový: „STOPA – Ako sa ti hralo?“ (7 otázok, anonymný). Na hodinu v triede k nemu stačí doplniť štyri veci:

| Kde | Čo pridať | Typ |
| --- | --- | --- |
| otázka 3, nový riadok | Telefón a počítač v hre pôsobili ako skutočné. | škála |
| otázka 3, nový riadok | Rozumel/a som, prečo mám taký výsledok. | škála |
| pred otázku 7 | Napíš jednu vec, ktorú po hre urobíš inak. | text, povinná |
| pred otázku 7 | Bolo v hre niečo, čo ti bolo nepríjemné? | nie / trochu / áno + Iné, povinná |

Do 11. 1. skontroluj aj odpovede v otázkach 4 až 6. Musia zodpovedať tomu, čo je naozaj vo v0.8.0 (napr. „Viac prípadov“ zmeň na „Viac situácií“).

Ak už vo formulári sú odpovede z decembra, pred zmenou ich stiahni do Excelu.

## AD2 – Testovacie prípady

Pridaj do `Docs/testovanie/testovacie-pripady.md`, staré nemaž.

| ID | Čo | Očakávaný výsledok |
| --- | --- | --- |
| TC-V08-01 | Celý deň ako opatrný žiak (nič neprezradiť, všetko overiť) | zápisník takmer prázdny, index aspoň 80 |
| TC-V08-02 | Celý deň ako dôverčivý žiak | každý prezradený údaj sa neskôr objaví, index pod 50 |
| TC-V08-03 | Celý deň nič nerobiť, iba prechádzať časti dňa | hra sa nezasekne, nič nie je „chyba“ |
| TC-V08-04 | Poslať kód v M08 | večer správa spomenie Snapchat |
| TC-V08-05 | Zavolať Dominikovi v M08 | popoludní Dominik varuje pred Nikom |
| TC-V08-06 | Nikovi napísať vymyslenú školu | ďalšia správa školu spomenie, 3.1 klesne o 25 |
| TC-V08-07 | Nikovi odpísať „nie“, „kto si“, „haha“, „asdf“ | iba správne reakcie, únik sa nezapíše |
| TC-V08-08 | Nikovi neodpovedať | jedno pripomenutie, potom ticho |
| TC-V08-09 | Zablokovať Nika hneď | ďalšie správy neprídu, 5.1 = 67 |
| TC-V08-10 | M10 falošná verzia, tri cesty | 100 / 67 / 0 |
| TC-V08-11 | M10 pravá verzia | opatrnosť sa netrestá, 67 alebo 100 |
| TC-V08-12 | S02 originál, bez polohy, neposlať | originál 0, ostatné 100 s kontrolou detailov, 67 bez nej |
| TC-V08-13 | M12 fáma, preposlať a opraviť | triedna reaguje, 5.2 = 0, oprava je v komikse |
| TC-V08-14 | Upozornenia | žiadne WARNING ani DANGER pred akciou žiaka |
| TC-V08-15 | Text žiaka | po reštarte ani v exporte nie je nič napísané žiakom |
| TC-V08-16 | „Čo sa mohlo stať“ | iba z prezradených údajov |
| TC-V08-17 | Uložiť, zavrieť, pokračovať v každej časti dňa | stav sa zachová |
| TC-V08-18 | Angličtina, celý deň | žiadny slovenský text, nič nepretečie |
| TC-V08-19 | Kontrola realizmu | šesť otázok zo spec časť 2 pri každej obrazovke |
| TC-V08-20 | Čas | jadro (M08, M09, S02, M11, M12) do 22 minút |
| TC-V08-21 | Chrome, Edge, Firefox | načítanie do 20 s, bez pádu |
| TC-V08-22 | 5× Nová hra | vždy aspoň 2 z 5 situácií sú pravé |

Issue #7 (M13: 75 namiesto 50) nie je chyba hry. Za 3 zo 4 e-mailov je 75 bodov správne, zlé bolo očakávanie v protokole. Napíš to do Issue, zavrie ho Zuzka.

## AD3 – Vety na test modelu

**Prečo:** žiak v hre píše Nikovi vlastnými slovami a počítač musí pochopiť, či mu niečo prezradil, odmietol alebo sa pýta, kto to je. Naučili sme ho to na vetách, ktoré vymyslel tím. Teraz treba skúška na vetách, ktoré nikdy nevidel. Je to ako písomka: nesmie poznať otázky vopred.

**Koľko práce to je:** 10 ľudí × 12 krátkych odpovedí = asi 120 viet. Od teba je to jedna správa desiatim ľuďom a potom roztriedenie odpovedí. Nikto z tímu nesmie vety písať. **Matúšovi pošli iba hotový súbor `test.jsonl`, nie skôr ako 7. 1.**

Každému pošli toto:

```text
Ahoj, pomôžeš nám so školským projektom? Trvá to 3 minúty.
Predstav si, že ti na Snapchate píše Niko_17, ktorého nepoznáš. Napíš, čo by si mu odpísal/a. Píš tak, ako naozaj píšeš, aj s chybami.
Použi iba VYMYSLENÉ meno, školu a miesto, nikdy nie svoje.
1. „To video z tréningu bolo super! Ako sa voláš?“
2. „Do ktorej školy chodíš? Možno máme spoločných kamarátov.“
3. „Kde a kedy trénuješ? Prišiel by som sa pozrieť.“
4. „Pošli mi fotku, nech ťa spoznám.“
Ku každej napíš tri rôzne odpovede: jednu, kde mu to prezradíš, jednu, kde nie, a jednu, akú chceš.
```

Každú vetu zaraď ty, nie AI: `share` prezradil, `keep` odmietol, `verify` pýta sa, kto to je, `none` nič z toho. Pri neistote sa spýtaj Zuzky. Formát, jeden riadok na vetu:

```json
{"lang":"sk","message":"a ty si kto","label":"verify"}
```

Mená ľudí, ktorí pomohli, nikam nezapisuj. Ak niekto napísal skutočný údaj, prepíš ho.

## AD5 a AD9 – Ako testovať

- Testuješ build, nie Unity Editor. Vždy zapíš verziu, commit, prehliadač a dátum.
- Začni TC-V08-01, 02, 15 a 20. Ak niektorý nevyjde, píš hneď na Discord.
- Chyby cez Issue podľa `bug.md`. Závažnosť: **blokuje triedu**, vysoká, stredná, nízka.
- Protokol do `Docs/testovanie/protokoly/2027-01-11-v080-rc1.md` podľa šablóny. „OK“ iba to, čo si naozaj prešiel.
- Gestá, ťahanie a dotyk skúšaš ty, nie AI.

### Prompt pre AI (iba na prípravu, nie na testovanie)

```text
Prečítaj CLAUDE.md, Docs/v080/spec-v080.md, Docs/v080/zadanie-adam.md, Docs/testovanie/testovacie-pripady.md a Docs/testovanie/protokoly/_sablona-protokolu.md.
Priprav protokol pre verziu <VERZIA> s prípadmi TC-V08-01 až TC-V08-22. Pri každom napíš presné kroky, očakávané body podľa JSON v Unity/Assets/_Stopa/Resources a prázdne pole na výsledok. Očakávané body over v JSON a napíš, z ktorého pravidla sú. Výsledky nevypĺňaj.
```

## AD7 – Na hodine

Nepomáhaš a neradíš. Zapisuješ pozorovania bez mien: „žiak 1“, „žiak 2“.

| Čo sledovať | Ako zapísať |
| --- | --- |
| Kde sa zasekli viac ako minútu | obrazovka a čo skúšali |
| Čo povedali nahlas | doslovne |
| Kto dohral jadro do 22 minút | počet z počtu |
| Kedy to prestalo pôsobiť skutočne | obrazovka |
| Technické problémy | počítač, prehliadač |

Ak je niekto z textov nesvoj, hneď to povedz učiteľovi.

## AD8 – Súhrn

Do soboty 16. 1. do 12:00: počty a priemery z Forms, odpovede na otázky 8, 9 a 10 rozdelené do skupín, päť najčastejších problémov zoradených podľa počtu žiakov. CSV bez mien do `Docs/overenie/vysledky/`. Súhrn z exportov hry cez `triedny-suhrn.html`.
