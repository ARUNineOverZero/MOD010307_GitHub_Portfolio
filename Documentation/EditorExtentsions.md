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
(Add a short explanation of the window and the scatter logic.)

## Utilities

**Purpose:**  
Shared editor helpers.

**Main script:**  
[EditorComponentUtility.cs](../MobileGameProject/Assets/Editor/Utilities/EditorComponentUtility.cs)

**How it works:**  
(Add a short explanation of what the utility provides.)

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

## Key Pull Requests

- [PR #11 – PB/spline network](https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/pull/11)
- [PR #12 – EditorComponentUtility](https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/pull/12)
- [PR #20 – Asset scatter](https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/pull/20)