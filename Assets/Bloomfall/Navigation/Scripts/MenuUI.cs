using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Bloomfall.Navigation
{
    internal static class MenuUI
    {
        internal static readonly Color Ink = new Color32(17, 22, 39, 255);
        internal static readonly Color Panel = new Color32(37, 45, 68, 255);
        internal static readonly Color Gold = new Color32(255, 208, 130, 255);
        internal static readonly Color Ivory = new Color32(247, 244, 240, 255);
        internal static readonly Color Accent = new Color32(143, 218, 219, 255);

        internal static RectTransform Rect(Transform parent, string name, float x, float y, float width, float height)
        {
            var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = new Vector2(x, y);
            rect.anchorMax = new Vector2(x + width, y + height);
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            return rect;
        }

        internal static Image Surface(RectTransform rect, Color color, bool raycast = false)
        {
            var image = rect.gameObject.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = raycast;
            return image;
        }

        internal static Text Label(RectTransform rect, string value, int size, TextAnchor anchor = TextAnchor.MiddleLeft)
        {
            var text = rect.gameObject.AddComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.text = value;
            text.alignment = anchor;
            text.fontStyle = FontStyle.Bold;
            text.fontSize = size;
            text.color = Ivory;
            text.raycastTarget = false;
            text.resizeTextForBestFit = true;
            text.resizeTextMinSize = 10;
            text.resizeTextMaxSize = size;
            return text;
        }

        internal static Button Button(RectTransform rect, string label, UnityAction action)
        {
            var target = Surface(rect, Color.white, true);
            var button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = target;
            button.colors = new ColorBlock
            {
                normalColor = new Color32(47, 60, 88, 255),
                highlightedColor = new Color32(68, 86, 119, 255),
                pressedColor = new Color32(214, 132, 111, 255),
                selectedColor = new Color32(74, 103, 137, 255),
                disabledColor = new Color32(56, 60, 74, 255),
                colorMultiplier = 1,
                fadeDuration = .12f
            };
            Label(Rect(rect, "Label", .07f, 0, .86f, 1), label, 24, TextAnchor.MiddleCenter);
            button.onClick.AddListener(action);
            return button;
        }

        internal static void Artwork(RectTransform rect, Texture2D texture, float boxAspect)
        {
            if (!texture) return;
            var art = rect.gameObject.AddComponent<RawImage>();
            art.texture = texture;
            art.raycastTarget = false;
            float imageAspect = (float)texture.width / texture.height;
            float width = Mathf.Min(1, boxAspect / imageAspect);
            float height = Mathf.Min(1, imageAspect / boxAspect);
            art.uvRect = new Rect((1 - width) / 2, (1 - height) / 2, width, height);
        }
    }
}
