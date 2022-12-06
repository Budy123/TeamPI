using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpecialMoveDirecting : MonoBehaviour
{
	public float _speed;
	[Range(0f, 2f)]
	public float _minSpeedRatio;
	[Range(1f, 10f)]
	public float _maxSpeedRatio;
	public PlayerCharacter.SpecialMoveIndicator _smIndic;
	public GameObject _smUI;

	private float _screenWidth;
	public bool _isInvoke = false;
	private bool _dirEnded = false;
	private WaitForEndOfFrame _waitForEndOfFrame;
	private WaitForSeconds _waitForSeconds;
	[SerializeField] private float _effectTime;

	public GameObject _effect;
	public Vector3 _effectPos;
	public SpecialMoveMethods.SpecialMoveMethod.EffectSpawnPos _effectType;
	private PlayerCharacter _curPlayer;

	private void Start()
	{
		_isInvoke = false;
		//testTrigger = false;
		_waitForSeconds = new WaitForSeconds(_effectTime);
		StartCoroutine(EffectCoroutine());
		StartCoroutine(SMCoroutine());
	}
	/*public bool testTrigger = false;
	private void Update()
	{
		if(testTrigger)
		{
			testTrigger = false;
			InvokeDirecting();
		}
	}*/

	public void InvokeDirecting(int casterID)
	{
		_curPlayer = PlayerManager._Instance.GetPlayer(casterID);
		_smIndic = _curPlayer._smIndicator;
		_isInvoke = true;
		_screenWidth= Screen.width;
		_smIndic._ilustrationSize.SetPos(new Vector2(-0.5f * _screenWidth, _smIndic._ilustrationSize._uiRect.anchoredPosition.y));
		_smUI.SetActive(true);
		_smIndic.SetUI();
	}

	IEnumerator SMCoroutine()
	{
		while (true)
		{
			if (_isInvoke)
			{
				Vector2 pos = _smIndic._ilustrationSize._uiRect.anchoredPosition;
				float halfWidth = (_screenWidth * 0.5f);
				float abs = Mathf.Abs(pos.x); // 원점과의 거리(절댓값)
				float ratioZeroToOne = abs / halfWidth; // 비율 계산
				ratioZeroToOne = ratioZeroToOne < 0.01f ? 0.01f : ratioZeroToOne; // 너무 값이 작아지는 것 보정
				float ratio = (_minSpeedRatio + _maxSpeedRatio) * ratioZeroToOne; // 속도의 최소 최대 설정
				float moveValue = (_speed * Time.deltaTime) * ratio; // 속도 계산
				Vector2 nextPos = new Vector2(pos.x + moveValue, pos.y); // 이동할 벡터
				_smIndic._ilustrationSize._uiRect.anchoredPosition = nextPos; // 이동

				if (nextPos.x > halfWidth)
				{
					_isInvoke = false;
					_smUI.SetActive(false);
					_dirEnded = true;
				}
					
			}
			yield return _waitForEndOfFrame;
		}
	}

	IEnumerator EffectCoroutine()
	{
		while (true)
		{
            if (_dirEnded)
            {
				Vector3 origin = Vector3.zero;
				switch (_effectType)
				{
					case SpecialMoveMethods.SpecialMoveMethod.EffectSpawnPos.Caster:
						origin = _curPlayer.transform.position;
						break;
					case SpecialMoveMethods.SpecialMoveMethod.EffectSpawnPos.World:
						origin = Vector3.zero;
						break;
					case SpecialMoveMethods.SpecialMoveMethod.EffectSpawnPos.ClickPos:
						origin = Vector3.zero; // temp
						break;
				}
				Vector3 pos = origin + _effectPos;
				GameObject effect = Instantiate(_effect, pos, _curPlayer.transform.rotation);
                yield return _waitForSeconds;
				Destroy(effect);
				_dirEnded = false;
            }
			yield return _waitForEndOfFrame;
		}
	}
}
