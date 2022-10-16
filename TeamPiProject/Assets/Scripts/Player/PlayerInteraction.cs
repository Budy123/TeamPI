using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Spine.Unity;
using UnityEngine.Events;

public class PlayerInteraction : SingleTone<PlayerInteraction>
{
    // Interaction Data
    [SerializeField] private LayerMask _interactableLayer;
    [SerializeField] private TagUEvent[] _eventsByTag;
    [SerializeField, Range(0, float.MaxValue)] private float _rayLength;

    private bool _isCardMethod; // 카드 기능을 발현하는 중인지, 일반 기능(이동)을 구현하는 중인지
    public List<GameObject> _selectedTargets; // 선택된 타겟들
    private GameObject _hoverObj;

    // 카드 관련
    public CardInfo _curCardData;
    private TagUEvent _curCardEvent;
    private Stack<TagUEvent> _curCardEventStack;
    private bool _cardIsUp;

    // 캐릭터 관련
    [Tooltip("플레이어가 AP 소모 이동 시 이동 가능한 칸 수")]
    [SerializeField] private int moveCount;
    private PlayerCharacter _curSelectedCharacter;


    // 임시
    public void OnClickReset()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("BattleScene");
    }


    #region UnityEventMethod
    // 유니티 이벤트 함수
    private void Start()
    {
        _selectedTargets = new List<GameObject>();
    }

    private void Update()
    {
        RaycastHit2D hit;
        bool isCollision = CheckMousePointEnter(out hit);
        if (Input.GetMouseButtonDown(0)) // 마우스가 클릭되었을 경우
        {
            PlayMethodBasedTag(hit, isCollision); // 해당 이벤트 실행
        }
        else
        {
            if (isCollision) // 클릭되지는 않았지만, 레이가 충돌했을 경우 (호버링)
            {
                if (hit.transform.gameObject != _hoverObj) // 만약 현재 충돌 오브젝트와 과거 충돌 오브젝트가 다르다면
                {
                    OnHoverExit(); // 호버링 해제하고
                    OnHoverEnter(hit); // 새로 호버링
                }
            }
            else // 클릭과 충돌이 모두 없다면
            {
                if (_hoverObj != null) // 이전 오브젝트가 남아있을 경우
                {
                    OnHoverExit(); // 호버링 해제
                }
            }
        }
    }
    #endregion

    #region Card
    // 카드
    private void CardRearrangement()
    {
        //카드 선택시 때 다른곳 클릭하면 핸드 재정렬
        CardManager._Instance.SetOriginOrderCM();
        CardManager._Instance.HandAlignment();
        _isCardMethod = false;
        _selectedTargets.Clear();
    }
    #endregion

    #region Interaction
    // 상호작용
    // 태그에 기반해 유니티 이벤트 실행
    private void PlayMethodBasedTag(RaycastHit2D hit, bool isCollision)
    {
        if (isCollision) // 충돌 체크
        {
            string hitTag = hit.transform.tag;

            _selectedTargets.Add(hit.collider.gameObject); // 타겟에 충돌체 추가

            if (_isCardMethod) // 카드 동작
            {
                if (_curCardEventStack == null) // 스택이 비어있을 경우 할당(= 카드가 이제 막 시작 작동했을 경우)
                {
                    _curCardEventStack = new Stack<TagUEvent>(_curCardData._methods);
                }  

                _curCardEvent = _curCardEventStack.Pop();

                if (_curCardEvent._tag == hitTag) // 이벤트가 발동해야 할 타이밍이라면
                {
                    bool isExist = false;

                    // 범위 내에 존재하는지 검사
                    if (_curCardData._cardItem._useType != 0)
                    {
                        PlayerCharacter pc = PlayerManager._Instance.GetPlayer(_curCardData._cardItem._caster);
                        PathFinder.Node[,] nodes = PathFinder._Instance.CalculateMovableRange(pc.transform.position, PathFinder._Instance._maxRoadLenght);
                        List<PathFinder.Node> list = PathFinder._Instance.GetMovableRangeBasePathFinding(nodes, _curCardData._cardItem._distance, hitTag == "Tile");


                        for (int i = 0; i < list.Count; i++)
                        {
                            if ((Vector2)list[i]._tile.transform.position == (Vector2)_selectedTargets[1].transform.position)
                            {
                                isExist = true;
                                break;
                            }
                        }
                    }
                    else { isExist = true; }
                    

                    // 존재한다면 이벤트 실행
                    if (isExist)
                    {
                        if (DataController._Instance.ComsumeAP(_curCardData._cardItem._cost)) // ap 검사
                        {
                            _curCardEvent._methods.Invoke(); // 이벤트 실행

                            if (_curCardEventStack.Count <= 0) // 스택의 이벤트가 모두 실행됐다면
                            {
                                // 초기화 코드
                                ResetInteraction();
                                CardManager._Instance.DoCard(); // 카드 삭제
                            }
                        }
                        else 
                        { 
                            Debug.Log("AP 없음");
                            // 초기화
                            CardRearrangement(); // 카드 재정렬
                            ResetInteraction();
                        }
                    }
                    else
                    {
                        _selectedTargets.RemoveAt(1);
                        _curCardEventStack.Push(_curCardEvent); // 다시 스택에 넣어줌
                        _curCardEvent = null;
                    }
                }
                else
                {
                    _curCardEventStack.Push(_curCardEvent); // 다시 스택에 넣어줌
                    _curCardEvent = null;

                    if (hitTag != "Card") // 카드 이외의 오브젝트를 클릭했을 때
                    {
                        CardRearrangement(); // 카드 재정렬
                        ResetInteraction();
                        return;
                    }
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
        }
        else
        {
            CardRearrangement();
        }

        ResetInteraction(); // 같은 태그 없을 경우 클리어
    }

    // 마우스 포인터가 현재 위치에서 콜라이더와 충돌했는지 검사
    private bool CheckMousePointEnter(out RaycastHit2D hit)
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        hit = Physics2D.GetRayIntersection(ray, _rayLength, _interactableLayer);

        return hit.collider != null;
    }

    private void OnHoverEnter(RaycastHit2D hit)
    {
        string hitTag = hit.transform.tag;
        _hoverObj = hit.transform.gameObject;

        switch (hitTag)
        {
            case "Card":
                CardInfo info = _hoverObj.GetComponent<CardInfo>();
                CardManager._Instance.GetCardEnlarge(info);
                break;
        }
    }

    private void OnHoverExit()
    {
        if (_hoverObj == null) return;

        switch (_hoverObj.tag)
        {
            case "Card":
                CardInfo info = _hoverObj.GetComponent<CardInfo>();
                if (!_cardIsUp || _curCardData != info)
                {
                    CardManager._Instance.GetCardSmall(info);
                }
                break;
        }

        _hoverObj = null;
    }

    // 입력 리셋
    private void ResetInteraction()
    {
        if (_curSelectedCharacter != null)
        {
            _curSelectedCharacter.GetComponent<SkeletonRendererCustomMaterials>().enabled = false;
            _curSelectedCharacter = null;
        }

        _curCardEvent = null;
        _curCardData = null;
        _curCardEventStack = null;
        _isCardMethod = false;
        _selectedTargets.Clear();
        PathFinder._Instance.DrawTileDeafult();
    }
    #endregion

    #region InteractMethod

    // 캐릭터 이동 처리
    public void MoveCharacter()
    {
        if (!_selectedTargets[0].CompareTag("Character")) // 캐릭터가 선택된 경우가 아니면 클리어
            _selectedTargets.Clear();

        if(_selectedTargets.Count == 1)
        {
            PathFinder.Node[,] nodes = PathFinder._Instance.CalculateMovableRange(_selectedTargets[0].transform.position, PathFinder._Instance._maxRoadLenght);
            PathFinder._Instance.DrawRange(nodes, Color.green, moveCount, true);
            _curSelectedCharacter = _selectedTargets[0].GetComponent<PlayerCharacter>();
            _curSelectedCharacter.GetComponent<SkeletonRendererCustomMaterials>().enabled = true;
        }

        if(_selectedTargets.Count == 2) // 딱 타겟이 둘일 때만
        {
            PathFinder.Node[,] nodes = PathFinder._Instance.CalculateMovableRange(_selectedTargets[0].transform.position, PathFinder._Instance._maxRoadLenght);
            List<PathFinder.Node> list = PathFinder._Instance.GetMovableRangeBasePathFinding(nodes, moveCount, true);

            bool isExist = false;
            Tile t = _selectedTargets[1].GetComponent<Tile>();
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i]._tile == t)
                {
                    isExist = true;
                    break;
                }
            }

            if (isExist)
            {
                Character mover = _selectedTargets[0].GetComponent<Character>();
                if (DataController._Instance.ComsumeAP()) // AP 소모 후 사용 했는지 여부
                {
                    mover.RegistTargetForMoving(_selectedTargets[1].GetComponent<Tile>()); // AP 소모 완료 이후 움직임
                }
                else { Debug.Log("AP 없음"); }

                ResetInteraction(); // 목표 달성했으니 클리어
            }
            else
            {
                _selectedTargets.RemoveAt(1);
            }
        }
    }

    // 카드가 눌렸을 경우 처리
    public void SetCardState()
    {
        _curCardData = _selectedTargets[0].GetComponent<CardInfo>();

        PlayerCharacter pc = PlayerManager._Instance.GetPlayer(_curCardData._cardItem._caster);
        if(_curCardData._cardItem._caster == 0 || pc != null)
        {
            if(_curCardData._cardItem._caster != 0)
            {
                _curSelectedCharacter = pc;
                PlayerManager._Instance.SetPlayer(pc);
            }

            switch (_curCardData._cardItem._useType)
            {
                case 0: // 즉발사용

                    break;
                case 1: // 적선택
                case 2: // 아군 선택
                case 3: // 타일 선택
                case 4: // 맵 전체
                    PathFinder.Node[,] nodes = PathFinder._Instance.CalculateMovableRange(pc.transform.position, PathFinder._Instance._maxRoadLenght);
                    PathFinder._Instance.DrawRange(nodes, Color.green, _curCardData._cardItem._distance, _selectedTargets[0].CompareTag("Tile"));
                    _curSelectedCharacter.GetComponent<SkeletonRendererCustomMaterials>().enabled = true;
                    break;
            }

            CardManager._Instance.GetCardEnlarge(_curCardData);
            _cardIsUp = true;
            _isCardMethod = true;
        }
    }
    #endregion
}

