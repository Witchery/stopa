using UnityEngine;

namespace Stopa
{
    public sealed partial class StopaRoom
    {
        private const int Charcoal = 0x29242C;
        private const int Wood = 0x815B50;
        private const int LightWood = 0xA47C67;
        private const int Burgundy = 0x792F48;
        private const int Cream = 0xE9C9AE;
        private const int Black = 0x17171F;
        private const int Brass = 0xCB9365;

        private static Color Rgb(int rgb) => new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 255);
        private static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        private Material Paint(int rgb, bool unlit = false)
        {
            if (!colors.TryGetValue((rgb, unlit), out var paint))
            {
                paint = new Material(unlit ? displaySurface : surface);
                paint.SetColor("_BaseColor", Rgb(rgb));
                colors.Add((rgb, unlit), paint);
            }
            return paint;
        }

        private Transform Group(string name, Vector3 position, Transform parent = null)
        {
            var item = new GameObject(name).transform;
            item.SetParent(parent == null ? geometry : parent, false);
            item.localPosition = position;
            return item;
        }

        private Transform Model(string name, PrimitiveType shape, Vector3 position, Vector3 size, int color,
            Transform parent = null, bool unlit = false)
        {
            var item = GameObject.CreatePrimitive(shape);
            item.name = name;
            item.transform.SetParent(parent == null ? geometry : parent, false);
            item.transform.localPosition = position;
            item.transform.localScale = size;
            if (item.TryGetComponent(out Collider collider))
            {
                collider.enabled = false;
                Destroy(collider);
            }
            var mesh = item.GetComponent<MeshRenderer>();
            mesh.sharedMaterial = Paint(color, unlit);
            return item.transform;
        }

        private Transform Box3(string name, float x, float y, float z, float width, float height, float depth,
            int color, Transform parent = null, bool unlit = false)
        {
            return Model(name, PrimitiveType.Cube, V(x, y, z), V(width, height, depth), color, parent, unlit);
        }

        private void Clickable(Target target, Vector3 position, Vector3 size, Transform parent = null)
        {
            var hit = Group(target + " Hit", position, parent);
            hit.gameObject.layer = 28;
            var collider = hit.gameObject.AddComponent<BoxCollider>();
            collider.size = size;
            interactive.Add(collider, target);
        }

        private Light MakeLight(string name, LightType type, Vector3 position, Color color, float power, float range)
        {
            var source = Group(name, position).gameObject.AddComponent<Light>();
            source.type = type;
            source.color = color;
            source.intensity = power;
            source.range = range;
            return source;
        }

        private void BuildRoom()
        {
            BuildInteriorShell();
            Box3("Back Baseboard", 0, 0.12f, 3.11f, 8.45f, 0.22f, 0.09f, Charcoal);
            Box3("Left Baseboard Front", -4.12f, 0.12f, -1.62f, 0.08f, 0.22f, 3.20f, Charcoal);
            Box3("Left Baseboard Back", -4.12f, 0.12f, 2.24f, 0.08f, 0.22f, 1.95f, Charcoal);
            Box3("Back Crown", 0, 3.65f, 3.16f, 8.48f, 0.13f, 0.23f, 0x6E4756);
            Box3("Left Crown", -4.12f, 3.65f, 0.05f, 0.23f, 0.13f, 6.66f, 0x6E4756);

            BuildWindow();
            BuildDesk();
            BuildBed();
            BuildDetails();
            BuildNavigationMarkers();

            keyLight = MakeLight("Warm ceiling key", LightType.Directional, V(0, 3.53f, -2.2f), Rgb(0xFFD9C4), 1.12f, 0);
            keyLight.transform.rotation = Quaternion.Euler(46, 32, 0);
            keyLight.shadows = LightShadows.Soft;
            windowFill = MakeLight("Cool window bounce", LightType.Point, V(-1.3f, 2.7f, 2.5f), Rgb(0xB3CDFF), 3.5f, 5.5f);
            MakeLight("Soft front fill", LightType.Point, V(2, 3.2f, -1.8f), Rgb(0xFFE4DF), 3.4f, 8);
            deskLight = MakeLight("Desk lamp glow", LightType.Point, V(-3.22f, 2.04f, 2.08f), Rgb(0xFFD394), 3.25f, 4.1f);
        }

        private void BuildWindow()
        {
            BuildPhotographicWindow();
            const float centerX = -1.16f;
            var casing = AddImportedModel("double-casement-window", "Ash double casement window",
                V(centerX, 1.75f, 3.12f), 180, 2.36f, 0.56f);
            windowPivot = Group("Left window hinge", V(-2.20f, 2.44f, 3.11f));
            rightWindowPivot = Group("Right window hinge", V(-0.12f, 2.44f, 3.11f));
            if (casing != null)
            {
                Vector3 size = casing.transform.localScale;
                casing.transform.localScale = V(size.x, size.y * 0.69f, size.z * 0.72f);
                var glass = new Material(Resources.Load<Shader>("StopaRoom/ClearWindowGlass"));
                interiorFinishes.Add(glass);
                foreach (Transform part in casing.GetComponentsInChildren<Transform>())
                {
                    if (!part.name.StartsWith("Sash") && !part.name.StartsWith("Window | latch")) continue;
                    if (part.name.Contains("glass pane") && part.TryGetComponent(out MeshRenderer glazing))
                    {
                        glazing.sharedMaterial = glass;
                        glazing.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                    }
                    part.SetParent(part.position.x < centerX ? windowPivot : rightWindowPivot, true);
                }
            }
            Clickable(Target.Window, V(centerX, 2.45f, 3.08f), V(2.13f, 1.39f, 0.16f));
            var rod = Model("Curtain rod", PrimitiveType.Cylinder, V(-1.16f, 3.30f, 2.87f), V(0.065f, 1.43f, 0.065f), Brass);
            rod.localRotation = Quaternion.Euler(0, 0, 90);
            curtainLeft = Group("Curtain Left", V(-2.53f, 2.43f, 2.83f));
            curtainRight = Group("Curtain Right", V(0.17f, 2.43f, 2.83f));
            var linen = InteriorFinish("rough_linen_diffuse", 0x78374C, new Vector2(1.9f, 2.7f), 0.11f);
            linen.SetFloat("_Cull", 0);
            AddCurtainCloth(curtainLeft, linen, 1);
            AddCurtainCloth(curtainRight, linen, -1);
            curtainLeft.localScale = curtainRight.localScale = V(0.43f, 1, 1);
            Clickable(Target.Curtains, V(0.57f, 0, 0), V(1.15f, 1.73f, 0.16f), curtainLeft);
            Clickable(Target.Curtains, V(-0.57f, 0, 0), V(1.15f, 1.73f, 0.16f), curtainRight);
        }

        private void BuildDesk()
        {
            AddImportedModel("metal_office_desk", "Metal Office Desk", V(-2.20f, 0.05f, 2.22f), 180, 2.85f, 1.4f);
            var handset = AddImportedModel("smartphone", "Smartphone", V(-1.89f, 1.174f, 1.72f), 80, 0.23f, 0.44f);
            if (handset != null)
            {
                float top = 1.19f;
                foreach (var renderer in handset.GetComponentsInChildren<Renderer>())
                    top = Mathf.Max(top, renderer.bounds.max.y);
                var screen = Box3("Phone Lock Screen", -1.89f, top + 0.002f, 1.72f, 0.165f, 0.002f, 0.341f, 0x83334E, unlit: true);
                screen.localRotation = Quaternion.Euler(0, -10, 0);
                Clickable(Target.Phone, V(-1.89f, top + 0.035f, 1.72f), V(0.39f, 0.13f, 0.59f));
            }
            if (AddImportedModel("asus-laptop", "ASUS Laptop", V(-1.20f, 1.17f, 2.16f), 180, 0.92f, 0.73f, personal: true) == null)
                AddImportedModel("classic_laptop", "Classic Laptop", V(-1.20f, 1.17f, 2.16f), 180, 0.92f, 0.73f);
            Clickable(Target.Laptop, V(-1.20f, 1.46f, 2.16f), V(0.97f, 0.68f, 0.78f));
            AddImportedModel("project-book-leather", "Leather book on desk", V(-2.65f, 1.175f, 1.89f), 10, 0.32f, 0.39f);
            AddImportedModel("desk_lamp_arm_01", "Articulated Desk Lamp", V(-3.22f, 1.12f, 2.32f), -15, 0.53f, 0.61f);
            Clickable(Target.Lamp, V(-3.22f, 1.68f, 2.31f), V(0.57f, 0.99f, 0.58f));
            if (AddImportedModel("modern-chair", "Modern fabric chair", V(-2.05f, 0.045f, 0.88f), 0, 0.84f, 0.79f, personal: true) == null)
                AddImportedModel("gallinera_chair", "Gallinera Chair", V(-2.05f, 0.045f, 0.92f), 180, 0.82f, 0.76f);
        }

        private void BuildBed()
        {
            if (AddImportedModel("modern-bed", "Modern bed", V(2.48f, 0.05f, 1.30f), 270, 2.22f, 2.97f, personal: true) == null)
                AddImportedModel("vintage_day_bed", "Vintage Day Bed", V(2.46f, 0.05f, 1.37f), 270, 1.85f, 2.94f);
            Clickable(Target.Bed, V(2.46f, 0.76f, 1.37f), V(2.10f, 0.90f, 2.95f));
        }

        private void BuildDetails()
        {
            Box3("Rug Binding", 0.17f, 0.057f, -1.43f, 4.15f, 0.03f, 2.57f, 0x442533);
            var wool = InteriorFinish("poly_wool_herringbone_diffuse", 0x803E53, new Vector2(2f, 1.35f), 0.08f);
            FinishSurface(Box3("Woven rug", 0.17f, 0.075f, -1.43f, 3.98f, 0.021f, 2.40f, Burgundy), wool);
            AddImportedModel("painted_wooden_nightstand", "Painted Bedside Table", V(0.87f, 0.045f, 2.34f), 180, 0.94f, 0.81f);
                        AddImportedModel("potted_plant_04", "Potted Plant", V(0.91f, 0.92f, 2.38f), 20, 0.45f, 0.41f);

            Box3("Art Frame", 2.34f, 2.56f, 3.09f, 1.47f, 1.08f, 0.11f, Black);
            Box3("Art Print", 2.34f, 2.56f, 3.02f, 1.34f, 0.95f, 0.025f, 0xA46D72);
            Model("Art Sun", PrimitiveType.Sphere, V(2.58f, 2.72f, 2.998f), V(0.39f, 0.39f, 0.021f), 0xF8C9A9);
            for (int i = 0; i < 4; i++)
            {
                var stripe = Box3("Art Line", 2.34f, 2.25f + i * 0.09f, 2.991f, 1.17f, 0.04f, 0.01f, 0x562F45);
                stripe.Rotate(0, 0, -10);
            }

            Box3("Left Wall Shelf", -4.00f, 2.27f, 2.31f, 0.45f, 0.10f, 1.76f, Wood);
            AddImportedModel("project-book-blue", "Blue book on shelf", V(-4.02f, 2.32f, 2.24f), 90, 0.26f, 0.35f);
            var entry = AddImportedModel("wooden-interior-door", "Painted Wooden Interior Door", V(-4.105f, 0.045f, 0.62f),
                -90, 0.35f, 1.31f);
            if (entry != null)
            {
                foreach (Transform part in entry.GetComponentsInChildren<Transform>())
                {
                    if (part.name != "door_leaf") continue;
                    doorHinge = part;
                    doorAtRest = part.localRotation;
                    break;
                }
            }
            Clickable(Target.Door, V(-4.02f, 1.26f, 0.62f), V(0.22f, 2.48f, 1.24f));
        }
    }
}
