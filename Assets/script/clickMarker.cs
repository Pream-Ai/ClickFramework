using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class clickMarker : MonoBehaviour, IPointerClickHandler
{
    public int actionID;
    public void OnPointerClick(PointerEventData eventData)
    {
        clickManager.instance.Execute(actionID, transform.GetComponent<testData>());
    }
}
