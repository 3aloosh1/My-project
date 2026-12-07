using System;
using UnityEngine;

namespace Bloomfall.Navigation
{
    internal static class ChapterSelectionManager
    {
        internal static void Build(RectTransform root, string[] paths, Texture2D frozenPreview, Action<int> open)
        {
            for (int index = 0; index < GameProgressManager.Count; index++)
            {
                int chapter = index;
                float x = .055f + index % 3 * .30f;
                float y = .49f - index / 3 * .34f;
                var card = MenuUI.Rect(root, GameProgressManager.Titles[index], x, y, .285f, .30f);
                var button = MenuUI.Button(card, "", () => open(chapter));
                bool available = GameProgressManager.BuildIndex(paths[index]) >= 0;
                bool unlocked = GameProgressManager.Unlocked(index);
                button.interactable = unlocked && available;
                var preview = MenuUI.Rect(card, "Preview", .025f, .30f, .95f, .66f);
                var texture = index == 2 ? frozenPreview : Resources.Load<Texture2D>("BloomfallNavigation/Chapter" + index);
                MenuUI.Artwork(preview, texture, 2.4f);
                MenuUI.Label(MenuUI.Rect(card, "Name", .055f, .135f, .89f, .145f),
                    GameProgressManager.Titles[index], 24);
                string status = GameProgressManager.Completed(index) ? "Completed" : unlocked ? "Unlocked" : "Locked";
                if (!available) status += "  ·  Scene unavailable";
                MenuUI.Label(MenuUI.Rect(card, "Status", .055f, .015f, .89f, .12f), status, 16).color = MenuUI.Gold;
            }
        }
    }
}
