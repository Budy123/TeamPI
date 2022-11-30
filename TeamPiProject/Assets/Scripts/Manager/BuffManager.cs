using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuffManager : SingleTone<BuffManager>
{
    [SerializeField] BuffItemSObject _itemSObject;
    [SerializeField] GameObject _buffPrefab;

  
    public void ActiveBuff(int type, int round, Character target)
    {
        //버프 사용 함수 (타입 - 1: 약점, 2: 약화, 4: 기절, 3: 강화, 5: 무적 6: 불사 / 지속 라운드 / 타겟)
        for (int i = 0; i < _itemSObject._items.Count; i++)
        {
            if (_itemSObject._items[i]._type == type)
            {
                GameObject buffObject = null;

				if (target.tag == "Player")
                {
					buffObject = Instantiate(_buffPrefab,
					((PlayerCharacter)target)._statusUI._buffPosList[target._getBuffList.Count].position,
					Static.QI,
					((PlayerCharacter)target)._statusUI._buffPosList[target._getBuffList.Count]);
				}
                else if(target.tag == "Enemy")
                {
                    buffObject = Instantiate(_buffPrefab,
                    ((Enemy)target)._statusUI._buffPosList[target._getBuffList.Count].position,
                    Static.QI,
                    ((Enemy)target)._statusUI._buffPosList[target._getBuffList.Count]);
                }
                
                var buff = buffObject.GetComponent<BuffInfo>();
                buff.MakeBuff(_itemSObject._items[i], round);
                target._getBuffList.Add(buff);
                BuffMethods(type, target);
            }
        }
    }

    public void DeActiveBuff(Character target)
    {
        //캐릭터에서 검사 돌림 따로 사용 X
        for(int i = 0; i < target._getBuffList.Count; i++)
        {
            if(target._getBuffList[i]._round <= 0)
            {
                BuffInfo buff = target._getBuffList[i];
                int type = buff._type;
                var targetBuff = target._getBuffList;
                DeActiveBuffMethods(type, target);
                targetBuff.Remove(buff);
                DestroyImmediate(buff.gameObject);
            }
        }
    }

    private void BuffMethods(int type, Character target)
    {
        switch (type)
        {
            case 1:
                //약점: 받는 피해량이 50% 증가
                target._isGetWeakness = true;

                break;
            case 2:
                //약화: 주는 피해량이 50% 감소
                target._CurrentDamage -= target._CurrentDamage / 2;

                break;
            case 4:
                //기절: 행동불가(이동x, 카드 사용x)
                target._isGetStunned = true;

                break;
            case 3:
                //강화: 주는 피해량 50% 증가
                target._CurrentDamage += target._CurrentDamage / 2;

                break;
            case 5:
                //무적: 받는 피해량이 0이 됨
                target._isGetInvincibility = true;

                break;
            case 6:
                //불사: 암튼 그거임
                target._isGetImmortality = true;

                break;
        }
    }

    private void DeActiveBuffMethods(int type, Character target)
    {
        switch (type)
        {
            case 1:
                target._isGetWeakness = false;

                break;
            case 2:
                target._CurrentDamage = target._OriginDamage;

                break;
            case 4:
                target._isGetStunned = false;

                break;
            case 3:
                target._CurrentDamage = target._OriginDamage;

                break;
            case 5:
                target._isGetInvincibility = false;

                break;

            case 6:
                target._isGetImmortality = false;

                break;
        }
    }
}
