using UnityEngine;
using UnityEngine.Events;

namespace Bloomfall.Navigation
{
    internal static class ResultsManager
    {
        internal static void Build(RectTransform root, int index, bool seed, bool restored, bool nextReady,
            UnityAction next, UnityAction replay, UnityAction mainMenu)
        {
            MenuUI.Label(MenuUI.Rect(root, "Chapter", .13f, .65f, .74f, .10f),
                GameProgressManager.Titles[index], 38).color = MenuUI.Gold;
            string[] statuses =
            {
                "Level: " + (seed && restored ? "Completed" : "Incomplete"),
                "Seed: " + (seed ? "Collected" : "Not collected"),
                "Region: " + (restored ? "Restored" : "Not restored")
            };
            for (int i = 0; i < statuses.Length; i++)
                MenuUI.Label(MenuUI.Rect(root, "Result " + i, .13f, .55f - .09f * i, .74f, .075f),
                    statuses[i], 25);
            if (index < GameProgressManager.Count - 1)
            {
                var button = MenuUI.Button(MenuUI.Rect(root, "Continue", .13f, .22f, .34f, .08f),
                    "Continue to " + GameProgressManager.Titles[index + 1], next);
                button.interactable = nextReady;
            }
            MenuUI.Button(MenuUI.Rect(root, "Replay", .52f, .22f, .35f, .08f), "Replay Level", replay);
            MenuUI.Button(MenuUI.Rect(root, "Main Menu", .13f, .09f, .34f, .08f), "Main Menu", mainMenu);
        }
    }
}
