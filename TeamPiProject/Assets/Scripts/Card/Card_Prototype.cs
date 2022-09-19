using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

abstract class Card_Prototype : MonoBehaviour
{
    public GameObject _image;
    
    //??
    //public Text _description;

    private string _cardName;
    private int _coast;

    void Update()
    {
        
    }

    public string CardName { get; set; }

    public int Coast { get; set; }

    public void description()
    {

    }
}
