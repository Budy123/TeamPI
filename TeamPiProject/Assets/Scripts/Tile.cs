using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class Tile : MonoBehaviour
{
    //***************Field****************//
    // Data
    [SerializeField] private Color defaultColor; // 기본 타일 색
    private Color currentColor; // 현재 타일 색
    public GameObject ObjectOnTile { get => objectOnTile; set => objectOnTile = value; }
    private GameObject objectOnTile; // 타일 위 오브젝트

    // Status In Game

    // Reference
    private SpriteRenderer rend;
    private BoxCollider2D coll;

    //***************Member****************//
    private void Start()
    {
        rend = GetComponent<SpriteRenderer>();
        coll = GetComponent<BoxCollider2D>();
        ChangeColor(defaultColor);
        objectOnTile = null;
    }

    private void ChangeColor(Color color)
    {
        rend.color = color;
        currentColor = color;
    }
    
    public bool IsExistOnTile() => objectOnTile != null;
}
