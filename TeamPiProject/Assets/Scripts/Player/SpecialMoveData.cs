using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SpecialMoveData : MonoBehaviour
{
    [SerializeField] private GameObject _descPanel;
    [SerializeField] private Text _desc;
    [SerializeField] private Vector3 _uiOffset;
    [SerializeField] private string _descText;
    [SerializeField] private GameObject _effect;
    public Stack<TagUEvent> _methods; //기능 함수
    [HideInInspector] public int _casterID;


    private void Start()
    {
        SetPanel(false);
        _effect.SetActive(false);
    }

	private void Update()
	{
		_effect.SetActive(DataController._Instance._CurrentSpecialPoint >= DataController._Instance._MaxSpecialPoint);
	}

	public void SetPanel(bool isActive)
    {
        _descPanel.SetActive(isActive);
        _desc.text = _descText;
        _descPanel.transform.position = transform.position + _uiOffset;
    }

    public void SetDesc(string desc)
    {
        _descText = desc;
    }

    public GameObject GetEffect()
    {
        return _effect;
    }
}
