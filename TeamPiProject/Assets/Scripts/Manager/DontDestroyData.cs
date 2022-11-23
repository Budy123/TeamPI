using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DontDestroyData : SingleTone<DontDestroyData>
{
    //Picked Caster
    [SerializeField] private List<PlayerCharacter> _chosenCaster = new List<PlayerCharacter>();
    public List<PlayerCharacter> _ChosenCaster { get { return _chosenCaster; } }

    //Gold
    public int _CurrentGold { get { return _gold; } }
    [SerializeField] private int _gold;
    [SerializeField] private NumberUI _goldUI;

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }
    public void SetGold(int value)
    {
        _gold += value;
        _goldUI.UpdateUI(_gold);
    }
}
