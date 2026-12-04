using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class ToolTipPanle : MonoBehaviour
{
    [SerializeField] private Canvas TooltipCanvas;
    [SerializeField] private TextMeshProUGUI TitleText;
    [SerializeField] private TextMeshProUGUI DiscriptionText;
    public Transform TooltipTransform;
    public static ToolTipPanle instance;


    private void Awake()
    {
        if(instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
        
    }

    private void Update()
    {
        Vector2 mousePos;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(TooltipCanvas.transform as RectTransform, Mouse.current.position.ReadValue(), TooltipCanvas.worldCamera, out mousePos);



        TooltipTransform.position = TooltipCanvas.transform.TransformPoint(mousePos); 
    }

    

    internal void Hide()
    {
        TooltipTransform.gameObject.SetActive(false);
    }

    internal void Show(string titleText, string discriptionText)
    {
        TitleText.text = titleText;
        DiscriptionText.text = discriptionText;
        TooltipTransform.gameObject.SetActive(true);
    }
}
