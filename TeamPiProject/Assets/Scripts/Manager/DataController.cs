using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DataController : SingleTone<DataController>
{
    // new를 통한 생성 방지
    protected DataController() { }

    // AP
    public int _CurrentAP { get { return _currentAP; } }
    [SerializeField]private int _currentAP; // ap는 ConsumeAP 함수로 사용할 것.
    public int _MaxAP { get { return _maxAP; } set { _maxAP = value; } }
    [SerializeField] private int _maxAP;

    // Special move
    public int _CurrentSpecialPoint { get { return _currentSpecialPoint; } set { _currentSpecialPoint = Mathf.Clamp(value, 0, _maxSpecialPoint); } }
    [SerializeField] private int _currentSpecialPoint; // ap는 ConsumeAP 함수로 사용할 것.
    public int _MaxSpecialPoint { get { return _maxSpecialPoint; } set { _maxSpecialPoint = value; } }
    [SerializeField] private int _maxSpecialPoint;

    //Gold
    public int _CurrentGold { get { return _gold; } }
    [SerializeField] private int _gold;

    // UI
    [SerializeField] private NumberUI _apUI;
    [SerializeField] private NumberUI _goldUI;

    // Setting
    private float mainSoundVolumn;
    public float MainSoundVolumn { get { return mainSoundVolumn; } set { mainSoundVolumn = Mathf.Clamp(value, 0f, 1f); } }

    private float backgorundMusicVolumn;
    public float BackgorundMusicVolumn { get { return backgorundMusicVolumn; } set { backgorundMusicVolumn = Mathf.Clamp(value, 0f, 1f); } }

    private float soundEffectVolumn;
    public float SoundEffectVolumn { get { return soundEffectVolumn; } set { soundEffectVolumn = Mathf.Clamp(value, 0f, 1f); } }

    private float uiVolumn;
    public float UIVolumn { get { return uiVolumn; } set { uiVolumn = Mathf.Clamp(value, 0f, 1f); } }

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

    public void SetGold(int value)
    {
        _gold += value;
        _goldUI.UpdateUI(_gold);
    }

    private void Start()
    {
        DataSaver._Instance.LoadData();   
    }
}
