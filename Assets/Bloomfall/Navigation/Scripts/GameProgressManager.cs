using UnityEngine;
using UnityEngine.SceneManagement;

namespace Bloomfall.Navigation
{
    internal static class GameProgressManager
    {
        private const string Prefix = "Bloomfall.Navigation.v1.";
        internal const int Count = 6;

        internal static readonly string[] Titles =
        {
            "Underground Roots", "Drowned Garden", "Frozen Sanctuary",
            "Forgotten Garden", "Forgotten City", "Sky Garden"
        };

        internal static bool OriginSeedCollected => PlayerPrefs.GetInt(Prefix + "OriginSeed") == 1;

        internal static void CompletePrologue()
        {
            PlayerPrefs.SetInt(Prefix + "OriginSeed", 1);
            PlayerPrefs.Save();
        }

        internal static bool Completed(int index) =>
            index >= 0 && index < Count && PlayerPrefs.GetInt(Prefix + "Chapter." + index) == 1;

        internal static bool Unlocked(int index) =>
            index >= 0 && index < Count && OriginSeedCollected && (index == 0 || Completed(index - 1));

        internal static void RecordCompletion(int index, bool seed, bool restored)
        {
            if (!Unlocked(index) || !seed || !restored) return;
            PlayerPrefs.SetInt(Prefix + "Chapter." + index, 1);
            PlayerPrefs.Save();
        }

        internal static int BuildIndex(string path) =>
            string.IsNullOrWhiteSpace(path) ? -1 : SceneUtility.GetBuildIndexByScenePath(path);
    }
}
