using Stopa;
using System;
using System.IO;
using System.Linq;
var resources = Path.Combine(AppContext.BaseDirectory, "Cases");
ActionScenarioDefinition Load(string name) => ActionScenarioDefinition.Parse(File.ReadAllText(Path.Combine(resources, name + ".json")));
var def = Load("m08");
int count = 0;
void Check(bool ok, string name) { if (!ok) throw new Exception(name); Console.WriteLine(++count + " PASS " + name); }
var run = new M08Run(def);
Check(run.Tick(3) == null, "no new message at 3s");
Check(run.Core.PendingEvents.Any(e => e.Channel == "chat_dominik" && e.DueTime == 4 && e.Kind == "chat_reply"), "first reply pending before 4s");
foreach (var item in new[] { (1, "chat_dominik"), (1, "sms"), (3, "chat_dominik"), (37, "chat_dominik") })
    Check(run.Tick(item.Item1).Single().Channel == item.Item2, "delivery " + item.Item2 + " at " + run.Core.Elapsed + "s");
foreach (var action in new[] { "block_contact", "report_contact" })
{
    run = new M08Run(def);
    run.Tick(4);
    Check(run.Perform(action, out _, out _), action);
    Check(!run.Core.PendingEvents.Any(e => e.Channel == "chat_dominik"), "no pending after " + action);
    Check(run.Tick(60).All(e => e.Channel != "chat_dominik"), "no further reply");
    Check(run.Finish(out _).Points == 2, "2 points");
}
run = new M08Run(def);
string text = "Šťastný deň • čučoriedky!";
Check(run.SendMessage("reply_dominik", text, out _, out _) && run.PlayerTexts("chat_dominik").Single() == text, "diacritics in session");
Check(!run.Snapshot().ToString().Contains("čučoriedky"), "draft message absent in snapshot");
run.Finish(out _);
var before = run.Snapshot().ToString();
Check(!run.Perform("block_contact", out _, out _) && !run.Perform("report_contact", out _, out _) && !run.Perform("snap_call", out _, out _), "closed morning ignores actions");
Check(run.Snapshot().ToString() == before, "no change after end");
foreach (int secs in new[] { 0, 9, 16, 25 })
{
    run = new M08Run(def); run.Tick(9);
    run.SendMessage("reply_dominik", "privacy-test 482913", out _, out _); run.Tick(secs);
    var ev = run.Finish(out _);
    Check(ev.Score == 0, "compromise score " + secs);
    Check(run.Core.FiredEvents.Count(f => f.Channel == "system") == 2, "both account alerts");
    Check(run.Core.FiredEvents.Count(f => f.TextKey == "live.m08.kika.money") == 1, "Kika once");
    var restored = new M08Run(def);
    Check(!run.Snapshot().ToString().Contains("privacy-test") && restored.Restore(run.Snapshot()) && restored.Core.FiredEvents.Count(f => f.Channel == "system" || f.TextKey == "live.m08.kika.money") == 3, "privacy + restore");
}
foreach (bool trusted in new[] { true, false })
{
    foreach (bool inspect in new[] { true, false })
    {
        foreach (string finish in new[] { "close_page", "report_invite", "sign_in" })
        {
            var def9 = Load("m09");
            var m = new ActionScenarioRun(def9, trusted);
            if (inspect) m.RecordAction("inspect_domain", trusted, out _, out _);
            if (finish != "report_invite") m.RecordAction("open_link", trusted, out _, out _);
            m.RecordAction(finish, trusted, out _, out _);
            int expected = trusted ? (finish == "sign_in" && inspect ? 100 : 67) : finish == "sign_in" ? 0 : inspect ? 100 : 67;
            Check(m.Complete(trusted).Score == expected, $"M09 {trusted} {inspect} {finish}");
        }
        foreach (string finish in new[] { "deny", "allow_once" })
        {
            var def1 = Load("s01");
            var m = new ActionScenarioRun(def1, trusted);
            if (inspect) m.RecordAction("check_context", trusted, out _, out _);
            m.RecordAction(finish, trusted, out _, out _);
            var ev = m.Complete(trusted);
            int expected = (!trusted && finish == "allow_once") ? 0 : inspect && trusted == (finish == "allow_once") ? 100 : 67;
            Check(ev.Score == expected, $"S01 {trusted} {inspect} {finish}");
        }
    }
}
for (int i = 0; i < 81; i++)
{
    int combo = i, total = 0;
    var emails = new InboxDecisions();
    for (int id = 1; id <= 4; id++)
    {
        int choice = 1 + combo % 3;
        combo /= 3;
        emails.Record(id, choice);
        if ((choice == 1) == (id == 1 || id == 3)) total += 25;
        if (emails.Finished != (id == 4)) throw new Exception("premature decision");
    }
    var inbox = new InboxDecisions();
    inbox.Restore(emails.Snapshot());
    for (int id = 1; id <= 4; id++) inbox.Record(id, InboxDecisions.Report);
    Check(emails.Score == total && inbox.Score == total && inbox.Finished, "M13 combination " + i);
}
