using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyTraceState : EnemyState
{
	public override void BeginState(Enemy _enemy)
	{
        //PathFinder._Instance.ClearFixedNodes();
        TracePlayer(_enemy);
        _enemy.ChangeState(new EnemyReadyState(), _enemy);
		EnemyManager._Instance.RegistEndedTurn();
	}

	public override void EndState(Enemy _enemy)
	{
        VisualizeAttackRange(_enemy);
    }

	public override void EnemyUpdate(Enemy _enemy)
	{
    }

	public virtual void TracePlayer(Enemy _enemy)
	{
        Tile tile = TargetTile(_enemy);
        _enemy.RegistTargetForMoving(tile);

        Debug.Log("TracePlayer");
    }

    public virtual Tile TargetTile(Enemy _enemy)
    {
        PlayerCharacter target = FindShortestC(_enemy);
        PathFinder.Node[,] nodes = PathFinder._Instance.CalculateMovableRange(_enemy.transform.position, PathFinder._Instance._maxRoadLenght);

        int x = (int)Mathf.Round(target.transform.position.x - _enemy.transform.position.x);
        int y = (int)Mathf.Round(target.transform.position.y - _enemy.transform.position.y);

        PathFinder.Pos objPos = new PathFinder.Pos(x, y);

        PathFinder._Instance.CalculatePath(nodes, new PathFinder.Pos(0,0), objPos, PathFinder._Instance._maxRoadLenght, true);
        
        return PathFinder._Instance._finalList[1]._tile;
    }

    public virtual PlayerCharacter FindShortestC(Enemy _enemy)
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

    public virtual void VisualizeAttackRange(Enemy _enemy)
    {
        List<string> _string = new List<string>();
        _string.Add("Enemy");

        PathFinder.Node[,] nodes = PathFinder._Instance.CalculateMovableRange(_enemy._CurTile.transform.position, PathFinder._Instance._maxRoadLenght);
        PathFinder._Instance.DrawRange(nodes, DataController._Instance._enemyRangeTile, _enemy._Distance, true, _string, true);

        Debug.Log("VisualizeAttackRange");
    }
}
