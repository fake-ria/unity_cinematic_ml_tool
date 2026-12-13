using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

// Phase 3: the window shell. Later phases add more files to this same
// "partial" class, so each phase lives in its own file.
public partial class CinematicToolWindow : EditorWindow
{
    // Selection state ([SerializeField] survives script recompiles)
    [SerializeField] private GameObject selectedSubject;
    [SerializeField] private GameObject activeCamera;
    [SerializeField] private SelectionType selectionType = SelectionType.None;

    // Shot state
    [SerializeField] private ShotDefinition selectedShot;
    [SerializeField] private CameraTransform currentPlacement;
    private ShotDefinition[] allShots = new ShotDefinition[0];

    // Tool toggle. internal so the shortcut class can read it.
    [SerializeField] internal bool toolActive;

    private Vector2 windowScroll;

    [MenuItem("Tools/Cinematic ML Tool")]
    public static void ShowWindow()
    {
        var window = GetWindow<CinematicToolWindow>("Cinematic Tool");
        window.minSize = new Vector2(300, 520);
        window.Show();
    }

    private void OnEnable()
    {
        SceneView.duringSceneGui += OnSceneGUI;
        LoadShotDefinitions();
        InitMLModel();
    }

    private void OnDisable()
    {
        SceneView.duringSceneGui -= OnSceneGUI;
        ShutdownMLModel();
        ReleasePreview();
    }

    // Unity calls this when assets change, so new shot presets appear at once.
    private void OnProjectChange()
    {
        LoadShotDefinitions();
        Repaint();
    }

    private void LoadShotDefinitions()
    {
        var list = new List<ShotDefinition>();
        foreach (string guid in AssetDatabase.FindAssets("t:ShotDefinition"))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            var shot = AssetDatabase.LoadAssetAtPath<ShotDefinition>(path);
            if (shot != null) list.Add(shot);
        }
        list.Sort((a, b) => a.shotId.CompareTo(b.shotId));
        allShots = list.ToArray();
    }

    private void OnSceneGUI(SceneView sceneView)
    {
        if (!toolActive) return;
        HandleSceneInput(Event.current);
        DrawSelectionGizmos();
        DrawCameraHandles();
    }

    // Called by the Alt+L shortcut. Does nothing until Phase 9 exists.
    internal void ConfirmAndLog() => LogPlacementHook();

    // Hooks that later phases fill in. A partial method with no body
    // anywhere compiles to nothing, so the project builds after EVERY phase.
    partial void HandleSceneInput(Event e);                   // Phase 4
    partial void DrawSelectionGizmos();                       // Phase 4
    partial void RequestCameraPlacement();                    // Phase 6
    partial void DrawEditingPanel();                          // Phase 7
    partial void DrawCameraHandles();                         // Phase 7
    partial void DrawCameraPreview();                         // Phase 7
    partial void ReleasePreview();                            // Phase 7
    partial void DrawRigSpawner();                            // Phase 8
    partial void DrawTrainingPanel();                         // Phase 9
    partial void LogPlacementHook();                          // Phase 9
    partial void InitMLModel();                               // Phase 11
    partial void ShutdownMLModel();                           // Phase 11
    partial void RefineWithML(ref CameraTransform placement); // Phase 11
    partial void DrawMLPanel();                               // Phase 11
}