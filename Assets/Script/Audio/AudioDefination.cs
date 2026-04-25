using UnityEngine;

public class AudioDefination : MonoBehaviour
{
    [Header("广播：选择FX或BGM")]
    public PlayAudioEventSO playAudioEventSO;
    public AudioClip audioClip;
    public bool playOnEnable;

    private void Start()
    {
        if (playOnEnable)
        {
            PlayAudioClip();
        }
    }

    public void PlayAudioClip()
    {
        
        playAudioEventSO.RaiseEvent(audioClip);
    }
}
