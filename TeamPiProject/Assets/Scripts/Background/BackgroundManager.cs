using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BackgroundManager : MonoBehaviour
{
	[System.Serializable]
    public class BackgroundData
	{
		public GameObject _sprite;
		public float _moveSpeed;
		[HideInInspector] public float _width;
		public bool _isUI;
		public int _synchronizingDataIndex = -1;
		[HideInInspector] public float _prevSpeed;
		public bool _isScroll;

		public void SyncData(BackgroundData syncData)
		{
			_width = syncData._width; // Width 값 싱크
		}
	}

	public BackgroundData[] _backgroundData;
	private bool _curDirIsRight;
	public float _moveTime;
	public float _curMoveTime;
	private bool _isInitial;
	private const int _cameraWidth = 1920;
	[SerializeField] private bool _scrollDirectionIsRight;

	private void Start()
	{
		for(int i = 0; i < _backgroundData.Length; i++)
		{
			RectTransform rect = _backgroundData[i]._sprite.GetComponent<RectTransform>();
			Vector2 dirX = _curDirIsRight ? Vector2.right : Vector2.left;
			if (rect)
			{
				_backgroundData[i]._width = rect.sizeDelta.x;
			}
			
			if(_backgroundData[i]._synchronizingDataIndex >= 0)
				_backgroundData[i].SyncData(_backgroundData[_backgroundData[i]._synchronizingDataIndex]);
		}

		_moveTime *= 0.5f;
		_isInitial = true;
	}

	private void Scroll(BackgroundData data, Vector2 dirX)
	{
		Transform curTransform = data._sprite.transform; // 현재 스프라이트의 트랜스폼
		Vector2 curPos;

		Vector2 moveVec = dirX * data._moveSpeed * Time.deltaTime; // 실제 스피드
		curTransform.Translate(moveVec); // 이동 수행

		if (data._isUI) // UI 오브젝트일 경우
		{
			RectTransform rect = data._sprite.GetComponent<RectTransform>();
			curPos = rect.anchoredPosition;

			if (Mathf.Abs(curPos.x) >= (data._width + _cameraWidth) * 0.5f)
				rect.anchoredPosition = dirX * Vector2.left * new Vector2((data._width + _cameraWidth) * 0.5f, curPos.y);
		}
		else // 비 UI 오브젝트일 경우
		{
			curPos = curTransform.position;

			if (Mathf.Abs(curPos.x) >= (data._width + _cameraWidth) * 0.5f)
				curTransform.position = dirX * Vector2.left * new Vector2((data._width + _cameraWidth) * 0.5f, curPos.y);
		}
	}

	private void MoveLR(BackgroundData data, Vector2 dirX)
	{
		float w = (data._width - _cameraWidth) * 0.5f;
		Transform curTransform = data._sprite.transform; // 현재 스프라이트의 트랜스폼
		Vector2 parentPos = (curTransform.parent) ? curTransform.parent.position : Vector3.zero; // 그 부모의 위치 혹은 영점
		Vector2 curPos;

		if (data._isUI) // UI 오브젝트일 경우
		{
			RectTransform rect = data._sprite.GetComponent<RectTransform>();
			curPos = rect.anchoredPosition;
		}
		else // 비 UI 오브젝트일 경우
		{
			curPos = curTransform.position;
		}

		float maxXPos = parentPos.x + (w * dirX.x); // 현재 방향으로 직진할 때 최대로 이동할 수 있는 x좌표
		float lerpSpeed = 1 - (Mathf.Abs(curPos.x - parentPos.x) / w); // 서서히 멈추거나 움직이기 시작하도록 하는 속도값

		float curSpeed = dirX.x * data._moveSpeed * Time.deltaTime * lerpSpeed; // 실제 스피드
		Vector2 moveVec = new Vector2(Mathf.Lerp(curSpeed, data._prevSpeed, 0.75f), 0); // 이전 스피드와 보간
		data._prevSpeed = curSpeed;

		// 최대치(화면 바운더리)를 넘어가는 이동이면 수행하지 않음
		if (Mathf.Abs(moveVec.x + curPos.x) < Mathf.Abs(maxXPos))
			data._sprite.transform.Translate(moveVec); // 이동 수행
	}


	private void Update()
	{
		_curMoveTime += Time.deltaTime;
		if (_curMoveTime > _moveTime) // 원하는 시간이 지나면
		{
			// 초기화 
			_curMoveTime = 0;
			_curDirIsRight = !_curDirIsRight;

			// 만약 이번이 첫 수행이었다면
			if (_isInitial)
			{
				// 정상수치로 변경
				_isInitial = false;
				_moveTime *= 2;
			}

		}

		Vector2 dirX = _curDirIsRight ? Vector2.right : Vector2.left;
		Vector2 sDirX = _scrollDirectionIsRight ? Vector2.right : Vector2.left;
		for (int i = 0; i < _backgroundData.Length; i++)
		{
			MoveLR(_backgroundData[i], dirX);

			if (_backgroundData[i]._isScroll) // 스크롤 오브젝트라면
				Scroll(_backgroundData[i], sDirX);
			// option. 화면 전환에 따라 느려지고 빨라질 것인가.
			//else // 평범한 이동 오브젝트라면
				//MoveLR(_backgroundData[i], dirX);

		}
	}
}
