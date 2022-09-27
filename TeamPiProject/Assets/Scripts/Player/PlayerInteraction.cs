using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class PlayerInteraction : MonoBehaviour
{
    // 태그 별로 발동할 플레이어 상호작용 함수(유니티 이벤트)
    [System.Serializable]
    private struct UnityEventsBasedTag
    {
        public string _tag;
        public UnityEvent _event;
    }

    // Interaction Data
    [SerializeField] private LayerMask _interactableLayer;
    private GameObject _selectedTarget;
    [SerializeField] private UnityEventsBasedTag[] _eventsBasedTag;

    
    // 마우스 위치에 기반해 충돌한 물체가 있는지 판단
    private bool CheckMousePointEnter(out RaycastHit hit)
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

        return Physics.Raycast(ray, out hit, _interactableLayer);
    }

    // 태그에 기반해 유니티 이벤트 실행
    private void PlayMethodBasedTag()
    {
        RaycastHit hit;
        if(CheckMousePointEnter(out hit)) // 충돌 체크
        {
            string hitTag = hit.transform.tag;

            for(int i = 0; i < _eventsBasedTag.Length; i++)
            {
                if(hitTag == _eventsBasedTag[i]._tag) // 순회하며 같은 태그 탐색
                {
                    _eventsBasedTag[i]._event.Invoke(); // 해당하는 유니티 이벤트 실행
                    return;
                }
            }
        }
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            PlayMethodBasedTag();
        }
    }
}
