using System;
using UnityEngine;

public class UIManager : MonoBehaviour
{

    [SerializeField] Animator animator;

    public void PanelSwitch()
    {
        animator.SetBool("isSettings", true);
    }

    public void PanelSwitchBack()
    {
        animator.SetBool("isSettings", false);
    }

    public void OpenCredits()
    {
        animator.SetBool("isCredits", true);
    }

    public void CloseCredits()
    {
        animator.SetBool("isCredits", false);

    }
}
