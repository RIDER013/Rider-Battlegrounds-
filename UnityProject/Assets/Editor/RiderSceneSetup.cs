#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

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
        AttachHumanVisual(player, true);

        GameObject cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.fieldOfView = 68f;
        camera.nearClipPlane = 0.1f;
        camera.farClipPlane = 1400f;
        camera.allowHDR = true;
        camera.allowMSAA = true;
        UniversalAdditionalCameraData cameraData = cameraObject.AddComponent<UniversalAdditionalCameraData>();
        cameraData.renderPostProcessing = true;
        cameraData.antialiasing = AntialiasingMode.FXAA;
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
        light.intensity = 1.45f;
        light.color = new Color(1f, 0.86f, 0.72f);
        light.shadows = LightShadows.Soft;
        light.shadowStrength = 0.82f;
        light.shadowResolution = UnityEngine.Rendering.LightShadowResolution.High;
        light.shadowBias = 0.045f;
        light.shadowNormalBias = 0.35f;
        sun.transform.rotation = Quaternion.Euler(38f, -32f, 0f);

        Shader skyShader = Shader.Find("Skybox/Procedural");
        if (skyShader != null)
        {
            Material sky = new Material(skyShader);
            sky.SetFloat("_SunSize", 0.035f);
            sky.SetFloat("_AtmosphereThickness", 1.15f);
            sky.SetColor("_SkyTint", new Color(0.42f, 0.57f, 0.72f));
            sky.SetColor("_GroundColor", new Color(0.16f, 0.19f, 0.22f));
            RenderSettings.skybox = sky;
        }

        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.34f, 0.46f, 0.62f);
        RenderSettings.ambientEquatorColor = new Color(0.19f, 0.25f, 0.31f);
        RenderSettings.ambientGroundColor = new Color(0.075f, 0.09f, 0.11f);
        RenderSettings.reflectionIntensity = 0.72f;
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(0.30f, 0.39f, 0.49f);
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogDensity = 0.00048f;

        sun.AddComponent<RiderDayNightCycle>();
        world.AddComponent<RiderDynamicWeather>();
        world.AddComponent<RiderSkyTraffic>();
        world.AddComponent<RiderHolographicBillboards>();
        world.AddComponent<RiderCityEnergyDisplays>();
        world.AddComponent<RiderLandingPadInfrastructure>();
        world.AddComponent<RiderCityGroundTraffic>();
        world.AddComponent<RiderCityMetro>();
        world.AddComponent<RiderMetroStations>();
        world.AddComponent<RiderCitySkybridges>();
        world.AddComponent<RiderFuturisticArchitecture>();
        world.AddComponent<RiderCityDistrictLighting>();
        world.AddComponent<RiderCityStreetEnvironment>();
        world.AddComponent<RiderCityStreetFurniture>();
        world.AddComponent<RiderCityParks>();
        world.AddComponent<RiderRiverfrontPromenade>();
        world.AddComponent<RiderCityCentralPlaza>();
        world.AddComponent<RiderCityInteriorEnvironment>();

        GameObject postFx = new GameObject("RIDER_Global_Post_Processing");
        Volume volume = postFx.AddComponent<Volume>();
        volume.isGlobal = true;
        VolumeProfile profile = ScriptableObject.CreateInstance<VolumeProfile>();
        Bloom bloom = profile.Add<Bloom>(true);
        bloom.threshold.Override(1.15f);
        bloom.intensity.Override(0.28f);
        bloom.scatter.Override(0.68f);
        ColorAdjustments color = profile.Add<ColorAdjustments>(true);
        color.postExposure.Override(0.15f);
        color.contrast.Override(12f);
        color.saturation.Override(6f);
        Tonemapping tonemapping = profile.Add<Tonemapping>(true);
        tonemapping.mode.Override(TonemappingMode.ACES);
        Vignette vignette = profile.Add<Vignette>(true);
        vignette.intensity.Override(0.16f);
        vignette.smoothness.Override(0.72f);
        volume.sharedProfile = profile;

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

    private static void AttachHumanVisual(GameObject characterRoot, bool drivePlayerAnimation)
    {
        const string visualPath = "Assets/Characters/Player/RIDER_HumanVisual.prefab";
        GameObject visualPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(visualPath);
        if (visualPrefab == null)
        {
            Debug.LogWarning("RIDER human visual prefab is not available yet. The prototype capsule remains visible. " +
                "Import a licensed humanoid FBX into Assets/Characters/Player/Source and run " +
                "RIDER/Characters/Build Human Visual Prefab.");
            return;
        }

        Renderer placeholderRenderer = characterRoot.GetComponentInChildren<Renderer>();
        if (placeholderRenderer != null) placeholderRenderer.enabled = false;

        GameObject visual = PrefabUtility.InstantiatePrefab(visualPrefab) as GameObject;
        if (visual == null) visual = Object.Instantiate(visualPrefab);
        visual.name = "Human_Character_Visual";
        visual.transform.SetParent(characterRoot.transform, false);
        visual.transform.localPosition = Vector3.zero;
        visual.transform.localRotation = Quaternion.identity;
        visual.transform.localScale = Vector3.one;

        if (drivePlayerAnimation && characterRoot.GetComponent<RiderHumanAnimator>() == null)
            characterRoot.AddComponent<RiderHumanAnimator>();
    }

    private static Material CreateRiderMaterial(Color baseColor, Color emissionColor, float smoothness)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        if (shader == null)
        {
            Debug.LogError("RIDER could not find a compatible shader for an emissive gameplay material.");
            return null;
        }

        Material material = new Material(shader);
        if (material.HasProperty("_BaseColor"))
            material.SetColor("_BaseColor", baseColor);
        else
            material.color = baseColor;

        if (material.HasProperty("_Smoothness"))
            material.SetFloat("_Smoothness", smoothness);

        if (material.HasProperty("_EmissionColor"))
        {
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", emissionColor);
        }

        material.enableInstancing = true;
        return material;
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
            Material glow = CreateRiderMaterial(
                new Color(1f, 0.06f, 0.12f),
                new Color(1f, 0.015f, 0.035f) * 2.5f,
                0.15f);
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
            Material glow = CreateRiderMaterial(
                new Color(0.12f, 0.85f, 1f),
                new Color(0.05f, 0.7f, 1f) * 2.2f,
                0.12f);
            shard.GetComponent<Renderer>().sharedMaterial = glow;
        }
    }
}
#endif
