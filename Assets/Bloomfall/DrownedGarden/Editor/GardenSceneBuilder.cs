using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Bloomfall.DrownedGarden
{
    public static class GardenSceneBuilder
    {
        private const string Root = "Assets/Bloomfall/DrownedGarden";
        private const string ScenePath = Root + "/Scenes/DrownedGarden.unity";
        private static readonly Dictionary<string, Sprite> Art = new Dictionary<string, Sprite>();

        [MenuItem("Bloomfall/Build Drowned Garden Scene")]
        public static void Build()
        {
            if (!Application.isBatchMode && File.Exists(ScenePath) &&
                !EditorUtility.DisplayDialog("Rebuild Drowned Garden", "Replace the saved scene with the original layout? This overwrites manual scene edits.", "Rebuild", "Cancel"))
                return;

            ImportArt();
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var level = Object("Drowned Garden").AddComponent<GardenLevel>();
            var landscape = Object("Ruins and coral").transform;
            var route = Object("Traversal and platforms").transform;
            var encounters = Object("Encounters").transform;
            var interactives = Object("Interactables").transform;
            var collectibles = Object("Collectibles").transform;
            var cameraObject = Object("Main Camera");
            cameraObject.tag = "MainCamera";
            var camera = cameraObject.AddComponent<Camera>();
            cameraObject.AddComponent<AudioListener>();
            camera.orthographic = true;
            camera.orthographicSize = 5.4f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(.024f, .081f, .17f);
            camera.transform.position = new Vector3(9f, 1.1f, -10);
            level.followCamera = camera;
            level.backdrop = Sprite("Parallax ruins", "RuinsBackground", landscape, 34.5f, 1.1f, 86, 24, -25);
            level.backdrop.color = new Color(.62f, .64f, .82f);

            Platform(route, "Submerged entrance", -.8f, 9.35f, 0, 3.9f);
            Platform(route, "First stepping stone", 11.05f, 13.7f, .77f, 3.2f);
            Platform(route, "Crab's ledge", 15.35f, 19.65f, 1.65f, 4.4f);
            level.trapdoor = CreateTrapdoor(route, level);
            Platform(route, "Reef shrine", 25.15f, 29.6f, .97f, 3.7f);
            Rigidbody2D bridge = CreateSwingingBridge(route);
            Platform(route, "Tide valve ledge", 35.05f, 37.65f, .21f, 3.35f);
            Platform(route, "Raised aqueduct", 43.15f, 47.15f, 2.55f, 4.8f);
            Platform(route, "Ocean Guardian court", 48.75f, 70.05f, .72f, 6.2f);
            Wall(route, "Entrance boundary", -1.05f, 2, 14);
            Wall(route, "Eastern boundary", 70.35f, 2, 14);

            float[] arches = { 4.2f, 12.8f, 23.6f, 34.5f, 46f, 53.2f };
            foreach (float x in arches)
            {
                SpriteRenderer arch = Sprite("Reef arch", "Arch", landscape, x, -.2f, 4.15f, 4.6f, -10);
                arch.color = new Color(.57f, .73f, .87f);
            }
            Sprite("Entrance portal", "Portal", landscape, 1f, 1.42f, 2.55f, 2.85f, -4);
            Sprite("Guardian alcove", "BossArch", landscape, 60.45f, 2.72f, 6.3f, 4.8f, -7);
            level.exitArt = Sprite("Frozen Sanctuary passage", "FrozenPortal", interactives, 68.15f, 2.52f, 3.05f, 3.6f, 1);
            level.entranceGate = Wall(interactives, "Sea King current", 8.9f, 3.05f, 6.10f).gameObject;
            Sprite("Entrance current", "Waterfall", level.entranceGate.transform, 8.9f, 2.85f, .58f, 5.7f, 6).color =
                new Color(.69f, .85f, 1f, .64f);
            level.exitGate = Wall(interactives, "Seed seal", 66.85f, 3.3f, 5.3f).gameObject;
            level.arenaGate = Wall(interactives, "Arena current", 49.05f, 3.3f, 5.3f).gameObject;
            Sprite("Closed current", "Waterfall", level.arenaGate.transform, 49.05f, 3.27f, .62f, 5.2f, 6);
            level.arenaGate.SetActive(false);

            var waters = new List<SpriteRenderer>();
            for (int x = 9; x < 50; x += 2)
                waters.Add(Sprite("Deep water", "Water", landscape, x, -2.53f, 2.25f, 1.1f, -4));
            waters.Add(Sprite("Broken aqueduct cascade", "Waterfall", landscape, 30.37f, -.7f, 1.23f, 3.7f, -3));
            waters.Add(Sprite("Valve cascade", "Waterfall", landscape, 42.55f, -.6f, 1.26f, 4.8f, -3));
            level.waters = waters.ToArray();

            var spikes = new List<Collider2D>();
            foreach (float x in new[] { 10.15f, 14.55f, 20.5f, 24.4f, 30.38f, 34.25f, 39.05f, 42.12f, 47.88f })
            {
                SpriteRenderer spike = Sprite("Coral spikes", "Spikes", route, x, -1.96f, 1.26f, .60f, 2);
                BoxCollider2D hazard = spike.gameObject.AddComponent<BoxCollider2D>();
                hazard.isTrigger = true;
                hazard.size = new Vector2(spike.sprite.bounds.size.x * .91f, spike.sprite.bounds.size.y * .70f);
                spikes.Add(hazard);
            }
            level.hazards = spikes.ToArray();

            level.maceArm = Object("Swinging anchor", route, 22.6f, 4.72f).transform;
            for (int i = 0; i < 11; i++)
                Sprite("Chain link", "MaceChain", level.maceArm, 22.6f, 4.6f - i * .235f, .17f, .255f, 4);
            level.mace = Sprite("Spiked reef weight", "MaceBall", level.maceArm, 22.6f, 1.86f, 1.04f, 1.02f, 5);
            var weightCollider = level.mace.gameObject.AddComponent<BoxCollider2D>();
            weightCollider.isTrigger = true;
            weightCollider.size = new Vector2(.92f, .92f);
            level.mace.gameObject.AddComponent<ReefWeightHazard>();
            Sprite("Anchor cap", "MaceHinge", route, 22.6f, 4.71f, .61f, .50f, 6);

            level.lift = Object("Tide lift", route, 40.35f, -.69f).transform;
            level.liftArt = Sprite("Lift deck", "Lift", level.lift, 40.35f, -.78f, 2.5f, .60f, 3);
            var liftCollider = level.lift.gameObject.AddComponent<BoxCollider2D>();
            liftCollider.size = new Vector2(2.5f, .25f);
            liftCollider.offset = new Vector2(0, .03f);
            level.liftArt.gameObject.AddComponent<BoxCollider2D>().size = new Vector2(2.5f, .25f);
            var liftDeck = level.liftArt.gameObject.AddComponent<TideLiftDeck>();
            liftDeck.movingRoot = level.lift;
            level.valve = Sprite("Trident valve", "Valve", interactives, 36.1f, 1.12f, .94f, 1.68f, 3);

            Vector2[] reefSpots =
            {
                new Vector2(.1f,0), new Vector2(7.3f,0), new Vector2(8.9f,0), new Vector2(11.35f,.77f),
                new Vector2(16.05f,1.65f), new Vector2(19.25f,1.65f), new Vector2(21.6f,.42f), new Vector2(25.6f,.97f),
                new Vector2(28.9f,.97f), new Vector2(32.8f,-.08f), new Vector2(35.45f,.21f), new Vector2(43.65f,2.55f),
                new Vector2(46.6f,2.55f), new Vector2(50.1f,.72f), new Vector2(55.4f,.72f), new Vector2(57f,.72f),
                new Vector2(63.9f,.72f), new Vector2(65.35f,.72f), new Vector2(69.25f,.72f)
            };
            var corruption = new List<SpriteRenderer>();
            var rebloom = new List<SpriteRenderer>();
            for (int i = 0; i < reefSpots.Length; i++)
            {
                Vector2 p = reefSpots[i];
                float height = i % 3 == 0 ? 1.19f : .86f;
                corruption.Add(Sprite("Corrupted growth", "Coral", landscape, p.x, p.y + height * .42f, 1.13f, height, 1));
                var kelp = Sprite("Restored growth", i % 3 == 0 ? "Bloom" : "Kelp", landscape, p.x, p.y + height * .49f, 1.04f, height, 1);
                kelp.color = Color.clear;
                rebloom.Add(kelp);
            }
            level.corruption = corruption.ToArray();
            level.rebloom = rebloom.ToArray();

            level.start = Object("Entrance spawn", interactives, 3.48f, .70f).transform;
            GameObject reefCheckpoint = AssetDatabase.LoadAssetAtPath<GameObject>(Root + "/Prefabs/ReefCheckpoint.prefab");
            var reefInstance = (GameObject)PrefabUtility.InstantiatePrefab(reefCheckpoint, interactives);
            level.midway = reefInstance.transform;
            level.midway.position = new Vector2(26.55f, 1.68f);
            var reefMarker = reefInstance.GetComponent<GardenCheckpoint>();
            reefMarker.level = level;
            PrefabUtility.RecordPrefabInstancePropertyModifications(reefMarker);
            level.arenaCheckpoint = Object("Guardian checkpoint spawn", interactives, 51.48f, 1.42f).transform;
            level.checkpoints = new[] { level.start, level.midway, level.arenaCheckpoint };
            AddCheckpoint(level.arenaCheckpoint, level, 2);
            var waterBelow = Object("Deep water trigger", route, 34.5f, -2.59f);
            var waterCollider = waterBelow.AddComponent<BoxCollider2D>();
            waterCollider.isTrigger = true;
            waterCollider.size = new Vector2(72, .48f);
            waterBelow.AddComponent<DeadlyWater>().level = level;
            level.checkpointLamps = new[]
            {
                Sprite("Entrance shrine", "Bubble", interactives, 2.42f, 1.26f, .43f, .48f, 8),
                Sprite("Reef shrine beacon", "Bloom", interactives, 26.55f, 1.82f, 1.03f, 1.25f, 8),
                Sprite("Guardian shrine beacon", "Bloom", interactives, 51.48f, 1.62f, 1.03f, 1.25f, 8)
            };
            var kingRoot = Object("Sea King", interactives, 5.73f, 1.35f).transform;
            level.king = Sprite("Sea King animation", "King0", kingRoot, 5.73f, 1.35f, 2.2f, 2.43f, 12);
            AddAnimator(level.king, "SeaKing");

            level.pearlFrames = Frames("Pearl", 4);
            level.projectilePrefab = AssetDatabase.LoadAssetAtPath<GameObject>(
                Root + "/Prefabs/GardenProjectile.prefab").GetComponent<GardenProjectile>();
            level.waterBallPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(Root + "/Prefabs/WaterBall.prefab").GetComponent<GardenProjectile>();
            var pickups = new List<GardenLevel.Pickup>();
            foreach (Vector2 p in new[] { new Vector2(11.9f,1.49f), new Vector2(12.76f,1.49f), new Vector2(18.68f,2.37f),
                new Vector2(22.55f,1.13f), new Vector2(28.23f,1.72f), new Vector2(36.95f,.89f),
                new Vector2(44.55f,3.28f), new Vector2(45.49f,3.28f), new Vector2(53.2f,1.48f) })
                pickups.Add(new GardenLevel.Pickup { art = Sprite("Pearl", "Pearl0", collectibles, p.x, p.y, p.x > 53 ? .69f : .43f, p.x > 53 ? .71f : .45f, 10) });
            foreach (Vector2 p in new[] { new Vector2(8.15f,.64f), new Vector2(28.98f,1.56f), new Vector2(46.57f,3.17f) })
                pickups.Add(new GardenLevel.Pickup { art = Sprite("Bloom Flower", "Bloom", collectibles, p.x, p.y, .77f, .80f, 10), flower = true });
            level.pickups = pickups.ToArray();
            SpriteRenderer pearlCache = pickups.Find(item => Mathf.Abs(item.art.transform.position.x - 28.23f) < .02f).art;
            var coral = Sprite("Breakable coral brick", "CoralBrick", interactives, 28.23f, 3.57f, .94f, .66f, 8);
            coral.gameObject.AddComponent<BoxCollider2D>().size = new Vector2(coral.sprite.bounds.size.x * .93f, coral.sprite.bounds.size.y);
            var brick = coral.gameObject.AddComponent<BrickBreak>();
            brick.explodedBlock = Get("CoralBrickBroken");
            brick.pearl = pearlCache;
            brick.level = level;
            level.seed = Sprite("Underwater Seed", "Seed0", collectibles, 64.8f, 2.12f, 1.65f, 1.92f, 11);
            level.seed.enabled = false;

            level.arenaLift = CreateArenaLift(route);
            level.arenaValve = Sprite("Arena tide valve", "TideLever", interactives, 56.0f, 1.28f, 1.04f, 1.10f, 4);
            Sprite("Arena lift water channel", "Waterfall", landscape, 56.8f, 1.65f, 1.4f, 1.87f, -3).color =
                new Color(.26f, .68f, 1f, .18f);

            level.aren = CreateAren(level.start.position, liftCollider);
            level.playerStats = level.aren.GetComponent<PlayerStats>();
            var follow = cameraObject.AddComponent<CameraFollow>();
            follow.Target = level.aren.transform;
            follow.minX = -.8f;
            follow.maxX = 70.35f;
            follow.parallaxBackdrop = level.backdrop.transform;
            cameraObject.AddComponent<CameraZoom>();
            level.aren.arenaLift = level.arenaLift;
            level.aren.bridge = bridge;
            level.crabs = new[] { Crab(encounters, 17.43f, 2.23f, 1.48f, true), Crab(encounters, 44.85f, 3.12f, 1.26f) };
            var spawnPoint = Object("Sea Witch spawn point", encounters, 60.45f, 1.95f).transform;
            level.guardianSpawner = level.arenaCheckpoint.gameObject.AddComponent<GuardianSpawner>();
            level.guardianSpawner.enemyPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(
                Root + "/Prefabs/SeaWitch.prefab").GetComponent<SeaWitch>();
            level.guardianSpawner.spawnPoint = spawnPoint;
            level.guardianSpawner.level = level;
            var audioManager = level.gameObject.AddComponent<AudioManager>();
            level.effects = level.gameObject.AddComponent<AudioSource>();
            level.effects.playOnAwake = false;
            level.ambience = level.gameObject.AddComponent<AudioSource>();
            level.ambience.playOnAwake = false;
            audioManager.effectsSource = level.effects;
            audioManager.musicSource = level.ambience;

            GameObject canvasPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(Root + "/UI/GardenCanvas.prefab");
            var canvas = (GameObject)PrefabUtility.InstantiatePrefab(canvasPrefab, scene);
            level.canvas = canvas.GetComponent<GardenCanvas>();

            EditorSceneManager.SaveScene(scene, ScenePath);
            var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            if (!scenes.Exists(entry => entry.path == ScenePath))
            {
                scenes.Add(new EditorBuildSettingsScene(ScenePath, true));
                EditorBuildSettings.scenes = scenes.ToArray();
            }
            AssetDatabase.SaveAssets();
            Debug.Log("Drowned Garden scene built at " + ScenePath);
        }

        private static FragileTrapdoor CreateTrapdoor(Transform route, GardenLevel level)
        {
            const float leftX = 21.73f, rightX = 22.86f, y = .30f, hingeX = 22.01f;
            Sprite("Trapdoor stone support", "Column", route, leftX, -.93f, .55f, 2.36f, -1);
            Sprite("Trapdoor hinge support", "MaceHinge", route, hingeX, y, .5f, .48f, 7);

            var left = Object("Fixed ledge stone", route, leftX, y);
            var support = left.AddComponent<Rigidbody2D>();
            support.bodyType = RigidbodyType2D.Kinematic;
            left.AddComponent<BoxCollider2D>().size = new Vector2(.56f, .24f);
            var fixedArt = left.AddComponent<SpriteRenderer>();
            fixedArt.sprite = Get("FixedHingeStone");
            fixedArt.sortingOrder = 5;

            var door = Object("Fragile ledge stone", route, rightX, y);
            var body = door.AddComponent<Rigidbody2D>();
            body.mass = 2;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            door.AddComponent<BoxCollider2D>().size = new Vector2(1.70f, .24f);
            var hinge = door.AddComponent<HingeJoint2D>();
            hinge.connectedBody = support;
            hinge.autoConfigureConnectedAnchor = false;
            hinge.anchor = new Vector2(hingeX - rightX, 0);
            hinge.connectedAnchor = new Vector2(hingeX - leftX, 0);
            hinge.useLimits = true;
            hinge.limits = new JointAngleLimits2D { min = 0, max = 0 };
            var fragileArt = door.AddComponent<SpriteRenderer>();
            fragileArt.sprite = Get("FragileHingeStone");
            fragileArt.sortingOrder = 5;
            var trapdoor = door.AddComponent<FragileTrapdoor>();
            trapdoor.level = level;
            return trapdoor;
        }

        private static void AddCheckpoint(Transform marker, GardenLevel level, int index)
        {
            var trigger = marker.gameObject.AddComponent<BoxCollider2D>();
            trigger.isTrigger = true;
            trigger.size = new Vector2(2.2f, 1.55f);
            var checkpoint = marker.gameObject.AddComponent<GardenCheckpoint>();
            checkpoint.level = level;
            checkpoint.index = index;
        }

        private static Rigidbody2D CreateSwingingBridge(Transform route)
        {
            const float x = 32.4f, y = -.12f, length = 4.1f;
            var platform = Object("Swinging bridge", route, x, y);
            var body = platform.AddComponent<Rigidbody2D>();
            body.mass = 3;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            var deck = platform.AddComponent<BoxCollider2D>();
            deck.size = new Vector2(1.65f, .25f);
            var hinge = platform.AddComponent<HingeJoint2D>();
            hinge.autoConfigureConnectedAnchor = false;
            hinge.anchor = new Vector2(0, length);
            hinge.connectedAnchor = new Vector2(x, y + length);
            hinge.useLimits = true;
            hinge.limits = new JointAngleLimits2D { min = -34, max = 34 };
            hinge.useMotor = true;
            hinge.motor = new JointMotor2D { maxMotorTorque = 1800 };
            platform.AddComponent<SwingingBridge>();
            Sprite("Swinging bridge deck", "Ledge", platform.transform, x, y - .13f, 1.72f, .52f, 5);
            for (int i = 0; i < 16; i++)
                Sprite("Bridge chain link", "MaceChain", platform.transform, x, y + .15f + i * .25f, .18f, .27f, 3);
            Sprite("Bridge anchor", "MaceHinge", route, x, y + length, .72f, .60f, 6);
            return body;
        }

        private static ArenaTideLift CreateArenaLift(Transform route)
        {
            var platform = Object("Arena tide lift", route, 57.3f, .76f);
            var body = platform.AddComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Kinematic;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            body.freezeRotation = true;
            var deck = platform.AddComponent<BoxCollider2D>();
            deck.size = new Vector2(2.35f, .20f);
            Sprite("Arena lift deck", "Lift", platform.transform, 57.3f, .62f, 2.38f, .48f, 4);
            var lift = platform.AddComponent<ArenaTideLift>();
            lift.deck = deck;
            return lift;
        }

        private static Aren CreateAren(Vector3 position, Collider2D lift)
        {
            var root = Object("Aren", null, position.x, position.y);
            root.tag = "Player";
            var body = root.AddComponent<Rigidbody2D>();
            body.gravityScale = 2.65f;
            body.freezeRotation = true;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            root.AddComponent<BoxCollider2D>().size = new Vector2(.63f, 1.32f);
            root.AddComponent<PlayerStats>();
            Aren aren = root.AddComponent<Aren>();
            aren.shootingPoint = Object("ShootingPoint", root.transform, position.x + .72f, position.y + .26f).transform;
            aren.art = Sprite("Aren animation", "ArenIdle0", root.transform, position.x, position.y + .1f, 1.38f, 1.58f, 15);
            AddAnimator(aren.art, "Aren");
            aren.lift = lift;
            return aren;
        }

        private static ReefCrab Crab(Transform parent, float x, float y, float radius, bool followsPlayer = false)
        {
            string prefabName = followsPlayer ? "FollowingReefCrab" : "ReefCrab";
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(Root + "/Prefabs/" + prefabName + ".prefab");
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
            instance.transform.position = new Vector2(x, y);
            var crab = instance.GetComponent<ReefCrab>();
            crab.patrolRadius = radius;
            return crab;
        }

        private static void AddAnimator(SpriteRenderer art, string name)
        {
            var animator = art.gameObject.AddComponent<Animator>();
            animator.runtimeAnimatorController = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(
                Root + "/Animations/" + name + ".controller");
            animator.applyRootMotion = false;
        }

        private static void ImportArt()
        {
            Art.Clear();
            foreach (string file in Directory.GetFiles(Root + "/Art", "*.png"))
            {
                string path = file.Replace('\\', '/');
                var importer = (TextureImporter)AssetImporter.GetAtPath(path);
                bool background = Path.GetFileNameWithoutExtension(path) == "RuinsBackground";
                if (importer.textureType != TextureImporterType.Sprite || importer.filterMode != (background ? FilterMode.Bilinear : FilterMode.Point))
                {
                    importer.textureType = TextureImporterType.Sprite;
                    importer.spriteImportMode = SpriteImportMode.Single;
                    importer.spritePixelsPerUnit = 100;
                    importer.filterMode = background ? FilterMode.Bilinear : FilterMode.Point;
                    importer.textureCompression = TextureImporterCompression.Uncompressed;
                    importer.maxTextureSize = 4096;
                    importer.mipmapEnabled = false;
                    importer.alphaIsTransparency = true;
                    importer.SaveAndReimport();
                }
                Art.Add(Path.GetFileNameWithoutExtension(path), AssetDatabase.LoadAssetAtPath<Sprite>(path));
            }
        }

        private static Sprite Get(string name) => Art[name];

        private static Sprite[] Frames(string prefix, int count)
        {
            var frames = new Sprite[count];
            for (int i = 0; i < count; i++) frames[i] = Get(prefix + i);
            return frames;
        }

        private static GameObject Object(string name, Transform parent = null, float x = 0, float y = 0)
        {
            var result = new GameObject(name);
            result.transform.SetParent(parent);
            result.transform.position = new Vector3(x, y, 0);
            return result;
        }

        private static SpriteRenderer Sprite(string name, string art, Transform parent, float x, float y, float width, float height, int order)
        {
            SpriteRenderer renderer = Object(name, parent, x, y).AddComponent<SpriteRenderer>();
            renderer.sprite = Get(art);
            renderer.sortingOrder = order;
            Vector3 dimensions = renderer.sprite.bounds.size;
            renderer.transform.localScale = new Vector3(width / dimensions.x, height / dimensions.y, 1);
            return renderer;
        }

        private static BoxCollider2D Wall(Transform parent, string name, float x, float y, float height)
        {
            var collider = Object(name, parent, x, y).AddComponent<BoxCollider2D>();
            collider.size = new Vector2(.30f, height);
            return collider;
        }

        private static void Platform(Transform parent, string name, float from, float to, float height, float depth)
        {
            // Continue the masonry below the waterline so raised route sections
            // read as anchored ruins instead of detached floating blocks.
            depth = Mathf.Max(depth, height + 4.5f);
            float width = to - from;
            float center = (from + to) * .5f;
            var root = Object(name, parent, center, height);
            var collider = root.AddComponent<BoxCollider2D>();
            collider.size = new Vector2(width, depth);
            collider.offset = new Vector2(0, -depth * .5f);
            int pieces = Mathf.CeilToInt(width / 1.58f);
            float piece = width / pieces;
            int rows = Mathf.CeilToInt((depth - .32f) / 1.13f);
            float block = (depth - .32f) / rows;
            for (int i = 0; i < pieces; i++)
            {
                float x = from + piece * (i + .5f);
                for (int row = 0; row < rows; row++)
                {
                    SpriteRenderer stone = Sprite("Masonry", "Stone", root.transform, x, height - .32f - block * (row + .5f), piece + .02f, block + .06f, -1);
                    stone.color = Color.Lerp(new Color(.47f, .63f, .78f), new Color(.12f, .19f, .31f), (row + 1f) / (rows + 1));
                }
                Sprite("Mossy lip", "Ledge", root.transform, x, height - .31f, piece + .04f, .66f, 2);
            }
        }
    }
}

