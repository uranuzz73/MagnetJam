using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[Serializable]
public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public GameObject panel;
    public TMP_Text text;



    private void Start()
    {
        panel.SetActive(false);
    }
    private void Awake()
    {
        Instance = this;
    }

    public void GameOver()
    {
        panel.SetActive(true);
        text.text = "Game Over :C";
        panel.GetComponent<Image>().color = Color.red;

    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void Exit()
    {
        Application.Quit();

    }

    public void Win()
    {
        panel.SetActive(true);
        text.text = "YOY WIN!";
        panel.GetComponent<Image>().color = Color.green;


    }


}
