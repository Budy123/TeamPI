using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TMPOrderInLayer : MonoBehaviour
{
    //카드의 이름, 설명 등 사용된 Text Mesh Pro의 order in layer을 조정하기 위함

    [SerializeField] private Renderer[] _backRenderers;
    [SerializeField] private Renderer[] _middleRenderers;
    [SerializeField] private string _sortingLayerName;

    [SerializeField] private int _howManyMulOrder = 10; //sorting order in layer를 10단위로 띄움

    int _originLayerOrder;

    public void SetLayer(int order)
    {
        int multiplyOrder = order * _howManyMulOrder;

        foreach (var renderer in _backRenderers)
        {
            renderer.sortingLayerName = _sortingLayerName;
            renderer.sortingOrder = multiplyOrder;
        }
        
        foreach (var renderer in _middleRenderers)
        {
            renderer.sortingLayerName = _sortingLayerName;
            renderer.sortingOrder = multiplyOrder + 1;
        }
    }


    //order in layer 정렬 원상복귀
    public void SetOriginLayerOrder(int originLayerOrder)
    {
        _originLayerOrder = originLayerOrder;
        SetLayer(originLayerOrder);
    }


    //카드를 맨 앞에 보이도록 order in layer 조정
    public void SetCardMostFront(bool isMostFront)
    {
        SetLayer(isMostFront ? 100 : _originLayerOrder);
    }
}
