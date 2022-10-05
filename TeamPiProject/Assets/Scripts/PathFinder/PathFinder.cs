using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PathFinder : MonoBehaviour
{
    //------------------필드--------------------//
    // 확장성을 고려해 육각형 타일의 모양을 결정
    enum HexagonType { FlatTop, PointTop};
    private HexagonType _hexagonType = HexagonType.PointTop;

    // 타일 레이어
    [SerializeField] private LayerMask _tileLayer;
    [SerializeField] private Vector3 _mapPos;

    // 맵 크기
    [SerializeField] private int _mapWidth;
    [SerializeField] private int _mapHeight;

    // 노드 데이터
    [SerializeField] private List<Node> _finalList;
    private Node[,] _mapNodes;
    [SerializeField] private const int _maxRoadLenght = 6;

    // 디버그
    [SerializeField] private GameObject _start;
    [SerializeField] private GameObject _end;
    [SerializeField] private SpriteRenderer[] _tileRenderers;

    //------------------클래스--------------------//
    [System.Serializable]
    public class Pos
    {
        public int _x, _y;
        public Pos(int x, int y) { _x = x; _y = y; }
        public static Pos operator+(Pos p1, Pos p2) { return new Pos(p1._x + p2._x, p1._y + p2._y); }
        public static Pos operator+(Pos p1, Vector3 p2) { return new Pos((int)(p1._x + p2.x), (int)(p1._y + Mathf.RoundToInt(p2.y))); }
    }

    [System.Serializable]
    public class Node
    {
        public Pos _pos;
        public int _G, _H;
        public int _F { get { return _G + _H; } }
        public bool _isPass; // 통과 가능한지 여부
        public GameObject _obj;
        public Node _parentNode;

        public Node(float x, float y, bool pass, GameObject obj) 
        { 
            _pos = new Pos(Mathf.RoundToInt(x), Mathf.RoundToInt(y)); 
            _isPass = pass; 
            _obj = obj;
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
                for(int objIndex = 0; objIndex < objs.Length; objIndex++)
                {
                    if (objs[objIndex].gameObject.layer == LayerMask.NameToLayer("Interactable")) // 타일이 있는가
                    {
                        GameObject obj = objs[objIndex].gameObject;
                        int calX = (int)((x + xCount - y) * 0.5f);
                        int calY = y + yCount;
                        nodes[calX, calY] = new Node(x, y, obj.GetComponent<Tile>()._ObjectOnTile == null, obj);
                    }
                }
            }
        }

        return nodes;
    }

    // 경로 계산
    public void CalculatePath(Node[,] nodes, Pos origin, Pos target)
    {
        int tileCount = _maxRoadLenght;
        int xCount = 2 * tileCount; // 최대 x타일 수는 xCount * 2 + 1
        int yCount = tileCount;

        /*origin += _mapPos;
        target += _mapPos;*/

        int differenceTO_y = target._y - origin._y;                         // target - origin
        int ty = tileCount + differenceTO_y;                                // target의 y인덱스
        int tx = tileCount + (target._x - (origin._x + differenceTO_y));    // target의 x인덱스
        int correcValue = (target._x - origin._x) - differenceTO_y;         // 보정 값

        Node startNode = nodes[tileCount, tileCount];                       // 시작 노드는 항상 (tileCount, tileCount)임
        Node endNode = nodes[tx - (int)(correcValue * 0.5f), ty];           // 타겟 노드는 tx를 보정해야 함.

        if(endNode == null)
        {
            Debug.LogError("dd");
        }

        List<Node> openList = new List<Node>() { startNode };
        List<Node> closeList = new List<Node>();
        _finalList.Clear();

        Node curNode;
        while(openList.Count > 0)
        {
            // 현재 노드 설정
            curNode = openList[0];
            for(int i = 0; i < openList.Count; i++)
            {
                // F가 작거나 F가 같고 H가 작으면 통과
                if (openList[i]._F < curNode._F || openList[i]._F == curNode._F && openList[i]._H < curNode._H)
                    curNode = openList[i];
            } 
            openList.Remove(curNode);
            closeList.Add(curNode);

            // 목표 노드에 도달했다면
            if(curNode == endNode)
            {
                Node node = endNode;
                while(node != startNode) // 경로 노드를 역순으로 Add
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
            AddOpenList(curNode, origin, endNode, rightUp, nodes, closeList, openList);     // ↗
            AddOpenList(curNode, origin, endNode, right, nodes, closeList, openList);       // →
            AddOpenList(curNode, origin, endNode, rightDown, nodes, closeList, openList);   // ↘
            AddOpenList(curNode, origin, endNode, leftDown, nodes, closeList, openList);    // ↙
            AddOpenList(curNode, origin, endNode, left, nodes, closeList, openList);        // ←
            AddOpenList(curNode, origin, endNode, leftUp, nodes, closeList, openList);      // ↖
        }
    }

    public void AddOpenList(Node curNode, Pos origin, Node targetNode, Pos pos, Node[,] nodes, List<Node> close, List<Node> open)
    {
        int tileCount = _maxRoadLenght;
        int xCount = 2 * tileCount; // 최대 x타일 수는 xCount * 2 + 1
        int yCount = tileCount;
        int calX = (pos._x + xCount - pos._y) / 2;
        int calY = pos._y + yCount;

        if (IsOutOfRange(_mapWidth, _mapHeight, origin + pos)   // 맵 바깥이거나
            || !nodes[calX, calY]._isPass                       // 지나갈 수 없는 타일이거나
            || close.Contains(nodes[calX, calY]))               // 닫힌 리스트에 들어간 노드라면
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

    public bool IsOutOfRange(int width, int height, Pos pos)
    {
        int wCount = width - ((pos._y > 0) ? pos._y : -pos._y); // Width - |y|. y값에 따른 너비
        int halfHeight = (int)(height * 0.5f); // 높이의 절반
        int upHalfWidth = (int)Mathf.Ceil(wCount * 0.5f); // y값에 따른 너비의 절반
        int downHalfWidth = (int)Mathf.Floor(wCount * 0.5f); // y값에 따른 너비의 절반
        int wCorrec = wCount - upHalfWidth;

        if (pos._y < -halfHeight || pos._y > halfHeight) // 지정된 높이를 넘어갔을 경우
            return true;
        else if (pos._x < -(wCorrec + downHalfWidth) || pos._x > (wCorrec + downHalfWidth)) // y값에 따른 너비를 넘어갔을 경우
            return true;
        else // 범위 내에 있을 경우
            return false;
    }

    

    private void Update()
    {
/*        for (int i = 0; i < _tileRenderers.Length; i++)
        {
            _tileRenderers[i].color = Color.white;
        }

        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit2D hit = Physics2D.GetRayIntersection(ray, 10, _tileLayer);
        if (hit.collider != null)
        {
            Node[,] m = CalculateMovableRange(hit.transform.position, 2);
            for (int i = 0; i < m.GetLength(0); i++)
            {
                for (int j = 0; j < m.GetLength(1); j++)
                {
                    if (m[i, j] != null && m[i, j]._isPass)
                        m[i, j]._obj.GetComponent<SpriteRenderer>().color = Color.red;
                }
            }
        }*/

        //Pos spos = new Pos((int)_start.transform.position.x, (int)(_start.transform.position.y + _mapPos.y));
        //Pos epos = new Pos((int)_end.transform.position.x, (int)(_end.transform.position.y + _mapPos.y));
        //_mapNodes = CalculateMovableRange(_start.transform.position, _maxRoadLenght);
        //CalculatePath(_mapNodes, spos, epos);
    }

    private void OnDrawGizmos()
    {
        if(_finalList.Count != 0)
        {
            for (int i = 0; i < _finalList.Count - 1; i++)
                Gizmos.DrawLine(new Vector2(_finalList[i]._obj.transform.position.x, _finalList[i]._obj.transform.position.y),
                    new Vector2(_finalList[i+1]._obj.transform.position.x, _finalList[i+1]._obj.transform.position.y));
        }
    }
}
