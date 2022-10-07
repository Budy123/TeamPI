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
    private bool _isCardMethod; // 카드 기능을 발현하는 중인지, 일반 기능(이동)을 구현하는 중인지
    private List<GameObject> _selectedTargets; // 선택된 타겟들
    private CardInfo _curCardData;
    private TagUEvent _curCardEvent;
    private Stack<TagUEvent> _curCardEventStack;

    // 카드 관련
    private bool _isCardUp = false;
    private bool _isMouseOnCard = false;

    #region UnityEventMethod
    // 유니티 이벤트 함수
    private void Start()
    {
        _selectedTargets = new List<GameObject>();
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            PlayMethodBasedTag();
        }
    }
    #endregion

    #region Card
    // 카드
    public void InvokeCardMethod()
    {
        _isCardMethod = true;
    }
    private void CardRearrangement()
    {
        //카드 선택시 때 다른곳 클릭하면 핸드 재정렬
        CardManager._Instance.SetOriginOrderCM();
        CardManager._Instance.HandAlignment();
        _isCardUp = false;
        _isCardMethod = false;
        _selectedTargets.Clear();
    }

    public void SelectCard()
    {
        Debug.Log("ddd");

        if (_isMouseOnCard)
        {
            CardManager._Instance.DoCard();
            _isCardUp = false;
        }
    }
    #endregion

    #region Interaction
    // 상호작용
    // 태그에 기반해 유니티 이벤트 실행
    private void PlayMethodBasedTag()
    {
        RaycastHit2D hit;
        if (CheckMousePointEnter(out hit)) // 충돌 체크
        {
            string hitTag = hit.transform.tag;

            _selectedTargets.Add(hit.collider.gameObject); // 타겟에 충돌체 추가

            if(hitTag != "Card" && _isCardMethod)
            {
                CardRearrangement(); // 카드 재정렬
                return;
            }
            

            if (_isCardMethod) // 카드 동작
            {
                if(_curCardEventStack == null)
                    _curCardEventStack = new Stack<TagUEvent>(_curCardData._methods);

                _curCardEvent = _curCardEventStack.Pop();

                if (_curCardEvent._tag == hitTag)
                    _curCardEvent._methods.Invoke();
                else
                {
                    _curCardEventStack.Push(_curCardEvent);
                    _curCardEvent = null;
                }

                if (_curCardEventStack.Count <= 0) // 스택의 이벤트가 모두 실행됐다면
                {
                    // 초기화 코드
                    _isCardMethod = false;
                    _curCardEvent = null;
                    _curCardData = null;
                    _curCardEventStack = null;
                }

                return;
            }
            else // 일반 동작
            {
                TagUEvent[] normalEvents = _eventsByTag;

                // 정해진 동작 실행
                for (int i = 0; i < normalEvents.Length; i++)
                {
                    if (hitTag == normalEvents[i]._tag) // 순회하며 같은 태그 탐색
                    {
                        normalEvents[i]._methods.Invoke(); // 해당하는 유니티 이벤트 실행
                        return;
                    }
                }
            }

            Debug.Log("같은 태그 없음");
        }
        else
        {
            CardRearrangement();
        }

        _selectedTargets.Clear(); // 같은 태그 없을 경우 클리어
    }

    private bool CheckMousePointEnter(out RaycastHit2D hit)
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        hit = Physics2D.GetRayIntersection(ray, _rayLength, _interactableLayer);

        return hit.collider != null;
    }
    #endregion

    #region InteractMethod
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

    public void SetCardState()
    {
        if (!_isCardUp)
        {
            _curCardData = _selectedTargets[0].GetComponent<CardInfo>();
            CardManager._Instance.GetCardEnlarge(_curCardData);
            _isCardMethod = true;
        }
    }
    #endregion



    #region MouseEvent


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


}

