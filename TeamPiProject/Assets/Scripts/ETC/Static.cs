using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Static
{
    public static Quaternion QI => Quaternion.identity;
}

[System.Serializable]
public class PosRotSc
{
    public Vector3 _position;
    public Quaternion _rotation;
    public Vector3 _scale;

    public PosRotSc (Vector3 position, Quaternion rotation, Vector3 scale)
    {
        _position = position;
        _rotation = rotation;
        _scale = scale;
    }
}