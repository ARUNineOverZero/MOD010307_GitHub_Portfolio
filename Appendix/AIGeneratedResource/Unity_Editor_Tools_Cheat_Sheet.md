# GROK Generated Unity Editor Tools Cheat Sheet
## A Practical Guide to Building Interactive Custom Editor Tools

This guide covers the core tools and patterns used when building custom Unity Editor tools (scene tools, inspectors, gizmos, interactive handles, etc.).  
It is written for someone who knows basic C# and Unity scripting but has never written a custom editor before.

---

## 1. The Two Main Places You Draw in the Editor

| Location              | Method                  | When to Use                          | Interactive? | Notes |
|-----------------------|-------------------------|--------------------------------------|--------------|-------|
| **Scene View**        | `OnSceneGUI()`          | Custom tools, handles, selection     | Yes          | Best for tools |
| **Gizmos**            | `OnDrawGizmos()`        | Simple visualization (always visible)| No           | Non-interactive |
| **Inspector**         | `OnInspectorGUI()`      | Buttons, sliders, custom UI          | Yes (UI)     | Complements scene tools |

- Prefer **`OnSceneGUI`** for anything the user should click or drag.
- Use **`OnDrawGizmos`** only for simple always-on visualization.

---

## 2. Creating a Custom Editor

```csharp
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(MyComponent))]
public class MyComponentEditor : Editor
{
    private MyComponent _target;

    private void OnEnable()
    {
        _target = (MyComponent)target;
        // Subscribe to events, initialize things
        Undo.undoRedoPerformed += OnUndoRedo;
    }

    private void OnDisable()
    {
        // Clean up
        Undo.undoRedoPerformed -= OnUndoRedo;
        Tools.hidden = false;   // Always restore tools when leaving
    }

    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();   // Optional: show the normal inspector

        if (GUILayout.Button("Do Something", GUILayout.Height(30)))
        {
            // Button logic
        }
    }

    private void OnSceneGUI()
    {
        // All your interactive scene drawing and input goes here
        Event e = Event.current;
        // ...
    }

    private void OnUndoRedo()
    {
        SceneView.RepaintAll();
    }
}
```

---

## 3. Scene View Basics

```csharp
// Get the current Scene View camera
Camera cam = SceneView.currentDrawingSceneView?.camera;

// Force the Scene View to redraw
SceneView.RepaintAll();

// Hide the normal Unity transform tools while your tool is active
Tools.hidden = true;   // set false when done

// Check which tool is currently selected (Move, Rotate, Scale, etc.)
if (Tools.current == Tool.Move) { ... }

// Pivot rotation mode (Global vs Local)
if (Tools.pivotRotation == PivotRotation.Local) { ... }
```

---

## 4. Handles – Drawing & Interaction

Handles are the main way to draw and interact in the Scene View.

### Drawing

```csharp
// Lines
Handles.color = Color.yellow;
Handles.DrawLine(start, end);

// Polyline (curves, paths)
Handles.DrawPolyLine(pointsArray);

// Solid square / rectangle (camera-facing)
Vector3[] verts = new Vector3[4] { ... };
Handles.DrawSolidRectangleWithOutline(verts, fillColor, outlineColor);

// Circles, discs, etc.
Handles.DrawWireDisc(center, normal, radius);
```

### Occlusion (draw behind objects faded)

```csharp
var prevZTest = Handles.zTest;

Handles.zTest = CompareFunction.Greater;     // draw behind
Handles.color = fadedColor;
DrawSomething();

Handles.zTest = CompareFunction.LessEqual;   // draw in front
Handles.color = normalColor;
DrawSomething();

Handles.zTest = prevZTest;
```

### Interactive Handles

```csharp
// Position handle (the usual move arrows)
Vector3 newPos = Handles.PositionHandle(currentPos, rotation);
if (newPos != currentPos)
{
    Undo.RecordObject(target, "Move Point");
    // apply change
    EditorUtility.SetDirty(target);
}

// Rotation handle
Quaternion newRot = Handles.RotationHandle(currentRot, position);

// Free move handle (no arrows, just a point)
Vector3 newPos = Handles.FreeMoveHandle(currentPos, size, Vector3.zero, Handles.SphereHandleCap);
```

### Useful Handle Utilities

```csharp
// Size that stays constant on screen (gets bigger when far from camera)
float handleSize = HandleUtility.GetHandleSize(worldPosition);

// Distance from mouse to a circle (for hover detection)
float pixelDistance = HandleUtility.DistanceToCircle(worldPosition, radius);
if (pixelDistance < 10f)   // mouse is close → hovered
{
    // highlight
}
```

---

## 5. Gizmos (Simple Visualization)

```csharp
// In a MonoBehaviour (not in the Editor class)
private void OnDrawGizmos()
{
    Gizmos.color = Color.red;
    Gizmos.DrawWireSphere(transform.position, 1f);
    Gizmos.DrawLine(start, end);
}

private void OnDrawGizmosSelected()
{
    // Only when the object is selected
    Gizmos.color = Color.green;
    Gizmos.DrawWireCube(center, size);
}
```

---

## 6. Mouse & Keyboard Input

```csharp
private void OnSceneGUI()
{
    Event e = Event.current;

    // Left mouse button clicked
    if (e.type == EventType.MouseDown && e.button == 0)
    {
        // Do something
        e.Use();   // Important: consume the event so Unity doesn't also select objects
    }

    // Mouse moved (for hover effects)
    if (e.type == EventType.MouseMove || e.type == EventType.MouseDrag)
    {
        SceneView.RepaintAll();
    }

    // Check modifiers
    if (e.shift) { /* additive selection */ }
    if (e.control || e.command) { /* alternative action */ }
}
```

---

## 7. Undo / Redo Support

Always support Undo when changing data:

```csharp
Undo.RecordObject(myObject, "Descriptive Action Name");
// ... make your changes ...
EditorUtility.SetDirty(myObject);

// Or for multiple objects
Undo.RecordObjects(objectsArray, "Move Multiple");
```

Listen for undo/redo to refresh your UI:

```csharp
Undo.undoRedoPerformed += OnUndoRedo;
```

---

## 8. Inspector UI Elements

```csharp
// Buttons
if (GUILayout.Button("Create New Point", GUILayout.Height(28)))
{
    // action
}

// Colored buttons
GUI.backgroundColor = Color.green;
if (GUILayout.Button("Start Editing")) { ... }
GUI.backgroundColor = Color.white;

// Labels and spacing
EditorGUILayout.LabelField("Settings", EditorStyles.boldLabel);
EditorGUILayout.Space(8);

// Help boxes
EditorGUILayout.HelpBox("Hold Shift to add points.", MessageType.Info);
```

---

## 9. Snapping to Grid

```csharp
if (EditorSnapSettings.snapEnabled && EditorSnapSettings.gridSnapEnabled)
{
    worldPosition = Snapping.Snap(worldPosition, EditorSnapSettings.gridSize);
}
```

---

## 10. Keyboard Shortcuts

```csharp
using UnityEditor.ShortcutManagement;

[Shortcut("My Tool/Delete Selected", KeyCode.Delete)]
private static void DeleteShortcut()
{
    // your logic
}

[ClutchShortcut("My Tool/Create Mode", KeyCode.C)]
private static void CreateClutch(ShortcutArguments args)
{
    bool isHeld = args.stage == ShortcutStage.Begin;
    // enter/exit create mode
}
```

---

## 11. Common Patterns for Interactive Tools

### Hover Detection
```csharp
float size = HandleUtility.GetHandleSize(pos) * 0.1f;
if (HandleUtility.DistanceToCircle(pos, size) < 8f)
{
    // mouse is hovering this point
}
```

### Creating Objects by Clicking in the Scene
```csharp
if (e.type == EventType.MouseDown && e.button == 0)
{
    Ray ray = HandleUtility.GUIPointToWorldRay(e.mousePosition);
    if (Physics.Raycast(ray, out RaycastHit hit))
    {
        Vector3 spawnPos = hit.point;
        // optionally snap
        // create your object / point at spawnPos
        e.Use();
    }
}
```

### Multi-Selection Pivot
Calculate the average position of selected points and draw one `PositionHandle` there. Apply the same delta to all selected points.

---

## 12. Recommended Structure for a Tool

1. **CustomEditor** class → entry point
2. **Drawer** class → only draws things (Handles / Gizmos)
3. **Selector** class → hover + selection logic
4. **Manipulator** class → PositionHandle / RotationHandle logic
5. **Actions** class → create, delete, reset, etc.

This keeps the code clean as the tool grows.

---

## Quick Reference – Most Used Methods

| Need                     | Method |
|--------------------------|--------|
| Draw a line              | `Handles.DrawLine` |
| Draw a curve             | `Handles.DrawPolyLine` |
| Draw a point/square      | `Handles.DrawSolidRectangleWithOutline` |
| Move handle              | `Handles.PositionHandle` |
| Rotate handle            | `Handles.RotationHandle` |
| Screen-constant size     | `HandleUtility.GetHandleSize` |
| Mouse near a point?      | `HandleUtility.DistanceToCircle` |
| Force redraw             | `SceneView.RepaintAll` |
| Hide transform tools     | `Tools.hidden = true` |
| Support Undo             | `Undo.RecordObject` |
| Button in inspector      | `GUILayout.Button` |
| Consume mouse click      | `e.Use()` |

---

**Tip:** Start small. Make one point that you can select and move with `Handles.PositionHandle`. Then add drawing, then multi-selection, then creation by click. Each of the pieces above can be added one at a time.
