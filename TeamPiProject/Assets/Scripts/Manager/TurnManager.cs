using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TurnManager : SingleTone<TurnManager>
{
    [Header("UI Option")]
    [SerializeField] private GameObject _enemyTurn;

    private bool _whoseTurn = false; //현재 턴 (플레이어:0 / 적:1)

    ProductionUI _ui;

    public void EndTurnBtn()
    {
        SetEnemyTurn();
        _ui.ActiveFadeOut(_enemyTurn);
    }

    public void SetPlayerTurn()
    {
        _whoseTurn = false;
    }

    public void SetEnemyTurn()
    {
        _whoseTurn = true;
    }
}
