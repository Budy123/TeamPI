using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public class CalculateDMG : MonoBehaviour
{
/*    [SerializeField] string _buffType; //버프,디버프 종류
    [SerializeField] float _buffValue;//버프,디버프 양

    public int _durationRound;
    public int _currentRound;

    //활성화 버프 리스트
    public List<CalculateDMG> _onBuffList = new List<CalculateDMG>();

    void Execute()
    {
        //활성화 버프 리스트에 추가
        _onBuffList.Add(this);
        BuffKind(_buffType);
    }

    //버프, 디버프 파괴
    public void DeActivation()
    {
        _onBuffList.Remove(this);
        BuffKind(_buffType);

        Destroy(gameObject);
    }


    //버프 실행
    public float CalDmg(float dmg, string buffType)
    {
        if (_onBuffList.Count > 0)
        {
            float temp = 0;
            for (int i = 0; i < _onBuffList.Count; i++)
            {
                if (_onBuffList[i]._buffType.Equals(buffType))
                    temp += dmg * _onBuffList[i]._buffValue;
            }
            return dmg + temp;
        }
        else
            return dmg;
    }

    //버프 종류별 기능
    public void BuffKind(string buffType)
    {
        switch (buffType)
        {
            case "DmgBuff":
                character._originDamage = CalDmg(_damage, buffType);
                break;
        }
    }*/

    public float CalDmg(Character target)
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
    }
}
