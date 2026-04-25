using System;
using UnityEngine;

public class AudioMangaer : MonoBehaviour
{

    [Header("监听")]
    public PlayAudioEventSO FXEventSO;
    public PlayAudioEventSO BGMEventSO;
    public VoidEventSO gameOverSO;
    public VoidEventSO gameWinSO;
    public VoidEventSO GameLoadingStartEventSO;

    [Header("音频播放器")]
    public AudioSource BGMSource;

    
    public AudioSource[] FXSources;

    
    private int currentFXIndex = 0;

   

    private void OnEnable()
    {
        FXEventSO.OnEventRaised += OnFXEventRaised;
        BGMEventSO.OnEventRaised += OnBGMEventRaised;
        gameOverSO.OnEventRaised += OnGameOver;
        gameWinSO.OnEventRaised += OnGameWin;
        GameLoadingStartEventSO.OnEventRaised += () => { BGMSource.Stop(); };
    }

    private void OnDisable()
    {
        FXEventSO.OnEventRaised -= OnFXEventRaised;
        BGMEventSO.OnEventRaised -= OnBGMEventRaised;
        gameOverSO.OnEventRaised -= OnGameOver;
        gameWinSO.OnEventRaised -= OnGameWin;
        GameLoadingStartEventSO.OnEventRaised -= () => { BGMSource.Stop(); };
    }

    private void OnBGMEventRaised(AudioClip clip)
    {
        BGMSource.clip = clip;
        BGMSource.Play();
    }

    // 重点：修改这里，自动管理多音效播放
    private void OnFXEventRaised(AudioClip clip)
    {
        if (clip == null || FXSources == null || FXSources.Length == 0)
            return;

        // 1. 优先找空闲的音源（没在播放的）
        foreach (var source in FXSources)
        {
            if (!source.isPlaying)
            {
                source.PlayOneShot(clip);
                return;
            }
        }

        // 2. 全部都忙 → 轮流播放（覆盖最早的）
        FXSources[currentFXIndex].PlayOneShot(clip);
        currentFXIndex = (currentFXIndex + 1) % FXSources.Length;
    }

    private void OnGameOver()
    {
        BGMSource.Stop();
    }

    private void OnGameWin()
    {
        BGMSource.Stop();
    }
}