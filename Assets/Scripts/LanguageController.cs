using CharacterScript;
using System;
using UnityEngine;
using UnityEngine.Localization.Settings;

public class LanguageController : MonoBehaviour
{
    //Para que estejam armazenados no código para textos dinamicos
    //um exemplo é um código que tenham um array de dialogo
    //ou um scriptableObject que armazene o array de diálogo
    [SerializeField] private LocalizationSettings _playerWeapon;
    public void SelectLanguage(string languageCode)
    {
        var locale = LocalizationSettings.AvailableLocales.GetLocale(languageCode);
        LocalizationSettings.SelectedLocale = locale;
    }
}
