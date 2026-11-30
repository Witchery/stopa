using UnityEngine;

namespace Stopa
{
    internal sealed partial class PasswordCutscene
    {
        private const int Jacket = 0x29263A;
        private const int Hem = 0x454158;
        private const int Skin = 0x987982;
        private const float WindowBottom = 1.03f;
        private const float WindowTop = 2.75f;

        private void BuildRoom(Texture2D stormPlate)
        {
            Box("Back wall", new Vector3(0, 1.51f, 2.47f), new Vector3(8.5f, 3.02f, .17f), 0x37344D);
            Box("Side wall", new Vector3(4.20f, 1.51f, -.72f), new Vector3(.15f, 3.02f, 6.2f), 0x27263B);
            Box("Baseboard", new Vector3(0, .09f, 2.36f), new Vector3(8.2f, .18f, .09f), 0x1F1D2F);
            for (int i = 0; i < 15; i++)
                Box("Weathered plank", new Vector3(i * .58f - 4, -.035f, -.78f), new Vector3(.572f, .07f, 6.45f),
                    i % 3 == 0 ? 0x352C3E : 0x2C2836);

            var sky = Shape("Night sky", PrimitiveType.Quad, new Vector3(-1.87f, 1.89f, 2.29f),
                new Vector3(2.42f, WindowTop - WindowBottom, 1), stormPlate == null ? 0x2C345E : 0xA7ACC5, lit: false);
            if (stormPlate != null)
            {
                var skyMaterial = new Material(sky.GetComponent<MeshRenderer>().sharedMaterial);
                skyMaterial.SetTexture("_BaseMap", stormPlate);
                sky.GetComponent<MeshRenderer>().sharedMaterial = skyMaterial;
                resources.Add(skyMaterial);
            }
            for (int i = 0; i < 3; i++)
                Box("Window mullion", new Vector3(-3.08f + 1.21f * i, 1.89f, 2.20f), new Vector3(.058f, 1.79f, .11f), 0x201D30);
            Box("Window header", new Vector3(-1.87f, WindowTop, 2.20f), new Vector3(2.5f, .082f, .12f), 0x222034);
            Box("Window sill", new Vector3(-1.87f, WindowBottom, 2.16f), new Vector3(2.54f, .087f, .24f), 0x3E394C);
            Box("Window crossbar", new Vector3(-1.87f, 1.57f, 2.20f), new Vector3(2.43f, .041f, .089f), 0x201D30);
            for (int i = 0; i < 6; i++)
            {
                float x = -3.38f + i * .057f;
                Box("Curtain pleat", new Vector3(x, 1.86f, 2.04f - i % 2 * .029f),
                    new Vector3(.075f, 2.16f - i * .03f, .088f), i % 2 == 0 ? 0x343045 : 0x40374E);
            }

            Box("Rear work shelf", new Vector3(1.48f, 1.87f, 2.19f), new Vector3(2.24f, .06f, .41f), 0x5B4050);
            Box("Shelf bracket", new Vector3(.55f, 1.77f, 2.27f), new Vector3(.08f, .19f, .18f), 0x272435);
            Box("Shelf bracket", new Vector3(2.41f, 1.77f, 2.27f), new Vector3(.08f, .19f, .18f), 0x272435);
            for (int i = 0; i < 7; i++)
            {
                float h = .23f + i % 3 * .065f;
                Box("Manual", new Vector3(1.36f + i * .075f, 1.90f + h * .5f, 2.18f),
                    new Vector3(.071f, h, .238f), i % 3 == 1 ? 0x79455C : 0x40364D);
            }
            Box("Power light", new Vector3(2.27f, 1.925f, 2.004f), new Vector3(.22f, .008f, .014f), 0xE4A177, lit: false);
        }

        private Mesh BuildRain()
        {
            var indices = new int[rainSeeds.Length * 6];
            var random = new System.Random(4219);
            for (int i = 0; i < rainSeeds.Length; i++)
            {
                rainSeeds[i] = new Vector3((float)random.NextDouble() * 2.35f, (float)random.NextDouble(),
                    (float)random.NextDouble());
                int point = i * 4;
                int index = i * 6;
                indices[index] = point;
                indices[index + 1] = point + 1;
                indices[index + 2] = point + 2;
                indices[index + 3] = point + 2;
                indices[index + 4] = point + 1;
                indices[index + 5] = point + 3;
            }
            var mesh = MeshObject("Rain streaks", set, rainVertices, indices, Paint(0x747B9C, false));
            mesh.MarkDynamic();
            mesh.bounds = new Bounds(new Vector3(-1.87f, 1.90f, 2.24f), new Vector3(2.6f, 2f, .10f));
            return mesh;
        }

        private LineRenderer BuildLightning()
        {
            var line = Node("Distant lightning", Vector3.zero).gameObject.AddComponent<LineRenderer>();
            line.useWorldSpace = false;
            line.sharedMaterial = Paint(0xBAC6E9, false);
            var points = new[]
            {
                new Vector3(-1.13f, 2.54f, 2.265f), new Vector3(-1.18f, 2.40f, 2.265f),
                new Vector3(-1.29f, 2.37f, 2.265f), new Vector3(-1.23f, 2.25f, 2.265f),
                new Vector3(-1.39f, 2.19f, 2.265f), new Vector3(-1.45f, 2.03f, 2.265f)
            };
            line.positionCount = points.Length;
            line.SetPositions(points);
            line.widthCurve = AnimationCurve.Linear(0, 1, 1, .14f);
            return line;
        }

        private void AnimateRain(float time)
        {
            for (int i = 0; i < rainSeeds.Length; i++)
            {
                Vector3 seed = rainSeeds[i];
                float slide = Mathf.Repeat(seed.y + time * (.37f + seed.z * .47f), 1);
                float y = Mathf.Lerp(WindowTop - .04f, WindowBottom + .03f, slide);
                float x = -3.04f + Mathf.Repeat(seed.x + time * .15f, 2.35f);
                float length = Mathf.Min(WindowTop - y - .02f, .038f + seed.z * .14f);
                int point = i * 4;
                rainVertices[point] = new Vector3(x, y, 2.24f);
                rainVertices[point + 1] = new Vector3(x - length * .15f, y + length, 2.24f);
                rainVertices[point + 2] = rainVertices[point] + Vector3.right * .0028f;
                rainVertices[point + 3] = rainVertices[point + 1] + Vector3.right * .0028f;
            }
            rain.vertices = rainVertices;
        }

        private RectTransform BuildDesk()
        {
            Box("Desk top", new Vector3(0, DeskTop - .015f, .023f), new Vector3(1.42f, .030f, .64f), 0x513748);
            foreach (float x in new[] { -.635f, .635f })
            {
                foreach (float z in new[] { -.269f, .27f })
                    Box("Desk leg", new Vector3(x, .36f, z), new Vector3(.042f, .72f, .042f), 0x211F2B);
                Box("Side support", new Vector3(x, .66f, 0), new Vector3(.026f, .046f, .55f), 0x292636);
            }

            Box("Mousepad", new Vector3(-.018f, DeskTop + .002f, -.190f), new Vector3(.69f, .004f, .191f), 0x2A2336);
            Ball("Mouse", new Vector3(.25f, DeskTop + .017f, -.196f), new Vector3(.065f, .034f, .108f), 0x555067);

            Box("Monitor", MonitorScreen + new Vector3(0, 0, .032f), new Vector3(.665f, .383f, .045f), 0x322D42);
            Box("Screen glass", MonitorScreen + Vector3.forward * .006f, new Vector3(.630f, .348f, .009f), 0x101925, lit: false);
            Box("Monitor upright", MonitorScreen + new Vector3(0, -.212f, .064f), new Vector3(.068f, .192f, .041f), 0x333045);
            Box("Monitor stand", new Vector3(MonitorScreen.x, DeskTop + .010f, .246f), new Vector3(.229f, .020f, .151f), 0x383247);
            Box("Monitor indicator", MonitorScreen + new Vector3(.29f, -.182f, .007f), new Vector3(.013f, .004f, .006f),
                0x9FEBD1, lit: false);

            Box("Keyboard chassis", new Vector3(-.12f, DeskTop + .012f, -.207f), new Vector3(.449f, .017f, .142f), 0x282538);
            Box("Keyboard light strip", new Vector3(-.12f, DeskTop + .014f, -.278f),
                new Vector3(.428f, .003f, .003f), 0xAF77CC, lit: false);
            for (int row = 0; row < keys.GetLength(0); row++)
                for (int column = 0; column < keys.GetLength(1); column++)
                {
                    var key = Box("Keycap", KeyPosition(row, column), new Vector3(.020f, .009f, .019f),
                        row == 0 && column % 5 == 0 ? 0xA96088 : row == 4 ? 0x536875 : 0x625871);
                    keys[row, column] = key;
                    Box("Keycap marking", new Vector3(0, .503f, .12f), new Vector3(.22f, .026f, .09f),
                        0xA9ADBB, key, false);
                }

            Box("Tower", new Vector3(.53f, DeskTop + .174f, .155f), new Vector3(.186f, .348f, .303f), 0x311F36);
            for (int i = 0; i < 3; i++)
                Box("Tower vent", new Vector3(.53f, DeskTop + .168f - i * .031f, .001f),
                    new Vector3(.128f, .008f, .005f), 0x533B55);
            Box("Tower status", new Vector3(.581f, DeskTop + .319f, .002f), new Vector3(.014f, .007f, .005f),
                0xAC79E3, lit: false);
            Shape("Mug", PrimitiveType.Cylinder, new Vector3(-.48f, DeskTop + .047f, .077f),
                new Vector3(.082f, .047f, .082f), 0x94657D);
            Shape("Coffee", PrimitiveType.Cylinder, new Vector3(-.48f, DeskTop + .092f, .077f),
                new Vector3(.066f, .001f, .066f), 0x282333);
            Box("Sticky note", new Vector3(.41f, DeskTop + .001f, -.18f), new Vector3(.076f, .002f, .076f), 0xCE9D91)
                .localRotation = Quaternion.Euler(0, -16, 0);

            var display = new GameObject("Cutscene monitor canvas", typeof(RectTransform), typeof(Canvas));
            var rect = (RectTransform)display.transform;
            rect.SetParent(set, false);
            rect.localPosition = MonitorScreen;
            rect.sizeDelta = new Vector2(910, 490);
            rect.localScale = Vector3.one * .000687f;
            display.GetComponent<Canvas>().renderMode = RenderMode.WorldSpace;
            return rect;
        }

        private static Vector3 KeyPosition(int row, int column) =>
            new Vector3(-.324f + column * .024f, DeskTop + .024f, -.255f + row * .024f);

        private void BuildChair()
        {
            Box("Chair seat", SeatCenter + new Vector3(0, -.024f, -.034f), new Vector3(.445f, .048f, .36f), 0x443448);
            var back = Box("Chair back", SeatCenter + new Vector3(0, .247f, -.258f),
                new Vector3(.394f, .342f, .049f), 0x443448);
            back.localRotation = Quaternion.Euler(-9, 0, 0);
            Box("Chair brace", SeatCenter + new Vector3(0, .02f, -.216f),
                new Vector3(.048f, .195f, .045f), 0x252434).localRotation = Quaternion.Euler(-14, 0, 0);
            Shape("Chair stem", PrimitiveType.Cylinder, SeatCenter - Vector3.up * .211f,
                new Vector3(.055f, .175f, .055f), 0x252434);
            for (int i = 0; i < 5; i++)
            {
                float angle = i * 72 + 18;
                Vector3 direction = Quaternion.Euler(0, angle, 0) * Vector3.forward;
                Vector3 hub = new Vector3(SeatCenter.x, .064f, SeatCenter.z);
                Box("Chair base spoke", hub + direction * .112f, new Vector3(.042f, .027f, .244f), 0x252434)
                    .localRotation = Quaternion.Euler(0, angle, 0);
                Shape("Chair caster", PrimitiveType.Cylinder, hub + direction * .222f - Vector3.up * .034f,
                    new Vector3(.061f, .019f, .061f), 0x211F2B)
                    .localRotation = Quaternion.Euler(0, angle, 90);
            }

            if (hacker != null) BuildSeatingShadows();
        }

        private void BuildSeatingShadows()
        {
            const int size = 32;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                name = "Seating contact shadow",
                wrapMode = TextureWrapMode.Clamp
            };
            var pixels = new Color32[size * size];
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float distance = new Vector2((x + .5f) / size - .5f, (y + .5f) / size - .5f).magnitude * 2;
                    float strength = 1 - Mathf.SmoothStep(0, 1, distance);
                    pixels[y * size + x] = new Color32(13, 10, 21, (byte)(strength * 204));
                }
            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            resources.Add(texture);

            ContactShadow(texture, new Vector3(SeatCenter.x, .001f, SeatCenter.z), new Vector2(.62f, .62f));
            ContactShadow(texture, new Vector3(SeatCenter.x - .16f, .002f, -.247f), new Vector2(.16f, .30f));
            ContactShadow(texture, new Vector3(SeatCenter.x + .16f, .002f, -.247f), new Vector2(.16f, .30f));
            ContactShadow(texture, SeatCenter + new Vector3(0, .00025f, -.012f), new Vector2(.40f, .314f));
        }

        private void ContactShadow(Texture texture, Vector3 position, Vector2 size)
        {
            var shadow = new GameObject("Cutscene contact shadow", typeof(RectTransform), typeof(Canvas), typeof(UnityEngine.UI.RawImage));
            var rect = (RectTransform)shadow.transform;
            rect.SetParent(set, false);
            rect.localPosition = position;
            rect.localRotation = Quaternion.Euler(90, 0, 0);
            rect.sizeDelta = size * 1000f;
            rect.localScale = Vector3.one * .001f;
            shadow.GetComponent<Canvas>().renderMode = RenderMode.WorldSpace;
            var image = shadow.GetComponent<UnityEngine.UI.RawImage>();
            image.texture = texture;
            image.raycastTarget = false;
        }

        private Transform BuildCharacter()
        {
            Ball("Hoodie torso", new Vector3(-.12f, .75f, -.74f), new Vector3(.43f, .57f, .36f), Jacket)
                .localRotation = Quaternion.Euler(19, 0, -3);
            Ball("Hoodie shoulders", new Vector3(-.12f, .94f, -.67f), new Vector3(.49f, .21f, .30f), Jacket);
            Sleeve("Back seam", new Vector3(-.20f, .62f, -.892f), new Vector3(-.12f, 1.01f, -.782f), .019f, Hem);
            Sleeve("Left thigh", new Vector3(-.23f, .54f, -.75f), new Vector3(-.26f, .50f, -.39f), .18f, 0x262638);
            Sleeve("Right thigh", new Vector3(-.01f, .54f, -.75f), new Vector3(.02f, .50f, -.39f), .18f, 0x262638);

            var head = Node("Hood tilt", new Vector3(-.12f, 1.12f, -.63f));
            head.localScale = Vector3.one * .76f;
            MakeHood(head);
            Ball("Bunched collar", new Vector3(-.012f, -.175f, -.043f), new Vector3(.375f, .146f, .324f), Jacket, head);
            Ball("Recessed face", new Vector3(0, -.024f, .084f), new Vector3(.242f, .307f, .22f), 0x332833, head);
            Ball("Hidden face covering", new Vector3(0, -.079f, .146f), new Vector3(.222f, .150f, .145f), 0x252332, head);
            Sleeve("Neck fold", new Vector3(-.14f, -.17f, -.14f), new Vector3(.14f, -.18f, -.07f), .068f, Hem, head);

            for (int i = 0; i < wrists.Length; i++)
            {
                Vector3 rest = WristPositions[i];
                var shoulder = new Vector3(i == 0 ? -.32f : .08f, .957f, -.67f);
                var elbow = new Vector3(i == 0 ? -.32f : .08f, .80f, -.52f);
                Sleeve("Hoodie upper arm", shoulder, elbow, .143f, Jacket);
                Sleeve("Hoodie forearm", elbow, rest - new Vector3(0, -.015f, .033f), .117f, Jacket);
                Sleeve("Ribbed cuff", rest - new Vector3(0, -.009f, .095f), rest, .080f, Hem);
                var wrist = Node("Typing wrist", rest);
                wrists[i] = wrist;
                wrist.localScale = Vector3.one * .78f;
                Ball("Palm", new Vector3(0, 0, .035f), new Vector3(.116f, .039f, .107f), Skin, wrist);
                Sleeve("Thumb", new Vector3(i == 0 ? .029f : -.029f, -.001f, .027f),
                    new Vector3(i == 0 ? .069f : -.069f, -.014f, .059f), .026f, Skin, wrist);
                for (int digit = 0; digit < 4; digit++)
                {
                    var finger = Node("Finger hinge", new Vector3((digit - 1.5f) * .028f, .001f, .063f), wrist);
                    fingers[i, digit] = finger;
                    float reach = digit == 1 || digit == 2 ? .068f : .058f;
                    Sleeve("Finger", new Vector3(0, .002f, 0), new Vector3(0, -.008f, reach), .024f, Skin, finger);
                }
            }
            return head;
        }

        private void MakeHood(Transform head)
        {
            const int sides = 24;
            Vector3[] rings =
            {
                new Vector3(.015f, .021f, -.242f), new Vector3(.131f, .166f, -.227f),
                new Vector3(.187f, .214f, -.155f), new Vector3(.199f, .247f, -.037f),
                new Vector3(.190f, .257f, .072f), new Vector3(.159f, .205f, .152f),
                new Vector3(.141f, .181f, .142f), new Vector3(.126f, .169f, .102f)
            };
            var vertices = new Vector3[rings.Length * sides];
            var indices = new int[(rings.Length - 1) * sides * 6];
            for (int row = 0; row < rings.Length; row++)
            {
                Vector3 ring = rings[row];
                for (int side = 0; side < sides; side++)
                {
                    float angle = side * Mathf.PI * 2 / sides;
                    float y = Mathf.Sin(angle);
                    float fold = 1 + Mathf.Sin(angle * 5 + row * .47f) * .028f;
                    vertices[row * sides + side] = new Vector3(Mathf.Cos(angle) * ring.x * fold,
                        y * ring.y * fold + .021f, ring.z + Mathf.Max(0, y) * .045f);
                    if (row == rings.Length - 1) continue;
                    int a = row * sides + side;
                    int b = row * sides + (side + 1) % sides;
                    int offset = (row * sides + side) * 6;
                    indices[offset] = a;
                    indices[offset + 1] = b;
                    indices[offset + 2] = a + sides;
                    indices[offset + 3] = b;
                    indices[offset + 4] = b + sides;
                    indices[offset + 5] = a + sides;
                }
            }
            MeshObject("Sculpted hood", head, vertices, indices, Paint(Jacket));
        }
    }
}
