using UnityEngine;

[CreateAssetMenu(fileName = "NewShot", menuName = "Cinematic Tool/Shot Type")]
public class ShotDefinition : ScriptableObject
{
    [Header("Identity")] 
    public string shotName = "Medium Shot";

    [Tooltip("Stable index used by the ML model (0 to 15). Never reuse or change"
             + "an id once you have logged training data for it.")]
    [Range(0, 15)] //16 slots: CinematicFeatures.MaxShotTypes
    public int shotId = 0;
    
    [Header("Camera Settings")]
    [Range(10f, 120f)] public float fieldOfView = 50f;
    [Range(0.5f, 20f)] public float distanceFromSubject = 2.5f;
    [Range(0f, 5f)] public float heightOffset = 1.5f;
    [Range(-45f, 45f)] public float dutchTiltDegrees = 0f;

    [Header("Angle")]
    [Tooltip("Swing around the subject in degrees where 0 = in front, 90 = right side, 180 = behind")]
    [Range(-180f, 180f)] public float orbitAngleDegrees = 0f;

    [Header("Framing")] public bool framesTwoSubjects = false;
    
    [Header("Notes")]
    [TextArea(2, 4)] public string notes = "Standard medium shot, subject facing camera";
}
