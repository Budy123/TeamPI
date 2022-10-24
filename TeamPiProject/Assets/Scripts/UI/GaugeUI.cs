using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class GaugeUI
{
    [SerializeField] private Image _gaugeImage;
    [SerializeField] private Text _gaugeText;

    public void UpdateUI(float value, float max)
    {
        _gaugeImage.fillAmount = value / max;
        if(_gaugeText)
            _gaugeText.text = value + "/" + max;
    }
}
