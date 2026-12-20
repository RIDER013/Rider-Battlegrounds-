#if UNITY_EDITOR
using System;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

public static class RiderCharacterPrefabBuilder
{
    private const string SourceFolder = "Assets/Characters/Player/Source";
    private const string OutputFolder = "Assets/Characters/Player";
    private const string ControllerPath = OutputFolder + "/RIDER_Human.controller";
    private const string PrefabPath = OutputFolder + "/RIDER_HumanVisual.prefab";

    [MenuItem("RIDER/Characters/Build Human Visual Prefab")]
    public static void BuildHumanVisualPrefab()
    {
        EnsureFolder("Assets/Characters");
        EnsureFolder(OutputFolder);

        if (!AssetDatabase.IsValidFolder(SourceFolder))
        {
            Debug.LogError("RIDER character source folder is missing: " + SourceFolder +
                ". Import a licensed humanoid FBX there first. No placeholder will be presented as a real human.");
            return;
        }

        string[] modelGuids = AssetDatabase.FindAssets("t:Model", new[] { SourceFolder });
        string modelPath = modelGuids
            .Select(AssetDatabase.GUIDToAssetPath)
            .FirstOrDefault(path => path.EndsWith(".fbx", StringComparison.OrdinalIgnoreCase));

        if (string.IsNullOrEmpty(modelPath))
        {
            Debug.LogError("No FBX model found in " + SourceFolder +
                ". Add the licensed humanoid FBX and run this command again.");
            return;
        }

        GameObject model = AssetDatabase.LoadAssetAtPath<GameObject>(modelPath);
        if (model == null)
        {
            Debug.LogError("Could not load humanoid FBX: " + modelPath);
            return;
        }

        ModelImporter importer = AssetImporter.GetAtPath(modelPath) as ModelImporter;
        if (importer == null || importer.animationType != ModelImporterAnimationType.Human)
        {
            Debug.LogError("The selected FBX is not configured as a Humanoid model. Check its Rig import settings.");
            return;
        }

        AnimationClip[] clips = AssetDatabase.LoadAllAssetsAtPath(modelPath)
            .OfType<AnimationClip>()
            .Where(clip => !clip.name.StartsWith("__preview__", StringComparison.OrdinalIgnoreCase))
            .ToArray();

        AnimationClip idle = FindClip(clips, "idle", "stand");
        AnimationClip walk = FindClip(clips, "walk");
        AnimationClip run = FindClip(clips, "run", "sprint");
        AnimationClip jump = FindClip(clips, "jump");
        AnimationClip fall = FindClip(clips, "fall");
        AnimationClip land = FindClip(clips, "land");

        if (idle == null)
        {
            Debug.LogError("The FBX must contain an Idle or Stand animation. Import a model with animation clips.");
            return;
        }

        if (AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath) != null)
            AssetDatabase.DeleteAsset(ControllerPath);
        AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);
        controller.AddParameter("MoveSpeed", AnimatorControllerParameterType.Float);
        controller.AddParameter("Grounded", AnimatorControllerParameterType.Bool);
        controller.AddParameter("VerticalSpeed", AnimatorControllerParameterType.Float);
        controller.AddParameter("Sprint", AnimatorControllerParameterType.Bool);

        AnimatorStateMachine machine = controller.layers[0].stateMachine;
        AnimatorState locomotion = machine.AddState("Locomotion");
        BlendTree blend = new BlendTree
        {
            name = "Human_Locomotion",
            blendType = BlendTreeType.Simple1D,
            blendParameter = "MoveSpeed",
            useAutomaticThresholds = false
        };
        AssetDatabase.AddObjectToAsset(blend, controller);
        blend.AddChild(idle, 0f);
        if (walk != null) blend.AddChild(walk, 0.45f);
        if (run != null) blend.AddChild(run, 1f);
        locomotion.motion = blend;
        machine.defaultState = locomotion;

        AnimatorState jumpState = jump != null ? machine.AddState("Jump") : null;
        AnimatorState fallState = fall != null ? machine.AddState("Fall") : null;
        AnimatorState landState = land != null ? machine.AddState("Land") : null;
        if (jumpState != null) jumpState.motion = jump;
        if (fallState != null) fallState.motion = fall;
        if (landState != null) landState.motion = land;

        if (jumpState != null)
        {
            AnimatorStateTransition takeoff = locomotion.AddTransition(jumpState);
            takeoff.hasExitTime = false;
            takeoff.AddCondition(AnimatorConditionMode.IfNot, 0f, "Grounded");
            takeoff.AddCondition(AnimatorConditionMode.Greater, 0.1f, "VerticalSpeed");
        }
        if (fallState != null)
        {
            AnimatorState source = jumpState != null ? jumpState : locomotion;
            AnimatorStateTransition falling = source.AddTransition(fallState);
            falling.hasExitTime = false;
            falling.AddCondition(AnimatorConditionMode.IfNot, 0f, "Grounded");
            falling.AddCondition(AnimatorConditionMode.Less, 0.1f, "VerticalSpeed");
        }
        if (landState != null)
        {
            AnimatorState source = fallState != null ? fallState : (jumpState != null ? jumpState : locomotion);
            AnimatorStateTransition landing = source.AddTransition(landState);
            landing.hasExitTime = false;
            landing.AddCondition(AnimatorConditionMode.If, 0f, "Grounded");
            AnimatorStateTransition returnToMove = landState.AddTransition(locomotion);
            returnToMove.hasExitTime = true;
            returnToMove.exitTime = 0.85f;
        }
        if (jumpState != null && fallState != null)
        {
            AnimatorStateTransition jumpToFall = jumpState.AddTransition(fallState);
            jumpToFall.hasExitTime = false;
            jumpToFall.AddCondition(AnimatorConditionMode.Less, 0.1f, "VerticalSpeed");
        }
        if (jumpState != null && landState == null)
        {
            AnimatorStateTransition jumpToMove = jumpState.AddTransition(locomotion);
            jumpToMove.hasExitTime = false;
            jumpToMove.AddCondition(AnimatorConditionMode.If, 0f, "Grounded");
        }
        if (fallState != null && landState == null)
        {
            AnimatorStateTransition fallToMove = fallState.AddTransition(locomotion);
            fallToMove.hasExitTime = false;
            fallToMove.AddCondition(AnimatorConditionMode.If, 0f, "Grounded");
        }

        GameObject visual = PrefabUtility.InstantiatePrefab(model) as GameObject;
        if (visual == null) visual = UnityEngine.Object.Instantiate(model);
        visual.name = "RIDER_HumanVisual";
        visual.transform.localPosition = Vector3.zero;
        visual.transform.localRotation = Quaternion.identity;
        visual.transform.localScale = Vector3.one;

        Animator animator = visual.GetComponentInChildren<Animator>();
        if (animator == null) animator = visual.AddComponent<Animator>();
        animator.runtimeAnimatorController = controller;
        animator.applyRootMotion = false;

        if (AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath) != null)
            AssetDatabase.DeleteAsset(PrefabPath);
        PrefabUtility.SaveAsPrefabAsset(visual, PrefabPath);
        UnityEngine.Object.DestroyImmediate(visual);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("RIDER human visual prefab created: " + PrefabPath +
            ". Optional animation clips are included when found in the FBX.");
    }

    private static void EnsureFolder(string folderPath)
    {
        if (AssetDatabase.IsValidFolder(folderPath)) return;
        string parent = System.IO.Path.GetDirectoryName(folderPath).Replace("\\\\", "/");
        string name = System.IO.Path.GetFileName(folderPath);
        if (!AssetDatabase.IsValidFolder(parent)) EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, name);
    }

    private static AnimationClip FindClip(AnimationClip[] clips, params string[] keywords)
    {
        return clips.FirstOrDefault(clip =>
            keywords.Any(keyword => clip.name.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0));
    }
}
#endif
