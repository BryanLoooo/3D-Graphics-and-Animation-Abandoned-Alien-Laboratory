// Import libraries and modules
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// blinkingLight class
public class BlinkingLight : MonoBehaviour
{
    // Variable declaration and initialization
    public Light lightSource;
    public float minBlinkInterval = 0.2f;
    public float maxBlinkInterval = 1.0f;
    public float minIntensity = 0.5f;
    public float maxIntensity = 1.5f;
    private bool isLightOn = true;

    // Start function, use to set up the target object when the code is first run
    private void Start()
    {
        if (lightSource == null)
        {
            lightSource = GetComponent<Light>();
            Debug.Log("Light has been detected and is working");
        }

        // Starts the blinking light by calling the BlinkLight function
        StartCoroutine(BlinkLight());
    }

    // Blinking light function
    private System.Collections.IEnumerator BlinkLight()
    {
        while (true)
        {
            // Randomize the blink interval and intensity
            float randomInterval = Random.Range(minBlinkInterval, maxBlinkInterval);
            float randomIntensity = Random.Range(minIntensity, maxIntensity);

            // Checks for the random interval so the scene looks more realistic
            yield return new WaitForSeconds(randomInterval);

            isLightOn = !isLightOn;

            // If the light is on then set the intensity to random intensity levels within the set range
            // set the lightSource to be true
            if (isLightOn)
            {
                lightSource.intensity = randomIntensity;
                lightSource.enabled = true;
            }

            // Else if the light is not on then set the lightSource to be false
            else
            {
                lightSource.enabled = false;
            }
        }
    }
}
