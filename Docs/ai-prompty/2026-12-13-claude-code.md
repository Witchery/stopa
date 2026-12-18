# Prompty – Claude Code – 2026-12-13

Automatický záznam promptov (hook UserPromptSubmit). Odpovede: export relácie cez /export.

## 17:31 · witchery · relácia ecb85e37

Prečítaj Unity Console cez Unity MCP a zhrň chyby a varovania. V projekte ani v scéne nič nemeň.

## 17:33 · witchery · relácia 6968bd0f

Prečítaj Unity Console cez Unity MCP a zhrň chyby a varovania. V projekte ani v scéne nič nemeň.

## 18:17 · witchery · relácia 6968bd0f

<pasted_content id="3e1a">
/grill-with-docs
Implementujeme v0.7.0 podľa Docs/v070/plan-v070.md. Správanie a časovanie ber z Docs/v070/prototyp/Prototyp.dc.html (návod v README.md vedľa neho), vzhľad z Grafika-zdroje/mockupy-v070/. Prototyp je referencia, nie kód na kopírovanie.

Už rozhodnuté, nepýtaj sa na to:
- Vetva feature/v070-zivy-telefon, kód píšem ja s tebou. Commit robíš po každom tikete, push a merge iba po mojom odsúhlasení.
- D2: karta „Prvá situácia“ zmizne. D4: hodiny sú skutočné, „Pokračovať na popoludnie“ a „Tvoja STOPA“ idú mimo telefónu.
- D3: Prípady a Tréning presunúť z doku na druhú stranu plochy.
- D5: hodnoty prijaté (banner 4 s, „píše…“ max. 3 s), doladíme po hraní. D6 odpadá. WebGL build riešime až v piatok.
- O4: stačí rozpoznať číslice kódu (aj s medzerami, bodkami, pomlčkami, po častiach). Slovom napísaný kód sa nerieši.
- PIN 1904 z pohľadnice 19. 4., súrodenec brat Tomáš, odtlačky ako 2D vrstva na PIN klávesnici, zapne ich lampa v izbe.
- Unity/Packages/manifest.json a packages-lock.json sa nikdy necommitujú.

Pýtaj sa iba na to, čo z dokumentov naozaj nevyplýva. Dnes máme čas do polnoci: grilovanie drž do hodiny.
Meň iba riadky, ktoré tiket vyžaduje; nepreformátuj ani nepresúvaj existujúci kód a kľúče.
</pasted_content id="3e1a">

## 18:21 · witchery · relácia 6968bd0f

<pasted_content id="3e1a">
Odpovede PM:
Q1: Súhlas. Platí časovanie z prototypu (Dominik 4 s, SMS 5 s, prosba 8 s, nátlak 45 s, staršia história Kika, Basket, mama pred 2 min). Nie je to otvorená otázka: zapíš ako rozhodnutie R22 a v Docs/v070/plan-v070.md zmeň akceptačné kritérium z 18 s na 45 s.
Q2: Súhlas.
Q3: Súhlas.
Q4: Súhlas.
Q5: Súhlas. Rozšírenie schémy musí ostať spätne kompatibilné, ostatné scenáre sa nesmú zmeniť. Do dát patrí aj hovor cez Snapchat, ktorý nikto nezdvihne.
Q6: Súhlas.
Q7: Zmena. Notebook patrí žiakovi, preto z neho chat M08 odstráň a nedávaj naň ani banner z telefónu. Notebook nezobrazuje nič z Tomášovho telefónu. M08 sa hrá iba na telefóne. Skutočné hodiny na notebooku ostávajú.
Q8: Súhlas.
Q9: Súhlas.
Q10: Súhlas. Text pohľadnice ber z prototypu: „Tomáško, všetko najlepšie k 16. narodeninám!“ a „Svätý Jur, 19. 4. 2026 · babka a dedko“ (sk.json/en.json). Dočasnú textúru označ v PR ako [Predpoklad], grafika pohľadnice bude úloha pre Alexa.
Q11: Súhlas.
Q12: Súhlas, rozhodnutia ako R22 a ďalšie.

Ak nemáš ďalšie otázky, pokračuj /to-spec.
</pasted_content id="3e1a">

## 18:23 · witchery · relácia 6968bd0f

<pasted_content id="3e1a">
Q13: Zmena. Notebook je žiakov a Tomášov telefón nesmie obsahovať nič herné (princíp 6). Preto:
- Z notebooku odstráň Snapchat, Správy, Kontakty, kartu misie a „Pokračovať na popoludnie“.
- Na notebooku ostanú Prípady, Tréning, Tvoja STOPA a Nastavenia.
- Z telefónu Prípady a Tréning úplne odstráň, nie iba presuň na druhú stranu plochy. Telefón má iba appky z mockupu (Hodiny, Kalendár, Galéria, Fotoaparát, Kontakty, Správy, Snapchat, Nastavenia).
- Toto mení D3: zapíš ako samostatné R v rozhodnutia.md a uprav D3 v plan-v070.md.
Q14: Súhlas.

Špecifikácia: súhlas, spíš ju sám. Ulož ju do Docs/v070/spec-v070.md a tikety do Docs/v070/tikety.md, každý podľa šablóny uloha.md (čo, pre koho, výsledok, kedy je hotový) plus dotknuté súbory a odhad v hodinách. GitHub issues zatiaľ nezakladaj.
Poradie tiketov: A1, A0a+A0e (vrátane notebooku z Q13), A0b, A3, A2, A0h, rozšírenie m08.json (Q5), A11, C, A5, A0i.
Po zapísaní mi daj krátky prehľad tiketov s odhadmi a počkaj na schválenie.
</pasted_content id="3e1a">

## 18:28 · witchery · relácia 6968bd0f

<pasted_content id="3e1a">
Debrief: súhlas. Panel cez celú obrazovku nad izbou ako v prototype, karty ochrany presuň do Tréningu na notebooku. Zapíš ako ďalšie R a zapracuj do T02 alebo T03 podľa toho, kam to technicky patrí.

Commit: súhlas. Commitni iba dokumenty z tejto práce (Docs/v070/, Docs/rozhodnutia.md, Docs/AI-Development-Log.md), bez manifest.json a packages-lock.json. Pred commitom mi ukáž git status. Push po commite tiež schvaľujem.

O6 nechaj otvorené, šablóny riešime mimo v0.7.0.

Potom pokračuj /implement T01.
</pasted_content id="3e1a">

## 18:34 · witchery · relácia 6968bd0f

T01 som overila v Unity, SK aj EN sedí. Push schvaľujem.
Pokračuj T02. Na konci mi opäť daj zoznam, čo mám v Unity overiť, a commit nechaj lokálne, kým to neschválim.

## 18:48 · witchery · relácia 6968bd0f

<pasted_content id="3e1a">
T02 som overila v Unity, zmeny sedia. Push T01 aj T02 schvaľujem.

Doplnenia:
- V Console je varovanie: znak \u22EE (⋮) chýba v LiberationSans SDF a zobrazuje sa ako □ (menu chatu s Dominikom). Vyrieš to v T03 ikonou more_vert z Material Symbols, nie znakom z písma. Pridaj to do akceptačných kritérií T03 a skontroluj, či podobný problém nemajú aj iné znaky (šípky, ⌫, bodky „píše…“).
- Tlačidlo mission.open.chat v Správach pridaj do akceptačných kritérií T04 alebo T08, nech nevypadne.

Pokračuj T03. Písmo Roboto a Material Symbols Rounded sú v Grafika-zdroje/fonts/. Na konci mi daj zoznam, čo mám v Unity overiť, a commit nechaj lokálne, kým ho neschválim.
</pasted_content id="3e1a">

## 18:59 · witchery · relácia 6968bd0f

<pasted_content id="3e1a">
T03 som overila v Unity, sedí. Commit aj push T03 schvaľujem.

Do akceptačných kritérií T09 doplň:
- z telefónu zmizne lekcia „Kam patrí PIN?“ po odomknutí (R20), vysvetlenie PIN-u príde až v debriefe,
- pin.note a pin.prompt bez nápovedy o lístku a otáčaní telefónu,
- tlačidlo „Otočiť“ a lístok s PIN-om zmiznú z izby.

Pokračuj T04. Zoznam na overenie a lokálny commit ako doteraz.
</pasted_content id="3e1a">

## 19:04 · witchery · relácia 6968bd0f

<pasted_content id="3e1a">
T04 som overila v Unity, sedí. Commit aj push T04 schvaľujem.

K tvojim rozhodnutiam:
- Šípka späť: súhlas dočasne. Do kritérií T11 doplň, že po zavedení gesta späť sa šípka v zozname zváži znova.
- Prázdny zoznam do prvej správy: súhlas.
- Číslo na Snapchate: zmena. Ako na Androide a v prototype počíta aj systémové upozornenia Snapchatu (napr. „Nové prihlásenie do tvojho účtu“). Zapracuj to v T08 spolu s reťazou následkov a doplň do jeho kritérií.

Pokračuj T05. Zoznam na overenie a lokálny commit ako doteraz.
</pasted_content id="3e1a">

## 19:13 · witchery · relácia 6968bd0f

T05 som overila v Unity v rozsahu, ktorý teraz ide (body 1–3, 5, 7, 8). Commit aj push T05 schvaľujem.
Body 4 (fronta bannerov) a SMS banner s Kopírovať kód pridaj do zoznamu na overenie po T07, aby sme ich nezabudli.
Pokračuj T06. Zoznam na overenie a lokálny commit ako doteraz.

## 19:20 · witchery · relácia 6968bd0f

<pasted_content id="3e1a">
T06 som overila v Unity, sedí. Commit aj push T06 schvaľujem.
Odchýlky od mockupu schvaľujem. Do kritérií T08 doplň: po reťazi následkov (Kika + systémové upozornenia) sa všetky karty v lište buď zmestia, alebo sa dá posúvať. Nič nesmie byť orezané.

Pokračuj T07. Je to kľúčový tiket (dáta a čas scenára), preto:
- schému rozšír spätne kompatibilne a ostatné scenáre (m09–m12, s01, s02) sa nesmú zmeniť,
- pred commitom over, že ostatné prípady sa dajú spustiť a dohrať bez chýb v Console,
- v zozname na overenie mi daj aj kontrolu jedného iného prípadu.
</pasted_content id="3e1a">

## 19:39 · witchery · relácia 6968bd0f

<pasted_content id="3e1a">
T07 som overila v Unity, sedí, vrátane prípadu m10 na notebooku. Commit aj push T07 schvaľujem.

Otvorená otázka §10: zarovnaj s R27. Ráno sa ukončuje iba z HUD, ťuknutie na systémovú notifikáciu otvorí zoznam chatov. Uprav §10 v spec-v070.md.

Do kritérií T08 doplň: textové pole je vo všetkých konverzáciách vrátane Kiky a Basketu, ako v skutočnom Snapchate. Kika a Basket nereagujú, správy sa nebodujú ani neukladajú.

Pokračuj T08.
</pasted_content id="3e1a">

## 19:50 · witchery · relácia 6968bd0f

T08 som overila v Unity, sedí. Slovenské znaky (ľ, ť, ô, ď, ž, ä) sa v poli aj v debriefe zobrazujú správne. Commit aj push T08 schvaľujem.
Rozdiely medzi platformami zapíš do PR podkladov v spec-v070.md, nech ich v piatok nehľadáme.
Pokračuj T09. Grafiku pohľadnice a odtlačkov rob ako dočasnú a v PR ju označ [Predpoklad], finálnu dodá Alex.

## 21:55 · witchery · relácia 6968bd0f

continue

## 22:14 · witchery · relácia 6968bd0f

<pasted_content id="3e1a">
T09 som overila v Unity, sedí. Commit aj push T09 schvaľujem.

Rod: všetky texty debriefu M08 (T08 aj T09) prepíš rodovo neutrálne v SK, aby sedeli pre chlapcov aj dievčatá. Napr. „Tomášov telefón sa dal odomknúť bez hackovania…“, „Kód odišiel Dominikovi…“. EN netreba meniť. Zmeny ukáž v zozname na overenie.

Potom pokračuj T10.
</pasted_content id="3e1a">

## 22:23 · witchery · relácia 6968bd0f

<pasted_content id="3e1a">
Commity 6b34b58 a 95a7dac som overila v Unity, sedia. Push schvaľujem.
Červená chyba „Failed to store screen shot“ v Console bola z tvojho screenshotu cez MCP, nie z hry. Pri ďalších screenshotoch použi existujúci priečinok.

Drobné úpravy (jeden spoločný commit):
- m08.debrief.verified.protect zmeň na: „Presne toto chráni najlepšie: nechať si kód pre seba a zvláštnu prosbu overiť iným kanálom.“ Prejdi aj ostatné nové texty a kde neutrálna forma znie strojene, použi neurčitok.
- Otvorená otázka „Tvoj postup“: v hre ponechaj „Tvoj postup“. V Docs/GDD.md a v princípe 4 v CLAUDE.md zmeň pojem „Čo si urobil“ na „Tvoj postup“. Zapíš ako súčasť R31.
- „píše…“ v zozname: zobraz Dominikov riadok s „píše…“ už pred jeho prvou správou, ako v prototype.

Potom pokračuj T11.
</pasted_content id="3e1a">

## 22:42 · witchery · relácia 6968bd0f

<pasted_content id="3e1a">
Pripomienky PM z hrania (oprava po T09, samostatný commit):

1. Pohľadnica pri otvorenom telefóne: musí byť klikateľná aj keď je telefón priblížený (PIN, zámka). Náhľad sa otvorí vedľa telefónu (vľavo), nesmie zakryť klávesnicu, a PIN sa dá zadávať aj s otvoreným náhľadom. Klik na náhľad otočí pohľadnicu (predná strana ↔ zadná strana s dátumom).

2. Objaviteľnosť odtlačkov (mení R20, zapíš ako nové R):
   - odtlačky na 1, 9, 0, 4 sú vždy jemne viditeľné (cca 25 % sily), pri zapnutej lampe zreteľné (100 %),
   - keď je telefón 20 s bez interakcie, displej stmavne (ako na Androide) a na tmavom displeji sú odtlačky zreteľné aj bez lampy; ťuknutie displej rozsvieti,
   - lampa ukáže pri nabehnutí myšou „Lampa“ ako pohľadnica (sk.json/en.json),
   - pri vypnutej lampe nech je izba o niečo tmavšia, aby zapnutie dávalo zmysel.
   Žiadna textová nápoveda na telefóne ani v izbe.

3. Chyba: tlačidlo „Pokračovať na popoludnie“ v HUD je vpravo orezané (Game view Free Aspect). Oprav rozloženie HUD pre úzke aj široké pomery strán (16:9, 16:10, 4:3, Free Aspect).

Doplň do testovacích prípadov: čas od začiatku po odomknutie telefónu a či žiak zapol lampu (meria sa pri teste s deťmi).
Zoznam na overenie a lokálny commit ako doteraz.
</pasted_content id="3e1a">

## 22:57 · witchery · relácia 6968bd0f

<pasted_content id="3e1a">
88136e6 som overila v Unity, sedí. Push všetkých troch commitov (6e8fef1, e3c0213, 88136e6) schvaľujem.

Rozhodnutia:
- Šípka späť v zozname konverzácií ostáva (vo Windows builde s myšou gesto od okraja nikto nenájde). Zapíš ako R33 a uzavri kritérium v T11.
- TC-PIN-04: cieľ do 3 min, hranica 5 min. Nad 5 min u väčšiny žiakov = podnet na úpravu dizajnu, nie chyba hry. Odstráň [Predpoklad].
- O7: TC-PIN-01 až 03 prepíš na odomknutie pozorovaním (odtlačky a lampa, stmavnutie displeja, pohľadnica a PIN 1904, 5 zlých pokusov a 30 s). O7 potom uzavri.

Uzatvárame deň:
1. AI-Development-Log.md: AI-029 za implementáciu T01–T11 a pripomienky po T09 (čo AI navrhla, čo PM upravila alebo zamietla, napr. Q7, Q13, rod v debriefe, systémové upozornenia, objaviteľnosť odtlačkov; overovala PM v Unity po každom tikete, AI cez Unity MCP a testy v engine).
2. tikety.md: stav T01–T11 a čo ostáva overiť.
3. Commitni AI log, tikety.md, testovacie prípady, rozhodnutia a Docs/ai-prompty/2026-12-13-claude-code.md. Ukáž git status a po mojom súhlase pushni.
4. Handoff do Docs/v070/handoff-2026-12-13.md: čo je hotové, čo ostáva (Windows/WebGL/Android build, testovacie prípady pre Adama, TDD, README, grafika pre Alexa, test s deťmi podľa TC-PIN-04) a známe riziká.
</pasted_content id="3e1a">

## 23:00 · witchery · relácia 6968bd0f

Push 48d4011 schvaľujem. R34 nechaj spolu. Tým dnešnú prácu končíme.

## 23:02 · witchery · relácia 6968bd0f

Pokračuj podľa Docs/v070/handoff-2026-12-13.md. Najprv commitni Docs/ai-prompty/2026-12-13-claude-code.md.

## 23:05 · witchery · relácia 6968bd0f

<task-notification>
<task-id>bfgg4fhee</task-id>
<tool-use-id>toolu_018E1XLj3j3MgVojeQaoNSD8</tool-use-id>
<output-file>C:\Users\regis\AppData\Local\Temp\claude\3935ac30e4bacee9\6968bd0f-3dc1-4f83-9fbb-e5bbccf1be81\tasks\bfgg4fhee.output</output-file>
<status>completed</status>
<summary>Background command "Wait for Unity build result in Editor log" completed (exit code 0)</summary>
</task-notification>

## 23:19 · witchery · relácia 6968bd0f

<pasted_content id="3e1a">
Odovzdávací balík pre tím robíme ešte dnes. Postupuj v tomto poradí, každý bod samostatný commit, push na konci po mojom súhlase.

0. Prototyp: v Docs/v070/prototyp/ som pridala prototyp.html (samostatný klikací prototyp, otvára sa dvojklikom v prehliadači) a aktualizovala README.md a Prototyp.dc.html (neutrálny debrief, odtlačky podľa R32). Design plátno zdieľať nebudeme: všade, kde by bol odkaz naň, uveď Docs/v070/prototyp/prototyp.html s vetou „otvor dvojklikom v prehliadači“. Tieto súbory commitni ako prvé.

1. Rozhodnutia (rozhodnutia.md):
   - O8: zastarané prípady (TC-M08-01 až 08, TC-T01-01, TC-IZBA-04, TC-M15-02, TC-TRÉNING-01) označ ako zrušené s odkazom na príslušné R, nemaž ich. O8 uzavri.
   - O3: koncept architektúry v0.7.0 v TDD pripravuješ ty ako [Návrh], programátor ho skontroluje a zodpovedá za obsah. Zapíš ako R, O3 uzavri.

2. TDD (Docs/TDD.md): nová časť „Architektúra v0.7.0 [Návrh]“:
   - prehľad komponentov a súborov, ktoré v0.7.0 zmenila alebo pridala (telefón, zámka a PIN, banner, lišta, časová os, HUD, debrief, notebook),
   - časová os scenára (kedy beží, ako sa plánujú a rušia udalosti),
   - rozšírenie schémy stopa-actions-v1 (všetky nové voliteľné polia s príkladom z m08.json),
   - akcia message: rozpoznanie kódu, onMatch/onPartial/onOther, bodovanie 2.1,
   - návod „Ako pridať nový scenár s vlastnou odpoveďou“ v krokoch,
   - čo sa neukladá a neexportuje (text žiaka, M04),
   - rozdiely medzi platformami (odkaz na §13 v spec),
   - známe riziká a otvorené body (WebGL textové pole, Android, dočasná grafika).
   Píš iba to, čo je v kóde, ostatné označ [Návrh] alebo [Predpoklad].

3. README.md: pridaj iba sekciu „Ako spustiť v0.7.0“ (vetva feature/v070-zivy-telefon, Unity 6000.3.29f1, git lfs pull, scéna Main.unity, Windows build z GitHub Release, klikací prototyp Docs/v070/prototyp/prototyp.html, podklady v Docs/v070/). Inak README nemeň.

4. Docs/v070/odovzdanie-timu.md: rozcestník pre tím:
   - čo je vo v0.7.0 nové a prečo (princípy 1–6, stručne),
   - kde čo nájdu (klikací prototyp, plán, spec, tikety, mockupy, rozhodnutia R17 a ďalšie, TDD, testovacie prípady, handoff),
   - úlohy podľa rolí s termínom pred ukážkou 21. 12.:
     • programátor: kontrola TDD, WebGL build a textové pole na mobile (piatok), Android APK, code review vetvy pred PR,
     • grafik: pohľadnica (predná a zadná strana) a odtlačky na displeji ako náhrada dočasných súborov, presné cesty, názvy, rozmery a formát,
     • tester: TC-V07-01 až 18 a TC-PIN-01 až 04 na Windows builde, protokol do Docs/testovanie/protokoly/, chyby podľa šablóny bug,
     • PM: test s deťmi (TC-PIN-04), rozhodnutie o PR do main.
   - ako hlásiť chyby a pripomienky.

5. Windows build ako GitHub pre-release:
   - zabaľ Unity/Builds/Windows-v070/ do STOPA-v0.7.0-telefon-rc1-windows.zip (bez StopaPrivate, over),
   - priprav príkaz na vytvorenie pre-release v0.7.0-telefon-rc1 z vetvy feature/v070-zivy-telefon s týmto zip-om a krátkym popisom (čo je nové, ako spustiť, známe obmedzenia, odkaz na odovzdanie-timu.md a na prototyp.html),
   - tag aj release vytvor až po mojom súhlase.

6. Na konci mi do chatu (nie do repa) napíš návrh krátkej správy pre tím: čo je hotové, kde to nájdu, čo od koho čakám a do kedy.

Ukáž git status a zoznam commitov, potom čakaj na môj súhlas s pushom a releasom.
</pasted_content id="3e1a">

## 23:27 · witchery · relácia 6968bd0f

<pasted_content id="3e1a">
Rozhodnutia PM:
- antiAliasing: možnosť b. QualitySettings.asset vráť (git restore), zostav Windows build znova a zabaľ nový zip rovnako ako predtým (bez StopaPrivate a BurstDebugInformation_DoNotShip). Over, že po builde QualitySettings.asset v git status nie je.
- O9: oprav tabuľku v Docs/v070/prototyp/README.md podľa R32 (odtlačky jemne viditeľné vždy, pri lampe zreteľné). O9 uzavri.
- Do tikety.md doplň úlohu pre v0.8.0: zovšeobecniť živý telefón (ChatThreads, SubmitComposer, načítanie scenára), aby nový scenár s vlastnou odpoveďou nepotreboval zmenu v C#. Odkáž na ňu v TDD §10 pri kroku 5.
- Commitni aj Docs/ai-prompty/2026-12-13-claude-code.md.

Potom ukáž git status a zoznam commitov. Push a pre-release v0.7.0-telefon-rc1 s novým zip-om schvaľujem, ak git status ukáže iba manifest.json a packages-lock.json.
</pasted_content id="3e1a">
