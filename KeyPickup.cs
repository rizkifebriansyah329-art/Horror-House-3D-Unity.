using UnityEngine;

// Put a Collider on the key and enable Is Trigger.
public class KeyPickup : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (GameManager.Instance != null)
            GameManager.Instance.CollectKey();

        Destroy(gameObject);
    }
}
