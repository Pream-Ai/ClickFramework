using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class clickManager : MonoBehaviour
{
    public static clickManager instance;
    private void Awake()=> instance = this;
    public Dictionary<int, Action<object[]>> methodDict = new Dictionary<int, Action<object[]>>();
    public void RegisterAction(int key, Action<object[]> action)
    {
        methodDict[key] = action;
    }
    public void Execute(int key,params object[] args)
    {
        if (methodDict.TryGetValue(key, out var action))
        {
            action?.Invoke(args);
        }
    }
}
