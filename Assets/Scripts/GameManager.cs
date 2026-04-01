using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;


public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public int collected = 0;
    private int total;

    public Text scoreText;

    public GameObject gameWinPanel;
    public GameObject startPanel;


    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        //  count all collectibles in scene
        Time.timeScale = 0f; // pause game at start
        startPanel.SetActive(true);
        total = FindObjectsOfType<PointCube>().Length;
        gameWinPanel.SetActive(false);
        UpdateUI();
    }

    private void Update()
    {
        if(total == collected)
        {
            gameWinPanel.SetActive(true);
            Time.timeScale = 0f;
        }
    }

    public void AddScore(int value)
    {
        collected += value;
        UpdateUI();
    }

    void UpdateUI()
    {
        scoreText.text = collected + " / " + total;
    }


    public void RestartGame()
    {
        Time.timeScale = 1f; 
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    public void QuitGame()
    {
        Application.Quit();
    }
    public void StartGame()
    {
        Time.timeScale = 1f;
        startPanel.SetActive(false);
    }
}
