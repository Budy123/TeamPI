using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerManager : SingleTone<PlayerManager>
{
    // Ä³¸¯ÅÍ
    [Header("Character")]
    [SerializeField] private List<PlayerCharacter> _players = new List<PlayerCharacter>();
    public List<PlayerCharacter> _PlayersList { get { return _players; } }
    [SerializeField] private List<StatusUI> _statusUIList = new List<StatusUI>();
    [SerializeField] private List<Tile> _startPos;
    public PlayerCharacter _curPlayer;
    public Transform _CharacterParent;
    public SpecialMoveMethods smMethods;
    private int _diedPlayerCount;
    public int _DiedPlayerCount { get { return _diedPlayerCount; } set { _diedPlayerCount = value; CheckPlayerState(); } }

	[Header("UI")]
	public Image _smPanel;
    public Image _line;
    public Image _emblem;
    public RectTransform _emblemRect;
    public Image _ilust;
    public RectTransform _ilustRect;
    public GameObject _gameoverPanel;

    [Header("Sound")]
    public SoundManager.SoundEventDatas _soundEvents;

	private void Start()
	{
        _players.Clear();
        for (int i = 0; i< DontDestroyData._Instance._ChosenCaster.Count; i++)
        {
            PlayerCharacter character = Instantiate(DontDestroyData._Instance._ChosenCaster[i], _startPos[i].transform.position, Static.QI, _CharacterParent);
            character.SetTile(_startPos[i]); 
            character._statusUI = _statusUIList[i];
            SpecialMoveData smd = _statusUIList[i].gameObject.GetComponent<SpecialMoveData>();
			smd.SetDesc(character._smDescText);
            smd._methods = TagUEvent.ListToStack(smMethods.GetMethod(character._casterID)._methods);
			_players.Add(character);
            AddPlayer(_players[i]);
        }

        _diedPlayerCount = 0;
		_smPanel.gameObject.SetActive(false);
        _gameoverPanel.SetActive(false);
    }

    public void AddPlayer(PlayerCharacter pc)
    {
        pc._smIndicator._voidSpaceImage = _smPanel;
        pc._smIndicator._emblemSize.SetUITransform(_emblemRect);
        pc._smIndicator._emblemUI.SetImage(_emblem);
        pc._smIndicator._ilustrationSize.SetUITransform(_ilustRect);
        pc._smIndicator._ilustrationUI.SetImage(_ilust);
        pc._smIndicator._lineUI.SetImage(_line);

        pc._smIndicator.SetUI();
    }


    public PlayerCharacter GetPlayer(int casterID)
    {
        for(int i = 0; i < _players.Count; i++)
        {
            if (_players[i]._casterID == casterID)
            {
                return _players[i];
            }
        }

        Debug.LogWarning("Character Is Not Exist");
        return null;
    }

    public void SetPlayer(PlayerCharacter pc)
    {
        if (_players.Contains(pc))
        {
            _curPlayer = pc;
        }
        else
        {
            Debug.Log("PC is Not Exist In List");
        }
    }

    public void CheckPlayerState()
    {
        if (_diedPlayerCount >= _players.Count)
            _gameoverPanel.SetActive(true);
    }
}
