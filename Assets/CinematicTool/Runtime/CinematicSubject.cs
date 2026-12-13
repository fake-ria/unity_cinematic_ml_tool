using UnityEngine;

public class CinematicSubject : MonoBehaviour
{
    [Tooltip("Height of the eyes above this object's pivot, in meters")]
    public float eyeHeight = 1.6f;
    [Tooltip("Optional input to aim at, for example any head bone")]
    public Transform lookAtTarget;
    [Tooltip("Optional second character for shots marked for 'Framed for 2 subjects")]
    public Transform twoShotPartner;
}

