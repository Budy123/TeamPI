using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuffManager : MonoBehaviour
{
    public GameObject buffPrefab;
    public Transform buffPanel;

    public void CreateBuff(float du, Sprite icon)
    { 
        GameObject obj = Instantiate(buffPrefab, buffPanel.position, Static.QI, transform);
        obj.GetComponent<BuffInfo>().Init(du);
        obj.GetComponent<UnityEngine.UI.Image>().sprite = icon;
    }
}