using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public enum Condition { PRE_TURN, PLAYER_TURN, ENEMY_TURN }

public class TurnManager : SingleTone<TurnManager>
{
    public Condition _curTurn;

    [SerializeField] private int _round = 1;
    public int _Round => _round;


    public void Start()
    {
        _curTurn = Condition.PLAYER_TURN;
        _round = 1;
    }

    public void SetPlayerTurn()
    {
        _curTurn = Condition.PLAYER_TURN;
        DataController._Instance.SetAP(DataController._Instance._MaxAP);
        DataController._Instance.ComsumeAP(0);
    }

    public void SetEnemyTurn()
    {
        _curTurn = Condition.ENEMY_TURN;
		PathFinder._Instance.ClearFixedNodes();
		++_round;
    }
}
