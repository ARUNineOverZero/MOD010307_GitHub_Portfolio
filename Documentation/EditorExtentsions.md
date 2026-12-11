# Editor Extensions

Editor-only tools used to accelerate content creation and scene setup. These are not part of the runtime framework but support development of the microgames and shared systems.

Grok was used for research when creating the editor tools, starting with an editor extension cheat sheet that was originally used to help build the Spline Network.

[Grok Generated Editor Cheat Sheet](../Appendix/AIGeneratedResource/Unity_Editor_Tools_Cheat_Sheet.md)

## Asset Scatter

**Purpose:**  
Places multiple instances of a prefab in the scene from a set start location. Each instance can attempt to spawn another, but if the new instance would be too close to an existing one, it retries a limited number of times before giving up.

**Main script:**  
[AssetScatterWindow.cs](../MobileGameProject/Assets/Editor/AssetScatter/AssetScatterWindow.cs)

**How it works:**  
The window lets you define a list of prefabs with a radius and weight. Scattering starts from a transform's position and instantiates instances of the prefab outwards from the original position. Each placed prefab can attempt to spawn children around it. If a new object would be too close to an existing object, or if the downward raycast fails (either because it hits nothing or hits an object on the ignored layer), the attempt is retried a set number of times before the branch gives up. Placements are grouped into a single undo action.

Asset Scatter window configured with tree assets.  
![001](../Evidence/Media/AssetScatter/Images/001.png)

Drag Racer track highlighted to show the area that should be avoided.  
![002](../Evidence/Media/AssetScatter/Images/002.png)

Inspector showing the road set to the “Ignore Raycast” layer so trees are not placed on it.  
![003](../Evidence/Media/AssetScatter/Images/003.png)

Resulting trees placed around the track, avoiding the road.  
![004](../Evidence/Media/AssetScatter/Images/004.png)

### How the Programming Works

1. **Scatter**  
`Scatter()` starts by placing the first object at the start position in relation to the transform parent. It then uses a list of active points. For each point, it tries to spawn children around it up to `maxChildrenPerTree`. Each spawn attempt calls `TryPlace`. If it fails to place a child after `triesPerPoint` attempts, it moves to the next point.

https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/aafb60995cf4bcde6eb4379db6d52425ec824a9f/MobileGameProject/Assets/Editor/AssetScatter/AssetScatterWindow.cs#L117-L183

2. **TryPlace**  
`TryPlace` raycasts downwards from the candidate position. The placement is rejected if the ray hits nothing or hits an object on the ignore layer. It also rejects the position if the new object would be closer than the combined radius of itself and an existing prefab. On success, it instantiates the prefab, registers an undo and randomises the Y rotation.

https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/aafb60995cf4bcde6eb4379db6d52425ec824a9f/MobileGameProject/Assets/Editor/AssetScatter/AssetScatterWindow.cs#L202-L234

3. **PickWeightedAsset**  
`PickWeightedAsset` selects which prefab to place next based on the `weight` field; higher weights are more likely to be chosen.

https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/aafb60995cf4bcde6eb4379db6d52425ec824a9f/MobileGameProject/Assets/Editor/AssetScatter/AssetScatterWindow.cs#L185-L200

### Key Pull Requests

- [PR #20 – Asset scatter](https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/pull/20)

## Utilities

**Purpose:**  
Shared editor helpers.

**Main script:**  
[EditorComponentUtility.cs](../MobileGameProject/Assets/Editor/Utilities/EditorComponentUtility.cs)

**How it works:**  
Provides a reusable popup that lists prefabs containing a given component type. The popup can be filtered with a `Predicate` and includes a "none" option. Results are cached and stored alphabetically.

### How the Programming Works

`DrawComponentsPopup<T>` searches the project for prefabs that have a component of type `T`. It builds a list of display names and shows them in an `EditorGUILayout.Popup`. The selected component is returned. An optional `Predicate<T>` can be passed to exclude some results.

https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/e36becb916fa5d8cc61f9a33bc7d303d327fd9e8/MobileGameProject/Assets/Editor/Utilities/EditorComponentUtility.cs#L27-L48

This was first used to select `SplineNodePrefab` assets in the spline network editor.

On the `Spline` script while in edit mode, once a node has been selected, you can choose a node prefab using `EditorComponentUtility`.  
![001](../Evidence/Media/EditorUtility/Images/001.png)

### Key Pull Requests

- [PR #12 – EditorComponentUtility](https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/pull/12)

## Spline Network Editor Tool

**Purpose:**  
Custom editor for creating and editing spline-based paths and meshes in the scene.

### Runtime support scripts

These scripts are not used at runtime, but they can exist at runtime so they do not need removing from the scene and can be altered in edit mode where needed. They are used to generate meshes.

- [Spline.cs](../MobileGameProject/Assets/Scripts/SplineNetwork/Spline.cs)
- [SplineMath.cs](../MobileGameProject/Assets/Scripts/SplineNetwork/SplineMath.cs)
- [SplineNodePrefab.cs](../MobileGameProject/Assets/Scripts/SplineNetwork/SplineNodePrefab.cs)
- [SplineSegmentMeshBuilder.cs](../MobileGameProject/Assets/Scripts/SplineNetwork/SplineSegmentMeshBuilder.cs)
- [CombineMesh.cs](../MobileGameProject/Assets/Scripts/SplineNetwork/MeshUtils/CombineMesh.cs)

### Editor implementation

**Core**
- [SplineEditor.cs](../MobileGameProject/Assets/Editor/SplineNetwork/SplineEditor.cs)
- [SplineNodePrefabEditor.cs](../MobileGameProject/Assets/Editor/SplineNetwork/SplineNodePrefabEditor.cs)
- [SplineShortcutContext.cs](../MobileGameProject/Assets/Editor/SplineNetwork/SplineShortcutContext.cs)

**Abstract modules**
- [AActions.cs](../MobileGameProject/Assets/Editor/SplineNetwork/AbstractModules/AActions.cs)
- [ADrawer.cs](../MobileGameProject/Assets/Editor/SplineNetwork/AbstractModules/ADrawer.cs)

**Mesh utils**
- [CombineMeshEditor.cs](../MobileGameProject/Assets/Editor/SplineNetwork/MeshUtils/CombineMeshEditor.cs)

**SplineEditor modules**
- [SplineActions.cs](../MobileGameProject/Assets/Editor/SplineNetwork/SplineEditorModules/SplineActions.cs)
- [SplineDrawer.cs](../MobileGameProject/Assets/Editor/SplineNetwork/SplineEditorModules/SplineDrawer.cs)
- [SplineEditorSettings.cs](../MobileGameProject/Assets/Editor/SplineNetwork/SplineEditorModules/SplineEditorSettings.cs)
- [SplineManipulator.cs](../MobileGameProject/Assets/Editor/SplineNetwork/SplineEditorModules/SplineManipulator.cs)
- [SplineMeshDrawer.cs](../MobileGameProject/Assets/Editor/SplineNetwork/SplineEditorModules/SplineMeshDrawer.cs)
- [SplineSelectionInfo.cs](../MobileGameProject/Assets/Editor/SplineNetwork/SplineEditorModules/SplineSelectionInfo.cs)
- [SplineSelector.cs](../MobileGameProject/Assets/Editor/SplineNetwork/SplineEditorModules/SplineSelector.cs)

**SplineNodePrefab modules**
- [SplineNodePrefabActions.cs](../MobileGameProject/Assets/Editor/SplineNetwork/SplineNodePrefabModules/SplineNodePrefabActions.cs)
- [SplineNodePrefabDrawer.cs](../MobileGameProject/Assets/Editor/SplineNetwork/SplineNodePrefabModules/SplineNodePrefabDrawer.cs)
- [SplineNodePrefabManipulator.cs](../MobileGameProject/Assets/Editor/SplineNetwork/SplineNodePrefabModules/SplineNodePrefabManipulator.cs)
- [SplineNodePrefabSelectionInfo.cs](../MobileGameProject/Assets/Editor/SplineNetwork/SplineNodePrefabModules/SplineNodePrefabSelectionInfo.cs)
- [SplineNodePrefabSelector.cs](../MobileGameProject/Assets/Editor/SplineNetwork/SplineNodePrefabModules/SplineNodePrefabSelector.cs)

**How it works:**  
The spline network editor is split into small modules created by `SplineEditor` and `SplineNodePrefabEditor`. Each module has its own job: selecting, drawing, manipulating or performing actions. This keeps the editor code organised and makes it easier to add or change behaviour without doing everything at once.

### How the Programming Works

1. **Core editors**  
`SplineEditor` and `SplineNodePrefabEditor` are custom editors. In `OnEnable`, they create the modules they need:
- `Drawer`
- `Selector`
- `Manipulator`
- `Actions`

https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/e36becb916fa5d8cc61f9a33bc7d303d327fd9e8/MobileGameProject/Assets/Editor/SplineNetwork/SplineEditor.cs#L29-L41

https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/e36becb916fa5d8cc61f9a33bc7d303d327fd9e8/MobileGameProject/Assets/Editor/SplineNetwork/SplineNodePrefabEditor.cs#L35-L44

On each scene and inspector update, they call the relevant module for the specific task.

https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/e36becb916fa5d8cc61f9a33bc7d303d327fd9e8/MobileGameProject/Assets/Editor/SplineNetwork/SplineEditor.cs#L52-L71

https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/e36becb916fa5d8cc61f9a33bc7d303d327fd9e8/MobileGameProject/Assets/Editor/SplineNetwork/SplineNodePrefabEditor.cs#L52-L66

2. **Selector**  
`SplineSelector` detects which node or segment is under the mouse and handles selection changes. It also tracks hover state so the drawer can highlight the element under the cursor.

https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/e36becb916fa5d8cc61f9a33bc7d303d327fd9e8/MobileGameProject/Assets/Editor/SplineNetwork/SplineEditorModules/SplineSelector.cs#L48-L97

`SplineNodePrefabSelector` works in the same way, but for the sockets on the node prefab. `UpdateSocketHover` tests each socket with `DistToCircle`, and `HandleSelectionInput` selects or toggles the hovered socket on click.

https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/e36becb916fa5d8cc61f9a33bc7d303d327fd9e8/MobileGameProject/Assets/Editor/SplineNetwork/SplineNodePrefabModules/SplineNodePrefabSelector.cs#L26-L42

https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/e36becb916fa5d8cc61f9a33bc7d303d327fd9e8/MobileGameProject/Assets/Editor/SplineNetwork/SplineNodePrefabModules/SplineNodePrefabSelector.cs#L44-L67

3. **Manipulator**  
`SplineManipulator` moves and rotates the selected node(s) using Unity's built-in Move and Rotate tools. Changes are applied to the spline data.

`HandleMovement` and `HandleRotation` decide whether to move the nodes, move the handles, or rotate a single node. They use `Handles.PositionHandle` and `Handles.RotationHandle`. The resulting delta is written back to the node's local position or rotation, or to the segment's handle offset. All changes are recorded using `Undo.RecordObject`.

https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/e36becb916fa5d8cc61f9a33bc7d303d327fd9e8/MobileGameProject/Assets/Editor/SplineNetwork/SplineEditorModules/SplineManipulator.cs#L25-L41

https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/e36becb916fa5d8cc61f9a33bc7d303d327fd9e8/MobileGameProject/Assets/Editor/SplineNetwork/SplineEditorModules/SplineManipulator.cs#L43-L111

`SplineNodePrefabManipulator` moves the selected sockets on the node prefab using Unity's Move tool.

`HandleMovement` shows a `Handles.PositionHandle` at the selection pivot. The delta is converted to local space and written back to each selected socket's `localPosition`. `RefreshPivot` calculates the pivot as the world position of a single socket or the average position of multiple sockets.

https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/e36becb916fa5d8cc61f9a33bc7d303d327fd9e8/MobileGameProject/Assets/Editor/SplineNetwork/SplineNodePrefabModules/SplineNodePrefabManipulator.cs#L26-L90

4. **Actions**  
`SplineActions` provides commands for editing the spline. These are triggered from the inspector or via shortcuts.

Main operations:
- `CreateNodeAt` adds a node at the world position based on the cursor location.

  https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/6557ec5b925153c7be38169da2198fb8124f12b1/MobileGameProject/Assets/Editor/SplineNetwork/SplineEditorModules/SplineActions.cs#L23-L34

- `DeleteSelectedNodes` removes the selected nodes.

  https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/6557ec5b925153c7be38169da2198fb8124f12b1/MobileGameProject/Assets/Editor/SplineNetwork/SplineEditorModules/SplineActions.cs#L36-L46

- `CreateSegmentBetweenSelected` adds a segment between two selected nodes.

  https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/6557ec5b925153c7be38169da2198fb8124f12b1/MobileGameProject/Assets/Editor/SplineNetwork/SplineEditorModules/SplineActions.cs#L48-L64

- `DeleteSegmentBetweenSelected` removes a segment between two selected nodes.

  https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/6557ec5b925153c7be38169da2198fb8124f12b1/MobileGameProject/Assets/Editor/SplineNetwork/SplineEditorModules/SplineActions.cs#L66-L81

- `ResetHandlesOnSelectedSegments` resets handle offsets.

  https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/6557ec5b925153c7be38169da2198fb8124f12b1/MobileGameProject/Assets/Editor/SplineNetwork/SplineEditorModules/SplineActions.cs#L93-L115

- `SmoothHandles` smooths handle offsets.

  https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/6557ec5b925153c7be38169da2198fb8124f12b1/MobileGameProject/Assets/Editor/SplineNetwork/SplineEditorModules/SplineActions.cs#L192-L217

- `DropSelectedNodesToSurface` raycasts downwards and moves nodes onto the surface below.

  https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/6557ec5b925153c7be38169da2198fb8124f12b1/MobileGameProject/Assets/Editor/SplineNetwork/SplineEditorModules/SplineActions.cs#L117-L138

- `CreateMeshObject` builds a combined mesh from the spline and creates a `GameObject` using it.

  https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/6557ec5b925153c7be38169da2198fb8124f12b1/MobileGameProject/Assets/Editor/SplineNetwork/SplineEditorModules/SplineActions.cs#L285-L306

- `Clear` removes all nodes and segments.

  https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/6557ec5b925153c7be38169da2198fb8124f12b1/MobileGameProject/Assets/Editor/SplineNetwork/SplineEditorModules/SplineActions.cs#L83-L91

`SplineNodePrefabActions` provides similar commands for sockets on a node prefab.

Main operations:
- `CreateNodeAt` adds a socket.

  https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/6557ec5b925153c7be38169da2198fb8124f12b1/MobileGameProject/Assets/Editor/SplineNetwork/SplineNodePrefabModules/SplineNodePrefabActions.cs#L74-L84

- `DeleteSelectedSockets` removes selected sockets.

  https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/6557ec5b925153c7be38169da2198fb8124f12b1/MobileGameProject/Assets/Editor/SplineNetwork/SplineNodePrefabModules/SplineNodePrefabActions.cs#L86-L97

- `ResetPivot` resets a socket’s local position and rotation to zero/identity and adjusts the mesh so it stays in place.

  https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/6557ec5b925153c7be38169da2198fb8124f12b1/MobileGameProject/Assets/Editor/SplineNetwork/SplineNodePrefabModules/SplineNodePrefabActions.cs#L19-L72

5. **Drawers**  
`SplineDrawer` draws the spline in the scene view, showing segments as lines or curves and handles as lines with square nodes on the ends. It reads the selector's hover and selection state so hovered nodes appear larger and in a different colour, while selected elements use the selected colour.

https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/213463ecd8931564eb709dd2dd2ccd5a674adfcc/MobileGameProject/Assets/Editor/SplineNetwork/SplineEditorModules/SplineDrawer.cs#L19-L128

`SplineMeshDrawer` draws the generated node and segment meshes in the scene using `Graphics.DrawMesh`. It rebuilds a segment mesh whenever the segment is dirty.

https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/213463ecd8931564eb709dd2dd2ccd5a674adfcc/MobileGameProject/Assets/Editor/SplineNetwork/SplineEditorModules/SplineMeshDrawer.cs#L18-L89

`SplineNodePrefabDrawer` draws the sockets of a node prefab as squares. Hovered and selected sockets are drawn in different colours and sizes based on the settings from `SplineEditorSettings`, using the same pattern as `SplineDrawer`.

https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/213463ecd8931564eb709dd2dd2ccd5a674adfcc/MobileGameProject/Assets/Editor/SplineNetwork/SplineNodePrefabModules/SplineNodePrefabDrawer.cs#L19-L50

6. **Abstract base classes**  
`AActions` provides shared input handling for both the spline and node prefab editors. It raycasts from the mouse click into the scene, with the option to snap the position to the grid, and calls the abstract `CreateNodeAt` method so the concrete class can create a node or socket.

https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/f2cd96cd6676b1b54e7d3f4c4d420e800bee7670/MobileGameProject/Assets/Editor/SplineNetwork/AbstractModules/AActions.cs#L8-L45

`ADrawer` provides shared drawing helpers. `DrawNodeSquare` draws a square in the scene view, and `DrawWithOcclusion` draws an element twice—once for when it is behind other geometry and once for when it is in front—to help with visibility in 3D space. A repaint request is also sent if the mouse moves or is dragged.

https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/f2cd96cd6676b1b54e7d3f4c4d420e800bee7670/MobileGameProject/Assets/Editor/SplineNetwork/AbstractModules/ADrawer.cs#L10-L51

7. **Mesh generation**  
`SplineMeshDrawer` checks which segments are dirty and calls `SplineSegmentMeshBuilder` to build a mesh for each segment from the spline data.

`CreateMeshObject` in `SplineActions` then calls `GenerateCombinedMesh` to merge the node and segment meshes into a single mesh. A new `GameObject` is created in the scene with a `MeshFilter`, `MeshRenderer` and `MeshCollider`, and the mesh is saved to the asset database.

https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/f2cd96cd6676b1b54e7d3f4c4d420e800bee7670/MobileGameProject/Assets/Editor/SplineNetwork/SplineEditorModules/SplineActions.cs#L285-L305

https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/874ef654f7ccdd9692c840cfc3212ba6bb82b813/MobileGameProject/Assets/Editor/SplineNetwork/SplineEditorModules/SplineMeshDrawer.cs#L91-L112

### Key Pull Requests

- [PR #11 – PB/spline network](https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/pull/11)

#### AI-Generated Code by Commit

Two commits in the pull request contain code that was initially generated by Grok and then altered, so this code should not be listed as user-created:

- [cf1a858](https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/commit/cf1a858) — Grok was used to generate the `EvaluateCubicBezier` math. The generated formula was kept and integrated into the spline evaluation.
- [a4c77ff](https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/commit/a4c77ff) — Grok was used to generate the first version of `RebuildSegmentMesh`. The generated code had issues with winding order (inside-out mesh) and UV orientation. These were fixed in later commits starting in [f1387dc](https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/commit/f1387dc) by reversing the segment direction and adjusting the mesh-building logic. The overall approach of building a mesh from the spline data was kept.