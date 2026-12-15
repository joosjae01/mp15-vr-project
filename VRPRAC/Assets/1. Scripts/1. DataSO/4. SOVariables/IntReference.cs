using System;
using UnityEngine;

[Serializable]
public class IntReference
{
    [SerializeField] private IntVariable Variable;
    public bool UseConstant;
    public int Constant;
    public int Value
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
