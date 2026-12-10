using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Bloomfall.Navigation;

namespace Bloomfall.DrownedGarden
{
    [DefaultExecutionOrder(20)]
    public sealed class GardenLevel : MonoBehaviour
    {
        [System.Serializable]
        public sealed class Pickup
        {
            public SpriteRenderer art;
            public bool flower;
            [System.NonSerialized] public Vector3 origin, revealFrom;
            [System.NonSerialized] public float revealUntil;
        }

        private static readonly int AnimationState = Animator.StringToHash("State");
        private Animator kingAnimator;

        private const string SavePrefix = "Bloomfall.DrownedGarden.";
        public Aren aren;
        public PlayerStats playerStats;
        public Camera followCamera;
        public SpriteRenderer backdrop, king, valve, liftArt, exitArt, seed, mace;
        public SpriteRenderer arenaValve;
        public ArenaTideLift arenaLift;
        public FragileTrapdoor trapdoor;
        public SpriteRenderer[] waters, corruption, rebloom;
        public Sprite[] pearlFrames;
        public GardenProjectile projectilePrefab;
        public GardenProjectile waterBallPrefab;
        public Transform lift, maceArm, start, midway, arenaCheckpoint;
        public Transform[] checkpoints;
        public SpriteRenderer[] checkpointLamps;
        public GameObject entranceGate, arenaGate, exitGate;
        public Collider2D[] hazards;
        public ReefCrab[] crabs;
        public GuardianSpawner guardianSpawner;

        private SeaWitch Witch => guardianSpawner.Instance;
        public Pickup[] pickups;
        public AudioSource effects, ambience;
        public string nextScene = "FrozenSanctuary";
        public string journeyScene = "JourneyToFrozenSanctuary";
        public GardenCanvas canvas;

        private static readonly string[] SeaKingLines =
        {
            "Aren, the corruption has turned our guardian against the garden. The eastern passage is sealed beneath the dark water.",
            "Take my Water Trident. Use it at the marked valve to raise the tide lift. The reef crabs lower their claws after a lunge.",
            "The Sea Witch sweeps with her tentacles and sends blasts across the floor. Jump the blasts and strike while she recovers. Then bring her back to us."
        };

        private readonly List<GardenProjectile> shots = new List<GardenProjectile>();
        private const string AudioFolder = "BloomfallDrownedAudio/";
        private readonly Dictionary<string, AudioClip> audioClips = new Dictionary<string, AudioClip>();
        private readonly Color turquoise = new Color(.49f, .94f, .96f);
        private float cooldown, messageUntil, healProgress;
        private float regionalMusicUntil, restorationMusicUntil;
        private int pearls, flowers, checkpoint, dialogue;
        private bool trident, switchedValve, restored, seedTaken, paused, finished;
        private string message;
        private Vector3 seedOrigin, seedScale;

        public bool IsRestored => restored;
        public Vector2 PlayerPosition => aren.Position;
        public float PlayerFeet => aren.Position.y - .66f;

        private void Start()
        {
            kingAnimator = king.GetComponent<Animator>();
            canvas.Bind(this);
            canvas.HideDialogue();
            foreach (Pickup pickup in pickups) pickup.origin = pickup.art.transform.position;
            seedOrigin = seed.transform.position;
            seedScale = seed.transform.localScale;
            restored = PlayerPrefs.GetInt(SavePrefix + "Restored") != 0;
            seedTaken = PlayerPrefs.GetInt(SavePrefix + "UnderwaterSeed") != 0;
            checkpoint = Mathf.Clamp(PlayerPrefs.GetInt(SavePrefix + "Checkpoint"), 0, checkpoints.Length - 1);
            trident = checkpoint > 0 || restored || PlayerPrefs.GetInt(SavePrefix + "Trident") != 0;
            switchedValve = checkpoint == 2 || restored || PlayerPrefs.GetInt(SavePrefix + "Valve") != 0;
            entranceGate.SetActive(!trident);
            if (restored) FinishRestoration();
            seed.enabled = restored && !seedTaken;
            exitGate.SetActive(!seedTaken);
            ambience.spatialBlend = effects.spatialBlend = 0;
            ambience.mute = effects.mute = false;
            ambience.loop = true;
            ambience.volume = .82f;
            effects.volume = .9f;
            aren.MotionSound += PlayMotionSound;
            UpdateMusic();
            JumpToCheckpoint();
            followCamera.GetComponent<CameraFollow>().Snap(aren.Position);
        }

        private void OnDestroy()
        {
            Time.timeScale = 1;
            if (aren) aren.MotionSound -= PlayMotionSound;
        }

        private void Update()
        {
            if (finished)
            {
                if (Input.GetKeyDown(KeyCode.Return)) Continue();
                return;
            }
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                paused = !paused;
                dialogue = 0;
                canvas.HideDialogue();
                Time.timeScale = paused ? 0 : 1;
                aren.ControlsEnabled = !paused;
            }
            if (paused) return;
            AnimateWorld();
            if (dialogue > 0)
            {
                if (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Return)) canvas.NextSentence();
                return;
            }
            if (Input.GetKeyDown(KeyCode.E)) Interact();
            if (dialogue > 0 || finished) return;
            if (Time.time >= cooldown)
            {
                if (Input.GetKeyDown(KeyCode.K))
                {
                    cooldown = Time.time + .43f;
                    ShootWater();
                }
                else if (Input.GetKeyDown(KeyCode.J)) Attack();
            }
            if (PlayerFeet < -2.35f)
            {
                Hurt(true);
                return;
            }
            foreach (Collider2D hazard in hazards)
                if (hazard.OverlapPoint(aren.Position - new Vector2(0, .38f))) Hurt();
            foreach (ReefCrab crab in crabs)
            {
                if (crab.Step(aren.Position)) Hurt();
                if (crab.InEncounter(aren.Position)) regionalMusicUntil = Time.time + 1.25f;
            }
            if (Witch) Witch.Step(this);
            UpdateMusic();
        }

        public void StartGuardianEncounter(SeaWitch guardian)
        {
            SetCheckpoint(2);
            guardian.Begin();
            arenaGate.SetActive(true);
            Say("Use the tide lift to clear a blast. Strike when the Witch turns blue.", 4);
            UpdateMusic();
        }

        private void LateUpdate()
        {
            canvas.RefreshMenus(paused, finished, pearls, flowers, finished && HasNextScene);
            canvas.RefreshHud(!finished && !paused, pearls, flowers, playerStats.Health, playerStats.Lives, Objective(),
                Witch && Witch.Active, Witch ? (float)Witch.Health / Witch.maxHealth : 0);
            bool showGuidance = dialogue == 0 && !finished && !paused;
            Vector3 screen = followCamera.WorldToScreenPoint((Vector3)aren.Position + Vector3.up * 1.55f);
            canvas.RefreshGuidance(showGuidance ? Prompt() : "", showGuidance && Time.time < messageUntil ? message : "", screen);
        }

        private void AnimateWorld()
        {
            float t = Time.time;
            kingAnimator.SetInteger(AnimationState, dialogue > 0 ? 1 : 0);
            king.transform.localPosition = new Vector3(0, Mathf.Sin(t * 2) * .09f, 0);
            int frame = (int)(t * 7);
            foreach (Pickup pickup in pickups)
            {
                if (!pickup.art.enabled) continue;
                Vector3 floatingPosition = pickup.origin + Vector3.up * (Mathf.Sin(t * 3 + pickup.origin.x) * .14f);
                float revealProgress = Mathf.Clamp01(1 - (pickup.revealUntil - t) / .52f);
                pickup.art.transform.position = Vector3.Lerp(pickup.revealFrom, floatingPosition,
                    revealProgress * revealProgress);
                if (!pickup.flower) pickup.art.sprite = pearlFrames[frame % pearlFrames.Length];
            }
            if (seed.enabled)
            {
                float pulse = Mathf.Sin(t * 2.8f);
                seed.transform.position = seedOrigin + Vector3.up * (.13f * pulse);
                seed.transform.localScale = seedScale * (1 + .065f * pulse);
            }
            if (switchedValve)
            {
                Vector3 target = new Vector3(lift.position.x, .45f + Mathf.PingPong(t * 1.4f, 2.2f), 0);
                lift.position = Vector3.MoveTowards(lift.position, target, Time.deltaTime * 1.7f);
            }
            maceArm.localRotation = Quaternion.Euler(0, 0, restored ? 0 : Mathf.Sin(t * 1.8f) * 58);
            aren.art.color = !playerStats.CanTakeDamage && (int)(t * 16) % 2 == 0
                ? new Color(1, .64f, .70f, .42f) : Color.white;
            healProgress = Mathf.MoveTowards(healProgress, restored ? 1 : 0, Time.deltaTime * .5f);
            backdrop.color = Color.Lerp(new Color(.62f, .64f, .82f), new Color(.91f, 1f, 1f), healProgress);
            foreach (SpriteRenderer water in waters)
            {
                Color color = Color.Lerp(new Color(.35f, .27f, .85f, .65f), new Color(.4f, 1, .94f, .85f), healProgress);
                color.a *= .86f + Mathf.Sin(t * 2 + water.transform.position.x) * .12f;
                water.color = color;
            }
            foreach (SpriteRenderer wilt in corruption) wilt.color = new Color(1f, .63f, .88f, 1 - healProgress);
            foreach (SpriteRenderer bloom in rebloom) bloom.color = new Color(.83f, 1f, .88f, healProgress);
            if (arenaValve) arenaValve.color = arenaLift.Raised ? turquoise : Color.white;
            valve.color = switchedValve ? turquoise : new Color(1f, .72f, .85f);
            liftArt.color = switchedValve ? Color.white : new Color(.49f, .52f, .67f);
            exitArt.color = seedTaken ? turquoise : new Color(.59f, .59f, .77f);
        }

        public void RevealPearl(SpriteRenderer pearl, Vector3 position)
        {
            foreach (Pickup pickup in pickups)
            {
                if (pickup.art != pearl) continue;

                pickup.revealFrom = position;
                pickup.revealUntil = Time.time + .52f;
                pickup.origin.x = position.x;
                pearl.transform.position = position;
                Vector3 size = pearl.sprite.bounds.size;
                pearl.transform.localScale = new Vector3(.72f / size.x, .75f / size.y, 1);
                pearl.sortingOrder = 18;
                pearl.color = Color.white;
                pearl.gameObject.SetActive(true);
                pearl.enabled = true;
                Say("Pearl uncovered. Press E to collect it.", 2);
                return;
            }
        }

        private bool Near(Vector2 position, float range = 1.5f) => Vector2.Distance(aren.Position, position) <= range;

        private bool CanUseArenaValve() =>
            trident && arenaLift && (aren.OnArenaLift ||
                (arenaValve && Near(arenaValve.transform.position, 1.65f)));

        private string Prompt()
        {
            if (Near(king.transform.position, 2.45f)) return "Speak with the Sea King";
            if (Near(valve.transform.position, 1.8f) && !switchedValve) return trident ? "Raise the tide lift" : "The valve needs the Water Trident";
            if (CanUseArenaValve()) return arenaLift.Raised ? "Lower arena lift" : "Raise arena lift";
            if (Witch && Witch.Defeated && !restored && Near(Witch.transform.position, 2.3f)) return "Restore the Ocean Guardian";
            if (restored && !seedTaken && Near(seed.transform.position, 1.75f)) return "Gather the Underwater Seed";
            if (Mathf.Abs(aren.Position.x - exitArt.transform.position.x) < 2.2f) return seedTaken ? "Leave for the Frozen Sanctuary" : "The passage opens with the Underwater Seed";
            foreach (Pickup pickup in pickups)
                if (pickup.art.enabled && Near(pickup.art.transform.position, .97f))
                    return pickup.flower ? "Gather Bloom Flower" : "Gather pearl";
            return "";
        }

        private void Interact()
        {
            if (Near(king.transform.position, 2.45f))
            {
                dialogue = 1;
                canvas.ShowDialogue(SeaKingLines[0], false);
                aren.ControlsEnabled = false;
                PlayEffect("Inventory");
            }
            else if (Near(valve.transform.position, 1.8f) && !switchedValve)
            {
                if (!trident)
                {
                    Say("Speak with the Sea King to receive the Water Trident.");
                    return;
                }
                switchedValve = true;
                PlayerPrefs.SetInt(SavePrefix + "Valve", 1);
                PlayerPrefs.Save();
                Say("The tide lift is moving. Ride it to the higher ledge.");
                PlayEffect("Trident_Activate");
            }
            else if (CanUseArenaValve())
            {
                arenaLift.Toggle();
                PlayEffect("Trident_Activate");
            }
            else if (Witch && Witch.Defeated && !restored && Near(Witch.transform.position, 2.3f))
            {
                PlayerPrefs.SetInt(SavePrefix + "Restored", 1);
                PlayerPrefs.Save();
                FinishRestoration();
                RestorationParticles.Play(transform, Witch.transform.position, seed.transform.position);
                restorationMusicUntil = Time.time + 8;
                Say("The corruption lifts. The Ocean Guardian has awakened.", 4);
                PlayEffect("Restore_Region");
            }
            else if (restored && !seedTaken && Near(seed.transform.position, 1.75f))
            {
                seedTaken = true;
                seed.enabled = false;
                exitGate.SetActive(false);
                PlayerPrefs.SetInt(SavePrefix + "UnderwaterSeed", 1);
                PlayerPrefs.Save();
                Say("Underwater Seed collected. The eastern passage is open.");
                PlayEffect("Seed_Collect");
            }
            else if (seedTaken && Mathf.Abs(aren.Position.x - exitArt.transform.position.x) < 2.2f)
            {
                finished = true;
                aren.ControlsEnabled = false;
                Time.timeScale = 0;
            }
            else
            {
                foreach (Pickup pickup in pickups)
                {
                    if (!pickup.art.enabled || !Near(pickup.art.transform.position, .97f)) continue;
                    pickup.art.enabled = false;
                    if (pickup.flower)
                    {
                        flowers++;
                        playerStats.Heal();
                    }
                    else pearls++;
                    PlayEffect(pickup.flower ? "Flower_Collect" : "Pearl_Collect");
                    break;
                }
            }
        }

        public void AdvanceDialogue()
        {
            if (++dialogue <= SeaKingLines.Length)
            {
                canvas.ShowDialogue(SeaKingLines[dialogue - 1], dialogue == SeaKingLines.Length);
                return;
            }
            dialogue = 0;
            canvas.HideDialogue();
            aren.ControlsEnabled = true;
            if (trident) return;
            trident = true;
            entranceGate.SetActive(false);
            PlayerPrefs.SetInt(SavePrefix + "Trident", 1);
            PlayerPrefs.Save();
            Say("Water Trident received. Use E at the marked valve.");
            PlayEffect("Inventory");
        }

        private void Attack()
        {
            cooldown = Time.time + .35f;
            aren.Strike();
            PlayEffect("Sword_Swing");
            HitWithSword(aren.Position, 2.08f, aren.Facing);
        }

        private void HitWithSword(Vector2 position, float range, int direction)
        {
            foreach (ReefCrab crab in crabs)
            {
                Vector2 difference = (Vector2)crab.transform.position - position;
                if (crab.Peaceful || Mathf.Abs(difference.y) >= .94f ||
                    Mathf.Abs(difference.x) >= range || difference.x * direction < -.46f) continue;

                PlayEffect(crab.Hit() ? "Sword_Hit" : "Sword_Block");
                return;
            }

            if (!Witch || !Witch.Active) return;
            Vector2 offset = (Vector2)Witch.transform.position - position;
            if (offset.x * direction < -.65f || Mathf.Abs(offset.x) > range || Mathf.Abs(offset.y) > 1.35f) return;
            PlayEffect(Witch.Hit() ? "Sword_Hit" : "Sword_Block");
            CheckGuardianDefeated();
        }

        public bool HitWithWaterShot(Collider2D target)
        {
            if (target.TryGetComponent(out ReefCrab crab) && !crab.Peaceful)
            {
                crab.Hit();
                return true;
            }
            if (target.TryGetComponent(out SeaWitch guardian) && guardian.Active)
            {
                guardian.Hit();
                CheckGuardianDefeated();
                return true;
            }
            return false;
        }

        private void CheckGuardianDefeated()
        {
            if (!Witch || !Witch.Defeated) return;
            ClearProjectiles();
            Say("The Sea Witch yields. Approach and press E to restore her.", 4);
        }

        private void ShootWater()
        {
            Transform point = aren.shootingPoint;
            var shot = Instantiate(waterBallPrefab, point.position, point.rotation);
            Physics2D.IgnoreCollision(shot.GetComponent<Collider2D>(), aren.GetComponent<Collider2D>());
            shots.Add(shot);
            shot.Launch(this, Vector2.right * (aren.Facing * 10f), ProjectileKind.Water);
        }

        public void Launch(Vector2 origin, Vector2 velocity)
        {
            var shot = Instantiate(projectilePrefab, origin, projectilePrefab.transform.rotation, transform);
            shot.name = "Witch Water Blast";
            shots.Add(shot);
            shot.Launch(this, velocity, ProjectileKind.Witch);
        }

        public void UntrackProjectile(GardenProjectile shot) => shots.Remove(shot);

        private void ClearProjectiles()
        {
            foreach (GardenProjectile shot in shots)
                if (shot) shot.Despawn();
            shots.Clear();
        }

        public void Hurt(bool pit = false)
        {
            if (!playerStats.CanTakeDamage)
            {
                if (pit) JumpToCheckpoint();
                return;
            }
            playerStats.TakeDamage();
            PlayEffect("Aren_Hurt");
            if (playerStats.Lives == 0 && playerStats.Health == PlayerStats.MaxHealth)
            {
                if (playerStats.Lives == 0)
                {
                    playerStats.RestoreLives();
                    foreach (ReefCrab crab in crabs)
                        if (!restored) crab.ResetCrab();
                    Say("Out of lives. Your last shrine and progress are saved.", 4);
                }
                else Say("Returned to the last shrine.");
                JumpToCheckpoint();
            }
            else if (pit)
            {
                Say("Deep water. Returned to the last shrine.");
                JumpToCheckpoint();
            }
        }

        public void SetCheckpoint(int index)
        {
            if (index <= checkpoint) return;
            checkpoint = index;

            playerStats.RestoreHealth();
            PlayerPrefs.SetInt(SavePrefix + "Checkpoint", index);
            PlayerPrefs.Save();
            LightShrines();
            Say("Shrine lit. Checkpoint saved.");
            PlayEffect("Checkpoint");
        }

        private void LightShrines()
        {
            for (int i = 0; i < checkpointLamps.Length; i++)
                checkpointLamps[i].color = i <= checkpoint ? turquoise : new Color(.69f, .37f, .78f);
        }

        private void JumpToCheckpoint()
        {
            aren.Teleport(checkpoints[checkpoint].position);
            if (arenaLift) arenaLift.ResetToFloor();
            if (trapdoor) trapdoor.ResetDoor();
            ClearProjectiles();
            if (!restored) guardianSpawner.ResetEncounter(checkpoint == 2);
            regionalMusicUntil = 0;
            arenaGate.SetActive(false);
            LightShrines();
        }

        private void FinishRestoration()
        {
            restored = true;
            guardianSpawner.SpawnRestoredGuardian();
            foreach (ReefCrab crab in crabs) crab.Soothe();
            arenaGate.SetActive(false);
            seed.enabled = !seedTaken;
        }

        private void Say(string text, float seconds = 2.8f)
        {
            message = text;
            messageUntil = Time.time + seconds;
        }

        private string Objective()
        {
            if (seedTaken) return "Take the eastern passage";
            if (restored) return "Gather the Underwater Seed";
            if (Witch && Witch.Defeated) return "Restore the Ocean Guardian";
            if (Witch && Witch.Active) return "Free the Sea Witch from corruption";
            if (!trident) return "Meet the Sea King";
            if (!switchedValve) return "Open the tide valve";
            return "Cross the ruins to the guardian";
        }

        public bool HasNextScene => GetContinueBuildIndex() >= 0;

        private int GetContinueBuildIndex()
        {
            int journeyIndex = FindBuildIndex(journeyScene);
            return journeyIndex >= 0 ? journeyIndex : FindBuildIndex(nextScene);
        }

        public static int FindBuildIndex(string sceneName)
        {
            if (string.IsNullOrEmpty(sceneName)) return -1;
            for (int index = 0; index < SceneManager.sceneCountInBuildSettings; index++)
            {
                string path = SceneUtility.GetScenePathByBuildIndex(index);
                if (System.IO.Path.GetFileNameWithoutExtension(path) == sceneName) return index;
            }
            return -1;
        }

        public void Resume()
        {
            paused = false;
            aren.ControlsEnabled = true;
            Time.timeScale = 1;
        }

        public void Continue()
        {
            int destination = GetContinueBuildIndex();
            if (destination >= 0)
            {
                Time.timeScale = 1;
                string destinationPath = SceneUtility.GetScenePathByBuildIndex(destination);
                if (MenuNavigation.CompleteChapter(seedTaken, restored, destinationPath)) return;
                SceneManager.LoadScene(destination);
            }
            else Restart(true);
        }

        public void Restart(bool fresh)
        {
            if (fresh) ClearChapterProgress();
            Time.timeScale = 1;
            SceneManager.LoadScene(gameObject.scene.buildIndex >= 0 ? gameObject.scene.buildIndex : 0);
        }

        public static void ClearChapterProgress()
        {
            PlayerPrefs.DeleteKey(SavePrefix + "Checkpoint");
            PlayerPrefs.DeleteKey(SavePrefix + "Trident");
            PlayerPrefs.DeleteKey(SavePrefix + "Valve");
            PlayerPrefs.DeleteKey(SavePrefix + "Restored");
            PlayerPrefs.DeleteKey(SavePrefix + "UnderwaterSeed");
            PlayerPrefs.Save();
        }

        private AudioClip GetClip(string name)
        {
            if (!audioClips.TryGetValue(name, out AudioClip clip))
            {
                clip = Resources.Load<AudioClip>(AudioFolder + name);
                audioClips.Add(name, clip);
                if (!clip) Debug.LogWarning("Missing Drowned Garden audio clip: " + name, this);
            }
            return clip;
        }

        public void PlayEffect(string name)
        {
            AudioClip clip = GetClip("SFX_" + name);
            if (AudioManager.Instance) AudioManager.Instance.PlayEffect(clip);
            else if (effects && clip) effects.PlayOneShot(clip);
        }

        private void PlayMotionSound(bool jumped) => PlayEffect(jumped ? "Aren_Jump" : "Aren_Land");

        private void UpdateMusic()
        {
            string track = Witch && Witch.Active ? "Guardian_DrownedGarden"
                : Time.time < restorationMusicUntil ? "Restoration"
                : Time.time < regionalMusicUntil ? "RegionalEncounter"
                : "DrownedGarden";
            AudioClip clip = GetClip("BGM_" + track);
            if (!clip) return;
            if (AudioManager.Instance) AudioManager.Instance.PlayMusic(clip);
            else if (ambience && ambience.clip != clip)
            {
                ambience.clip = clip;
                ambience.loop = true;
                ambience.Play();
            }
        }

    }
}
