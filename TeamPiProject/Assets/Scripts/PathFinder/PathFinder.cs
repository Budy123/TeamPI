using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PathFinder : SingleTone<PathFinder>
{
    //------------------필드--------------------//
    // 확장성을 고려해 육각형 타일의 모양을 결정
    enum HexagonType { FlatTop, PointTop };
    private HexagonType _hexagonType = HexagonType.PointTop;

    // 타일 레이어
    [SerializeField] private LayerMask _tileLayer;
    [SerializeField] private Vector3 _mapPos;
    public Vector3 _MapPos { get { return _mapPos; } }

    // 맵 크기
    [SerializeField] private int _mapWidth;
    [SerializeField] private int _mapHeight;

    // 노드 데이터
    public List<Node> _finalList;
    private Node[,] _mapNodes;
    public readonly int _maxRoadLenght = 8; // 최대 이동 가능 거리
    private List<Node> _fixedNodes = new List<Node>();

    // 디버그
    [SerializeField] private GameObject _start;
    [SerializeField] private GameObject _end;
    [SerializeField] private Tile[] _tiles;

    //------------------클래스--------------------//
    [System.Serializable]
    public class Pos
    {
        public int _x, _y;
        public Pos(int x, int y) { _x = x; _y = y; }
        public static Pos operator +(Pos p1, Pos p2) { return new Pos(p1._x + p2._x, p1._y + p2._y); }
        public static Pos operator +(Pos p1, Vector3 p2) { return new Pos((int)(p1._x + p2.x), (int)(p1._y + Mathf.RoundToInt(p2.y))); }
    }

    [System.Serializable]
    public class Node
    {
        public Pos _pos;
        public int _G, _H;
        public int _F { get { return _G + _H; } }
        public bool _isPass; // 통과 가능한지 여부
        public Tile _tile;
        public Node _parentNode;

        public Node(float x, float y, bool pass, Tile tile)
        {
            _pos = new Pos(Mathf.RoundToInt(x), Mathf.RoundToInt(y));
            _isPass = pass;
            _tile = tile;
        }
    }

    //------------------메소드--------------------//
    private void Start()
    {
        //_mapNodes = CalculateMovableRange(_start.transform.position, _maxRoadLenght);
        _finalList = new List<Node>();
    }

    // 입력한 TileCount 범위 내의 이동 가능한 범위를 계산
    public Node[,] CalculateMovableRange(Vector3 origin, int tileCount)
    {
        int xCount = 2 * tileCount; // 최대 x타일 수는 xCount * 2 + 1
        int yCount = tileCount; // // 최대 y타일 수는 yCount * 2 + 1
        int topLeftX = yCount - xCount; // 범위 내 타일 중, 가장 윗 줄의 가장 왼쪽 타일

        origin += _mapPos; // 맵의 위치에 따른 보정

        int length = yCount * 2 + 1;
        Node[,] nodes = new Node[length, length];

        for (int y = yCount; y >= -yCount; y--)
        {
            int usingY = (y >= 0) ? y : -y;
            int initX = usingY - tileCount + topLeftX; // x 시작 값 지정용
            for (int x = initX; x <= -initX; x += 2)
            {
                Collider2D[] objs = Physics2D.OverlapCircleAll(new Vector2(origin.x + x, origin.y + y), 0.05f, _tileLayer); // 해당 위치 타일 검사
                for (int objIndex = 0; objIndex < objs.Length; objIndex++)
                {
                    if (objs[objIndex].gameObject.layer == LayerMask.NameToLayer("Interactable") && objs[objIndex].gameObject.CompareTag("Tile")) // 타일이 있는가
                    {
                        Tile tile = objs[objIndex].gameObject.GetComponent<Tile>();
                        int calX = (int)((x + xCount - y) * 0.5f);
                        int calY = y + yCount;
                        nodes[calX, calY] = new Node(x, y, tile._ObjectOnTile == null, tile);
                    }
                }
            }
        }

        return nodes;
    }

    public PlayerCharacter WhichInDistance(Vector3 origin, int tileCount)
    {
        int xCount = 2 * tileCount; // 최대 x타일 수는 xCount * 2 + 1
        int yCount = tileCount; // // 최대 y타일 수는 yCount * 2 + 1
        int topLeftX = yCount - xCount; // 범위 내 타일 중, 가장 윗 줄의 가장 왼쪽 타일

        origin += _mapPos; // 맵의 위치에 따른 보정

        int length = yCount * 2 + 1;
        Node[,] nodes = new Node[length, length];

        for (int y = yCount; y >= -yCount; y--)
        {
            int usingY = (y >= 0) ? y : -y;
            int initX = usingY - tileCount + topLeftX; // x 시작 값 지정용
            for (int x = initX; x <= -initX; x += 2)
            {
                Collider2D[] objs = Physics2D.OverlapCircleAll(new Vector2(origin.x + x, origin.y + y), 0.05f, _tileLayer); // 해당 위치 타일 검사
                for (int objIndex = 0; objIndex < objs.Length; objIndex++)
                {
                    if (objs[objIndex].gameObject.layer == LayerMask.NameToLayer("Interactable") && objs[objIndex].gameObject.CompareTag("Tile")) // 타일이 있는가
                    {
                        Tile tile = objs[objIndex].gameObject.GetComponent<Tile>();
                        if(tile._ObjectOnTile != null && tile._ObjectOnTile.CompareTag("Player"))
                        {
                            PlayerCharacter obj = tile._ObjectOnTile.GetComponent<PlayerCharacter>();
                            return obj;
                        }
                    }
                }
            }
        }
        return null;
    }

    public Enemy EnemyInDistance(Vector3 origin, int tileCount)
    {
        int xCount = 2 * tileCount; // 최대 x타일 수는 xCount * 2 + 1
        int yCount = tileCount; // // 최대 y타일 수는 yCount * 2 + 1
        int topLeftX = yCount - xCount; // 범위 내 타일 중, 가장 윗 줄의 가장 왼쪽 타일

        origin += _mapPos; // 맵의 위치에 따른 보정

        int length = yCount * 2 + 1;
        Node[,] nodes = new Node[length, length];

        for (int y = yCount; y >= -yCount; y--)
        {
            int usingY = (y >= 0) ? y : -y;
            int initX = usingY - tileCount + topLeftX; // x 시작 값 지정용
            for (int x = initX; x <= -initX; x += 2)
            {
                Collider2D[] objs = Physics2D.OverlapCircleAll(new Vector2(origin.x + x, origin.y + y), 0.05f, _tileLayer); // 해당 위치 타일 검사
                for (int objIndex = 0; objIndex < objs.Length; objIndex++)
                {
                    if (objs[objIndex].gameObject.layer == LayerMask.NameToLayer("Interactable") && objs[objIndex].gameObject.CompareTag("Tile")) // 타일이 있는가
                    {
                        Tile tile = objs[objIndex].gameObject.GetComponent<Tile>();
                        if (tile._ObjectOnTile != null && tile._ObjectOnTile.CompareTag("Enemy"))
                        {
                            Enemy obj = tile._ObjectOnTile.GetComponent<Enemy>();
                            return obj;
                        }
                    }
                }
            }
        }
        return null;
    }

    // 경로 계산
    public void CalculatePath(Node[,] nodes, Pos origin, Pos target, int range, bool ignoreObstacle = false)
    {
        int tileCount = range;
        int xCount = 2 * tileCount; // 최대 x타일 수는 xCount * 2 + 1
        int yCount = tileCount;

        /*origin += _mapPos;
        target += _mapPos;*/

        int differenceTO_y = target._y - origin._y;                         // target - origin
        int ty = tileCount + differenceTO_y;                                // target의 y인덱스
        int tx = tileCount + (target._x - (origin._x + differenceTO_y));    // target의 x인덱스
        int correcValue = (target._x - origin._x) - differenceTO_y;         // 보정 값

        if ((int)(nodes.GetLength(0) * 0.5f) > tileCount) return;

        Node startNode = nodes[tileCount, tileCount];                       // 시작 노드는 항상 (tileCount, tileCount)임
        Node endNode = nodes[tx - (int)(correcValue * 0.5f), ty];           // 타겟 노드는 tx를 보정해야 함.

        List<Node> openList = new List<Node>() { startNode };
        List<Node> closeList = new List<Node>();
        _finalList.Clear();

        if (endNode._isPass || ignoreObstacle)
        {
			Node curNode;
			while (openList.Count > 0)
			{
				// 현재 노드 설정
				curNode = openList[0];
				for (int i = 0; i < openList.Count; i++)
				{
					// F가 작거나 F가 같고 H가 작으면 통과
					if (openList[i]._F < curNode._F || openList[i]._F == curNode._F && openList[i]._H < curNode._H)
						curNode = openList[i];
				}
				openList.Remove(curNode);
				closeList.Add(curNode);

				// 목표 노드에 도달했다면
				if (curNode == endNode)
				{
					Node node = endNode;
					while (node != startNode) // 경로 노드를 역순으로 Add
					{
						_finalList.Add(node);
						node = node._parentNode;
					}
					_finalList.Add(startNode);
					_finalList.Reverse(); // 반전하여 startNode~endNode의 경로를 생성

					return;
				}

				Pos rightUp = new Pos(curNode._pos._x + 1, curNode._pos._y + 1);    // ↗
				Pos right = new Pos(curNode._pos._x + 2, curNode._pos._y);          // →
				Pos rightDown = new Pos(curNode._pos._x + 1, curNode._pos._y - 1);  // ↘
				Pos leftUp = new Pos(curNode._pos._x - 1, curNode._pos._y + 1);     // ↖
				Pos left = new Pos(curNode._pos._x - 2, curNode._pos._y);           // ←
				Pos leftDown = new Pos(curNode._pos._x - 1, curNode._pos._y - 1);   // ↙
				AddOpenList(curNode, origin, endNode, rightUp, nodes, closeList, openList, tileCount, ignoreObstacle);     // ↗
				AddOpenList(curNode, origin, endNode, right, nodes, closeList, openList, tileCount, ignoreObstacle);       // →
				AddOpenList(curNode, origin, endNode, rightDown, nodes, closeList, openList, tileCount, ignoreObstacle);   // ↘
				AddOpenList(curNode, origin, endNode, leftDown, nodes, closeList, openList, tileCount, ignoreObstacle);    // ↙
				AddOpenList(curNode, origin, endNode, left, nodes, closeList, openList, tileCount, ignoreObstacle);        // ←
				AddOpenList(curNode, origin, endNode, leftUp, nodes, closeList, openList, tileCount, ignoreObstacle);      // ↖
			}
		}
    }

    private void AddOpenList(Node curNode, Pos origin, Node targetNode, Pos pos, Node[,] nodes, List<Node> close, List<Node> open, int tileCount, bool ignoreObstacle)
    {
        int xCount = 2 * tileCount; // 최대 x타일 수는 xCount * 2 + 1
        int yCount = tileCount;
        int calX = (pos._x + xCount - pos._y) / 2;
        int calY = pos._y + yCount;

        Vector3 vec = nodes[tileCount, tileCount]._tile.transform.position + _mapPos;
        Pos worldOrigin = new Pos((int)vec.x, (int)vec.y);

        if (nodes[calX, calY] == null                                                   // 존재하지 않거나
            || IsOutOfRange(_mapWidth, _mapHeight, origin + pos, worldOrigin)           // 맵 바깥이거나
            ||(!ignoreObstacle && (!nodes[calX, calY]._isPass || !nodes[calX,calY]._tile._tileIsActive))    // 지나갈 수 없는 타일이거나
            || close.Contains(nodes[calX, calY]))                                       // 닫힌 리스트에 들어간 노드라면
            return;

        Node neighbor = nodes[calX, calY];
        /*int posX = origin._x + pos._x;
        int posY = origin._y + pos._y;

        int differenceTO_y = posY - origin._y;                         // target - origin
        int ty = tileCount + differenceTO_y;                           // target의 y인덱스
        int tx = tileCount + (posX - (origin._x + differenceTO_y));    // target의 x인덱스
        int correcValue = (posX - origin._x) - differenceTO_y;         // 보정 값

        if (IsOutOfRange(_mapWidth, _mapHeight, origin + pos)               // 맵 바깥이거나
            || !nodes[tx - (int)(correcValue * 0.5f), ty]._isPass           // 지나갈 수 없는 타일이거나
            || close.Contains(nodes[tx - (int)(correcValue * 0.5f), ty]))   // 닫힌 리스트에 들어간 노드라면
            return;

        Node neighbor = nodes[tx - (int)(correcValue * 0.5f), ty];*/

        int moveCost = curNode._G + (Mathf.Abs(Mathf.Abs(pos._x) - Mathf.Abs(curNode._pos._x)) * 10); // 방향에 따른 이동 코스트 계산

        if (neighbor._G > moveCost || !open.Contains(neighbor))
        {
            neighbor._G = moveCost;
            neighbor._H = (Mathf.Abs(neighbor._pos._x - targetNode._pos._x) + Mathf.Abs(neighbor._pos._y - targetNode._pos._y)) * 10;
            neighbor._parentNode = curNode;

            open.Add(neighbor);
        }
    }

    public bool IsOutOfRange(int width, int height, Pos pos, Pos originWorld)
    {
        Pos coor = pos + originWorld;

        int wCount = width - ((coor._y > 0) ? coor._y : -coor._y); // Width - |y|. y값에 따른 너비
        int halfHeight = (int)(height * 0.5f); // 높이의 절반
        int upHalfWidth = (int)Mathf.Ceil(wCount * 0.5f); // y값에 따른 너비의 절반
        int downHalfWidth = (int)Mathf.Floor(wCount * 0.5f); // y값에 따른 너비의 절반
        int wCorrec = wCount - upHalfWidth;

        if (coor._y < -halfHeight || coor._y > halfHeight) // 지정된 높이를 넘어갔을 경우
            return true;
        else if (coor._x < -width || coor._x > width)
        //else if (coor._x < -(wCorrec + downHalfWidth) || coor._x > (wCorrec + downHalfWidth)) // y값에 따른 너비를 넘어갔을 경우
            return true;
        else // 범위 내에 있을 경우
            return false;
    }

    // 길찾기 알고리즘을 적용해 이동 가능한 범위를 계산
    public List<Node> GetMovableRangeBasePathFinding(Node[,] nodes, int range, bool usePass)
    {
        List<Node> result = new List<Node>();
        int origin = (int)(nodes.GetLength(0) * 0.5f);

        for (int i = 0; i < nodes.GetLength(0); i++)
        {
            for (int j = 0; j < nodes.GetLength(1); j++)
            {
                if (nodes[i, j] != null && (nodes[i, j]._isPass || !usePass) && nodes[i,j]._tile._tileIsActive)
                {
                    CalculatePath(nodes, nodes[origin, origin]._pos, nodes[i, j]._pos, _maxRoadLenght, !usePass);
                    if (_finalList.Count - 1 <= range && _finalList.Count > 0)
                        result.Add(nodes[i, j]);
                }
            }
        }

        return result;
    }

    // 모든 타일을 기본 색상으로 변경
    public void DrawTileDeafult()
    {
        for (int i = 0; i < _tiles.Length; i++)
        {
            //_tiles[i].ChangeColor(_tiles[i]._DefaultColor);
            /*bool isNotExist = true;
            for(int fi = 0; fi < _fixedNodes.Count; fi++)
            {
				if (_fixedNodes[fi]._tile == _tiles[i])
                {
                    isNotExist = false;
                    break;
                }
			}
            if(isNotExist) // 고정된 노드가 아니라면*/
				_tiles[i].ChangeSprite(_tiles[i]._DefaultSprite);
		}
    }

    // 해당하는 범위 내의 타일을 지정한 스프라이트로 변경
    public void DrawRange(Node[,] nodes, Sprite drawSprite, int range, bool usePass, List<string> nonDrawObjTag, bool fixNodes = false)
    {
        DrawTileDeafult();

/*        for (int i = 0; i < _tiles.Length; i++)
        {
            //_tiles[i].ChangeColor(_tiles[i]._DefaultColor);
            _tiles[i].ChangeSprite(_tiles[i]._DefaultSprite);
		}*/

        List<Node> activeNodes = GetMovableRangeBasePathFinding(nodes, range, usePass);

        for (int i = 0; i < activeNodes.Count; i++)
        {
            if (nonDrawObjTag == null || activeNodes[i]._tile._ObjectOnTile == null || !nonDrawObjTag.Contains(activeNodes[i]._tile._ObjectOnTile.tag))
            {
				//activeNodes[i]._tile.ChangeColor(drawColor);
				activeNodes[i]._tile.ChangeSprite(drawSprite);
                if (fixNodes)
                {
                    activeNodes[i]._tile._DefaultSprite = drawSprite;
					_fixedNodes.Add(activeNodes[i]);
				}
			}
		}
    }

    // 이동 가능한 타일을 구하고, 그 후 Draw
    public void ProcMovableRange(int range, Sprite drawSprite, bool usePass, List<string> nonDrawObjTag)
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit2D hit = Physics2D.GetRayIntersection(ray, 20, _tileLayer);

        if (hit.collider != null)
        {
            Node[,] nodes = CalculateMovableRange(hit.transform.position, _maxRoadLenght);
            DrawRange(nodes, drawSprite, range, usePass, nonDrawObjTag);
        }
    }

    private void FixNodes(List<Node> nodes)
    {
        for(int i = 0; i < nodes.Count; i++)
        {
            if (!_fixedNodes.Contains(nodes[i]))
            {
				_fixedNodes.Add(nodes[i]);
			}
                
		}
    }

    public void ClearFixedNodes()
    {
        for(int i = 0; i < _fixedNodes.Count; i++)
        {
            _fixedNodes[i]._tile._DefaultSprite = DataController._Instance._defaultTile;
        }
        _fixedNodes.Clear();;
		DrawTileDeafult();
	}

    private void Update()
    {
        //ProcMovableRange(2, Color.red);

        /*Pos spos = new Pos((int)_start.transform.position.x, (int)(_start.transform.position.y + _mapPos.y));
        Pos epos = new Pos((int)_end.transform.position.x, (int)(_end.transform.position.y + _mapPos.y));
        _mapNodes = CalculateMovableRange(_start.transform.position, 2);
        CalculatePath(_mapNodes, spos, epos, 2);*/
    }

    private void OnDrawGizmos()
    {
        if (_finalList.Count != 0)
        {
            for (int i = 0; i < _finalList.Count - 1; i++)
                Gizmos.DrawLine(new Vector2(_finalList[i]._tile.transform.position.x, _finalList[i]._tile.transform.position.y),
                    new Vector2(_finalList[i + 1]._tile.transform.position.x, _finalList[i + 1]._tile.transform.position.y));
        }
    }
}
