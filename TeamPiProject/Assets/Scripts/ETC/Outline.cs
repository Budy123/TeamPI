using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Spine.Unity;

public class Outline : MonoBehaviour
{
    public void test(GameObject obj)
    {
        obj.GetComponent<SkeletonRendererCustomMaterials>().enabled = true;
    }
}
