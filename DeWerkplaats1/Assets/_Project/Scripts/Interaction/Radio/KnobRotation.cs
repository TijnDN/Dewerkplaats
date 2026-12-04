using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

/// <summary>
/// Draaiknop voor VR: pak de knop vast en draai je pols om hem te draaien.
/// De knop blijft op zijn plek zitten (geen zwaartekracht, wordt niet meegenomen).
/// Optioneel kan hij ook met een stick gedraaid worden terwijl hij vastgepakt is.
/// </summary>
public class KnobRotation : MonoBehaviour
{
    [Header("Draaien met de pols")]
    [Tooltip("Hoeveel de knop meedraait met je pols. Lager = langzamer en preciezer.")]
    [Range(0.1f, 1f)]
    public float twistSensitivity = 0.4f;

    [Header("Draaien met een stick (optioneel)")]
    [Tooltip("Leeg laten als je alleen met de pols wilt draaien.")]
    public InputActionProperty rotateInput;

    [Tooltip("Maximale draaisnelheid in graden per seconde (stick helemaal opzij).")]
    public float rotationSpeed = 100f;

    [Tooltip("Hoe hoger, hoe trager de knop draait bij een kleine stickbeweging. 1 = lineair.")]
    [Range(1f, 3f)]
    public float fineControlExponent = 2f;

    [Tooltip("Stickbewegingen kleiner dan dit worden genegeerd.")]
    [Range(0f, 0.5f)]
    public float deadZone = 0.1f;

    private static KnobRotation selectedKnob;

    private RadioKnob knob;
    private XRBaseInteractable interactable;
    private Transform hand;
    private bool useHandRight;
    private Vector3 lastHandDirection;

    private Vector3 LocalAxis => knob != null ? knob.localAxis.normalized : Vector3.right;

    private Vector3 WorldAxis => transform.parent != null
        ? transform.parent.TransformDirection(LocalAxis)
        : LocalAxis;

    private void Awake()
    {
        knob = GetComponent<RadioKnob>();
        SetupGrab();
    }

    private void SetupGrab()
    {
        interactable = GetComponent<XRBaseInteractable>();
        if (interactable == null)
            return;

        // Knop mag niet vallen of weggeslingerd worden.
        Rigidbody body = GetComponent<Rigidbody>();
        if (body != null)
        {
            body.isKinematic = true;
            body.useGravity = false;
        }

        // Vastpakken = alleen vasthouden, de knop beweegt niet mee met de hand.
        if (interactable is XRGrabInteractable grab)
        {
            grab.movementType = XRBaseInteractable.MovementType.Kinematic;
            grab.trackPosition = false;
            grab.trackRotation = false;
            grab.trackScale = false;
            grab.throwOnDetach = false;
        }

        // Zonder collider kan de knop niet vastgepakt worden.
        if (GetComponentInChildren<Collider>() == null)
        {
            BoxCollider box = gameObject.AddComponent<BoxCollider>(); // past zich aan de mesh aan
            interactable.enabled = false;
            if (!interactable.colliders.Contains(box))
                interactable.colliders.Add(box);
            interactable.enabled = true;
        }
    }

    private void OnEnable()
    {
        if (interactable == null) return;
        interactable.selectEntered.AddListener(OnGrab);
        interactable.selectExited.AddListener(OnRelease);
    }

    private void OnDisable()
    {
        if (interactable == null) return;
        interactable.selectEntered.RemoveListener(OnGrab);
        interactable.selectExited.RemoveListener(OnRelease);
        hand = null;
        DeselectKnob();
    }

    private void OnGrab(SelectEnterEventArgs args)
    {
        hand = args.interactorObject.transform;

        // Kies de handrichting die het meest haaks op de draaias staat, zodat het draaien stabiel meet.
        Vector3 axis = WorldAxis.normalized;
        useHandRight = Mathf.Abs(Vector3.Dot(hand.up, axis)) > Mathf.Abs(Vector3.Dot(hand.right, axis));
        lastHandDirection = HandDirection();

        SelectKnob();
    }

    private void OnRelease(SelectExitEventArgs args)
    {
        hand = null;
        DeselectKnob();
    }

    private Vector3 HandDirection()
    {
        Vector3 reference = useHandRight ? hand.right : hand.up;
        return Vector3.ProjectOnPlane(reference, WorldAxis).normalized;
    }

    private void Update()
    {
        float delta = 0f;

        // Pols draaien terwijl je de knop vasthoudt.
        if (hand != null)
        {
            Vector3 direction = HandDirection();
            if (direction.sqrMagnitude > 0.0001f && lastHandDirection.sqrMagnitude > 0.0001f)
                delta += Vector3.SignedAngle(lastHandDirection, direction, WorldAxis) * twistSensitivity;
            lastHandDirection = direction;
        }

        // Optioneel: stick.
        if (selectedKnob == this && rotateInput.action != null)
        {
            float input = rotateInput.action.ReadValue<Vector2>().x;
            float magnitude = Mathf.Abs(input);
            if (magnitude >= deadZone)
            {
                float scaled = Mathf.InverseLerp(deadZone, 1f, magnitude);
                delta += Mathf.Sign(input) * Mathf.Pow(scaled, fineControlExponent) * rotationSpeed * Time.deltaTime;
            }
        }

        if (!Mathf.Approximately(delta, 0f))
            transform.localRotation = Quaternion.AngleAxis(delta, LocalAxis) * transform.localRotation;
    }

    public void SelectKnob()
    {
        selectedKnob = this;
    }

    public void DeselectKnob()
    {
        if (selectedKnob == this)
            selectedKnob = null;
    }
}
