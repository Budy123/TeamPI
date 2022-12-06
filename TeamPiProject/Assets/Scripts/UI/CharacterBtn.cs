using FMODUnity;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class CharacterBtn : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
	//1: Berserker, 2: Archer, 3: Knight, 4: Wizard, 5: Shaman, 6: Wiseman
	[Range(0, 6)] [SerializeField] private int _casterID;
    public int _CasterID { get { return _casterID; } }

    [SerializeField] private bool _isPicked = false;
    public bool _IsPicked { get { return _isPicked; } }

    [SerializeField] private GameObject _gradation = null;
    [SerializeField] private GameObject _description = null;
    [SerializeField] private bool _isActive = false;


    [SerializeField] private SoundManager.SoundEventEmitter _emitter; 

    private void Select()
    {
        if (!_isPicked)
        {
            if(_casterID == 4)
            {
                ProductionUI._Instance.ActiveFadeOut(CharacterPickUI._Instance._wizardExeption);
                return;
            }
            else if (DontDestroyData._Instance._ChosenCaster.Count > 2)
            {
                ProductionUI._Instance.ActiveFadeOut(CharacterPickUI._Instance._overReadyUI);
                return;
            }
            _gradation.SetActive(false);
            _isPicked = true;
            DontDestroyData._Instance._ChosenCaster.Add(CharacterPickUI._Instance._characterList[_casterID]);
            _emitter._emitter.EventReference = _emitter._curEvent._soundEvent;
            _emitter._emitter.Play();

		}
        else if (_isPicked)
        {
            _gradation.SetActive(true);
            _isPicked = false;
            DontDestroyData._Instance._ChosenCaster.Remove(CharacterPickUI._Instance._characterList[_casterID]);
        }
    }

    private void MouseOn()
    {
        if (!_isActive)
        {
            _description.SetActive(true);
            CharacterPickUI._Instance._descriptions.Add(this);
            CharacterPickUI._Instance._descriptions[0]._description.SetActive(false);
            CharacterPickUI._Instance._descriptions[0]._isActive = false;
            CharacterPickUI._Instance._descriptions.RemoveAt(0);
            _isActive = true;
        }
    }

    private void MouseExit()
    {
        if (CharacterPickUI._Instance._descriptions.Count > 1)
        {
            CharacterPickUI._Instance._descriptions[0]._description.SetActive(false);
            CharacterPickUI._Instance._descriptions[0]._isActive = false;
            CharacterPickUI._Instance._descriptions.RemoveAt(0);
        }
    }

    #region Hover
    public void OnPointerClick(PointerEventData eventData)
    {
        Select();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        MouseOn();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        MouseExit();
    }
    #endregion
}
