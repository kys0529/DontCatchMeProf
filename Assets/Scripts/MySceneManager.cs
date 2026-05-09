using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class MySceneManager : MonoBehaviour
{
    void Start()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    public void LoadTitleScene()
    {
        SceneManager.LoadScene("TitleScene");
    }

    public void LoadGameScene()
    {
        SceneManager.LoadScene("GameScene");
    }

    public void ExitGame()
    {
        Application.Quit();
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        GameManager.Instance.IsPlaying = false;
        GameManager.Instance.IsGameOver = false;
        GameManager.Instance.IsTimeOver = false;
        GameManager.Instance.IsDoTask = false;
        GameManager.Instance.IsWrite = false;
        GameManager.Instance.DoneCount = 0;
    }
}
