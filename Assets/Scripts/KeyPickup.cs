using UnityEngine;

public class KeyPickup : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (GameManager.instance != null)
            GameManager.instance.CollectKey();

        Destroy(gameObject);
    }
}
