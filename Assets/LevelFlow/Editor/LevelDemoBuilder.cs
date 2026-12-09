// Lesson 04 – builds the 3-level demo for the DontDestroyOnLoad / LevelManager class.
// Menu: Tools > Lesson 04 > Build Level Demo.
//
// 1. Turns SampleScene into Level1 and fixes it (End Point at the end of the level,
//    coins spread out, kill zone, camera follow, bounds).
// 2. Wraps Player + Canvas + EventSystem into the GameSession prefab.
// 3. Creates the LevelSequence asset and Level2 / Level3 with their own layouts.
// 4. Puts the three levels in the build list.
// Safe to run again: Level1 is only converted once, Level2 and Level3 are rebuilt.
using System.Collections.Generic;
using System.IO;
using TMPro;
using Unity.Cinemachine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class LevelDemoBuilder
{
    private const string SampleScenePath = "Assets/Scenes/SampleScene.unity";
    private const string Level1Path = "Assets/Scenes/Level1.unity";
    private const string Level2Path = "Assets/Scenes/Level2.unity";
    private const string Level3Path = "Assets/Scenes/Level3.unity";
    private const string PrefabFolder = "Assets/Prefabs";
    private const string GameSessionPrefabPath = PrefabFolder + "/GameSession.prefab";
    private const string LevelsFolder = "Assets/Levels";
    private const string SequencePath = LevelsFolder + "/LevelSequence.asset";

    private const string CoinPrefabPath = "Assets/Coin.prefab";
    private const string HazardPrefabPath = "Assets/Hazard.prefab";
    private const string CheckpointPrefabPath = "Assets/CheckPoint.prefab";

    private const float PlatformThickness = 1f;
    private const float CoinHeight = 0.9f;
    private const float HazardHeight = 0.47f;   // Hazard prefab is 0.935 units tall
    private const float CheckpointHeight = 0.5f;

    // ------------------------------------------------------------------ entry points

    [MenuItem("Tools/Lesson 04/Build Level Demo")]
    public static void BuildFromMenu()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
        {
            return;
        }
        if (!EditorUtility.DisplayDialog("Build Level Demo",
                "This converts SampleScene into Level1, creates the GameSession prefab, " +
                "the LevelSequence asset, Level2 and Level3, and replaces the build scene list.\n\n" +
                "Level2 and Level3 are overwritten if they exist. Continue?", "Build", "Cancel"))
        {
            return;
        }
        Build();
        EditorSceneManager.OpenScene(Level1Path, OpenSceneMode.Single);
        EditorUtility.DisplayDialog("Build Level Demo",
            "Done. Level1 is open. Press Play and walk to the green End Point.", "OK");
    }

    // For command-line use: Unity -batchmode -executeMethod LevelDemoBuilder.Build -quit
    public static void Build()
    {
        EnsureFolder(PrefabFolder);
        EnsureFolder(LevelsFolder);

        if (!File.Exists(Level1Path))
        {
            string error = AssetDatabase.MoveAsset(SampleScenePath, Level1Path);
            if (!string.IsNullOrEmpty(error))
            {
                throw new System.Exception("Could not rename SampleScene to Level1: " + error);
            }
        }

        LevelSequence sequence = CreateSequence();
        BuildLevel1(sequence);
        BuildLevel(Level2Path, "Poziom 2 – Przepaście", new Color(0.13f, 0.30f, 0.22f), Level2Layout);
        BuildLevel(Level3Path, "Poziom 3 – Wspinaczka", new Color(0.27f, 0.16f, 0.36f), Level3Layout);

        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(Level1Path, true),
            new EditorBuildSettingsScene(Level2Path, true),
            new EditorBuildSettingsScene(Level3Path, true),
        };

        AssetDatabase.SaveAssets();
        Debug.Log("LevelDemoBuilder: Level1, Level2 and Level3 are ready.");
    }

    // ------------------------------------------------------------------ assets

    private static LevelSequence CreateSequence()
    {
        var sequence = AssetDatabase.LoadAssetAtPath<LevelSequence>(SequencePath);
        if (sequence == null)
        {
            sequence = ScriptableObject.CreateInstance<LevelSequence>();
            AssetDatabase.CreateAsset(sequence, SequencePath);
        }
        sequence.levels = new List<string> { Level1Path, Level2Path, Level3Path };
        sequence.loopToFirstLevel = true;
        EditorUtility.SetDirty(sequence);
        AssetDatabase.SaveAssets();
        return sequence;
    }

    // ------------------------------------------------------------------ level 1

    private static void BuildLevel1(LevelSequence sequence)
    {
        Scene scene = EditorSceneManager.OpenScene(Level1Path, OpenSceneMode.Single);

        GameObject platform = Require(scene, "Platform");
        Sprite squareSprite = platform.GetComponent<SpriteRenderer>().sprite;

        // The EndPoint was named "Start Point (1)" and stood in the middle of the level.
        GameObject end = Find(scene, "End Point") ?? Require(scene, "Start Point (1)");
        end.name = "End Point";
        end.transform.position = new Vector3(28f, 3f, 0f);
        MakeEndPointVisible(end, squareSprite);

        // All coins were stacked on one spot: spread them along the route.
        Vector2[] coinSpots =
        {
            new(-5f, -1.3f), new(-3f, -1.3f), new(-1f, -1.3f), new(1.5f, -1.3f), new(3f, -1.3f),
            new(9f, 0.95f), new(10.5f, 0.95f), new(12f, 0.95f),
            new(16f, 2.9f), new(18.5f, 2.9f), new(21f, 2.9f),
        };
        int coinIndex = 0;
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            if (root.name.StartsWith("Coin") && coinIndex < coinSpots.Length)
            {
                root.transform.position = coinSpots[coinIndex++];
            }
        }

        if (Find(scene, "KillZone") == null)
        {
            CreateKillZone(scene);
        }
        CreateLabel(scene, "Poziom 1 – Start", new Vector3(-4f, 3.5f, 0f));
        AddCameraFollow(scene);

        // Wrap the persistent objects into the GameSession prefab (only once).
        if (Find(scene, "GameSession") == null)
        {
            var session = new GameObject("GameSession");
            SceneManager.MoveGameObjectToScene(session, scene);
            session.transform.SetSiblingIndex(0);

            GameObject player = Require(scene, "Player");
            player.transform.SetParent(session.transform, true);
            Require(scene, "Canvas").transform.SetParent(session.transform, true);
            Require(scene, "EventSystem").transform.SetParent(session.transform, true);

            session.AddComponent<GameSession>().player = player;
            session.AddComponent<LevelManager>().sequence = sequence;

            // Unity refuses to save a prefab with a missing script on it.
            foreach (Transform t in session.GetComponentsInChildren<Transform>(true))
            {
                int removed = GameObjectUtility.RemoveMonoBehavioursWithMissingScript(t.gameObject);
                if (removed > 0)
                {
                    Debug.LogWarning($"LevelDemoBuilder: removed {removed} missing script(s) from '{t.name}'.", t);
                }
            }

            if (PrefabUtility.SaveAsPrefabAssetAndConnect(session, GameSessionPrefabPath, InteractionMode.AutomatedAction) == null)
            {
                throw new System.Exception("LevelDemoBuilder: could not save the GameSession prefab. See the Console.");
            }
        }
        else
        {
            // Re-run: make sure the prefab points at the sequence.
            GameObject prefabRoot = PrefabUtility.LoadPrefabContents(GameSessionPrefabPath);
            prefabRoot.GetComponent<LevelManager>().sequence = sequence;
            PrefabUtility.SaveAsPrefabAsset(prefabRoot, GameSessionPrefabPath);
            PrefabUtility.UnloadPrefabContents(prefabRoot);
        }

        FitCameraBounds(scene);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    // ------------------------------------------------------------------ levels 2 and 3

    private delegate void Layout(LevelBuilder b);

    private static void BuildLevel(string path, string label, Color background, Layout layout)
    {
        if (File.Exists(path))
        {
            AssetDatabase.DeleteAsset(path);
        }
        AssetDatabase.CopyAsset(Level1Path, path);
        Scene scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);

        // Remove Level1's geometry and pickups; keep camera, light, bounds, GameSession, start and end.
        var oldObjects = new List<GameObject>();
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            string n = root.name;
            if (n.StartsWith("Platform") || n.StartsWith("Coin") || n.StartsWith("Hazard") ||
                n.StartsWith("CheckPoint") || n == "InputDebug" || n == "Level Label" || n == "Level")
            {
                oldObjects.Add(root);
            }
        }

        var builder = new LevelBuilder(scene, Require(scene, "Platform"));
        layout(builder);

        foreach (GameObject old in oldObjects)
        {
            Object.DestroyImmediate(old);
        }

        CreateLabel(scene, label, builder.Start + new Vector3(3f, 3.5f, 0f));
        Require(scene, "Main Camera").GetComponent<Camera>().backgroundColor = background;
        FitCameraBounds(scene);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    // Gaps between platforms. Single jump is about 5 units high, so 3-unit gaps are fair.
    private static void Level2Layout(LevelBuilder b)
    {
        b.Platform(-10f, 14f, -2.2f);   // -10 .. 4
        b.Platform(7f, 5f, -1f);         //   7 .. 12
        b.Platform(15f, 4f, 0.5f);       //  15 .. 19
        b.Platform(22f, 5f, -1f);        //  22 .. 27
        b.Platform(30f, 12f, -2.2f);     //  30 .. 42

        b.SetStart(-8f, -1f);
        b.Hazard(0f, -2.2f);
        b.Coins(-6f, -1.3f, 4, 1.5f);
        b.CoinArc(4f, 7f, -2.2f, -1f);
        b.Coins(8.5f, -0.1f, 2, 2f);
        b.CoinArc(12f, 15f, -1f, 0.5f);
        b.Checkpoint(17f, 0.5f);
        b.CoinArc(19f, 22f, 0.5f, -1f);
        b.Coins(23.5f, -0.1f, 2, 2f);
        b.CoinArc(27f, 30f, -1f, -2.2f);
        b.Hazard(34f, -2.2f);
        b.Hazard(35f, -2.2f);
        b.SetEnd(40f, -1.2f);
    }

    // Climb up a zig-zag of platforms, then cross a spiked bridge.
    private static void Level3Layout(LevelBuilder b)
    {
        b.Platform(-10f, 11f, -2.2f);    // -10 .. 1
        b.Platform(3f, 4f, 0.3f);        //   3 .. 7
        b.Platform(-3f, 4f, 2.8f);       //  -3 .. 1
        b.Platform(3f, 4f, 5.3f);        //   3 .. 7
        b.Platform(9f, 6f, 7f);          //   9 .. 15
        b.Platform(17f, 14f, 7f);        //  17 .. 31

        b.SetStart(-8f, -1f);
        b.Coins(-6f, -1.3f, 3, 1.5f);
        b.Hazard(-2f, -2.2f);
        b.Coins(4f, 1.2f, 2, 2f);
        b.Coins(-2f, 3.7f, 2, 2f);
        b.Checkpoint(5f, 5.3f);
        b.Coins(4f, 6.2f, 1, 0f);
        b.CoinArc(15f, 17f, 7f, 7f);
        b.Hazard(20f, 7f);
        b.Hazard(23f, 7f);
        b.Hazard(24f, 7f);
        b.Coins(21.5f, 8.8f, 1, 0f);
        b.Coins(25.5f, 7.9f, 2, 1f);
        b.SetEnd(29.5f, 8f);
    }

    private class LevelBuilder
    {
        private readonly Scene scene;
        private readonly GameObject platformTemplate;
        private readonly Transform root;
        private readonly GameObject coinPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(CoinPrefabPath);
        private readonly GameObject hazardPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(HazardPrefabPath);
        private readonly GameObject checkpointPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(CheckpointPrefabPath);

        public Vector3 Start { get; private set; }

        public LevelBuilder(Scene scene, GameObject platformTemplate)
        {
            this.scene = scene;
            this.platformTemplate = platformTemplate;
            var level = new GameObject("Level");
            SceneManager.MoveGameObjectToScene(level, scene);
            root = level.transform;
        }

        public void Platform(float left, float width, float top)
        {
            GameObject p = Object.Instantiate(platformTemplate, root);
            p.name = "Platform";
            p.transform.position = new Vector3(left + width / 2f, top - PlatformThickness / 2f, 0f);
            p.transform.localScale = new Vector3(width, PlatformThickness, 1f);
        }

        public void Coins(float x, float y, int count, float spacing)
        {
            for (int i = 0; i < count; i++)
            {
                Spawn(coinPrefab, new Vector3(x + i * spacing, y, 0f));
            }
        }

        // Three coins along a jump from one platform edge to the next.
        public void CoinArc(float fromX, float toX, float fromTop, float toTop)
        {
            for (int i = 1; i <= 3; i++)
            {
                float t = i / 4f;
                float x = Mathf.Lerp(fromX, toX, t);
                float y = Mathf.Lerp(fromTop, toTop, t) + CoinHeight + Mathf.Sin(t * Mathf.PI) * 2f;
                Spawn(coinPrefab, new Vector3(x, y, 0f));
            }
        }

        public void Hazard(float x, float top) => Spawn(hazardPrefab, new Vector3(x, top + HazardHeight, 0f));

        public void Checkpoint(float x, float top) => Spawn(checkpointPrefab, new Vector3(x, top + CheckpointHeight, 0f));

        public void SetStart(float x, float y)
        {
            Start = new Vector3(x, y, 0f);
            Require(scene, "Start Point").transform.position = Start;
        }

        public void SetEnd(float x, float y) => Require(scene, "End Point").transform.position = new Vector3(x, y, 0f);

        private void Spawn(GameObject prefab, Vector3 position)
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
            go.transform.SetParent(root, false);
            go.transform.position = position;
        }
    }

    // ------------------------------------------------------------------ shared helpers

    private static void MakeEndPointVisible(GameObject end, Sprite sprite)
    {
        if (!end.TryGetComponent(out SpriteRenderer renderer))
        {
            renderer = end.AddComponent<SpriteRenderer>();
        }
        renderer.sprite = sprite;
        renderer.color = new Color(0.25f, 0.9f, 0.35f);
        renderer.sortingOrder = -1;
        end.transform.localScale = new Vector3(1f, 2f, 1f);
        end.GetComponent<BoxCollider2D>().isTrigger = true;
    }

    private static void CreateKillZone(Scene scene)
    {
        var zone = new GameObject("KillZone");
        SceneManager.MoveGameObjectToScene(zone, scene);
        zone.transform.position = new Vector3(15f, -9f, 0f);
        var box = zone.AddComponent<BoxCollider2D>();
        box.isTrigger = true;
        box.size = new Vector2(120f, 2f);
        zone.AddComponent<Hazard>().damage = 1000; // more than any max health: instant death
    }

    private static void CreateLabel(Scene scene, string text, Vector3 position)
    {
        GameObject label = Find(scene, "Level Label");
        if (label == null)
        {
            label = new GameObject("Level Label");
            SceneManager.MoveGameObjectToScene(label, scene);
            label.AddComponent<TextMeshPro>();
        }
        var tmp = label.GetComponent<TextMeshPro>();
        tmp.text = text;
        tmp.fontSize = 6f;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = new Color(1f, 1f, 1f, 0.75f);
        tmp.rectTransform.sizeDelta = new Vector2(16f, 3f);
        tmp.sortingOrder = -5;
        label.transform.position = position;
    }

    private static void AddCameraFollow(Scene scene)
    {
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            foreach (CinemachineCamera cam in root.GetComponentsInChildren<CinemachineCamera>(true))
            {
                if (!cam.TryGetComponent(out CameraFollowPlayer _))
                {
                    cam.gameObject.AddComponent<CameraFollowPlayer>();
                }
            }
        }
    }

    // Fits the CameraBounds polygon around the level's platforms, start and end.
    private static void FitCameraBounds(Scene scene)
    {
        GameObject boundsObject = Require(scene, "CameraBounds");
        bool any = false;
        Bounds b = default;
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            if (root.name == "GameSession" || root.name == "KillZone")
            {
                continue;
            }
            foreach (SpriteRenderer r in root.GetComponentsInChildren<SpriteRenderer>())
            {
                if (!any) { b = r.bounds; any = true; }
                else b.Encapsulate(r.bounds);
            }
        }
        b.Encapsulate(Require(scene, "Start Point").transform.position);

        // Some sky above, a little below the lowest platform, and never smaller than the view (16:9, size 5).
        float minX = b.min.x - 2f, maxX = b.max.x + 2f;
        float minY = b.min.y - 2f, maxY = b.max.y + 5f;
        Grow(ref minX, ref maxX, 19f);
        Grow(ref minY, ref maxY, 11f);

        boundsObject.transform.position = Vector3.zero;
        var poly = boundsObject.GetComponent<PolygonCollider2D>();
        poly.isTrigger = true;
        poly.pathCount = 1;
        poly.SetPath(0, new[]
        {
            new Vector2(minX, minY), new Vector2(maxX, minY),
            new Vector2(maxX, maxY), new Vector2(minX, maxY),
        });
    }

    private static void Grow(ref float min, ref float max, float minSize)
    {
        float missing = minSize - (max - min);
        if (missing > 0f)
        {
            min -= missing / 2f;
            max += missing / 2f;
        }
    }

    private static GameObject Find(Scene scene, string name)
    {
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
            {
                if (t.name == name)
                {
                    return t.gameObject;
                }
            }
        }
        return null;
    }

    private static GameObject Require(Scene scene, string name)
    {
        GameObject go = Find(scene, name);
        if (go == null)
        {
            throw new System.Exception($"LevelDemoBuilder: '{name}' not found in {scene.path}.");
        }
        return go;
    }

    private static void EnsureFolder(string path)
    {
        if (!AssetDatabase.IsValidFolder(path))
        {
            AssetDatabase.CreateFolder(Path.GetDirectoryName(path).Replace('\\', '/'), Path.GetFileName(path));
        }
    }
}
