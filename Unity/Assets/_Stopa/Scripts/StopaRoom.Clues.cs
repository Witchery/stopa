using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Stopa
{
    public sealed partial class StopaRoom
    {
        private Transform wardrobeClues;
        private GameObject wardrobeActions;
        private GameObject wardrobeClueCard;
        private TextMeshProUGUI wardrobeToggleLabel;
        private TextMeshProUGUI envelopeLabel;
        private TextMeshProUGUI photoLabel;
        private RenderTexture camPreview;
        private Camera previewCamera;
        private bool callPreviewReady;

        private void BuildFallbackWardrobe()
        {
            var cabinet = Group("Wardrobe", V(3.24f, .045f, -1.56f));
            Model("Back", PrimitiveType.Cube, V(.66f, .98f, 0), V(.1f, 1.96f, 1.46f), Wood, cabinet);
            foreach (float side in new[] { -.73f, .73f })
                Model("Side", PrimitiveType.Cube, V(.32f, .98f, side), V(.7f, 1.96f, .09f), Wood, cabinet);
            foreach (float height in new[] { .04f, 1.93f })
                Model("Frame", PrimitiveType.Cube, V(.32f, height, 0), V(.7f, .08f, 1.46f), Wood, cabinet);
            var hinge = Group("Wardrobe hinge fallback", V(0, 0, -.73f), cabinet);
            Model("Door", PrimitiveType.Cube, V(0, .98f, .72f), V(.07f, 1.87f, 1.39f), LightWood, hinge);
            Model("Handle", PrimitiveType.Cube, V(-.055f, 1.09f, 1.29f), V(.07f, .16f, .035f), Brass, hinge);
            wardrobeDoors.Add((hinge, Quaternion.identity, -80));
            Clickable(Target.Wardrobe, V(0, .98f, .72f), V(.14f, 1.87f, 1.39f), hinge);
        }

        private void BuildWardrobeClues(float front, float center)
        {
            wardrobeClues = Group("Wardrobe clues", V(front, 1.06f, center));
            Model("Keepsake shelf", PrimitiveType.Cube, V(.125f, -.06f, -.07f), V(.28f, .04f, 1.04f), Wood, wardrobeClues);
            var envelope = Group("Club envelope", V(.02f, .102f, -.384f), wardrobeClues);
            envelope.localRotation = Quaternion.Euler(7, -7, -11);
            Model("Envelope stock", PrimitiveType.Cube, V(0, 0, 0), V(.023f, .23f, .32f), 0xD6A46B, envelope);
            Model("Envelope flap", PrimitiveType.Cube, V(-.014f, .065f, 0), V(.006f, .093f, .29f), 0xF5CA8B, envelope);
            Model("Club wax seal", PrimitiveType.Cylinder, V(-.024f, .013f, 0),
                V(.066f, .009f, .066f), 0x9E3D56, envelope).localRotation = Quaternion.Euler(0, 0, 90);
            Clickable(Target.WardrobeEnvelope, Vector3.zero, V(.095f, .26f, .34f), envelope);

            var photo = Group("Test photo", V(.03f, .095f, .22f), wardrobeClues);
            photo.localRotation = Quaternion.Euler(-9, 12, 14);
            Model("Print border", PrimitiveType.Cube, V(0, 0, 0), V(.019f, .253f, .21f), 0xEBDECF, photo);
            Model("Print image", PrimitiveType.Cube, V(-.013f, .014f, 0), V(.006f, .165f, .174f), 0x325A67, photo);
            Model("Window on print", PrimitiveType.Cube, V(-.018f, .027f, -.02f), V(.006f, .101f, .078f), 0xEBB86F, photo);
            Clickable(Target.WardrobePhoto, Vector3.zero, V(.092f, .28f, .24f), photo);
            wardrobeClues.gameObject.SetActive(false);
        }

        private void BuildWardrobeActions(RectTransform toolbar)
        {
            var dock = StopaPhone.Box(toolbar, "Wardrobe actions", 40, 298, 358, 214);
            wardrobeActions = dock.gameObject;
            wardrobeToggleLabel = RoomButton(dock, "room.wardrobe.toggle", 0, 0, 358, 57, () => Act(Target.Wardrobe));
            envelopeLabel = RoomButton(dock, "room.wardrobeenvelope", 0, 70, 358, 57, () => Act(Target.WardrobeEnvelope),
                icon: StopaPhone.Mark.Mail);
            photoLabel = RoomButton(dock, "room.wardrobephoto", 0, 140, 358, 57, () => Act(Target.WardrobePhoto),
                icon: StopaPhone.Mark.Window);
        }

        private void SyncWardrobeClues()
        {
            if (wardrobeClues != null) wardrobeClues.gameObject.SetActive(wardrobeOpen);
            wardrobeActions.SetActive(mode == Mode.Room && station == Target.WalkWardrobe);
            wardrobeToggleLabel.text = phone.TextForRoom(wardrobeOpen ? "room.wardrobe.shut" : "room.wardrobe.unlatch");
            envelopeLabel.text = phone.TextForRoom("room.wardrobeenvelope");
            photoLabel.text = phone.TextForRoom("room.wardrobephoto");
            envelopeLabel.transform.parent.gameObject.SetActive(wardrobeOpen);
            photoLabel.transform.parent.gameObject.SetActive(wardrobeOpen);
        }

        private void InspectWardrobeClue(Target target)
        {
            bool envelope = target == Target.WardrobeEnvelope;
            phone.ReadWardrobeClue(envelope);
            CloseWardrobeClue();
            var card = phone.FramedSurface(hud, "Wardrobe clue", 0, 0, 593, 355, StopaPhone.Night, StopaPhone.Seam);
            card.anchorMin = card.anchorMax = card.pivot = new Vector2(1, .5f);
            card.anchoredPosition = new Vector2(-51, 35);
            wardrobeClueCard = card.gameObject;
            StopaPhone.Glyph(card, envelope ? StopaPhone.Mark.Mail : StopaPhone.Mark.Window, 31, 31, 47, StopaPhone.Amber);
            phone.Label(card, "Clue title", phone.TextForRoom(Key(target)), 95, 21, 472, 65, 41, StopaPhone.Cream, true);
            if (envelope)
                phone.DrawWardrobeSymbols(card, 32, 99);
            else
            {
                var print = phone.Panel(card, "Sample print", 37, 97, 146, 117, StopaPhone.Cream).rectTransform;
                phone.Panel(print, "Evening sky", 8, 8, 130, 94, StopaPhone.Glass);
                StopaPhone.Glyph(print, StopaPhone.Mark.Window, 31, 12, 86, StopaPhone.Amber);
                phone.Label(card, "Test photo clue", phone.TextForRoom("room.task.photoClue"), 205, 99, 352, 116,
                    29, StopaPhone.Cream, true);
            }
            phone.Label(card, "Quest link", phone.TextForRoom(envelope ? "room.task.envelopeClue" : "room.task.photoLink"),
                34, 222, 525, 59, 27, StopaPhone.Mist);
            var close = RoomButton(card, "room.clue.close", 34, 286, 523, 53, CloseWardrobeClue);
            close.text = phone.TextForRoom("room.clue.close");
        }

        private Texture2D postcardFront;
        private RectTransform postcardFace;
        private GameObject postcardBack;
        private GameObject postcardPicture;
        private bool postcardShowsBack;
        private float postcardFlipStart = -1f;
        private bool postcardSwapped;

        // 2D náhľad pohľadnice; používa rovnaké miesto ako karty v skrini. Pri priblíženom telefóne je vľavo
        // od neho a nezakrýva klávesnicu, takže sa dá zadávať PIN. Klik na náhľad pohľadnicu otočí.
        private void InspectPostcard()
        {
            CloseWardrobeClue();
            bool beside = mode == Mode.Device;
            float width = 640;
            if (beside)
            {
                var corners = new Vector3[4];
                phone.PhoneFrame.GetWorldCorners(corners);
                float phoneLeft = hud.InverseTransformPoint(corners[0]).x;
                width = Mathf.Clamp(phoneLeft - 40 - 24, 300, 640);
            }
            float height = Mathf.Round(width * .7f);
            var root = StopaPhone.Box(hud, "Postcard preview", 0, 0, width, height + 67);
            root.anchorMin = root.anchorMax = root.pivot = new Vector2(beside ? 0 : 1, .5f);
            root.anchoredPosition = new Vector2(beside ? 40 : -51, 35);
            wardrobeClueCard = root.gameObject;

            postcardFace = phone.FramedSurface(root, "Postcard", 0, 0, width, height, Rgb(0xF3E6D0), Rgb(0xC9B08E));
            postcardFace.pivot = new Vector2(.5f, 1);
            postcardFace.anchoredPosition = new Vector2(width / 2, 0);
            float k = width / 640f;
            Color ink = Rgb(0x4A3324);
            var back = StopaPhone.Box(postcardFace, "Back", 0, 0, width, height);
            postcardBack = back.gameObject;
            var paper = Resources.Load<Texture2D>("StopaRoom/postcard-back");
            if (paper != null)
            {
                var stock = back.gameObject.AddComponent<RawImage>();
                stock.texture = paper;
                stock.raycastTarget = false;
            }
            phone.Label(back, "Postcard side", phone.TextForRoom("live.postcard.side"), 34 * k, 22 * k, 430 * k, 40 * k,
                24 * k, Rgb(0x7A5C46));
            phone.Label(back, "Postcard wish", phone.TextForRoom("live.postcard.wish"), 34 * k, 146 * k, width - 68 * k, 120 * k,
                38 * k, ink, alignment: TextAlignmentOptions.TopLeft);
            phone.Label(back, "Postcard signature", phone.TextForRoom("live.postcard.sign"), 34 * k, 273 * k, 408 * k,
                120 * k, 31 * k, ink, alignment: TextAlignmentOptions.TopLeft);
            var picture = StopaPhone.Box(postcardFace, "Front", 10, 10, width - 20, height - 20);
            postcardPicture = picture.gameObject;
            var raw = picture.gameObject.AddComponent<RawImage>();
            raw.texture = postcardFront;
            raw.raycastTarget = false;

            var flip = phone.Panel(postcardFace, "Flip", 0, 0, width, height, new Color(1, 1, 1, 0));
            flip.raycastTarget = true;
            flip.gameObject.AddComponent<Button>().onClick.AddListener(FlipPostcard);
            postcardShowsBack = true;
            postcardFlipStart = -1f;
            ShowPostcardSide();

            var close = RoomButton(root, "room.clue.close", 0, height + 14, width, 53, CloseWardrobeClue);
            close.text = phone.TextForRoom("room.clue.close");
        }

        private void FlipPostcard()
        {
            phone.PlayRoomSound();
            if (phone.ReducedMotion)
            {
                postcardShowsBack = !postcardShowsBack;
                ShowPostcardSide();
                return;
            }
            postcardFlipStart = Time.unscaledTime;
            postcardSwapped = false;
        }

        private void ShowPostcardSide()
        {
            if (postcardBack != null) postcardBack.SetActive(postcardShowsBack);
            if (postcardPicture != null) postcardPicture.SetActive(!postcardShowsBack && postcardFront != null);
        }

        // Otočenie: karta sa zúži na hranu, vymení stranu a roztiahne sa späť (0,3 s).
        private void AnimatePostcardFlip()
        {
            if (postcardFlipStart < 0 || postcardFace == null) return;
            float t = Mathf.Clamp01((Time.unscaledTime - postcardFlipStart) / .3f);
            bool secondHalf = t >= .5f;
            if (secondHalf && !postcardSwapped)
            {
                postcardSwapped = true;
                postcardShowsBack = !postcardShowsBack;
                ShowPostcardSide();
            }
            float scale = secondHalf ? (t - .5f) * 2f : 1f - t * 2f;
            postcardFace.localScale = new Vector3(Mathf.Max(.02f, scale), 1, 1);
            if (t >= 1f)
            {
                postcardFace.localScale = Vector3.one;
                postcardFlipStart = -1f;
            }
        }

        private void CloseWardrobeClue()
        {
            if (wardrobeClueCard == null) return;
            wardrobeClueCard.SetActive(false);
            Destroy(wardrobeClueCard);
            wardrobeClueCard = null;
        }

        internal RenderTexture CaptureCallPreview()
        {
            if (callPreviewReady && camPreview.IsCreated()) return camPreview;
            if (previewCamera == null)
            {
                var mount = Group("Call preview camera", V(-1.16f, 2.45f, .53f));
                previewCamera = mount.gameObject.AddComponent<Camera>();
                previewCamera.CopyFrom(view);
                previewCamera.enabled = false;
                var position = V(-1.16f, 2.45f, .53f);
                mount.SetPositionAndRotation(position, Quaternion.LookRotation(V(-1.16f, 2.39f, 2.91f) - position));
                previewCamera.ResetWorldToCameraMatrix();
                previewCamera.ResetProjectionMatrix();
                previewCamera.fieldOfView = 42;
                previewCamera.GetUniversalAdditionalCameraData().SetRenderer(1);
                camPreview = new RenderTexture(640, 360, 24) { name = "STOPA simulated call" };
            }
            RenderPipeline.SubmitRenderRequest(previewCamera,
                new UniversalRenderPipeline.SingleCameraRequest { destination = camPreview });
            callPreviewReady = true;
            return camPreview;
        }
    }
}
