using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CharacterPickUI : SingleTone<CharacterPickUI>
{
    public List<CharacterBtn> _descriptions = new List<CharacterBtn>();
    //public List<int> _chosenCaster = new List<int>();

    public GameObject _unReadyUI = null;
    public GameObject _overReadyUI = null;
    public GameObject _wizardExeption = null;

    public void NextScene()
    {
        if(DontDestroyData._Instance._chosenCaster.Count < 3)
        {
            ProductionUI._Instance.ActiveFadeOut(_unReadyUI);
            return;
        }
        Time.timeScale = 1f;
        SceneManager.LoadScene("Dungeon");
    }
}
