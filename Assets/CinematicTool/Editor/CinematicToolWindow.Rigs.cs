using Unity.Cinemachine;
using Unity.Mathematics;
using UnityEditor;
using UnityEngine;
using UnityEngine.Splines;

public partial class CinematicToolWindow
{
    partial void DrawRigSpawner()
    {
        EditorGUILayout.LabelField("Spawn Rig", EditorStyles.boldLabel);
        using (new EditorGUILayout.HorizontalScope())
        {
            if(GUILayout.Button("Follow")) SpawnRig(RigType.Follow);
            if(GUILayout.Button("Dolly")) SpawnRig(RigType.Dolly);
            if(GUILayout.Button("Pan")) SpawnRig(RigType.Pan);
            if(GUILayout.Button("Orbit")) SpawnRig(RigType.Orbit);
            
        }
    }

    private void SpawnRig(RigType type)
    {
        if (selectedSubject == null || activeCamera == null) return;
        EnsureBrain();
        Transform subject = selectedSubject.transform;
        Vector3 camPos = activeCamera.transform.position;
        
        var rigGO = new GameObject($"CM_{type}_{selectedSubject.name}");
        Undo.RegisterCreatedObjectUndo(rigGO, $"Spawn {type} Rig");
        rigGO.transform.SetPositionAndRotation(camPos, currentPlacement.rotation);

        var cm = rigGO.AddComponent<CinemachineCamera>();
        cm.Lens.FieldOfView = currentPlacement.fieldOfView;
        cm.Lens.Dutch = currentPlacement.dutchTilt;

        ConfigureRig(cm, type, subject, camPos);

        GameObject previous = activeCamera;
        if (previous.GetComponent<CinemachineCamera>() != null)
        {
            Undo.RecordObject(previous, "Disable Previous Rig");
            previous.SetActive(false);
        }

        activeCamera = rigGO;
        Selection.activeGameObject = rigGO;
        Repaint();
    }

    private void EnsureBrain()
    {
        if (Object.FindAnyObjectByType<CinemachineBrain>() != null) return;
        Camera target = Camera.main;
        if (target == null && activeCamera != null) target = activeCamera.GetComponent<Camera>();
        if (target == null) target = CreateWorkingCamera().GetComponent<Camera>();
        Undo.AddComponent<CinemachineBrain>(target.gameObject);
    }

    private void ConfigureRig(CinemachineCamera cm, RigType type, Transform subject, Vector3 camPos)
    {
        GameObject rigGO = cm.gameObject;
        float eye = GetEyeHeight(subject);

        switch (type)
        {
            case RigType.Follow:
            {
                cm.Target.TrackingTarget = subject;
                var follow = rigGO.AddComponent<CinemachineFollow>();
                Quaternion yaw = Quaternion.Euler(0, subject.eulerAngles.y, 0);
                follow.FollowOffset = Quaternion.Inverse(yaw) * (camPos - subject.position);
                AddAim(rigGO, eye);
                break;
            }
            case RigType.Dolly:
            {
                var pathGo = new GameObject("DollyPath_" + subject.name);
                Undo.RegisterCreatedObjectUndo(pathGo, "Spawn Dolly Path");
                var container = pathGo.AddComponent<SplineContainer>();
                Spline spline = container.Spline;
                spline.Clear();

                Vector3 side = activeCamera.transform.right * 3f;
                spline.Add(new BezierKnot((float3)camPos));
                spline.Add(new BezierKnot((float3)(camPos + side)));
                spline.SetTangentMode(TangentMode.AutoSmooth);

                var dolly = rigGO.AddComponent<CinemachineSplineDolly>();
                dolly.Spline = container;
                cm.Target.TrackingTarget = subject;
                AddAim(rigGO, eye);
                break;
            }
            case RigType.Pan:
            {
                cm.Target.TrackingTarget = subject;
                AddAim(rigGO, eye);
                break;
            }
            case RigType.Orbit:
            {
                cm.Target.TrackingTarget = subject;
                var orbital = rigGO.AddComponent<CinemachineOrbitalFollow>();
                orbital.OrbitStyle = CinemachineOrbitalFollow.OrbitStyles.Sphere;
                Vector3 flat = camPos - subject.position;
                flat.y = 0f;
                orbital.Radius = Mathf.Max(0.5f, flat.magnitude);
                AddAim(rigGO, eye);
                break;
            }
                
        }

    }
    private static void AddAim(GameObject rigGO, float eyeHeight)
    {
        var composer = rigGO.AddComponent<CinemachineRotationComposer>();
        composer.TargetOffset = new Vector3(0f, eyeHeight, 0f);
    }
}

