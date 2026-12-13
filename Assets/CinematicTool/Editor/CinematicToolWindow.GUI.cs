using UnityEngine;
using UnityEditor;

public partial class CinematicToolWindow
{
    private Vector2 shotScroll;

    private void OnGUI()
    {
        DrawToolBar();
        windowScroll = EditorGUILayout.BeginScrollView(windowScroll);
        EditorGUILayout.Space(6);

        if (!toolActive)
        {
            EditorGUILayout.HelpBox(
                "Activate the tool, then click a character in the Scne View.",
                MessageType.Info);
        }
        else
        {
            DrawSelectionPanel();
            EditorGUILayout.Space(4);
            DrawShotPicker();

            if (selectedSubject != null && selectedShot != null && activeCamera != null)
            {
                EditorGUILayout.Space(4); DrawEditingPanel();
                EditorGUILayout.Space(4); DrawCameraPreview();
                EditorGUILayout.Space(4); DrawRigSpawner();
                EditorGUILayout.Space(4); DrawTrainingPanel();
                EditorGUILayout.Space(4); DrawMLPanel();
            }

        }
        EditorGUILayout.EndScrollView();

    }

    private void DrawToolBar()
    {
        using (new EditorGUILayout.HorizontalScope(EditorStyles.toolbar))
        {
            Color prev = GUI.backgroundColor;
            GUI.backgroundColor = toolActive ? new Color(0.3f, 0.9f, 0.3f) : Color.white;
            // Toggle RETURNS the new state: assign it, never flip it yourself.
            bool next = GUILayout.Toggle(toolActive,
                toolActive ? "Tool ACTIVE" : "Activate Tool",
                EditorStyles.toolbarButton, GUILayout.Width(110));
            GUI.backgroundColor = prev;

            if (next != toolActive)
            {
                toolActive = next;
                SceneView.RepaintAll();
            }
            GUILayout.FlexibleSpace();
            if (GUILayout.Button("Reset", EditorStyles.toolbarButton)) ResetTool();
        }
    }

    private void DrawSelectionPanel()
    {
        EditorGUILayout.LabelField("Selection", EditorStyles.boldLabel);
        using (new EditorGUI.DisabledScope(true))
        {
            EditorGUILayout.ObjectField("Subject", selectedSubject, typeof(GameObject), true);
            EditorGUILayout.ObjectField("Camera", activeCamera, typeof(GameObject), true);
        }

        if (GUILayout.Button("Use Camera Selected in Hierarchy"))
        {
            GameObject go = Selection.activeGameObject;
            if (go != null && IsCamera(go))
            {
                activeCamera = go;
                selectionType = SelectionType.Camera;
                RequestCameraPlacement();
            }
            else
            {
                ShowNotification((new GUIContent("Select a Camera or CinemachineCamera first")));
            }
        }

        if (selectedSubject == null)
            EditorGUILayout.HelpBox("Click a character in the Scene View", MessageType.Warning);
    }

    private void DrawShotPicker()
    {
        using (new EditorGUILayout.HorizontalScope())
        {
            EditorGUILayout.LabelField("Shot Type", EditorStyles.boldLabel);
            if (GUILayout.Button("Refresh", GUILayout.Width(70))) LoadShotDefinitions();
        }
        if (allShots.Length == 0)
        {
            EditorGUILayout.HelpBox(
                "No ShotDefinition assets found. Create them in Assets/CinematicTool/Data/.",
                MessageType.Warning);
            return;
        }
        shotScroll = EditorGUILayout.BeginScrollView(shotScroll, GUILayout.MaxHeight(160));
        foreach (ShotDefinition shot in allShots)
        {
            Color prev = GUI.backgroundColor;
            if (shot == selectedShot) GUI.backgroundColor = new Color(0.4f, 0.6f, 1f);
            if (GUILayout.Button(shot.shotName))
            {
                selectedShot = shot;
                RequestCameraPlacement();
            }
            GUI.backgroundColor = prev;
        }
        EditorGUILayout.EndScrollView();
    
    }

    private void ResetTool()
    {
        selectedSubject = null;
        activeCamera = null;
        selectedShot = null;
        selectionType = SelectionType.None;
        currentPlacement = default;
        ReleasePreview();
        SceneView.RepaintAll();
        Repaint();
    }
}
