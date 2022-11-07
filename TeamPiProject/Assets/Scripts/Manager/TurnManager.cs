using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public enum Condition { PRE_TURN, PLAYER_TURN, ENEMY_TURN }

public class TurnManager : SingleTone<TurnManager>
{
    public Condition _state;

    [SerializeField] private int _round = 0;
    public int _Round => _round;


    public void Start()
    {
        _state = Condition.PRE_TURN;
        _round = 0;
    }

    private void Awake()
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
