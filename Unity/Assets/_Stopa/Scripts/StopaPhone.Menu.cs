using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Stopa
{
    public sealed partial class StopaPhone
    {
        private enum MenuPage { Closed, Title, Pause, Settings, Intro }

        private StopaRoom room;
        private CanvasGroup gameInput;
        private RectTransform menuRoot;
        private RectTransform menuLayout;
        private RectTransform menuBackdropArt;
        private CanvasGroup menuAppearance;
        private float menuOpenedAt;
        private MenuPage menuPage;
        private MenuPage menuReturn;
        private GameObject selectedBeforeMenu;
        private bool started;
        private bool languageChanged;

        internal bool MenuOpen => menuPage != MenuPage.Closed;

        internal void ToggleMenu()
        {
            switch (menuPage)
            {
                case MenuPage.Closed: ShowMenu(MenuPage.Pause); break;
                case MenuPage.Pause: CloseMenu(); break;
                case MenuPage.Settings: ShowMenu(menuReturn); break;
                case MenuPage.Intro: ShowMenu(MenuPage.Title); break;
            }
        }

        private void ShowMenu(MenuPage page)
        {
            if (!MenuOpen)
            {
                selectedBeforeMenu = EventSystem.current?.currentSelectedGameObject;
                selectedBeforeMenu?.GetComponent<TMP_InputField>()?.DeactivateInputField();
                gameInput.blocksRaycasts = false;
                gameInput.interactable = false;
            }
            DestroyMenu();
            menuPage = page;
            bool titleScreen = page is MenuPage.Title or MenuPage.Intro || (page == MenuPage.Settings && menuReturn == MenuPage.Title);
            menuRoot = Child(safeRoot, "Game menu");
            Stretch(menuRoot);
            var backdrop = Image(menuRoot, titleScreen ? Night : new Color(.022f, .046f, .062f, .89f));
            backdrop.raycastTarget = true;
            if (titleScreen)
            {
                if (keyArt == null) keyArt = Resources.Load<Texture2D>("StopaUI/stopa-title-art");
                menuBackdropArt = CoverArt(menuRoot, 1, keyArt);
                if (menuBackdropArt != null && !ReducedMotion)
                {
                    var rain = Child(menuRoot, "Rain on the window");
                    rain.anchorMin = new Vector2(.51f, .28f);
                    rain.anchorMax = Vector2.one;
                    rain.offsetMin = rain.offsetMax = Vector2.zero;
                    rain.gameObject.AddComponent<StopaTitleRain>().raycastTarget = false;
                }
                Wash(menuRoot, "Title exposure", new Color(.016f, .04f, .06f, .91f), new Color(.016f, .04f, .06f, .13f), true);
                Wash(menuRoot, "Lower shadow", Color.clear, new Color(.017f, .034f, .049f, .68f));
            }

            menuLayout = Box(menuRoot, "Menu layout", 0, 0, 700, 802);
            menuLayout.anchorMin = menuLayout.anchorMax = new Vector2(0, 0.5f);
            menuLayout.pivot = new Vector2(0, 0.5f);
            menuAppearance = menuLayout.gameObject.AddComponent<CanvasGroup>();
            menuOpenedAt = Time.unscaledTime;
            if (!titleScreen)
                FramedSurface(menuLayout, "Menu surface", 0, 0, 700, 802, Night, Seam);
            var priorFirstButton = firstButton;
            firstButton = null;
            if (page == MenuPage.Settings)
                BuildMenuSettings();
            else if (page == MenuPage.Intro)
                BuildMenuIntro();
            else
                BuildMenuActions(titleScreen);
            if (EventSystem.current != null && firstButton != null)
                EventSystem.current.SetSelectedGameObject(firstButton.gameObject);
            firstButton = priorFirstButton;
            ResizeMenu();
        }

        private void BuildMenuActions(bool titleScreen)
        {
            if (titleScreen)
            {
                TitleMark(13, 69, 73);
                var name = Label(menuLayout, "Title", "STOPA", 0, 137, 696, 189, 154, Cream, true);
                name.characterSpacing = 11;
                Label(menuLayout, "Subtitle", T("menu.subtitle"), 13, 319, 603, 68, 42, Mist);
            }
            else
            {
                TitleMark(52, 65, 57);
                Label(menuLayout, "Title", T("menu.pause"), 52, 135, 596, 126, 91, Cream, true);
                Rule(menuLayout, "Pause divider", 52, 280, 596, 2, Seam);
            }

            int x = titleScreen ? 12 : 52;
            int y = titleScreen ? 423 : 326;
            int width = titleScreen ? 555 : 596;
            MenuAction(started || pin.Unlocked ? "ui.resume" : "menu.play", x, y, width, Mark.Play, BeginOrResume, true);
            MenuAction("ui.settings", x, y + 100, width, Mark.Tune, () =>
            {
                menuReturn = menuPage;
                ShowMenu(MenuPage.Settings);
            });
            bool offerNewGame = started || pin.Unlocked || trainingCompleted != 0;
            if (offerNewGame)
                MenuAction("menu.new_game", x, y + 195, width, Mark.Replay, StartNewGame);
            int quitY = y + (offerNewGame ? 290 : 195);
#if UNITY_WEBGL && !UNITY_EDITOR
            if (!titleScreen)
                MenuAction("menu.title", x, quitY, width, Mark.Back, () => ShowMenu(MenuPage.Title));
#else
            MenuAction("ui.quit", x, quitY, width, Mark.Power, QuitGame);
#endif
        }

        // „Skôr ako začneš“ (M04, README notebooku): pred prvým spustením hry, bez ďalších rád.
        private void BuildMenuIntro()
        {
            TitleMark(13, 69, 73);
            Label(menuLayout, "Title", T("menu.intro.title"), 0, 150, 696, 110, 72, Cream, true);
            Label(menuLayout, "Body", T("menu.intro.body"), 13, 278, 640, 170, 36, Cream,
                alignment: TextAlignmentOptions.TopLeft);
            Glyph(menuLayout, Mark.Shield, 13, 470, 40, Mint);
            Label(menuLayout, "Local only", T("menu.intro.local"), 70, 462, 600, 56, 34, Mist, true);
            MenuAction("menu.intro.start", 12, 572, 555, Mark.Play, BeginOrResume, true);
        }

        private void BuildMenuSettings()
        {
            TitleMark(52, 30, 48);
            Label(menuLayout, "Title", T("ui.settings"), 52, 82, 596, 100, 74, Cream, true);
            Rule(menuLayout, "Settings divider", 52, 195, 596, 2, Seam);
            Label(menuLayout, "Language", T("ui.language"), 52, 203, 596, 43, 30, Mist);
            MenuAction("Slovenčina", 52, 254, 290, null, () => SelectMenuLanguage(false), !inEnglish, true);
            MenuAction("English", 359, 254, 289, null, () => SelectMenuLanguage(true), inEnglish, true);
            MenuAction(PreferenceLabel(Preference.Music), 52, 351, 596,
                musicEnabled ? Mark.Sound : Mark.Mute, () => ChangePreference(Preference.Music));
            MenuAction(PreferenceLabel(Preference.Effects), 52, 439, 596,
                soundEnabled ? Mark.Sound : Mark.Mute, () => ChangePreference(Preference.Effects));
            MenuAction(PreferenceLabel(Preference.Motion), 52, 527, 596, Mark.Rotate,
                () => ChangePreference(Preference.Motion));
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
            MenuAction("room.menu", 52, 615, 596, Mark.Window, StopaRoom.ToggleFullScreen);
            MenuAction("ui.back", 52, 703, 596, Mark.Back, () => ShowMenu(menuReturn));
#else
            MenuAction("ui.back", 52, 615, 596, Mark.Back, () => ShowMenu(menuReturn));
#endif
        }

        private void TitleMark(int x, int y, int size)
        {
            Glyph(menuLayout, Mark.Search, x, y, size, Amber);
            Rule(menuLayout, "Brand rule", x + size + 22, y + size / 2f, 132, 2, new Color(Mint.r, Mint.g, Mint.b, .58f));
        }

        private void MenuAction(string key, int x, int y, int width, Mark? symbol, Action action, bool primary = false, bool literal = false)
        {
            var background = Panel(menuLayout, key, x, y, width, 80, Color.white);
            AddButton(background, action, false);
            ChromeButton(background.GetComponent<Button>(), primary);
            Color text = primary ? Night : Cream;
            if (symbol.HasValue) Glyph(background.rectTransform, symbol.Value, 24, 21, 38, primary ? Night : Mint);
            int left = symbol.HasValue ? 84 : 30;
            Label(background.rectTransform, "Caption", literal ? key : T(key), left, 1, width - left - 62, 78, 35, text, true);
            if (symbol.HasValue && symbol.Value != Mark.Back)
                Glyph(background.rectTransform, Mark.Arrow, width - 65, 25, 30, primary ? Night : Mist);
        }

        private void SelectMenuLanguage(bool englishSelected)
        {
            languageChanged |= inEnglish != englishSelected;
            SaveLanguage(englishSelected);
            room.RefreshLabels();
            ShowMenu(MenuPage.Settings);
        }

        private void BeginOrResume()
        {
            if (!started && menuPage != MenuPage.Intro)
            {
                ShowMenu(MenuPage.Intro);
                return;
            }
            started = true;
            SaveProgress();
            CloseMenu();
        }

        private void StartNewGame()
        {
            ResetPasswordChallenge();
            PlayerPrefs.DeleteKey(PinSaveKey);
            PlayerPrefs.DeleteKey(TrainingSaveKey);
            PlayerPrefs.DeleteKey(ProgressSaveKey);
            PlayerPrefs.Save();
            SceneManager.LoadScene(gameObject.scene.buildIndex);
        }

        private void CloseMenu()
        {
            DestroyMenu();
            menuPage = MenuPage.Closed;
            gameInput.interactable = true;
            gameInput.blocksRaycasts = true;
            if (languageChanged && deviceMargin.gameObject.activeSelf)
            {
                float scrollPosition = activeScroll != null ? activeScroll.verticalNormalizedPosition : 1f;
                bool minimized = laptopMode && laptopWindow != null && !laptopWindow.gameObject.activeSelf;
                Show(currentPage);
                if (activeScroll != null) activeScroll.verticalNormalizedPosition = scrollPosition;
                if (minimized) MinimizeLaptopWindow();
            }
            else if (EventSystem.current != null)
            {
                EventSystem.current.SetSelectedGameObject(
                    selectedBeforeMenu != null && selectedBeforeMenu.activeInHierarchy ? selectedBeforeMenu : null);
            }
            selectedBeforeMenu = null;
            languageChanged = false;
        }

        private void DestroyMenu()
        {
            if (menuRoot == null) return;
            menuRoot.gameObject.SetActive(false);
            Destroy(menuRoot.gameObject);
            menuRoot = null;
            menuLayout = null;
            menuBackdropArt = null;
            menuAppearance = null;
        }

        private void ResizeMenu()
        {
            if (menuLayout == null) return;
            Vector2 bounds = safeRoot.rect.size;
            float scale = Mathf.Min(bounds.x / 780f, bounds.y / 925f);
            if (scale <= 0) return;
            bool title = menuPage is MenuPage.Title or MenuPage.Intro || (menuPage == MenuPage.Settings && menuReturn == MenuPage.Title);
            float entry = ReducedMotion ? 1 : Mathf.SmoothStep(0, 1, Mathf.Clamp01((Time.unscaledTime - menuOpenedAt) / .42f));
            menuAppearance.alpha = Mathf.Lerp(.28f, 1, entry);
            float offset = title && bounds.x > bounds.y ? bounds.x * .09f : (bounds.x - 700 * scale) * .5f;
            menuLayout.anchoredPosition = new Vector2(offset, (entry - 1) * 22 * scale);
            menuLayout.localScale = Vector3.one * scale;
            if (menuBackdropArt != null && !ReducedMotion)
            {
                var mouse = Mouse.current;
                Vector2 target = mouse != null && Application.isFocused
                    ? (mouse.position.ReadValue() - new Vector2(Screen.width * .5f, Screen.height * .5f)) * -.013f
                    : Vector2.zero;
                menuBackdropArt.localScale = Vector3.one * 1.035f;
                menuBackdropArt.anchoredPosition = Vector2.Lerp(menuBackdropArt.anchoredPosition, target,
                    1 - Mathf.Exp(-4 * Time.unscaledDeltaTime));
            }
        }

        private static void QuitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
