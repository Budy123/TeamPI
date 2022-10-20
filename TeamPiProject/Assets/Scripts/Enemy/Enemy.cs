using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Enemy : Character
{
    [Header("UI Option")]
    [SerializeField] public StatusUI _statusUI;

    protected override void Update()
    {
        base.Update();
        _statusUI.UpdateEnemyUI(this);
    }
}