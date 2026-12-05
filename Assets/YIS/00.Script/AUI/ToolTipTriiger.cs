using UnityEngine;
using UnityEngine.EventSystems;

public class ToolTipTriiger : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public string TitleText;
    public string DiscriptionText;
    
    public void OnPointerEnter(PointerEventData eventData)
    {
        ToolTipPanle.instance.Show(TitleText, DiscriptionText);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        ToolTipPanle.instance.Hide();
    }
}
