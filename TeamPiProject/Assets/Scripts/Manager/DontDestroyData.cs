using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DontDestroyData : SingleTone<DontDestroyData>
{
    //Picked Caster
    public List<int> _chosenCaster = new List<int>();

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
