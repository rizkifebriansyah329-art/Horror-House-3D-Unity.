using UnityEngine;
using UnityEngine.UI;

// Create one empty GameObject named GameManager and attach this script.
// Assign the UI Text fields in the Inspector.
public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public int totalKeys = 3;
    public Text keyText;
    public GameObject winPanel;
    public GameObject gameOverPanel;

    private int keysCollected = 0;
    private bool gameEnded = false;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        if (winPanel != null) winPanel.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        UpdateKeyText();
    }

    public void CollectKey()
    {
        if (gameEnded) return;
        keysCollected++;
        UpdateKeyText();
    }

    public bool HasAllKeys()
    {
        return keysCollected >= totalKeys;
    }

    public void WinGame()
    {
        if (gameEnded) return;
        gameEnded = true;
        if (winPanel != null) winPanel.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
    }

    public void GameOver()
    {
        if (gameEnded) return;
        gameEnded = true;
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
    }

    private void UpdateKeyText()
    {
        if (keyText != null)
            keyText.text = "Kunci: " + keysCollected + " / " + totalKeys;
    }
}
