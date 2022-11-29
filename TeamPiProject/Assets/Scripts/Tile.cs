using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Tile : MonoBehaviour
{
    //***************Field****************//
    // Data
    [SerializeField] private Color _defaultColor; // 기본 타일 색
    
    public Color _DefaultColor { get { return _defaultColor; }}
    private Color _currentColor; // 현재 타일 색
    [SerializeField] private Sprite _defaultSprite; // 기본 타일 스프라이트
    public Sprite _DefaultSprite { get { return _defaultSprite; } set { _defaultSprite = value; } }
    private Sprite _currentSprite; // 현재 타일 스프라이트
    public enum TileType { Normal, Selected}
    public Dictionary<TileType, Sprite> tileSprite;


    public GameObject _ObjectOnTile { get => _objectOnTile; set => _objectOnTile = value; }
    [SerializeField] private GameObject _objectOnTile; // 타일 위 오브젝트


    public bool _tileIsActive;
    public Vector2 _size;

    // Status In Game

    // Reference
    private SpriteRenderer _rend;
    private BoxCollider2D _coll;

	//***************Member****************//
	private void Awake()
	{
		_objectOnTile = null;
		_defaultSprite = DataController._Instance._defaultTile;
	}

	private void Start()
    {
        _rend = GetComponent<SpriteRenderer>();
        _coll = GetComponent<BoxCollider2D>();
        //ChangeColor(_defaultColor);
        ChangeSprite(_defaultSprite);
        _tileIsActive = (_rend.sprite != null);
		_rend.size = _size;
	}

    /*public void ChangeColor(Color color)
    {
        _rend.color = color;
        _currentColor = color;
    }*/

    public void ChangeSprite(Sprite sprite)
    {
        _rend.sprite = sprite;
        _currentSprite = sprite;
        _tileIsActive = (sprite != null);
    }

    public bool IsExistOnTile() => _objectOnTile != null;
}
