using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Stopa
{
    public sealed partial class StopaPhone
    {
        private const string StormPlateResource = "StopaUI/password-storm";
        private const string TerminalAnimation = "> 0100 0010 0011\n> 1010 0100 1001\n> *************";
        private PasswordCutscene passwordCutscene;
        private RectTransform cutsceneRoot;
        private RectTransform cutsceneVideo;
        private RectTransform cutsceneControls;
        private GameObject cutscenePriorSelection;
        private TextMeshProUGUI cutsceneLog;
        private TextMeshProUGUI cutscenePhrase;
        private CanvasGroup cutsceneReveal;
        private AudioSource cutsceneAudio;
        private AudioClip cutsceneSound;
        private float cutsceneTime;
        private bool cutscenePaused;

        private void PlayPasswordCutscene()
        {
            if (passwordCutscene != null || passwordChallenge.Level != PasswordLevel.Weak) return;
            var stormPlate = Resources.Load<Texture2D>(StormPlateResource);
            passwordCutscene = room.CreatePasswordCutscene(stormPlate);
            cutsceneTime = 0;
            cutscenePaused = false;
            cutsceneRoot = Child((RectTransform)gameInput.transform, "Password cutscene overlay");
            Stretch(cutsceneRoot);
            Image(cutsceneRoot, ColorFrom(0x090913)).raycastTarget = true;

            cutsceneVideo = Child(cutsceneRoot, "Live camera");
            cutsceneVideo.gameObject.AddComponent<RawImage>().texture = passwordCutscene.Frame;
            var fit = cutsceneVideo.gameObject.AddComponent<AspectRatioFitter>();
            fit.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
            fit.aspectRatio = 16f / 9f;

            cutsceneControls = Box(cutsceneVideo, "Cutscene control anchor", 0, 0, 300, 92);
            cutsceneControls.anchorMin = cutsceneControls.anchorMax = cutsceneControls.pivot = new Vector2(1, 0);
            var button = ButtonAt(cutsceneControls, "lab.password.skip", 18, 12, 262, 59, EndPasswordCutscene, fontSize: 28);
            var nav = button.navigation;
            nav.mode = Navigation.Mode.None;
            button.navigation = nav;
            cutscenePriorSelection = EventSystem.current?.currentSelectedGameObject;
            EventSystem.current?.SetSelectedGameObject(button.gameObject);

            BuildCutsceneScreen(passwordCutscene.Screen);
            cutsceneAudio = cutsceneRoot.gameObject.AddComponent<AudioSource>();
            cutsceneAudio.playOnAwake = false;
            if (cutsceneSound == null) cutsceneSound = MakeCutsceneSound();
            cutsceneAudio.clip = cutsceneSound;
            cutsceneAudio.mute = !soundEnabled;
            cutsceneAudio.Play();
            Canvas.ForceUpdateCanvases();
            ResizeCutsceneControls();
            PaintCutscene(0);
        }

        private void BuildCutsceneScreen(RectTransform display)
        {
            Color mint = ColorFrom(0xA3EFD2);
            Label(display, "Simulation label", T("lab.password.simulation"), 45, 28, 707, 53, 33, mint, true);
            Panel(display, "Terminal divider", 45, 87, 819, 4, ColorFrom(0x416E6D));
            cutsceneLog = Label(display, "Decorative terminal text", "", 48, 122, 802, 239, 53, mint, true,
                TextAlignmentOptions.TopLeft);
            var card = Panel(display, "Cutscene password reveal", 28, 123, 854, 321, ColorFrom(0x38223C)).rectTransform;
            cutsceneReveal = card.gameObject.AddComponent<CanvasGroup>();
            Panel(card, "Alert line", 23, 27, 9, 56, ColorFrom(0xF37B9E));
            Label(card, "Reveal heading", T("lab.password.hacked"), 58, 29, 742, 71, 47, ColorFrom(0xFFACC1), true);
            cutscenePhrase = Label(card, "Cutscene revealed password", "", 58, 105, 744, 181, 67, Color.white, true);
            cutscenePhrase.enableAutoSizing = true;
            cutscenePhrase.fontSizeMin = 24;
            cutscenePhrase.fontSizeMax = 67;
        }

        private void UpdatePasswordCutscene()
        {
            if (passwordCutscene == null) return;
            ResizeCutsceneControls();
            if (cutscenePaused != MenuOpen)
            {
                cutscenePaused = MenuOpen;
                passwordCutscene.PauseRendering(cutscenePaused);
                if (cutscenePaused) cutsceneAudio.Pause();
                else cutsceneAudio.UnPause();
            }
            if (cutscenePaused) return;

            cutsceneAudio.mute = !soundEnabled;
            cutsceneTime += Time.unscaledDeltaTime;
            if (cutsceneTime >= PasswordCutscene.Duration) EndPasswordCutscene();
            else PaintCutscene(cutsceneTime);
        }

        private void ResizeCutsceneControls()
        {
            float scale = Mathf.Clamp(cutsceneVideo.rect.width / 1330f, .62f, 1.2f);
            cutsceneControls.localScale = Vector3.one * scale;
        }

        private void PaintCutscene(float time)
        {
            passwordCutscene.PaintFrame(time, ReducedMotion);
            bool revealed = time >= PasswordCutscene.RevealAt;
            cutsceneLog.gameObject.SetActive(!revealed);
            int typed = PasswordCutscene.TypedCharacters(time, TerminalAnimation.Length);
            if (cutsceneLog.text.Length != typed) cutsceneLog.text = TerminalAnimation.Substring(0, typed);
            cutsceneReveal.alpha = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(PasswordCutscene.RevealAt, PasswordCutscene.RevealAt + .26f, time));
            if (revealed && cutscenePhrase.text.Length == 0) cutscenePhrase.text = passwordChallenge.DemoPassword;
        }

        private void EndPasswordCutscene()
        {
            if (passwordCutscene == null) return;
            if (cutscenePhrase != null) cutscenePhrase.text = "";
            if (cutsceneAudio != null) cutsceneAudio.Stop();
            if (cutsceneRoot != null)
            {
                cutsceneRoot.gameObject.SetActive(false);
                Destroy(cutsceneRoot.gameObject);
            }
            passwordCutscene.Dispose();
            passwordCutscene = null;
            cutsceneRoot = null;
            cutsceneVideo = cutsceneControls = null;
            cutsceneLog = cutscenePhrase = null;
            cutsceneAudio = null;
            cutsceneReveal = null;
            if (!MenuOpen && cutscenePriorSelection != null && cutscenePriorSelection.activeInHierarchy)
                EventSystem.current?.SetSelectedGameObject(cutscenePriorSelection);
            cutscenePriorSelection = null;
        }

        private static AudioClip MakeCutsceneSound()
        {
            const int rate = 22050;
            var samples = new float[Mathf.CeilToInt(PasswordCutscene.Duration * rate)];
            var random = new System.Random(3467);
            float rain = 0;
            float rumble = 0;
            for (int i = 0; i < samples.Length; i++)
            {
                float seconds = i / (float)rate;
                float noise = (float)random.NextDouble() * 2 - 1;
                rain = Mathf.Lerp(rain, noise, .20f);
                rumble = Mathf.Lerp(rumble, noise, .015f);
                float thunder = seconds - 1.54f;
                float envelope = thunder > 0 ? Mathf.Clamp01(thunder * 4) * Mathf.Exp(-thunder * 1.26f) : 0;
                float fade = Mathf.Min(Mathf.Clamp01(seconds * 4), Mathf.Clamp01((PasswordCutscene.Duration - seconds) * 3));
                samples[i] = (rain * .095f + rumble * envelope * .69f) * fade;
            }
            PasswordCutscene.AddTypingSound(samples, rate, random);
            var clip = AudioClip.Create("Rain and typing", samples.Length, 1, rate, false);
            clip.SetData(samples, 0);
            return clip;
        }
    }
}
