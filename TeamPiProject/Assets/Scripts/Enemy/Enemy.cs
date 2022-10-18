using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Enemy : Character
{
    [Header("UI Option")]
    [SerializeField] public StatusUI _statusUI;
    [SerializeField] private Sprite _facecut;
    [SerializeField] private Vector3 _uiPos;

    protected override void Update()
    {
        base.Update();
        _statusUI.UpdateEnemyUI(this);
        _statusUI.transform.position = Camera.main.WorldToScreenPoint(transform.position + _uiPos);
    }
}