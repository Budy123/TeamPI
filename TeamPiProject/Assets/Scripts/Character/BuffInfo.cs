using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BuffInfo : MonoBehaviour
{
    public float duration;
    public float currentTime;
    public Image icon;

    private void Awake()
    {
        icon = GetComponent<Image>();
    }

    public void Init(float du)
    {
        duration = du;
        currentTime = duration;

        Execute();
    }

    public void Execute()
    {
        Character._Instance._buffList.Add(this);
    }

    public void DeActivation()
    {
        //_buffList.Remove(this);
        Destroy(gameObject);
    }
}
