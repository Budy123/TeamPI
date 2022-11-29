using Spine.Unity;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class PlayerInteraction : SingleTone<PlayerInteraction>
{
    // Interaction Data
    [SerializeField] private LayerMask _interactableLayer;
    [SerializeField] private TagUEvent[] _eventsByTag;
    [SerializeField, Range(0, float.MaxValue)] private float _rayLength;

    public bool _isProcEvent; // 카드 기능을 발현하는 중인지, 일반 기능(이동)을 구현하는 중인지
    public List<GameObject> _selectedTargets; // 선택된 타겟들
    private GameObject _hoverObj;

    // 카드 관련
    [HideInInspector] public CardInfo _curCardData;
    public bool _cardIsUp;

    // 캐릭터 관련
    [Tooltip("플레이어가 AP 소모 이동 시 이동 가능한 칸 수")]
    [SerializeField] private int moveCount;
    private PlayerCharacter _curSelectedCharacter;

    // 캔버스 관련
    [SerializeField] private GraphicRaycaster _uiRaycaster;
    private PointerEventData _eventData;
    private List<RaycastResult> _raycastResults;

    // 구조화 중...
    [SerializeField] private InteractEvent[] _events;
    private InteractEvent _currentEvent;
    private Stack<TagUEvent> _currentStack;
    public int _curCaster;
    public bool _isTileSelect;
    public bool _eventIsTrigger;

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
        _eventData = new PointerEventData(EventSystem.current);
        _raycastResults = new List<RaycastResult>(5);
    }

    private void Update()
    {
        RaycastHit2D hit;
        bool isCollision = CheckMousePointEnter(out hit);
        bool isCollisionUI = CheckMousePointEnterUI();

        // 충돌된 게임 오브젝트를 불러옴. 이때 우선순위는 UI > Normal
        GameObject collObj = isCollisionUI ? _raycastResults[0].gameObject : null;
        collObj = isCollision && !isCollisionUI ? hit.collider.gameObject : collObj;

        if (collObj != null)// 레이가 충돌했을 경우
        {
            if (Input.GetMouseButtonDown(0))// 마우스가 클릭되었을 경우
            {
                PlayMethodBasedTag(collObj); // 해당 이벤트 실행
            }
            else // 클릭되지는 않았지만, 레이가 충돌했을 경우 (호버링)
            {
                if (collObj != _hoverObj) // 만약 현재 충돌 오브젝트와 과거 충돌 오브젝트가 다르다면
                {
                    OnHoverExit(); // 기존 오브젝트 호버링 해제하고
                    OnHoverEnter(collObj); // 새로 호버링
                }
            }
        }
        else // 충돌이 없다면
        {
            if (Input.GetMouseButtonDown(0)) // 마우스가 허공을 클릭했다면
            {
                CardRearrangement();
                ResetInteraction();
            }
                
            if (_hoverObj != null) // 이전 오브젝트가 남아있을 경우
            {
                OnHoverExit(); // 호버링 해제
            }
        }

        // 즉발형의 경우 추가 입력 없이 작동되도록 처리
        if(_currentStack != null && _currentStack.Count > 0 && _currentStack.Peek()._tag == "")
        {
			InvokeStack(ref _currentStack, "");
		}
    }
    #endregion

    #region Card
    // 카드
    public void CardRearrangement()
    {
        //카드 선택시 때 다른곳 클릭하면 핸드 재정렬
        //CardManager._Instance.SetOriginOrderCM();
        CardManager._Instance.HandAlignment();
        _isProcEvent = false;
        _selectedTargets.Clear();
    }
    #endregion

    #region Interaction

    private bool CheckExistance(string hitTag)
    {
        bool isExist = false;

        // 범위 내에 존재하는지 검사
        if (_currentStack.Peek()._tag != "") // 즉발형인 경우는 제외
        {
            PlayerCharacter pc = PlayerManager._Instance.GetPlayer(_curCardData._cardItem._caster);
            PathFinder.Node[,] nodes = PathFinder._Instance.CalculateMovableRange(pc.transform.position, PathFinder._Instance._maxRoadLenght);

            TagUEvent.Parameter param = _curCardData._cardItem.GetParameter(_curCardData._cardItem._methods[0], TagUEvent.Parameter.ParamType.Distance);
            List<PathFinder.Node> list = PathFinder._Instance.GetMovableRangeBasePathFinding(nodes, param._data, hitTag == "Tile");


            for (int i = 0; i < list.Count; i++)
            {
                Vector2 tilePos = (Vector2)list[i]._tile.transform.position;
                Vector2 targetPos = (Vector2)_selectedTargets[1].transform.position;
                if (tilePos == targetPos) // 타일과 타겟의 위치가 같다면(= 타겟이 타일 내에 있는 대상이라면)
                {
                    isExist = true;
                    break;
                }
            }
        }
        else { isExist = true; }

        return isExist;
    }

    // 상호작용
    // 태그에 기반해 유니티 이벤트 실행
    // -> 나중에 가능하면 일반 동작도 InvokeStack 체계로 편입시켜보자. Move도 스택으로 구현하면 되겠더라
    private void PlayMethodBasedTag(GameObject collObj)
    {
        string hitTag = collObj.transform.tag;

        _selectedTargets.Add(collObj); // 타겟에 충돌체 추가

        if (_isProcEvent) // 카드 동작
        { 
            InvokeStack(ref _currentStack, hitTag);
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
                    normalEvents[i].InvokeMethods(); // 해당하는 유니티 이벤트 실행
                    return;
                }
            }
        }

        ResetInteraction(); // 같은 태그 없을 경우 리셋
    }
    
    /*private void PlayCardEvent(string hitTag)
    {
        if (_curCardEventStack == null) // 스택이 비어있을 경우 할당(= 카드가 이제 막 시작 작동했을 경우)
        {
            _curCardEventStack = new Stack<TagUEvent>(_curCardData._methods);
        }

        TagUEvent cardEvent = _curCardEventStack.Peek();

        if (cardEvent._tag == hitTag) // 이벤트가 발동해야 할 타이밍이라면
        {
            // 범위 내에 대상이 존재한다면 이벤트 실행
            if (CheckExistance(hitTag))
            {
                if (DataController._Instance.ComsumeAP(_curCardData._cardItem._cost)) // ap 검사
                {
                    cardEvent._methods.Invoke(); // 이벤트 실행
                    _curCardEventStack.Pop();

                    if (_curCardEventStack.Count <= 0) // 스택의 이벤트가 모두 실행됐다면
                    {
                        // 초기화 코드
                        ResetInteraction();
                        CardManager._Instance.DoCard(); // 카드 삭제
                        GameManager._Instance.specialMoveUI.UpdateUI();
                        DataController._Instance._CurrentSpecialPoint++;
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
            }
        }
        else if (hitTag != "Card") // 해당되는 이벤트가 아니라면(카드 이외의 오브젝트를 클릭했을 때)
        {
            CardRearrangement(); // 카드 재정렬
            ResetInteraction();
        }
    }*/
    
    /// <summary>
    /// 스택 내의 이벤트를 Invoke 하는 함수
    /// </summary>
    /// <param name="hitTag">충돌한 오브젝트의 태그</param>
    /// <param name="stack">사용할 스택. 원본을 그대로 주지 말고 복사한 스택이어야 함.</param>
    /// <returns>스택이 비어있는지 여부</returns>
    private bool InvokeStack(ref Stack<TagUEvent> stack, in string hitTag)
    {
        if (stack == null) // 스택이 없을 경우 예외 처리
        {
            Debug.Log("Stack is NULL");
            return true;
        }

        TagUEvent curEvent = stack.Peek(); // 현재 비교할 이벤트
        InteractEvent iEvent = _currentEvent;
        bool isConsume = true;

        if (curEvent._tag == hitTag || curEvent._tag == "" || (curEvent._tag == "Character" && (hitTag == "Enemy" || hitTag == "Player"))) // 이벤트가 발동해야 할 타이밍이라면
        {
			isConsume = DataController._Instance.CheckComsumeAP(iEvent.GetAPCost(this));
            if (isConsume) // ap 검사
            {
                if (!CheckExistance(hitTag)) // 대상이 타일 내에 있는 오브젝트인지 검사하여 아니라면 반환
                {
                    _selectedTargets.RemoveAt(1);
                    return false;
                }

                if (iEvent.GetPopCondition(this))
                {
					curEvent.InvokeMethods(); // 이벤트 실행
					stack.Pop();
                    iEvent.PopSuccessEvnet(this);

					if (stack.Count <= 0) // 스택의 이벤트가 모두 실행됐다면
					{
						isConsume = DataController._Instance.ComsumeAP(iEvent.GetAPCost(this));
						if (!isConsume) Debug.LogWarning("AP가 존재한다 했으나, 소비되지 않음");
						_currentEvent = null;
						iEvent.SuccessEvent(this);
					}
					return true;
				}
                else
                {
                    iEvent.PopFailedEvent(this);
                    return false;
                }
            }
		}

        if (!isConsume) // AP 체크하여 AP가 없을 때의 이벤트
		{
            Debug.Log("AP 없음");
        }
            
        iEvent.FailEvent(this);
        // 태그가 맞지 않는 경우엔 true인 isConsume을 뒤집어 다시 해당 함수에 들어올 수 있도록 함
        // 소비할 AP가 없는 경우엔 false일 isConsume을 뒤집어 아예 리셋시킴
        return !isConsume; 
    }

    // 마우스 포인터가 현재 위치에서 콜라이더와 충돌했는지 검사
    private bool CheckMousePointEnter(out RaycastHit2D hit)
    {
        Vector3 vec = Input.mousePosition;
        Ray ray = Camera.main.ScreenPointToRay(vec);
        hit = Physics2D.GetRayIntersection(ray, _rayLength, _interactableLayer);

        Debug.DrawLine(ray.origin, ray.origin + ray.direction * _rayLength, Color.red);

        return hit.collider != null;
    }

    private bool CheckMousePointEnterUI()
    {
        _raycastResults.Clear();
        _eventData.position = Input.mousePosition;
        _uiRaycaster.Raycast(_eventData, _raycastResults);
        EventSystem.current.RaycastAll(_eventData, _raycastResults);

        return _raycastResults.Count > 0;
    }

    private void OnHoverEnter(GameObject collObj)
    {
        string hitTag = collObj.transform.tag;
        _hoverObj = collObj;

        switch (hitTag)
        {
            case "Card":
                if(_curCardData == null)
                {
                    CardInfo info = _hoverObj.GetComponent<CardInfo>();
                    info._emitter.EventReference = CardManager._Instance._soundEvents.GetSoundEventData("CardSelect")._soundEvent;
                    info._emitter.Play();
                    CardManager._Instance.GetCardEnlarge(info);
                }
                /*else if(_curCardData.gameObject == _hoverObj)
                {
                    UIEffecter effecter = _hoverObj.GetComponent<UIEffecter>();
                    effecter.SetAlpha(false);
                    *//*//if (effecter.isActive)
                    {
                        _curCardData.SetCardState(true);
                    }*//*
                }*/
                break;
            case "Status":
                _hoverObj.GetComponent<SpecialMoveData>().SetPanel(true);
                break;

            case "Tile":
                if (_curCardData != null && _isTileSelect)
                {
					TagUEvent.Parameter param = _curCardData._cardItem.GetParameter(_curCardData._cardItem._methods[0], TagUEvent.Parameter.ParamType.Distance);
					int caster = _curCardData._cardItem._caster;
					PlayerCharacter pc = PlayerManager._Instance.GetPlayer(caster);
                    int x = (int)Mathf.Round(_hoverObj.transform.position.x - pc.transform.position.x);
                    int y = (int)Mathf.Round(_hoverObj.transform.position.y - pc.transform.position.y);
                    PathFinder.Pos objPos = new PathFinder.Pos(x, y);
					PathFinder.Node[,] nodes = PathFinder._Instance.CalculateMovableRange(pc.transform.position, PathFinder._Instance._maxRoadLenght);
                    PathFinder._Instance.CalculatePath(nodes, new PathFinder.Pos(0, 0), objPos, PathFinder._Instance._maxRoadLenght, true);

                    if (PathFinder._Instance._finalList.Count-1 > 0 && PathFinder._Instance._finalList.Count-1 <= param._data)
                    {
						PathFinder.Node[,] tileNodes = PathFinder._Instance.CalculateMovableRange(_hoverObj.transform.position, PathFinder._Instance._maxRoadLenght);
						PathFinder._Instance.DrawRange(tileNodes, DataController._Instance._playerRangeTile, param._data, _selectedTargets[0].CompareTag("Tile"), null);
					}
				}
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
                /*else if (_curCardData.gameObject == _hoverObj)
                {
                    _hoverObj.GetComponent<UIEffecter>().SetAlpha(true);
                    _curCardData.SetCardState(false);
                }*/
                break;
            case "Status":
                _hoverObj.GetComponent<SpecialMoveData>().SetPanel(false);
                break;
        }

        _hoverObj = null;
    }

    // 입력 리셋
    public void ResetInteraction()
    {
        if (_curSelectedCharacter != null)
        {
            //_curSelectedCharacter.GetComponent<SkeletonRendererCustomMaterials>().enabled = false;
            _curSelectedCharacter = null;
        }

        if (_curCardData)
        {
            //_curCardData.SetCardState(false);
            _curCardData = null;
        }
        
        _isProcEvent = false;
        _selectedTargets.Clear();
        PathFinder._Instance.DrawTileDeafult();
    }
    #endregion

    #region InteractMethod

    // 캐릭터 이동 처리
    public void MoveCharacter()
    {
        if (!_selectedTargets[0].CompareTag("Player")) // 캐릭터가 선택된 경우가 아니면 클리어
            _selectedTargets.Clear();

        if(_selectedTargets.Count == 1)
        {
            PathFinder.Node[,] nodes = PathFinder._Instance.CalculateMovableRange(_selectedTargets[0].transform.position, PathFinder._Instance._maxRoadLenght);
            PathFinder._Instance.DrawRange(nodes, DataController._Instance._playerRangeTile, moveCount, true, null);
            _curSelectedCharacter = _selectedTargets[0].GetComponent<PlayerCharacter>();
            //_curSelectedCharacter.GetComponent<SkeletonRendererCustomMaterials>().enabled = true;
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

    /*// 카드가 눌렸을 경우 처리
    public void SetCardState()
    {
        _curCardData = _selectedTargets[0].GetComponent<CardInfo>();
        //_hoverObj.GetComponent<UIEffecter>().SetAlpha(false);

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

            _currentEvent = FindEventByTag("Card");
            _currentStack = _currentEvent.GetEventStack(this);
            CardManager._Instance.GetCardEnlarge(_curCardData);
            _cardIsUp = true;
            _isCardMethod = true;
        }
    }*/

    // 스킬(카드/필살기)이 사용될 때의 이벤트
    public void TriggerEvent()
	{
        // 이벤트, 스택 생성 및 초기 이벤트 발생
        _currentEvent = FindEventByTag(_hoverObj.tag);
        if (_currentEvent == null) // 해당 태그가 존재하지 않는다면
            _currentEvent = FindEventByTag("Normal"); // 기본(Normal) 태그를 찾아옴


		_currentEvent.Initialize(this);
		PlayerCharacter pc = PlayerManager._Instance.GetPlayer(_curCaster);
		PlayerManager._Instance.SetPlayer(pc);

		if (_currentEvent.GetStartCondition(this))
        {
			// 캐스터가 0인 경우 GetPlayer에서 얻어지지 않으므로 해당 경우를 포함
			if (_curCaster == 0 || pc != null) // 캐스터가 존재하는 경우
			{
				if (_curCaster != 0) // 캐스터가 있지만 현재 캐스터가 0인 경우
				{
					_curSelectedCharacter = pc;
					PlayerManager._Instance.SetPlayer(pc);
				}

				_currentEvent.PreEvent(this);
				_currentStack = _currentEvent.GetEventStack(this);
			}
		}
        else
        {
            _currentEvent.FailEvent(this);
        }
    }
	#endregion

	#region Structurizations...
    private InteractEvent FindEventByTag(in string tagToFind)
	{
        for(int i = 0; i < _events.Length; i++)
		{
            if (_events[i]._eventTag == tagToFind)
                return _events[i];
		}

        Debug.Log("Correct Tag is Null");
        return null;
	}
	#endregion
}

