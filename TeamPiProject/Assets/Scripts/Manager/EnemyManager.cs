using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyManager : SingleTone<EnemyManager>
{
    public List<Enemy> _curEnemyList = new List<Enemy>();

    private int _turnEndEnemies = 0;

    public void RegistEndedTurn()
    {
        _turnEndEnemies++;
        if(_turnEndEnemies >= _curEnemyList.Count)
        {
            _turnEndEnemies = 0;
			TurnManager._Instance.SetPlayerTurn();
		}
	}

    public void EnemyDead(Enemy curEnemy)
    {
        Enemy enemy = curEnemy;
        var List = _curEnemyList;
        enemy._CurTile._ObjectOnTile = null;
        enemy._CurTile = null;
        _curEnemyList.Remove(enemy);
        DestroyImmediate(enemy.gameObject);
    }
}
