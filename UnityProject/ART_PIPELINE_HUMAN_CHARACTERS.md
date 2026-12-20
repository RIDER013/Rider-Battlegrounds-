# Realistic Human Character Pipeline

## Visual target
RIDER Battlegrounds uses realistic human characters rather than capsule or cartoon placeholders:
- Natural face, skin, eyes, hair and body proportions.
- Separate futuristic clothing/armor pieces that can be recolored.
- Humanoid skeleton with idle, walk, run, sprint, jump, land and turn animations.
- Facial blend shapes where available.
- LOD meshes and texture variants for Android performance.

## Permissive base-model route
MPFB / MakeHuman core graphical assets are CC0 according to the project's official license pages. Generated models can be used in closed-source and commercial games. Third-party clothing, hair or texture packs must be checked individually; their licenses may differ.
- MPFB overview: https://static.makehumancommunity.org/mpfb/about.html
- Official asset license: https://static.makehumancommunity.org/about/license.html
- Official getting-started guide: https://static.makehumancommunity.org/mpfb/docs/getting_started.html

MPFB requires Blender 4.2 or newer. It is a character creation pipeline, not a finished photorealistic AAA character by itself. Face detail, skin shading, hair, clothing and rig quality still need careful creation and review.

## Animation
Adobe states Mixamo characters and animations may be used in video games, including commercial projects. Do not redistribute the raw character/animation files as standalone assets.
- Adobe FAQ: https://helpx.adobe.com/creative-cloud/faq/mixamo-faq.html

## Unity import and prefab generation
1. Put the licensed player humanoid FBX (with an Idle/Stand clip) in `Assets/Characters/Player/Source/`.
2. The editor importer configures FBX files under `Assets/Characters/` for Humanoid rigs, blend shapes and compressed meshes.
3. In Unity, run `RIDER > Characters > Build Human Visual Prefab`.
4. The builder creates `RIDER_Human.controller` and `RIDER_HumanVisual.prefab` in `Assets/Characters/Player/`. It maps available Idle, Walk, Run/Sprint, Jump, Fall and Land clips; Idle is required, while the others are optional.
5. Run `RIDER > Generate Starter Open World Scene` to attach the generated visual prefab to the player. The player animation bridge reads movement state from `ThirdPersonMotor`.

Animator parameters used by the generated controller:
- `MoveSpeed` (float)
- `Grounded` (bool)
- `VerticalSpeed` (float)
- `Sprint` (bool)

The scene keeps its capsule fallback when no generated human prefab is present. The builder intentionally refuses to label a placeholder as a finished human character.

## Important current status
No finished human FBX model or Animator Controller is included yet. The capsule remains a temporary fallback until a real model is generated/imported and visually tested. Do not describe the current build as photorealistic until the model, materials, facial detail, animations and Android rendering have been verified.


## Source validation
Before generating the visual prefab, run **RIDER > Characters > Validate Human Character Source**. The editor report checks:
- FBX presence and model load.
- A valid Humanoid Avatar.
- Available Idle/Stand, Walk, Run/Sprint, Jump, Fall and Land clips.
- Embedded materials and referenced texture dependencies.

This validator checks import readiness only. It cannot certify photorealism, skin/hair quality, animation correctness, URP shader appearance or device performance. Those require visual review in Unity and testing on Android.


## Locomotion blend alignment
The player motor now sends a normalized locomotion value that matches the generated 1D blend-tree thresholds: idle at 0, walk at 0.45, and sprint/run at 1.0. This prevents ordinary full-stick walking input from immediately selecting the run clip. The Animator bridge still uses damped parameter updates; the actual feel must be checked with a real imported character and clips in Unity.
