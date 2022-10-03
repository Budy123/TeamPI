using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.Events;

public class CardUnityEvents : MonoBehaviour
{
    public UnityEvent Worrior_Card_1;

    void Update()
    {
    }

    public void test()
    {
        Debug.Log("버튼 클릭");
        Worrior_Card_1.Invoke();
    }
}
