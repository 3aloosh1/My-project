using System.Collections.Generic;
using UnityEngine;

namespace Bloomfall.Navigation
{
    public static class AudioSettingsManager
    {
        private const string MusicKey = "Bloomfall.Audio.Music";
        private const string EffectsKey = "Bloomfall.Audio.Effects";
        private static readonly Dictionary<AudioSource, float> MusicSources = new Dictionary<AudioSource, float>();
        private static readonly Dictionary<AudioSource, float> EffectsSources = new Dictionary<AudioSource, float>();
        public static float Music => Mathf.Clamp01(PlayerPrefs.GetFloat(MusicKey, 1));
        public static float Effects => Mathf.Clamp01(PlayerPrefs.GetFloat(EffectsKey, 1));

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetBindings()
        {
            MusicSources.Clear();
            EffectsSources.Clear();
        }

        public static void Bind(AudioSource music, AudioSource effects)
        {
            BindSource(MusicSources, music, Music);
            BindSource(EffectsSources, effects, Effects);
        }

        private static void BindSource(Dictionary<AudioSource, float> sources, AudioSource source, float value)
        {
            if (!source) return;
            if (!sources.TryGetValue(source, out float baseVolume))
            {
                baseVolume = source.volume;
                sources.Add(source, baseVolume);
            }
            source.volume = baseVolume * value;
        }

        internal static void Save(float music, float effects)
        {
            PlayerPrefs.SetFloat(MusicKey, Mathf.Clamp01(music));
            PlayerPrefs.SetFloat(EffectsKey, Mathf.Clamp01(effects));
            PlayerPrefs.Save();
            Apply(MusicSources, Music);
            Apply(EffectsSources, Effects);
        }

        private static void Apply(Dictionary<AudioSource, float> sources, float value)
        {
            var removed = new List<AudioSource>();
            foreach (var pair in sources)
            {
                if (pair.Key) pair.Key.volume = pair.Value * value;
                else removed.Add(pair.Key);
            }
            foreach (var source in removed) sources.Remove(source);
        }
    }
}
