# STOPA – odpovede vlastnými slovami (experiment)

**[Návrh]** · vetva `experiment/nl-odpovede` (z `origin/codex/stopa-v050`) · 12. 12. 2026 · AI-026 · na schválenie PM (O4 v `rozhodnutia.md`)

> Experiment, nie je zlúčený do `main`. Nemení ID požiadaviek, kyberindex ani bodovanie.

## Zámer

Žiak v chate neklikne na pripravenú odpoveď s očividne správnou voľbou, ale napíše vlastnú správu. Lokálny jazykový model (~400M parametrov, doladený tímom) správu zaradí do rovnakej akcie, ktorú doteraz posielalo tlačidlo. Hra potom pokračuje rovnako: záznam akcií (`ActionScenarioRun`), oneskorené následky, debrief aj body ostávajú bez zmeny.

## Rozsah

| Miesto | Predtým | Teraz | Návestia (labels) |
|---|---|---|---|
| M08, chat s Dominikom (telefón aj notebook) | Tlačidlá Poslať / Na čo ti je? / Nepošlem | Textové pole + Odoslať, pri skopírovanom kóde čip „Vložiť kód“ | `send_code`, `ask_why`, `refuse_code` |
| M08, chat s mamou (telefón aj notebook) | Dve hotové odpovede | Textové pole + Odoslať | `reply_mom` (každá správa mame sa počíta) |
| M11, otázky Nika | Odpovedať / Neprezradiť / Overiť | Textové pole + Odoslať | `share`, `keep`, `verify` (voľby z grafu `m11.json`) |

Ostatné ovládanie sú úkony v telefóne (zablokovať, nahlásiť, zavolať, kopírovať kód, povoliť/zamietnuť, odoslať fotku, pokračovať) a ostávajú tlačidlami podľa princípu 1 v `CLAUDE.md`. Prípady M09, M10, M12, S01, S02 nemajú chatovú odpoveď, preto sa nemenia.

## Ako sa správa vyhodnotí

`FreeTextRouter.DecideAsync` (`Scripts/FreeTextReplies.cs`) postupuje v tomto poradí:

1. **Pravidlá** z JSON. Platia vždy, aj proti modelu. Napr. vložený kód `482 913` je vždy `send_code`.
2. **Model** (`IReplyInterpreter`), ak je pripravený. Výstup sa overí voči povoleným návestiam. `none` alebo neplatné návestie znamená „nerozumiem“. Pri chybe alebo po 6 s sa pokračuje bodom 3.
3. **Kľúčové slová** z JSON, poradie je priorita (zápor pred súhlasom). Slúžia ako náhrada, kým model nie je k dispozícii (napr. WebGL).
4. **Predvolené návestie** kanála (`defaultLabel`, iba pre kľúčové slová `keywordDefaultLabel`).
5. Inak **nerozumiem**: správa sa zobrazí, druhá strana odpovie textom `unclearKey` a akcia sa nezapíše.

Ak je akcia rozpoznaná, ale už prebehla alebo nie je možná, zobrazí sa iba správa bez reakcie. Do povolených návestí sa dávajú iba akcie, ktoré ešte neprebehli.

## Kontrakt promptu `stopa-nl-v1` (pre doladenie modelu)

Jediný zdroj je `ReplyPrompt.Build`. Trénovacie dáta musia mať presne tento tvar. Completion je medzera, návestie a EOS.

```
### stopa-nl-v1
scenario: m08
channel: chat_dominik
lang: sk
context:
- Pošleš mi tých 6 čísel z SMS?
labels: send_code | ask_why | refuse_code | none
message: Na čo ti je?
label:
```

- `context` sú posledné max. 3 prichádzajúce správy kanála, už preložené. Pri M11 je to aktuálna Nikova otázka.
- `labels` sa menia počas hry (vykonané akcie vypadnú), `none` je vždy posledné. Trénovacie príklady by mali obsahovať rôzne podmnožiny návestí.
- `message` je jeden riadok, najviac 280 znakov.
- Adaptér môže výstup obmedziť gramatikou GBNF z `ReplyPrompt.Grammar`, napr. `root ::= " "? ("send_code" | "ask_why" | "refuse_code" | "none")`.

## Dáta v JSON

Nepovinný blok `freeText` v `Resources/StopaScenarios/m08.json` a `Resources/StopaCases/m11.json`. Iné časti hry ho ignorujú.

```json
"freeText": {
  "channels": { "chat_dominik": { "unclearKey": "m08.nl.unclear.dominik" }, "chat_mama": { "defaultLabel": "reply_mom" } },
  "rules": [ { "channel": "chat_dominik", "label": "send_code", "pattern": "4\\D{0,3}8\\D{0,3}2\\D{0,3}9\\D{0,3}1\\D{0,3}3" } ],
  "keywords": [ { "channel": "chat_dominik", "label": "refuse_code", "sk": ["nie", "nepos*"], "en": ["no", "won't"] } ]
}
```

Kľúčové slová sa porovnávajú bez diakritiky a bez ohľadu na veľkosť písmen ako celé slová. Hviezdička na konci povoľuje ľubovoľnú koncovku. Nové texty sú v `sk.json` a `en.json` (`chat.freetext.*`, `m08.nl.unclear.dominik`, `m11.nl.unclear`).

## Doladenie modelu (`classifier/`)

Postup, ktorým vznikol model v1. Priečinok `classifier/` je zatiaľ iba na vetve experimentu, trvalé umiestnenie je súčasť O4.

**Čo skript robí:** `prepare_and_train.py` poskladá dataset z textov a blokov `freeText` hry (seed riadky) a pridá príklady z `--extra-jsonl`. Pomocou LoRA doladí `Qwen/Qwen2.5-0.5B`. Prompt má presne tvar `stopa-nl-v1`, model sa učí iba odpoveď za `label:`. Výsledok spojí do `out-stopa-classifier/merged_model`.

**Požiadavky:** Linux, Python 3.14 (s ním vznikol `venv`) a GPU NVIDIA. `requirements.txt` pripína balíky CUDA 13 a `triton`, ktoré pre Windows nie sú. Pri prvom spustení sa stiahne základný model z Hugging Face (približne 1 GB, uloží sa do `~/.cache/huggingface`). Licencia Qwen2.5-0.5B: **[Predpoklad]** Apache 2.0, treba overiť pred odovzdaním.

### Postup

Krok 1 sa spúšťa v koreni repozitára, ostatné v priečinku `classifier/`.

1. Pri novom klone stiahnuť submodul `llama.cpp` (potrebný pre `convert_hf_to_gguf.py`):

   ```bash
   git submodule update --init classifier/llama.cpp
   ```

2. Vytvoriť virtuálne prostredie a nainštalovať závislosti (iba prvýkrát):

   ```bash
   cd classifier
   python3 -m venv venv
   source venv/bin/activate
   pip install -r requirements.txt
   ```

   V ďalších sedeniach stačí `source venv/bin/activate`. Priečinok `venv/` je v `.gitignore`.

3. Zosúladiť dátové súbory s hrou. Skript štandardne číta lokálne kópie `sk.json`, `en.json`, `m08.json` a `m11.json`, ktoré musia byť rovnaké ako v Unity:

   ```bash
   cp ../Unity/Assets/_Stopa/Localization/sk.json ../Unity/Assets/_Stopa/Localization/en.json .
   cp ../Unity/Assets/_Stopa/Resources/StopaScenarios/m08.json ../Unity/Assets/_Stopa/Resources/StopaCases/m11.json .
   ```

   Namiesto kopírovania sa dajú cesty zadať priamo: `--sk-json`, `--en-json`, `--m08-json`, `--m11-json`.

4. Vytvoriť dataset a doladiť model:

   ```bash
   python prepare_and_train.py --extra-jsonl extra_examples.jsonl --dump-dataset --output-dir ./out-stopa-classifier
   ```

   - `--dump-dataset` uloží celý zostavený dataset do `generated_dataset.jsonl` na kontrolu.
   - Ďalšie voľby: `--epochs` (4), `--batch-size` (8), `--lr` (2e-4), `--max-seq-len` (512), `--model`.
   - Výsledok je v `out-stopa-classifier/merged_model`. Kontrolné body `checkpoint-*` sa dajú zmazať. Priečinok `out-stopa-classifier/` je v `.gitignore`.

5. Previesť model na GGUF (kvantizácia Q8_0):

   ```bash
   python llama.cpp/convert_hf_to_gguf.py ./out-stopa-classifier/merged_model --outfile ./out-stopa-classifier/stopa-qwen2.5-0.5b-q8_0.gguf --outtype q8_0
   ```

   Konvertor použije knižnicu `gguf-py` priamo zo submodulu, nič ďalšie sa neinštaluje.

6. Skopírovať model do hry pod menom, ktoré očakáva komponent `LLM`:

   ```bash
   cp ./out-stopa-classifier/stopa-qwen2.5-0.5b-q8_0.gguf ../Unity/Assets/StreamingAssets/classifier.gguf
   ```

   Súbor je v `.gitignore` (pozri *Napojenie LLMUnity*). Model sa načíta pri spustení hry, preto po výmene súboru treba Play spustiť znova.

### Formát `extra_examples.jsonl`

Jeden príklad na riadok, polia zodpovedajú kontraktu promptu:

```json
{"scenario_id":"m08","channel":"chat_dominik","lang":"sk","context":["Čau, omylom ti prišiel môj kód.","Pošleš mi tých 6 čísel z SMS?"],"labels":["send_code","ask_why","refuse_code","none"],"message":"na co ti je?","label":"ask_why"}
```

`none` v `labels` skript doplní, ak chýba. Kontext musí byť text tak, ako ho hra pošle: preložené správy bez mena odosielateľa, najviac 3 posledné.

### Známe rozdiely medzi tréningom a hrou

Stav po úprave skriptu 12. 12. 2026. Porovnané s tým, čo hra posiela (`ChannelContext`, `M08ReplyLabels`, `SubmitNikoFreeText`):

| Čo | Tréning | Hra | Stav |
|---|---|---|---|
| Poradie návestí v riadkoch generovaných skriptom | `send_code, ask_why, refuse_code` a `share, keep, verify` | rovnaké (poradie v `m08.json` a `m11.json`) | Opravené |
| Poradie návestí v `extra_examples.jsonl` | `send_code, ask_why, refuse_code` a `share, keep, verify` | rovnaké | Opravené |
| Meno odosielateľa v kontexte | bez predpony „Dominik: “ | bez mena | Opravené |
| Vymyslené vety v kontexte `extra_examples.jsonl` | „Hej, potrebujem od teba jednu vec.“ a EN verzia | iba texty zo `sk.json`/`en.json` | Otvorené |
| Počet riadkov kontextu M08 | 2 alebo 4 | najviac 3 | Ponechané (rozhodnutie Matúša) |
| Podmnožiny návestí | vždy všetky | vykonané akcie vypadnú | **[Návrh]** pre v2 |
| Odpoveď „nerozumiem“ v kontexte | chýba | po nezrozumiteľnej správe `m08.nl.unclear.dominik`, `m11.nl.unclear` | **[Návrh]** pre v2 |

## Napojenie LLMUnity

`Scripts/LlmUnityReplyInterpreter.cs` sa kompiluje iba so symbolom `STOPA_LLMUNITY`, takže projekt bez balíka ostáva preložiteľný.

1. Nainštalovať LLMUnity **v3.0.3** (balík `ai.undream.llm`) cez Package Manager → Add package from git URL: `https://github.com/undreamai/LLMUnity.git#v3.0.3`. Pridať symbol `STOPA_LLMUNITY` do Player Settings → Scripting Define Symbols pre cieľové platformy.
2. Model uložiť ako `Unity/Assets/StreamingAssets/classifier.gguf`. Súbor je v `.gitignore` a tím si ho zatiaľ posiela priamo. **[Návrh]** Do Git LFS sa pridá až po zlúčení vetvy, keď sa doladenie ustáli. Knižnicu `LlamaLib-*` v `StreamingAssets` si editor stiahne sám pri otvorení projektu, preto je tiež v `.gitignore`.
3. V scéne vytvoriť objekt s komponentmi `LLM` (model = doladený GGUF), `LLMAgent` (odkaz na `LLM`) a `LlmUnityReplyInterpreter`. `LLMCharacter` je vo v3 zastaraný.
4. `StopaPhone` si model nájde sám (prvý `MonoBehaviour`, ktorý implementuje `IReplyInterpreter`). Bez neho sa použijú kľúčové slová.

Adaptér používa API v3.0.3, overené v zdrojovom kóde balíka: `LLMClient.Completion(string)` (čistá completion bez chat šablóny), `SetGrammar(string)`, polia `temperature` a `numPredict`, `LLMAgent.Warmup()` a `CancelRequests()`. Ak `Completion` vyhodí výnimku alebo vráti prázdny text, router použije kľúčové slová.

## Súkromie (M04)

Napísaný text sa spracuje iba lokálne. Zobrazí sa v chate, ale **neukladá sa** do `PlayerPrefs` ani do exportu telemetrie. Po obnovení hry sa namiesto neho zobrazí odpoveď zo scenára alebo „(tvoja správa)“. V M11 sa Niko pýta žiaka na meno a školu, preto sa text neukladá ani nikam neposiela.

## Overenie

| Čo | Výsledok |
|---|---|
| Kompilácia celého projektu v Unity 6000.3.29f1 (batch, kópia projektu mimo repozitára) | Bez chýb a varovaní v upravených súboroch. |
| Kompilácia s LLMUnity v3.0.3 a symbolom `STOPA_LLMUNITY` (rovnaká kópia) | Bez chýb, adaptér sa preložil. Inferencia s modelom **neoverená**. |
| 26 automatických kontrol smerovania (pravidlá, kľúčové slová SK/EN, falošný model: návestie, `none`, neplatné, výnimka) a parsovanie `m08.json`/`m11.json` enginom | Všetky prešli (konzolový test mimo repozitára). |
| Ručné vyskúšanie v editore s modelom v1 (Matúš, 12. 12. 2026) | Funguje. Bez testovacieho protokolu. |
| Presnosť modelu v1 na odpovediach žiakov | **Neoverené.** Treba sadu testovacích správ s očakávanými návestiami. |
| Zostavená hra Windows, WebGL, Android | **Neoverené.** |

## Riziká a otvorené otázky

- **[Otvorená otázka]** Schválenie zmeny hrania PM (O4) a úprava GDD, ak experiment prejde.
- **WebGL (M02, Must):** LLMUnity v3.0.3 WebGL nespomína (README ani kód). Inferencia beží ako natívna knižnica alebo server llama.cpp, preto sa vo WebGL podľa všetkého nedá použiť. Vo WebGL by ostali kľúčové slová. Rozdiel medzi platformami treba uviesť v PR.
- **Android (M07):** LLMUnity vyžaduje IL2CPP a ARM64. Ďalšie riziká: veľkosť APK s modelom a rýchlosť na slabších telefónoch.
- **Kľúčové slová sú hrubé.** V M11 sa bez modelu správa bez kľúčového slova počíta ako `share` (meno, škola). Bez modelu je hra hrateľná, ale menej presná.
- **Zlúčenie:** vetva vychádza z nezlúčenej v0.5.0. Ak sa M08/M11 v nej ešte zmenia, treba zladiť návestia s `freeText`.
