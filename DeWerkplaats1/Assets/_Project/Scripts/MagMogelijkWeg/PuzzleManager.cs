using UnityEngine;

public class PuzzleManager : MonoBehaviour
{
    public static PuzzleManager Instance;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
            return;
        }
        Instance = this;
    }
    public void CompletePuzzle()
    {
        Debug.Log("Puzzel voltooid!");
        // Hier kun je extra logica toevoegen, zoals het openen van een deur of het activeren van een object.
    }
}
