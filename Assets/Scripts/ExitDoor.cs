using UnityEngine;

public class ExitDoor : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (GameManager.instance != null && GameManager.instance.HasAllKeys())
            GameManager.instance.WinGame();
        else
            Debug.Log("Kumpulkan semua kunci terlebih dahulu!");
    }
}
