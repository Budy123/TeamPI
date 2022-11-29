using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CharacterPickUI : MonoBehaviour
{
    public static CharacterPickUI _Instance;
    private void Awake()
    {
        _Instance = this;
    }


    public List<CharacterBtn> _descriptions = new List<CharacterBtn>();
    public List<PlayerCharacter> _characterList = new List<PlayerCharacter>();

    public GameObject _unReadyUI = null;
    public GameObject _overReadyUI = null;
    public GameObject _wizardExeption = null;

    public void NextScene()
    {
        if(DontDestroyData._Instance._ChosenCaster.Count < 3)
        {
            ProductionUI._Instance.ActiveFadeOut(_unReadyUI);
            return;
        }
        Time.timeScale = 1f;
        SceneManager.LoadScene("Dungeon");

        //SceneManager.LoadScene("BattleScene");
    }
}
