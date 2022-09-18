using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class Tile : MonoBehaviour
{
    //***************Field****************//
    // Data
    [SerializeField] private Color defaultColor;
    private Color currentColor;
    public GameObject ObjectOnTile { get => objectOnTile; set => objectOnTile = value; }
    private GameObject objectOnTile;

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
