# STOPA v0.7.0 – rozcestník pre tím

Stav 13. 12. 2026. Kód je na vetve `feature/v070-zivy-telefon`, v `main` ešte nie je. Hotová hra pre Windows je pre-release `v0.7.0-telefon-rc1` na GitHube. Ukážka vyučujúcemu je 21. 12. 2026.

## Čo je nové a prečo

Hra sa už nehrá ako kvíz. Žiak dostane do rúk telefón staršieho brata Tomáša a koná v ňom ako na skutočnom Androide. Vychádza to zo 6 záväzných princípov hrania (detail v `Docs/GDD.md`):

1. Žiak koná v telefóne: píše vlastnú odpoveď, volá cez Kontakty, blokuje, ignoruje. Hra neponúka navrhované odpovede.
2. Nie každá správa je útok. Mama aj kamaráti píšu bežné správy a opatrnosť sa netrestá.
3. Hra nedáva okamžité ✓ / ✗. Dôsledok príde v príbehu ako ďalšie správy a upozornenia.
4. Vysvetlenie príde až v debriefe na konci rána: Tvoj postup, čo to spôsobilo, čo by ťa ochránilo.
5. Body sa počítajú zo záznamu akcií podľa pravidiel v JSON a Tvoja STOPA ukáže dôkaz.
6. Nič neprezrádza hru. Na telefóne nie sú misie, body ani nápovedy. PIN sa zistí pozorovaním (odtlačky na displeji, pohľadnica na stole), nie z lístka.

Prakticky v0.7.0 pridala:
- zámku s PIN-om, plochu s 8 appkami, odznaky, banner, notifikačnú lištu, „píše…“, animácie a gestá,
- odpoveď vlastným textom v M08,
- celú časovú os M08 v `m08.json` (správy prichádzajú, aj keď je žiak v izbe),
- odomknutie telefónu pozorovaním (lampa, odtlačky, pohľadnica, stmavnutie displeja),
- debrief ako panel nad izbou,
- notebook, ktorý patrí žiakovi: Prípady, Tréning, Tvoja STOPA, Nastavenia.

## Kde čo nájdete

| Čo | Kde |
| --- | --- |
| Klikací prototyp | `Docs/v070/prototyp/prototyp.html`, otvor dvojklikom v prehliadači. Návod je v `README.md` vedľa neho |
| Plán v0.7.0 | `Docs/v070/plan-v070.md` |
| Špecifikácia | `Docs/v070/spec-v070.md` (§13: rozdiely medzi platformami a podklady pre PR) |
| Tikety T01–T11 a ich stav | `Docs/v070/tikety.md` |
| Vzhľad (mockupy) | `Grafika-zdroje/mockupy-v070/` |
| Rozhodnutia | `Docs/rozhodnutia.md`, pre v0.7.0 R17 až R42, otvorené otázky O2, O5, O6 |
| Architektúra v0.7.0 | `Docs/TDD.md` §10 **[Návrh]** |
| Testovacie prípady | `Docs/testovanie/testovacie-pripady.md`: TC-V07-01 až TC-V07-18 a TC-PIN-01 až TC-PIN-04. Prípady označené **Zrušené** sa netestujú (R35) |
| Stav práce, riziká | `Docs/v070/handoff-2026-12-13.md` |
| Ako spustiť | `README.md`, sekcia *Ako spustiť v0.7.0* |

## Kyberindex: čo sa zmenilo (R41, R42)

Bodovanie v hre sa líši od pôvodného návrhu kyberindexu zo 16. 11. 2026. Dokumentácia sa prispôsobila hre (R16). Podrobnosti sú v `Docs/kyberindex.md`, zmena priradenia požiadaviek je v `Docs/MoSCoW.md`, sekcia *Zmeny po odovzdaní*.

| Ukazovateľ | Bolo (návrh 16. 11. 2026) | Je (v hre) | Prípad |
| --- | --- | --- | --- |
| 2.1 | Overovací kód, 3 / 2 / 0 (M08) | Overovací kód, 3 / 2 / 0 → 100 / 67 / 0 | M08 |
| 2.2 | Sila hesla, 2 / 1 / 0 (M16) | Sila zopakovanej frázy, 100 / 50 / 0 | M16 |
| 2.3 | Reakcia po úniku, 2 / 1 / 0 (M09) | Hlasovka z nového čísla, 3 / 2 / 0 | M10 |
| 3.1 | Meno, škola, poloha, −1 b za údaj, 3 – 0 (M11) | Meno, škola, miesto, fotka, 100 − 25 za údaj | M11 |
| 3.2 | Neposlal fotku, 2 / 0 (M11) | Povolenie pre appku, 2 / 1 / 0 | S01 |
| 3.3 | Úniky na fotke, 3 – 0 (S02) | Poloha vo fotke, 3 / 2 / 0 | S02 |
| 3.4 | Zbytočné povolenie, 2 / 0 (S01) | – (je to 3.2) | – |
| 4.1 | Nezadal údaje, 3 / 0 (M09) | Falošné prihlásenie, 3 / 2 / 0 | M09 |
| 4.2 | Použil Lupu, 1 / 0 (M13) | Podiel správnych zo 4 odkazov, 0 – 100 | M13 |
| 4.3 | Fake news, 2 / 0 (M12) | – (M12 je 5.2) | – |
| 4.4 | Rozhodnutia naslepo, 2 / 1 / 0 (M13) | – | – |
| 5.1 | Hlasovka bez peňazí a kódu, 3 / 0 (M10) | Overenie AI profilu, 100 / 0 | M11 |
| 5.2 | Overenie na starom čísle, 2 / 0 (M10) | Školský oznam s AI fotkou, 3 / 2 / 0 | M12 |
| 5.3 | AI obrázok, 1 / 0 (M12) | – | – |
| 1.1 – 1.4 | Sken Androidu (M23) | – | – |
| 1.5 – 1.6 | Pred a po (M05) | – | – |

Body 3 / 2 / 0 hra ukladá ako skóre 100 / 67 / 0. Kategória je priemer jej ukazovateľov, index je priemer kategórií. Kategória 1 (zariadenie a nastavenia) sa hodnotí až po implementácii merania zariadenia vo v0.8.0 (M23, M05).

## Úlohy podľa rolí

Termíny označené **[Návrh]** potvrdí PM. Podľa plánu sa programovanie končí v piatok 18. 12. V sobotu 19. 12. je kontrola, dokumentácia, merge a tag. Kapacita sú 4 h týždenne na člena.

### Programátor (Matúš)

| Úloha | Termín |
| --- | --- |
| Skontrolovať `Docs/TDD.md` §10 voči kódu. Opraviť alebo potvrdiť a odstrániť značku [Návrh] (R36) | **[Návrh]** St 16. 12. |
| Android APK: zostaviť a overiť na zariadení, hlavne dotyk, gestá, lištu a textové pole | **[Návrh]** Pi 18. 12. |
| WebGL build (M02) z Editora (O2) a textové pole na mobile v prehliadači (spec §8) | Pi 18. 12. |
| Code review vetvy `feature/v070-zivy-telefon` pred PR do `main` | So 19. 12. |

### Grafik (Alex)

Dočasné súbory sa nahradia **pod rovnakým názvom a na rovnakom mieste**, aby sa nemusel meniť kód ani `.meta`. Grafiku nahrávaj iba cez GitHub Desktop (Git LFS). Termín: **[Návrh]** Št 17. 12.

| Súbor | Cesta | Dnes | Požiadavky |
| --- | --- | --- | --- |
| Odtlačok prsta na displeji | `Unity/Assets/_Stopa/Art/Resources/StopaUI/ui_pin_smudge.png` | 256 × 208 px, PNG s priehľadnosťou | Mastná šmuha na skle v plnej sile, svetlá na priehľadnom pozadí. Hra ju kreslí na 4 klávesy PIN (1, 9, 0, 4) na ploche 164 × 132 px a sama riadi priehľadnosť (25 %, pri lampe a na stmavnutom displeji 100 %). Zachovať pomer strán 256 : 208 |
| Pohľadnica, predná strana | `Unity/Assets/_Stopa/Art/Resources/StopaRoom/postcard-front.png` | 636 × 456 px, PNG | Obrázok k 16. narodeninám (napr. Svätý Jur). Bez textu, texty sú v `sk.json` a `en.json` (M17). Zachovať pomer strán 636 : 456, väčšie rozlíšenie v rovnakom pomere je v poriadku (napr. 1272 × 912) **[Predpoklad]** |
| Pohľadnica, zadná strana | dnes bez súboru | kreslí ju kód: krémová plocha a texty `live.postcard.wish` a `live.postcard.sign` | **[Návrh]** pozadie zadnej strany bez textu (papier, známka, linky), napr. `Unity/Assets/_Stopa/Art/Resources/StopaRoom/postcard-back.png` v pomere 636 : 456. Napojenie v kóde urobí programátor |

Pri obidvoch zapíš zdroj a licenciu do `Grafika-zdroje/LICENSES.md`.

### Tester (Adam)

| Úloha | Termín |
| --- | --- |
| Na Windows builde `v0.7.0-telefon-rc1` prejsť TC-V07-01 až TC-V07-18 a TC-PIN-01 až TC-PIN-03. TC-PIN-04 meria PM pri teste s deťmi, tester si ho môže vyskúšať nanečisto | **[Návrh]** Pi 18. 12. |
| Protokol do `Docs/testovanie/protokoly/` podľa `_sablona-protokolu.md`, názov napr. `2026-12-18-v070.md` | **[Návrh]** Pi 18. 12. |
| Každú chybu zapísať (pozri nižšie) a po oprave overiť znova | priebežne |

### PM (Zuzka)

| Úloha | Termín |
| --- | --- |
| Test s deťmi podľa TC-PIN-04: čas do odomknutia (cieľ do 3 min, hranica 5 min), lampa, pohľadnica (R34) | **[Návrh]** pred 21. 12. |
| Rozhodnutie o PR `feature/v070-zivy-telefon` → `main`, merge a tag `v0.7.0` | So 19. 12. |

## Ako hlásiť chyby a pripomienky

- **Chyba:** Trello karta v stĺpci Backlog s ID `STOPA-NN` a riadok v tabuľke *Nájdené chyby* v protokole. Šablóna `bug.md` zatiaľ v repozitári nie je (O6), preto do karty napíš:
  - build (napr. `v0.7.0-telefon-rc1`) a platformu,
  - kroky,
  - očakávaný a skutočný výsledok,
  - závažnosť podľa `Docs/testovanie/testovaci-plan.md` (kritická, vysoká, stredná, nízka),
  - snímku obrazovky.
- **Pripomienka k dizajnu alebo textu:** Trello karta s odkazom na tiket (T01–T11) alebo na rozhodnutie (R..). Zmeny rozsahu schvaľuje PM a zapisujú sa do `Docs/rozhodnutia.md`.
- **Otázka k architektúre:** priamo programátorovi, odpoveď sa doplní do `Docs/TDD.md` §10.
