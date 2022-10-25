using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum Condition { START, PLAYER_TURN, ENEMY_TURN }

public class TurnManager : SingleTone<TurnManager>
{
    public Condition _state;
    public int _round = 0;

    public void Start()
    {
        _state = Condition.START;
        _round = 0;
    }

    public void Update()
    {
    }

    public void SetPlayerTurn()
    {
        _state = Condition.PLAYER_TURN;
        _round++;
    }

    public void SetEnemyTurn()
    {
        _state = Condition.ENEMY_TURN;
    }
}
