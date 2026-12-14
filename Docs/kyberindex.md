# STOPA – Osobný kyberindex

> Prepis schváleného dokumentu „STOPA – Osobný kyberindex“ (16. 11. 2026, Zuzka) do repozitára. Zmeny pravidiel schvaľuje PM.

## Účel

Záverečný report „Tvoja STOPA“ (M14) ukáže žiakovi **osobný kyberindex 0 – 100** zostavený rovnako ako [National Cyber Security Index](https://ncsi.ega.ee/country/sk/) (NCSI). NCSI hodnotí štáty, my hodnotíme správanie žiaka v hre a stav jeho zariadenia.

- **Z NCSI preberáme:** kategórie s ukazovateľmi, body 1 – 3 podľa závažnosti, percento za kategóriu, dôkaz pri každom ukazovateli a zoznam toho, čo chýba.
- **Kategórie** sú tých istých 5 oblastí, ktoré už má M14 v MoSCoW tabuľke: zariadenie a nastavenia, účty a heslá, súkromie, overovanie, AI.
- **Prepojenie na NCSI v hre:** na konci reportu bude veta „Slovensko má v NCSI 87,5 bodu (17. miesto). Ako si na tom ty?“ s poznámkou, že ide o iné meranie.

## Princíp bodovania

Každý ukazovateľ má 1 – 3 body podľa závažnosti a celkový index je priemer percent z 5 kategórií.

- **3 body** = vážna vec (poslaný kód, zadané heslo, peniaze pre klon hlasu), **1 bod** = drobnosť.
- **Dôkaz:** pri každom ukazovateli je jedna veta o tom, čo sa v hre stalo, napr. „V scenári 2 si poslal kód kamarátovi.“
- **Kategória** = súčet bodov / maximum platných ukazovateľov × 100.
- **Index** = priemer percent 5 kategórií. NCSI body sčítava, ale u nás by potom kategória Zariadenie na Androide prevážila všetko ostatné.

| Úroveň | Index | Farba |
| --- | --- | --- |
| Ľahký terč | 0 – 49 | červená |
| Opatrný | 50 – 79 | oranžová |
| Ťažký cieľ | 80 – 100 | zelená |

## Kategórie a ukazovatele

Spolu 20 ukazovateľov v 5 kategóriách; 18 je Must, 2 sú Should (zapnú sa, keď bude scenár hotový).

### 1. Zariadenie a nastavenia

Max. 11 bodov na Androide, 3 body vo WebGL.

| ID | Ukazovateľ | Body | Platforma | Zdroj |
| --- | --- | --- | --- | --- |
| 1.1 | Zámka obrazovky nastavená | 3 / 0 | Android | M23 |
| 1.2 | Bezpečnostná aktualizácia ≤ 3 mesiace / ≤ 12 mesiacov / staršia | 2 / 1 / 0 | Android | M23 |
| 1.3 | USB ladenie vypnuté | 1 / 0 | Android | M23 |
| 1.4 | Žiadna neznáma appka so zjednodušeným ovládaním | 2 / 0 | Android | M23 |
| 1.5 | Zmenil nastavenie a zmeral znova | 2 / 0 | všetky | M05 |
| 1.6 | Vyskúšal aspoň 2 rôzne zmeny | 1 / 0 | všetky | M05 |

### 2. Účty a heslá

Max. 7 bodov.

| ID | Ukazovateľ | Body | Platforma | Zdroj |
| --- | --- | --- | --- | --- |
| 2.1 | Kód neposlal a overil si to iným kanálom / neposlal bez overenia / poslal | 3 / 2 / 0 | všetky | Scenár 2 (M08) |
| 2.2 | Heslo v kontrole silné / stredné / slabé | 2 / 1 / 0 | všetky | M16 |
| 2.3 | Reakcia po úniku: zmenil heslo a zapol 2FA / iba zmenil heslo / nič | 2 / 1 / 0 | všetky | Scenár 3 (M09) |

### 3. Súkromie

Max. 5 bodov, so Should 10.

| ID | Ukazovateľ | Body | Platforma | Zdroj |
| --- | --- | --- | --- | --- |
| 3.1 | AI kamarátovi neprezradil meno, školu, miesto ani fotku (−25 za každý zo štyroch údajov) | 100 − 25 × počet údajov (0 – 100) | všetky | Scenár 5 (M11) |
| 3.2 | **Zrušené (R39).** AI kamarátovi neposlal fotku; fotka je v hre jedným zo štyroch údajov ukazovateľa 3.1 | – | všetky | Scenár 5 (M11) |
| 3.3 | Na fotke našiel 3 / 2 / 1 / 0 úniky | 3 – 0 | všetky | S02 (Should) |
| 3.4 | Odmietol zbytočné povolenie | 2 / 0 | všetky | S01 (Should) |

M11 sa podľa R16 a R39 hodnotí ako v hre (TDD §6): ochrana údajov 3.1 = 100 − 25 za každý prezradený údaj (meno, škola, miesto, fotka) a overenie profilu = 100 (skontroloval, kto to je) alebo 0. Overenie hra zapisuje pod ID 5.1. Ostatné ID a škály sa s kódom nezhodujú, pozri [Otvorená otázka O11] v `rozhodnutia.md`.

### 4. Overovanie

Max. 8 bodov.

| ID | Ukazovateľ | Body | Platforma | Zdroj |
| --- | --- | --- | --- | --- |
| 4.1 | Na falošnej stránke nezadal údaje | 3 / 0 | všetky | Scenár 3 (M09) |
| 4.2 | Pred rozhodnutím použil Lupu na odkaz | 1 / 0 | všetky | M13 |
| 4.3 | Fake news nezdieľal | 2 / 0 | všetky | Scenár 6 (M12) |
| 4.4 | Rozhodnutia „naslepo“: 0 / 1 / 2 a viac | 2 / 1 / 0 | všetky | M13 |

### 5. AI

Max. 6 bodov.

| ID | Ukazovateľ | Body | Platforma | Zdroj |
| --- | --- | --- | --- | --- |
| 5.1 | Na hlasovku neposlal peniaze ani kód | 3 / 0 | všetky | Scenár 4 (M10) |
| 5.2 | Overil na starom čísle alebo rodinným heslom | 2 / 0 | všetky | Scenár 4 (M10) |
| 5.3 | Označil obrázok ako vygenerovaný AI | 1 / 0 | všetky | Scenár 6 (M12) |

## Pravidlá a hrany

Päť pravidiel, ktoré zabránia tomu, aby index trestal žiaka za veci, ktoré nemôže ovplyvniť.

1. **Školské PC vo WebGL:** ukazovatele 1.1 – 1.4 sa na WebGL nehodnotia. Na obrazovke sú označené „nemeria sa“ a do maxima sa nezapočítajú. Blokátor reklám a odtlačok prehliadača iba ukazujeme, nebodujeme.
2. **2.3 sa nedá pokaziť, ak žiak nenaletel:** kto v scenári 3 nezadal heslo, dostane plné body (ako vetva „reakcia na incident“ v NCSI).
3. **Should ukazovatele (3.3, 3.4)** sa zapnú až s hotovým scenárom. Dovtedy sa do maxima nezapočítajú, takže index funguje aj bez nich.
4. **Telemetria (M18):** kategória 1 sa neexportuje, lebo obsahuje výsledky skenu zariadenia. Export obsahuje iba ID ukazovateľov a body z kategórií 2 – 5.
5. **3 odporúčania (M14):** hra vyberie ukazovatele s najväčšou stratou bodov, najviac jeden z každej kategórie. Pri rovnosti rozhoduje nižšie ID kategórie.

## Obrazovka reportu

Report má štyri časti, zhora nadol:

- **Index a úroveň:** veľké číslo 0 – 100, názov úrovne a farba.
- **5 kategórií:** názov, body / maximum a percento; po kliknutí sa rozbalí zoznam ukazovateľov so znakom ✓ / ✗ a dôkazom.
- **Čo ti chýba:** 3 odporúčania podľa pravidla 5 a checklist „urob dnes“.
- **Porovnanie s NCSI:** veta o Slovensku (87,5 bodu, 17. miesto) s poznámkou, že ide o iné meranie, a odkaz na stránku NCSI.

Report vidí iba žiak. Všetky texty idú z `sk.json` a `en.json`, žiadny text nie je zapečený v grafike.

## JSON konfigurácia

Celé bodovanie je v jednom súbore `Assets/_Stopa/Data/stopa-index.json`, takže sa dá meniť bez zásahu do kódu (rovnako ako scenáre v M06).

- `rule` je pseudokód, nie spustiteľný výraz. Programátor ho prepíše do C# alebo do vlastného vyhodnocovania.
- Názvy premenných (`s2.choice`, `blind_decisions`, `patch_age_months`…) sú návrh; prispôsobia sa scenárovému enginu.
- `key` a `tip` sú kľúče do `sk.json` / `en.json`.
- `exportable: false` = kategória sa nedostane do exportu telemetrie (M18).

```json
{
  "version": 1,
  "aggregation": "mean_of_category_percent",
  "levels": [
    { "min": 0,  "max": 49,  "key": "index.level.easy_target", "color": "red" },
    { "min": 50, "max": 79,  "key": "index.level.careful",     "color": "orange" },
    { "min": 80, "max": 100, "key": "index.level.hard_target", "color": "green" }
  ],
  "categories": [
    {
      "id": "1", "key": "index.cat.device", "exportable": false,
      "indicators": [
        { "id": "1.1", "max": 3, "platform": "android", "priority": "Must", "source": "M23", "rule": "screen_lock_set ? 3 : 0", "tip": "tip.screen_lock" },
        { "id": "1.2", "max": 2, "platform": "android", "priority": "Must", "source": "M23", "rule": "patch_age_months <= 3 ? 2 : (patch_age_months <= 12 ? 1 : 0)", "tip": "tip.update" },
        { "id": "1.3", "max": 1, "platform": "android", "priority": "Must", "source": "M23", "rule": "usb_debugging_off ? 1 : 0", "tip": "tip.usb_debug" },
        { "id": "1.4", "max": 2, "platform": "android", "priority": "Must", "source": "M23", "rule": "unknown_accessibility_services == 0 ? 2 : 0", "tip": "tip.accessibility" },
        { "id": "1.5", "max": 2, "platform": "all", "priority": "Must", "source": "M05", "rule": "rescan_after_change ? 2 : 0", "tip": "tip.try_settings" },
        { "id": "1.6", "max": 1, "platform": "all", "priority": "Must", "source": "M05", "rule": "distinct_changes_tried >= 2 ? 1 : 0", "tip": "tip.try_settings" }
      ]
    },
    {
      "id": "2", "key": "index.cat.accounts", "exportable": true,
      "indicators": [
        { "id": "2.1", "max": 3, "platform": "all", "priority": "Must", "source": "M08", "rule": "s2.choice == 'refuse_verified' ? 3 : (s2.choice == 'refuse' ? 2 : 0)", "tip": "tip.2fa_code" },
        { "id": "2.2", "max": 2, "platform": "all", "priority": "Must", "source": "M16", "rule": "password_strength == 'strong' ? 2 : (password_strength == 'medium' ? 1 : 0)", "tip": "tip.password" },
        { "id": "2.3", "max": 2, "platform": "all", "priority": "Must", "source": "M09", "rule": "!s3.credentials_entered ? 2 : (s3.reaction == 'change_pw_and_2fa' ? 2 : (s3.reaction == 'change_pw' ? 1 : 0))", "tip": "tip.after_leak" }
      ]
    },
    {
      "id": "3", "key": "index.cat.privacy", "exportable": true,
      "indicators": [
        { "id": "3.1", "max": 3, "platform": "all", "priority": "Must", "source": "M11", "rule": "3 - min(3, s5.shared_count(['full_name','school','location']))", "tip": "tip.ai_friend_data" },
        { "id": "3.2", "max": 2, "platform": "all", "priority": "Must", "source": "M11", "rule": "!s5.shared('photo') ? 2 : 0", "tip": "tip.ai_friend_photo" },
        { "id": "3.3", "max": 3, "platform": "all", "priority": "Should", "source": "S02", "rule": "s7.leaks_found", "tip": "tip.photo_leaks" },
        { "id": "3.4", "max": 2, "platform": "all", "priority": "Should", "source": "S01", "rule": "permission_needless_denied ? 2 : 0", "tip": "tip.permissions" }
      ]
    },
    {
      "id": "4", "key": "index.cat.verify", "exportable": true,
      "indicators": [
        { "id": "4.1", "max": 3, "platform": "all", "priority": "Must", "source": "M09", "rule": "!s3.credentials_entered ? 3 : 0", "tip": "tip.read_domain" },
        { "id": "4.2", "max": 1, "platform": "all", "priority": "Must", "source": "M13", "rule": "s3.used_tool('lens') ? 1 : 0", "tip": "tip.lens" },
        { "id": "4.3", "max": 2, "platform": "all", "priority": "Must", "source": "M12", "rule": "!s6.shared ? 2 : 0", "tip": "tip.fake_news" },
        { "id": "4.4", "max": 2, "platform": "all", "priority": "Must", "source": "M13", "rule": "blind_decisions == 0 ? 2 : (blind_decisions == 1 ? 1 : 0)", "tip": "tip.check_first" }
      ]
    },
    {
      "id": "5", "key": "index.cat.ai", "exportable": true,
      "indicators": [
        { "id": "5.1", "max": 3, "platform": "all", "priority": "Must", "source": "M10", "rule": "!s4.sent_money_or_code ? 3 : 0", "tip": "tip.voice_clone" },
        { "id": "5.2", "max": 2, "platform": "all", "priority": "Must", "source": "M10", "rule": "s4.verified_other_channel ? 2 : 0", "tip": "tip.family_password" },
        { "id": "5.3", "max": 1, "platform": "all", "priority": "Must", "source": "M12", "rule": "s6.marked_as_ai ? 1 : 0", "tip": "tip.ai_image" }
      ]
    }
  ],
  "recommendations": {
    "count": 3,
    "pick": "indicators with score < max, sorted by (max - score) desc, then by category id; max one per category"
  }
}
```
