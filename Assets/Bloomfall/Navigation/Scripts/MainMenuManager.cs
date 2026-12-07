using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Bloomfall.Navigation
{
    internal static class MainMenuManager
    {
        internal static Text BuildOpening(RectTransform root, bool title, UnityAction enterMenu,
            UnityAction start, UnityAction chapters, UnityAction options, UnityAction controls, UnityAction quit)
        {
            MenuUI.Surface(root, MenuUI.Ink, true);
            MenuUI.Artwork(MenuUI.Rect(root, "Bloomfall cover", .04f, .04f, .39f, .92f),
                Resources.Load<Texture2D>("BloomfallNavigation/Title-Restored"), .75f);
            MenuUI.Label(MenuUI.Rect(root, "Heading", .51f, .72f, .4f, .13f), "Bloomfall", 64).color = MenuUI.Gold;
            if (title)
            {
                MenuUI.Button(MenuUI.Rect(root, "Start", .52f, .43f, .29f, .085f), "Start", enterMenu);
            }
            else
            {
                string[] labels = { "Start Game", "Chapters", "Options", "Controls", "Quit Game" };
                UnityAction[] actions = { start, chapters, options, controls, quit };
                for (int i = 0; i < labels.Length; i++)
                {
                    var button = MenuUI.Rect(root, labels[i], .52f, .60f - i * .105f, .29f, .08f);
                    MenuUI.Button(button, labels[i], actions[i]);
                }
            }
            return MenuUI.Label(MenuUI.Rect(root, "Status", .52f, .05f, .4f, .085f), "", 18);
        }

        internal static void BuildControls(RectTransform root, UnityAction back)
        {
            string[] keys = { "A / D  or  ← / →", "SPACE", "J", "K", "E", "ESC", "ENTER" };
            string[] actions =
            {
                "Move Aren",
                "Jump",
                "Attack",
                "Shoot",
                "Interact or collect when prompted",
                "Pause or go back",
                "Confirm or continue"
            };
            for (int i = 0; i < keys.Length; i++)
            {
                float y = .69f - i * .084f;
                var key = MenuUI.Rect(root, "Input " + i, .14f, y, .29f, .072f);
                MenuUI.Surface(key, MenuUI.Panel);
                MenuUI.Label(MenuUI.Rect(key, "Key Label", 0, 0, 1, 1), keys[i], 21,
                    TextAnchor.MiddleCenter).color = MenuUI.Accent;
                MenuUI.Label(MenuUI.Rect(root, "Action " + i, .49f, y, .39f, .072f),
                    actions[i], 23);
            }
            MenuUI.Button(MenuUI.Rect(root, "Back", .14f, .055f, .18f, .07f), "Back", back);
        }
    }
}
