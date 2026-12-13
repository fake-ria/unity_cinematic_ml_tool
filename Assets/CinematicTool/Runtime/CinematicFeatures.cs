using UnityEngine;

public static class CinematicFeatures
{
    public const int MaxShotTypes = 16;
    public const int InputSize = MaxShotTypes + 9;
    public const int OutputSize = 8;
    public const int SchemaVersion = 1;

    private const float PosScale = 10f;
    
    public static Quaternion SubjectFrame(Transform subject) => Quaternion.Euler(0f, subject.eulerAngles.y, 0f);

    public static float[] EncodeInput(Transform subject, int shotId, CameraTransform ruleBased, float eyeHeight)
    {
        var v = new float[InputSize];
        if (shotId >= 0 && shotId < MaxShotTypes) v[shotId] = 1f;

        Quaternion toLocal = Quaternion.Inverse(SubjectFrame(subject));
        Vector3 localPos = toLocal * (ruleBased.position - subject.position) / PosScale;
        Vector3 localFwd = toLocal * (ruleBased.rotation * Vector3.forward);

        int i = MaxShotTypes;
        v[i++] = localPos.x; v[i++] = localPos.y; v[i++] = localPos.z;
        v[i++] = localFwd.x; v[i++] = localFwd.y; v[i++] = localFwd.z;
        v[i++] = ruleBased.fieldOfView / 120f;
        v[i++] = ruleBased.dutchTilt / 45f;
        v[i++] = eyeHeight / 2f;
        return v;
    }

    public static float[] EncodeTarget(Transform subject, CameraTransform ruleBased, CameraTransform confirmed)
    {
        Quaternion toLocal = Quaternion.Inverse(SubjectFrame(subject));
        Vector3 dPos = toLocal * (confirmed.position - ruleBased.position) / PosScale;
        Vector3 dFwd = toLocal * (confirmed.rotation * Vector3.forward)
                       - toLocal * (ruleBased.rotation * Vector3.forward);
        return new float[]
        {
            dPos.x, dPos.y, dPos.z,
            dFwd.x, dFwd.y, dFwd.z,
            (confirmed.fieldOfView - ruleBased.fieldOfView) / 120f,
            (confirmed.dutchTilt - ruleBased.dutchTilt) / 45f
        };
    
    }
    public static CameraTransform ApplyDelta(Transform subject, CameraTransform ruleBased, float[] o)
    {
        Quaternion frame = SubjectFrame(subject);
        CameraTransform r = ruleBased;
        r.position = ruleBased.position + frame * new Vector3(o[0], o[1], o[2]) * PosScale;
        Vector3 fwd = ruleBased.rotation * Vector3.forward
                      + frame * new Vector3(o[3], o[4], o[5]);
        if (fwd.sqrMagnitude > 1e-6f)
            r.rotation = Quaternion.LookRotation(fwd.normalized, Vector3.up);
        r.fieldOfView = Mathf.Clamp(ruleBased.fieldOfView + o[6] * 120f, 10f, 120f);
        r.dutchTilt = Mathf.Clamp(ruleBased.dutchTilt + o[7] * 45f, -45f, 45f);
        return r;
    }
}
