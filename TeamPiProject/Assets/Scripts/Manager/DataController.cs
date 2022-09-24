using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DataController : SingleTone<DataController>
{
    // new를 통한 생성 방지
    protected DataController() { }

    // AP
    public int _CurrentAP { get { return _currentAP; } set { _currentAP = value; } }
    [SerializeField]private int _currentAP;
    public int _MaxAP { get { return _maxAP; } set { _maxAP = value; } }
    [SerializeField] private int _maxAP;
}
