using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ProductionUI : MonoBehaviour
{
    [Header("Fade Option")]
    [SerializeField] private float _speed = 0.001f; //페이드인아웃 속도

    [Header("UI Option")]
    [SerializeField] private GameObject _test = null;

    public void EndTurnBtn()
    {
        ActiveFadeOut(_test);
        TurnManager._Instance.SetEnemyTurn();
    }


    #region FadeI/O

    public void ActiveFadeIn(GameObject obj)
    {
        //이미지 서서히 나타남
        StartCoroutine(ImageFadeIn(obj));
    }

    public void ActiveFadeOut(GameObject obj)
    {
        //이미지 서서히 사라짐
        StartCoroutine(ImageFadeOut(obj));
    }

    //점차 나타남: 이미지와 하위 텍스트의 색 투명도를 속도만큼 올림
    private IEnumerator ImageFadeIn(GameObject obj)
    {
        obj.SetActive(true);
        for (float f = 0f; f < 1; f += _speed)
        {
            Color i = obj.GetComponent<Image>().color;
            Color t = obj.GetComponentInChildren<Text>().color;
            i.a = f;
            t.a = f;
            obj.GetComponent<Image>().color = i;
            obj.GetComponentInChildren<Text>().color = t;
            yield return null;
        }
    }


    //점차 사라짐: 이미지와 하위 텍스트의 색 투명도를 속도만큼 내림
    private IEnumerator ImageFadeOut(GameObject obj)
    {
        obj.SetActive(true);
        for(float f = 1f; f>0; f-=_speed)
        {
            Color c = obj.GetComponent<Image>().color;
            Color t = obj.GetComponentInChildren<Text>().color;
            c.a = f;
            t.a = f;
            obj.GetComponent<Image>().color = c;
            obj.GetComponentInChildren<Text>().color = t;
            yield return null;
        }
        yield return new WaitForSeconds(1);
        obj.SetActive(false);
    }

    #endregion
}
