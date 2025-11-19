using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UI_Button : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public Color startColor;
    public Color enterColor;
    public bool isPointer=false;
    public void OnPointerEnter(PointerEventData eventData)
    {
        isPointer = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
       isPointer=false;
    }

    void Start()
    {
        GetComponentInChildren<Text>().color = startColor;
    }

    // Update is called once per frame
    void Update()
    {
        if(QuizManager.isCLick) return;
        if (isPointer )
        {
            GetComponentInChildren<Text>().color = enterColor;
        }
        else if (!isPointer )
        {
            GetComponentInChildren<Text>().color = startColor;
        }
    }

    
}
