using UnityEngine;

/// <summary>
/// Een zekering die de speler kan oppakken en in de zekeringkast kan steken.
/// Zet dit op de zekering (samen met een Rigidbody en XRGrabInteractable).
/// </summary>
public class FusePlug : MonoBehaviour
{
    [Tooltip("Welke zekering dit is (1 t/m 4). Moet overeenkomen met de plek in de kast.")]
    [Range(1, 4)]
    public int fuseNumber = 1;

    [Tooltip("Kleur de zekering, zodat de speler kan zien welke waar hoort.")]
    public bool applyColor = true;
    public Color color = Color.red;

    private void Awake()
    {
        if (!applyColor)
            return;

        var block = new MaterialPropertyBlock();
        foreach (Renderer rend in GetComponentsInChildren<Renderer>())
        {
            rend.GetPropertyBlock(block);
            block.SetColor("_BaseColor", color); // URP Lit
            block.SetColor("_Color", color);     // Standard / oudere shaders
            rend.SetPropertyBlock(block);
        }
    }
}
