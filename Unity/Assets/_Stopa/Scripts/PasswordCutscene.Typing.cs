using UnityEngine;

namespace Stopa
{
    internal sealed partial class PasswordCutscene
    {
        private const float KeyTop = DeskTop + .0285f;
        private const float KeyTravel = .0035f;
        private const float TapApproach = .135f;
        private const float TapHold = .044f;
        private const float TapRelease = .115f;

        // Beat times denote contact. Both the rig and the keyboard sample this track.
        private static readonly Keystroke[][] TypingTracks =
        {
            new[]
            {
                new Keystroke(.86f, 2, 6, 0), new Keystroke(1.39f, 3, 4, 1),
                new Keystroke(1.96f, 2, 7, 0), new Keystroke(2.46f, 4, 5, 1),
                new Keystroke(3.05f, 1, 7, 0), new Keystroke(3.59f, 3, 4, 1),
                new Keystroke(4.18f, 4, 6, 0), new Keystroke(4.73f, 2, 5, 1)
            },
            new[]
            {
                new Keystroke(1.13f, 3, 10, 0), new Keystroke(1.69f, 2, 13, 1),
                new Keystroke(2.18f, 1, 10, 0), new Keystroke(2.76f, 3, 14, 1),
                new Keystroke(3.32f, 4, 11, 0), new Keystroke(3.88f, 2, 13, 1),
                new Keystroke(4.45f, 3, 9, 0), new Keystroke(5.08f, 1, 12, 1)
            }
        };

        internal static int TypedCharacters(float time, int total)
        {
            int count = 0;
            foreach (var track in TypingTracks)
                foreach (var stroke in track)
                    if (time >= stroke.Time) count++;
            int strokes = TypingTracks[0].Length + TypingTracks[1].Length;
            return (total * count + strokes - 1) / strokes;
        }

        internal static void AddTypingSound(float[] samples, int rate, System.Random random)
        {
            foreach (var track in TypingTracks)
                foreach (var stroke in track)
                {
                    int start = Mathf.RoundToInt(stroke.Time * rate);
                    int length = Mathf.RoundToInt(.041f * rate);
                    for (int i = 0; i < length && start + i < samples.Length; i++)
                    {
                        float time = i / (float)rate;
                        float noise = (float)random.NextDouble() * 2 - 1;
                        float click = noise * Mathf.Exp(-time * 138);
                        float knock = Mathf.Sin(time * 1382) * Mathf.Exp(-time * 114);
                        samples[start + i] += click * .16f + knock * .067f;
                    }
                }
        }

        private static HandBeat TypingAt(int side, float time)
        {
            var track = TypingTracks[side];
            for (int i = 0; i < track.Length; i++)
            {
                var stroke = track[i];
                if (time <= stroke.Time + TapHold + TapRelease)
                {
                    var previous = i == 0 ? stroke : track[i - 1];
                    float glide = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(
                        previous.Time + TapHold + TapRelease, stroke.Time - TapApproach, time));
                    float pressure = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(stroke.Time - TapApproach, stroke.Time, time))
                        * (1 - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(stroke.Time + TapHold, stroke.Time + TapHold + TapRelease, time)));
                    return new HandBeat(previous, stroke, i == 0 ? 1 : glide, pressure);
                }
            }
            var last = track[track.Length - 1];
            return new HandBeat(last, last, 1, 0);
        }

        private readonly struct Keystroke
        {
            internal readonly float Time;
            internal readonly int Row;
            internal readonly int Column;
            internal readonly int Digit;

            internal Keystroke(float time, int row, int column, int digit)
            {
                Time = time;
                Row = row;
                Column = column;
                Digit = digit;
            }

            internal Vector3 Key => KeyPosition(Row, Column);
        }

        private readonly struct HandBeat
        {
            internal readonly Keystroke Previous;
            internal readonly Keystroke Stroke;
            internal readonly float Glide;
            internal readonly float Pressure;

            internal HandBeat(Keystroke previous, Keystroke stroke, float glide, float pressure)
            {
                Previous = previous;
                Stroke = stroke;
                Glide = glide;
                Pressure = pressure;
            }
        }
    }
}
