using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Stopa
{
    public sealed partial class StopaPhone
    {
        private const string MusicPrefKey = "Stopa.Music";
        private const string MotionPrefKey = "Stopa.ReducedMotion";
        private enum Preference { Effects, Music, Motion }
        private bool musicEnabled;
        private bool musicUnlocked;
        private AudioSource soundtrack;
        internal bool ReducedMotion { get; private set; }

        private void InitializeSoundtrack()
        {
            var channel = new GameObject("STOPA music");
            channel.transform.SetParent(transform, false);
            soundtrack = channel.AddComponent<AudioSource>();
            soundtrack.clip = Resources.Load<AudioClip>("StopaUI/stopa-night-loop");
            soundtrack.playOnAwake = false;
            soundtrack.loop = true;
            soundtrack.volume = .22f;
#if !UNITY_WEBGL || UNITY_EDITOR
            UnlockMusic();
#endif
        }

        private void UnlockMusic()
        {
            if (musicUnlocked) return;
            musicUnlocked = true;
            ApplyMusic();
        }

        private void ApplyMusic()
        {
            if (!musicUnlocked || soundtrack == null || soundtrack.clip == null) return;
            if (musicEnabled && !soundtrack.isPlaying) soundtrack.Play();
            else if (!musicEnabled) soundtrack.Stop();
        }

        private string PreferenceLabel(Preference preference)
        {
            return preference switch
            {
                Preference.Effects => soundEnabled ? "prefs.fx.on" : "prefs.fx.off",
                Preference.Music => musicEnabled ? "prefs.music.on" : "prefs.music.off",
                _ => ReducedMotion ? "prefs.motion.on" : "prefs.motion.off"
            };
        }

        private void ChangePreference(Preference preference)
        {
            switch (preference)
            {
                case Preference.Effects:
                    if (!PlayerPrefs.HasKey(MusicPrefKey)) PlayerPrefs.SetInt(MusicPrefKey, musicEnabled ? 1 : 0);
                    soundEnabled = !soundEnabled;
                    PlayerPrefs.SetInt("Stopa.Sound", soundEnabled ? 1 : 0);
                    if (!soundEnabled)
                    {
                        speaker.Stop();
                        ringer.Stop();
                    }
                    break;
                case Preference.Music:
                    musicEnabled = !musicEnabled;
                    PlayerPrefs.SetInt(MusicPrefKey, musicEnabled ? 1 : 0);
                    ApplyMusic();
                    break;
                case Preference.Motion:
                    ReducedMotion = !ReducedMotion;
                    PlayerPrefs.SetInt(MotionPrefKey, ReducedMotion ? 1 : 0);
                    if (ReducedMotion)
                    {
                        activityAnimation?.Invoke(activityDuration);
                        activityAnimation = null;
                    }
                    break;
            }
            PlayerPrefs.Save();
            if (MenuOpen) ShowMenu(MenuPage.Settings);
            else Show(Page.Settings);
        }

        private void DevicePreferences(int x, int y, int width, int height, int gap)
        {
            ButtonAt(pageRoot, PreferenceLabel(Preference.Music), x, y, width, height, () => ChangePreference(Preference.Music));
            ButtonAt(pageRoot, PreferenceLabel(Preference.Effects), x, y + gap, width, height, () => ChangePreference(Preference.Effects));
            ButtonAt(pageRoot, PreferenceLabel(Preference.Motion), x, y + 2 * gap, width, height, () => ChangePreference(Preference.Motion));
        }

        private void ReadTabNavigation()
        {
            var keyboard = Keyboard.current;
            var events = EventSystem.current;
            if (keyboard?.tabKey.wasPressedThisFrame != true || events == null) return;
            Transform root = menuRoot != null ? menuRoot : cutsceneRoot != null ? cutsceneRoot : gameInput.transform;
            var controls = new List<Selectable>();
            int current = -1;
            foreach (var control in root.GetComponentsInChildren<Selectable>())
            {
                if (!control.isActiveAndEnabled || !control.IsInteractable()) continue;
                if (control.navigation.mode == Navigation.Mode.None && root != cutsceneRoot) continue;
                if (control.gameObject == events.currentSelectedGameObject) current = controls.Count;
                controls.Add(control);
            }
            if (controls.Count == 0) return;
            bool backwards = keyboard.shiftKey.isPressed;
            int step = backwards ? -1 : 1;
            int next = current < 0 ? (backwards ? controls.Count - 1 : 0)
                : (current + step + controls.Count) % controls.Count;
            controls[next].Select();
        }
    }
}
