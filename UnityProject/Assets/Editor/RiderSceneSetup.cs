#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor.Build;

public static class RiderSceneSetup
{
    [MenuItem("RIDER/Generate Starter Open World Scene")]
    public static void GenerateStarterScene()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        GameObject world = new GameObject("RIDER_World");
        world.AddComponent<WorldBootstrap>();

        GameObject player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "Player";
        player.transform.position = new Vector3(0f, 35f, 0f);
        Object.DestroyImmediate(player.GetComponent<CapsuleCollider>());
        CharacterController controller = player.AddComponent<CharacterController>();
        controller.height = 2f;
        controller.radius = 0.42f;
        controller.center = new Vector3(0f, 1f, 0f);
        ThirdPersonMotor motor = player.AddComponent<ThirdPersonMotor>();

        GameObject cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.fieldOfView = 68f;
        camera.nearClipPlane = 0.1f;
        camera.farClipPlane = 1200f;
        cameraObject.AddComponent<AudioListener>();
        ThirdPersonCameraFollow follow = cameraObject.AddComponent<ThirdPersonCameraFollow>();
        follow.SetTarget(player.transform);

        GameObject zone = new GameObject("Safe Zone");
        zone.transform.position = Vector3.zero;
        LineRenderer ring = zone.AddComponent<LineRenderer>();
        ring.material = new Material(Shader.Find("Sprites/Default"));
        ring.startColor = new Color(0.2f, 0.85f, 1f, 0.9f);
        ring.endColor = ring.startColor;
        ring.widthMultiplier = 1.8f;
        SafeZoneController zoneController = zone.AddComponent<SafeZoneController>();
        zoneController.SetPlayer(player.transform);

        GameObject sun = new GameObject("World Light");
        Light light = sun.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.15f;
        light.color = new Color(1f, 0.86f, 0.68f);
        sun.transform.rotation = Quaternion.Euler(42f, -28f, 0f);

        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.22f, 0.28f, 0.38f);
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(0.24f, 0.30f, 0.38f);
        RenderSettings.fogMode = FogMode.Exponential;
        RenderSettings.fogDensity = 0.0012f;

        string sceneFolder = "Assets/Scenes";
        if (!AssetDatabase.IsValidFolder(sceneFolder))
            AssetDatabase.CreateFolder("Assets", "Scenes");

        string scenePath = sceneFolder + "/RIDER_OpenWorld.unity";
        EditorSceneManager.SaveScene(scene, scenePath);
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(scenePath, true)
        };

        Selection.activeGameObject = player;
        EditorUtility.DisplayDialog(
            "RIDER Starter Scene Created",
            "Starter scene created. Press Play to test the terrain, third-person camera and safe-zone ring. The terrain and landmarks are temporary greybox art.",
            "OK");
    }
}
#endif
