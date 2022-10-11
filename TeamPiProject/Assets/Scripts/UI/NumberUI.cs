using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

public class NumberUI : MonoBehaviour
{
    enum NumberType
    {
        WHOLE, // 숫자 하나
        SLASH, // A/B
    }

    [Tooltip("WHOLE : 숫자 하나\nSLASH : A/B")]
    [SerializeField] private NumberType _numberType;
    [SerializeField] private string _headerText;
    [SerializeField] private Text _numberText;
    [SerializeField] private string _tailText;

    public void UpdateUI(int num1, int num2 = -999)
    {
        StringBuilder sb = new StringBuilder();
        sb.Append(_headerText);
        switch (_numberType)
        {
            case NumberType.SLASH:
                sb.Append(num1);
                sb.Append("/");
                sb.Append(num2);
                break;
            case NumberType.WHOLE:
                sb.Append(num1);
                break;
        }
        sb.Append(_tailText);
        sb.Replace("\\n", "\n");
        _numberText.text = sb.ToString();
    }
}
