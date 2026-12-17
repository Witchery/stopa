using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Stopa
{
    public sealed partial class StopaPhone
    {
        private LaptopArtwork artwork;
        private int selectedMail = -1;
        private int webTab = -1;
        private const int FairTab = 5;
        private const int GalleryTab = 0;
        private bool mailDelivered;
        private float mailTime = -1;
        private float alertUntil;
        private string alertKey;
        private RectTransform desktopAlert;
        private bool hoverLink;
        private float hoverStarted;
        private TMP_InputField accountBox;
        private TMP_InputField passwordBox;
        private bool showAddress;
        private int photo = -1;

        private static readonly string[] MailIds = { "club", "grades", "store", "library", "support" };
        private static readonly string[] Senders =
        {
            "galeria@foto.klub.stopa.example", "oznamy@ziacka.zs-slnecna.example",
            "bonus@herny-obchod-bonus.example", "vypozicky@mestska-kniznica.example", "podpora@skolsky-ucet-overenie.example"
        };
        private static readonly string[] Sites =
        {
            "foto.klub.stopa.example/galeria/devin", "ziacka.zs-slnecna.example/znamky",
            "herny-obchod.bonus-mince.example/vyzdvihnut", "mestska-kniznica.example/konto",
            "skolsky-ucet.overenie-prihlasenia.example/login", "veltrh-skol.example"
        };
        private static readonly string[] Photos = { "castle", "river", "bus", "forest", "lookout", "picnic", "map", "sunset" };
        private readonly bool[] mailRead = new bool[5];
        private readonly InboxDecisions decisions = new();
        private string MailText(int id, string field) => T("pc." + MailIds[id] + "." + field);
        private bool OfficialClub => trustedCases.Contains("m09");
        private string MailAddress(int id) => id == GalleryTab && !OfficialClub ? "galeria@klub-stopa.example" : Senders[id];
        private string PageAddress(int id) => id == GalleryTab && !OfficialClub ? "foto.klub-stopa.example/galeria/devin" : Sites[id];
        private bool InInbox(int id) => id == 0 ? mailDelivered && !(actionCases.TryGetValue("m09", out var r) && r.HasAction("report_invite"))
            : !decisions.Removed(id);
        private int UnreadMail
        {
            get
            {
                int count = 0;
                for (int i = 0; i < MailIds.Length; i++)
                    if (InInbox(i) && !mailRead[i]) count++;
                return count;
            }
        }

        private void DesktopImage(RectTransform parent, string id, float x, float y, float w, float h)
        {
            var texture = artwork != null ? artwork.Find(id) : null;
            if (texture == null) return;
            var raw = Box(parent, id, x, y, w, h).gameObject.AddComponent<RawImage>();
            raw.texture = texture;
            raw.raycastTarget = false;
        }

        private void EnsureWebCase(string id)
        {
            activeCase = id;
            if (!HasCaseRun(id)) PrepareCase();
        }

        private void UpdateDesktop()
        {
            if (!laptopMode || MenuOpen || DebriefOpen || !deviceMargin.gameObject.activeInHierarchy) return;
            if (!mailDelivered && mailTime >= 0 && Time.unscaledTime >= mailTime && currentPage is Page.Home or Page.Mail)
            {
                mailDelivered = true;
                EnsureWebCase("m09");
                DesktopAlert("pc.club.subject");
                Show(currentPage);
                SaveProgress();
            }
            if (desktopAlert != null && Time.unscaledTime >= alertUntil)
            {
                Destroy(desktopAlert.gameObject);
                alertKey = null;
            }
            if (hoverLink && currentPage == Page.Mail && selectedMail == 0 && Time.unscaledTime - hoverStarted >= 1)
            {
                hoverLink = false;
                InspectInvitation();
            }
        }

        private void DesktopAlert(string key)
        {
            alertKey = key;
            alertUntil = Time.unscaledTime + 7;
            PlayNewMail();
        }

        private void DrawDesktopAlert()
        {
            if (alertKey == null || Time.unscaledTime >= alertUntil) return;
            var notification = Panel(pageRoot, "Mail notification", 1042, 717, 605, 181, Color.white);
            desktopAlert = notification.rectTransform;
            bool invite = alertKey == "pc.club.subject";
            AddButton(notification, () =>
            {
                alertKey = null;
                if (invite) ReadMail(0);
                else Destroy(notification.gameObject);
            }, false);
            DesktopImage(desktopAlert, "mail", 25, 50, 76, 76);
            Label(desktopAlert, "From", T(invite ? "pc.club.name" : "pc.notice"), 120, 15, 455, 51, 32, Teal, true);
            Label(desktopAlert, "Subject", T(alertKey), 120, 66, 460, 103, 30, Ink);
        }

        private void ReadMail(int id)
        {
            if (id == 0)
            {
                EnsureWebCase("m09");
                mailDelivered = true;
                if (alertKey == "pc.club.subject") alertKey = null;
            }
            selectedMail = id;
            mailRead[id] = true;
            SaveProgress();
            Show(Page.Mail);
        }

        private void DrawMail()
        {
            Label(pageRoot, "Inbox", T("pc.inbox"), 15, 18, 535, 73, 48, Ink, true);
            Label(pageRoot, "Identity", T("pc.identity"), 15, 90, 570, 52, 29, Muted);
            Rule(pageRoot, "Divider", 605, 34, 3, 848, Seam);
            int y = 163;
            for (int i = 0; i < MailIds.Length; i++)
            {
                int id = i;
                if (!InInbox(id)) continue;
                var row = Panel(pageRoot, "Email " + MailIds[id], 5, y, 578, 126, Color.white);
                AddButton(row, () => ReadMail(id), false);
                var content = row.rectTransform;
                DesktopImage(content, "avatar-" + MailIds[id], 22, 29, 66, 66);
                if (id == selectedMail) Rule(content, "Selected", 1, 10, 7, 106, Teal);
                if (!mailRead[id]) Circle(content, "Unread", 543, 20, 17, Teal);
                Label(content, "Sender", MailText(id, "name"), 105, 8, 427, 54, 31, Ink, !mailRead[id]);
                var summary = Label(content, "Subject", MailText(id, "subject"), 105, 64, 454, 48, 27, Muted);
                summary.textWrappingMode = TextWrappingModes.NoWrap;
                summary.overflowMode = TextOverflowModes.Ellipsis;
                y += 137;
            }
            if (selectedMail < 0 || !InInbox(selectedMail))
            {
                DesktopImage(pageRoot, "mail", 1068, 320, 132, 132);
                Label(pageRoot, "Select", T("pc.select"), 664, 479, 940, 80, 36, Muted, false, TextAlignmentOptions.Center);
                return;
            }
            int selected = selectedMail;
            Label(pageRoot, "Subject", MailText(selected, "subject"), 665, 21, 975, 136, 45, Ink, true);
            DesktopImage(pageRoot, "avatar-" + MailIds[selected], 665, 181, 84, 84);
            Label(pageRoot, "From", MailText(selected, "name"), 778, 166, 845, 55, 33, Ink, true);
            Label(pageRoot, "Address", MailAddress(selected), 778, 221, 845, 51, 29, Muted);
            Label(pageRoot, "Body", MailText(selected, "body"), 668, 295, 935, 242, 35, Ink, false, TextAlignmentOptions.TopLeft);
            var open = ButtonAt(pageRoot, MailText(selected, "link"), 667, 560, 542, 87, () => FollowMail(selected), true, true, 32);
            var status = Label(pageRoot, "Link destination", "", 666, 810, 985, 64, 28, Teal);
            var trigger = open.gameObject.AddComponent<EventTrigger>();
            void Listen(EventTriggerType type, Action callback)
            {
                var entry = new EventTrigger.Entry { eventID = type };
                entry.callback.AddListener(_ => callback());
                trigger.triggers.Add(entry);
            }
            Listen(EventTriggerType.PointerEnter, () =>
            {
                status.text = "https://" + PageAddress(selected);
                hoverLink = true;
                hoverStarted = Time.unscaledTime;
            });
            Listen(EventTriggerType.PointerExit, () => { hoverLink = false; status.text = ""; });
            if (selected != 0 || !IsCaseCompleted("m09"))
                ButtonAt(pageRoot, "pc.report", 666, 693, 473, 78, () => RemoveMail(selected, true), fontSize:30);
            if (selected != 0)
                ButtonAt(pageRoot, "pc.delete", 1164, 693, 315, 78, () => RemoveMail(selected, false), fontSize:30);
        }

        private void InspectInvitation()
        {
            EnsureWebCase("m09");
            if (!IsCaseCompleted("m09") && !actionCases["m09"].HasAction("inspect_domain"))
                RecordCaseStep("inspect_domain");
        }

        private void RemoveMail(int id, bool report)
        {
            if (id == 0)
            {
                EnsureWebCase("m09");
                RecordCaseStep("report_invite");
                if (webTab == 0) webTab = -1;
            }
            else DecideMail(id, report ? InboxDecisions.Report : InboxDecisions.Delete);
            selectedMail = -1;
            Show(Page.Mail);
        }

        private void FollowMail(int id)
        {
            LeaveGallery(id);
            if (id == 0)
            {
                EnsureWebCase("m09");
                if (!IsCaseCompleted("m09")) RecordCaseStep("open_link");
            }
            else DecideMail(id, InboxDecisions.Open);
            OpenTab(id);
        }

        private void DecideMail(int id, int action)
        {
            decisions.Record(id, action);
            if (decisions.Finished)
            {
                RecordScore("4.2", decisions.Score);
                CompleteTraining(TrainingTask.Links);
            }
            SaveProgress();
        }
    }
}
