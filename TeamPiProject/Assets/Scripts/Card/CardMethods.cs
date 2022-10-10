using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using Spine.Unity;

public class CardMethods : MonoBehaviour
{
    public void OutLine(SkeletonMecanim obj)
    {
        obj.GetComponent<SkeletonRendererCustomMaterials>().enabled = true;
    }

    public void HpChanged()
    {
        Debug.Log("card methods - hp changed");
    }

    public void GetShield()
    {
        Debug.Log("card methods - get shield");
    }

    public void KnockBack()
    {
        Debug.Log("card methods - knockback");
    }

    public void TargetMove()
    {
        Debug.Log("card methods - target move");
    }

    public void Buff(string buffName)
    {
        switch(buffName)
        {
            case "공격력 상승":
                Debug.Log("Buff-공격력 상승");
                break;
            case "약화":
                Debug.Log("Buff-약화");
                break;
        }
    }

    public void UnBuff()
    {
        Debug.Log("card methods - un buff");
    }

    public void PickCard()
    {
        Debug.Log("card methods - pick card");
    }

    public void MakeTile()
    {
        Debug.Log("card methods - makeTile");
    }
}
