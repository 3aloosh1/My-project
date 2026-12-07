using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Bloomfall.Navigation
{
    internal static class SettingsManager
    {
        private const string DisplayKey = "Bloomfall.Display.";

        internal static void ApplySavedDisplay()
        {
            if (!PlayerPrefs.HasKey(DisplayKey + "Width")) return;
            FullScreenMode mode = PlayerPrefs.GetInt(DisplayKey + "Fullscreen") == 1
                ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed;
            Screen.SetResolution(PlayerPrefs.GetInt(DisplayKey + "Width"),
                PlayerPrefs.GetInt(DisplayKey + "Height"), mode);
        }

        internal static void Build(RectTransform root, UnityAction back)
        {
            MenuUI.Label(MenuUI.Rect(root, "Music Label", .13f, .66f, .3f, .075f), "Music Volume", 27);
            var music = MakeSlider(root, "Music Volume", .66f, AudioSettingsManager.Music);
            MenuUI.Label(MenuUI.Rect(root, "Effects Label", .13f, .54f, .3f, .075f), "Sound Effects Volume", 27);
            var effects = MakeSlider(root, "Sound Effects Volume", .54f, AudioSettingsManager.Effects);
            music.onValueChanged.AddListener(_ => AudioSettingsManager.Save(music.value, effects.value));
            effects.onValueChanged.AddListener(_ => AudioSettingsManager.Save(music.value, effects.value));

            bool fullscreen = Screen.fullScreen;
            var modeButton = MenuUI.Rect(root, "Display Mode", .47f, .41f, .37f, .075f);
            MenuUI.Label(MenuUI.Rect(root, "Display Label", .13f, .41f, .30f, .075f), "Display Mode", 27);
            MenuUI.Button(modeButton, fullscreen ? "Borderless Fullscreen" : "Windowed", () =>
            {
                fullscreen = !fullscreen;
                modeButton.Find("Label").GetComponent<Text>().text = fullscreen ? "Borderless Fullscreen" : "Windowed";
            });

            var resolutions = new List<Vector2Int>();
            AddResolution(resolutions, new Vector2Int(Screen.width, Screen.height));
            foreach (var resolution in Screen.resolutions)
                if (resolution.width >= 1280 && resolution.height >= 720)
                    AddResolution(resolutions, new Vector2Int(resolution.width, resolution.height));
            resolutions.Sort((a, b) => a.x == b.x ? a.y.CompareTo(b.y) : a.x.CompareTo(b.x));
            int index = resolutions.IndexOf(new Vector2Int(Screen.width, Screen.height));
            MenuUI.Label(MenuUI.Rect(root, "Resolution Label", .13f, .30f, .30f, .075f), "Resolution", 27);
            var resolutionText = MenuUI.Label(MenuUI.Rect(root, "Resolution", .535f, .30f, .24f, .075f),
                Format(resolutions[index]), 23, TextAnchor.MiddleCenter);
            MenuUI.Button(MenuUI.Rect(root, "Previous Resolution", .47f, .30f, .065f, .075f), "‹", () =>
            {
                index = (index + resolutions.Count - 1) % resolutions.Count;
                resolutionText.text = Format(resolutions[index]);
            });
            MenuUI.Button(MenuUI.Rect(root, "Next Resolution", .775f, .30f, .065f, .075f), "›", () =>
            {
                index = (index + 1) % resolutions.Count;
                resolutionText.text = Format(resolutions[index]);
            });
            var status = MenuUI.Label(MenuUI.Rect(root, "Applied Status", .37f, .12f, .25f, .075f), "", 20,
                TextAnchor.MiddleCenter);
            MenuUI.Button(MenuUI.Rect(root, "Apply", .63f, .12f, .21f, .075f), "Apply", () =>
            {
                var size = resolutions[index];
                PlayerPrefs.SetInt(DisplayKey + "Width", size.x);
                PlayerPrefs.SetInt(DisplayKey + "Height", size.y);
                PlayerPrefs.SetInt(DisplayKey + "Fullscreen", fullscreen ? 1 : 0);
                AudioSettingsManager.Save(music.value, effects.value);
                PlayerPrefs.Save();
                ApplySavedDisplay();
                status.text = "Settings saved";
            });
            MenuUI.Button(MenuUI.Rect(root, "Back", .13f, .12f, .21f, .075f), "Back", back);
        }

        private static Slider MakeSlider(RectTransform root, string name, float y, float initial)
        {
            var rect = MenuUI.Rect(root, name, .47f, y, .31f, .075f);
            MenuUI.Surface(rect, Color.clear, true);
            var slider = rect.gameObject.AddComponent<Slider>();
            MenuUI.Surface(MenuUI.Rect(rect, "Track", 0, .40f, 1, .20f), new Color32(79, 94, 74, 255));
            var fillArea = MenuUI.Rect(rect, "Fill Area", .035f, .40f, .93f, .20f);
            var fill = MenuUI.Surface(MenuUI.Rect(fillArea, "Fill", 0, 0, 1, 1), MenuUI.Gold);
            var handleArea = MenuUI.Rect(rect, "Handle Slide Area", .035f, 0, .93f, 1);
            var handle = MenuUI.Surface(MenuUI.Rect(handleArea, "Handle", 0, .26f, 0, .48f), MenuUI.Ivory, true);
            var handleRect = handle.rectTransform;
            handleRect.sizeDelta = new Vector2(22, 0);
            slider.targetGraphic = handle;
            slider.fillRect = fill.rectTransform;
            slider.handleRect = handleRect;
            slider.minValue = 0;
            slider.maxValue = 1;
            slider.value = initial;
            var value = MenuUI.Label(MenuUI.Rect(root, name + " Value", .79f, y, .06f, .075f), Percent(initial), 19,
                TextAnchor.MiddleRight);
            slider.onValueChanged.AddListener(amount => value.text = Percent(amount));
            return slider;
        }

        private static string Percent(float value) => Mathf.RoundToInt(value * 100) + "%";
        private static string Format(Vector2Int size) => size.x + " × " + size.y;

        private static void AddResolution(List<Vector2Int> resolutions, Vector2Int size)
        {
            if (!resolutions.Contains(size)) resolutions.Add(size);
        }
    }
}
