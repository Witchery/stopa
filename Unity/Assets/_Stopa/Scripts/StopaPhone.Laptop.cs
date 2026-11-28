using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Stopa
{
    public sealed partial class StopaPhone
    {
        private bool laptopMode;
        private RectTransform phoneDisplay;
        private RectTransform laptopDisplay;
        private RectTransform laptopFit;
        private RectTransform laptopSurface;

        private const int MainX = 330;
        private const int ToolsX = 1242;
        private const int ToolsWidth = 382;

        private void CreateLaptop(RectTransform margin)
        {
            laptopFit = Child(margin, "Laptop fit");
            var fitter = laptopFit.gameObject.AddComponent<AspectRatioFitter>();
            fitter.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
            fitter.aspectRatio = 1680f / 1000f;
            laptopSurface = Child(laptopFit, "Laptop");
            laptopSurface.anchorMin = laptopSurface.anchorMax = laptopSurface.pivot = new Vector2(0.5f, 0.5f);
            laptopSurface.sizeDelta = new Vector2(1680, 1000);
            laptopDisplay = Box(laptopSurface, "Laptop display", 0, 0, 1680, 1000);
            laptopFit.gameObject.SetActive(false);
        }

        private void ShowLaptop(Page page)
        {
            Fill(pageRoot, "Desktop workspace", ColorFrom(0xFAF6F4));
            var edge = Box(pageRoot, "Notebook navigation", 0, 0, 282, 1000);
            Fill(edge, "Sidebar", ColorFrom(0x321B28));
            Label(edge, "Brand", "STOPA", 29, 48, 231, 68, 51, ColorFrom(0xFFE5DE), true)
                .textWrappingMode = TextWrappingModes.NoWrap;
            Label(edge, "Device", T("room.laptop"), 30, 116, 222, 40, 30, ColorFrom(0xDAB3BA));
            LaptopNav(edge, "ui.home", 198, () => Show(Page.Home), page == Page.Home);
            LaptopNav(edge, "app.chat.name", 300, OpenChat, page == Page.Chat);
            LaptopNav(edge, "app.sms.name", 402, () => Show(Page.Messages), page == Page.Messages || page == Page.Verification);
            LaptopNav(edge, "lab.nav", 504, () => Show(Page.Lab), page is Page.Lab or Page.Links or Page.Password or Page.Guide);
            LaptopNav(edge, "ui.settings", 729, () => Show(Page.Settings), page == Page.Settings);

            switch (page)
            {
                case Page.Home: LaptopHome(); break;
                case Page.Chat: LaptopChat(); break;
                case Page.Messages: LaptopMessages(); break;
                case Page.Verification: LaptopVerification(); break;
                case Page.Settings: LaptopSettings(); break;
                case Page.Result: LaptopResult(); break;
                case Page.Card: LaptopAdvice(false); break;
                case Page.Lab: LaptopLab(); break;
                case Page.Links: LaptopLinks(); break;
                case Page.Password: LaptopPassword(); break;
                case Page.Guide: LaptopAdvice(true); break;
            }
        }

        private void LaptopNav(RectTransform sidebar, string key, int y, Action action, bool active)
        {
            var background = Panel(sidebar, key, 22, y, 238, 81, Color.white);
            AddButton(background, action, active);
            var caption = Label(background.rectTransform, "Caption", T(key), 9, 5, 220, 71, 31,
                active ? Color.white : Ink, true, TextAlignmentOptions.Center);
            caption.enableAutoSizing = true;
            caption.fontSizeMin = 21;
            caption.fontSizeMax = 31;
            caption.textWrappingMode = TextWrappingModes.NoWrap;
        }

        private void LaptopHeader(string titleKey, string captionKey)
        {
            Label(pageRoot, "Workspace caption", T(captionKey), MainX, 48, 1294, 38, 28, Accent, true);
            Label(pageRoot, "Workspace heading", T(titleKey), MainX, 88, 1294, 106, 67, Ink, true);
        }

        private RectTransform LaptopContent(int height = 682)
        {
            var card = Panel(pageRoot, "Reading panel", MainX, 210, 900, height + 58, Color.white);
            var contents = Scroll(card.rectTransform, 12, 24, 872, height);
            return contents;
        }

        private void LaptopAction(string title, float y, Action action, bool primary = false)
        {
            ButtonAt(pageRoot, title, ToolsX, y, ToolsWidth, 116, action, primary, fontSize: 36);
        }

        private void LaptopHome()
        {
            LaptopHeader("m08.title", "ui.home.mission");
            Label(pageRoot, "Scenario introduction", T("ui.home.prompt"), MainX, 245, 850, 185, 53, Ink);
            Label(pageRoot, "Simulation help", T("ui.chat.hint"), MainX, 458, 870, 160, 38, Muted);
            int completed = (storyCompleted ? 1 : 0) + (linksCompleted ? 1 : 0) + (passwordCompleted ? 1 : 0);
            Label(pageRoot, "Completed", string.Format(T("lab.progress"), completed), MainX, 752, 870, 85, 44, Accent, true);
            LaptopAction(run.Step == M08Step.Request ? "ui.start" : "ui.resume", 230, OpenChat, true);
            LaptopAction("app.sms.name", 370, () => Show(Page.Messages));
            LaptopAction("lab.home", 510, () => Show(Page.Lab));
        }

        private void LaptopChat()
        {
            LaptopHeader("contact.dominik.chat", "app.chat.name");
            var chat = LaptopContent();
            Bubble(chat, "m08.n1.msg1");
            Bubble(chat, "m08.n1.msg2");
            if (run.RefusedOnce)
            {
                Bubble(chat, "m08.msg.refused", true);
                Bubble(chat, "m08.n2.msg1");
                Bubble(chat, "m08.n2.msg2");
            }

            if (run.Step == M08Step.ConfirmSend)
            {
                Label(pageRoot, "Warning", T("tools.blind_warning"), ToolsX, 225, ToolsWidth, 198, 36, Warning, true);
                LaptopAction("tools.blind_warning.check", 440, () => Act(M08Choice.Verify), true);
                LaptopAction("tools.blind_warning.continue", 580, () => Act(M08Choice.Confirm));
                LaptopAction("ui.back", 720, () => Act(M08Choice.Cancel));
                return;
            }
            LaptopAction("tools.other_channel.name", 236, () => Act(M08Choice.Verify));
            LaptopAction(run.RefusedOnce ? "m08.n2.send" : "m08.n1.send", 380, () => Act(M08Choice.Send));
            LaptopAction(run.RefusedOnce ? "m08.n2.refuse" : "m08.n1.refuse", 524, () => Act(M08Choice.Refuse));
            Label(pageRoot, "Simulation help", T("ui.chat.hint"), ToolsX, 680, ToolsWidth, 170, 31, Muted);
        }

        private void LaptopMessages()
        {
            LaptopHeader("app.sms.name", "ui.sms.origin");
            var messages = LaptopContent();
            Bubble(messages, "m08.sms.code");
            Paragraph(messages, "ui.sms.hint", 44, Muted);
            if (run.Step == M08Step.Request || run.Step == M08Step.Pressure)
                LaptopAction("ui.sms.verify", 230, () => Act(M08Choice.Verify), true);
            else
                LaptopAction("ui.resume", 230, OpenChat, true);
        }

        private void LaptopVerification()
        {
            LaptopHeader("contact.dominik.phone", "ui.sms.known");
            var chat = LaptopContent();
            Paragraph(chat, "tools.other_channel.hint", 38, Muted);
            Bubble(chat, "m08.v.ask", true);
            Bubble(chat, "m08.v.reply1");
            Bubble(chat, "m08.v.reply2");
            LaptopAction("m08.v.warn", 236, () => Act(M08Choice.WarnClass));
            LaptopAction("m08.v.block", 380, () => Act(M08Choice.Report));
        }

        private void LaptopResult()
        {
            bool lost = run.Ending == M08Ending.Compromised;
            bool verified = run.Ending == M08Ending.Warned || run.Ending == M08Ending.Reported;
            string outcome = lost ? "m08.hacked" : verified ? "m08.verified" : "m08.refuse";
            LaptopHeader(outcome + ".title", "ui.result.indicator");
            var report = LaptopContent();
            var stats = Row(report, 150);
            Stat(stats, 0, "ui.result.account", lost ? "ui.result.lost" : "ui.result.safe", lost ? Warning : Teal);
            Stat(stats, 452, "ui.result.verified", verified ? "ui.result.yes" : "ui.result.no", verified ? Teal : Muted);
            Paragraph(report, "ui.result.feedback", 38, Accent, true);
            if (lost)
            {
                Bubble(report, "m08.hacked.notif1");
                Bubble(report, "m08.hacked.notif2");
                Bubble(report, "m08.hacked.msg");
            }
            else
            {
                Bubble(report, !verified ? "m08.refuse.next" : run.Ending == M08Ending.Warned
                    ? "m08.verified.next_warn" : "m08.verified.next_block");
            }
            Paragraph(report, outcome + ".explain", 44, Ink);
            Paragraph(report, "index.evidence.2_1." + (lost ? "send" : verified ? "refuse_verified" : "refuse"), 38, Muted);
            Picture(pageRoot, "Result badge", lost ? compromisedBadge : verified ? verifiedBadge : protectedBadge, ToolsX, 236, 145, 145);
            LaptopAction("ui.result.card", 423, () => Show(Page.Card), true);
            LaptopAction("ui.restart", 568, Restart);
        }

        private void LaptopAdvice(bool allTopics)
        {
            LaptopHeader(allTopics ? "lab.guide.title" : "ui.card.title", allTopics ? "lab.subtitle" : "m08.title");
            var advice = LaptopContent();
            Paragraph(advice, allTopics ? "m08.title" : "ui.card.prevention", 46, Accent, true);
            Bubble(advice, "card.m08.do.1");
            Bubble(advice, "card.m08.do.2");
            Bubble(advice, "card.m08.do.3");
            if (allTopics)
            {
                Paragraph(advice, "lab.links.title", 46, Accent, true);
                Bubble(advice, "lab.links.takeaway");
                Paragraph(advice, "lab.password.title", 46, Accent, true);
                Bubble(advice, "lab.password.tip.strong");
                Bubble(advice, "lab.guide.manager");
                LaptopAction("lab.back", 238, () => Show(Page.Lab), true);
            }
            else
            {
                Bubble(advice, "card.m08.set.1");
                Paragraph(advice, "ui.card.recovery", 46, Accent, true);
                Bubble(advice, "card.m08.if.1");
                Bubble(advice, "card.m08.if.2");
                LaptopAction("ui.result.return", 238, () => Show(Page.Result), true);
            }
        }

        private void LaptopLab()
        {
            LaptopHeader("lab.title", "lab.subtitle");
            var lessons = LaptopContent();
            Paragraph(lessons, "lab.intro", 50, Ink);
            Paragraph(lessons, "lab.links.summary", 42, Muted);
            Paragraph(lessons, "lab.password.summary", 42, Muted);
            Paragraph(lessons, "lab.guide.summary", 42, Muted);
            LaptopAction("lab.links.title", 235, () => Show(Page.Links), true);
            LaptopAction("lab.password.title", 375, () => Show(Page.Password));
            LaptopAction("lab.guide.title", 515, () => Show(Page.Guide));
        }

        private void LaptopLinks()
        {
            LaptopHeader("lab.links.title", "lab.subtitle");
            var main = LaptopContent();
            if (linkIndex == PracticeLinks.Length)
            {
                Paragraph(main, "lab.links.finished", 61, Ink, true);
                var score = Row(main, 120);
                Label(score, "Score", $"{linkCorrect} / {PracticeLinks.Length}", 0, 0, 860, 110, 99, Accent, true);
                Paragraph(main, "lab.links.takeaway", 45, Muted);
                LaptopAction("lab.retry", 234, ResetLinks, true);
                LaptopAction("lab.guide.title", 378, () => Show(Page.Guide));
                return;
            }

            string link = PracticeLinks[linkIndex];
            var info = Row(main, 100);
            Label(info, "Task number", string.Format(T("lab.links.progress"), linkIndex + 1, PracticeLinks.Length),
                0, 0, 860, 92, 54, Accent, true);
            var pair = Row(main, 171);
            Label(pair, "Expected domain", string.Format(T("lab.links.expected"), ExpectedDomain), 0, 0, 870, 78, 41, Muted);
            Label(pair, "Address", link, 0, 81, 870, 89, 45, Ink, true);
            if (!linkInspected)
            {
                Paragraph(main, "lab.links.instructions", 42, Muted);
                LaptopAction("lab.links.inspect", 232, InspectLink, true);
                return;
            }

            Paragraph(main, "lab.links.host", 35, Muted, true);
            var host = Row(main, 75);
            Label(host, "Domain", new Uri(link).Host, 0, 0, 870, 72, 48, Ink, true);
            if (!linkAnswered)
            {
                Paragraph(main, "lab.links.question", 44, Ink);
                LaptopAction("lab.links.trusted", 232, () => AnswerLink(true));
                LaptopAction("lab.links.suspicious", 376, () => AnswerLink(false));
                return;
            }

            Paragraph(main, lastLinkCorrect ? "lab.links.correct" : "lab.links.incorrect", 45, lastLinkCorrect ? Teal : Warning, true);
            Paragraph(main, LinkLessons[linkIndex], 42, Ink);
            LaptopAction("lab.next", 232, AdvanceLink, true);
        }

        private void LaptopPassword()
        {
            LaptopHeader("lab.password.title", "lab.subtitle");
            Label(pageRoot, "Privacy", T("lab.password.privacy"), MainX, 225, 870, 143, 43, Ink);
            var bg = Panel(pageRoot, "Password input", MainX, 398, 870, 116, Color.white);
            bg.raycastTarget = true;
            var input = bg.gameObject.AddComponent<TMP_InputField>();
            var viewport = Box(bg.rectTransform, "Input viewport", 26, 10, 816, 96);
            viewport.gameObject.AddComponent<RectMask2D>();
            input.targetGraphic = bg;
            input.textViewport = viewport;
            input.textComponent = Label(viewport, "Characters", "", 0, 0, 816, 96, 48, Ink);
            input.placeholder = Label(viewport, "Prompt", T("lab.password.placeholder"), 0, 0, 816, 96, 39, Muted);
            input.contentType = TMP_InputField.ContentType.Password;
            input.characterLimit = 96;
            var feedback = Label(pageRoot, "Strength", "", MainX, 566, 870, 68, 59, Accent, true);
            var guidance = Label(pageRoot, "Advice", "", MainX, 655, 870, 195, 43, Muted);
            void UpdateSample(string sample)
            {
                PasswordLevel level = SafetyLab.AssessPassword(sample);
                string key = level.ToString().ToLowerInvariant();
                feedback.text = T("lab.password.level." + key);
                guidance.text = T("lab.password.tip." + key);
                if (level == PasswordLevel.Strong) passwordCompleted = true;
            }
            input.onValueChanged.AddListener(UpdateSample);
            UpdateSample("");
            LaptopAction("lab.password.sample1", 234, () => input.text = PasswordSamples[0]);
            LaptopAction("lab.password.sample2", 370, () => input.text = PasswordSamples[1]);
            LaptopAction("lab.password.sample3", 506, () => input.text = PasswordSamples[2]);
            LaptopAction("lab.password.clear", 694, () => input.text = "");
        }

        private void LaptopSettings()
        {
            LaptopHeader("ui.settings", "lab.subtitle");
            Label(pageRoot, "Language", T("ui.language"), MainX, 227, 870, 78, 47, Ink, true);
            ButtonAt(pageRoot, "Slovenčina", MainX, 344, 412, 113, () => SetLanguage(false), !inEnglish, literal: true);
            ButtonAt(pageRoot, "English", 785, 344, 412, 113, () => SetLanguage(true), inEnglish, literal: true);
            Label(pageRoot, "Sound", T("ui.sound"), MainX, 516, 870, 78, 47, Ink, true);
            ButtonAt(pageRoot, soundEnabled ? "ui.sound.on" : "ui.sound.off", MainX, 625, 420, 116, ToggleSound);
#if UNITY_STANDALONE && !UNITY_EDITOR
            LaptopAction("ui.quit", 741, Application.Quit);
#endif
        }
    }
}
