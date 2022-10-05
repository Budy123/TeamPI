using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class PlayerInteraction : MonoBehaviour
{
    // Interaction Data
    [SerializeField] private LayerMask _interactableLayer;
    [SerializeField] private TagUEvent[] _eventsByTag;
    [SerializeField, Range(0, float.MaxValue)] private float _rayLength;

    //
    private bool _isCardMethod;
    private List<GameObject> _selectedTargets;

    private bool _isCardUp = false;
    private bool _isMouseOnCard = false;

    private void Start()
    {
        _selectedTargets = new List<GameObject>();
    }

    public void InvokeCardMethod()
    {
        _isCardMethod = true;
    }

    // 태그에 기반해 유니티 이벤트 실행
    private void PlayMethodBasedTag()
    {
        RaycastHit2D hit;
        if (CheckMousePointEnter(out hit)) // 충돌 체크
        {
            string hitTag = hit.transform.tag;
            TagUEvent[] events = _isCardMethod ? _eventsByTag : _eventsByTag; // 카드 이벤트인지, 일반 이벤트인지 구분

            _selectedTargets.Add(hit.collider.gameObject); // 타겟에 충돌체 추가

            //카드 선택시 때 다른곳 클릭하면 핸드 재정렬
            if (_isCardMethod && hitTag != "Card")
            {
                CardManager._Instance.SetOriginOrderCM();
                CardManager._Instance.HandAlignment();
                _isCardUp = false;
                _isCardMethod = false;
                _selectedTargets.Clear();
                return;
            }

            // 정해진 동작 실행
            for (int i = 0; i < events.Length; i++)
            {
                if (hitTag == events[i]._tag) // 순회하며 같은 태그 탐색
                {
                    events[i]._methods.Invoke(); // 해당하는 유니티 이벤트 실행
                    return;
                }
            }

            Debug.Log("같은 태그 없음");
        }
        else
        {
            //카드 선택시 때 다른곳 클릭하면 핸드 재정렬
            if (_isCardMethod)
            {
                CardManager._Instance.SetOriginOrderCM();
                CardManager._Instance.HandAlignment();
                _isCardUp = false;
                _isCardMethod = false;
                _selectedTargets.Clear();
                return;
            }
        }

        _selectedTargets.Clear(); // 같은 태그 없을 경우 클리어
    }

    public void MoveCharacter()
    {
        if (!_selectedTargets[0].CompareTag("Character")) // 캐릭터가 선택된 경우가 아니면 클리어
            _selectedTargets.Clear();

        if(_selectedTargets.Count == 2) // 딱 타겟이 둘일 때만
        {
            Character mover = _selectedTargets[0].GetComponent<Character>();
            if (DataController._Instance.ComsumeAP()) // AP 소모 후 사용 했는지 여부
            {
                mover.RegistTargetForMoving(_selectedTargets[1].gameObject); // AP 소모 완료 이후 움직임
            }
            else { Debug.Log("AP 없음"); }

            _selectedTargets.Clear(); // 목표 달성했으니 클리어
        }
    }

    public void SelectCard()
    {
        if (_isMouseOnCard)
        {
            CardManager._Instance.DoCard();
            _isCardUp = false;
        }
    }
    private bool CheckMousePointEnter(out RaycastHit2D hit)
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        hit = Physics2D.GetRayIntersection(ray, _rayLength, _interactableLayer);

        return hit.collider != null;
    }

    #region MouseEvent

    public void SetCardState()
    {
        if (!_isCardUp)
        {
            CardManager._Instance.GetCardEnlarge(_selectedTargets[0].GetComponent<CardInfo>());
            _isCardMethod = true;
        }
    }
    //private void OnMouseUpAsButton()
    //{
    //    _isCardUp = true;
    //    if (!_isCardUp && _selectedTargets[0].tag == "Card")
    //        CardManager._Instance.GetCardEnlarge(_selectedTargets[0].GetComponent<CardInfo>());
    //}

    //private void OnMouseEnter()
    //{
    //    _isMouseOnCard = true;

    //    if (!_isCardUp && _selectedTargets[0].tag == "Card")
    //        CardManager._Instance.GetCardEnlarge(_selectedTargets[0].GetComponent<CardInfo>());
    //}

    //private void OnMouseExit()
    //{
    //    _isMouseOnCard = false;

    //    if (!_isCardUp && _selectedTargets[0].tag == "Card")
    //        CardManager._Instance.GetCardSmall(_selectedTargets[0].GetComponent<CardInfo>());
    //}

    #endregion

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            PlayMethodBasedTag();
        }
    }
}

