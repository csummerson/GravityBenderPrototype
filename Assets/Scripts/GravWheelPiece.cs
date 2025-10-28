using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class GravWheelPiece : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    GravitySelectorWheel wheel;
    public int index;

    Button myButton;

    void Start()
    {
        wheel = GetComponentInParent<GravitySelectorWheel>();
        myButton = GetComponent<Button>();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (myButton.interactable)
        {
            wheel.hovered = index;
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        wheel.hovered = -1;
    }
}
