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
    private void Start()
    {
        if (PlayerPrefs.GetInt("MusicMute",0) == 0)
            audioSource[0].volume = DataManager.Instance.otherSetting.BgmVolume;
        else
            audioSource[0].volume = 0;

        if (PlayerPrefs.GetInt("SoundMute",0) == 0)
            audioSource[1].volume = DataManager.Instance.otherSetting.SoundVolume;
        else
            audioSource[1].volume = 0;
    }
    public void PlayMusic(int _Ac, int _As = 0, float _vol = 0.5f, bool IsLoop = true)//播放背景音乐
    {
        if (Instance == null || audioSource[_As] == null || bgMusics[_Ac] == null)
            return;
        if (PlayerPrefs.GetInt("MusicMute", 0) == 1)
            return;        
        audioSource[_As].clip = bgMusics[_Ac];
        audioSource[_As].loop = IsLoop;
        audioSource[_As].volume = DataManager.Instance.otherSetting.BgmVolume;
        audioSource[_As].Play();
    }
    public void PlaySound(int _Ac, int _As = 1, float _vol = 1f, bool IsLoop = false)//播放音效
    {
        if (Instance == null || audioSource[_As] == null || sounds[_Ac] == null)
            return;
        if (PlayerPrefs.GetInt("SoundMute", 0) == 1)
            return;
        audioSource[_As].clip = sounds[_Ac];
        audioSource[_As].loop = IsLoop;
        audioSource[_As].volume = DataManager.Instance.otherSetting.SoundVolume;
        audioSource[_As].Play();
    }
}
