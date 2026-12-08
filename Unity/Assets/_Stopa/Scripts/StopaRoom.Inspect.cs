using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Stopa
{
    public sealed partial class StopaRoom
    {
        private GameObject phoneProp;
        private Transform phoneInspection;
        private Transform inspectedPhone;
        private float inspectionHeight;
        private float inspectionWidth;
        private float inspectionYaw;
        private float inspectionPitch;
        private TextMeshProUGUI flipLabel;

        private void BuildPhoneInspection()
        {
            if (phoneProp == null) return;

            phoneInspection = new GameObject("Phone inspection").transform;
            inspectedPhone = Group("Phone rotation", Vector3.zero, phoneInspection);
            var model = Instantiate(phoneProp, inspectedPhone, false);
            model.name = "Inspected handset";
            model.transform.localPosition = Vector3.zero;
            model.transform.localRotation = Quaternion.Euler(-90, 0, 0) * phoneProp.transform.localRotation;
            Bounds bounds = ModelBounds(model.transform);
            model.transform.localPosition = -bounds.center;
            inspectionHeight = bounds.size.y;
            inspectionWidth = bounds.size.x;

            var paper = Resources.Load<Texture2D>("StopaRoom/phone-pin-note");
            if (paper != null)
            {
                float width = inspectionWidth * 0.74f;
                var note = Model("Handwritten PIN note", PrimitiveType.Quad,
                    V(0, inspectionHeight * 0.03f, bounds.extents.z + 0.001f),
                    V(width, width * paper.height / paper.width, 1), 0xFFFFFF, inspectedPhone, true);
                note.localRotation = Quaternion.Euler(0, 180, -7);
                var paperMaterial = new Material(displaySurface);
                paperMaterial.SetTexture("_BaseMap", paper);
                interiorFinishes.Add(paperMaterial);
                var renderer = note.GetComponent<MeshRenderer>();
                renderer.sharedMaterial = paperMaterial;
                renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            }

            phoneInspection.SetParent(view.transform, false);
            phoneInspection.gameObject.SetActive(false);
        }

        private void UpdatePhoneInspection()
        {
            if (phoneInspection == null || !phoneInspection.gameObject.activeSelf) return;
            var mouse = Mouse.current;
            if (mouse?.rightButton.isPressed == true)
                RotatePhone(mouse.delta.ReadValue());
            else if (Touchscreen.current?.primaryTouch.press.isPressed == true)
                RotatePhone(Touchscreen.current.primaryTouch.delta.ReadValue());
            PresentPhone();
        }

        private void RotatePhone(Vector2 drag)
        {
            inspectionYaw = Mathf.Repeat(inspectionYaw - drag.x * 0.62f, 360);
            inspectionPitch = Mathf.Clamp(inspectionPitch + drag.y * 0.5f, -56, 56);
        }

        internal bool CanInspectPhone => phoneInspection != null;

        internal void FlipPhone()
        {
            if (phoneInspection == null || mode != Mode.Device || focused != Target.Phone) return;
            bool showInspection = !phoneInspection.gameObject.activeSelf;
            inspectionYaw = showInspection ? 180 : 0;
            inspectionPitch = 0;
            phoneInspection.gameObject.SetActive(showInspection);
            phone.SetPhoneFront(!showInspection);
            SyncFlipButton();
            if (showInspection) PresentPhone();
        }

        private void PresentPhone()
        {
            var orientation = Quaternion.Euler(inspectionPitch, inspectionYaw, 0);
            const float distance = 1.05f;
            float halfHeight = distance * Mathf.Tan(view.fieldOfView * 0.5f * Mathf.Deg2Rad);
            float scale = Mathf.Min(halfHeight * 1.44f / inspectionHeight,
                halfHeight * view.aspect * 1.68f / inspectionWidth);
            phoneInspection.localPosition = V(0, -halfHeight * 0.07f, distance);
            phoneInspection.localScale = Vector3.one * scale;
            inspectedPhone.localRotation = orientation;
            if ((orientation * Vector3.forward).z < -0.74f) phone.SeePhoneNote();
        }

        private void ClosePhoneInspection()
        {
            inspectionYaw = inspectionPitch = 0;
            if (phoneInspection != null) phoneInspection.gameObject.SetActive(false);
            if (phoneProp != null) phoneProp.SetActive(true);
        }

        private void SyncFlipButton()
        {
            bool available = mode == Mode.Device && focused == Target.Phone && phoneInspection != null;
            flipLabel.transform.parent.gameObject.SetActive(available);
            flipLabel.text = phone.TextForRoom(available && phoneInspection.gameObject.activeSelf
                ? "room.phone.front" : "room.phone.flip");
        }
    }
}
