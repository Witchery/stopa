using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Stopa
{
    [DisallowMultipleComponent]
    public sealed partial class StopaRoom : MonoBehaviour
    {
        [SerializeField] private Material surface;
        [SerializeField] private Material displaySurface;

        private enum Target
        {
            Phone, Laptop, Window, Curtains, Lamp, Bed, WalkEntrance, WalkDesk, WalkWindow, WalkBed, Door,
            Wardrobe, WalkWardrobe, WardrobeEnvelope, WardrobePhoto, Postcard
        }
        private enum Mode { Room, Approaching, Device, Returning, Sleeping, Walking }
        private readonly Dictionary<Collider, Target> interactive = new();
        private readonly Dictionary<(int rgb, bool unlit), Material> colors = new();

        internal PasswordCutscene CreatePasswordCutscene(Texture2D stormPlate) =>
            new PasswordCutscene(surface, displaySurface, stormPlate,
                Resources.Load<GameObject>("StopaRoom/cyberpunk-hacker"));

        private StopaPhone phone;
        private Camera view;
        private Transform geometry;
        private Transform windowPivot;
        private Transform rightWindowPivot;
        private Transform doorHinge;
        private Quaternion doorAtRest;
        private bool doorOpen;
        private InputAction pauseAction;
        private readonly List<(Transform hinge, Quaternion closedRotation, float swing)> wardrobeDoors = new();
        private bool wardrobeOpen;
        private Transform curtainLeft;
        private Transform curtainRight;
        private Target station = Target.WalkEntrance;
        private Vector2 lookOffset;
        private readonly Stack<(Target station, Vector2 look)> stationHistory = new();
        private Light deskLight;
        private Light keyLight;
        private Light windowFill;
        private RectTransform hud;
        private GameObject roomToolbar;
        private GameObject returnButton;
        private GameObject sleepOverlay;
        private TextMeshProUGUI hoverText;
        private TextMeshProUGUI title;
        private TextMeshProUGUI instructions;
        private TextMeshProUGUI menuLabel;
        private (Target target, TextMeshProUGUI caption)[] shortcuts;
        private TextMeshProUGUI backLabel;
        private TextMeshProUGUI stepBackLabel;
        private UnityEngine.UI.Button stepBackButton;
        private TextMeshProUGUI sleepLabel;
        private TextMeshProUGUI wakeLabel;
        private float statusUntil;
        private Mode mode;
        private Target focused;
        private bool windowOpen;
        private bool curtainsClosed;
        private bool lampOn;
        private Color RoomAmbient => lampOn ? Rgb(0x88717C) : Rgb(0x6A5862);
        private CameraPose from;
        private CameraPose to;
        private float transitionStart;

        private readonly struct CameraPose
        {
            public readonly Vector3 Position;
            public readonly Quaternion Rotation;
            public readonly float FieldOfView;

            public CameraPose(Vector3 position, Vector3 point, float fieldOfView)
            {
                Position = position;
                Rotation = Quaternion.LookRotation(point - position);
                FieldOfView = fieldOfView;
            }

            public CameraPose(Camera camera)
            {
                Position = camera.transform.position;
                Rotation = camera.transform.rotation;
                FieldOfView = camera.fieldOfView;
            }
        }

        internal void Initialize(StopaPhone controller, RectTransform parent)
        {
            phone = controller;
            // Bind all keyboards, even if the active input device changes during chat.
            pauseAction = new InputAction("Pause", InputActionType.Button, "<Keyboard>/escape");
            pauseAction.Enable();
#if UNITY_STANDALONE && !UNITY_EDITOR
            SetFullScreen(true);
#endif
            view = Camera.main;
            view.orthographic = false;
            view.nearClipPlane = 0.035f;
            view.farClipPlane = 75f;
            view.clearFlags = CameraClearFlags.SolidColor;
            view.backgroundColor = Rgb(0x200E18);
            view.GetUniversalAdditionalCameraData().SetRenderer(1);

            geometry = new GameObject("STOPA Room").transform;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = RoomAmbient;
            BuildRoom();
            BuildHud(parent);
            Apply(RoomPose());
            SyncHud();
        }

        private CameraPose RoomPose()
        {
            Vector3 position;
            Vector3 lookAt;
            switch (station)
            {
                case Target.WalkDesk:
                    position = V(-2.19f, 1.66f, 0.06f);
                    lookAt = V(-1.55f, 1.42f, 2.19f);
                    break;
                case Target.WalkWindow:
                    position = V(0.30f, 1.69f, 1.48f);
                    lookAt = V(-1.00f, 2.11f, 3.10f);
                    break;
                case Target.WalkBed:
                    position = V(1.34f, 1.64f, -0.90f);
                    lookAt = V(2.30f, 1.09f, 1.48f);
                    break;
                case Target.WalkWardrobe:
                    position = V(1.68f, 1.53f, -1.70f);
                    lookAt = V(3.41f, 1.20f, -1.56f);
                    break;
                default:
                    position = V(0.1f, 1.66f, -2.83f);
                    lookAt = V(-0.45f, 1.33f, 1.65f);
                    break;
            }

            Vector3 toward = lookAt - position;
            var yaw = Quaternion.Euler(0, lookOffset.x, 0);
            Vector3 right = Vector3.Cross(Vector3.up, yaw * toward).normalized;
            Vector3 direction = Quaternion.AngleAxis(lookOffset.y, right) * (yaw * toward);
            return new CameraPose(position, position + direction, view.aspect < 1f ? 67 : 63);
        }

        private CameraPose DevicePose(Target target)
        {
            return target == Target.Phone
                ? new CameraPose(new Vector3(-1.92f, 2.62f, 0.87f), new Vector3(-1.89f, 1.20f, 1.90f), 36)
                : new CameraPose(new Vector3(-1.96f, 2.46f, 0.90f), new Vector3(-1.22f, 1.52f, 2.12f), 38);
        }

        private void Apply(CameraPose pose)
        {
            view.transform.SetPositionAndRotation(pose.Position, pose.Rotation);
            view.fieldOfView = pose.FieldOfView;
        }

        private void Begin(Mode nextMode, CameraPose destination)
        {
            from = new CameraPose(view);
            to = destination;
            transitionStart = Time.unscaledTime;
            mode = nextMode;
            SyncHud();
        }

        private void Update()
        {
            if (view == null) return;
            ResizeHud();
            if (Keyboard.current?.f11Key.wasPressedThisFrame == true) ToggleFullScreen();
            if (pauseAction.WasPerformedThisFrame()) phone.ToggleMenu();
            if (phone.MenuOpen)
            {
                transitionStart += Time.unscaledDeltaTime;
                return;
            }

            AnimateRoom();
            AnimateNavigationMarkers();
            AnimatePostcardFlip();
            switch (mode)
            {
                case Mode.Room:
                    ReadRoomNavigation();
                    if (mode != Mode.Room) break;
                    Apply(RoomPose());
                    InspectPointer();
                    break;
                case Mode.Approaching:
                case Mode.Returning:
                case Mode.Walking:
                    UpdateTravel();
                    break;
                case Mode.Device:
                    if (focused == Target.Phone) InspectDevicePointer();
                    break;
            }
        }

        private void ReadRoomNavigation()
        {
            var input = Keyboard.current;
            if (input != null)
            {
                if (input.backspaceKey.wasPressedThisFrame) WalkBack();
                else if (input.digit1Key.wasPressedThisFrame) WalkTo(Target.WalkEntrance);
                else if (input.digit2Key.wasPressedThisFrame) WalkTo(Target.WalkDesk);
                else if (input.digit3Key.wasPressedThisFrame) WalkTo(Target.WalkWindow);
                else if (input.digit4Key.wasPressedThisFrame) WalkTo(Target.WalkBed);
                else if (input.digit5Key.wasPressedThisFrame && wardrobeDoors.Count > 0) WalkTo(Target.WalkWardrobe);
            }

            if (Mouse.current?.rightButton.isPressed != true) return;
            Vector2 delta = Mouse.current.delta.ReadValue() * 0.17f;
            lookOffset.x = Mathf.Repeat(lookOffset.x + delta.x + 180f, 360f) - 180f;
            lookOffset.y = Mathf.Clamp(lookOffset.y - delta.y, -55f, 65f);
        }

        private void WalkTo(Target destination)
        {
            CloseWardrobeClue();
            if (station != destination)
                stationHistory.Push((station, lookOffset));
            station = destination;
            lookOffset = Vector2.zero;
            Begin(Mode.Walking, RoomPose());
        }

        private void WalkBack()
        {
            if (mode != Mode.Room || stationHistory.Count == 0) return;
            CloseWardrobeClue();
            (station, lookOffset) = stationHistory.Pop();
            phone.PlayRoomSound();
            Begin(Mode.Walking, RoomPose());
        }

        private void UpdateTravel()
        {
            float t = phone.ReducedMotion ? 1 : Mathf.Clamp01((Time.unscaledTime - transitionStart) / 0.66f);
            float progress = t * t * (3f - 2f * t);
            view.transform.SetPositionAndRotation(Vector3.Lerp(from.Position, to.Position, progress),
                Quaternion.Slerp(from.Rotation, to.Rotation, progress));
            view.fieldOfView = Mathf.Lerp(from.FieldOfView, to.FieldOfView, progress);
            if (t < 1f) return;

            mode = mode == Mode.Approaching ? Mode.Device : Mode.Room;
            if (mode == Mode.Device)
            {
                if (focused == Target.Phone && phoneProp != null) phoneProp.SetActive(false);
                phone.OpenDevice(focused == Target.Laptop);
            }
            SyncHud();
        }

        private void InspectPointer()
        {
            if (Mouse.current == null && Touchscreen.current == null) return;
            var touch = Touchscreen.current?.primaryTouch;
            bool touchPressed = touch?.press.wasPressedThisFrame == true;
            bool pressed = touchPressed || Mouse.current?.leftButton.wasPressedThisFrame == true;
            Vector2 point = touchPressed ? touch.position.ReadValue()
                : Mouse.current?.position.ReadValue() ?? new Vector2(-1, -1);
            int pointer = touchPressed ? touch.touchId.ReadValue() : -1;
            bool overHud = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(pointer);
            if (!overHud && Physics.Raycast(view.ScreenPointToRay(point), out RaycastHit hit, 50f, 1 << 28)
                && interactive.TryGetValue(hit.collider, out Target target))
            {
                if (Time.unscaledTime >= statusUntil) hoverText.text = phone.TextForRoom(Key(target));
                if (pressed) Act(target);
            }
            else if (Time.unscaledTime >= statusUntil)
            {
                hoverText.text = "";
            }
        }

        // Pri priblíženom telefóne sa dá kliknúť iba na pohľadnicu vedľa neho (C, pripomienka PM k T09).
        private void InspectDevicePointer()
        {
            var touch = Touchscreen.current?.primaryTouch;
            bool touchPressed = touch?.press.wasPressedThisFrame == true;
            if (!touchPressed && Mouse.current?.leftButton.wasPressedThisFrame != true) return;
            Vector2 point = touchPressed ? touch.position.ReadValue() : Mouse.current.position.ReadValue();
            int pointer = touchPressed ? touch.touchId.ReadValue() : -1;
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(pointer)) return;
            if (Physics.Raycast(view.ScreenPointToRay(point), out RaycastHit hit, 50f, 1 << 28)
                && interactive.TryGetValue(hit.collider, out Target target) && target == Target.Postcard)
            {
                phone.PlayRoomSound();
                InspectPostcard();
            }
        }

        private void Act(Target target)
        {
            if (mode != Mode.Room) return;
            phone.PlayRoomSound();
            switch (target)
            {
                case Target.Phone:
                case Target.Laptop:
                    CloseWardrobeClue();
                    focused = target;
                    Begin(Mode.Approaching, DevicePose(target));
                    break;
                case Target.Window:
                    windowOpen = !windowOpen;
                    Status(windowOpen ? "room.window.open" : "room.window.closed");
                    break;
                case Target.Curtains:
                    curtainsClosed = !curtainsClosed;
                    phone.SetCurtainProgress(curtainsClosed);
                    Status(curtainsClosed ? "room.curtains.closed" : "room.curtains.open");
                    break;
                case Target.Lamp:
                    lampOn = !lampOn;
                    Status(lampOn ? "room.lamp.on" : "room.lamp.off");
                    phone.RefreshPinSmudges();
                    break;
                case Target.Bed:
                    CloseWardrobeClue();
                    mode = Mode.Sleeping;
                    SyncHud();
                    break;
                case Target.Door:
                    doorOpen = !doorOpen;
                    Status(doorOpen ? "room.door.open" : "room.door.closed");
                    break;
                case Target.Wardrobe:
                    wardrobeOpen = !wardrobeOpen;
                    if (!wardrobeOpen) CloseWardrobeClue();
                    SyncWardrobeClues();
                    Status(wardrobeOpen ? "room.wardrobe.open" : "room.wardrobe.closed");
                    break;
                case Target.WardrobeEnvelope:
                case Target.WardrobePhoto:
                    if (wardrobeOpen) InspectWardrobeClue(target);
                    break;
                case Target.Postcard:
                    InspectPostcard();
                    break;
                case Target.WalkEntrance:
                case Target.WalkDesk:
                case Target.WalkWindow:
                case Target.WalkBed:
                case Target.WalkWardrobe:
                    WalkTo(target);
                    break;
            }
        }

        internal void FocusLaptop()
        {
            if (mode == Mode.Device)
            {
                callPreviewReady = false;
                CloseWardrobeClue();
                RestorePhoneProp();
                phone.CloseDevice();
                mode = Mode.Room;
            }
            if (mode == Mode.Sleeping) mode = Mode.Room;
            Act(Target.Laptop);
        }

        private void ReturnToRoom()
        {
            if (mode != Mode.Device) return;
            callPreviewReady = false;
            CloseWardrobeClue();
            RestorePhoneProp();
            phone.CloseDevice();
            Begin(Mode.Returning, RoomPose());
        }

        private void Wake()
        {
            phone.PlayRoomSound();
            mode = Mode.Room;
            SyncHud();
        }

        private void AnimateRoom()
        {
            float frame = phone.ReducedMotion ? 1 : 1f - Mathf.Exp(-7f * Time.unscaledDeltaTime);
            windowPivot.localRotation = Quaternion.Slerp(windowPivot.localRotation,
                Quaternion.Euler(0, windowOpen ? 54 : -9, 0), frame);
            rightWindowPivot.localRotation = Quaternion.Slerp(rightWindowPivot.localRotation,
                Quaternion.Euler(0, windowOpen ? -46 : 9, 0), frame);
            if (doorHinge != null)
                doorHinge.localRotation = Quaternion.Slerp(doorHinge.localRotation,
                    doorAtRest * Quaternion.Euler(0, doorOpen ? -75 : 0, 0), frame);
            AnimateWardrobe(frame);
            curtainLeft.localScale = Vector3.Lerp(curtainLeft.localScale,
                new Vector3(curtainsClosed ? 1.23f : 0.43f, 1, 1), frame);
            curtainRight.localScale = Vector3.Lerp(curtainRight.localScale,
                new Vector3(curtainsClosed ? 1.23f : 0.43f, 1, 1), frame);
            deskLight.intensity = Mathf.Lerp(deskLight.intensity, lampOn ? 3.25f : 0, frame);
            windowFill.intensity = Mathf.Lerp(windowFill.intensity, curtainsClosed ? 0.16f : 3.5f, frame);
            keyLight.intensity = Mathf.Lerp(keyLight.intensity, (curtainsClosed ? 0.65f : 1.12f) * (lampOn ? 1f : .8f), frame);
            RenderSettings.ambientLight = Color.Lerp(RenderSettings.ambientLight, RoomAmbient, frame);
        }

        private void AnimateWardrobe(float frame)
        {
            foreach (var door in wardrobeDoors)
            {
                var rotation = door.closedRotation * Quaternion.Euler(0, wardrobeOpen ? door.swing : 0, 0);
                door.hinge.localRotation = Quaternion.Slerp(door.hinge.localRotation, rotation, frame);
            }
        }

        internal static void ToggleFullScreen()
        {
#if UNITY_STANDALONE && !UNITY_EDITOR
            SetFullScreen(!Screen.fullScreen);
#endif
        }

#if UNITY_STANDALONE && !UNITY_EDITOR
        private static void SetFullScreen(bool fullScreen)
        {
            if (fullScreen)
            {
                Resolution desktop = Screen.currentResolution;
                Screen.SetResolution(desktop.width, desktop.height, FullScreenMode.FullScreenWindow);
            }
            else
            {
                Resolution desktop = Screen.currentResolution;
                int height = Mathf.Max(360, Mathf.Min(810, Mathf.RoundToInt(desktop.height * 0.78f)));
                int width = Mathf.Min(Mathf.RoundToInt(height * 16f / 9f), Mathf.RoundToInt(desktop.width * 0.9f));
                Screen.SetResolution(width, height, FullScreenMode.Windowed);
            }
        }
#endif

        private void Status(string key)
        {
            hoverText.text = phone.TextForRoom(key);
            statusUntil = Time.unscaledTime + 2.15f;
        }

        private static string Key(Target target) =>
            target == Target.Postcard ? "live.room.postcard" : "room." + target.ToString().ToLowerInvariant();

        internal bool LampOn => lampOn;

        private void OnDestroy()
        {
            pauseAction?.Dispose();
            foreach (Material material in colors.Values)
                if (material != null) Destroy(material);
            foreach (Material material in interiorFinishes)
                if (material != null) Destroy(material);
            foreach (Mesh mesh in curtainsMeshes) if (mesh != null) Destroy(mesh);
            if (camPreview != null)
            {
                camPreview.Release();
                Destroy(camPreview);
            }
            if (geometry != null) Destroy(geometry.gameObject);
        }
    }
}
