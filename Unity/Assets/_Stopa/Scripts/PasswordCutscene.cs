using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Stopa
{
    // The set is outside the room camera's far plane and exists only during playback.
    internal sealed partial class PasswordCutscene : IDisposable
    {
        internal const float KeyboardAt = 2.12f;
        internal const float MonitorAt = 4.95f;
        internal const float RevealAt = 5.44f;
        internal const float Duration = 8.65f;
        private const float DeskTop = .75f;
        private const float SeatTop = .422f;
        private static readonly Vector3 SeatCenter = new Vector3(-.12f, SeatTop, -.75f);
        private static readonly Vector3 MonitorScreen = new Vector3(.055f, 1.065f, .22f);
        private readonly Transform set;
        private readonly Camera camera;
        private readonly List<UnityEngine.Object> resources = new();
        private readonly Dictionary<(int color, bool lit), Material> materials = new();
        private readonly Material litTemplate;
        private readonly Material unlitTemplate;
        private readonly Light stormLight;
        private readonly Light screenLight;
        private readonly LineRenderer lightning;
        private readonly HackerRig hacker;
        private readonly Transform hood;
        private readonly Transform[] wrists;
        private readonly Transform[,] fingers = new Transform[2, 4];
        private readonly Transform[,] keys = new Transform[5, 18];
        private readonly MaterialPropertyBlock pressedKey = new();
        private readonly MeshRenderer[] lastKey = new MeshRenderer[2];
        private readonly Mesh rain;
        private readonly Vector3[] rainVertices = new Vector3[72 * 4];
        private readonly Vector3[] rainSeeds = new Vector3[72];
        private static readonly Vector3[] WristPositions =
        {
            new Vector3(-.245f, DeskTop + .107f, -.283f),
            new Vector3(.018f, DeskTop + .107f, -.283f)
        };

        internal RenderTexture Frame { get; }
        internal RectTransform Screen { get; }

        internal PasswordCutscene(Material lit, Material unlit, Texture2D stormPlate, GameObject hackerModel)
        {
            litTemplate = lit;
            unlitTemplate = unlit;
            set = new GameObject("Password cutscene set").transform;
            set.localPosition = new Vector3(180, 0, 0);
            BuildRoom(stormPlate);
            lightning = BuildLightning();
            rain = BuildRain();
            Screen = BuildDesk();
            wrists = new Transform[2];
            hacker = HackerRig.Create(hackerModel, set);
            BuildChair();
            if (hacker == null) hood = BuildCharacter();
            stormLight = Lamp("Storm bounce", new Vector3(-1.92f, 2.34f, 1.27f), 0x8FAEFF, 2.1f, 7f);
            screenLight = Lamp("Monitor spill", MonitorScreen + new Vector3(0, .07f, -.14f), 0x78FCD7, .83f, 2.5f);
            Lamp("Violet rim", new Vector3(1.57f, 2.25f, -1.29f), 0xB977E6, 2.7f, 5.2f);
            Lamp("Desk lamp", new Vector3(.68f, 1.27f, .20f), 0xFFD0AE, .93f, 1.9f);

            Frame = new RenderTexture(1280, 720, 24, RenderTextureFormat.ARGB32)
            {
                name = "Password cutscene frame",
                filterMode = FilterMode.Bilinear
            };
            Frame.Create();
            camera = Node("Password cutscene camera", Vector3.zero).gameObject.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Tone(0x121426);
            camera.targetTexture = Frame;
            camera.nearClipPlane = .06f;
            camera.farClipPlane = 18f;
            camera.allowHDR = false;
            camera.depth = -3;
            var cameraData = camera.GetUniversalAdditionalCameraData();
            cameraData.SetRenderer(1);
            cameraData.renderShadows = false;
            cameraData.antialiasing = AntialiasingMode.FastApproximateAntialiasing;
            PaintFrame(0, false);
        }

        internal void PaintFrame(float time, bool reducedMotion)
        {
            // Hold the opening shot and cut to a stationary monitor close-up at the reveal.
            float cameraTime = time;
            if (reducedMotion)
                cameraTime = time < RevealAt ? .82f : MonitorAt + .65f;
            FrameCamera(cameraTime);

            // Two diffuse lightning pulses illuminate the set. No full-frame white flash.
            float flash = reducedMotion ? 0f : Pulse(time, 1.37f, .36f) * 2.2f + Pulse(time, 4.75f, .44f) * 1.6f;
            stormLight.intensity = 1.85f + flash;
            lightning.enabled = flash > .18f;
            lightning.widthMultiplier = flash * .004f;
            screenLight.color = Color.Lerp(Tone(0x78FCD7), Tone(0xFF7A98), Mathf.InverseLerp(RevealAt, RevealAt + .35f, time));
            if (hacker == null)
                hood.localRotation = Quaternion.Euler(8 + Mathf.Sin(time * 2.6f) * 1.9f, 6, Mathf.Sin(time * 1.4f) * 2);
            AnimateTyping(time);
            AnimateRain(reducedMotion ? 0 : time);
        }

        private void FrameCamera(float time)
        {
            float shotTime;
            Vector3 position;
            Vector3 focus;
            float fieldOfView;
            if (time < KeyboardAt)
            {
                shotTime = Mathf.SmoothStep(0, 1, time / KeyboardAt);
                position = Vector3.Lerp(new Vector3(-2.05f, 1.51f, -2.48f), new Vector3(-1.30f, 1.39f, -1.57f), shotTime);
                focus = Vector3.Lerp(new Vector3(-.24f, 1.01f, -.30f), new Vector3(-.12f, .99f, -.36f), shotTime);
                fieldOfView = 43f;
            }
            else if (time < MonitorAt)
            {
                shotTime = (time - KeyboardAt) / (MonitorAt - KeyboardAt);
                position = Vector3.Lerp(new Vector3(.40f, 1.23f, -.58f), new Vector3(.34f, 1.22f, -.57f), shotTime);
                focus = new Vector3(-.123f, .805f, -.201f);
                fieldOfView = 36f;
            }
            else
            {
                shotTime = Mathf.SmoothStep(0, 1, (time - MonitorAt) / (Duration - MonitorAt));
                position = MonitorScreen + Vector3.Lerp(new Vector3(.20f, .075f, -.65f), new Vector3(.036f, .015f, -.62f), shotTime);
                focus = MonitorScreen;
                fieldOfView = 41f;
            }
            camera.transform.localPosition = position;
            camera.transform.localRotation = Quaternion.LookRotation(focus - position);
            camera.fieldOfView = fieldOfView;
        }

        private static float Pulse(float value, float center, float radius)
        {
            float distance = Mathf.Abs(value - center);
            return 1 - Mathf.SmoothStep(0, 1, distance / radius);
        }

        private void AnimateTyping(float time)
        {
            for (int row = 0; row < keys.GetLength(0); row++)
                for (int column = 0; column < keys.GetLength(1); column++)
                    keys[row, column].localPosition = KeyPosition(row, column);

            hacker?.Pose(time);
            for (int side = 0; side < wrists.Length; side++)
            {
                var beat = TypingAt(side, time);
                if (hacker == null)
                {
                    Vector3 home = WristPositions[side];
                    Vector3 keyOffset = Vector3.Lerp(beat.Previous.Key, beat.Stroke.Key, beat.Glide) - KeyPosition(2, side == 0 ? 5 : 11);
                    keyOffset.y = -.029f * beat.Pressure;
                    wrists[side].localPosition = home + keyOffset;
                    for (int digit = 0; digit < 4; digit++)
                        fingers[side, digit].localRotation = Quaternion.Euler(digit == beat.Stroke.Digit ? 46 * beat.Pressure : 0, 0, 0);
                }
                if (lastKey[side] != null) lastKey[side].SetPropertyBlock(null);
                var key = keys[beat.Stroke.Row, beat.Stroke.Column];
                key.localPosition = beat.Stroke.Key - Vector3.up * (KeyTravel * beat.Pressure);
                var renderer = key.GetComponent<MeshRenderer>();
                Color original = renderer.sharedMaterial.GetColor("_BaseColor");
                pressedKey.SetColor("_BaseColor", Color.Lerp(original, Tone(0xE4B4A1), beat.Pressure * .87f));
                renderer.SetPropertyBlock(pressedKey);
                lastKey[side] = renderer;
            }
        }

        internal void PauseRendering(bool paused) => camera.enabled = !paused;

        public void Dispose()
        {
            if (camera != null)
            {
                camera.enabled = false;
                camera.targetTexture = null;
            }
            if (set != null)
            {
                set.gameObject.SetActive(false);
                UnityEngine.Object.Destroy(set.gameObject);
            }
            Frame.Release();
            UnityEngine.Object.Destroy(Frame);
            foreach (var resource in resources)
                UnityEngine.Object.Destroy(resource);
        }

        private static Color Tone(int rgb) => new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 255);

        private Transform Node(string name, Vector3 position, Transform parent = null)
        {
            var transform = new GameObject(name).transform;
            transform.SetParent(parent == null ? set : parent, false);
            transform.localPosition = position;
            return transform;
        }

        private Material Paint(int rgb, bool lit = true)
        {
            if (!materials.TryGetValue((rgb, lit), out var material))
            {
                material = new Material(lit ? litTemplate : unlitTemplate);
                material.SetColor("_BaseColor", Tone(rgb));
                materials.Add((rgb, lit), material);
                resources.Add(material);
            }
            return material;
        }

        private Transform Shape(string name, PrimitiveType shape, Vector3 position, Vector3 scale, int rgb,
            Transform parent = null, bool lit = true)
        {
            var obj = GameObject.CreatePrimitive(shape);
            obj.name = name;
            var transform = obj.transform;
            transform.SetParent(parent == null ? set : parent, false);
            transform.localPosition = position;
            transform.localScale = scale;
            var collider = obj.GetComponent<Collider>();
            collider.enabled = false;
            UnityEngine.Object.Destroy(collider);
            obj.GetComponent<MeshRenderer>().sharedMaterial = Paint(rgb, lit);
            return transform;
        }

        private Transform Box(string name, Vector3 p, Vector3 size, int rgb, Transform parent = null, bool lit = true)
            => Shape(name, PrimitiveType.Cube, p, size, rgb, parent, lit);

        private Transform Ball(string name, Vector3 p, Vector3 size, int rgb, Transform parent = null)
            => Shape(name, PrimitiveType.Sphere, p, size, rgb, parent);

        private void Sleeve(string name, Vector3 from, Vector3 to, float width, int rgb, Transform parent = null)
        {
            Vector3 delta = to - from;
            var part = Shape(name, PrimitiveType.Capsule, (from + to) * .5f,
                new Vector3(width, delta.magnitude * .64f, width), rgb, parent);
            part.localRotation = Quaternion.FromToRotation(Vector3.up, delta);
        }

        private Light Lamp(string name, Vector3 p, int rgb, float intensity, float range)
        {
            var light = Node(name, p).gameObject.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = Tone(rgb);
            light.intensity = intensity;
            light.range = range;
            return light;
        }

        private Mesh MeshObject(string name, Transform parent, Vector3[] vertices, int[] indices, Material material)
        {
            var mesh = new Mesh { name = name, vertices = vertices, triangles = indices };
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            var node = Node(name, Vector3.zero, parent);
            node.gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
            node.gameObject.AddComponent<MeshRenderer>().sharedMaterial = material;
            resources.Add(mesh);
            return mesh;
        }
    }
}
