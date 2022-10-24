using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIEffecter : MonoBehaviour
{
    [SerializeField] private List<Image> _images;
    [SerializeField] private List<Text> _textes;
    [SerializeField] private float _alpha;
    [HideInInspector] public bool isActive;

    public void SetAlpha(bool isNonTrans)
    {
        isActive = !isNonTrans;
        for (int i = 0; i < _images.Count; i++)
        {
            Color c = _images[i].color;
            c.a = isNonTrans ? 1 : _alpha;
            _images[i].color = c;
        }

        for(int i = 0; i < _textes.Count; i++)
        {
            Color c = _textes[i].color;
            c.a = isNonTrans ? 1 : _alpha;
            _textes[i].color = c;
        }
    }
}
