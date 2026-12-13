using Unity.Cinemachine;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using CameraEditorUtils = UnityEditor.Rendering.CameraEditorUtils;

public partial class CinematicToolWindow
{
    private RenderTexture previewRT;
    private const int PreviewHeight = 140;

    partial void DrawEditingPanel()
    {
        EditorGUILayout.LabelField("Adjust Camera", EditorStyles.boldLabel);

        EditorGUI.BeginChangeCheck();

        float dist = EditorGUILayout.Slider("Distance", currentPlacement.distance, 0.5f, 20f);
        float height = EditorGUILayout.Slider("Height", currentPlacement.heightOffset, 0f, 5f);
        float orbit = EditorGUILayout.Slider("Orbit Angel", currentPlacement.orbitAngle, -180f, 180f);
        float fov = EditorGUILayout.Slider("Field of View", currentPlacement.fieldOfView, 10f, 120f);
        float dutch = EditorGUILayout.Slider("Dutch Tilt", currentPlacement.dutchTilt, -45f, 45f);

        if (EditorGUI.EndChangeCheck())
        {
            bool framingChanged = dist != currentPlacement.distance || height != currentPlacement.heightOffset ||
                                  orbit != currentPlacement.orbitAngle;
            if (framingChanged)
            {
                currentPlacement = ComputePlacement(selectedSubject.transform, dist, height, orbit, fov, dutch);
            }
            else
            {
                currentPlacement.fieldOfView = fov;
                currentPlacement.dutchTilt = dutch;
            }
            ApplyCameraPlacement(currentPlacement);
        }

        using (new EditorGUI.DisabledScope(true))
            EditorGUILayout.Vector3Field("Position", currentPlacement.position);
        
        if(GUILayout.Button("Reset to Preset")) RequestCameraPlacement();
    }

    partial void DrawCameraHandles()
    {
        if (activeCamera == null) return;
        Transform t = activeCamera.transform;
        bool isCinemachine = activeCamera.GetComponent<CinemachineCamera>() != null;

        EditorGUI.BeginChangeCheck();
        Vector3 newPos = t.position;
        Quaternion newRot = t.rotation;

        if (Tools.current == Tool.Rotate)
            newRot = Handles.RotationHandle(t.rotation, t.position);
        else
            newPos = Handles.PositionHandle(t.position, t.rotation);

        if (EditorGUI.EndChangeCheck())
        {
            Undo.RecordObject(t, "Drag Cinematic Camera");
            t.SetPositionAndRotation(newPos, newRot);

            currentPlacement.position = newPos;
            currentPlacement.rotation = isCinemachine
                ? newRot
                : newRot * Quaternion.Inverse(
                    Quaternion.AngleAxis(currentPlacement.dutchTilt, Vector3.forward));
            Repaint();
        }
    }

    partial void DrawCameraPreview()
    {
        Camera cam = GetPreviewCamera();
        if (cam == null) return;
        
        EditorGUILayout.LabelField("Preview", EditorStyles.boldLabel);
        Rect rect = GUILayoutUtility.GetRect(100, PreviewHeight, GUILayout.ExpandWidth(true));
        if(Event.current.type != EventType.Repaint) return;

        int w = Mathf.RoundToInt(PreviewHeight * 16f / 9f);
        if (previewRT == null || previewRT.width != w || previewRT.height != PreviewHeight)
        {
            ReleasePreview();
            previewRT = new RenderTexture(w, PreviewHeight, 24) { hideFlags = HideFlags.HideAndDontSave };
        }
        
        var request = new RenderPipeline.StandardRequest { destination = previewRT };
        if (GraphicsSettings.currentRenderPipeline != null &&
            RenderPipeline.SupportsRenderRequest(cam, request))
        {
            RenderPipeline.SubmitRenderRequest(cam, request);
        }
        else
        {
            RenderTexture previous = cam.targetTexture;
            cam.targetTexture = previewRT;
            cam.Render();
            cam.targetTexture = previous;
        }
        GUI.DrawTexture(rect, previewRT, ScaleMode.ScaleToFit);
    }

    private Camera GetPreviewCamera()
    {
        if(activeCamera == null) return null;
        var cam = activeCamera.GetComponent<Camera>();
        if (cam != null) return cam;
        var brain = Object.FindAnyObjectByType<CinemachineBrain>();
        return brain != null ? brain.OutputCamera : null;
    }

    partial void ReleasePreview()
    {
        if (previewRT == null) return;
        previewRT.Release();
        DestroyImmediate(previewRT);
        previewRT = null;
    }
}
    

