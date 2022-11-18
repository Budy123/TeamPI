using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class CharacterBtn : MonoBehaviour, IPointerClickHandler
{
    //1: Archer, 2: Berserker, 3: Knight, 4: Wizard, 5: Shaman, 6: Wiseman
    [Range(0, 6)] [SerializeField] private int _casterID;
    public int _CasterID { get { return _casterID; } }

    [SerializeField] private bool _isPicked = false;
    public bool _IsPicked { get { return _isPicked; } }

    [SerializeField] private GameObject _gradation = null;

    private void Update()
    {
    }

    private void Select()
    {
        if (!_isPicked)
        {
            _gradation.SetActive(false);
            _isPicked = true;
        }
        else if (_isPicked)
        {
            _gradation.SetActive(true);
            _isPicked = false;
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        Select();
    }
}
