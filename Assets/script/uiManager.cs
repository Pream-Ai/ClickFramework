using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;

public class uiManager : MonoBehaviour
{
    public static uiManager instance;
    private void Awake()
    {
        instance = this;
    }
    private void Start()
    {
        clickManager.instance.RegisterAction(1, (args) =>
        {
            testData data = (testData)args[0];
            this.openNpcBlank(data.id);
        });
        clickManager.instance.RegisterAction(2, (args) =>
        {
            testData data = (testData)args[0];
            this.openMonsterBlank(data.name);
        });
    }
    private void openNpcBlank(int id)
    {
        Debug.Log($"打开npc{id}面板");
    }
    private void openMonsterBlank(string name)
    {
        Debug.Log($"打开怪物{name}面板");
    }
}
