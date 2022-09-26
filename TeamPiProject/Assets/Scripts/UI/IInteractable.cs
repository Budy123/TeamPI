using System.Collections;
using System.Collections.Generic;
using UnityEngine;

interface IInteractable
{
    public abstract void OnClickEvent(); // 클릭
    public abstract void MouseOnUI();// 호버링
}