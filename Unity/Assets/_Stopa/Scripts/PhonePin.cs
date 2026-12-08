namespace Stopa
{
    internal enum PinAttempt { ReadNote, Incorrect, Unlocked }

    internal sealed class PhonePin
    {
        internal bool Unlocked { get; private set; }
        internal bool NoteSeen { get; private set; }

        internal PhonePin(bool unlocked)
        {
            Unlocked = unlocked;
        }

        internal void ReadNote() => NoteSeen = true;

        internal PinAttempt Attempt(string digits)
        {
            if (Unlocked) return PinAttempt.Unlocked;
            if (digits != "4219") return NoteSeen ? PinAttempt.Incorrect : PinAttempt.ReadNote;
            Unlocked = true;
            return PinAttempt.Unlocked;
        }
    }
}
