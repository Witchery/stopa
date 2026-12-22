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
- **V hre (R16, R41):** ukazovateľ má skóre 0 – 100, kategória je priemer vyhodnotených ukazovateľov a index priemer vyhodnotených kategórií (pozri Kategórie a ukazovatele).

| Úroveň | Index | Farba |
| --- | --- | --- |
| Ľahký terč | 0 – 49 | červená |
| Opatrný | 50 – 79 | oranžová |
| Ťažký cieľ | 80 – 100 | zelená |

## Kategórie a ukazovatele

Tabuľky opisujú bodovanie, ktoré je v hre (TDD §6, `StopaPhone.Report.cs`, JSON prípadov; R16, R41). Spolu 10 ukazovateľov v kategóriách 2 až 5. Každý ukazovateľ sa ukladá ako skóre 0 – 100. Scenáre s bodmi 3 / 2 / 0 (alebo 2 / 1 / 0) sa prepočítajú na 100 / 67 / 0. Skóre kategórie je priemer vyhodnotených ukazovateľov, index je priemer vyhodnotených kategórií. Pri opakovaní platí posledný dokončený pokus.

### 1. Zariadenie a nastavenia

V hre sa nehodnotí. Hra nemá žiadny ukazovateľ kategórie 1, kategória sa do indexu nezapočíta a neexportuje sa. Hodnotiť sa začne až po implementácii merania zariadenia vo v0.8.0 (M23, M05; R42).

### 2. Účty a heslá

| ID | Ukazovateľ | Body → skóre | Platforma | Zdroj |
| --- | --- | --- | --- | --- |
| 2.1 | Overovací kód od „kamaráta“: overil iným kanálom a kód neposlal / neposlal bez overenia (odmietol, zablokoval, nahlásil, ignoroval) / poslal | 3 / 2 / 0 → 100 / 67 / 0 | všetky | M08 (`m08.json`) |
| 2.2 | Sila zopakovanej frázy v Hre s heslom: silná / stredná / slabá | 100 / 50 / 0 | všetky | M16 |
| 2.3 | Hlasovka z nového čísla: overil na pôvodnom čísle / bez overenia bez škody / uložil číslo podvodníka | 3 / 2 / 0 → 100 / 67 / 0 | všetky | M10 (`m10.json`) |

### 3. Súkromie

| ID | Ukazovateľ | Body → skóre | Platforma | Zdroj |
| --- | --- | --- | --- | --- |
| 3.1 | AI kamarátovi neprezradil meno, školu, miesto ani fotku (−25 za každý údaj) | 100 − 25 × počet údajov | všetky | M11 |
| 3.2 | Povolenie pre appku: overil, na čo appka povolenie potrebuje, a rozhodol / rozhodol bez overenia / povolil zbytočný prístup ku kontaktom | 2 / 1 / 0 → 100 / 67 / 0 | všetky | S01 (`s01.json`) |
| 3.3 | Poloha vo fotke: skontroloval detaily a poslal bezpečne / bez kontroly bez škody / poslal originál s GPS | 3 / 2 / 0 → 100 / 67 / 0 | všetky | S02 (`s02.json`) |

### 4. Overovanie

| ID | Ukazovateľ | Body → skóre | Platforma | Zdroj |
| --- | --- | --- | --- | --- |
| 4.1 | Falošné prihlásenie do galérie: skontroloval adresu / bez kontroly bez škody / prihlásil sa na podvrh | 3 / 2 / 0 → 100 / 67 / 0 | všetky | M09 (`m09.json`) |
| 4.2 | Lupa na odkaz: podiel správne rozpoznaných zo 4 odkazov | 25 za odkaz, 0 – 100 | všetky | M13 |

### 5. AI

| ID | Ukazovateľ | Body → skóre | Platforma | Zdroj |
| --- | --- | --- | --- | --- |
| 5.1 | AI profil: overil, kto naozaj píše / neoveril | 100 / 0 | všetky | M11 |
| 5.2 | Školský oznam s AI fotkou: overil v oficiálnom ozname / bez overenia bez škody / preposlal falošný | 3 / 2 / 0 → 100 / 67 / 0 | všetky | M12 (`m12.json`) |

### Ukazovatele z pôvodného návrhu, ktoré hra nehodnotí

Pôvodný návrh zo 16. 11. 2026 mal 20 ukazovateľov. Hra nehodnotí: 1.1 – 1.4 (sken Androidu, M23), 1.5 – 1.6 (M05), pôvodné 2.3 (reakcia po úniku, M09), 3.2 (fotka, je súčasťou 3.1), 4.3 (fake news, M12 je teraz 5.2), 4.4 (rozhodnutia naslepo), 5.3 (AI obrázok). Pôvodné 3.4 (S01) je teraz 3.2, pôvodné 5.1 a 5.2 (M10) sú teraz 2.3, pôvodné 4.2 (použil Lupu) je teraz podiel správnych odpovedí (R41).

## Pravidlá a hrany

Päť pravidiel, ktoré zabránia tomu, aby index trestal žiaka za veci, ktoré nemôže ovplyvniť.

1. **[Neplatí v hre, R41: kategória 1 sa nehodnotí]** **Školské PC vo WebGL:** ukazovatele 1.1 – 1.4 sa na WebGL nehodnotia. Na obrazovke sú označené „nemeria sa“ a do maxima sa nezapočítajú. Blokátor reklám a odtlačok prehliadača iba ukazujeme, nebodujeme.
2. **[Neplatí v hre, R41: ukazovateľ reakcie po úniku hra nemá]** **2.3 sa nedá pokaziť, ak žiak nenaletel:** kto v scenári 3 nezadal heslo, dostane plné body (ako vetva „reakcia na incident“ v NCSI).
3. **[Neplatí v hre, R41: S01 a S02 sú hotové a hodnotia sa ako 3.2 a 3.3]** **Should ukazovatele (3.3, 3.4)** sa zapnú až s hotovým scenárom. Dovtedy sa do maxima nezapočítajú, takže index funguje aj bez nich.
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

**[Návrh, neimplementované – R41]** Súbor `stopa-index.json` v hre nie je; bodovanie je v JSON scenárov a prípadov a v C# (TDD §6). Pôvodný návrh: celé bodovanie je v jednom súbore `Assets/_Stopa/Data/stopa-index.json`, takže sa dá meniť bez zásahu do kódu (rovnako ako scenáre v M06).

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
