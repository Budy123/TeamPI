using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//타겟 종류
public enum Target
{
    NONE, WORRIOR, HEALER, DEFENDER, SLIME, GHOST
}

public class TargetManager : SingleTone<TargetManager>
{
    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }

    //현재 지정된 타겟 보여줌
    public Target _currentTarget;
}
