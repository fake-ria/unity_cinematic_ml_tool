using Unity.Cinemachine;
using UnityEditor;
using UnityEditor.Rendering;
using UnityEngine;

public partial class CinematicToolWindow
{
    partial void HandleSceneInput(Event e)
    {
        int controlID = GUIUtility.GetControlID(FocusType.Passive);
        if (e.type == EventType.MouseDown)
            HandleUtility.AddDefaultControl(controlID);
        if (e.type != EventType.MouseDown || e.button != 0 || e.alt) return;
        
        if(HandleUtility.nearestControl != controlID) return;
        
        GameObject picked = HandleUtility.PickGameObject(e.mousePosition, false);
        if (picked == null) return;
        HandleObjectSelection(picked);
        e.Use();
    }

    private void HandleObjectSelection(GameObject picked)
    {
        if (IsCamera(picked))
        {
            activeCamera = picked;
            selectionType = SelectionType.Camera;
            RequestCameraPlacement();
            Repaint();
            return;
        }

        GameObject subject = FindSubjectRoot(picked);
        if (subject == null) return;
        
        selectedSubject = subject;
        selectionType = SelectionType.Character;
        if (activeCamera == null) activeCamera = CreateWorkingCamera();
        if (selectedShot != null) RequestCameraPlacement();
        Repaint();
    }
    private static bool IsCamera(GameObject go) =>
        go.GetComponent<CinemachineCamera>() != null || go.GetComponent<Camera>() != null;

    private GameObject CreateWorkingCamera()
    {
        var go = new GameObject("CinematicWorkingCamera");
        Undo.RegisterCreatedObjectUndo(go, "Create Cinematic Working Camera");
        var cam = go.AddComponent<Camera>();
        cam.fieldOfView = 50f;
        cam.depth = -100;
        return go;
    }

    private static GameObject FindSubjectRoot(GameObject picked)
    {
        var marker = picked.GetComponentInParent<CinematicSubject>();
        if(marker!= null) return marker.gameObject;

        var animator = picked.GetComponentInParent<Animator>();
        if (animator!=null) return animator.gameObject;

        var controller = picked.GetComponentInParent<CharacterController>();
        if (controller != null) return controller.gameObject;
        
        for (Transform t = picked.transform; t !=null; t=t.parent)
            if(t.CompareTag("Player")) return t.gameObject;
        
        return null;
    }

    partial void DrawSelectionGizmos()
    {
        if(Event.current.type == EventType.Repaint) return;

        if (selectedSubject != null)
        {
            Bounds b = GetSubjectBounds(selectedSubject);
            Handles.color = new Color(1f, 0.84f, 0f, 0.6f);
            Handles.DrawWireCube(b.center, b.size * 1.05f);
            Handles.Label(b.center + Vector3.up * (b.extents.y + 0.3f), "Subject: " + selectedSubject.name, EditorStyles.boldLabel);
        }

        if (activeCamera != null)
        {
            Handles.color = new Color(0.2f, 0.6f, 1f, 0.9f);
            DrawFrustum(activeCamera.transform, GetCameraFov(), 16f / 9f);
        }
    }

    private float GetCameraFov()
    {
        var cm = activeCamera.GetComponent<CinemachineCamera>();
        if (cm != null) return cm.Lens.FieldOfView;
        var cam = activeCamera.GetComponent<Camera>();
        return cam != null ? cam.fieldOfView : currentPlacement.fieldOfView;
    }

    private static void DrawFrustum(Transform t, float fov, float aspect)
    {
        float h = Mathf.Tan(fov / 2f * Mathf.Deg2Rad);
        Vector3 c = t.position + t.forward;
        Vector3 up = t.up * h, right = t.right * h * aspect;
        Vector3 tl = c + up - right, tr = c + up + right;
        Vector3 br = c - up + right, bl = c - up - right;
        Handles.DrawLine(t.position, tl); Handles.DrawLine(t.position, tr);
        Handles.DrawLine(t.position, br); Handles.DrawLine(t.position, bl);
        Handles.DrawPolyLine(tl, tr, br, bl, tl);

    }
    
    private static Bounds GetSubjectBounds(GameObject obj)
    {
        var renderers = obj.GetComponentsInChildren<Renderer>();
        if (renderers.Length == 0)
        return new Bounds(obj.transform.position + Vector3.up, new Vector3(0.6f, 2f, 0.6f));
        Bounds b = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++) b.Encapsulate(renderers[i].bounds);
        for (int i = 1; i < renderers.Length; i++) b.Encapsulate(renderers[i].bounds);
        return b;
    }
}
