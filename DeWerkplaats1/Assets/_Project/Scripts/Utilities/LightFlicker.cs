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
        if (flicker)
        {
            int r = Random.Range(0, 10);
            if (r >= 5)
            {
                curFlicker = true;
            }
            else 
            {
                curFlicker = false;
                light.intensity = lightLevels[1];
            }
        }
    }

    private void FixedUpdate()
    {
        if (flicker && curFlicker)
        {
            int f = Random.Range(0, lightLevels.Length);
            light.intensity = lightLevels[f];
        }
        else
        {
            light.intensity = lightLevels[1];
        }
    }
}