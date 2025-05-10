using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

public class SettingsMenu : MonoBehaviour
{
    [SerializeField]
    private GameObject mainMenu;
    
    private DropdownField _resolutionDropdown;
    private DropdownField _qualityDropdown;
    private Toggle _fullscreenCheckbox;
    private SliderInt _volumeSlider;
    private Label _volumeValue;
    VisualElement root;

    private void Awake()
    {
    }
    private void OnEnable()
    {
        root = GetComponent<UIDocument>().rootVisualElement;
        root.Q<Button>("Back").clicked += Back;
        root.Q<Button>("Apply").clicked += Apply;
        _fullscreenCheckbox = root.Q<Toggle>("FullScreen");
        _resolutionDropdown = root.Q<DropdownField>("Resolutions");
        _qualityDropdown = root.Q<DropdownField>("Quality");
        _volumeSlider = root.Q<SliderInt>("Sound");
        _volumeSlider.RegisterValueChangedCallback(OnVolumeChanged);
        _volumeValue = root.Q<Label>("SoundValue");
        DefaultValue();
    }
    private void Back()
    {
        mainMenu.SetActive(true);
        gameObject.SetActive(false);
    }

    private void Apply()
    {
        String selectedResolution = _resolutionDropdown.value;
        String[] resolution = selectedResolution.Split("x");
        if (resolution != null) Screen.SetResolution(int.Parse(resolution[0]), int.Parse(resolution[1]), _fullscreenCheckbox.value);
        QualitySettings.SetQualityLevel(_qualityDropdown.index);
        PlayerPrefs.SetInt("qualityLevel", _qualityDropdown.index);

        AudioListener.volume = _volumeSlider.value / 100f;
        PlayerPrefs.SetInt("volume", _volumeSlider.value);
    }

    private void OnVolumeChanged(ChangeEvent<int> evt)
    {
        int volume = evt.newValue;
        _volumeValue.text = volume + "%";
    }

    public void DefaultValue()
    {
        Resolution[] resolutions = Screen.resolutions;

        List<String> formattedResolutions = resolutions.Select(res => res.width + "x" + res.height).ToList();

        _resolutionDropdown.choices = formattedResolutions;
        _resolutionDropdown.value = Screen.width + "x" + Screen.height;

        List<String> qualityOptions = new List<string> {"Very Low", "Low", "Medium", "High", "Very High", "Ultra" };

        _qualityDropdown.choices = qualityOptions;
        int qualityIndex = PlayerPrefs.GetInt("qualityLevel");
        _qualityDropdown.index = qualityIndex;

        _fullscreenCheckbox.value = UnityEngine.Device.Screen.fullScreen;

        int volume = PlayerPrefs.GetInt("volume");
        _volumeSlider.value = volume;

        _volumeValue.text = volume + "%";
    }


}
