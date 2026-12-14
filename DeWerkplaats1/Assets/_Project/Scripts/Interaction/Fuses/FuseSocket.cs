using System;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

/// <summary>
/// Een plek in de zekeringkast waar een zekering in klikt (via de XR Socket Interactor).
/// </summary>
[RequireComponent(typeof(XRSocketInteractor))]
public class FuseSocket : MonoBehaviour
{
    [Tooltip("Welke zekering (1 t/m 4) hier hoort.")]
    [Range(1, 4)]
    public int requiredFuseNumber = 1;

    [Header("Lampje (optioneel)")]
    [Tooltip("Klein lampje bij de plek. Toont de kleur van de zekering die hier hoort, en groen als de kast klaar is.")]
    public Renderer indicator;
    public Color hintColor = Color.red;
    public Color solvedColor = Color.green;

    public FusePlug InsertedFuse { get; private set; }

    public bool IsCorrect => InsertedFuse != null && InsertedFuse.fuseNumber == requiredFuseNumber;

    /// <summary>Gaat af als er een zekering in of uit gaat.</summary>
    public event Action Changed;

    private XRSocketInteractor socket;

    private void Awake()
    {
        socket = GetComponent<XRSocketInteractor>();
        SetIndicator(hintColor);
    }

    private void OnEnable()
    {
        socket.selectEntered.AddListener(OnInserted);
        socket.selectExited.AddListener(OnRemoved);
    }

    private void OnDisable()
    {
        socket.selectEntered.RemoveListener(OnInserted);
        socket.selectExited.RemoveListener(OnRemoved);
    }

    private void OnInserted(SelectEnterEventArgs args)
    {
        InsertedFuse = args.interactableObject.transform.GetComponentInParent<FusePlug>();
        Debug.Log(InsertedFuse != null
            ? $"Zekering {InsertedFuse.fuseNumber} in plek {requiredFuseNumber} ({(IsCorrect ? "goed" : "fout")})"
            : $"Plek {requiredFuseNumber}: dit is geen zekering");
        Changed?.Invoke();
    }

    private void OnRemoved(SelectExitEventArgs args)
    {
        InsertedFuse = null;
        Changed?.Invoke();
    }

    public void ShowSolved()
    {
        SetIndicator(solvedColor);
    }

    private void SetIndicator(Color color)
    {
        if (indicator == null)
            return;

        var block = new MaterialPropertyBlock();
        indicator.GetPropertyBlock(block);
        block.SetColor("_BaseColor", color);
        block.SetColor("_Color", color);
        block.SetColor("_EmissionColor", color * 2f);
        indicator.SetPropertyBlock(block);
    }
}
