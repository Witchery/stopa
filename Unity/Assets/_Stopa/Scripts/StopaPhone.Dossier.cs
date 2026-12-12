using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Stopa
{
    public sealed partial class StopaPhone
    {
        private static readonly string[] NikoFields = { "name", "school", "place", "photo" };
        private static readonly (string id, string source, Mark symbol)[] DossierEntries =
        {
            ("name", "m11", Mark.Badge), ("school", "m11", Mark.School),
            ("place", "m11", Mark.Pin), ("photo", "m11", Mark.Portrait),
            ("gps", "s02", Mark.PhotoPin), ("contacts", "s01", Mark.Contacts),
            ("login", "m09", Mark.Lock), ("code", "m08", Mark.Code)
        };
        private readonly HashSet<string> leaks = new HashSet<string>();
        private readonly HashSet<string> nikoLeaks = new HashSet<string>();
        private Page dossierReturn = Page.Report;
        private int NikoPrivacyScore => 100 - 25 * nikoLeaks.Count;

        private string LeakNames(HashSet<string> entries)
        {
            var names = new List<string>();
            foreach (var entry in DossierEntries)
                if (entries.Contains(entry.id)) names.Add(T("leak." + entry.id + ".what"));
            return string.Join(" · ", names);
        }

        private void OpenDossier(Page source)
        {
            dossierReturn = source;
            Show(Page.Dossier);
        }

        private void DrawDossier()
        {
            CaseFrame(T("dossier.title"), string.Format(T("dossier.count"), leaks.Count), () =>
                Show(dossierReturn == Page.Case && activeCase != null ? Page.Case : Page.Report));
            int width = laptopMode ? 1504 : 872;
            if (leaks.Count == 0)
            {
                var card = FramedSurface(pageRoot, "No leaks", 60, laptopMode ? 163 : 320, width,
                    laptopMode ? 485 : 660, Glass, Seam);
                Sticker(card, ComicIcon.Shield, "Dossier shield", (width - 210) / 2, 55, 210);
                Label(card, "Dossier empty", T("dossier.empty"), 43, 323, width - 86, 116,
                    45, Mint, true, TextAlignmentOptions.Center);
                return;
            }
            var list = Scroll(pageRoot, 60, laptopMode ? 151 : 315, width, laptopMode ? 583 : 1190);
            int columns = laptopMode ? 2 : 1;
            int cardWidth = (width - (columns - 1) * 20) / columns;
            int height = laptopMode ? 181 : 208;
            int found = 0;
            RectTransform row = null;
            foreach (var entry in DossierEntries)
            {
                if (!leaks.Contains(entry.id)) continue;
                int column = found++ % columns;
                if (column == 0) row = Row(list, height + 12);
                int x = column * (cardWidth + 20);
                var card = FramedSurface(row, "Leak " + entry.id, x, 0, cardWidth, height, Glass, Seam);
                string key = "leak." + entry.id;
                var tint = ColorFrom(entry.id is "login" or "code" ? 0xF9AFC7u : 0xFFE2A3u);
                var tile = FramedSurface(card, "Leak symbol tile", 23, 24, 98, 98, Night, tint);
                if (!DrawPilotArt(tile, "ui_leak_" + entry.id, 0, 0, 98))
                    Glyph(tile, entry.symbol, 18, 18, 62, tint);
                Label(card, "Leak title", T(key + ".what"), 146, 14, cardWidth - 169, 47, 36, Cream, true);
                Label(card, "Leak source", string.Format(T("leak.from"), T(entry.source + ".title")),
                    146, 62, cardWidth - 169, 39, 27, tint);
                Label(card, "Leak risk", T(key + ".risk"), 146, 104, cardWidth - 169, height - 113, 30, Cream);
            }
            Label(pageRoot, "Dossier takeaway", T("dossier.footer"), 64, laptopMode ? 766 : 1546, width - 8,
                laptopMode ? 82 : 157, laptopMode ? 30 : 37, Mint, true);
        }

        private void DrawNikoChat(ScenarioRun conversation, int x, int w, int y, int actionY, int actionHeight, int gap)
        {
            string view = conversation.Current.View;
            if (view == "ask")
            {
                var card = FramedSurface(pageRoot, "Niko channel", x, y, w, laptopMode ? 364 : 491, Glass, Seam);
                if (!DrawPilotArt(card, "ui_avatar_niko", 24, 15, 54))
                    Glyph(card, Mark.Chat, 26, 22, 43, Mint);
                Label(card, "Niko profile", "Niko_17", 86, 11, w - 112, 62, 42, Cream, true);
                int firstY = 76;
                if (conversation.Current.Id == "q_name")
                {
                    Label(card, "Niko intro", T("m11.intro"), 24, firstY, w - 48, laptopMode ? 119 : 151, 34, Mist);
                    firstY += laptopMode ? 119 : 151;
                }
                var transcript = Scroll(card, 24, firstY, w - 48, (laptopMode ? 354 : 475) - firstY);
                string currentField = null;
                for (int i = 0; i < NikoFields.Length; i++)
                {
                    string field = NikoFields[i];
                    NikoLine(transcript, w - 48, T("m11.q." + field), false);
                    foreach (var unclear in nikoUnclear)
                    {
                        if (unclear.field != field) continue;
                        NikoLine(transcript, w - 48, unclear.text, true);
                        if (!string.IsNullOrEmpty(unclear.replyKey)) NikoLine(transcript, w - 48, T(unclear.replyKey), false);
                    }
                    if (conversation.Current.Id == "q_" + field)
                    {
                        currentField = field;
                        break;
                    }
                    bool shared = nikoLeaks.Contains(field);
                    bool photo = shared && field == "photo";
                    string answer = !photo && nikoTyped.TryGetValue(field, out var typed)
                        ? typed : T(shared ? "m11.a." + field : "m11.keep.reply");
                    NikoLine(transcript, w - 48, answer, true, photo);
                }
                if (currentField != null)
                    NikoFreeTextBar(currentField, x, w, actionY, actionHeight, gap);
                return;
            }

            bool ended = conversation.Current.Ending != null;
            if (ended)
            {
                int listY = laptopMode ? 151 : 748;
                int listH = laptopMode ? 520 : 710;
                var list = Scroll(pageRoot, x, listY, w, listH);
                string did = (nikoLeaks.Count == 0
                    ? T("m11.result.clean")
                    : string.Format(T("m11.result.leaked"), LeakNames(nikoLeaks)))
                    + " " + T(conversation.Current.Ending == "reported" ? "m11.action.reported" : "m11.action.told");
                string caused = nikoLeaks.Count == 0 ? T("m11.debrief.caused.clean") : T("m11.debrief.caused.leaked");
                DrawDebriefCard(list, w - 16, "debrief.heading.did", did, Amber);
                DrawDebriefCard(list, w - 16, "debrief.heading.caused", caused,
                    nikoLeaks.Count > 0 ? ColorFrom(0xFFC3A8) : Cream);
                DrawDebriefCard(list, w - 16, "debrief.heading.protect", T("m11.tip"), Mint);

                int btnY = laptopMode ? 692 : 1480;
                int btnH = laptopMode ? 66 : 86;
                int btnGap = laptopMode ? 10 : 12;
                ButtonAt(pageRoot, "cases.all", x, btnY, w, btnH, () => Show(Page.Cases), true, fontSize: laptopMode ? 30 : 35);
                ButtonAt(pageRoot, "cases.retryChat", x, btnY + btnH + btnGap, w, btnH, RestartCase, fontSize: laptopMode ? 30 : 35);
                ButtonAt(pageRoot, "dossier.open", x, btnY + 2 * (btnH + btnGap), w, btnH,
                    () => OpenDossier(Page.Case), fontSize: laptopMode ? 30 : 35);
                return;
            }

            var result = FramedSurface(pageRoot, "Niko consequence", x, y, w, laptopMode ? 366 : 480, Glass, Seam);
            string title = T(view == "check" ? "m11.verifyMiss" : "m11.reveal");
            Label(result, "Niko result", title, 25, 16, w - 50, laptopMode ? 110 : 150, laptopMode ? 32 : 40, Cream, true);
            string detail = view == "check"
                ? T("m11.check.ask") + "\n" + T("m11.check.reply")
                : leaks.Count == 0 ? T("dossier.empty") : LeakNames(leaks);
            bool showPhoto = view == "reveal" && nikoLeaks.Contains("photo");
            if (showPhoto) DrawPilotArt(result, "ui_chat_photo_player", 27, laptopMode ? 125 : 163, 109);
            Label(result, "Niko findings", detail, showPhoto ? 148 : 27, laptopMode ? 125 : 163, w - (showPhoto ? 175 : 54),
                laptopMode ? 123 : 176, laptopMode ? 30 : 38, Mint);
            ButtonAt(pageRoot, "m11.report", x, actionY, w, actionHeight, () => ChooseCase("report"), true);
            ButtonAt(pageRoot, "m11.tell", x, actionY + actionHeight + gap, w, actionHeight, () => ChooseCase("tell"));
            ButtonAt(pageRoot, "dossier.open", x, actionY + 2 * (actionHeight + gap), w, actionHeight,
                () => OpenDossier(Page.Case));
        }

        private void NikoLine(RectTransform list, int width, string text, bool reply, bool photo = false)
        {
            var row = Row(list, photo ? 197 : 100);
            int inset = reply ? 43 : 0;
            var bubble = FramedSurface(row, "Conversation bubble", inset, 0, width - 43, photo ? 190 : 93,
                ColorFrom(reply ? 0x254842u : 0x1C373Eu), Seam);
            if (photo) DrawPilotArt(bubble, "ui_chat_photo_player", 14, 11, 164);
            float textWidth = width - (photo ? 246 : 71);
            var label = Label(bubble, reply ? "Player reply" : "Niko message", text, photo ? 189 : 14, 4, textWidth, 84,
                laptopMode ? 27 : 36, Cream, reply);
            if (photo) return;
            // Typed answers can be longer than the scripted ones: grow the bubble to fit.
            float textHeight = Mathf.Max(84, Mathf.Ceil(label.GetPreferredValues(text, textWidth, 10000).y) + 6);
            label.rectTransform.sizeDelta = new Vector2(textWidth, textHeight);
            bubble.sizeDelta = new Vector2(width - 43, textHeight + 9);
            ((RectTransform)bubble.GetChild(0)).sizeDelta = new Vector2(width - 47, textHeight + 5);
            row.GetComponent<LayoutElement>().preferredHeight = textHeight + 16;
        }

        private static bool DrawPilotArt(RectTransform parent, string key, float x, float y, float size)
        {
            var texture = Resources.Load<Texture2D>("StopaUI/" + key);
            if (texture == null) return false;
            var art = Box(parent, key, x, y, size, size).gameObject.AddComponent<RawImage>();
            art.texture = texture;
            art.raycastTarget = false;
            return true;
        }
    }
}
