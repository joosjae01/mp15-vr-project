using System;
using UnityEngine;

[Serializable]
public class FloatReference
{
    public FloatVariable Variable;
    public bool UseConstant;
    [SerializeField] private float Constant;
    public float Value
    {
        get
        {
            if (UseConstant)
            {
                return Constant;
            }
            else
            {
                return Variable.Value;
            }
        }
    }
}
