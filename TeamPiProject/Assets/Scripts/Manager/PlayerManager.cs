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
    [SerializeField] private List<Transform> _startPos;
    public PlayerCharacter _curPlayer;

	[Header("UI")]
	public Image _smPanel;
    public Image _line;
    public Image _emblem;
    public RectTransform _emblemRect;
    public Image _ilust;
    public RectTransform _ilustRect;

	private void Start()
	{
        for (int i = 0; i< DontDestroyData._Instance._ChosenCaster.Count; i++)
        {
            PlayerCharacter character = Instantiate(DontDestroyData._Instance._ChosenCaster[i], _startPos[i].transform.position, Static.QI, _startPos[i]);
            character._statusUI = _statusUIList[i];
            _players.Add(character);
            AddPlayer(_players[i]);
        }

        _smPanel.gameObject.SetActive(false);

        
    }

    public void AddPlayer(PlayerCharacter pc)
    {
        pc.smIndicator._voidSpaceImage = _smPanel;
        pc.smIndicator._emblemSize.SetUITransform(_emblemRect);
        pc.smIndicator._emblemUI.SetImage(_emblem);
        pc.smIndicator._ilustrationSize.SetUITransform(_ilustRect);
        pc.smIndicator._ilustrationUI.SetImage(_ilust);
        pc.smIndicator._lineUI.SetImage(_line);

        pc.smIndicator.SetUI();
    }


    public PlayerCharacter GetPlayer(int casterID)
    {
        for(int i = 0; i < DontDestroyData._Instance._ChosenCaster.Count; i++)
        {
            if(DontDestroyData._Instance._ChosenCaster[i]._casterID == casterID)
            {
                return DontDestroyData._Instance._ChosenCaster[i];
            }
        }

        Debug.LogWarning("Character Is Not Exist");
        return null;
    }

    public void SetPlayer(PlayerCharacter pc)
    {
        if (DontDestroyData._Instance._ChosenCaster.Contains(pc))
        {
            _curPlayer = pc;
        }
        else
        {
            Debug.Log("PC is Not Exist In List");
        }
    }
}
