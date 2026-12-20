# RIDER Character Animation Optimization

## Editor utility

Open a character prefab in the Unity Project window and select it.

- **RIDER > Characters > Analyze Selected Character Prefab** reports Animator count, controller clip count, skinned mesh renderer count, blend-shape count, and current Animator settings. It does not modify the prefab.
- **RIDER > Characters > Apply Safe Animation Settings To Selected Prefab** asks for confirmation, then applies the settings below to every Animator in the selected prefab.

## Applied settings

- `applyRootMotion = false`: movement remains driven by the game motor, not animation root motion.
- `updateMode = Normal`: animation updates in the normal frame update loop.
- `cullingMode = CullUpdateTransforms`: Unity avoids writing animated transforms while the Animator is not visible. Animation evaluation may still occur; this is not a complete off-screen animation shutdown.

The utility does not remove clips, replace controllers, alter animation curves, reduce skeleton bones, or modify source FBX files. It operates only on the selected prefab and saves that prefab after the user confirms.

## Validation limits

The repository currently has no imported licensed human FBX, final animation clips, or finished character prefab to tune. The utility therefore cannot yet report real character counts or demonstrate a performance improvement. Run the analysis after importing the intended character, then test transitions and frame time in Unity Editor and on the target Android device. Check camera/renderer visibility behaviour before shipping; if the character's transforms stop updating at an unexpected time, revert the culling mode to Always Animate.
