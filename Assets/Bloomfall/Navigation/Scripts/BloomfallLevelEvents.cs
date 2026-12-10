using UnityEngine;
using UnityEngine.Events;

namespace Bloomfall.Navigation
{
    [DisallowMultipleComponent]
    public sealed class BloomfallLevelEvents : MonoBehaviour
    {
        [SerializeField] private UnityEvent restartCheckpoint = new UnityEvent();
        private bool seedCollected;
        private bool regionRestored;

        private void Start()
        {
            if (restartCheckpoint.GetPersistentEventCount() > 0)
                MenuNavigation.RegisterCheckpoint(restartCheckpoint.Invoke);
        }

        public void RecordSeedCollected() => seedCollected = true;
        public void RecordRegionRestored() => regionRestored = true;

        // Connect this to the existing route after the Origin Seed pickup.
        public void EnterCaveAfterPrologue()
        {
            if (seedCollected) MenuNavigation.CompletePrologue();
        }

        // Connect this to the level's existing completion or exit event.
        public void FinishChapter() => MenuNavigation.CompleteChapter(seedCollected, regionRestored);
    }
}
