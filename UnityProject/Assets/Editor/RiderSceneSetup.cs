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
}
#endif
