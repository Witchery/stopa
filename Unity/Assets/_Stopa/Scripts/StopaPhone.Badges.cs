using UnityEngine;
using TMPro;

namespace Stopa
{
    public sealed partial class StopaPhone
    {
        private void DrawBadges()
        {
            var badges = new (string id, ComicIcon icon, Color tint, bool earned)[]
            {
                ("case", ComicIcon.Player, Mint, solvedCases.Count > 0),
                ("detective", ComicIcon.Search, Amber, solvedCases.Count == CaseIds.Length),
                ("links", ComicIcon.Code, ColorFrom(0x9DE4ED), IsComplete(TrainingTask.Links)),
                ("password", ComicIcon.Key, ColorFrom(0xFFCE8E), IsComplete(TrainingTask.Password)),
                ("room", ComicIcon.Trickster, ColorFrom(0xCFB8FF), IsComplete(TrainingTask.Wardrobe | TrainingTask.Call)),
                ("cards", ComicIcon.Shield, ColorFrom(0xFFAEC6), IsComplete(TrainingTask.Cards))
            };
            int earned = 0;
            foreach (var badge in badges)
                if (badge.earned) earned++;

            CaseFrame(T("badges.title"), string.Format(T("badges.progress"), earned, badges.Length), () => Show(Page.Lab));
            int columns = laptopMode ? 3 : 2;
            int width = laptopMode ? 482 : 422;
            int height = laptopMode ? 332 : 437;
            for (int i = 0; i < badges.Length; i++)
            {
                var badge = badges[i];
                int x = 60 + (i % columns) * (width + 26);
                int y = (laptopMode ? 151 : 315) + (i / columns) * (height + 25);
                var tile = FramedSurface(pageRoot, "Badge " + badge.id, x, y, width, height,
                    badge.earned ? Backdrop(ColorFrom(0x21443E)) : Glass, badge.earned ? badge.tint : Seam);
                var trim = badge.earned ? Accented(badge.tint) : Mist;
                Rule(tile, "Badge trim", 24, 22, 107, 3, trim);
                Glyph(tile, badge.earned ? Mark.Check : Mark.Shield, width - 63, 24, 34, trim);
                int size = laptopMode ? 114 : 164;
                var sticker = Sticker(tile, badge.icon, "Badge emblem", (width - size) / 2, laptopMode ? 43 : 54, size);
                if (!badge.earned)
                    sticker.gameObject.AddComponent<CanvasGroup>().alpha = .43f;
                string key = "badges." + badge.id;
                int top = laptopMode ? 164 : 222;
                var title = Label(tile, "Badge name", T(key + ".title"), 19, top, width - 38, 63, laptopMode ? 35 : 40,
                    Cream, true, TextAlignmentOptions.Center);
                title.enableAutoSizing = true;
                title.fontSizeMin = laptopMode ? 27 : 29;
                title.fontSizeMax = laptopMode ? 35 : 40;
                Label(tile, "Badge condition", T(key + ".goal"), 21, top + 64, width - 42,
                    laptopMode ? 62 : 83, laptopMode ? 25 : 31, Mist, alignment: TextAlignmentOptions.Center);
                Label(tile, "Badge status", T(badge.earned ? "badges.earned" : "badges.locked"), 20, height - 46,
                    width - 40, 35, 25, trim, true, TextAlignmentOptions.Center);
            }
        }
    }
}
