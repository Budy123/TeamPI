using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InteractionUI : MonoBehaviour
{
    public void OnHover() 
    {
        Debug.Log("Hovering");
    }

    public void OnClick()
    {
        Debug.Log("OnClick");
    }
}
