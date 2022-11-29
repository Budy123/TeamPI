using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DontDestroyData : SingleTone<DontDestroyData>
{
    //Picked Caster
    [SerializeField] private List<PlayerCharacter> _chosenCaster = new List<PlayerCharacter>();
    public List<PlayerCharacter> _ChosenCaster { get { return _chosenCaster; } }

    //Stage
    [Range(0, 6)] [SerializeField] private int _curStage = 0;
    public int _CurStage{ get { return _curStage; } set { _curStage += value; } }


    //Gold
    public int _CurrentGold { get { return _gold; } }
    [SerializeField] private int _gold;
    [SerializeField] private NumberUI _goldUI;

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
        _curStage = 0;
    }

    public void SetGold(int value)
    {
        _gold = _gold + value;
        _goldUI.UpdateUI(_gold);
    }

    public void NextStage()
    {
        _curStage++;
    }
}
