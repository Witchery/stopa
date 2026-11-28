using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Stopa
{
    public sealed partial class StopaPhone
    {
        private const string ExpectedDomain = "portal.example";
        private static readonly string[] PracticeLinks =
        {
            "https://portal.example/ucet",
            "https://portal.example.verify.example/ucet",
            "https://portal.example@verify.example/ucet",
            "https://portal.example/pomoc"
        };
        private static readonly string[] LinkLessons =
        {
            "lab.links.lesson.official", "lab.links.lesson.subdomain",
            "lab.links.lesson.userinfo", "lab.links.lesson.official"
        };
        private static readonly string[] PasswordSamples =
        {
            "12345678", "kompas-jar", "jazero motyl atlas 57"
        };

        private int linkIndex;
        private int linkCorrect;
        private bool linkInspected;
        private bool linkAnswered;
        private bool lastLinkCorrect;
        private bool linksCompleted;
        private bool passwordCompleted;
        private bool storyCompleted;

        private void ShowLab()
        {
            Header("lab.title", "lab.subtitle", () => Show(Page.Home), null, Accent);
            Label(pageRoot, "LabIntro", T("lab.intro"), 60, 365, 872, 230, 53, Ink);
            LabCard(635, "lab.links.title", "lab.links.summary", () => Show(Page.Links));
            LabCard(975, "lab.password.title", "lab.password.summary", () => Show(Page.Password));
            LabCard(1315, "lab.guide.title", "lab.guide.summary", () => Show(Page.Guide));
        }

        private void LabCard(float y, string title, string summary, Action action)
        {
            var card = Panel(pageRoot, title, 60, y, 872, 300, Color.white);
            AddButton(card, action, false);
            Label(card.rectTransform, "Title", T(title), 40, 36, 720, 76, 57, Ink, true);
            Label(card.rectTransform, "Description", T(summary), 40, 131, 760, 136, 42, Muted);
            Label(card.rectTransform, "Arrow", "›", 780, 37, 58, 76, 62, Accent, true, TextAlignmentOptions.Center);
        }

        private void ShowLinks()
        {
            Header("lab.links.title", "lab.subtitle", () => Show(Page.Lab), null, Accent);
            if (linkIndex == PracticeLinks.Length)
            {
                var report = Scroll(pageRoot, 60, 360, 872, 1010);
                Paragraph(report, "lab.links.finished", 67, Ink, true);
                var total = Row(report, 156);
                Label(total, "Score", $"{linkCorrect} / {PracticeLinks.Length}", 0, 0, 872, 145, 112, Accent, true);
                Paragraph(report, "lab.links.takeaway", 50, Muted);
                ButtonAt(pageRoot, "lab.retry", 60, 1414, 872, 136, ResetLinks, true);
                ButtonAt(pageRoot, "lab.guide.title", 60, 1570, 872, 136, () => Show(Page.Guide));
                return;
            }

            string link = PracticeLinks[linkIndex];
            Label(pageRoot, "LinkProgress", string.Format(T("lab.links.progress"), linkIndex + 1, PracticeLinks.Length),
                60, 356, 872, 64, 42, Accent, true);
            Label(pageRoot, "Expected", string.Format(T("lab.links.expected"), ExpectedDomain), 60, 435, 872, 135, 46, Muted);
            Panel(pageRoot, "PracticeLink", 60, 600, 872, 228, Color.white);
            Label(pageRoot, "Address", link, 100, 620, 792, 187, 48, Ink, true);

            if (!linkInspected)
            {
                Label(pageRoot, "HowTo", T("lab.links.instructions"), 60, 872, 872, 225, 48, Muted);
                ButtonAt(pageRoot, "lab.links.inspect", 60, 1530, 872, 160, InspectLink, true);
                return;
            }

            var uri = new Uri(link);
            var hostCard = Panel(pageRoot, "Destination", 60, 870, 872, 200, Color.white);
            Label(hostCard.rectTransform, "HostLabel", T("lab.links.host"), 42, 23, 790, 55, 37, Muted, true);
            Label(hostCard.rectTransform, "Host", uri.Host, 42, 84, 790, 92, 46, Ink, true);
            if (!linkAnswered)
            {
                Label(pageRoot, "Decision", T("lab.links.question"), 60, 1100, 872, 155, 46, Ink);
                ButtonAt(pageRoot, "lab.links.trusted", 60, 1330, 872, 145, () => AnswerLink(true));
                ButtonAt(pageRoot, "lab.links.suspicious", 60, 1510, 872, 145, () => AnswerLink(false));
                return;
            }

            string result = lastLinkCorrect ? "lab.links.correct" : "lab.links.incorrect";
            Label(pageRoot, "Answer", T(result), 60, 1105, 872, 81, 55, lastLinkCorrect ? Teal : Warning, true);
            Label(pageRoot, "Explanation", T(LinkLessons[linkIndex]), 60, 1200, 872, 290, 45, Ink);
            ButtonAt(pageRoot, "lab.next", 60, 1530, 872, 155, AdvanceLink, true);
        }

        private void InspectLink()
        {
            linkInspected = true;
            Show(Page.Links);
        }

        private void AnswerLink(bool trusted)
        {
            if (linkAnswered) return;
            lastLinkCorrect = trusted == SafetyLab.IsExpectedHost(PracticeLinks[linkIndex], ExpectedDomain);
            if (lastLinkCorrect) linkCorrect++;
            linkAnswered = true;
            Show(Page.Links);
        }

        private void AdvanceLink()
        {
            linkIndex++;
            linkInspected = linkAnswered = false;
            if (linkIndex == PracticeLinks.Length) linksCompleted = true;
            Show(Page.Links);
        }

        private void ResetLinks()
        {
            linkIndex = linkCorrect = 0;
            linkInspected = linkAnswered = false;
            Show(Page.Links);
        }

        private void ShowPassword()
        {
            Header("lab.password.title", "lab.subtitle", () => Show(Page.Lab), null, Accent);
            Label(pageRoot, "Privacy", T("lab.password.privacy"), 60, 365, 872, 210, 47, Ink);
            var panel = Panel(pageRoot, "PasswordInput", 60, 602, 872, 150, Color.white);
            panel.raycastTarget = true;
            var input = panel.gameObject.AddComponent<TMP_InputField>();
            var viewport = Box(panel.rectTransform, "Viewport", 32, 18, 808, 113);
            viewport.gameObject.AddComponent<RectMask2D>();
            var characters = Label(viewport, "InputText", "", 0, 0, 808, 113, 54, Ink);
            var placeholder = Label(viewport, "Placeholder", T("lab.password.placeholder"), 0, 0, 808, 113, 43, Muted);
            characters.textWrappingMode = TextWrappingModes.NoWrap;
            input.targetGraphic = panel;
            input.textViewport = viewport;
            input.textComponent = characters;
            input.placeholder = placeholder;
            input.contentType = TMP_InputField.ContentType.Password;
            input.characterLimit = 96;
            input.customCaretColor = true;
            input.caretColor = Accent;
            input.selectionColor = ColorFrom(0xEAC4CD);

            var levelLabel = Label(pageRoot, "Strength", "", 60, 794, 872, 103, 65, Ink, true);
            var advice = Label(pageRoot, "Advice", "", 60, 938, 872, 240, 45, Muted);
            var meter = new UnityEngine.UI.Image[3];
            for (int i = 0; i < meter.Length; i++)
                meter[i] = Panel(pageRoot, "MeterSegment", 60 + i * 295, 910, 280, 16, Paper);

            void Refresh(string sample)
            {
                PasswordLevel strength = SafetyLab.AssessPassword(sample);
                string levelKey = strength.ToString().ToLowerInvariant();
                levelLabel.text = T("lab.password.level." + levelKey);
                advice.text = T("lab.password.tip." + levelKey);
                Color tint = strength == PasswordLevel.Strong ? Teal : strength == PasswordLevel.Fair
                    ? ColorFrom(0x946100) : Warning;
                levelLabel.color = strength == PasswordLevel.Empty ? Muted : tint;
                for (int i = 0; i < meter.Length; i++)
                    meter[i].color = i < (int)strength ? tint : Paper;
                if (strength == PasswordLevel.Strong) passwordCompleted = true;
            }

            input.onValueChanged.AddListener(Refresh);
            Refresh("");
            Section(pageRoot, T("lab.password.samples"), 1200);
            ButtonAt(pageRoot, "lab.password.sample1", 60, 1280, 274, 130, () => input.text = PasswordSamples[0], fontSize: 36);
            ButtonAt(pageRoot, "lab.password.sample2", 359, 1280, 274, 130, () => input.text = PasswordSamples[1], fontSize: 36);
            ButtonAt(pageRoot, "lab.password.sample3", 658, 1280, 274, 130, () => input.text = PasswordSamples[2], fontSize: 36);
            ButtonAt(pageRoot, "lab.password.clear", 60, 1470, 872, 145, () => input.text = "");
        }

        private void ShowGuide()
        {
            Header("lab.guide.title", "lab.subtitle", () => Show(Page.Lab), null, Accent);
            var guide = Scroll(pageRoot, 60, 360, 872, 1120);
            Paragraph(guide, "m08.title", 54, Accent, true);
            Bubble(guide, "card.m08.do.1");
            Bubble(guide, "card.m08.do.2");
            Paragraph(guide, "lab.links.title", 54, Accent, true);
            Bubble(guide, "lab.links.takeaway");
            Paragraph(guide, "lab.password.title", 54, Accent, true);
            Bubble(guide, "lab.password.tip.strong");
            Bubble(guide, "lab.guide.manager");
            ButtonAt(pageRoot, "lab.back", 60, 1540, 872, 145, () => Show(Page.Lab), true);
        }
    }
}
