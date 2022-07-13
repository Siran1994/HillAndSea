using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance;

    public AudioClip[] bgMusics;
    public AudioClip[] sounds;
    public AudioSource[] audioSource;
    private void Awake()
    {
        if (Instance)
        {
            DestroyImmediate(this);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(this);
        }
    }
    private void Start()
    {
        if (PlayerPrefs.GetInt("MusicMute",0) == 0)
            audioSource[0].volume = 1;
        else
            audioSource[0].volume = 0;

        if (PlayerPrefs.GetInt("SoundMute",0) == 0)
            audioSource[1].volume = 1;
        else
            audioSource[1].volume = 0;
    }
    public void PlayMusic(int _Ac, int _As = 0, float _vol = 0.5f, bool IsLoop = true)//播放背景音乐
    {
        if (PlayerPrefs.GetInt("MusicMute", 0) == 1)
            return;        
        audioSource[_As].clip = bgMusics[_Ac];
        audioSource[_As].loop = IsLoop;
        audioSource[_As].volume = _vol;
        audioSource[_As].Play();
    }
    public void PlaySound(int _Ac, int _As = 1, float _vol = 1f, bool IsLoop = false)//播放音效
    {
        if (PlayerPrefs.GetInt("SoundMute", 0) == 1)
            return;
        audioSource[_As].clip = sounds[_Ac];
        audioSource[_As].loop = IsLoop;
        audioSource[_As].volume = _vol;
        audioSource[_As].Play();
    }
}
