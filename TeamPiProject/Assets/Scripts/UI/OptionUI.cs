using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class OptionUI : MonoBehaviour
{
    FullScreenMode _screenMode;
    public TMP_Dropdown _resolutionDropdown;
    public Toggle _fullscreenBtn;
    List<Resolution> _resolutions = new List<Resolution>();
    int _resolutionNum;

    void Start()
    {
        InitUI();
    }

    void InitUI()
    {
        for (int i = 0; i < Screen.resolutions.Length; i++)
        {
            if (Screen.resolutions[i].refreshRate == 60)
                _resolutions.Add(Screen.resolutions[i]);
        }
        _resolutionDropdown.options.Clear();

        int optionNum = 0;

        foreach (Resolution item in _resolutions)
        {
            TMP_Dropdown.OptionData option = new TMP_Dropdown.OptionData();
            option.text = item.width + "x" + item.height + " " + item.refreshRate + "hz";
            _resolutionDropdown.options.Add(option);

            if (item.width == Screen.width && item.height == Screen.height)
                _resolutionDropdown.value = optionNum;
            optionNum++;
        }
        _resolutionDropdown.RefreshShownValue();

        _fullscreenBtn.isOn = Screen.fullScreenMode.Equals(FullScreenMode.FullScreenWindow) ? true : false;
    }

    public void ResolutionChange(int x)
    {
        _resolutionNum = x;
    }

    public void FullScreenToggle(bool isFull)
    {
        _screenMode = isFull ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed;
    }

    public void SaveScreenMode()
    {
        Screen.SetResolution(_resolutions[_resolutionNum].width,
            _resolutions[_resolutionNum].height,
            _screenMode);
    }
}
