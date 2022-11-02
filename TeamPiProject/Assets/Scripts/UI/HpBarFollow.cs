using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HpBarFollow : MonoBehaviour
{

    /*hp바가 캐릭터 머리 위에 붙어 따라다니도록 함*/


    public GameObject _hpBarFollow;
    public GameObject _canvas;

    RectTransform _hpBar;

    [Range(0, 3)]
    [Tooltip("hp바가 캐릭터 위로 얼마만큼의 높이에 존재하는지"), SerializeField]
    public float _height = 1.7f;

    void Start()
    {
        _hpBar = Instantiate(_hpBarFollow, _canvas.transform).GetComponent<RectTransform>();
    }

    void Update()
    {
        Vector3 _hpBarPos =
            Camera.main.WorldToScreenPoint(new Vector3(transform.position.x, transform.position.y + _height, 0));
        _hpBar.position = _hpBarPos;
    }
}
