using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEditor;
using UnityEngine;

public partial class CinematicToolWindow
{
    partial void RequestCameraPlacement()
    {
        if (selectedSubject == null || selectedShot == null) return;
        if (activeCamera == null) activeCamera = CreateWorkingCamera();
        CameraTransform placement =
            ComputeRuleBasedPlacement(selectedShot, selectedSubject.transform);
        RefineWithML(ref placement); // does nothing until Phase 11
        currentPlacement = placement;
        ApplyCameraPlacement(currentPlacement);
    }
    private CameraTransform ComputeRuleBasedPlacement(ShotDefinition shot, Transform subject) =>
        ComputePlacement(subject, shot.distanceFromSubject, shot.heightOffset,
            shot.orbitAngleDegrees, shot.fieldOfView, shot.dutchTiltDegrees);
    
    private CameraTransform ComputePlacement(Transform subject, float distance,
        float height, float orbit, float fov, float dutch)
    {
        Vector3 lookTarget = GetLookTarget(subject);

        Vector3 facing = Vector3.ProjectOnPlane(subject.forward, Vector3.up);
        if (facing.sqrMagnitude < 1e-6f) facing = Vector3.forward;
        Vector3 toCamera = Quaternion.AngleAxis(orbit, Vector3.up) * facing.normalized;
        Vector3 cameraPos = lookTarget + toCamera * distance;
        cameraPos.y = subject.position.y + height;
        Vector3 toTarget = lookTarget - cameraPos;
        if (toTarget.sqrMagnitude < 1e-4f) toTarget = -toCamera;
        
        return new CameraTransform
        {
            position = cameraPos,
            rotation = Quaternion.LookRotation(toTarget.normalized, Vector3.up),
            fieldOfView = fov,
            dutchTilt = dutch,
            distance = distance,
            heightOffset = height,
            orbitAngle = orbit
        };
    }
    private static float GetEyeHeight(Transform subject)
    {
        var marker = subject.GetComponent<CinematicSubject>();
        return marker != null ? marker.eyeHeight : 1.6f;
    }
    private Vector3 GetLookTarget(Transform subject)
    {
        var marker = subject.GetComponent<CinematicSubject>();
        if (marker != null && marker.lookAtTarget != null)
            return marker.lookAtTarget.position;
        Vector3 target = subject.position + Vector3.up * GetEyeHeight(subject);
        // Two-shot: aim between the two characters.
        if (selectedShot != null && selectedShot.framesTwoSubjects &&
            marker != null && marker.twoShotPartner != null)
        {
            Vector3 partner = marker.twoShotPartner.position + Vector3.up * GetEyeHeight(subject);
            target = Vector3.Lerp(target, partner, 0.5f);
        }
        return target;
    }
    private void ApplyCameraPlacement(CameraTransform p)
    {
        if (activeCamera == null) return;
        Transform t = activeCamera.transform;
        var cam = activeCamera.GetComponent<Camera>();
        var cm = activeCamera.GetComponent<CinemachineCamera>();

        var targets = new List<Object> { t };
        if (cam != null) targets.Add(cam);
        if (cm != null) targets.Add(cm);
        string label = "Cinematic Tool: " + (selectedShot != null ? selectedShot.shotName : "Placement");
        Undo.RecordObjects(targets.ToArray(), label);
        if (cm != null)
        {
            t.SetPositionAndRotation(p.position, p.rotation);
            cm.Lens.FieldOfView = p.fieldOfView;
            cm.Lens.Dutch = p.dutchTilt;
        }
        else
        {
            t.SetPositionAndRotation(p.position, p.FinalRotation);
        }
        if (cam != null) cam.fieldOfView = p.fieldOfView;
        SceneView.RepaintAll();
        Repaint();
    }
    
}
