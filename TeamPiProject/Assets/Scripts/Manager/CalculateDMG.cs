using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CalculateDMG : MonoBehaviour
{
    Character character;
    public float _damage = 20f;

    //버프,디버프 종류
    public string _buffType;
    //버프,디버프 양
    public float _percentage;
    //버프,디버프 지속 시간
    public float _duration;
    public float _currentTime;

    //버프,디버프 지속 시간 시각화 (굳이 필요 없을지도)
    public Image icon;

    //타이머 0.1초마다 0.1초씩 깎음
    WaitForSeconds seconds = new WaitForSeconds(0.1f);
    private float _perSeconds = 0.1f;

    //활성화 버프 리스트
    public List<CalculateDMG> onBuff = new List<CalculateDMG>();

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
                character._Origindamage = ActiveBuff(type, _damage);
                break;
        }
    }

    //이미지 초기화
    private void Awake()
    {
        icon = GetComponent<Image>();
    }


    //변수 초기화
    public void Init(string type, float per, float dur)
    {
        _buffType = type;
        _percentage = per;
        _duration = dur;
        _currentTime = dur;
        icon.fillAmount = 1;

        Execute();
    }


    //버프, 디버프 효과 적용 및 지속시간 타이머 작동
    public void Execute()
    {
        //활성화 버프 리스트에 추가
        onBuff.Add(this);
        BuffKind(_buffType);

        //코루틴 시작
        StartCoroutine(Activation());
    }

    IEnumerator Activation()
    {
        //타이머 작동되는 동안 버프, 디버프 지속
        while (_currentTime > 0)
        {
            _currentTime -= _perSeconds;
            icon.fillAmount = _currentTime / _duration;
            yield return seconds;
        }
        icon.fillAmount = 0;

        //while문 종료시 타이머 0으로 초기화
        _currentTime = 0;

        DeActivation();
    }

    //시간이 다한 버프, 디버프 파괴
    public void DeActivation()
    {
        onBuff.Remove(this);
        BuffKind(_buffType);

        Destroy(gameObject);
    }
}
