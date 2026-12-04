using System.Collections;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Archiefkast die opengaat als de code klopt (wordt aangeroepen door ArchiveKeypad).
/// Een deur draait open, of een la schuift naar buiten.
/// </summary>
public class ArchiveCabinet : MonoBehaviour
{
    public enum OpenMode { RotateDoor, SlideDrawer }

    [Tooltip("Het deel dat beweegt (deur of la). Leeg = dit object zelf.")]
    public Transform movingPart;

    public OpenMode mode = OpenMode.RotateDoor;

    [Header("Deur")]
    [Tooltip("As van het scharnier, in de ruimte van de deur zelf. Meestal omhoog (0,1,0).")]
    public Vector3 hingeAxis = Vector3.up;
    [Tooltip("Hoeveel graden de deur opendraait. Draait hij de verkeerde kant op? Maak het negatief.")]
    public float openAngle = 100f;

    [Header("La")]
    [Tooltip("Hoe ver en welke kant de la uitschuift (meter, in de ruimte van de kast).")]
    public Vector3 slideOffset = new Vector3(0f, 0f, 0.4f);

    [Header("Animatie")]
    public float duration = 1.2f;
    public AudioClip openSound;

    public UnityEvent onOpened;

    public bool IsOpen { get; private set; }

    private Quaternion closedRotation;
    private Vector3 closedPosition;

    private void Awake()
    {
        if (movingPart == null)
            movingPart = transform;

        closedRotation = movingPart.localRotation;
        closedPosition = movingPart.localPosition;
    }

    public void Open()
    {
        if (IsOpen)
            return;

        IsOpen = true;
        if (openSound != null)
            AudioSource.PlayClipAtPoint(openSound, movingPart.position);
        StartCoroutine(Animate());
    }

    private IEnumerator Animate()
    {
        for (float t = 0f; t < duration; t += Time.deltaTime)
        {
            Apply(Mathf.SmoothStep(0f, 1f, t / duration));
            yield return null;
        }
        Apply(1f);
        onOpened?.Invoke();
    }

    private void Apply(float amount)
    {
        if (mode == OpenMode.RotateDoor)
            movingPart.localRotation = closedRotation * Quaternion.AngleAxis(openAngle * amount, hingeAxis);
        else
            movingPart.localPosition = closedPosition + slideOffset * amount;
    }
}
