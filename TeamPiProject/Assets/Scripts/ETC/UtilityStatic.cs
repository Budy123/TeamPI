using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UtilityStatic
{
    public static Vector3 MousePos
    {
        get
        {
            Vector3 result = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            result.z = -10;
            return result;
        }
    }
}
