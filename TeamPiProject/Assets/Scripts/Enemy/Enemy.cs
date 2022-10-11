using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Enemy : Character
{
    [Header("UI Option")]
    [SerializeField] public StatusUI _statusUI;
    [SerializeField] private Sprite _facecut;

    protected override void Start()
    {
        base.Start();
        _statusUI.UpdateEnemyUI(this);
    }
}
