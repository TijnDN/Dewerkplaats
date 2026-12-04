using UnityEngine;

public class RadioKnob : MonoBehaviour
{
    [Tooltip("Hoek (graden rond de draaias) waarop deze knop goed staat. Kies iets anders dan de beginstand!")]
    public float correctAngle;

    [Tooltip("Hoeveel graden de knop ernaast mag staan en toch goed is.")]
    public float tolerance = 5f;

    [Tooltip("Binnen zoveel graden van de juiste hoek begint de speler het verschil te horen.")]
    public float hearingRange = 90f;

    [Tooltip("Hoeveel MHz het display verspringt per graad draaien. Grove knop bijv. 0,1, fijne knop bijv. 0,01.")]
    public float mhzPerDegree = 0.05f;

    [Tooltip("As waar de knop omheen draait, in de ruimte van de radio. X = (1,0,0), Z = (0,0,1). Draait de knop scheef? Probeer een andere as.")]
    public Vector3 localAxis = Vector3.right;

    private void Start()
    {
        if (IsCorrect())
            Debug.LogWarning($"RadioKnob '{name}' staat bij de start al goed (correctAngle {correctAngle}). Kies een andere correctAngle, anders is de puzzel meteen opgelost.", this);
    }

    /// <summary>Huidige hoek van de knop rond zijn draaias (-180 tot 180).</summary>
    public float CurrentAngle
    {
        get
        {
            Vector3 axis = localAxis.normalized;
            Quaternion q = transform.localRotation;

            // Alleen het deel van de rotatie rond de draaias (swing-twist).
            Vector3 projected = Vector3.Dot(new Vector3(q.x, q.y, q.z), axis) * axis;
            Quaternion twist = new Quaternion(projected.x, projected.y, projected.z, q.w);
            float length = Mathf.Sqrt(twist.x * twist.x + twist.y * twist.y + twist.z * twist.z + twist.w * twist.w);
            if (length < 0.0001f)
                return 0f;

            twist = new Quaternion(twist.x / length, twist.y / length, twist.z / length, twist.w / length);
            twist.ToAngleAxis(out float angle, out Vector3 twistAxis);
            if (angle > 180f) angle -= 360f;
            return angle * Mathf.Sign(Vector3.Dot(twistAxis, axis));
        }
    }

    /// <summary>Hoeveel graden de knop van de juiste stand af staat (met teken).</summary>
    public float AngleOffset => Mathf.DeltaAngle(correctAngle, CurrentAngle);

    public bool IsCorrect()
    {
        return Mathf.Abs(AngleOffset) <= tolerance;
    }

    /// <summary>0 = ver weg, 1 = precies goed.</summary>
    public float GetProximity()
    {
        float distance = Mathf.Max(0f, Mathf.Abs(AngleOffset) - tolerance);
        return 1f - Mathf.Clamp01(distance / Mathf.Max(0.01f, hearingRange));
    }

    /// <summary>
    /// Afwijking in MHz voor het display. Binnen de tolerantie is dat 0,
    /// zodat het display precies de juiste frequentie toont als de knop goed staat.
    /// </summary>
    public float FrequencyOffset()
    {
        float offset = AngleOffset;
        float outside = Mathf.Max(0f, Mathf.Abs(offset) - tolerance);
        return Mathf.Sign(offset) * outside * mhzPerDegree;
    }
}
