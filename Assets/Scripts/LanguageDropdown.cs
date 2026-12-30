using System;
using System.Collections;
using TMPro;
using UnityEditor.Localization.Editor;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

public class LanguageDropdown : MonoBehaviour
{
    [SerializeField] TMP_Dropdown dropdown;
    [SerializeField] Locale[] locales;

    IEnumerator Start()
    {
        yield return LocalizationSettings.InitializationOperation;
        int current = Array.IndexOf(locales, LocalizationSettings.SelectedLocale);
        dropdown.SetValueWithoutNotify(Mathf.Max(current, 0));

        dropdown.onValueChanged.AddListener(ChangeLanguage);
    }

    private void ChangeLanguage(int index)
    {
        LocalizationSettings.SelectedLocale = locales[index];
    }

    public void ResetDefault()
    {
        ChangeLanguage(0);
        dropdown.value = 0;
    }
}
