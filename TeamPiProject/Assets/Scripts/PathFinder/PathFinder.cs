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

    [SerializeField] private SpriteRenderer[] _tileRenderers;

    //------------------클래스--------------------//
    public class Pos
    {
        public int _x, _y;
        public Pos(int x, int y) { _x = x; _y = y; }
    }

    public class Node
    {
        public Pos pos;
        public int _G, _H;
        public int _F { get { return _G + _H; } }
        public bool _isPass; // 통과 가능한지 여부
        public GameObject _obj;

        public Node(int x, int y, bool pass, GameObject obj) { pos = new Pos(x,y); _isPass = pass; _obj = obj; }
    }

    //------------------메소드--------------------//

    public Node[,] CalculateMovableRange(Vector3 origin, int tileCount)
    {
        int xCount = 2 * tileCount; // 최대 x타일 수는 xCount * 2 + 1
        int yCount = tileCount; // // 최대 y타일 수는 yCount * 2 + 1
        int topLeftX = yCount - xCount; // 범위 내 타일 중, 가장 윗 줄의 가장 왼쪽 타일

        origin += _mapPos; // 맵의 위치에 따른 보정

        //List<Node> list = new List<Node>();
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
                        int calX = (x + xCount - y) / 2;
                        int calY = y + yCount;
                        nodes[calX, calY] = new Node(x, y, obj.GetComponent<Tile>()._ObjectOnTile != null, obj);
                    }
                }
            }
        }

        return nodes;
    }

    /*public List<Node> CalculatePath(List<Node> nodes, Node origin, Node target)
    {
        
    }*/

    private void Update()
    {
        for (int i = 0; i < _tileRenderers.Length; i++)
        {
            _tileRenderers[i].color = Color.white;
        }

        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit2D hit = Physics2D.GetRayIntersection(ray, 10, _tileLayer);
        if(hit.collider != null)
        {
            Node[,] m = CalculateMovableRange(hit.transform.position, 2);
            for (int i = 0; i < m.GetLength(0); i++)
            {
                for(int j = 0; j < m.GetLength(1); j++)
                {
                    if(m[i, j] != null)
                        m[i, j]._obj.GetComponent<SpriteRenderer>().color = Color.red;
                }
                
            }
        }
        
        
    }
}
