using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpecialMoveUI : MonoBehaviour
{
    [SerializeField] private GaugeUI _smGauge;
    //[SerializeField] private Text _shieldGaugeText;

    public void UpdateUI()
    {
        _smGauge.UpdateUI(DataController._Instance._CurrentSpecialPoint, DataController._Instance._MaxSpecialPoint);
        //_shieldGaugeText.text = refCharacter._CurrentShield.ToString();
    }
}
