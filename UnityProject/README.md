# RIDER Battlegrounds — Unity Foundation

This folder is the new Unity/Android development track. The existing React + Three.js prototype at the repository root is intentionally preserved.

## Target
- Futuristic open-world exploration
- Third-person character controller and follow camera
- Mobile touch-input bridge
- Large procedural greybox terrain for early traversal tests
- Shrinking safe-zone prototype (out-of-zone status only)

## Unity setup
1. Install a Unity 6 editor with **Android Build Support**, Android SDK & NDK Tools, and OpenJDK through Unity Hub.
2. Open this `UnityProject` folder in Unity Hub.
3. Create a scene, add a player GameObject with a CharacterController and ThirdPersonMotor, then assign the camera and target references.
4. Add WorldBootstrap and SafeZoneController to scene objects and assign the player transform.
5. Build for Android after installing the Android module.

The Android build requires Unity's Android Build Support module and its SDK/NDK/JDK dependencies. See the official Unity Android setup guide: https://docs.unity3d.com/Manual/android-sdksetup.html

## Development notes
- The procedural terrain is a **greybox foundation**, not the final high-quality art.
- Final environment, character, animation, audio, and material assets will be integrated only after checking each asset's license and mobile suitability.
- Keep the existing web prototype intact while the Unity track is developed separately.
- No real-world weapon instructions or weapon assets are part of this foundation.
