using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class VolumeSlider : MonoBehaviour
{
    [SerializeField] private AudioMixer mixer;
    [SerializeField] private string parameterName = "MusicVol";
    [SerializeField] private string prefsKey = "musicVol";
    [SerializeField] private Slider slider; // optional

    private void Start()
    {
        float value = PlayerPrefs.GetFloat(prefsKey, 1f);
        Apply(value);

        if (slider != null)
        {
            slider.minValue = 0.0001f;
            slider.maxValue = 1f;
            slider.SetValueWithoutNotify(value);
            slider.onValueChanged.AddListener(OnChanged);
        }
    }

    private void OnChanged(float value)
    {
        Apply(value);
        PlayerPrefs.SetFloat(prefsKey, value);
    }

    private void Apply(float value)
    {
        // slider 0..1 -> decibels
        mixer.SetFloat(parameterName, Mathf.Log10(Mathf.Max(value, 0.0001f)) * 20f);
    }
}
