using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuffManager : MonoBehaviour
{
    public static BuffManager _Instance;
    private void Awake()
    {
        _Instance = this;
    }

    public List<BuffInfo> _buffList = new List<BuffInfo>();

    public GameObject buffPrefab;

    public void CreateBuff(float du, Sprite icon)
    {
        GameObject obj = Instantiate(buffPrefab, transform);
        obj.GetComponent<BuffInfo>().Init(du);
        obj.GetComponent<UnityEngine.UI.Image>().sprite = icon;
    }
}