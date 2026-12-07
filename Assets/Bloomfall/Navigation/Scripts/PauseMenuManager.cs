using System;
using UnityEngine;
using UnityEngine.Events;

namespace Bloomfall.Navigation
{
    internal sealed class PauseMenuManager
    {
        internal bool IsPaused { get; private set; }
        private float gameplayScale;

        internal void Pause()
        {
            if (IsPaused) return;
            gameplayScale = Time.timeScale;
            IsPaused = true;
            Time.timeScale = 0;
        }

        internal void Resume()
        {
            if (!IsPaused) return;
            IsPaused = false;
            Time.timeScale = gameplayScale;
        }

        internal void Reset()
        {
            IsPaused = false;
            Time.timeScale = 1;
        }

        internal void Build(RectTransform root, UnityAction resume, Action checkpoint, UnityAction options,
            UnityAction controls, UnityAction mainMenu)
        {
            string[] labels = { "Resume", "Restart Checkpoint", "Options", "Controls", "Return to Main Menu" };
            UnityAction[] actions = { resume, () => checkpoint?.Invoke(), options, controls, mainMenu };
            for (int i = 0; i < labels.Length; i++)
            {
                var button = MenuUI.Button(MenuUI.Rect(root, labels[i], .30f, .66f - i * .11f, .40f, .084f),
                    labels[i], actions[i]);
                if (i == 1) button.interactable = checkpoint != null;
            }
        }
    }
}
