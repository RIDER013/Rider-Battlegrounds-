# RIDER Character Rig & Skinning Optimization

## Editor workflow

Select the intended character prefab in the Unity Project window.

- **RIDER > Characters > Analyze Selected Character Rig** reports hierarchy transform count/depth and, for each SkinnedMeshRenderer, assigned bone count, mesh bind-pose count, root bone, offscreen update flag, skin quality and skinned motion-vector setting. This command is read-only.
- **RIDER > Characters > Apply Safe Skinning Settings To Selected Prefab** asks for confirmation and then applies the settings below to each SkinnedMeshRenderer in that prefab.

## Settings applied

- `updateWhenOffscreen = false`: avoids forcing skinned mesh updates while the renderer is offscreen. Verify offscreen shadows, camera transitions and visibility on the actual scene.
- `quality = SkinQuality.Auto`: uses project quality settings rather than forcing a high per-renderer bone influence count.
- `skinnedMotionVectors = false`: disables skinned motion-vector generation for this renderer; verify any motion-blur or temporal rendering requirements before shipping.

The tool does not remove or rename bones, alter weights/bind poses, simplify meshes, change the Avatar, or edit source FBX files. It affects only the selected prefab after confirmation.

## Rig safety

Do not remove bones based only on their names or apparent lack of movement. Facial rigs, fingers, armour attachments, sockets and retargeting may depend on them. Any skeleton reduction must be done on a duplicate source asset and validated with all intended animation clips and attachments.

## Validation limits

No finished licensed human FBX or character prefab is currently bundled in the repository. This utility has not been run against a real character. Unity compilation, deformation quality, shadow behaviour and Android performance remain unverified. Analyze the imported character first, then compare visual deformation and frame time in Unity Editor and on the target Android device.
