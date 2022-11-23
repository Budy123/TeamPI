using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyTraceState : EnemyState
{
	public override void BeginState(Enemy _enemy)
	{

    }

	public override void EndState(Enemy _enemy)
	{
    }

	public override void EnemyUpdate(Enemy _enemy)
	{
		if(TurnManager._Instance._curTurn == Condition.ENEMY_TURN)
        {
            TracePlayer(_enemy);
            _enemy.ChangeState(new EnemyReadyState());
            TurnManager._Instance.SetPlayerTurn();
        }
	}

	public virtual void TracePlayer(Enemy _enemy)
	{
        PlayerCharacter target;
        target = FindShortestC(_enemy);
        List<PathFinder.Node> path = new List<PathFinder.Node>();
        //가장 가까운 타켓으로 가는 최단 경로 탐색? 한 칸 이동?

        PathFinder.Node[,] nodes = PathFinder._Instance.CalculateMovableRange(_enemy.transform.position, PathFinder._Instance._maxRoadLenght);
        List<PathFinder.Node> list = PathFinder._Instance.GetMovableRangeBasePathFinding(nodes, _enemy._MoveCount, true);
        _enemy.RegistTargetForMoving(list[0]._tile);

        Debug.Log("TracePlayer");
    }

    public PlayerCharacter FindShortestC(Enemy _enemy)
    {
        List<GameObject> foundObjects = new List<GameObject>(GameObject.FindGameObjectsWithTag("Character"));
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
}
