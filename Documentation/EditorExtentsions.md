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
(Add a short explanation of what the utility provides.)

### How the Programming Works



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
(Add a short explanation of the modular editor structure — e.g. selectors, manipulators, drawers, and how they work together.)

### How the Programming Works



### Key Pull Requests

- [PR #11 – PB/spline network](https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/pull/11)