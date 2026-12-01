using UnityEngine;

public class RadioKnob : MonoBehaviour
{
    [Tooltip("Hoek (graden rond de X-as) waarop deze knop goed staat.")]
    public float correctAngle;

    [Tooltip("Hoeveel graden de knop ernaast mag staan en toch goed is.")]
    public float tolerance = 5f;

    [Tooltip("Binnen zoveel graden van de juiste hoek begint de speler het verschil te horen.")]
    public float hearingRange = 90f;

    [Tooltip("Hoeveel MHz het display verspringt per graad draaien. Grove knop bijv. 0,1, fijne knop bijv. 0,01.")]
    public float mhzPerDegree = 0.05f;

    private Quaternion startRotation;
    private float startAngle;

    private void Awake()
    {
        startRotation = transform.rotation;
        startAngle = transform.eulerAngles.x;
    }

    /// <summary>
    /// Huidige hoek rond de wereld-X-as. Werkt ook voorbij 90 graden,
    /// waar eulerAngles.x omklapt.
    /// </summary>
    public float CurrentAngle
    {
        get
        {
            Quaternion delta = transform.rotation * Quaternion.Inverse(startRotation);
            delta.ToAngleAxis(out float angle, out Vector3 axis);
            if (angle > 180f) angle -= 360f;
            float signedAngle = angle * Mathf.Sign(Vector3.Dot(axis, Vector3.right));
            return startAngle + signedAngle;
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
