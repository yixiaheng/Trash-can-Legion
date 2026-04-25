using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;
public class MixerAudio : MonoBehaviour
{
    public static MixerAudio instance;
    public AudioMixer mixer;

    private void Awake()
    {
        if(instance == null)
        {
            instance = this;
            
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {

    }

    public void SetBGMVolume(float sliderValue)
    {
        float db = 20 * Mathf.Log10(sliderValue);

        mixer.SetFloat("BGM_Volume", db);
    }
    public void SetFXVolume(float sliderValue)
    {
        float db = 20 * Mathf.Log10(sliderValue);

        mixer.SetFloat("FX_Volume", db);
    }

}
