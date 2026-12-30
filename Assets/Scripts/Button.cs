using System;
using TMPro;
using UnityEngine.UI;
using UnityEngine;
using UnityEngine.EventSystems;

public class Button : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler, IPointerClickHandler
{
    [SerializeField] UIManager uIManager;
    [SerializeField] TextMeshProUGUI text;
    [SerializeField] UnityEngine.UI.Button btn;
    [SerializeField] AudioSource click;
    void Underline()
    {
        text.fontStyle = FontStyles.Underline;
    }

    void NoUnderline()
    {
        text.fontStyle = FontStyles.Normal;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (btn.interactable)
        {
            Underline();
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        NoUnderline();
    }

    public void OnSelect(BaseEventData eventData)
    {
        if (btn.interactable)
        {
            Underline();
        }
    }

    public void OnDeselect(BaseEventData eventData)
    {
        NoUnderline();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (btn.interactable)
        {
            click.Play();
        }
    }

    public void Quit()
    {
        Application.Quit();
    }

    public void Settings()
    {
        uIManager.PanelSwitch();
    }

    public void Back()
    {
        uIManager.PanelSwitchBack();
    }

    public void BackCredits()
    {
        uIManager.CloseCredits();
    }

    public void Credits()
    {
        uIManager.OpenCredits();
    }


}
