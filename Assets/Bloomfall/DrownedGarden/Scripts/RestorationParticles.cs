using UnityEngine;

namespace Bloomfall.DrownedGarden
{
    public sealed class RestorationParticles : MonoBehaviour
    {
        private const float Duration = 1.15f;
        private const float BurstInterval = .065f;
        private ParticleSystem bubbles;
        private Material bubbleMaterial;
        private Vector2 guardian, seed;
        private float elapsed, nextBurst;

        public static void Play(Transform parent, Vector2 guardian, Vector2 seed)
        {
            var texture = Resources.Load<Texture2D>("BloomfallDrownedEffects/RestorationBubbleFrames");
            Shader shader = Shader.Find("Sprites/Default");
            if (!texture || !shader) return;

            var root = new GameObject("Restoration bubble wave");
            root.transform.SetParent(parent, false);
            root.SetActive(false);
            var wave = root.AddComponent<RestorationParticles>();
            wave.guardian = guardian;
            wave.seed = seed;
            wave.Configure(texture, shader);
            root.SetActive(true);
            wave.bubbles.Play();
            Destroy(root, 3.4f);
        }

        private void Configure(Texture2D texture, Shader shader)
        {
            bubbles = gameObject.AddComponent<ParticleSystem>();
            var main = bubbles.main;
            main.playOnAwake = false;
            main.loop = false;
            main.duration = 3.4f;
            main.startLifetime = new ParticleSystem.MinMaxCurve(.85f, 1.8f);
            main.startSize = new ParticleSystem.MinMaxCurve(.17f, .59f);
            main.startSpeed = 0;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = 220;

            var shape = bubbles.shape;
            shape.enabled = false;
            var emission = bubbles.emission;
            emission.enabled = false;

            var frames = bubbles.textureSheetAnimation;
            frames.enabled = true;
            frames.numTilesX = 4;
            frames.numTilesY = 1;
            frames.animation = ParticleSystemAnimationType.WholeSheet;
            frames.frameOverTime = new ParticleSystem.MinMaxCurve(1, AnimationCurve.Linear(0, 0, 1, .99f));

            var fade = new Gradient();
            fade.SetKeys(
                new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) },
                new[] { new GradientAlphaKey(0, 0), new GradientAlphaKey(1, .13f), new GradientAlphaKey(0, 1) });
            var lifetimeColor = bubbles.colorOverLifetime;
            lifetimeColor.enabled = true;
            lifetimeColor.color = new ParticleSystem.MinMaxGradient(fade);

            bubbleMaterial = new Material(shader) { mainTexture = texture };
            var renderer = GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = bubbleMaterial;
            renderer.sortingOrder = 18;
        }

        private void Update()
        {
            elapsed += Time.deltaTime;
            while (nextBurst <= elapsed && nextBurst <= Duration)
            {
                float progress = nextBurst / Duration;
                Emit(Vector2.Lerp(guardian, seed + Vector2.right * 2, progress), 5, 1, false);
                Emit(guardian + Vector2.left * (progress * 10), 4, -1, false);
                nextBurst += BurstInterval;
            }
            if (elapsed <= Duration) return;
            Emit(seed, 18, 0, true);
            enabled = false;
        }

        private void Emit(Vector2 origin, int amount, int direction, bool aroundSeed)
        {
            for (int i = 0; i < amount; i++)
            {
                var puff = new ParticleSystem.EmitParams
                {
                    position = origin + new Vector2(Random.Range(-.5f, .5f), Random.Range(-.6f, .45f)),
                    velocity = new Vector2(Random.Range(-.65f, .65f) + direction * .58f, Random.Range(.65f, 2.6f)),
                    startColor = aroundSeed ? new Color(1f, .98f, .68f) : new Color(.60f, 1f, .97f)
                };
                bubbles.Emit(puff, 1);
            }
        }

        private void OnDestroy()
        {
            if (bubbleMaterial) Destroy(bubbleMaterial);
        }
    }
}
