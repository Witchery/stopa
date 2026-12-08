# ADD – Art Design Document: STOPA

**Verzia:** 0.2 (návrh) · **Dátum:** 24. 11. 2026 · **Autor:** Alex

**STOPA-04** · návrh na piatok 27. 11. 2026 · 4 h. **STOPA-05** · exporty do nedele 6. 12. 2026 · 4 h.

Wireframe vychádza zo schváleného prototypového scenára **M08 – Kód od kamaráta** a jeho textov v SK/EN. Scenár odlišuje konverzáciu v chatovej appke od SMS na známom čísle. [Rozhodnutie o M08](AI-Development-Log.md#záznamy) · [texty SK](../Unity/Assets/_Stopa/Localization/sk.json) · [texty EN](../Unity/Assets/_Stopa/Localization/en.json)

## 1. Vizuálny štýl
Plochá 2D grafika, svetlý displej, tmavý rám a jednoduché geometrické ikony. Na domovskej ploche jemný motív prerušených kružníc. V chate čisté pozadie, aby vynikli správy a rozhodnutia. Chat má fialový podpis, SMS petrolejový. Kanál vždy označuje aj názov a ikona.

## 2. Moodboard a inšpirácie
Tatry po zotmení, teplé svetlo v izbe a tmavé obrazovky. Ilustrácie prípadov používajú štýl filmového komiksu, ostré siluety a farebné svetlo podľa druhu dôkazu.

## 3. Farebná paleta
| Názov | HEX | Použitie |
|---|---|---|
| Rám a hlavný text | `#19182B` | Rám, nadpisy, telo správ a popisy ikon |
| Vedľajší text | `#56536C` | Čas, podtitulok a metadáta |
| Papier | `#F5F3FA` | Domovská plocha, vonkajšie pozadie telefónu |
| Displej | `#FFFFFF` | Chat, SMS a biele symboly na tmavých ikonách |
| Prijatá správa | `#ECEAF2` | Ľavá bublina s hlavným textom |
| Odoslaná správa | `#E8E0FF` | Pravá bublina s hlavným textom |
| Chat a fokus | `#552CC9` | Ikona Snapchate, obrys fokusu na svetlých plochách |
| SMS | `#12685D` | Ikona a označenie kanála Správy |
| Výstraha | `#8D351C` na `#FFEEE3` | Výstražný text s ikonou v príslušnom stave scenára |

Kontrast navrhnutých párov: text na bielej **17,40 : 1**, vedľajší text na papieri **6,70 : 1**, text v bublinách **14,60 : 1** a **13,70 : 1**, biela na fialovej **8,11 : 1**, biela na petrolejovej **6,64 : 1**, výstražný text **6,99 : 1**. Pri voľbách rovnaká vizuálna váha. Pre hover jemná levanduľová výplň `#F5F3FA`, pre stlačenie `#E8E0FF`, pre fokus viditeľný fialový obrys.

## 4. Typografia
| Font / rez | Veľkosť / riadok | Použitie |
|---|---:|---|
| Inter SemiBold 600 | 64 / 76 | Názov obrazovky |
| Inter SemiBold 600 | 52 / 64 | Meno kontaktu |
| Inter Regular 400 | 48 / 64 | Text správy |
| Inter SemiBold 600 | 46 / 60 | Text rozhodnutí a overenia |
| Inter SemiBold 600 | 42 / 54 | Názvy appiek |
| Inter Regular 400 | 36 / 48 | Čas a podtitulok kanála |

Hodnoty sú jednotky návrhu pri 1080 × 1920. Pri zobrazení v šírke 360 px vychádza text správy na 16 px. Pre TextMesh Pro použiť statické rezy Regular a SemiBold. Pri importe zaregistrovať font v `Grafika-zdroje/LICENSES.md`, priložiť jeho licenciu a overiť glyfy oboch JSON-ov vrátane `ľ ĺ ŕ ô ť ď ň ä „ “ …`. [Oficiálny zdroj fontu Inter](https://github.com/rsms/inter) · [SIL Open Font License 1.1](https://github.com/rsms/inter/blob/master/LICENSE.txt)

## 5. Postavy
Dominik sa ozýva v chate a cez SMS. Kika má syntetickú hlasovku na neznámom čísle. AI profil používa farebný avatar a bubliny chatu. Postava v tréningu s heslom má kapucňu a animované ruky pri klávesnici.

## 6. Prostredie a grafické prvky

### Titulná obrazovka a rozhrania

Titulná obrazovka používa filmový záber izby s dažďom a svetlom z lampy. Pokojná tmavá plocha vľavo ponechá priestor pre názov a voľby. Pohyb obrazu je jemne viazaný na kurzor. Ovládanie v izbe, domovské plochy, pauza, prípady a výsledok zdieľajú nočnú modrozelenú paletu, tenké obrysy a jednotné ikony. Svetlé obrazovky chatu a tréningu držia kontrast v dlhších správach.

### Úvod, telefón a notebook · 30. 11. 2026

Zimné Tatry pri súmraku tvoria tapetu hlavného menu, telefónu a notebooku. Kompozícia má vľavo tmavú plochu pre menu a vpravo nasvietené vrcholy. Unity vypĺňa dostupný priestor orezom podľa pomeru strán. Finálny export je `Unity/Assets/_Stopa/Art/ui_tatra_twilight.jpg` (1672 × 941).

Telefón má kovový rám so zaoblenými rohmi, výrez kamery, stavový riadok, upozornenie na Dominikovu správu a päť appiek v spodnej lište. Chat sa v oboch jazykoch volá **Snapchat**. Notebook používa vlastnú tmavú pracovnú plochu STOPA s panelom úloh, ponukou Štart a oknami. Na titulnú aj pauzovú obrazovku sa lokalizované texty dosadzujú v Unity.

### Prípady a kyberindex · 2. 12. 2026

Zoznam prípadov spája štyri ilustrované karty na pozadí `#171323`. Telefón zobrazuje jeden stĺpec, notebook dva. Názvy zostávajú v UI nad tmavým prekrytím. Každý prípad má vlastnú farbu, typ dôkazu a rozpoznateľný motív.

| Prípad | Akcent | Dôkaz v hre |
|---|---|---|
| Foto klub | `#FFA9BB` | Adresný riadok a animovaná lupa |
| Hlasovka | `#98E7EA` | Zvuková vlna, kurzor prehrávania a titulky |
| AI chat | `#CEBAFF` | Profil a dve strany konverzácie |
| Fotochat | `#FFE0A0` | Zasnežené ihrisko a oznam školy |

Výsledok používa animovaný odznak, pohyb predmetu z prípadu a krátku vetu s dôsledkom. Kyberindex ukáže farebné pruhy kategórií spolu s číselným skóre, aby bol čitateľný aj bez rozlišovania farieb.

Štyri autorské ilustrácie sú v `Unity/Assets/_Stopa/Resources/StopaCases/case-art.png`. Pokyn pre ImageGen žiadal mriežku 2 × 2 bez textu. Motívy boli znak školského fotoklubu s obálkou, telefón s vlnou v daždi, holografický robot s bublinami a letné ihrisko s nemožným snehom.

### STOPA-05 – exporty do Unity

Editovateľné SVG sú v [`Grafika-zdroje/ui/`](../Grafika-zdroje/ui/). Každý asset má vlastný SVG s rovnakým názvom ako príslušné PNG. SVG možno otvoriť v Inkscape alebo importovať do Figmy. PNG a ich Unity `.meta` sú v [`Unity/Assets/_Stopa/Art/`](../Unity/Assets/_Stopa/Art/).

| PNG | Rozmer | Obsah |
|---|---:|---|
| `ui_phone_frame.png` | 1080 × 1920 | Tmavý rám, vonkajšie rohy R96, priehľadný otvor displeja podľa kót nižšie |
| `ui_phone_home_bg.png` | 992 × 1800 | Pozadie displeja s jemným kruhovým motívom, appky sa skladajú v Unity |
| `ui_icon_chat.png` | 256 × 256 | Fialová dlaždica, biely prerušený kruh s bodkou pri otvore |
| `ui_icon_sms.png` | 256 × 256 | Petrolejová dlaždica, biela obálka |
| `ui_icon_settings.png` | 256 × 256 | Svetlosivá dlaždica, tmavé ozubené koleso (tretia ikona) |
| `ui_bubble_incoming.png` | 144 × 144 | Prijatá správa, R32, bez chvostíka, 9-slice |
| `ui_bubble_outgoing.png` | 144 × 144 | Odoslaná správa, R32, bez chvostíka, 9-slice |

- PNG v sRGB. Rám, ikony a bubliny s alfa kanálom, pozadie môže byť nepriehľadné. Ikony majú rovnaký tvar dlaždice (R56) a približne 136 × 136 px plochu symbolu uprostred.
- Texty, čas, mená, čísla, odznaky a voľby vykresľuje Unity. Lokalizované texty číta zo `sk.json` a `en.json`.
- Import v `.meta` je `Sprite (2D and UI)`, `Sprite Mode: Single`, `Mesh Type: Full Rect`, `Pixels Per Unit: 100`. Bubliny majú `L/R/T/B: 36 px`. V uGUI nastaviť pri bublinách `Image Type: Sliced`, `Fill Center` zapnutý a `Pixels Per Unit Multiplier: 1`. Rám položiť navrch a vypnúť jeho `Raycast Target`, aby prepustil kliky k appkám. Pri zmene zobrazenej veľkosti škálovať celý telefón spolu s obsahom. [Unity uGUI Image](https://docs.unity3d.com/Packages/com.unity.ugui@2.0/manual/script-Image.html)
- Lokálne overené: rozmery, alfa kanál, prekrytie rámu a pozadia, 9-slice pri zmene šírky a výšky. Unity import a kontrola v builde zostávajú na integráciu. PNG pridať spolu s `.meta` cez GitHub Desktop (Git LFS).

## 7. UI

### STOPA-04 – názov chatovej appky

**Snapchat**. Názov je rovnaký v slovenčine aj angličtine. Používa sa v appke, správach, oznámeniach aj dialógoch.

### STOPA-04 – wireframe telefónu a chatu

**Návrh pre Matúša:** simulovaný telefón **1080 × 1920 na výšku (9 : 16), vrátane rámu**. Otvor displeja `x: 44, y: 60, š: 992, v: 1800, R64`. Súradnice v tabuľke merané od ľavého horného rohu telefónu. Na Androide telefón umiestniť do bezpečnej oblasti displeja. Vo WebGL vycentrovať celý telefón a zachovať pomer strán aj v širokom okne. Referenciu potvrdiť pred kreslením exportov. Aktuálny `CanvasScaler` v `Main.unity` používa `Constant Pixel Size` a má uloženú referenciu `800 × 600`. [Unity uGUI Canvas Scaler](https://docs.unity3d.com/Packages/com.unity.ugui@2.0/manual/script-CanvasScaler.html)

```text
DOMOV / výber appky                    CHAT / prvá voľba v M08
┌────────────────────────────────┐    ┌────────────────────────────────┐
│ 08:42                          │    │ 08:42                          │
│                                │    │ [Späť]  Dominik                │
│                                │    │         Snapchat               │
│ [  ◌  ]   [  ✉  ]   [  ⚙  ]    │    ├────────────────────────────────┤
│ Snapchat   Správy  Nastavenia  │    │ ╭───────────────────────╮      │
│                                │    │ │ Omylom poslaný kód    │      │
│                                │    │ ╰───────────────────────╯      │
│                                │    │ ╭───────────────────────╮      │
│        (motív pozadia)         │    │ │ Žiadosť o kód z SMS   │      │
│                                │    │ ╰───────────────────────╯      │
│                                │    │      posuvná konverzácia       │
│                                │    ├────────────────────────────────┤
│                                │    │ [ Over iným kanálom          ] │
│                                │    │ [ Poslať kód                 ] │
│                                │    │ [ Odmietnuť / odpoveď        ] │
└────────────────────────────────┘    └────────────────────────────────┘
```

| Časť | Kóty a správanie |
|---|---|
| Spoločný okraj obsahu | `x: 104`, šírka `872`. Stavový riadok `y: 112`, výška `64`. Čas je ilustračný údaj. |
| Domov – ikony | Dlaždice `216 × 216`, `y: 352`, stredy `x: 236 / 540 / 844`. Popis pod ikonou od `y: 592`. Klikateľná je celá plocha ikony aj popisu funkčných appiek. |
| Chat – hlavička | `y: 200`, výška `132`. Samostatný dotykový cieľ Späť, meno a názov kanála. |
| Chat – správy | Posuvná plocha od `y: 364` po 32 px nad voľbami. Bublina max. `704` px široká, vnútorný okraj `40` vodorovne a `28` zvisle. Prijaté vľavo, odoslané vpravo. |
| Chat – voľby | Stĺpec široký `872`, spodná hrana v `y: 1800`. Tlačidlá min. `144` vysoké, medzera `24`. Pri zalomení rastú nahor, konverzácia zostáva posuvná. |

- **Domov → Snapchat → Dominik.** „Späť“ vedie na domovskú plochu telefónu. Ikona Správy odlišuje bežné SMS od Snapchatu. Nastavenia sú návrh tretej ikony. Funkciu v M08 potvrdí tím.
- **Over iným kanálom → Správy → Dominik (mobil).** SMS pohľad využíva rovnaké rozloženie, vlastný názov a ikonu. Po návrate má byť jasné, že hráč je opäť v chate na Snapchate. Použiť už pripravené `tools.other_channel.*`, `contact.dominik.*` a `m08.v.*` podľa scenára.
- V ukážke sú skrátené výplňové texty. Pre Unity použiť `m08.n1.msg1`, `m08.n1.msg2`, `m08.n1.send` a `m08.n1.refuse`. Voľby sa menia podľa uzla scenára.

### Odovzdanie a kontrola

> Ahoj Matúš, sedí ti simulovaný telefón 1080 × 1920 na výšku vrátane rámu? Otvor displeja má 992 × 1800. Rátam s tým, že na Androide aj vo WebGL zachováme celý telefón v pomere 9 : 16. Potvrdíš mi to pred exportom? Ako tretiu ikonu navrhujem Nastavenia. Pasuje ti to do prototypu?

- **STOPA-04:** Matúš potvrdí referenciu a tím vyberie názov a tretiu appku. Alex odovzdá paletu, typografickú stupnicu a oba wireframy.
- **STOPA-05:** Alex odovzdá editovateľný zdroj a PNG. Matúš po importe skontroluje vrstvenie a bubliny, Adam v builde overí SK/EN, krátke aj dlhé správy a voľby, čitateľnosť a dostupnosť ovládania na portrétnom Androide aj širokom WebGL.

## 8. Audio
### Zvukové efekty (SFX)
Tichý tón kliknutia a notifikácie. M10 má tri lokálne nahraté syntetické časti v každom jazyku. Titulky sa prepínajú podľa prehrávanej časti.
### Hudba na pozadí
Prípady využívajú ruchy a zvuky ovládania. Hlasovka sa prehráva samostatne, aby bolo rozumieť slovám.

## 9. Storyboard
| Scenár | Hrubý náčrt scény |
|---|---|
| M08 | Kód putuje cez obrazovku. Podľa voľby ho zastaví štít alebo sa zmení stav účtu. |
| M09 | Školská fotka → prihlasovací panel → zvýraznená adresa → pohyb kľúča pri výsledku. |
| M10 | Vlna a titulky → pôvodný kontakt alebo priama reakcia → štít či uniknutý kód. |
| M11 | Otázka hráča → príchod animovanej bubliny → výsledok zdieľania. |
| M12 | Fotka ihriska → oznam školy → výsledok šírenia príspevku. |

## 10. Grafika po pilotnom testovaní

Súradnice vychádzajú z plochy displeja telefónu 992 × 1800 a obsahu notebookového okna 1680 × 942.

| Obrazovka | Telefón (x, y, šírka, výška) | Notebook (x, y, šírka, výška) |
|---|---|---|
| Karta misie | 60, 746, 872, 349 | 490, 233, 845, 245 na ploche |
| Vstup do reportu | 60, 1260, 872, 127 | Ikona na ploche, panel úloh aj ponuka Štart |
| Pravidlá prípadov | 60, 328, 872, 760 | 60, 185, 1250, 554 |
| Karta neovereného dôkazu alebo rozporu | 60, 764, 872, 404 | 966, 151, 600, 342 |
| Oznam novej správy | 60, 1209, 872, 68 | 966, 470, 600, 56 |
| Prehľad únikov | 1 stĺpec, 872 px, posúvanie | 2 stĺpce, 742 px každý, posúvanie |

Stav misie mení text aj akciu podľa postupu. Dôkazová karta odlišuje bežný krok od upozornenia ikonou, nadpisom a textom. Prehľad únikov má samostatné tvary ikon pre všetkých osem údajov. Prázdny stav používa ilustráciu štítu a počet prezradených údajov.

Vektorové zdroje `ui_icon_report.svg`, `ui_leak_*.svg`, `ui_avatar_niko.svg` a `ui_chat_photo_player.svg` sú v [Grafika-zdroje/ui](../Grafika-zdroje/ui). Unity načíta ich PNG exporty z [StopaUI](../Unity/Assets/_Stopa/Art/Resources/StopaUI). Profil a skúšobná fotka sú pôvodné ilustrácie.
