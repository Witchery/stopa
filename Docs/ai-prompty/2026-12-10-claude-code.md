# Prompty – Claude Code – 2026-12-10

Automatický záznam promptov (hook UserPromptSubmit). Odpovede: export relácie cez /export.

## 17:09 · witchery · relácia 65f960e5

<ide_opened_file>The user opened the file d:\UsersData\Documents\UCM_TT\3.rocnik\Multimedialne_Systemy\Projekt\stopa-start\stopa\Docs\zapisnice\sprint-04-2026-12-06.md in the IDE. This may or may not be related to the current task.</ide_opened_file>


<pasted_content id="e29c">
Urob audit aplikácie STOPA voči pôvodnému zámeru. Nič neopravuj, iba analyzuj.

Pôvodný zámer: hra má čo najvernejšie simulovať, ako sa žiaci 8. ročníka správajú
na vlastnom mobile (Snapchat, TikTok, Instagram, Discord, Roblox, SMS, 2FA),
a ukázať im, čo útočník zistí bez námahy. Žiak má zadávať čo najmenej, údaje sa
majú zisťovať automaticky. Nemá to pôsobiť ako hra s kvízovými rozhodnutiami,
ale ako jeho bežný telefón.

Súčasný stav: hra má 3D izbu, telefón a notebook, ilustrované prípady s 2–3 voľbami,
tréning a odznaky. Aj po pripomienkach z pilotu pôsobí ako hra, nie ako realita.

Prečítaj Docs/MoSCoW.md, Docs/GDD.md, Docs/kyberindex.md, Docs/rozhodnutia.md,
scenáre v Unity/Assets/_Stopa/Resources/StopaCases/ a StopaScenarios/ a texty v sk.json.

Výstup do Docs/audit-realizmus.md:
1. Tabuľka: obrazovka/scenár | čo robí žiak v hre | čo by robil na reálnom mobile | rozdiel | dopad na realizmus (vysoký/stredný/nízky)
2. Prvky, ktoré prezrádzajú „hru“ (UI, texty, odmeny, tempo, voľby).
3. MUST/SHOULD požiadavky viazané na realizmus (M07, M23, M08–M12, S01, S02) a ich skutočný stav.
4. Top 5 zmien s najväčším prínosom k realizmu pri kapacite cca 4 h týždenne na programovanie do konca januára.
Rozlišuj zistenie v kóde, [Predpoklad] a [Otvorená otázka]. ID požiadaviek nevymýšľaj.
</pasted_content id="e29c">

## 17:11 · witchery · relácia 65f960e5

<task-notification>
<task-id>a6c347335ec0fe651</task-id>
<tool-use-id>toolu_016zhKtRriot1uRiAVSp7CtX</tool-use-id>
<output-file>C:\Users\regis\AppData\Local\Temp\claude\3935ac30e4bacee9\65f960e5-3e07-4b44-870c-b6051a46e9f0\tasks\a6c347335ec0fe651.output</output-file>
<status>completed</status>
<summary>Agent "Audit STOPA scripts for realism" finished</summary>
<note>A task-notification fires each time this agent stops with no live background children of its own. The user can send it another message and resume it, so the same task-id may notify more than once.</note>
<result>I read all of `Scripts/`, `Plugins/WebGL/StopaBrowser.jslib`, the case JSONs and `Localization/en.json` / `sk.json`. Overall the phone is a set of static, turn-based quizzes in a gamified shell: nothing it detects about the device is reused, nothing happens on a timer, and nearly every action is a labelled button.

All paths below are under `d:/UsersData/Documents/UCM_TT/3.rocnik/Multimedialne_Systemy/Projekt/stopa-start/stopa/Unity/Assets/`.

### 1. Device/browser scan
- There is one native plugin, `Plugins/WebGL/StopaBrowser.jslib:2-9`. `StopaBrowserValue` returns only four values: `window.innerWidth`, `window.innerHeight`, `-new Date().getTimezoneOffset()` and `navigator.maxTouchPoints&gt;0`. It reads no user agent, language, platform, hardware concurrency, memory or fonts.
- **WebGL** (`_Stopa/Scripts/StopaPhone.Report.cs:279-312`): a manual "Scan" / "Scan again" pair shows Window size, UTC offset and Touch (Yes/No) BEFORE and AFTER. Changed values get a "↗" marker (`:294-309`).
- **Android** (`Report.cs:249-275`): `SystemInfo.operatingSystem`, `Screen.width × Screen.height` and `Screen.dpi`, also read only when the button is pressed. There is no AndroidJavaClass/JNI anywhere.
- **Editor/desktop**: shows only "Live measurements are available in the WebGL version" (`Report.cs:240`).
- **"What attacker learns":** not shown. The only framing is `scan.subtitle` "What can an open page see?", `scan.hint` (resize and scan again) and `scan.local` "Measurements stay in the game on this device" (`en.json:193-206`). There is no fingerprinting or tracking explanation.
- **Server demo** (`Report.cs:170-203`) is a canned local simulation. It toggles a fake `Accept-Language` between sk and en and returns hardcoded text; the real browser language is not read.

### 2. Reuse of device data in cases
None. All cases are fully static. Case text comes from `T(activeCase+"."+key)` (`Cases.cs:80`).
- Hardcoded values: GPS "48.0000° N · 19.0000° E" and capture time "18:42" (`Cases.cs:264-266`), clock "08:42" (`StopaPhone.cs:294,347,363`), bot name "Niko_17" (`Cases.cs:309`).
- Scan results are never passed to other code.

### 3. Case runtime (`StopaPhone.Cases.cs`)
- **Cases:** m09, m10, m11, m12, s01, s02 (`:11`). Each graph is loaded from `Resources/StopaCases/&lt;id&gt;.json`, which has the shape intro → inspect/trust/report → reason → ending.
- **Choices** are full-width buttons labelled from localization (`:221-236`). Example labels: s01 "Allow this time" / "Deny", s02 "Share this version" / "Remove location".
- **Evidence step** (`:192-217, 273-284`): a "Pick your evidence" card offers two buttons plus "Return to the evidence". The labels are the case's `proofconfirm` and `proofdeny` texts. Which one is "strong" depends on the legit/risky variant, and their order is shuffled by `evidenceFirst`.
- **Random variant** (`:40-66`): on first run the 6 ids are shuffled; half become legit ("trusted") and half get evidence-first ordering. Restarting a case flips both flags for that case (`:58-62`).
- **Scoring** (`:352-359`):
  - 0 if the accept/deny decision is wrong.
  - 30 if it is right but the player skipped the `clue` node or picked the weak reason.
  - 100 only when the clue was visited and the strong reason picked.
  - A score of 100 adds the case to `solvedCases`.
- **Checkmarks:** the case grid shows a badge per card: Check if solved, Replay if attempted, Arrow otherwise (`:150-154`).
- **Result screen** (`:361-395`): a consequence title (approved / blocked / missed / tricked), "Evidence · {0} of 100 points", then either a tip or "Your choice was right. The evidence is still missing." It plays a sticker animation (Shield or Trickster) and offers "All cases" and "Recheck" buttons.
- **Per-case visuals:** a fake sign-in page with a look-alike host for m09 (`:286-303`), a voice-note player with captions for m10 (`:397-418`), bot chat with a canned question for m11 (`:305-330`), and the privacy cards for s01/s02 (`:239-271`).

### 4. Gamey UI elements
- **Home screen dock** (`StopaPhone.cs:299-304`) has five apps, with sk/en names:
  - "Bodkruh" / "DotLoop": the chat app (`en.json:232`)
  - "Správy" / "Messages": SMS
  - "Prípady" / "Cases"
  - "Tréning" / "Training"
  - "Nastavenia" / "Settings"
- There are no Snapchat, TikTok, Instagram, Discord or Roblox clones (no hits).
- **Badges** (`StopaPhone.Badges.cs:10-18`): six badges (case, detective, links, password, room, cards) with an earned/locked state and checkmarks.
- **Training hub** (`StopaPhone.Lab.cs:52-78`): a progress counter with dots, four task cards with green checkmarks (`:92-97`), and a Badges button.
- **Link quiz** (`Lab.cs:15-21`): 4 URLs, each answered with "trusted" / "suspicious" buttons, with an "x / 4" score.
- **PIN:** hardcoded `"4219"` (`PhonePin.cs:21`); the prompt says "Flip the phone. Look for a note." (`en.json:406`).
- **Room navigation** (`StopaRoom.cs:210-219`): keys 1–4 walk to Entrance, Desk, Window and Bed; key 5 goes to the Wardrobe; Backspace goes back; right mouse looks around.
- **Wardrobe:** a symbol-order puzzle (`StopaPhone.RoomTasks.cs:9-11`).
- **Password cutscene:** a 3D hooded figure ("Hoodie torso", `MakeHood`, `PasswordCutscene.Set.cs:240-249`) with rain and typing audio (`StopaPhone.PasswordCutscene.cs:156`). It plays when the player's password is judged weak (`PasswordChallenge.cs:100`).

### 5. Notifications and time pressure
- The only notification is a static lock-screen card, "1 new message" from Dominik (`StopaPhone.Layout.cs:178-189`). It is shown while the m08 chat is at the Request or Pressure step (`StopaPhone.cs:296-297`).
- A tone plays only after the player acts (`StopaPhone.cs:287-288`).
- There are no timers, coroutines, timed incoming messages or typing indicators. The `Time.unscaledTime` uses are animation-only (`Menu.cs:235`, `StopaRoom.cs:248, 413`).
- Pressure is text only ("Hurry, it expires in 2 minutes!", `en.json:249`) with no countdown. Everything waits for the player.

### 6. Kyberindex scoring
`ScoreActivities` (`Report.cs:14-21`) defines category 1 = {2.1, 2.2, 2.3}, 2 = {3.1, 3.2, 3.3}, 3 = {4.1, 4.2}, 4 = {5.1, 5.2}. Category 0 is empty and shown as "unmeasured".

| Indicator | Source | Calculation |
|---|---|---|
| 2.1 | m08 chat (`StopaPhone.cs:284`) | Compromised 0, Protected 75, else 100 |
| 2.2 | Password challenge (`PasswordChallenge.cs:93`) | strong 100, medium 50, weak 0 |
| 2.3 | m10 | case score |
| 3.1 | m11 (`Cases.cs:345`) | same score as 5.1 |
| 3.2 | s01 | case score |
| 3.3 | s02 | case score |
| 4.1 | m09 | case score |
| 4.2 | Link quiz (`Lab.cs:173`) | 100 × correct / 4 |
| 5.1 | m11 | case score |
| 5.2 | m12 | case score |

- **Missing compared with your list:** 3.4, 4.3, 4.4 and 5.3 are not computed. 2.2 and 3.3 are computed. The case mapping is in `Cases.cs:339-343`.
- **Index:** each category is the mean of its recorded indicators, and the index is the mean of the categories that have data. Levels are &lt;50, &lt;80, and ≥80 (`Report.cs:31-68`).
- **Export:** JSON `{schema: "stopa-class-v1", indicators}` (`Report.cs:128-154`).
- **Unused strings:** the `index.evidence.*` texts exist in `en.json:278+`, but no script references them.

### 7. S01 and S02
- **S01** is a quiz card, not an OS-like dialog. A "Permission request" panel names the access (Camera or Contacts), is labelled "In-game simulation", and the player answers with ordinary choice buttons ("Allow this time" / "Deny") followed by the evidence pick (`Cases.cs:248-260`, `s01.json`).
- **S02:** the player does not tap leaks in the photo. "Open photo details" shows a text card with GPS coordinates or "Not embedded" plus a capture time, and the player picks Share or Remove location (`Cases.cs:261-267`).

### 8. Text input
- The only free-text field is the Password challenge: a masked `TMP_InputField` with a 96-character limit (`PasswordChallenge.cs:59-77`). The player enters the password once, then retypes it to recall it.
- **PIN:** 4 digits on an on-screen keypad, with keyboard digits also accepted (`StopaPhone.Pin.cs:20, 94`).
- **Chat:** no input at all. Replies are buttons ("Send the code" / "Keep the code", "Verify another way") under a "Reply" tray label (`StopaPhone.cs:321-335`). The m11 question is a canned bubble (`Cases.cs:313`).
- **Total typing in a full playthrough:** one 4-digit PIN plus two password entries. Everything else is button taps, keys 1–5 for room movement and mouse look.</result>
<usage><subagent_tokens>78457</subagent_tokens><tool_uses>15</tool_uses><duration_ms>72144</duration_ms></usage>
</task-notification>
