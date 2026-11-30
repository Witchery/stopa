using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Stopa
{
    public sealed partial class StopaRoom
    {
        private RectTransform hudParent;

        private void BuildHud(RectTransform parent)
        {
            hudParent = parent;
            hud = StopaPhone.Box(parent, "Room HUD", 0, 0, 1920, 1080);
            var toolbar = StopaPhone.Box(hud, "Room Controls", 0, 0, 1920, 1080);
            StopaPhone.Stretch(toolbar);
            roomToolbar = toolbar.gameObject;
            title = phone.Label(toolbar, "Room Title", "", 62, 43, 840, 81, 68, Rgb(0xFFE3D4), true);
            instructions = phone.Label(toolbar, "Instructions", "", 65, 132, 940, 145, 36, Rgb(0xE5B2BC),
                alignment: TextAlignmentOptions.TopLeft);

            stepBackLabel = RoomButton(toolbar, "room.stepback", 62, 234, 280, 65, WalkBack);
            stepBackButton = stepBackLabel.GetComponentInParent<UnityEngine.UI.Button>();

            var dock = StopaPhone.Box(toolbar, "Activity bar", 0, 0, 960, 138);
            dock.anchorMin = dock.anchorMax = new Vector2(0.5f, 0);
            dock.pivot = new Vector2(0.5f, 0);
            hoverText = phone.Label(dock, "Interaction Label", "", 0, 3, 960, 61, 44, Rgb(0xFFE5D9), true,
                TextAlignmentOptions.Center);
            shortcuts = new (Target, TextMeshProUGUI)[wardrobeDoors.Count > 0 ? 7 : 6];
            float slot = 960f / shortcuts.Length;
            for (int i = 0; i < shortcuts.Length; i++)
            {
                Target target = i == 6 ? Target.WalkWardrobe : (Target)i;
                shortcuts[i] = (target, RoomButton(dock, Key(target), 5 + i * slot, 62,
                    slot - 11, 55, () => Act(target), i < 2));
            }

            var modeTools = StopaPhone.Box(hud, "Game menu control", 0, 0, 215, 67);
            modeTools.anchorMin = modeTools.anchorMax = new Vector2(1, 1);
            modeTools.pivot = new Vector2(1, 1);
            modeTools.anchoredPosition = new Vector2(-40, -35);
            menuLabel = RoomButton(modeTools, "menu.open", 0, 0, 215, 67, phone.ToggleMenu);
            backLabel = RoomButton(hud, "room.return", 45, 24, 390, 72, ReturnToRoom, true);
            returnButton = backLabel.transform.parent.gameObject;
            flipLabel = RoomButton(hud, "room.phone.flip", 45, 111, 390, 67, FlipPhone);

            var night = StopaPhone.Child(hud, "Night");
            StopaPhone.Stretch(night);
            StopaPhone.Fill(night, "Darkness", Rgb(0x170E18));
            var overlay = StopaPhone.Box(night, "Bed Message", 0, 0, 720, 362);
            overlay.anchorMin = overlay.anchorMax = overlay.pivot = new Vector2(0.5f, 0.5f);
            sleepLabel = phone.Label(overlay, "Good Night", "", 0, 12, 720, 156, 92, Rgb(0xFFE3D4), true,
                TextAlignmentOptions.Center);
            wakeLabel = RoomButton(overlay, "room.wake", 90, 208, 540, 112, Wake, true);
            sleepOverlay = night.gameObject;
            modeTools.SetAsLastSibling();
            ResizeHud();
        }

        private TextMeshProUGUI RoomButton(RectTransform parent, string key, float x, float y, float width, float height,
            Action action, bool primary = false)
        {
            var background = phone.Panel(parent, key, x, y, width, height, Color.white);
            background.raycastTarget = true;
            var button = background.gameObject.AddComponent<UnityEngine.UI.Button>();
            button.targetGraphic = background;
            var palette = button.colors;
            palette.normalColor = Rgb(primary ? 0x8B2D49 : 0x4A2938);
            palette.highlightedColor = Rgb(0xBC4E70);
            palette.selectedColor = Rgb(0x9E3A57);
            palette.pressedColor = Rgb(0x6C233B);
            button.colors = palette;
            button.onClick.AddListener(() => action());
            var label = phone.Label(background.rectTransform, "Caption", "", 10, 0, width - 20, height, 35,
                Rgb(0xFFECE4), true, TextAlignmentOptions.Center);
            label.enableAutoSizing = true;
            label.fontSizeMin = 24;
            label.fontSizeMax = 35;
            label.textWrappingMode = TextWrappingModes.NoWrap;
            return label;
        }

        private void ResizeHud()
        {
            Vector2 bounds = hudParent.rect.size;
            if (bounds.x <= 0 || bounds.y <= 0) return;
            float scale = Mathf.Clamp(Mathf.Min(bounds.y / 1080f, bounds.x / 1050f), 0.16f, 2f);
            hud.localScale = Vector3.one * scale;
            hud.sizeDelta = bounds / scale;
        }

        private void SyncHud()
        {
            roomToolbar.SetActive(mode == Mode.Room);
            returnButton.SetActive(mode == Mode.Device);
            sleepOverlay.SetActive(mode == Mode.Sleeping);
            title.text = phone.TextForRoom("room.title");
            instructions.text = phone.TextForRoom("room.hint");
            menuLabel.text = phone.TextForRoom("menu.open");
            backLabel.text = phone.TextForRoom("room.return");
            SyncFlipButton();
            stepBackLabel.text = phone.TextForRoom("room.stepback");
            stepBackButton.gameObject.SetActive(stationHistory.Count > 0);
            sleepLabel.text = phone.TextForRoom("room.sleep");
            wakeLabel.text = phone.TextForRoom("room.wake");
            foreach (var shortcut in shortcuts)
                shortcut.caption.text = phone.TextForRoom(Key(shortcut.target));
        }

        internal void RefreshLabels() => SyncHud();
    }
}
