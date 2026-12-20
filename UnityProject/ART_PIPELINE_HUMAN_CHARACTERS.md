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


## Reusable character material palette
Run **RIDER > Characters > Create Character Material Palette** in the Unity Editor. The editor utility creates or updates six reusable Lit material assets under `Assets/Characters/Materials/`:
- `RIDER_Skin_Base.mat` — neutral skin starting point.
- `RIDER_Eyes_Dark.mat` — dark glossy eye material.
- `RIDER_Hair_Dark.mat` — dark hair starting point.
- `RIDER_Fabric_Graphite.mat` — low-sheen clothing fabric.
- `RIDER_Armor_Titanium.mat` — metallic futuristic armor.
- `RIDER_Armor_EnergyAccent.mat` — emissive sci-fi accent.

The palette is deliberately generated separately from the model. Do not automatically assign materials by renderer order or guessed mesh names: imported character hierarchies vary, and incorrect automatic assignment can put skin materials on clothing or vice versa. Assign the presets to the correct material slots after inspecting the actual model. These are shader/material starting points, not finished photorealistic skin, eye, hair or fabric textures; detailed textures and normal maps still need to come from a properly licensed source or a reviewed art workflow.


## Character LOD setup for mobile
To configure a real character prefab with authored lower-detail meshes, create child groups named `LOD0` (highest detail), `LOD1` (medium detail), and optionally `LOD2` (lowest detail). Each group must contain its own Renderer components and appropriate reduced-detail mesh assets. Then select the prefab in the Project window and run **RIDER > Characters > Configure Character LODs**. If no prefab is selected, the tool checks `Assets/Characters/Player/RIDER_HumanVisual.prefab`.

The editor utility configures a Unity `LODGroup` with screen-relative transition thresholds of 60%, 25%, and optionally 8%, with cross-fading enabled. It does not generate simplified meshes, alter source FBX geometry, or assign LODs automatically because safe reduction depends on the character's topology, silhouette, materials, rig and animation. Keep skinned mesh renderers and their bones valid in every level. Verify transitions and visual quality in the Unity Editor, then profile CPU/GPU and memory on the target Android device before choosing final thresholds.

Current limitation: no real human FBX or authored LOD mesh variants are included in the repository, so this tool cannot yet configure or demonstrate a real character LOD setup.


## Character texture memory profile
Use **RIDER > Characters > Analyze Character Textures** to inspect external image textures under `Assets/Characters/` without changing them. The report classifies filenames containing `face`, `skin` or `head` as higher-detail candidates (2048 maximum) and other character textures as standard candidates (1024 maximum).

After reviewing the analysis, **RIDER > Characters > Apply Mobile Character Texture Profile** applies those maximum sizes, enables mipmaps and selects Unity's compressed texture import mode with medium compression quality. The source image files are not edited. The profile does not force a specific GPU compression format; Unity/platform build settings still determine the final runtime texture format. Filename classification is only a starting point: inspect each character's actual texture set and adjust individual import settings where needed.

This is an initial memory-conscious profile, not a verified Android memory budget. Texture memory depends on actual dimensions, formats, mipmaps, number of materials and simultaneous character instances. Check skin/face detail, hair edges, visual artifacts and runtime memory/GPU use on the target Android device before shipping. No character image textures are currently bundled, so the tool will report no external textures until a model/texture set is imported.


## Facial blend-shape setup

For a licensed humanoid model that includes facial blend shapes, select its imported model or saved character prefab and run **RIDER > Characters > Analyze Facial Blend Shapes**. The scan reports each SkinnedMeshRenderer, mesh name, blend-shape count and exact blend-shape names. Use this report to inspect the model's actual facial controls.

For a saved prefab, run **RIDER > Characters > Configure Facial Expression Controller**. The editor tool searches for likely smile, left/right blink, brow-raise and jaw-open channels by name, adds or updates a `RiderFacialExpressionController`, and saves the prefab only after confirmation. Unmatched channels remain disabled; name matching is a convenience and must be reviewed in the Inspector because naming conventions differ between character sources.

The runtime component exposes `SetSmile`, `SetBlinkLeft`, `SetBlinkRight`, `SetBlink`, `SetBrowRaise`, `SetJawOpen` and `ResetExpression`. Values are blend-shape weights from 0 to 100. This is a manual control foundation, not an automatic emotion/AI system and it does not generate blend shapes or facial animation clips.

Current limitation: no real human FBX with facial blend shapes is bundled, so facial mapping and expression quality cannot yet be verified. Import a licensed model, inspect the detected indices and test expressions in Unity before relying on them in gameplay.
