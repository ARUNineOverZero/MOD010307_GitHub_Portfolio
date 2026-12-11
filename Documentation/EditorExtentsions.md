# Editor Extensions

Editor-only tools used to accelerate content creation and scene setup. These are not part of the runtime framework but support development of the microgames and shared systems.

Grok was used for research when creating the editor tools, starting with an editor extension cheat sheet that was originally used to help build the Spline Network.

[Grok Generated Editor Cheat Sheet](./../Appendix/AIGeneratedResource/GrokDocumentationConversation.md)

## Asset Scatter

**Purpose:**  
Places multiple instances of a prefab in the scene from a set start location. Each instance can attempt to spawn another, but if the new instance would be too close to an existing one it retries a limited number of times before giving up.

**Main script:**  
[AssetScatterWindow.cs](../MobileGameProject/Assets/Editor/AssetScatter/AssetScatterWindow.cs)

**How it works:**  
The window lets you define a list of prefabs with a radius and weight. Scattering starts from the a transforms position and `Instantiates` instances of the prefab out from the original position. Each placed prefab can attempt to spawn children around it. If a new object would be too close to an already existing object, or the raycast downwards fails either because it collides with nothing or an object with the ignored layer. The attempt is retried a set number of times before the branch gives up. Placements are grouped into one undo.

Asset Scatter window configured with tree assets.  
![001](./../Evidence/Media/AssetScatter/Images/001.png)

Drag Racer track highlighted to show the area that should be avoided.  
![002](./../Evidence/Media/AssetScatter/Images/002.png)

Inspector showing the road set to the “Ignored Raycast” layer so trees are not placed on it.  
![003](./../Evidence/Media/AssetScatter/Images/003.png)

Resulting trees placed around the track, avoiding the road.  
![004](./../Evidence/Media/AssetScatter/Images/004.png)

### How the Programming Works

1. **Scatter**
`Scatter()` starts by placing the first object at the start position in relation to the transform parent. It then uses a list of active points. For each of the point it tries to spawn a child around it to `maxChildrenPerTreee`. Each child will try to call `TryPlace`. If it fails to place a child after `triesPerPoint` attempts, it moves to the next point.

https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/aafb60995cf4bcde6eb4379db6d52425ec824a9f/MobileGameProject/Assets/Editor/AssetScatter/AssetScatterWindow.cs#L117-L183

2. **TryPlace**
`TryPlace` raycasts in the downward direction from the canidate position. The placement is rejected if the ray hits nothing or hits an object on the ignore layer. it also rejects the position if the new object wouild be closes than the combined radius of itself plus the existing prefab. On success it instantiates the prefab, registers an undo and randomies the Y rotation.

https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/aafb60995cf4bcde6eb4379db6d52425ec824a9f/MobileGameProject/Assets/Editor/AssetScatter/AssetScatterWindow.cs#L202-L234

3. **PickWeightedAsset**
`PickWeighedAsset` selects which prefab to place next, based on a the `weight` firled higher `weights` are more likely to be chosen

https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/aafb60995cf4bcde6eb4379db6d52425ec824a9f/MobileGameProject/Assets/Editor/AssetScatter/AssetScatterWindow.cs#L185-L200

### Key Pull Requests

- [PR #20 – Asset scatter](https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/pull/20)

## Utilities

**Purpose:**  
Shared editor helpers.

**Main script:**  
[EditorComponentUtility.cs](../MobileGameProject/Assets/Editor/Utilities/EditorComponentUtility.cs)

**How it works:**  
Provides a reusable pupup that lists prefabs which contain a given component type. The popup can be filtered with a `Predicate` and includes a "none" option. Results are cached and stored alphabetically.



### How the Programming Works

`DrawComponentsPopup<T>` searches the project for prefabs that have a component of type `T`. It builds a list of display names and shows them in an `EditorGUILayout.Popup`. The selected component is returned. An optional `Predicate<T>` can be passed to exclude some results.

https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/e36becb916fa5d8cc61f9a33bc7d303d327fd9e8/MobileGameProject/Assets/Editor/Utilities/EditorComponentUtility.cs#L27-L48

This was first used to select `SplineNodePrefab` assets in the spline network editor.

On the `Spline` script while in edit mode and a node has been selected you are able to select a node prefab using this ComponentUtility.
![001](./../Evidence/Media/EditorUtility/Images/001.png)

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
The pline network editor is split into small modules that are created by the `SplineEditor` and `SplineNodePrefabEditor`. Each module has a its own job, selecting, drawing, manipulating, or performing actions. This keeps the editor code organised and makes it easier to add or change behaviour without doing everything at once.

### How the Programming Works

1. **Core editors**  
`SplineEditor` and `SplineNodePrefabEditor` are custom editors. In `OnEnable` they create the models they need: 
- `Drawer` 
- `Selector` 
- `Manipulator` 
- `Actions` 

https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/e36becb916fa5d8cc61f9a33bc7d303d327fd9e8/MobileGameProject/Assets/Editor/SplineNetwork/SplineEditor.cs#L17-L22

https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/e36becb916fa5d8cc61f9a33bc7d303d327fd9e8/MobileGameProject/Assets/Editor/SplineNetwork/SplineNodePrefabEditor.cs#L22-L27

On each scene and inspector update they call the relevant module for the specific task 

https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/e36becb916fa5d8cc61f9a33bc7d303d327fd9e8/MobileGameProject/Assets/Editor/SplineNetwork/SplineEditor.cs#L52-L71

https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/e36becb916fa5d8cc61f9a33bc7d303d327fd9e8/MobileGameProject/Assets/Editor/SplineNetwork/SplineNodePrefabEditor.cs#L52-L66

2. **Selector**  
`SplineSelector` detects which node or segment is under the mouse and handles selection changes. It also tracks hover state so the drawer can highlight the element under the cursor.

https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/e36becb916fa5d8cc61f9a33bc7d303d327fd9e8/MobileGameProject/Assets/Editor/SplineNetwork/SplineEditorModules/SplineSelector.cs#L48-L97

`SplineNodePrefabSelector` works in the same way but for the sockets on the node prefab.
`UpdateSocketHover` tests each socket with `DistToCircle`.
`HandleSelectionInput` selects or toggles the hovered socket on click.

https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/e36becb916fa5d8cc61f9a33bc7d303d327fd9e8/MobileGameProject/Assets/Editor/SplineNetwork/SplineNodePrefabModules/SplineNodePrefabSelector.cs#L26-L42

https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/e36becb916fa5d8cc61f9a33bc7d303d327fd9e8/MobileGameProject/Assets/Editor/SplineNetwork/SplineNodePrefabModules/SplineNodePrefabSelector.cs#L44-L67

3. **Manipulator**  
`SplineManipulator` moves and rotates the selected node(s) using Unity's built-in Move and rotate tools. Changes are applied to the spline data.

`HandleMovement` and `HandleRotation` decide to move the nodes, move the handles or rotate a single node. The use `Handle.PositionHandle` and `Handles.RotationHandle`. the resulting delta is a written back to the nodes local position or rotation or to the segment's handle offset. Allchanges are recorded using `Undo.RecordObject`.

https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/e36becb916fa5d8cc61f9a33bc7d303d327fd9e8/MobileGameProject/Assets/Editor/SplineNetwork/SplineEditorModules/SplineManipulator.cs#L25-L41

https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/e36becb916fa5d8cc61f9a33bc7d303d327fd9e8/MobileGameProject/Assets/Editor/SplineNetwork/SplineEditorModules/SplineManipulator.cs#L43-L111

`SplineNodePrefabManipulator` moves the selected sockets on the node prefab using Unity's Move Tool.

`HandleMovement` shose a `Handles.PositionHandle` at the selection pivot. The selta is converted to local space and writen back to each selected socket;s `localPosition`. `RefreshPibot` calculates the pivot as the world position of a single socket or average position of multiple sockets.

https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/e36becb916fa5d8cc61f9a33bc7d303d327fd9e8/MobileGameProject/Assets/Editor/SplineNetwork/SplineNodePrefabModules/SplineNodePrefabManipulator.cs#L26-L90

4. **Actions**  
`SplineActions` provides commands for the editing of the spline. These are triggered from the inspector or shortcuts.

Main Operations:
- `CreateNodeAt` adds a node at the world position based on the cursor location 
  
  https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/6557ec5b925153c7be38169da2198fb8124f12b1/MobileGameProject/Assets/Editor/SplineNetwork/SplineEditorModules/SplineActions.cs#L23-L34

- `DeleteSelectedNodes` removes the selected nodes 
  
  https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/6557ec5b925153c7be38169da2198fb8124f12b1/MobileGameProject/Assets/Editor/SplineNetwork/SplineEditorModules/SplineActions.cs#L36-L46

- `CreateSegmentBetweenSelected` adds a segment between two selected nodes
  
  https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/6557ec5b925153c7be38169da2198fb8124f12b1/MobileGameProject/Assets/Editor/SplineNetwork/SplineEditorModules/SplineActions.cs#L48-L64

- `DeleteSegmentBetweenSelected`  removes a segment between two selected nodes
  
  https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/6557ec5b925153c7be38169da2198fb8124f12b1/MobileGameProject/Assets/Editor/SplineNetwork/SplineEditorModules/SplineActions.cs#L66-L81

- `ResetHandles` resets handle offsets
  
  https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/6557ec5b925153c7be38169da2198fb8124f12b1/MobileGameProject/Assets/Editor/SplineNetwork/SplineEditorModules/SplineActions.cs#L93-L115

- `SmoothHandles` smooths handle offsets
  
  https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/6557ec5b925153c7be38169da2198fb8124f12b1/MobileGameProject/Assets/Editor/SplineNetwork/SplineEditorModules/SplineActions.cs#L192-L217

- `DropSelectedNodesToSurface` raycasts downward and moves nodes onto the surface below
  
  https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/6557ec5b925153c7be38169da2198fb8124f12b1/MobileGameProject/Assets/Editor/SplineNetwork/SplineEditorModules/SplineActions.cs#L117-L138

- `CreateMeshObject` builds a combined mesh from the spline and creates a gameobject using it
  
  https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/6557ec5b925153c7be38169da2198fb8124f12b1/MobileGameProject/Assets/Editor/SplineNetwork/SplineEditorModules/SplineActions.cs#L285-L306

- `Clear` remopves all nodes and segments
  
  https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/6557ec5b925153c7be38169da2198fb8124f12b1/MobileGameProject/Assets/Editor/SplineNetwork/SplineEditorModules/SplineActions.cs#L83-L91

`SplineNodePrefabActions` provides the simular commands for sockets on a node prefab

Main Operations:
- `CreateNodeAt` adds a socket
  
  https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/6557ec5b925153c7be38169da2198fb8124f12b1/MobileGameProject/Assets/Editor/SplineNetwork/SplineNodePrefabModules/SplineNodePrefabActions.cs#L74-L84

- `DeleteSelectedSockets` removes selected sockets
  
  https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/6557ec5b925153c7be38169da2198fb8124f12b1/MobileGameProject/Assets/Editor/SplineNetwork/SplineNodePrefabModules/SplineNodePrefabActions.cs#L86-L97

- `ResetPivot` resets a socket’s local position and rotation to zero/identity and adjusts the mesh so it stays in place
  
  https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/6557ec5b925153c7be38169da2198fb8124f12b1/MobileGameProject/Assets/Editor/SplineNetwork/SplineNodePrefabModules/SplineNodePrefabActions.cs#L19-L72

5. **Drawers**  
`SplineDrawer` draws the spline in the scene view, segments as lines or curves, and handles as as lines with square nodes on the end. It reads the selector's hover and selection state so nodes where the cursor is hovering over are larger and a different colour, where selected elements use the selected colour.

https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/213463ecd8931564eb709dd2dd2ccd5a674adfcc/MobileGameProject/Assets/Editor/SplineNetwork/SplineEditorModules/SplineDrawer.cs#L19-L128

`SplineMeshDrawer` draws the generate node and segment meshes in the scene using `Graphics.DrawMesh`. It rebuilds a segment mesh when the segment is dirty.

https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/213463ecd8931564eb709dd2dd2ccd5a674adfcc/MobileGameProject/Assets/Editor/SplineNetwork/SplineEditorModules/SplineMeshDrawer.cs#L18-L89

`SplineNodePrefabDrawer` draws the sockets of a node prefab as squares. Hovered and selected sockets are drawn if different colours and sizes based on the settings from `SplineEditorSettings`, using the same pattern as the spline drawer

https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/213463ecd8931564eb709dd2dd2ccd5a674adfcc/MobileGameProject/Assets/Editor/SplineNetwork/SplineNodePrefabModules/SplineNodePrefabDrawer.cs#L19-L50

6. **Abstract base classes**  
`AActions` provides a shared input handling for both the spline and node prefab editor. It racasts from the mouse click into the scene, with the option to snap the position to the grid which calls the abstract `CreateNodeAt` method so the concrete class can create a node or socket.

https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/f2cd96cd6676b1b54e7d3f4c4d420e800bee7670/MobileGameProject/Assets/Editor/SplineNetwork/AbstractModules/AActions.cs#L8-L45

`Adrawer` provides a shared drawing helper. `DrawNodeSquare` draws a square in the scene view and `DrawWithOcclusion` draws an element twice, once for when its behind other geometry and once for when its infront to help with viewing it in a 3D space. A repaint request is also sent if the mouse moves or is dragged.

https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/f2cd96cd6676b1b54e7d3f4c4d420e800bee7670/MobileGameProject/Assets/Editor/SplineNetwork/AbstractModules/ADrawer.cs#L10-L51

7. **Mesh generation**
`SplineMeshDrawer` check which segments are dirty and calls `SplineSegmentMeshBuilder` to build a mesh for each segement from the spline data.

`CreateMeshObject` in `SplineActions` then uses `CreateMeshObject` to merge the node and segment meshes into a single mesh. A new `GameObject` is created with a `MeshFilter`, `MeshRenderer`, and `MeshCollider` to create an object in the scene and saves it to the asset database.

https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/f2cd96cd6676b1b54e7d3f4c4d420e800bee7670/MobileGameProject/Assets/Editor/SplineNetwork/SplineEditorModules/SplineActions.cs#L285-L305

https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/874ef654f7ccdd9692c840cfc3212ba6bb82b813/MobileGameProject/Assets/Editor/SplineNetwork/SplineEditorModules/SplineMeshDrawer.cs#L91-L112

### Key Pull Requests

- [PR #11 – PB/spline network](https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/pull/11)

#### AI Generated Code by Commit 

Two commits in the pull request contain code that was initially generated by Grok and then altered, but the code should not be put as user created:

- [cf1a858](https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/commit/cf1a858)
- [cf1a858](https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/commit/cf1a858) — Grok was used to generate the `EvaluateCubicBezier` math. The generated formula was kept and integrated into the spline evaluation.
- [a4c77ff](https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/commit/a4c77ff) — Grok was used to generate the first version of `RebuildSegmentMesh`. The generated code had issues with winding order (inside-out mesh) and UV orientation. These were fixed in later commits started in [f1387dc](https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/commit/f1387dc) by reversing the segment direction and adjusting the mesh building logic. The overall approach of building a mesh from the spline data was kept.