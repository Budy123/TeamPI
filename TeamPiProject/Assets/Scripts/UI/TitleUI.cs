using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleUI : MonoBehaviour
{
    public GameObject _mainUI;
    public GameObject _optionUI;
    public GameObject _creditUI;

    public string _startScene;

    public void StartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(_startScene);
    }

    public void Options()
    {
        _optionUI.SetActive(true);
    }

    public void Back2Main()
    {
        _mainUI.SetActive(true);
        _optionUI.SetActive(false);
        _creditUI.SetActive(false);
    }

    public void QuitGame()
    {
        Debug.Log("Quitting Game.");
        Application.Quit();
    }
    
    public void Credit()
    {
        _mainUI.SetActive(false);
        _creditUI.SetActive(true);
    }
}
