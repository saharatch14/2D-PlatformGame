using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CraftingSlot : MonoBehaviour, IPointerClickHandler
{
    public Image image;
    public Color selectedColor, notSelectedColor;
    public UnityEvent _action;
    public void Awake()
    {
        Deselect();
    }
    public void Select()
    {
        image.color = selectedColor;
    }
    public void Deselect()
    {
        image.color = notSelectedColor;
    }
    public void OnPointerClick(PointerEventData eventData)
    {
        Deselect();
        Select();
        //SetNum(num);
    }
}
