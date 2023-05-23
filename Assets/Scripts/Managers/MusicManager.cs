using UnityEngine;
public class MusicManager : MonoSigleton<MusicManager>
{
    public AudioClip[] bgMusics;
    public AudioClip[] sounds;
    public AudioSource[] audioSource;
    new void Awake()
    {
        base.Awake();
    }
    public void Start()
    {
        if (PlayerPrefs.GetInt("MusicMute",0) == 0)
            audioSource[0].volume = 0.7f;
        else
            audioSource[0].volume = 0;

        if (PlayerPrefs.GetInt("SoundMute",0) == 0)
            audioSource[1].volume = 1f;
        else
            audioSource[1].volume = 0;      
    }
    public void PlayMusic(int _Ac, float _vol = 0.7f, bool IsLoop = true)//播放背景音乐
    {
        if (Instance == null || audioSource[0] == null || bgMusics[_Ac] == null)
            return;
        if (PlayerPrefs.GetInt("MusicMute", 0) == 1)
            return;
        audioSource[0].clip = bgMusics[_Ac];
        audioSource[0].loop = IsLoop;
        audioSource[0].volume = 0.7f;
        audioSource[0].Play();
    }
    public void PauseMusic()
    {
        if (Instance == null || audioSource[0] == null)
            return;
        if (PlayerPrefs.GetInt("MusicMute", 0) == 1)
            return;
        audioSource[0].clip = null;
        audioSource[0].loop = false;
        audioSource[0].Stop();
    }
    public void PlaySound(int _Ac, float _vol = 1f, bool IsLoop = false)//播放音效
    {
        if (Instance == null || audioSource[1] == null || sounds[_Ac] == null)
            return;
        if (PlayerPrefs.GetInt("SoundMute", 0) == 1)
            return;
        audioSource[1].clip = sounds[_Ac];
        audioSource[1].loop = IsLoop;
        audioSource[1].volume = 1;
        audioSource[1].Play();
    }
    public void PlaySound(AudioClip clip)//播放音效
    {
        if (Instance == null || audioSource[0] == null)
            return;
        if (PlayerPrefs.GetInt("MusicMute", 0) == 1)
            return;
        audioSource[0].clip = clip;
        audioSource[0].loop = false;
        audioSource[0].volume = 0.7f;
        audioSource[0].Play();
    }
    public void PlaySound1(AudioClip clip)//播放音效
    {
        if (Instance == null || audioSource[1] == null)
            return;
        if (PlayerPrefs.GetInt("SoundMute", 0) == 1)
            return;
        audioSource[1].clip = clip;
        audioSource[1].loop = false;
        audioSource[1].volume = 1f;
        audioSource[1].Play();
    }
}