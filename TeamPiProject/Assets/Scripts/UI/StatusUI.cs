using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class StatusUI : MonoBehaviour
{
    [SerializeField] private Image _faceCutImage;
    /*    [SerializeField] private Image _hpGaugeImage;
        [SerializeField] private Text _hpGaugeText;*/
    [SerializeField] private GaugeUI _hpGauge;
    [SerializeField] private Text _shieldGaugeText;
    [SerializeField] private Text _buffRound; //상태이상 
    public List<Transform> _buffPosList = new List<Transform>();

    public void SetFace(Sprite faceSprite)
    {
        _faceCutImage.sprite = faceSprite;
    }

    public void UpdateUI(PlayerCharacter refCharacter)
    {
        _hpGauge.UpdateUI(refCharacter._CurrentHp, refCharacter._MaxHp);
        _shieldGaugeText.text = refCharacter._CurrentShield.ToString();
    }

    public void UpdateEnemyUI(Enemy refCharacter)
    {
        _hpGauge.UpdateUI(refCharacter._CurrentHp, refCharacter._MaxHp);
    }
}
