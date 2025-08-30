using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public bool isGameOver = false;

    public Rotator rotator;
    public Spawner spawner;

    public TextMeshProUGUI levelText;
    public GameObject gameOverPanel;

    private int level;

    void Start()
    {
        level = PlayerPrefs.GetInt("Level", 1);
        levelText.text = "LEVEL " + level;
        spawner.numberOfPins = 5 + level;
    }

    public void EndGame()
    {
        if (isGameOver)
            return;

        rotator.enabled = false;
        spawner.enabled = false;
        isGameOver = true;

        Debug.Log("GAME OVER");
        
        // Activate Game Over UI after a delay
        Invoke("ShowGameOverPanel", 1f);
    }

    void ShowGameOverPanel()
    {
        gameOverPanel.SetActive(true);
    }

    public void WinLevel()
    {
        if (isGameOver)
            return;

        PlayerPrefs.SetInt("Level", level + 1);
        Debug.Log("LEVEL COMPLETE!");
        Invoke("LoadNextLevel", 1f);
    }

    void LoadNextLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void RestartGame()
    {
        PlayerPrefs.SetInt("Level", 1);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
