using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Stopa
{
    public sealed partial class StopaPhone
    {
        // Tmavá paleta hry. Pri kreslení okien Prípady a Tréning na notebooku platí svetlá paleta (LightTheme),
        // aby okná zodpovedali Pošte, Prehliadaču a Nastaveniam. Telefón a izba ostávajú tmavé.
        internal static bool LightTheme;
        private static readonly Color NightDark = ColorFrom(0x0B181F), NightLight = Color.white;
        private static readonly Color GlassDark = ColorFrom(0x142932), GlassLight = ColorFrom(0xF3F6F6);
        private static readonly Color SeamDark = ColorFrom(0x29434A), SeamLight = ColorFrom(0xDCE3E4);
        private static readonly Color CreamDark = ColorFrom(0xF5F1E5), CreamLight = ColorFrom(0x1B2224);
        private static readonly Color MistDark = ColorFrom(0xACC1C0), MistLight = ColorFrom(0x5A6568);
        private static readonly Color MintDark = ColorFrom(0x9FE5D4), MintLight = ColorFrom(0x1F7A6C);
        private static readonly Color AmberDark = ColorFrom(0xF1CB8E), AmberLight = ColorFrom(0xB45309);
        internal static Color Night => LightTheme ? NightLight : NightDark;
        internal static Color Glass => LightTheme ? GlassLight : GlassDark;
        internal static Color Seam => LightTheme ? SeamLight : SeamDark;
        internal static Color Cream => LightTheme ? CreamLight : CreamDark;
        internal static Color Mist => LightTheme ? MistLight : MistDark;
        internal static Color Mint => LightTheme ? MintLight : MintDark;
        internal static Color Amber => LightTheme ? AmberLight : AmberDark;

        // Pastelová farba textu alebo znaku: vo svetlej palete stmavená, aby bola čitateľná na bielej.
        internal static Color Accented(Color pastel) => LightTheme ? Color.Lerp(pastel, Color.black, .55f) : pastel;
        // Tmavé podfarbenie plochy (napr. zlá odpoveď): vo svetlej palete jemný svetlý odtieň tej istej farby.
        internal static Color Backdrop(Color dark) => LightTheme ? Color.Lerp(dark, Color.white, .86f) : dark;

        internal enum Mark { Play, Arrow, Back, Tune, Power, Replay, Window, Close, Minimize, Sound, Mute, Chat, Mail, Shield, Search, Rotate, Menu, Check, Badge, School, Pin, Portrait, PhotoPin, Contacts, Lock, Code, Phone }

        private Sprite surfaceSprite;
        private Texture2D surfaceTexture;
        private Texture2D keyArt;

        private Sprite SurfaceSprite()
        {
            if (surfaceSprite != null) return surfaceSprite;
            const int size = 72;
            const float radius = 25f;
            surfaceTexture = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                name = "STOPA rounded surface",
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear
            };
            var pixels = new Color32[size * size];
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float dx = Mathf.Max(0, Mathf.Abs(x + .5f - size * .5f) - (size * .5f - radius));
                    float dy = Mathf.Max(0, Mathf.Abs(y + .5f - size * .5f) - (size * .5f - radius));
                    float alpha = Mathf.Clamp01(radius + .35f - Mathf.Sqrt(dx * dx + dy * dy));
                    pixels[y * size + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(alpha * 255));
                }
            surfaceTexture.SetPixels32(pixels);
            surfaceTexture.Apply(false, true);
            surfaceSprite = Sprite.Create(surfaceTexture, new Rect(0, 0, size, size), new Vector2(.5f, .5f),
                100, 0, SpriteMeshType.FullRect, new Vector4(radius + 1, radius + 1, radius + 1, radius + 1));
            return surfaceSprite;
        }

        private void ReleaseTheme()
        {
            if (surfaceSprite != null) Destroy(surfaceSprite);
            if (surfaceTexture != null) Destroy(surfaceTexture);
        }

        internal static void Wash(RectTransform parent, string name, Color start, Color end, bool horizontal = false)
        {
            var rect = Child(parent, name);
            Stretch(rect);
            var gradient = rect.gameObject.AddComponent<StopaWash>();
            gradient.From = start;
            gradient.To = end;
            gradient.Horizontal = horizontal;
            gradient.raycastTarget = false;
        }

        internal static void Rule(RectTransform parent, string name, float x, float y, float width, float height, Color color) =>
            Image(Box(parent, name, x, y, width, height), color);

        internal RectTransform FramedSurface(RectTransform parent, string name, float x, float y,
            float width, float height, Color background, Color border)
        {
            var outer = Panel(parent, name, x, y, width, height, border).rectTransform;
            Panel(outer, "Inset", 2, 2, width - 4, height - 4, background);
            return outer;
        }

        internal static void ChromeButton(Button button, bool primary)
        {
            var colors = button.colors;
            if (LightTheme)
            {
                colors.normalColor = primary ? Amber : ColorFrom(0xE9EEEF);
                colors.highlightedColor = primary ? ColorFrom(0x9A4708) : ColorFrom(0xDCE4E6);
                colors.selectedColor = primary ? ColorFrom(0x9A4708) : ColorFrom(0xDCE4E6);
                colors.pressedColor = primary ? ColorFrom(0x7C3906) : ColorFrom(0xCBD5D8);
                colors.disabledColor = ColorFrom(0xF1F4F4);
            }
            else
            {
                colors.normalColor = primary ? Amber : Glass;
                colors.highlightedColor = primary ? ColorFrom(0xFFE0AE) : ColorFrom(0x26464B);
                colors.selectedColor = primary ? ColorFrom(0xFFDBA1) : ColorFrom(0x24494F);
                colors.pressedColor = primary ? ColorFrom(0xDDB173) : ColorFrom(0x0D1D23);
                colors.disabledColor = ColorFrom(0x28373A);
            }
            colors.fadeDuration = .14f;
            button.colors = colors;
        }

        internal static void Glyph(RectTransform parent, Mark mark, float x, float y, float size, Color tint)
        {
            var rect = Box(parent, mark.ToString(), x, y, size, size);
            var glyph = rect.gameObject.AddComponent<StopaGlyph>();
            glyph.Symbol = mark;
            glyph.color = tint;
            glyph.raycastTarget = false;
        }

        private static Mark AppMark(string key) => key switch
        {
            "app.chat.name" or "app.chat.short" => Mark.Chat,
            "report.title" => Mark.Shield,
            "app.sms.name" => Mark.Mail,
            "app.contacts.name" => Mark.Phone,
            "cases.title" => Mark.Shield,
            "lab.nav" => Mark.Search,
            "nb.app.mail" => Mark.Mail,
            "nb.app.browser" => Mark.Window,
            _ => Mark.Tune
        };

        private static Color AppTint(string key) => key switch
        {
            "app.chat.name" or "app.chat.short" => ColorFrom(0x9CD3FF),
            "report.title" => Amber,
            "app.sms.name" => Mint,
            "app.contacts.name" => ColorFrom(0x9FE5C1),
            "cases.title" => Amber,
            "lab.nav" => ColorFrom(0xD5C7F8),
            "nb.app.mail" => ColorFrom(0x7FD6D0),
            "nb.app.browser" => ColorFrom(0x9CBDFF),
            _ => Cream
        };

        private void AppGlyph(RectTransform parent, string key, float x, float y, float size)
        {
            if (key == "report.title" && DrawPilotArt(parent, "ui_icon_report", x, y, size)) return;
            Color tint = AppTint(key);
            Color backing = Color.Lerp(Glass, tint, .13f);
            FramedSurface(parent, "App icon", x, y, size, size, backing, Color.Lerp(Glass, tint, .33f));
            Glyph(parent, AppMark(key), x + size * .2f, y + size * .2f, size * .6f, tint);
        }
    }

    internal sealed class StopaWash : MaskableGraphic
    {
        internal Color From;
        internal Color To;
        internal bool Horizontal;

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            Rect rect = rectTransform.rect;
            mesh.AddVert(new Vector2(rect.xMin, rect.yMin), Horizontal ? From : To, Vector2.zero);
            mesh.AddVert(new Vector2(rect.xMin, rect.yMax), From, Vector2.zero);
            mesh.AddVert(new Vector2(rect.xMax, rect.yMax), Horizontal ? To : From, Vector2.zero);
            mesh.AddVert(new Vector2(rect.xMax, rect.yMin), To, Vector2.zero);
            mesh.AddTriangle(0, 1, 2);
            mesh.AddTriangle(2, 3, 0);
        }
    }

    internal sealed class StopaTitleRain : MaskableGraphic
    {
        private void Update() => SetVerticesDirty();

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            Rect rect = rectTransform.rect;
            float time = Time.unscaledTime;
            for (int i = 0; i < 38; i++)
            {
                float travel = Mathf.Repeat(i * .317f + time * (.29f + i % 5 * .05f), 1);
                float x = Mathf.Lerp(rect.xMin, rect.xMax, Mathf.Repeat(i * .583f, 1)) - travel * 30f;
                float y = Mathf.Lerp(rect.yMax, rect.yMin, travel);
                float length = 13f + i % 6 * 5f;
                float tail = Mathf.Min(rect.yMax, y + length);
                float alpha = Mathf.Clamp01(8 * Mathf.Min(travel, 1 - travel)) * (.08f + i % 4 * .024f);
                var drop = new Color(.57f, .8f, .94f, alpha);
                var faded = new Color(drop.r, drop.g, drop.b, 0);
                int root = mesh.currentVertCount;
                mesh.AddVert(new Vector2(x, y), drop, Vector2.zero);
                mesh.AddVert(new Vector2(x + 2.4f, tail), faded, Vector2.zero);
                mesh.AddVert(new Vector2(x + 3.6f, tail), faded, Vector2.zero);
                mesh.AddVert(new Vector2(x + 1.15f, y), drop, Vector2.zero);
                mesh.AddTriangle(root, root + 1, root + 2);
                mesh.AddTriangle(root + 2, root + 3, root);
            }
        }
    }

    internal sealed class StopaGlyph : MaskableGraphic
    {
        internal StopaPhone.Mark Symbol;

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            void Stroke(params float[] points)
            {
                for (int i = 2; i < points.Length; i += 2)
                    Segment(mesh, new Vector2(points[i - 2], points[i - 1]), new Vector2(points[i], points[i + 1]));
            }

            switch (Symbol)
            {
                case StopaPhone.Mark.Play:
                    Triangle(mesh, new Vector2(.33f, .19f), new Vector2(.81f, .5f), new Vector2(.33f, .81f));
                    break;
                case StopaPhone.Mark.Arrow: Stroke(.14f,.5f,.84f,.5f,.57f,.23f); Stroke(.84f,.5f,.57f,.77f); break;
                case StopaPhone.Mark.Check: Stroke(.19f,.52f,.42f,.29f,.83f,.72f); break;
                case StopaPhone.Mark.Back: Stroke(.86f,.5f,.16f,.5f,.43f,.23f); Stroke(.16f,.5f,.43f,.77f); break;
                case StopaPhone.Mark.Tune:
                    Stroke(.13f,.24f,.87f,.24f); Stroke(.13f,.50f,.87f,.50f); Stroke(.13f,.76f,.87f,.76f);
                    Stroke(.35f,.13f,.35f,.35f); Stroke(.66f,.39f,.66f,.61f); Stroke(.45f,.65f,.45f,.87f); break;
                case StopaPhone.Mark.Power:
                    Arc(mesh, .5f,.5f,.34f,130,410); Stroke(.5f,.91f,.5f,.48f); break;
                case StopaPhone.Mark.Replay:
                    Arc(mesh, .5f,.5f,.34f,126,435); Stroke(.13f,.59f,.24f,.78f,.43f,.72f); break;
                case StopaPhone.Mark.Window:
                    Stroke(.18f,.18f,.18f,.82f,.82f,.82f,.82f,.18f,.18f,.18f); break;
                case StopaPhone.Mark.Close:
                    Stroke(.22f,.22f,.78f,.78f); Stroke(.22f,.78f,.78f,.22f); break;
                case StopaPhone.Mark.Minimize: Stroke(.22f,.48f,.78f,.48f); break;
                case StopaPhone.Mark.Sound:
                case StopaPhone.Mark.Mute:
                    Stroke(.15f,.39f,.31f,.39f,.53f,.23f,.53f,.77f,.31f,.61f,.15f,.61f,.15f,.39f);
                    if (Symbol == StopaPhone.Mark.Sound)
                    {
                        Arc(mesh,.49f,.5f,.23f,-46,46); Arc(mesh,.52f,.5f,.35f,-46,46);
                    }
                    else { Stroke(.66f,.37f,.86f,.63f); Stroke(.66f,.63f,.86f,.37f); }
                    break;
                case StopaPhone.Mark.Chat:
                    Arc(mesh,.48f,.51f,.31f,47,371); Arc(mesh,.67f,.72f,.046f,0,360); break;
                case StopaPhone.Mark.Mail:
                    Stroke(.12f,.25f,.88f,.25f,.88f,.75f,.12f,.75f,.12f,.25f);
                    Stroke(.12f,.72f,.50f,.43f,.88f,.72f); break;
                case StopaPhone.Mark.Shield:
                    Stroke(.5f,.88f,.83f,.72f,.8f,.42f,.68f,.24f,.5f,.12f,.32f,.24f,.2f,.42f,.17f,.72f,.5f,.88f);
                    Stroke(.33f,.51f,.46f,.38f,.68f,.61f); break;
                case StopaPhone.Mark.Search:
                    Arc(mesh,.42f,.59f,.25f,0,360); Stroke(.59f,.4f,.82f,.18f); break;
                case StopaPhone.Mark.Rotate:
                    Arc(mesh,.5f,.5f,.33f,28,305); Stroke(.57f,.25f,.68f,.23f,.73f,.39f); break;
                case StopaPhone.Mark.Menu:
                    Stroke(.19f,.28f,.81f,.28f); Stroke(.19f,.50f,.81f,.50f); Stroke(.19f,.72f,.81f,.72f); break;
                case StopaPhone.Mark.Badge:
                    Stroke(.13f,.19f,.13f,.72f,.87f,.72f,.87f,.19f,.13f,.19f);
                    Stroke(.38f,.72f,.38f,.87f,.62f,.87f,.62f,.72f);
                    Stroke(.29f,.49f,.71f,.49f); Stroke(.29f,.35f,.57f,.35f); break;
                case StopaPhone.Mark.School:
                    Stroke(.10f,.60f,.50f,.89f,.90f,.60f,.81f,.60f,.81f,.15f,.19f,.15f,.19f,.60f,.10f,.60f);
                    Stroke(.38f,.15f,.38f,.43f,.62f,.43f,.62f,.15f); break;
                case StopaPhone.Mark.Pin:
                    Stroke(.50f,.12f,.25f,.46f,.25f,.62f,.35f,.79f,.50f,.86f,.65f,.79f,.75f,.62f,.75f,.46f,.50f,.12f);
                    Arc(mesh,.50f,.62f,.080f,0,360); break;
                case StopaPhone.Mark.Portrait:
                case StopaPhone.Mark.PhotoPin:
                    Stroke(.12f,.15f,.12f,.85f,.88f,.85f,.88f,.15f,.12f,.15f);
                    if (Symbol == StopaPhone.Mark.Portrait)
                    {
                        Arc(mesh,.50f,.59f,.14f,0,360); Arc(mesh,.50f,.22f,.24f,13,167);
                    }
                    else
                    {
                        Stroke(.25f,.30f,.39f,.48f,.53f,.30f); Stroke(.64f,.33f,.54f,.51f,.54f,.65f,.64f,.73f,.75f,.65f,.75f,.51f,.64f,.33f);
                    }
                    break;
                case StopaPhone.Mark.Contacts:
                    Arc(mesh,.35f,.64f,.13f,0,360); Arc(mesh,.69f,.59f,.11f,0,360);
                    Arc(mesh,.34f,.23f,.23f,0,180); Arc(mesh,.69f,.23f,.18f,0,102); break;
                case StopaPhone.Mark.Lock:
                    Stroke(.21f,.17f,.21f,.59f,.79f,.59f,.79f,.17f,.21f,.17f);
                    Arc(mesh,.50f,.59f,.18f,0,180); Stroke(.50f,.29f,.50f,.45f); break;
                case StopaPhone.Mark.Code:
                    Stroke(.12f,.25f,.12f,.75f,.88f,.75f,.88f,.25f,.12f,.25f);
                    for (int i = 0; i < 6; i++) Arc(mesh,.27f + i % 3 * .23f,.39f + i / 3 * .22f,.035f,0,360);
                    break;
                case StopaPhone.Mark.Phone:
                    Stroke(.26f,.78f,.38f,.66f,.31f,.53f,.47f,.31f,.66f,.38f,.78f,.26f);
                    Stroke(.26f,.78f,.18f,.67f,.22f,.42f,.42f,.22f,.67f,.18f,.78f,.26f);
                    break;
            }
        }

        private void Arc(VertexHelper mesh, float x, float y, float r, float start, float end)
        {
            const int steps = 18;
            var center = new Vector2(x, y);
            Vector2 Point(float t)
            {
                float a = Mathf.Lerp(start, end, t) * Mathf.Deg2Rad;
                return center + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r;
            }
            var before = Point(0);
            for (int i = 1; i <= steps; i++)
            {
                var next = Point((float)i / steps);
                Segment(mesh, before, next);
                before = next;
            }
        }

        private void Segment(VertexHelper mesh, Vector2 a, Vector2 b)
        {
            Vector2 direction = (b - a).normalized;
            Vector2 n = new Vector2(-direction.y, direction.x) * .027f;
            int root = mesh.currentVertCount;
            Vertex(mesh, a - n); Vertex(mesh, a + n); Vertex(mesh, b + n); Vertex(mesh, b - n);
            mesh.AddTriangle(root, root + 1, root + 2);
            mesh.AddTriangle(root + 2, root + 3, root);
        }

        private void Triangle(VertexHelper mesh, Vector2 a, Vector2 b, Vector2 c)
        {
            int root = mesh.currentVertCount;
            Vertex(mesh, a); Vertex(mesh, b); Vertex(mesh, c);
            mesh.AddTriangle(root, root + 2, root + 1);
        }

        private void Vertex(VertexHelper mesh, Vector2 point)
        {
            Rect rect = rectTransform.rect;
            mesh.AddVert(new Vector2(rect.xMin + point.x * rect.width, rect.yMin + point.y * rect.height), color, Vector2.zero);
        }
    }
}
