using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using Spine.Unity;

public class CardMethods : MonoBehaviour
{
    public void OutLine()
    {
        gameObject.GetComponent<SkeletonRendererCustomMaterials>().enabled = true;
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
                Debug.Log("Buff-공격력 상승 1");
                break;
            case "약화":
                Debug.Log("Buff-약화 1");
                break;
        }
    }

    public void UnBuff()
    {
        Debug.Log("card methods - un buff");
    }

    public void PickCard(int num)
    {
        Debug.Log("card methods - pick card");

        CardManager._Instance.CardToHand(num);
    }

    public void MakeTile()
    {
        Debug.Log("card methods - makeTile");
    }

    /*    public float CalDmg(Character target)
    {
        Debug.Log("공격 계산");

        float dmg = target._originDamage;
        float buffTemp = 0;
        float buffValue = target._buffValue;

        while (target._round > 0)
        {
            if (buffValue > 0)
            {
                buffTemp = dmg + dmg * buffValue;
                target._round--;
                return buffTemp;
            }
            else
                target._round--;
            return dmg;

        }
        return dmg;
    }

    public void CalHp(Character target)
    {
        Debug.Log("체력 계산");

        float dmg = CalDmg(target);

        target._CurrentHp -= dmg;
    }*/
}
