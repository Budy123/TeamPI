using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DataController : SingleTone<DataController>
{
    // new를 통한 생성 방지
    protected DataController() { }

    // AP
    public int _CurrentAP { get { return _currentAP; } }
	[Header("AP")]
	[SerializeField]private int _currentAP; // ap는 ConsumeAP 함수로 사용할 것.
    public int _MaxAP { get { return _maxAP; } set { _maxAP = value; } }
    [SerializeField] private int _maxAP;

    // Special move
    public int _CurrentSpecialPoint { get { return _currentSpecialPoint; } set { _currentSpecialPoint = Mathf.Clamp(value, 0, _maxSpecialPoint); } }
	[Header("Special Move")]
	[SerializeField] private int _currentSpecialPoint; // ap는 ConsumeAP 함수로 사용할 것.
    public int _MaxSpecialPoint { get { return _maxSpecialPoint; } set { _maxSpecialPoint = value; } }
    [SerializeField] private int _maxSpecialPoint;

	// UI
	[Header("UI")]
	[SerializeField] private NumberUI _apUI;

	// Setting
	[Header("Option")]
	private float mainSoundVolumn;
    public float MainSoundVolumn { get { return mainSoundVolumn; } set { mainSoundVolumn = Mathf.Clamp(value, 0f, 1f); } }

    private float backgorundMusicVolumn;
    public float BackgorundMusicVolumn { get { return backgorundMusicVolumn; } set { backgorundMusicVolumn = Mathf.Clamp(value, 0f, 1f); } }

    private float soundEffectVolumn;
    public float SoundEffectVolumn { get { return soundEffectVolumn; } set { soundEffectVolumn = Mathf.Clamp(value, 0f, 1f); } }

    private float uiVolumn;
    public float UIVolumn { get { return uiVolumn; } set { uiVolumn = Mathf.Clamp(value, 0f, 1f); } }

    [Header("Tile")]
    public Sprite _enemyRangeTile;
    public Sprite _playerRangeTile;
    public Sprite _defaultTile;

    public SoundManager.SoundEventEmitter _smEmitter;

	// AP 사용 함수
	public bool ComsumeAP(int ap = 1)
    {
        bool isConsumed = CheckComsumeAP(ap);

		if (isConsumed)
            _currentAP -= ap;

        _apUI.UpdateUI(_currentAP, _maxAP);

        return isConsumed;
    }
	public bool CheckComsumeAP(int ap = 1)
	{
		bool apExistance = _currentAP >= ap;

		return apExistance;
	}

	public void SetAP(int value) => _currentAP = value;

    private void Start()
    {
        DataSaver._Instance.LoadData();   
    }

    public void ActiveSkillAnim(int caster)
    {
        PlayerCharacter pc = PlayerManager._Instance.GetPlayer(caster);
        pc._animator.SetTrigger("Skill");
    }

    
}
