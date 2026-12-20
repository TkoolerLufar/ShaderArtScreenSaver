using TMPro;
using Unity.Burst.Intrinsics;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using static UnityEngine.Rendering.DebugUI;

public class ScreenSaverSettings : MonoBehaviour
{
    public Lufar.ScreenSaver.ScreenSaverController screenSaverController;
    public Canvas artCanvas;
    public TMP_Dropdown artSelector;
    public int SelectedArt = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        this.LoadSettings();
#if !UNITY_EDITOR
        if (screenSaverController.LaunchMode != Lufar.ScreenSaver.LaunchMode.Settings)
        {
            this.gameObject.SetActive(false);
        }
#endif
    }

    // Update is called once per frame
    void Update()
    {
        if (IsEscapeKeyPressed())
        {
            OnCancel();
        }
    }

    private void LoadSettings()
    {
        this.SelectedArt = PlayerPrefs.GetInt("SelectedArt", 0);
        this.artSelector.value = this.SelectedArt;
        var art = this.SelectedArt;
        var selectedArt = artCanvas.transform.GetChild(art) ?? artCanvas.transform.GetChild(0);
        selectedArt.gameObject.SetActive(true);
    }

    private static bool IsEscapeKeyPressed() =>
#if ENABLE_INPUT_SYSTEM
        Keyboard.current?.escapeKey?.isPressed ?? false
#else
            Input.GetKeyDown(KeyCode.Escape)
#endif
        ;

    public void OnChangeArt()
    {
        artCanvas.transform.GetChild(this.SelectedArt).gameObject.SetActive(false);
        this.SelectedArt = artSelector.value;
        artCanvas.transform.GetChild(this.SelectedArt).gameObject.SetActive(true);
    }

    public void OnConfirm()
    {
        PlayerPrefs.SetInt("SelectedArt", this.SelectedArt);
        PlayerPrefs.Save();
        screenSaverController.Quit();
    }

    public void OnCancel()
    {
        screenSaverController.Quit();
    }
}
