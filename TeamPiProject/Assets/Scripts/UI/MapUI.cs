using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class MapUI : MonoBehaviour, IDragHandler, IBeginDragHandler
{
    private Vector2 _prevPos;
    private RectTransform _rectTransform;
    private RectTransform _parentRectTransform;


    private void Awake()
    {
        _rectTransform = GetComponent<RectTransform>();
        _parentRectTransform = _rectTransform.parent as RectTransform;
    }


    public void OnBeginDrag(PointerEventData eventData)
    {
        Vector2 currentPos = Input.mousePosition;
        _prevPos = currentPos;
    }

    public void OnDrag(PointerEventData eventData)
    {
        Vector2 localPosition = GetLocalPosition(eventData.position);
        _rectTransform.localPosition = localPosition;
    }

    private Vector2 GetLocalPosition(Vector2 screenPosition)
    {
        Vector2 result = Vector2.zero;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(_parentRectTransform, screenPosition, Camera.main, out result);

        return result;
    }
}
