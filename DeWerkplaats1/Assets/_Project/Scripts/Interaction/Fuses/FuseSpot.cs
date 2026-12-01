using UnityEngine;

public class FuseSpot : MonoBehaviour
{
    public string requiredFuseName;
    public string insertedFuseName;
    public bool occupied;

    private void OnTriggerEnter(Collider other)
    {
        if (!occupied)
        {
            insertedFuseName = other.gameObject.name;
            occupied = true;
        }
        else return;
    }

    private void OnTriggerExit(Collider other)
    {
        if (insertedFuseName == other.gameObject.name)
        {
            occupied = false;
            insertedFuseName = "";
        }
    }

    public bool IsCorrect()
    {
        return insertedFuseName == requiredFuseName;
    }
}