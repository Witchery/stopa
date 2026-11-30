using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Stopa
{
    public sealed partial class StopaPhone
    {
        private enum MenuPage { Closed, Title, Pause, Settings }

        private StopaRoom room;
        private CanvasGroup gameInput;
        private RectTransform menuRoot;
        private RectTransform menuLayout;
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
            bool titleScreen = page == MenuPage.Title || (page == MenuPage.Settings && menuReturn == MenuPage.Title);
            menuRoot = Child(safeRoot, "Game menu");
            Stretch(menuRoot);
            var backdrop = Image(menuRoot, titleScreen ? ScreenInk : new Color(0.045f, 0.035f, 0.075f, 0.88f));
            backdrop.raycastTarget = true;
            if (titleScreen) CoverArt(menuRoot, 0.94f);

            menuLayout = Box(menuRoot, "Menu layout", 0, 0, 760, 780);
            menuLayout.anchorMin = menuLayout.anchorMax = new Vector2(0, 0.5f);
            menuLayout.pivot = new Vector2(0, 0.5f);
            Panel(menuLayout, "Menu surface", 0, 0, 760, 780, new Color(0.065f, 0.055f, 0.105f, 0.94f));
            Panel(menuLayout, "Accent rule", 50, 53, 71, 6, ColorFrom(0xF65884));
            var priorFirstButton = firstButton;
            firstButton = null;
            if (page == MenuPage.Settings)
                BuildMenuSettings();
            else
                BuildMenuActions(titleScreen);
            if (EventSystem.current != null && firstButton != null)
                EventSystem.current.SetSelectedGameObject(firstButton.gameObject);
            firstButton = priorFirstButton;
            ResizeMenu();
        }

        private void BuildMenuActions(bool titleScreen)
        {
            string heading = titleScreen ? "STOPA" : T("menu.pause");
            Label(menuLayout, "Title", heading, 47, 89, 666, 131, titleScreen ? 119 : 78, Color.white, true);
            if (titleScreen)
                Label(menuLayout, "Subtitle", T("menu.subtitle"), 56, 226, 648, 116, 38, ColorFrom(0xDFD4EA));

            MenuAction(started || pin.Unlocked ? "ui.resume" : "menu.play", 54, 346, 652, BeginOrResume, true);
            MenuAction("ui.settings", 54, 446, 652, () =>
            {
                menuReturn = menuPage;
                ShowMenu(MenuPage.Settings);
            });
            bool offerNewGame = started || pin.Unlocked || trainingCompleted != 0;
            if (offerNewGame)
                MenuAction("menu.new_game", 54, 546, 652, StartNewGame);
            int quitY = offerNewGame ? 646 : 546;
#if UNITY_WEBGL && !UNITY_EDITOR
            if (!titleScreen)
                MenuAction("menu.title", 54, quitY, 652, () => ShowMenu(MenuPage.Title));
#else
            MenuAction("ui.quit", 54, quitY, 652, QuitGame);
#endif
        }

        private void BuildMenuSettings()
        {
            Label(menuLayout, "Title", T("ui.settings"), 54, 94, 652, 97, 69, Color.white, true);
            Label(menuLayout, "Language", T("ui.language"), 54, 211, 652, 55, 32, ColorFrom(0xDFD4EA));
            MenuAction("Slovenčina", 54, 273, 312, () => SelectMenuLanguage(false), !inEnglish, true);
            MenuAction("English", 394, 273, 312, () => SelectMenuLanguage(true), inEnglish, true);
            MenuAction(soundEnabled ? "menu.sound.on" : "menu.sound.off", 54, 390, 652, () =>
            {
                SaveSound();
                ShowMenu(MenuPage.Settings);
            });
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
            MenuAction("room.menu", 54, 499, 652, StopaRoom.ToggleFullScreen);
#endif
            MenuAction("ui.back", 54, 608, 652, () => ShowMenu(menuReturn));
        }

        private void MenuAction(string key, int x, int y, int width, Action action, bool primary = false, bool literal = false)
        {
            var background = Panel(menuLayout, key, x, y, width, 88, Color.white);
            if (primary) AddButton(background, action, true);
            else DarkButton(background, action);
            Label(background.rectTransform, "Caption", literal ? key : T(key), 28, 0, width - 56, 88, 36, Color.white, true);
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
            started = true;
            CloseMenu();
        }

        private void StartNewGame()
        {
            ResetPasswordChallenge();
            PlayerPrefs.DeleteKey(PinSaveKey);
            PlayerPrefs.DeleteKey(TrainingSaveKey);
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
        }

        private void ResizeMenu()
        {
            if (menuLayout == null) return;
            Vector2 bounds = safeRoot.rect.size;
            float scale = Mathf.Min(bounds.x / 900f, bounds.y / 910f);
            if (scale <= 0) return;
            menuLayout.anchoredPosition = new Vector2(bounds.x * 0.075f, 0);
            menuLayout.localScale = Vector3.one * scale;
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
