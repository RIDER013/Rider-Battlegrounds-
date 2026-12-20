#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class RiderSceneSetup
{
    [MenuItem("RIDER/Generate Starter Open World Scene")]
    public static void GenerateStarterScene()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        GameObject world = new GameObject("RIDER_World");
        world.AddComponent<WorldBootstrap>();

        GameObject player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "Player_Prototype";
        player.transform.position = new Vector3(0f, 38f, 0f);
        Object.DestroyImmediate(player.GetComponent<CapsuleCollider>());
        CharacterController controller = player.AddComponent<CharacterController>();
        controller.height = 2f;
        controller.radius = 0.42f;
        controller.center = new Vector3(0f, 1f, 0f);
        player.AddComponent<ThirdPersonMotor>();
        player.AddComponent<TouchInputBridge>();
        player.AddComponent<PlayerVitals>();
        player.AddComponent<RiderSkillController>();

        GameObject cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.fieldOfView = 68f;
        camera.nearClipPlane = 0.1f;
        camera.farClipPlane = 1400f;
        cameraObject.AddComponent<AudioListener>();
        ThirdPersonCameraFollow follow = cameraObject.AddComponent<ThirdPersonCameraFollow>();
        follow.SetTarget(player.transform);
        cameraObject.transform.position = player.transform.position + new Vector3(0f, 3f, -7f);

        SpawnPrototypeBots();
        SpawnEnergyPickups();

        GameObject match = new GameObject("Match_Director");
        match.AddComponent<MatchDirector>();

        GameObject hud = new GameObject("Mobile_Game_HUD");
        hud.AddComponent<MobileGameHUD>();

        GameObject zone = new GameObject("Battle_Royale_Safe_Zone");
        zone.transform.position = Vector3.zero;
        LineRenderer ring = zone.AddComponent<LineRenderer>();
        ring.material = new Material(Shader.Find("Sprites/Default"));
        ring.startColor = new Color(0.15f, 0.78f, 1f, 0.9f);
        ring.endColor = ring.startColor;
        ring.widthMultiplier = 1.8f;
        SafeZoneController zoneController = zone.AddComponent<SafeZoneController>();
        zoneController.SetPlayer(player.transform);

        GameObject sun = new GameObject("Golden_Key_Light");
        Light light = sun.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.35f;
        light.color = new Color(1f, 0.82f, 0.62f);
        sun.transform.rotation = Quaternion.Euler(38f, -32f, 0f);

        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.20f, 0.28f, 0.39f);
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(0.20f, 0.27f, 0.35f);
        RenderSettings.fogMode = FogMode.Exponential;
        RenderSettings.fogDensity = 0.0009f;

        if (!AssetDatabase.IsValidFolder("Assets/Scenes"))
            AssetDatabase.CreateFolder("Assets", "Scenes");

        const string scenePath = "Assets/Scenes/RIDER_OpenWorld.unity";
        EditorSceneManager.SaveScene(scene, scenePath);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(scenePath, true) };
        Selection.activeGameObject = player;
        EditorUtility.DisplayDialog(
            "RIDER Open World Scene",
            "The procedural world scene was generated. The player is still a temporary capsule; final licensed character art and animations are a later milestone.",
            "OK");
    }

    private static void SpawnPrototypeBots()
    {
        Vector3[] positions =
        {
            new Vector3(24f, 36f, 26f), new Vector3(-32f, 36f, 42f),
            new Vector3(48f, 36f, -35f), new Vector3(-58f, 36f, -24f),
            new Vector3(12f, 36f, 70f), new Vector3(-75f, 36f, 65f)
        };

        for (int i = 0; i < positions.Length; i++)
        {
            GameObject bot = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            bot.name = "Arena_Scout_Bot_" + (i + 1);
            bot.transform.position = positions[i];
            Object.DestroyImmediate(bot.GetComponent<CapsuleCollider>());
            CharacterController controller = bot.AddComponent<CharacterController>();
            controller.height = 2.1f;
            controller.radius = 0.48f;
            controller.center = new Vector3(0f, 1.05f, 0f);
            bot.AddComponent<ArenaBotAI>();

            GameObject eye = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            eye.name = "Bot_Energy_Core";
            eye.transform.SetParent(bot.transform, false);
            eye.transform.localPosition = new Vector3(0f, 0.48f, 0.43f);
            eye.transform.localScale = new Vector3(0.38f, 0.22f, 0.12f);
            Renderer renderer = eye.GetComponent<Renderer>();
            Material glow = new Material(Shader.Find("Standard"));
            glow.color = new Color(1f, 0.06f, 0.12f);
            glow.EnableKeyword("_EMISSION");
            glow.SetColor("_EmissionColor", new Color(1f, 0.015f, 0.035f) * 2.5f);
            renderer.sharedMaterial = glow;
            Object.DestroyImmediate(eye.GetComponent<Collider>());
        }
    }

    private static void SpawnEnergyPickups()
    {
        Vector3[] positions =
        {
            new Vector3(18f, 39f, 18f), new Vector3(-42f, 39f, 30f),
            new Vector3(62f, 39f, -48f), new Vector3(-92f, 39f, 82f),
            new Vector3(135f, 39f, -80f), new Vector3(-245f, 39f, -160f)
        };

        for (int i = 0; i < positions.Length; i++)
        {
            GameObject shard = GameObject.CreatePrimitive(PrimitiveType.Cube);
            shard.name = "Energy_Shard_" + (i + 1);
            shard.transform.position = positions[i];
            shard.transform.localScale = Vector3.one * 0.85f;
            shard.transform.rotation = Quaternion.Euler(45f, 45f, 45f);
            Object.DestroyImmediate(shard.GetComponent<BoxCollider>());
            SphereCollider trigger = shard.AddComponent<SphereCollider>();
            trigger.isTrigger = true;
            shard.AddComponent<EnergyPickup>();
            Material glow = new Material(Shader.Find("Standard"));
            glow.color = new Color(0.12f, 0.85f, 1f);
            glow.EnableKeyword("_EMISSION");
            glow.SetColor("_EmissionColor", new Color(0.05f, 0.7f, 1f) * 2.2f);
            shard.GetComponent<Renderer>().sharedMaterial = glow;
        }
    }
}
#endif
