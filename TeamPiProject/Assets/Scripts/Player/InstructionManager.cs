using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class InstructionData
{
    [HideInInspector] public int _index;
    public string _desc;
}

public class InstructionManager : MonoBehaviour
{
    public InstructionData[] _iData;
    [SerializeField] private InstructionUI _iUI;

    private void Awake()
    {
        for(int i = 0; i < _iData.Length; i++)
        {
            _iData[i]._index = i;
        }
    }

    public void UpdateUI(string text)
    {
        _iUI.UpdateUI(text);
    }

    public void UpdateUI(int index)
    {
        _iUI.UpdateUI(_iData[index]._desc);
    }
}
