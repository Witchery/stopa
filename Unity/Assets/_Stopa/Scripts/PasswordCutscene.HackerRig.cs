using System;
using System.Collections.Generic;
using UnityEngine;

namespace Stopa
{
    internal sealed partial class PasswordCutscene
    {
        // The supplied FBX already has skin weights and fingers. Pose it against the
        // same keyboard used by the cutscene instead of moving the model as one piece.
        private sealed class HackerRig
        {
            private readonly Transform set;
            private readonly Transform spine;
            private readonly Transform head;
            private readonly Limb[] legs = new Limb[2];
            private readonly Limb[] arms = new Limb[2];
            private readonly Finger[,] digits = new Finger[2, 4];
            private readonly Finger[] thumbs = new Finger[2];
            private readonly Quaternion[] palmBindRotations = new Quaternion[2];
            private readonly Vector3[,] knuckleOffsets = new Vector3[2, 4];
            private readonly (Transform bone, Quaternion neutral)[] rest;
            // Distances from each last joint to the pad on the supplied mesh.
            private static readonly float[,] PadLengths =
            {
                { .029f, .032f, .030f, .026f },
                { .025f, .027f, .024f, .023f }
            };

            private HackerRig(Transform actor, Transform set, Dictionary<string, Transform> joints)
            {
                this.set = set;
                spine = joints["spine1"];
                head = joints["head"];
                Vector3 hip = set.InverseTransformPoint(joints["hips"].position);
                // Calibrated to the supplied skin's contact at the cushion and boot soles.
                actor.localPosition = new Vector3(SeatCenter.x, .647f, SeatCenter.z + .015f) - hip;

                var neutral = new List<(Transform, Quaternion)> { (spine, spine.localRotation), (head, head.localRotation) };
                foreach (string prefix in new[] { "l", "r" })
                {
                    var arm = new Limb(joints[prefix + "arm"], joints[prefix + "forearm"], joints[prefix + "hand"]);
                    int side = arm.Upper.position.x < actor.position.x ? 0 : 1;
                    arms[side] = arm;
                    legs[side] = new Limb(joints[prefix + "leg"], joints[prefix + "knee"], joints[prefix + "foot"]);
                    foreach (var limb in new[] { arms[side], legs[side] })
                    {
                        neutral.Add((limb.Upper, limb.Upper.localRotation));
                        neutral.Add((limb.Hinge, limb.Hinge.localRotation));
                        neutral.Add((limb.End, limb.End.localRotation));
                    }

                    var names = new[] { "index", "middle", "ring", "pinky" };
                    for (int digit = 0; digit < names.Length; digit++)
                    {
                        string key = prefix + names[digit];
                        var finger = new Finger(joints[key + "1"], joints[key + "2"], joints[key + "3"], PadLengths[side, digit]);
                        digits[side, digit] = finger;
                        neutral.Add((finger.Start, finger.Start.localRotation));
                        neutral.Add((finger.Middle, finger.Middle.localRotation));
                        neutral.Add((finger.LastJoint, finger.LastJoint.localRotation));
                    }
                    var thumb = new Finger(joints[prefix + "thumb1"], joints[prefix + "thumb2"], joints[prefix + "thumb3"], .026f);
                    thumbs[side] = thumb;
                    neutral.Add((thumb.Start, thumb.Start.localRotation));
                    neutral.Add((thumb.Middle, thumb.Middle.localRotation));
                    neutral.Add((thumb.LastJoint, thumb.LastJoint.localRotation));

                    float outward = side == 0 ? -1 : 1;
                    var index = digits[side, 0].Start.position;
                    var pinky = digits[side, 3].Start.position;
                    Vector3 towardFingers = (index + pinky) * .5f - arm.End.position;
                    Vector3 palmNormal = Vector3.Cross(towardFingers, index - pinky) * -outward;
                    Quaternion toPalm = Quaternion.Inverse(Quaternion.LookRotation(towardFingers, palmNormal));
                    palmBindRotations[side] = toPalm * arm.End.rotation;
                    for (int digit = 0; digit < names.Length; digit++)
                        knuckleOffsets[side, digit] = toPalm * (digits[side, digit].Start.position - arm.End.position);
                }
                rest = neutral.ToArray();
            }

            internal static HackerRig Create(GameObject model, Transform set)
            {
                if (model == null) return null;
                var actor = UnityEngine.Object.Instantiate(model, set).transform;
                actor.name = "Cyberpunk hacker";
                actor.localPosition = Vector3.zero;
                actor.localRotation = Quaternion.identity;
                actor.localScale = Vector3.one;
                actor.gameObject.SetActive(true);
                var joints = new Dictionary<string, Transform>(StringComparer.OrdinalIgnoreCase);
                foreach (Transform node in actor.GetComponentsInChildren<Transform>(true))
                    joints.TryAdd(node.name.Replace(" ", "").Replace("_", ""), node);

                try
                {
                    var rig = new HackerRig(actor, set, joints);
                    foreach (var mesh in actor.GetComponentsInChildren<SkinnedMeshRenderer>())
                        mesh.updateWhenOffscreen = true;
                    return rig;
                }
                catch (KeyNotFoundException)
                {
                    actor.gameObject.SetActive(false);
                    UnityEngine.Object.Destroy(actor.gameObject);
                    Debug.LogWarning("Cyberpunk hacker model is missing expected animation joints.");
                    return null;
                }
            }

            internal void Pose(float time)
            {
                foreach (var pose in rest)
                    pose.bone.localRotation = pose.neutral;

                float breathing = Mathf.Sin(time * 2.7f);
                spine.rotation = Quaternion.AngleAxis(14f + breathing * 1.3f, Vector3.right) * spine.rotation;
                head.rotation = Quaternion.Euler(-9f + breathing * 1.5f, -8f + Mathf.Sin(time * 1.1f) * 6f, -3f) * head.rotation;

                for (int side = 0; side < arms.Length; side++)
                {
                    float outward = side == 0 ? -1 : 1;
                    Limb leg = legs[side];
                    Quaternion shoe = leg.End.rotation;
                    leg.Aim(Point(SeatCenter.x + outward * .16f, .123f, -.29f),
                        Point(SeatCenter.x + outward * .19f, .52f, -.20f));
                    leg.End.rotation = shoe;

                    Type(side, outward, TypingAt(side, time));
                }
            }

            private void Type(int side, float outward, HandBeat beat)
            {
                var palm = Quaternion.LookRotation(new Vector3(-outward * .13f, -.07f, 1), Vector3.up);
                palm *= Quaternion.Euler(beat.Pressure * 4, 0, outward * (2 - beat.Pressure * 3));
                Vector3 previous = WristAt(side, beat.Previous, palm);
                Vector3 next = WristAt(side, beat.Stroke, palm);
                Vector3 wrist = Vector3.Lerp(previous, next, beat.Glide);
                wrist.y += Mathf.Sin(beat.Glide * Mathf.PI) * .011f - beat.Pressure * .009f;
                var arm = arms[side];
                arm.Aim(set.TransformPoint(wrist), Point(SeatCenter.x + outward * .27f, .79f, -.78f));
                arm.End.rotation = palm * palmBindRotations[side];

                for (int digit = 0; digit < digits.GetLength(1); digit++)
                {
                    var finger = digits[side, digit];
                    Vector3 tip = finger.Start.position + palm * new Vector3(outward * (digit - 1.5f) * .008f, 0, finger.Length * .81f);
                    tip.y = KeyTop + .027f + digit * .002f;
                    float press = digit == beat.Stroke.Digit ? beat.Pressure : 0;
                    if (press > 0)
                    {
                        Vector3 contact = set.TransformPoint(beat.Stroke.Key);
                        contact.y = KeyTop - KeyTravel * press + (side == 0 ? .005f : .0065f);
                        tip = Vector3.Lerp(tip, contact, press);
                    }
                    Vector3 distalDirection = palm * new Vector3(0, -.26f - press * .19f, 1).normalized;
                    finger.Reach(tip, distalDirection);
                }

                var thumb = thumbs[side];
                Vector3 thumbTip = thumb.Start.position + palm * new Vector3(-outward * .032f, 0, .041f);
                thumbTip.y = KeyTop + .013f + beat.Pressure * .005f;
                thumb.Reach(thumbTip, palm * new Vector3(-outward * .65f, -.08f, 1).normalized);
            }

            private Vector3 WristAt(int side, Keystroke stroke, Quaternion palm)
            {
                Vector3 wrist = stroke.Key - palm * (knuckleOffsets[side, stroke.Digit] + Vector3.forward * .042f);
                wrist.y = KeyTop + .045f;
                return wrist;
            }

            private Vector3 Point(float x, float y, float z) => set.TransformPoint(new Vector3(x, y, z));

            private static void AimBone(Transform bone, Transform child, Vector3 direction)
            {
                bone.rotation = Quaternion.FromToRotation(child.position - bone.position, direction) * bone.rotation;
            }

            private readonly struct Finger
            {
                internal readonly Transform Start;
                internal readonly Transform Middle;
                internal readonly Transform LastJoint;
                private readonly Limb knuckles;
                private readonly Vector3 distalAxis;
                private readonly float padLength;
                internal readonly float Length;

                internal Finger(Transform start, Transform middle, Transform tip, float padLength)
                {
                    Start = start;
                    Middle = middle;
                    LastJoint = tip;
                    knuckles = new Limb(start, middle, tip);
                    Vector3 forward = (tip.position - middle.position).normalized;
                    distalAxis = Quaternion.Inverse(tip.rotation) * forward;
                    this.padLength = padLength;
                    Length = Vector3.Distance(middle.position, start.position) + Vector3.Distance(tip.position, middle.position) + padLength;
                }

                internal void Reach(Vector3 pad, Vector3 distalDirection)
                {
                    Vector3 joint = pad - distalDirection * padLength;
                    knuckles.Aim(joint, Start.position + Vector3.up * .08f + Vector3.forward * .035f);
                    LastJoint.rotation = Quaternion.FromToRotation(LastJoint.rotation * distalAxis, distalDirection) * LastJoint.rotation;
                }
            }

            private readonly struct Limb
            {
                internal readonly Transform Upper;
                internal readonly Transform Hinge;
                internal readonly Transform End;
                private readonly float upperLength;
                private readonly float lowerLength;

                internal Limb(Transform upper, Transform hinge, Transform end)
                {
                    Upper = upper;
                    Hinge = hinge;
                    End = end;
                    upperLength = Vector3.Distance(upper.position, hinge.position);
                    lowerLength = Vector3.Distance(hinge.position, end.position);
                }

                internal void Aim(Vector3 target, Vector3 pole)
                {
                    Vector3 origin = Upper.position;
                    Vector3 toTarget = target - origin;
                    Vector3 forward = toTarget.normalized;
                    Vector3 bend = Vector3.ProjectOnPlane(pole - origin, forward).normalized;
                    float reach = Mathf.Clamp(toTarget.magnitude, Mathf.Abs(upperLength - lowerLength) + .001f,
                        upperLength + lowerLength - .001f);
                    float along = (upperLength * upperLength + reach * reach - lowerLength * lowerLength) / (2 * reach);
                    float offset = Mathf.Sqrt(Mathf.Max(0, upperLength * upperLength - along * along));
                    Vector3 hingePoint = origin + forward * along + bend * offset;
                    AimBone(Upper, Hinge, hingePoint - origin);
                    AimBone(Hinge, End, origin + forward * reach - Hinge.position);
                }
            }
        }
    }
}
