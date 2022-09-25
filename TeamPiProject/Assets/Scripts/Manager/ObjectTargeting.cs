using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectTargeting : MonoBehaviour
{
    public static ObjectTargeting Inst { get; private set; }
    void Awake() => Inst = this;


    //캐릭터 선택 가능 여부 => 추후 수정할 부분:플레이어 턴인지, 로딩중인지 등 확인
    bool _canMouseInput = true;

    //지정할 타겟
    PlayerCharacter _selectTarget;
    Character _afterPickTarget;

    //마우스 입력
    public void TargetMouseDown(Character target)
    {
        if (!_canMouseInput)
            return;

        //타겟 존재하는지 확인
        bool isExistTarget = false;

        //collider가 존재하는 character타겟을 마우스 좌클릭 지점에 레이를 쏴서 선택
        foreach(var hit in Physics2D.RaycastAll(UtilityStatic.MousePos, Vector3.forward))
        {
            Character character = hit.collider?.GetComponent<Character>();
            if (character != null && _selectTarget._attackable)
            {
                _afterPickTarget = character;
                isExistTarget = true;
                break;
            }
        }
        if (!isExistTarget)
            _afterPickTarget = null;
    }

    //마우스 뗌
    public void TargetMouseUp()
    {
        if (!_canMouseInput)
            return;

        //초기화
        _selectTarget = null;
        _afterPickTarget = null;
    }
}
