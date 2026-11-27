using UnityEngine;

// Attach to the Player or an empty object. Assign a Light component.
public class FlashlightToggle : MonoBehaviour
{
    public Light flashlight;

    void Update()
    {
        if (flashlight != null && Input.GetKeyDown(KeyCode.F))
            flashlight.enabled = !flashlight.enabled;
    }
}
