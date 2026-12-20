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

## Unity import
Place licensed FBX character models under:
- `Assets/Characters/Player/`
- `Assets/Characters/Opponents/`

The editor importer configures FBX files in these folders for Humanoid rigs, blend shapes and compressed meshes. Add an Animator Controller with these parameters:
- `MoveSpeed` (float)
- `Grounded` (bool)
- `VerticalSpeed` (float)
- `Sprint` (bool)

Attach `RiderHumanAnimator` to the character root or visual child. The script reads movement state from `ThirdPersonMotor`.

## Important current status
No finished human FBX model or Animator Controller is included yet. The capsule remains a temporary fallback until a real model is generated/imported and visually tested. Do not describe the current build as photorealistic until the model, materials, facial detail, animations and Android rendering have been verified.
