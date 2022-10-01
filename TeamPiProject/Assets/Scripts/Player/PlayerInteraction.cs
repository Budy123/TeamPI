using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class PlayerInteraction : MonoBehaviour
{
    // 해당 코드는 고민 중

    /*// 태그 별로 발동할 플레이어 상호작용 함수(유니티 이벤트)
    [System.Serializable]
    private struct UnityEventsBasedTag
    {
        public string _tag;
        public UnityEvent _event;
    }
    [System.Serializable]
    private struct UnityEventsByTag
    {
        public string _tag;
        public UnityEventsBasedTag _tagEvent;
    }

    // Interaction Data
    [SerializeField] private LayerMask _interactableLayer;
    [SerializeField] private UnityEventsByTag[] _eventsByTag;
    [SerializeField, Range(0, float.MaxValue)] private float rayLength;

    [SerializeField] private List<GameObject> _selectedTargets;

    private void Start()
    {
        _selectedTargets = new List<GameObject>();
    }

    // 마우스 위치에 기반해 충돌한 물체가 있는지 판단
    private bool CheckMousePointEnter(out RaycastHit2D hit)
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        hit = Physics2D.GetRayIntersection(ray, rayLength, _interactableLayer);
        
        return hit.collider != null;
    }

    // 태그에 기반해 유니티 이벤트 실행
    private void PlayMethodBasedTag()
    {
        RaycastHit2D hit;
        if(CheckMousePointEnter(out hit)) // 충돌 체크
        {
            string hitTag = hit.transform.tag;

            _selectedTargets.Add(hit.collider.gameObject);

            if (_selectedTargets.Count < 2) return; // 선택된 개체가 2개 미만이면 리턴
            for (int i = 0; i < _eventsByTag.Length; i++)
            {
                if(hitTag == _eventsByTag[i]._tag) // 순회하며 같은 태그 탐색
                {
                    //_eventsByTag[i]._event.Invoke(); // 해당하는 유니티 이벤트 실행
                    return;
                }
            }
            Debug.Log("같은 태그 없음");
        }

        _selectedTargets.Clear();
    }

    public void SelectActionBasedTag()
    {
        switch (_selectedTargets[0].tag)
        {
            case "Character":
                Character mover = _selectedTargets[0].GetComponent<Character>();
                //mover.RegistTargetForMoving(_selectedTargets[1].gameObject);
                break;
        }

        _selectedTargets.Clear();
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Debug.Log("OnMouseClick");
            PlayMethodBasedTag();
        }
    }*/
}

