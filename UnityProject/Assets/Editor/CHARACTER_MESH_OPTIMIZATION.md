# RIDER Character Mesh Optimization

## Editor tools

Select the intended character FBX in the Unity Project window.

- **RIDER > Characters > Analyze Selected Character Mesh** reports mesh vertex count, triangle count, submesh count, blend-shape count, index format, bounds and relevant FBX importer settings. This command is read-only.
- **RIDER > Characters > Apply Safe Mesh Import Optimization** asks for confirmation, enables Unity's mesh polygon and vertex optimization flags, and reimports the selected FBX.

## What the import optimization does

Unity is allowed to reorder mesh polygon/vertex data for more efficient rendering. This is an import-time data-layout optimization, not polygon reduction or mesh decimation. It does not promise fewer triangles or a smaller FBX.

The tool preserves current mesh compression, Read/Write, blend-shape, rig and animation import settings. It does not delete vertices, bones, weights, materials or animation data.

## Important next steps

After reimport, inspect the character silhouette, material assignments, blend shapes and all animation poses. Profile the imported character in Unity Editor and on the target Android device. If a project-specific mesh processing script relies on original vertex ordering, validate it before using optimized imported data.

## Validation limits

There is no finished human FBX in the repository yet, so no real character mesh has been analyzed or reimported. The utility code is committed but has not been compiled or run in Unity. No visual or Android performance improvement is claimed.
