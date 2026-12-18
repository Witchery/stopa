namespace Stopa
{
    internal enum ComicIcon { Player, Trickster, Shield, Code, Search, Key }
    internal enum OutcomeMotion { Transfer, Block, Takeover, Celebrate, Spread, Verify }

    internal readonly struct OutcomeBeat
    {
        internal readonly string Caption;
        internal readonly ComicIcon Left;
        internal readonly ComicIcon Right;
        internal readonly OutcomeMotion Motion;

        internal OutcomeBeat(string caption, ComicIcon left, ComicIcon right, OutcomeMotion motion)
        {
            Caption = "story." + caption;
            Left = left;
            Right = right;
            Motion = motion;
        }
    }

    internal static class OutcomeStoryboard
    {
        private static readonly OutcomeBeat Checked = new("checked", ComicIcon.Player, ComicIcon.Search, OutcomeMotion.Verify);
        private static readonly OutcomeBeat Safe = new("safe", ComicIcon.Player, ComicIcon.Shield, OutcomeMotion.Celebrate);

        private static readonly OutcomeBeat[] Compromised =
        {
            new("sent", ComicIcon.Player, ComicIcon.Trickster, OutcomeMotion.Transfer),
            new("taken", ComicIcon.Player, ComicIcon.Trickster, OutcomeMotion.Takeover),
            new("spread", ComicIcon.Trickster, ComicIcon.Player, OutcomeMotion.Spread)
        };

        private static readonly OutcomeBeat[] Protected =
        {
            new("kept", ComicIcon.Player, ComicIcon.Shield, OutcomeMotion.Block),
            Safe,
            new("others", ComicIcon.Trickster, ComicIcon.Player, OutcomeMotion.Spread)
        };

        private static readonly OutcomeBeat[] Warned =
        {
            Checked, Safe,
            new("warned", ComicIcon.Player, ComicIcon.Shield, OutcomeMotion.Spread)
        };

        private static readonly OutcomeBeat[] Reported =
        {
            Checked, Safe,
            new("blocked", ComicIcon.Shield, ComicIcon.Trickster, OutcomeMotion.Block)
        };

        internal static OutcomeBeat[] For(M08Ending ending) => ending switch
        {
            M08Ending.Compromised => Compromised,
            M08Ending.Verified => Warned,
            M08Ending.Blocked => Reported,
            _ => Protected
        };
    }

    internal sealed class SafetyDeck
    {
        private static readonly (string topic, ComicIcon icon, int right) Code = ("code", ComicIcon.Code, 0);
        private static readonly (string topic, ComicIcon icon, int right) Verify = ("verify", ComicIcon.Search, 1);
        private static readonly (string topic, ComicIcon icon, int right)[] StoryCards =
        {
            Code, Verify, ("recover", ComicIcon.Key, 0)
        };
        private static readonly (string topic, ComicIcon icon, int right)[] TrainingCards =
        {
            Code, Verify, ("link", ComicIcon.Search, 1), ("password", ComicIcon.Key, 0)
        };

        private readonly (string topic, ComicIcon icon, int right)[] cards;
        internal int Index { get; private set; }
        internal int Count => cards.Length;
        internal string Topic => cards[Index].topic;
        internal ComicIcon Icon => cards[Index].icon;
        internal bool? Correct { get; private set; }
        internal bool Finished => Correct == true && Index == Count - 1;

        internal SafetyDeck(bool training) => cards = training ? TrainingCards : StoryCards;

        internal void Answer(int option)
        {
            if (Correct == null) Correct = option == cards[Index].right;
        }

        internal void Retry()
        {
            if (Correct == false) Correct = null;
        }

        internal bool Advance()
        {
            if (Correct != true || Finished) return false;
            Index++;
            Correct = null;
            return true;
        }
    }
}
