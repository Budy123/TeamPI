using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InstructionUI : MonoBehaviour
{
    [SerializeField] private string _desc;
    [SerializeField] private Text _text;


    public void UpdateUI(string description = null)
    {
        _desc = description != null ? description : _desc;
        _text.text = _desc;
    }
}
