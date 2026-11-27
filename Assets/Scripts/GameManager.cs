using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public int keysCollected = 0;
    public int totalKeys = 3;
    public bool gameOver = false;

    void Awake()
    {
        instance = this;
    }

    public void CollectKey()
    {
        keysCollected++;
        Debug.Log("Kunci terkumpul: " + keysCollected);
    }

    public bool HasAllKeys()
    {
        return keysCollected >= totalKeys;
    }

    public void GameOver()
    {
        gameOver = true;
        Time.timeScale = 0f;
        Debug.Log("GAME OVER");
    }

    public void WinGame()
    {
        Debug.Log("YOU WIN!");
    }
}
