# Notebook ako skutočný počítač – zadanie do ukážky 21. 12. 2026

**Na prezretie otvor `prototyp-notebook.html` dvojklikom v prehliadači.** Nepotrebuje Unity ani internet. Vľavo je obrazovka notebooku, vpravo panel pre tím (v hre nie je). Ukazuje zaznamenané akcie a body a dá sa v ňom prepnúť pravá a falošná verzia M09.

`Prototyp.dc.html` je zdroj prototypu z Design plátna „STOPA – notebook ako skutočný počítač“. Nie je to kód hry a do Unity sa nekopíruje. Záväzné je správanie, vzhľad je orientačný.

## Cieľ

Notebook je žiakov počítač a má vyzerať a správať sa ako skutočný: plocha, panel úloh, Pošta, Prehliadač, oznámenia vpravo dole. Prípady prichádzajú ako bežné e-maily a stránky. Na notebooku nie sú misie, body, otázky „je to podvod?“ ani výber dôkazu (princíp 6 v `CLAUDE.md`).

## Rozsah

| Časť | Do 21. 12. | Priorita |
| --- | --- | --- |
| Plocha, panel úloh, oznámenia, okná Pošta a Prehliadač | áno | P1 |
| M09 Fotky z výletu (ukazovateľ 4.1) | áno | P1 |
| M13 Lupa na odkaz ako 4 e-maily v Pošte (4.2) | áno | P2 |
| S01 Povolenie v Prehliadači (3.2) | iba ak ostane čas | P3 |
| Fotky a Správy: S02, M12, M10, M11 | v0.8.0, dovtedy ostávajú v appke Prípady | – |

## Akcie a body

Bodovanie sa nemení. Nové okná volajú tie isté ID akcií cez `RecordAction`, pravidlá sú v `Resources/StopaCases/*.json`.

| Prípad | Akcia | Čo ju vyvolá v notebooku |
| --- | --- | --- |
| M09 | `open_link` | klik na odkaz v e-maile Foto klubu |
| M09 | `inspect_domain` | myš nad odkazom aspoň 1 s (adresa v stavovom riadku Pošty) alebo klik na zámok v adresnom riadku. Krátky prechod myšou pred klikom sa nepočíta. |
| M09 | `sign_in` | odoslanie prihlasovacieho formulára. Nič sa neodosiela ani neukladá. Falošná verzia ukáže „Nesprávne meno alebo heslo“ a oznámenie o novom prihlásení, pravá verzia galériu. |
| M09 | `close_page` | zavretie karty alebo okna Prehliadača na stránke galérie |
| M09 | `report_invite` | Nahlásiť phishing v Pošte |
| M13 | – | 4 e-maily: Žiacka knižka a Knižnica sú pravé, Herný obchod a Podpora školského účtu podvodné. Pravý: správne = otvoriť odkaz. Podvodný: správne = Nahlásiť alebo Odstrániť bez otvorenia. 25 bodov za správne naložený e-mail. **Treba upraviť M13 v kóde** (dnes je to otázka v Tréningu). |
| S01 | `check_context` | klik na zámok v adresnom riadku, keď čaká okno povolenia |
| S01 | `allow_once`, `deny` | Povoliť pri tejto návšteve, Nikdy nepovoliť |

Na notebooku prehliadač nemôže pýtať prístup ku kontaktom, preto je zbytočné povolenie mikrofón pri rozpise stánkov. Texty S01 v `sk.json` a `en.json` treba upraviť, bodovanie ostáva.

Adresy: pravá galéria `foto.klub.stopa.example`, falošná `foto.klub-stopa.example`. Adresný riadok zvýrazní hlavnú doménu tučne ako skutočné prehliadače. Používať iba domény `.example`.

## Súkromie (záväzné)

Hra žiaka vopred nevaruje, aby nepísal skutočné údaje, lebo práve to sleduje. Preto **nesmie uložiť ani exportovať žiadny text, ktorý žiak napíše** (formulár v M09 a M13, odpoveď v M08, neskôr M11). Ukladá sa iba ID akcie, kategória a body. Heslo sa po odoslaní zahodí. Čo obsahuje anonymný export, sa vysvetlí až pri tlačidle Uložiť v reporte.

## Obrazovka „Skôr ako začneš“ (M04)

Pred prvým spustením hry: nadpis „Správaj sa ako vždy“, veta „V hre budeš používať telefón a notebook. Rob všetko tak, ako keď používaš svoj mobil alebo prehliadač.“, jeden bod „Nič z hry neodchádza na internet.“ a tlačidlo Začať. Žiadne ďalšie rady.

## Assety (Alex)

Finálne exporty do `Unity/Assets/_Stopa/Art/Laptop/`, pracovné súbory do `Grafika-zdroje/notebook/`. Bez značiek a log skutočných firiem, texty nie sú v obrázkoch.

1. Tapeta 1920×1080 PNG, večerná krajina v petrolejovej a jantárovej ako v ADD.
2. Ikony 7 appiek 96×96 PNG: Prehliadač, Pošta, Fotky, Správy, Kôš, Priečinok, Dokument.
3. Ikona Štart 48×48 PNG, neutrálny znak STOPA.
4. Ikony panela 24×24: Wi-Fi, hlasitosť, batéria, zvonček.
5. Fotky z výletu 8× 640×480 JPG: hrad, rieka, autobus, les, vyhliadka, piknik, mapa, západ slnka. Bez tvárí skutočných detí.
6. Avatary odosielateľov 5× 64×64 PNG.

Kým assety nie sú, programátor použije farebné štvorce ako v prototype.

## Hotové, keď

- Notebook sa otvorí na ploche, nie na appke Prípady. Oznámenie o e-maile Foto klubu príde samo a ťuk naň otvorí e-mail.
- M09 sa dá prejsť cez Pošta → Prehliadač a body 4.1 zodpovedajú `m09.json` pre všetky cesty (prihlásil, overil a zavrel, zavrel bez overenia, nahlásil) v pravej aj falošnej verzii.
- M13 dá 25 bodov za každý správne naložený e-mail a výsledok sa ukáže v reporte ako 4.2.
- Žiadny text z formulárov sa neobjaví v `PlayerPrefs`, logu ani exporte.
- SK aj EN texty sú v `sk.json` a `en.json`.
- Funguje vo Windows aj WebGL builde.
