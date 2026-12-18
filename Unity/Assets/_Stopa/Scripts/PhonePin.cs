namespace Stopa
{
    internal enum PinAttempt { Incorrect, Unlocked }

    // PIN Tomášovho telefónu (C, R20, R23): 19. 4. z pohľadnice. Odomknutie platí iba v pamäti.
    internal sealed class PhonePin
    {
        internal const string Code = "1904";
        internal const int AttemptsBeforeWait = 5;

        internal bool Unlocked { get; private set; }
        internal int Attempts { get; private set; }
        internal int Wrong { get; private set; }

        internal PhonePin(bool unlocked)
        {
            Unlocked = unlocked;
        }

        internal PinAttempt Attempt(string digits)
        {
            if (Unlocked) return PinAttempt.Unlocked;
            Attempts++;
            if (digits != Code)
            {
                Wrong++;
                return PinAttempt.Incorrect;
            }
            Unlocked = true;
            return PinAttempt.Unlocked;
        }

        internal bool MustWait => Wrong > 0 && Wrong % AttemptsBeforeWait == 0;
    }
}
