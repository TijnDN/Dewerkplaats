using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Puzzel: zekeringkast. Opgelost zodra alle plekken de juiste zekering bevatten.
/// Zet dit op de zekeringkast. De FuseSockets eronder worden vanzelf gevonden.
/// </summary>
public class FuseBoxPuzzle : MonoBehaviour
{
    [Tooltip("Leeg laten = alle FuseSockets onder dit object.")]
    public FuseSocket[] sockets;

    [Header("Als de puzzel klaar is")]
    [Tooltip("Bijv. lampen die aan moeten gaan.")]
    public GameObject[] objectsToActivate;
    public AudioClip solvedSound;
    public UnityEvent onSolved;

    public bool IsSolved { get; private set; }

    private void Awake()
    {
        if (sockets == null || sockets.Length == 0)
            sockets = GetComponentsInChildren<FuseSocket>();

        if (sockets.Length == 0)
            Debug.LogWarning($"FuseBoxPuzzle '{name}': geen FuseSockets gevonden.", this);
    }

    private void OnEnable()
    {
        foreach (FuseSocket socket in sockets)
            if (socket != null) socket.Changed += Check;
    }

    private void OnDisable()
    {
        foreach (FuseSocket socket in sockets)
            if (socket != null) socket.Changed -= Check;
    }

    private void Check()
    {
        if (IsSolved || sockets.Length == 0)
            return;

        foreach (FuseSocket socket in sockets)
        {
            if (socket == null || !socket.IsCorrect)
                return;
        }

        Solve();
    }

    private void Solve()
    {
        IsSolved = true;
        Debug.Log("Zekeringkast opgelost!");

        foreach (FuseSocket socket in sockets)
            socket.ShowSolved();

        foreach (GameObject target in objectsToActivate)
            if (target != null) target.SetActive(true);

        if (solvedSound != null)
            AudioSource.PlayClipAtPoint(solvedSound, transform.position);

        onSolved?.Invoke();

        if (PuzzleManager.Instance != null)
            PuzzleManager.Instance.CompletePuzzle();
    }
}
