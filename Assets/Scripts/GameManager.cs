using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public bool gameOver = false;

    void Awake()
    {
        instance = this;
    }

    public void GameOver()
    {
        gameOver = true;
        Time.timeScale = 0f;
        Debug.Log("GAME OVER");
    }

    public void Win()
    {
        Debug.Log("YOU WIN!");
    }
}
