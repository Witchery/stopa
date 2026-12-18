using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Stopa
{
    public sealed partial class StopaRoom
    {
        private RectTransform hudParent;
        private GameObject gameActions;
        private TextMeshProUGUI continueLabel;
        private TextMeshProUGUI reportLabel;
        private RectTransform actionsBox;
        private float hudMinWidth = 1050f;

        private void BuildHud(RectTransform parent)
        {
            hudParent = parent;
            hud = StopaPhone.Box(parent, "Room HUD", 0, 0, 1920, 1080);
            var toolbar = StopaPhone.Box(hud, "Room Controls", 0, 0, 1920, 1080);
            StopaPhone.Stretch(toolbar);
            roomToolbar = toolbar.gameObject;
            var location = phone.FramedSurface(toolbar, "Location HUD", 40, 35, 550, 169,
                new Color(.035f, .075f, .096f, .95f), StopaPhone.Seam);
            StopaPhone.Rule(location, "Location marker", 23, 24, 4, 97, StopaPhone.Amber);
            title = phone.Label(location, "Room Title", "", 43, 13, 475, 63, 49, StopaPhone.Cream, true);
            instructions = phone.Label(location, "Instructions", "", 43, 76, 470, 80, 27, StopaPhone.Mist,
                alignment: TextAlignmentOptions.TopLeft);
            instructions.enableAutoSizing = true;
            instructions.fontSizeMin = 22;
            instructions.fontSizeMax = 27;

            stepBackLabel = RoomButton(toolbar, "room.stepback", 40, 220, 230, 56, WalkBack);
            stepBackButton = stepBackLabel.GetComponentInParent<UnityEngine.UI.Button>();
            BuildWardrobeActions(toolbar);

            var dock = StopaPhone.Box(toolbar, "Activity bar", 0, 0, 976, 156);
            dock.anchorMin = dock.anchorMax = new Vector2(0.5f, 0);
            dock.pivot = new Vector2(0.5f, 0);
            hoverText = phone.Label(dock, "Interaction Label", "", 0, 3, 976, 51, 35, StopaPhone.Cream, true,
                TextAlignmentOptions.Center);
            phone.FramedSurface(dock, "Device dock", 0, 58, 976, 78,
                new Color(.03f, .07f, .09f, .94f), StopaPhone.Seam);
            shortcuts = new (Target, TextMeshProUGUI)[wardrobeDoors.Count > 0 ? 7 : 6];
            float slot = 956f / shortcuts.Length;
            for (int i = 0; i < shortcuts.Length; i++)
            {
                Target target = i == 6 ? Target.WalkWardrobe : (Target)i;
                shortcuts[i] = (target, RoomButton(dock, Key(target), 14 + i * slot, 70,
                    slot - 10, 54, () => Act(target), i < 2));
            }

            var modeTools = StopaPhone.Box(hud, "Game menu control", 0, 0, 186, 61);
            modeTools.anchorMin = modeTools.anchorMax = new Vector2(1, 1);
            modeTools.pivot = new Vector2(1, 1);
            modeTools.anchoredPosition = new Vector2(-40, -35);
            menuLabel = RoomButton(modeTools, "menu.open", 0, 0, 186, 61, phone.ToggleMenu, icon: StopaPhone.Mark.Menu);
            var actions = StopaPhone.Box(hud, "Game actions", 0, 0, 592, 61);
            actions.anchorMin = actions.anchorMax = new Vector2(1, 1);
            actions.pivot = new Vector2(1, 1);
            actions.anchoredPosition = new Vector2(-240, -35);
            gameActions = actions.gameObject;
            actionsBox = actions;
            continueLabel = RoomButton(actions, "m08.act.end_morning", 0, 0, 340, 61, phone.ContinueFromRoom, true);
            reportLabel = RoomButton(actions, "report.title", 352, 0, 240, 61, phone.OpenReportFromRoom);
            backLabel = RoomButton(hud, "room.return", 40, 35, 284, 61, ReturnToRoom, true);
            returnButton = backLabel.transform.parent.gameObject;

            var night = StopaPhone.Child(hud, "Night");
            StopaPhone.Stretch(night);
            StopaPhone.Fill(night, "Darkness", StopaPhone.Night);
            StopaPhone.Wash(night, "Night light", new Color(.11f, .21f, .27f, .95f), StopaPhone.Night);
            var overlay = StopaPhone.Box(night, "Bed Message", 0, 0, 720, 362);
            overlay.anchorMin = overlay.anchorMax = overlay.pivot = new Vector2(0.5f, 0.5f);
            sleepLabel = phone.Label(overlay, "Good Night", "", 0, 12, 720, 156, 92, StopaPhone.Cream, true,
                TextAlignmentOptions.Center);
            wakeLabel = RoomButton(overlay, "room.wake", 90, 208, 540, 112, Wake, true);
            sleepOverlay = night.gameObject;
            modeTools.SetAsLastSibling();
            ResizeHud();
        }

        private TextMeshProUGUI RoomButton(RectTransform parent, string key, float x, float y, float width, float height,
            Action action, bool primary = false, StopaPhone.Mark? icon = null)
        {
            var background = phone.Panel(parent, key, x, y, width, height, Color.white);
            background.raycastTarget = true;
            var button = background.gameObject.AddComponent<UnityEngine.UI.Button>();
            button.targetGraphic = background;
            StopaPhone.ChromeButton(button, primary);
            button.onClick.AddListener(() => action());
            Color foreground = primary ? StopaPhone.Night : StopaPhone.Cream;
            if (icon.HasValue) StopaPhone.Glyph(background.rectTransform, icon.Value, 18, (height - 29) / 2f, 29, StopaPhone.Mint);
            int left = icon.HasValue ? 53 : 10;
            var label = phone.Label(background.rectTransform, "Caption", "", left, 0, width - left - 11, height, 31,
                foreground, true, TextAlignmentOptions.Center);
            label.enableAutoSizing = true;
            label.fontSizeMin = 24;
            label.fontSizeMax = 31;
            label.textWrappingMode = TextWrappingModes.NoWrap;
            return label;
        }

        private void ResizeHud()
        {
            Vector2 bounds = hudParent.rect.size;
            if (bounds.x <= 0 || bounds.y <= 0) return;
            float scale = Mathf.Clamp(Mathf.Min(bounds.y / 1080f, bounds.x / Mathf.Max(1050f, hudMinWidth)), 0.16f, 2f);
            hud.localScale = Vector3.one * scale;
            hud.sizeDelta = bounds / scale;
        }

        private void SyncHud()
        {
            roomToolbar.SetActive(mode == Mode.Room);
            returnButton.SetActive(mode == Mode.Device);
            sleepOverlay.SetActive(mode == Mode.Sleeping);
            title.text = phone.TextForRoom("room.title");
            instructions.text = phone.TextForRoom(phone.FirstMissionPending ? "room.goal" : "room.hint");
            menuLabel.text = phone.TextForRoom("menu.open");
            gameActions.SetActive(mode != Mode.Sleeping);
            continueLabel.text = phone.TextForRoom(phone.ContinueKey);
            reportLabel.text = phone.TextForRoom("report.title");
            LayoutGameActions();
            backLabel.text = phone.TextForRoom("room.return");
            stepBackLabel.text = phone.TextForRoom("room.stepback");
            stepBackButton.gameObject.SetActive(stationHistory.Count > 0);
            sleepLabel.text = phone.TextForRoom("room.sleep");
            wakeLabel.text = phone.TextForRoom("room.wake");
            foreach (var shortcut in shortcuts)
                shortcut.caption.text = phone.TextForRoom(Key(shortcut.target));
            SyncWardrobeClues();
        }

        internal void RefreshLabels() => SyncHud();

        // Tlačidlá vpravo hore sa rozšíria podľa textu (SK/EN), aby sa text neorezal. HUD sa zmenší tak,
        // aby sa panel izby vľavo a tlačidlá vpravo zmestili vedľa seba pri každom pomere strán.
        private void LayoutGameActions()
        {
            float next = ButtonWidth(continueLabel, 340, 640);
            float report = ButtonWidth(reportLabel, 240, 420);
            PlaceButton(continueLabel, 0, next);
            PlaceButton(reportLabel, next + 12, report);
            actionsBox.sizeDelta = new Vector2(next + 12 + report, actionsBox.sizeDelta.y);
            hudMinWidth = 40 + 550 + 32 + next + 12 + report + 14 + 186 + 40;
            ResizeHud();
        }

        private static float ButtonWidth(TextMeshProUGUI label, float min, float max)
        {
            bool autoSize = label.enableAutoSizing;
            label.enableAutoSizing = false;
            label.fontSize = label.fontSizeMax;
            float width = label.GetPreferredValues(label.text, 10000, 100).x;
            label.enableAutoSizing = autoSize;
            return Mathf.Clamp(Mathf.Ceil(width) + 60, min, max);
        }

        private static void PlaceButton(TextMeshProUGUI label, float x, float width)
        {
            var button = (RectTransform)label.transform.parent;
            button.anchoredPosition = new Vector2(x, button.anchoredPosition.y);
            button.sizeDelta = new Vector2(width, button.sizeDelta.y);
            label.rectTransform.sizeDelta = new Vector2(width - 21, label.rectTransform.sizeDelta.y);
        }
    }
}
