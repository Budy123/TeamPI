using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_Spirit_TraceState : EnemyTraceState
{
    public override void BeginState(Enemy _enemy)
    {
        //PathFinder._Instance.ClearFixedNodes();
        TracePlayer(_enemy);
        _enemy.ChangeState(_enemy._readyState, _enemy);
		EnemyManager._Instance.RegistEndedTurn();
	}

    public override void EndState(Enemy _enemy)
    {
        VisualizeAttackRange(_enemy);
    }

    public override void EnemyUpdate(Enemy _enemy)
    {
    }

    public override void TracePlayer(Enemy _enemy)
    {
        Tile tile = TargetTile(_enemy);
        _enemy.RegistTargetForMoving(tile);

        Debug.Log("TracePlayer");
    }

    public override Tile TargetTile(Enemy _enemy)
    {
        PlayerCharacter target = FindShortestC(_enemy);
        PathFinder.Node[,] nodes = PathFinder._Instance.CalculateMovableRange(_enemy.transform.position, PathFinder._Instance._maxRoadLenght);

        int x = (int)Mathf.Round(target.transform.position.x - _enemy.transform.position.x);
        int y = (int)Mathf.Round(target.transform.position.y - _enemy.transform.position.y);

        PathFinder.Pos objPos = new PathFinder.Pos(x, y);

        PathFinder._Instance.CalculatePath(nodes, new PathFinder.Pos(0, 0), objPos, PathFinder._Instance._maxRoadLenght, true);

        return PathFinder._Instance._finalList[1]._tile;
    }

    public override PlayerCharacter FindShortestC(Enemy _enemy)
    {
        List<GameObject> foundObjects = new List<GameObject>(GameObject.FindGameObjectsWithTag("Player"));
        List<PlayerCharacter> foundChar = new List<PlayerCharacter>();
        PlayerCharacter character;
        float shortDis;

        for (int i = 0; i < foundObjects.Count; i++)
            foundChar.Add(foundObjects[i].GetComponent<PlayerCharacter>());

        shortDis = Vector3.Distance(_enemy.transform.position, foundChar[0].transform.position);
        character = foundChar[0];

        foreach (PlayerCharacter shortest in foundChar)
        {
            float Distance = Vector3.Distance(_enemy.transform.position, shortest.transform.position);

            if (Distance < shortDis)
            {
                character = shortest;
                shortDis = Distance;
            }
        }
        return character;
    }

    public override void VisualizeAttackRange(Enemy enemy)
    {
        List<string> _string = new List<string>();
        _string.Add("Enemy");

        int value = enemy._isMoving ? 1 : 0;

        if (enemy._isTargetInDistance(value))
        {
			Character obj = PathFinder._Instance.WhichInDistance(enemy.transform.position, enemy._Distance + value); // 이동이 수 프레임 단위로 이뤄지므로, 보정해주기 위해 Distnace +1
			PathFinder.Node[,] nodes = PathFinder._Instance.CalculateMovableRange(obj.transform.position, PathFinder._Instance._maxRoadLenght);
            PathFinder._Instance.DrawRange(nodes, DataController._Instance._enemyRangeTile, 1, false, _string, true);
        }


        Debug.Log("VisualizeAttackRange");
    }
}
