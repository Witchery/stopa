using TMPro;
using UnityEngine;

namespace Stopa
{
    // Nastavenia notebooku vo svetlom okne ako Pošta a Prehliadač: jazyk (prepínač) a zvuk a pohyb (spínače).
    // Správanie je rovnaké ako doteraz: SetLanguage a ChangePreference ukladajú do PlayerPrefs.
    public sealed partial class StopaPhone
    {
        private const float SettingsX = 360, SettingsY = 70, SettingsWidth = 960, SettingsHeight = 760;
        private static readonly Color SwitchOn = ColorFrom(0x1F7A6C);

        private void DrawSettingsWindow()
        {
            var previousFont = activeFont;
            activeFont = phoneFont;
            var win = NotebookWindow("Settings window", SettingsX, SettingsY, SettingsWidth, SettingsHeight, Page.Settings, true,
                WinBar, 44, CloseSettings, CloseSettings);
            if (!DrawPilotArt(win, "ui_nb_settings", 14, 8, 28))
                Glyph(win, Mark.Tune, 16, 10, 24, WinInk);
            Label(win, "Window title", T("ui.settings"), 52, 0, 400, 44, 20, WinInk, true);

            const float x = 48, width = SettingsWidth - 96;
            Label(win, "Heading", T("ui.settings"), x, 72, width, 48, 32, WinInk, true);

            float y = 146;
            Label(win, "Language group", T("nb.settings.language"), x, y, width, 30, 19, WinMuted, true);
            y += 38;
            var language = SettingsCard(win, x, y, width, 2);
            RadioRow(language, 0, width, "Slovenčina", !inEnglish, () => SetLanguage(false));
            RadioRow(language, 1, width, "English", inEnglish, () => SetLanguage(true));
            y += 2 * 76 + 40;

            Label(win, "Sound group", T("nb.settings.sound"), x, y, width, 30, 19, WinMuted, true);
            y += 38;
            var sound = SettingsCard(win, x, y, width, 3);
            SwitchRow(sound, 0, width, "nb.settings.music", "nb.settings.music.hint", musicEnabled, Preference.Music);
            SwitchRow(sound, 1, width, "nb.settings.effects", "nb.settings.effects.hint", soundEnabled, Preference.Effects);
            SwitchRow(sound, 2, width, "nb.settings.motion", "nb.settings.motion.hint", ReducedMotion, Preference.Motion);
            activeFont = previousFont;
        }

        private void CloseSettings() => ShowNotebook(Page.Mail);

        private RectTransform SettingsCard(RectTransform parent, float x, float y, float width, int rows)
        {
            var border = Panel(parent, "Settings card", x, y, width, rows * 76, WinLine);
            var card = Panel(border.rectTransform, "Card surface", 1.5f, 1.5f, width - 3, rows * 76 - 3, WinSide).rectTransform;
            for (int i = 1; i < rows; i++) Rule(card, "Row line", 20, i * 76 - 1.5f, width - 43, 1, WinLine);
            return card;
        }

        private RectTransform SettingsRow(RectTransform card, int index, float width, System.Action action)
        {
            var row = Panel(card, "Setting " + index, 0, index * 76, width - 3, 73, Color.white);
            FlatButton(row, action, WinSide, WinHover);
            return row.rectTransform;
        }

        private void RadioRow(RectTransform card, int index, float width, string caption, bool selected, System.Action choose)
        {
            var row = SettingsRow(card, index, width, choose);
            Circle(row, "Radio ring", 24, 24, 26, selected ? SwitchOn : ColorFrom(0x8A9497));
            Circle(row, "Radio hole", 27, 27, 20, WinSide);
            if (selected) Circle(row, "Radio dot", 31, 31, 12, SwitchOn);
            Label(row, "Caption", caption, 70, 0, width - 120, 73, 21, WinInk);
        }

        private void SwitchRow(RectTransform card, int index, float width, string titleKey, string hintKey, bool on, Preference preference)
        {
            var row = SettingsRow(card, index, width, () => ChangePreference(preference));
            Label(row, "Title", T(titleKey), 24, 10, width - 300, 30, 21, WinInk);
            Label(row, "Hint", T(hintKey), 24, 40, width - 300, 24, 16, WinMuted);
            Label(row, "State", T(on ? "nb.settings.on" : "nb.settings.off"), width - 250, 0, 140, 73, 18, WinMuted, false,
                TextAlignmentOptions.MidlineRight);
            float switchX = width - 92;
            if (on) Panel(row, "Switch track", switchX, 22, 60, 30, SwitchOn);
            else
            {
                Panel(row, "Switch border", switchX, 22, 60, 30, ColorFrom(0x5A6568));
                Panel(row, "Switch track", switchX + 1.5f, 23.5f, 57, 27, Color.white);
            }
            Circle(row, "Switch knob", on ? switchX + 34 : switchX + 6, 28, 18, on ? Color.white : ColorFrom(0x5A6568));
        }
    }
}
