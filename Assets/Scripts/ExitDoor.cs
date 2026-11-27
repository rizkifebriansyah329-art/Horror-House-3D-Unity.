using UnityEngine;

// Put a trigger collider at the exit and assign this script to it.
public class ExitDoor : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (GameManager.Instance != null && GameManager.Instance.HasAllKeys())
            GameManager.Instance.WinGame();
        else
            Debug.Log("Kumpulkan semua kunci terlebih dahulu!");
    }
}
