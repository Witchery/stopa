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

        private Transform Clickable(Target target, Vector3 position, Vector3 size, Transform parent = null)
        {
            var hit = Group(target + " Hit", position, parent);
            hit.gameObject.layer = 28;
            var collider = hit.gameObject.AddComponent<BoxCollider>();
            collider.size = size;
            interactive.Add(collider, target);
            return hit;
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
            BuildWardrobe();
            BuildDetails();
            BuildNavigationMarkers();

            keyLight = MakeLight("Warm ceiling key", LightType.Directional, V(0, 3.53f, -2.2f), Rgb(0xFFD9C4), 1.12f, 0);
            keyLight.transform.rotation = Quaternion.Euler(46, 32, 0);
            keyLight.shadows = LightShadows.Soft;
            windowFill = MakeLight("Cool window bounce", LightType.Point, V(-1.3f, 2.7f, 2.5f), Rgb(0xB3CDFF), 3.5f, 5.5f);
            MakeLight("Soft front fill", LightType.Point, V(2, 3.2f, -1.8f), Rgb(0xFFE4DF), 3.4f, 8);
            deskLight = MakeLight("Desk lamp glow", LightType.Point, V(-3.22f, 2.04f, 2.08f), Rgb(0xFFD394), lampOn ? 3.25f : 0, 4.1f);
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
            curtainsClosed = phone.SavedCurtainsClosed;
            curtainLeft.localScale = curtainRight.localScale = V(curtainsClosed ? 1.23f : 0.43f, 1, 1);
            Clickable(Target.Curtains, V(0.57f, 0, 0), V(1.15f, 1.73f, 0.16f), curtainLeft);
            Clickable(Target.Curtains, V(-0.57f, 0, 0), V(1.15f, 1.73f, 0.16f), curtainRight);
        }

        private void BuildDesk()
        {
            AddImportedModel("metal_office_desk", "Metal Office Desk", V(-2.20f, 0.05f, 2.22f), 180, 2.85f, 1.4f);
            var phonePosition = V(-1.89f, 1.174f, 1.90f);
            var iphone = AddImportedModel("iphone-x", "iPhone X", phonePosition, 170, 0.24f, 0.44f, personal: true);
            phoneProp = iphone;
            if (iphone != null)
                ClickModel(Target.Phone, iphone, V(0.10f, 0.10f, 0.10f));
            else
            {
                var handset = AddImportedModel("smartphone", "Smartphone", phonePosition, 80, 0.23f, 0.44f);
                phoneProp = handset;
                if (handset != null)
                {
                    float top = Mathf.Max(1.19f, ModelBounds(handset.transform).max.y);
                    var screen = Box3("Phone Lock Screen", phonePosition.x, top + 0.002f, phonePosition.z, 0.165f, 0.002f, 0.341f, 0x83334E, unlit: true);
                    screen.localRotation = Quaternion.Euler(0, -10, 0);
                    screen.SetParent(handset.transform, true);
                    ClickModel(Target.Phone, handset, V(0.10f, 0.10f, 0.10f));
                }
            }
            var laptopPosition = V(-1.20f, 1.17f, 2.16f);
            // WebGL includes the team's ASUS model. Keep the notebook branch fallbacks for other builds.
            var laptop = AddImportedModel("asus-laptop", "ASUS Laptop", laptopPosition, 180, 0.92f, 0.73f, personal: true);
            if (laptop == null)
            {
                laptop = AddImportedModel("notebook_laptop", "Laptop", laptopPosition, 180, 0.92f, 0.73f, personal: true);
                if (laptop != null) ShowWallpaperOnLaptop(laptop);
            }
            if (laptop == null)
                laptop = AddImportedModel("classic_laptop", "Classic Laptop", laptopPosition, 180, 0.92f, 0.73f);
            if (laptop != null) ClickModel(Target.Laptop, laptop, V(0.05f, 0.06f, 0.05f));
            if (AddImportedModel("livros-books", "Books and bookends", V(-2.64f, 1.175f, 2.10f), 180, 0.54f, 0.30f, personal: true) == null)
                AddImportedModel("project-book-leather", "Leather book on desk", V(-2.65f, 1.175f, 1.89f), 10, 0.32f, 0.39f);
            AddImportedModel("desk_lamp_arm_01", "Articulated Desk Lamp", V(-3.22f, 1.12f, 2.32f), -15, 0.53f, 0.61f);
            Clickable(Target.Lamp, V(-3.22f, 1.68f, 2.31f), V(0.57f, 0.99f, 0.58f));
            BuildPostcard(V(-2.48f, 1.176f, 1.68f));
            if (AddImportedModel("fil-chair", "Fil Noir Chair", V(-2.05f, 0.045f, 0.88f), 0, 0.80f, 0.76f, personal: true) == null &&
                AddImportedModel("modern-chair", "Modern fabric chair", V(-2.05f, 0.045f, 0.88f), 0, 0.84f, 0.79f, personal: true) == null)
                AddImportedModel("gallinera_chair", "Gallinera Chair", V(-2.05f, 0.045f, 0.92f), 180, 0.82f, 0.76f);
        }

        // Pohľadnica k narodeninám (C, R23). Rovnaká ilustrácia na stole aj v detaile.
        private void BuildPostcard(Vector3 position)
        {
            var card = Group("Birthday postcard", position);
            card.localRotation = Quaternion.Euler(0, 14, 0);
            Model("Postcard stock", PrimitiveType.Cube, V(0, .001f, 0), V(.16f, .002f, .113f), 0xF3E6D0, card);
            var front = postcardFront = Resources.Load<Texture2D>("StopaRoom/postcard-front");
            if (front != null)
            {
                var picture = Model("Postcard picture", PrimitiveType.Quad, V(0, .0026f, 0),
                    V(.156f, .156f * front.height / front.width, 1), 0xFFFFFF, card);
                picture.localRotation = Quaternion.Euler(90, 0, 0);
                var print = new Material(surface);
                print.SetTexture("_BaseMap", front);
                print.SetColor("_BaseColor", Color.white);
                interiorFinishes.Add(print);
                var renderer = picture.GetComponent<MeshRenderer>();
                renderer.sharedMaterial = print;
                renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            }
            Clickable(Target.Postcard, V(0, .02f, 0), V(.22f, .06f, .17f), card);
        }

        private void BuildBed()
        {
            var bed = AddImportedModel("bed-sketchup", "SketchUp Bed", V(2.52f, 0.05f, 1.37f), 180, 2.28f, 2.96f, personal: true);
            if (bed == null)
                bed = AddImportedModel("modern-bed", "Modern bed", V(2.48f, 0.05f, 1.30f), 270, 2.22f, 2.97f, personal: true);
            if (bed == null)
                bed = AddImportedModel("vintage_day_bed", "Vintage Day Bed", V(2.46f, 0.05f, 1.37f), 270, 1.85f, 2.94f);
            if (bed != null) ClickModel(Target.Bed, bed, V(0.10f, 0.10f, 0.10f));
        }

        private void ClickModel(Target target, GameObject model, Vector3 padding)
        {
            Bounds bounds = ModelBounds(model.transform);
            Clickable(target, bounds.center, bounds.size + padding);
        }

        private void BuildWardrobe()
        {
            var wardrobe = AddImportedModel("wardrobe", "Wardrobe", V(3.69f, 0.045f, -1.56f),
                -90, 0.85f, 1.63f, personal: true);
            if (wardrobe == null)
            {
                BuildFallbackWardrobe();
                BuildWardrobeClues(3.24f, -1.56f);
                return;
            }

            foreach (Transform hinge in wardrobe.GetComponentsInChildren<Transform>())
            {
                if (!hinge.name.StartsWith("Wardrobe hinge ", System.StringComparison.Ordinal)) continue;
                var leaf = hinge.GetComponentsInChildren<Renderer>();
                if (leaf.Length == 0) continue;
                Bounds bounds = ModelBounds(leaf);
                Vector3 center = hinge.InverseTransformPoint(bounds.center);
                Vector3 size = hinge.InverseTransformVector(bounds.size);
                float angle = center.x > 0 ? -78f : 78f;
                wardrobeDoors.Add((hinge, hinge.localRotation, angle));
                Clickable(Target.Wardrobe, center, V(Mathf.Abs(size.x), Mathf.Abs(size.y), Mathf.Abs(size.z)) + V(0.04f, 0.04f, 0.07f), hinge);
            }
            if (wardrobeDoors.Count > 0)
            {
                var bounds = ModelBounds(wardrobe.transform);
                BuildWardrobeClues(bounds.min.x + .05f, bounds.center.z);
            }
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
            // Pevná plocha vo dverách funguje pri zatvorených aj otvorených dverách. Druhá plocha je pripnutá na krídlo,
            // aby sa otvorené dvere dali zavrieť aj klikom na samotné krídlo (TC-IZBA-02).
            Clickable(Target.Door, V(-4.02f, 1.26f, 0.62f), V(0.22f, 2.48f, 1.24f));
            if (doorHinge != null)
                Clickable(Target.Door, V(-4.02f, 1.26f, 0.62f), V(0.22f, 2.48f, 1.24f)).SetParent(doorHinge, true);
        }

        // Obrazovka modelu Modern Laptop ukáže tú istú tapetu ako okno notebooku. Pôvodná fotka z balíka mala
        // pomer 1280 × 848, preto sa širšia tapeta oreže na stred (ako pri zobrazení tapety v okne).
        private void ShowWallpaperOnLaptop(GameObject laptop)
        {
            var wallpaper = phone.Landscape;
            if (wallpaper == null) return;
            const float screenAspect = 1280f / 848f;
            float aspect = (float)wallpaper.width / wallpaper.height;
            var scale = aspect > screenAspect ? new Vector2(screenAspect / aspect, 1) : new Vector2(1, aspect / screenAspect);
            var offset = new Vector2((1 - scale.x) / 2, (1 - scale.y) / 2);
            foreach (var renderer in laptop.GetComponentsInChildren<Renderer>())
            {
                var materials = renderer.materials;
                bool changed = false;
                foreach (var material in materials)
                {
                    if (!material.name.StartsWith("screen_image")) continue;
                    material.mainTexture = wallpaper;
                    material.mainTextureScale = scale;
                    material.mainTextureOffset = offset;
                    changed = true;
                }
                if (changed) renderer.materials = materials;
            }
        }
    }
}
