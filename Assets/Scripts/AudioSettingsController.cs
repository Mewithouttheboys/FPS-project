using UnityEngine;
using UnityEngine.Audio;

public class AudioSettingsController : MonoBehaviour
{
    [SerializeField] private AudioMixer audioMixer;
    [SerializeField] private string musicParameterName = "MusicVolume";

    public void SetMusicVolume(float sliderValue)
    {
        float clamped = Mathf.Clamp(sliderValue, 0.0001f, 1f);
        float decibels = Mathf.Log10(clamped) * 20f;
        audioMixer.SetFloat(musicParameterName, decibels);
    }
}