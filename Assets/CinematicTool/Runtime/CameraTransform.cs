using UnityEngine;


// Every value that describes one camera placement.
// rotation is the LOOK rotation only; the dutch roll is kept apart in
// dutchTilt so that sliders, Cinemachine lenses and the ML encoding can
// treat it on its own.

[System.Serializable]
public struct CameraTransform
{
    public Vector3 position;
    public Quaternion rotation;
    public float fieldOfView;
    public float dutchTilt;
    public float distance;
    public float heightOffset;
    public float orbitAngle;
    
    // Look rotation with the dutch roll applied on the camera's own Z axis.
    public Quaternion FinalRotation =>
        rotation * Quaternion.AngleAxis(dutchTilt, Vector3.forward);
}
