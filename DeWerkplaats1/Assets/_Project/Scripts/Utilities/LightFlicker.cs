using UnityEngine;

public class LightFlicker : MonoBehaviour
{
    public bool flicker;
    private bool curFlicker;
    public int[] lightLevels;
    private Light light;

    private void Start()
    {
        light = gameObject.GetComponent<Light>();
    }

    private void Update()
    {
        int r = Random.Range(0, 10);
        if (r >= 8)
        {
            curFlicker = true;
        }
        else 
        {
            int f = Random.Range(0, 5);
            curFlicker = false;
            light.intensity = lightLevels[r];
        }
    }

    private void FixedUpdate()
    {
        if (curFlicker)
        {
            
        }
    }
}