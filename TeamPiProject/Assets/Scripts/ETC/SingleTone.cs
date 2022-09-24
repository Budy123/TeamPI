using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SingleTone<T> : MonoBehaviour where T : MonoBehaviour
{
    private static T _instance;
    public static T _Instance
    {
        get
        {
            if (_instance == null)
            {
                var obj = FindObjectOfType<T>();
                if (obj == null)
                {
                    var newObj = new GameObject().AddComponent<T>();
                    _instance = newObj;
                }
                else _instance = obj;
            }
            var objs = FindObjectsOfType<T>();
            return _instance;
        }
    }

    private void Awake()
    {
        // 동일 클래스 존재 여부 검사
        var objs = FindObjectsOfType<T>();
        if (objs.Length != 1)
        {
            string objName = gameObject.name;
#if UNITY_EDITOR
            Destroy(gameObject);
#endif
            Debug.LogError("DuplicatedCreation_SingleTone_" + objName);
            return;
        }
    }
}
