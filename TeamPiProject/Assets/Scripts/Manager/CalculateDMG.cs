using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CalculateDMG : MonoBehaviour
{
    Character character;

    [Range(0, 50)]
    [SerializeField] float _damage = 20f;

    [SerializeField] string _buffType; //버프,디버프 종류
    [SerializeField] float _percentage;//버프,디버프 양

    [SerializeField] int _duration;//버프,디버프 지속 라운드
    [SerializeField] int _currentRound;//현재 라운드

    [SerializeField] Image _icon;//버프,디버프 시각화

    //활성화 버프 리스트
    public List<CalculateDMG> onBuff = new List<CalculateDMG>();

    //이미지 초기화
    private void Awake()
    {
        _icon = GetComponent<Image>();
    }


    //변수 초기화
    public void Init(string type, float per, int dur)
    {
        _buffType = type;
        _percentage = per;
        _duration = dur;
        _currentRound = dur;

        Execute();
    }

    //버프 실행
    public float ActiveBuff(string type, float dmg)
    {
        if (onBuff.Count > 0)
        {
            float temp = 0;
            for (int i = 0; i < onBuff.Count; i++)
            {
                if (onBuff[i]._buffType.Equals(type))
                    temp += dmg * onBuff[i]._percentage;
            }
            return dmg + temp;
        }
        else
            return dmg;
    }

    //버프 종류별 기능
    public void BuffKind(string type)
    {
        switch (type)
        {
            case "Atk":
                character._originDamage = ActiveBuff(type, _damage);
                break;
        }
    }


    public void Execute()
    {
        //활성화 버프 리스트에 추가
        onBuff.Add(this);
        BuffKind(_buffType);
    }


    //시간이 다한 버프, 디버프 파괴
    public void DeActivation()
    {
        onBuff.Remove(this);
        BuffKind(_buffType);

        Destroy(gameObject);
    }
}
