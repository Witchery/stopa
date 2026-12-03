using System.Collections.Generic;
using UnityEngine;

namespace Stopa
{
    public sealed partial class StopaRoom
    {
        private readonly List<Material> interiorFinishes = new();
        private readonly List<Mesh> curtainsMeshes = new();
        private readonly List<(Transform glow, Vector3 origin)> navigationGlows = new();
        private Material navigationGlow;

        private GameObject AddImportedModel(string filename, string label, Vector3 basePosition, float yaw, float width, float depth, bool personal = false)
        {
            var asset = Resources.Load<GameObject>((personal ? "StopaPrivate/" : "StopaRoom/") + filename);
            if (asset == null)
            {
                if (!personal) Debug.LogError("Missing room model: " + filename);
                return null;
            }

            var model = Instantiate(asset, geometry);
            model.name = label;
            model.transform.localRotation = Quaternion.Euler(0, yaw, 0);

            var renderers = model.GetComponentsInChildren<Renderer>();
            if (renderers.Length == 0)
            {
                Debug.LogError("Room model contains no meshes: " + filename);
                Destroy(model);
                return null;
            }

            Bounds bounds = ModelBounds(renderers);
            float scale = Mathf.Min(width / Mathf.Max(0.01f, bounds.size.x), depth / Mathf.Max(0.01f, bounds.size.z));
            model.transform.localScale *= scale;
            Vector3 anchor = new Vector3(bounds.center.x, bounds.min.y, bounds.center.z);
            model.transform.position = basePosition - scale * anchor;
            return model;
        }

        private static Bounds ModelBounds(Transform model) => ModelBounds(model.GetComponentsInChildren<Renderer>());

        private static Bounds ModelBounds(Renderer[] renderers)
        {
            Bounds bounds = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++) bounds.Encapsulate(renderers[i].bounds);
            return bounds;
        }

        private Material InteriorFinish(string textureName, int tint, Vector2 tiling, float smoothness)
        {
            string path = "StopaRoom/" + textureName;
            return InteriorFinish(Resources.Load<Texture2D>(path),
                Resources.Load<Texture2D>(path.Replace("_diffuse", "_normal")), tint, tiling, smoothness);
        }

        private Material InteriorFinish(Texture2D diffuse, Texture2D normal, int tint, Vector2 tiling, float smoothness)
        {
            var material = new Material(surface);
            material.SetColor("_BaseColor", Rgb(tint));
            material.SetTexture("_BaseMap", diffuse);
            material.SetTextureScale("_BaseMap", tiling);
            material.SetFloat("_Smoothness", smoothness);
            if (normal != null)
            {
                material.SetTexture("_BumpMap", normal);
                material.SetTextureScale("_BumpMap", tiling);
                material.SetFloat("_BumpScale", 0.67f);
                material.EnableKeyword("_NORMALMAP");
            }
            interiorFinishes.Add(material);
            return material;
        }

        private Material LoadWallpaper()
        {
            const string path = "StopaRoom/floral-wallpaper_";
            var diffuse = Resources.Load<Texture2D>(path + "diffuse");
            if (diffuse == null) return null;
            var paper = InteriorFinish(diffuse, Resources.Load<Texture2D>(path + "normal"), 0xFFFFFF, Vector2.one, 0.18f);
            paper.SetFloat("_BumpScale", 0.45f);
            var smoothness = Resources.Load<Texture2D>(path + "smoothness");
            if (smoothness != null)
            {
                paper.SetTexture("_MetallicGlossMap", smoothness);
                paper.SetFloat("_Smoothness", 0.30f);
                paper.EnableKeyword("_METALLICSPECGLOSSMAP");
            }
            return paper;
        }

        private void ApplyWallpaper(Transform wall, Material paper, bool sideWall = false)
        {
            if (paper == null) return;
            const float repeat = 2.8f;
            Vector3 position = wall.localPosition;
            Vector3 size = wall.localScale;
            float width = sideWall ? size.z : size.x;
            float across = sideWall ? 8.5f + 3.26f - position.z : position.x + 4.25f;
            if (sideWall)
                position.x -= size.x * 0.5f + 0.002f;
            else
                position.z -= size.z * 0.5f + 0.002f;
            Transform facing = Model("Floral wallpaper", PrimitiveType.Quad, position, V(width, size.y, 1), 0xFFFFFF);
            if (sideWall) facing.localRotation = Quaternion.Euler(0, 90, 0);
            var renderer = facing.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = paper;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            var offsets = new MaterialPropertyBlock();
            offsets.SetVector("_BaseMap_ST", new Vector4(width / repeat, size.y / repeat,
                (across - width * 0.5f) / repeat, (position.y - size.y * 0.5f) / repeat));
            renderer.SetPropertyBlock(offsets);
        }

        private void FinishSurface(Transform mesh, Material material)
        {
            mesh.GetComponent<MeshRenderer>().sharedMaterial = material;
        }

        private void BuildInteriorShell()
        {
            const string plasterTexture = "beige_wall_001_diffuse";
            var floor = InteriorFinish("old_wooden_floor_01_diffuse", 0xD2C1BA, new Vector2(3.5f, 3), 0.26f);
            var neutralWall = InteriorFinish(plasterTexture, 0xDBCBC0, new Vector2(3, 2), 0.13f);
            var accentWall = InteriorFinish(plasterTexture, 0x8C4B5D, new Vector2(2, 2), 0.12f);
            var ceiling = InteriorFinish(plasterTexture, 0xE8D9CC, new Vector2(4, 3), 0.12f);
            var wallpaper = LoadWallpaper();

            FinishSurface(Box3("Wooden Floor", 0, 0, 0, 8.55f, 0.085f, 6.62f, Wood), floor);
            FinishSurface(Box3("Entrance Wall", 0, 1.86f, -3.25f, 8.45f, 3.72f, 0.12f, Cream), neutralWall);
            var rightWall = Box3("Right Plaster Wall", 4.23f, 1.86f, 0, 0.12f, 3.72f, 6.52f, Cream);
            FinishSurface(rightWall, neutralWall);
            ApplyWallpaper(rightWall, wallpaper, sideWall: true);
            FinishSurface(Box3("Entry wall front", -4.23f, 1.86f, -1.6475f, 0.14f, 3.72f, 3.225f, Cream), neutralWall);
            FinishSurface(Box3("Entry wall back", -4.23f, 1.86f, 2.26f, 0.14f, 3.72f, 2.00f, Cream), neutralWall);
            FinishSurface(Box3("Entry lintel", -4.23f, 3.14f, 0.62f, 0.14f, 1.16f, 1.32f, Cream), neutralWall);
            FinishSurface(Box3("Hallway beyond the door", -5.15f, 1.40f, 0.62f, 0.14f, 2.80f, 2.48f, Cream), neutralWall);
            FinishSurface(Box3("Hallway floor", -4.73f, 0, 0.62f, 1.06f, 0.085f, 1.84f, Wood), floor);
            var windowWall = new[]
            {
                Box3("Window Wall Left", -3.27f, 1.86f, 3.26f, 1.97f, 3.72f, 0.2f, Burgundy),
                Box3("Window Wall Right", 2.12f, 1.86f, 3.26f, 4.30f, 3.72f, 0.2f, Burgundy),
                Box3("Wall Below Window", -1.16f, 0.87f, 3.26f, 2.28f, 1.76f, 0.20f, Burgundy),
                Box3("Wall Above Window", -1.16f, 3.45f, 3.26f, 2.28f, 0.5f, 0.20f, Burgundy)
            };
            foreach (Transform section in windowWall)
            {
                FinishSurface(section, accentWall);
                ApplyWallpaper(section, wallpaper);
            }
            var roof = Box3("Plaster Ceiling", 0, 3.76f, 0, 8.58f, 0.17f, 6.67f, Cream);
            FinishSurface(roof, ceiling);
            roof.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            Box3("Right Baseboard", 4.14f, 0.11f, 0, 0.08f, 0.21f, 6.44f, Charcoal);
            Box3("Entrance Baseboard", 0, 0.11f, -3.14f, 8.44f, 0.21f, 0.08f, Charcoal);
        }

        private void BuildPhotographicWindow()
        {
            var panoramaShader = Resources.Load<Shader>("StopaRoom/StopaWindow");
            var panorama = Resources.Load<Texture2D>("StopaRoom/modern_evening_street");
            if (panoramaShader == null || panorama == null)
            {
                Debug.LogError("The window panorama is not available.");
                return;
            }
            var glassView = new Material(panoramaShader);
            glassView.SetTexture("_Panorama", panorama);
            interiorFinishes.Add(glassView);
            var plane = Box3("View of the street at dusk", -1.16f, 2.48f, 3.52f, 2.64f, 1.71f, 0.04f, Black);
            plane.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            FinishSurface(plane, glassView);
        }

        private void AddCurtainCloth(Transform panel, Material fabric, int side)
        {
            const int widthSegments = 48;
            const int heightSegments = 12;
            var vertices = new Vector3[(widthSegments + 1) * (heightSegments + 1)];
            var uv = new Vector2[vertices.Length];
            var triangles = new int[widthSegments * heightSegments * 6];
            for (int row = 0; row <= heightSegments; row++)
            for (int column = 0; column <= widthSegments; column++)
            {
                float u = column / (float)widthSegments;
                float v = row / (float)heightSegments;
                float folds = Mathf.Sin(u * 8f * Mathf.PI) * (0.055f + 0.065f * v);
                int index = row * (widthSegments + 1) + column;
                vertices[index] = new Vector3(side * (0.025f + 1.12f * u), (v - 0.5f) * 1.70f + 0.025f * Mathf.Cos(12f * u), folds);
                uv[index] = new Vector2(u, v);
            }

            int triangle = 0;
            for (int row = 0; row < heightSegments; row++)
            for (int column = 0; column < widthSegments; column++)
            {
                int corner = row * (widthSegments + 1) + column;
                int top = corner + widthSegments + 1;
                triangles[triangle++] = corner;
                triangles[triangle++] = side > 0 ? top : corner + 1;
                triangles[triangle++] = side > 0 ? corner + 1 : top;
                triangles[triangle++] = top;
                triangles[triangle++] = side > 0 ? top + 1 : corner + 1;
                triangles[triangle++] = side > 0 ? corner + 1 : top + 1;
            }

            var mesh = new Mesh { name = "Pleated linen curtain" };
            mesh.vertices = vertices;
            mesh.uv = uv;
            mesh.triangles = triangles;
            mesh.RecalculateNormals();
            mesh.RecalculateTangents();
            mesh.RecalculateBounds();
            panel.gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
            panel.gameObject.AddComponent<MeshRenderer>().sharedMaterial = fabric;
            curtainsMeshes.Add(mesh);
        }
        private void BuildNavigationMarkers()
        {
            var shader = Resources.Load<Shader>("StopaRoom/NavigationGlow");
            if (shader == null) throw new MissingReferenceException("Navigation glow shader is missing.");
            navigationGlow = new Material(shader);
            interiorFinishes.Add(navigationGlow);
            AddMarker(Target.WalkEntrance, V(0.0f, 0.63f, -2.32f));
            AddMarker(Target.WalkDesk, V(-2.23f, 0.58f, 0.14f));
            AddMarker(Target.WalkWindow, V(0.40f, 0.72f, 1.62f));
            AddMarker(Target.WalkBed, V(1.43f, 0.54f, -0.75f));
            if (wardrobeDoors.Count > 0)
                AddMarker(Target.WalkWardrobe, V(2.17f, 0.62f, -1.77f));
        }

        private void AddMarker(Target target, Vector3 position)
        {
            var group = Group(target + " Glow", position);
            var glow = Model("Pulse", PrimitiveType.Quad, Vector3.zero, Vector3.one, 0xFFFFFF, group, true);
            var renderer = glow.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = navigationGlow;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            Clickable(target, Vector3.zero, V(0.38f, 0.40f, 0.38f), group);
            navigationGlows.Add((group, position));
        }

        private void AnimateNavigationMarkers()
        {
            for (int i = 0; i < navigationGlows.Count; i++)
            {
                var marker = navigationGlows[i];
                float wave = phone.ReducedMotion ? 0 : Mathf.Sin(Time.unscaledTime * 3.5f + i * 1.45f);
                marker.glow.position = marker.origin + V(0, wave * 0.055f, 0);
                marker.glow.rotation = view.transform.rotation;
                marker.glow.GetChild(0).localScale = Vector3.one * (0.35f + wave * 0.062f);
            }
        }
    }
}
