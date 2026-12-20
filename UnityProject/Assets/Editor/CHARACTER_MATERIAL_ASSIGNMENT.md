# RIDER Character Material Assignment

## Existing material presets

The existing palette generator creates reusable URP/Lit presets for skin, eyes, hair, graphite fabric, titanium armour and an emissive energy accent. Presets are templates, not finished photorealistic textures.

## Manual assignment window

1. In Unity, run **RIDER > Characters > Create Character Material Palette** if the preset materials have not been generated yet.
2. Run **RIDER > Characters > Assign Character Materials**.
3. Select the saved human character prefab from the Project window.
4. Press **Scan Material Slots**.
5. For each renderer/material slot, manually choose the intended material asset. Leave a slot empty to preserve its current material.
6. Press **Apply Selected Material Assignments** and confirm.
7. Inspect the prefab for skin tone, eye appearance, hair, clothing, armour, seams and missing-material issues.

The tool assigns only the explicitly selected material slots. It does not guess from renderer names, change the source FBX, edit texture files, or modify unselected slots. A confirmation appears before saving the prefab.

## Visual quality

A material preset cannot create realistic skin pores, eye detail, hair strands or fabric weave by itself. Use properly licensed texture maps and inspect them under the project's actual URP lighting. Do not use the simple palette colours as a substitute for finished character textures.

## Validation limits

No finished human FBX or character prefab is currently included in the repository. The editor window has been committed but has not been compiled or run in Unity. Material slot mapping, visual quality and Android performance remain unverified until a real character is imported and inspected.
