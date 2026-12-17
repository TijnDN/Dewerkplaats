using UnityEngine;

public class Hammer : MonoBehaviour
{
    private GameObject toFall;
    private void OncollisonEnter(Collision collision)
    {
        if(collision.gameObject.tag == "Wood_Plank")
        {
            Rigidbody rb = collision.gameObject.GetComponent<Rigidbody>();
            rb.useGravity = true;
        }
        // Play hit sound
    }
}
