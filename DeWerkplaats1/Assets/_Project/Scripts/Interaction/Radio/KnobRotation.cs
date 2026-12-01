using UnityEngine;
using UnityEngine.InputSystem;

public class KnobRotation : MonoBehaviour
{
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

    private void Update()
    {
        if (selectedKnob != this || rotateInput.action == null)
            return;

        float input = rotateInput.action.ReadValue<Vector2>().x;
        float magnitude = Mathf.Abs(input);
        if (magnitude < deadZone)
            return;

        // Kleine stickbeweging = heel langzaam draaien, zodat je de ruis hoort veranderen.
        float scaled = Mathf.InverseLerp(deadZone, 1f, magnitude);
        float curved = Mathf.Sign(input) * Mathf.Pow(scaled, fineControlExponent);

        transform.Rotate(
            Vector3.right,
            curved * rotationSpeed * Time.deltaTime,
            Space.World
        );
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
