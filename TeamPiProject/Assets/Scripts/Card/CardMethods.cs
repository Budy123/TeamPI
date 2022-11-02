using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using Spine.Unity;

public class CardMethods : MonoBehaviour
{
    public void HpChanged(int order)
    {
        List<GameObject> objs = PlayerInteraction._Instance._selectedTargets;
        int caster = PlayerInteraction._Instance._curCardData._cardItem._caster;
        PlayerCharacter pc = PlayerManager._Instance.GetPlayer(caster);
        Character target = objs[order].GetComponent<Character>();
        pc.AttackCharacter(target, pc._originDamage);
        Debug.Log("card methods - hp changed");
    }

    public void HpChangedHeal(int order)
    {
        List<GameObject> objs = PlayerInteraction._Instance._selectedTargets;
        int caster = PlayerInteraction._Instance._curCardData._cardItem._caster;
        PlayerCharacter pc = PlayerManager._Instance.GetPlayer(caster);
        Character target = objs[order].GetComponent<Character>();
        pc.AttackCharacter(target, -pc._originDamage);
        Debug.Log("card methods - hp changed");
    }

    public void GetShield()
    {
        List<GameObject> objs = PlayerInteraction._Instance._selectedTargets;
        int caster = PlayerInteraction._Instance._curCardData._cardItem._caster;
        PlayerCharacter pc = PlayerManager._Instance.GetPlayer(caster);
        pc.AddSheild(10);
        Debug.Log("card methods - get shield");
    }

    public void KnockBack(int order) // 예를 들어 넉백은 카드 뽑기 = 0, 적 선택 + 데미지 + 넉백 = 1이므로, order = 1
    {
        List<GameObject> objs = PlayerInteraction._Instance._selectedTargets;
        int caster = PlayerInteraction._Instance._curCardData._cardItem._caster;
        PlayerCharacter pc = PlayerManager._Instance.GetPlayer(caster);
        objs[order].GetComponent<Character>().KnockBack(pc.transform, 1);
    }

    public void TargetMove(int order)
    {
        List<GameObject> objs = PlayerInteraction._Instance._selectedTargets;
        int caster = PlayerInteraction._Instance._curCardData._cardItem._caster;
        PlayerCharacter pc = PlayerManager._Instance.GetPlayer(caster);
        pc.ExchangePosition(objs[order], !objs[order].CompareTag("Tile"));

        Debug.Log("card methods - target move");
    }

    public void DmgBuff(Sprite icon)
    {
        List<GameObject> objs = PlayerInteraction._Instance._selectedTargets;
        objs[1].GetComponent<PlayerCharacter>()._statusUI.GetComponent<BuffManager>().CreateBuff(1, icon);

        Debug.Log("Buff-공격력 상승 1");
    }

    public void DmgDeBuff(Sprite icon)
    {
        List<GameObject> objs = PlayerInteraction._Instance._selectedTargets;
        objs[1].GetComponent<Enemy>()._statusUI.GetComponent<BuffManager>().CreateBuff(1, icon);
        Debug.Log("Buff-약화");
    }

    public void UnBuff()
    {
        Debug.Log("card methods - 상태이상 회복");
    }

    public void PickCard(int num)
    { 
        CardManager._Instance.CardToHand(num);

        Debug.Log("card methods - pick card");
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
