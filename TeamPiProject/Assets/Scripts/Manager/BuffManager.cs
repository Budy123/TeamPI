using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuffManager : MonoBehaviour
{
    public GameObject _buffPrefab;
    public Transform _buffPanel;

    public void CreateBuff(float du, Sprite icon)
    { 
        GameObject obj = Instantiate(_buffPrefab, _buffPanel.position, Static.QI, transform);
        obj.GetComponent<BuffInfo>().Init(du);
        obj.GetComponent<UnityEngine.UI.Image>().sprite = icon;
    }
}