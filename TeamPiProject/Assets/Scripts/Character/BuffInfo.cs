using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BuffInfo : MonoBehaviour
{
    public float _duration;
    public float _currentTime;
    public Image _icon;

    private void Awake()
    {
        _icon = GetComponent<Image>();
    }

    public void Init(float du)
    {
        _duration = du;
        _currentTime = _duration;

        Execute();
    }

    public void Execute()
    {
        BuffManager._Instance._buffList.Add(this);
    }

    public void DeActivation()
    {
        BuffManager._Instance._buffList.Remove(this);
        Destroy(gameObject);
    }
}
