using UnityEngine;
using UnityEngine.UI;

public class SettingPanel : MonoBehaviour
{
    public Sprite On;
    public Sprite Off;
    public Button MusicmuteButton;
    public Button SoundmuteButton;   
    void Update()
    {
        CheckMusic();
        CheckSound();
    }
    public void MusicMuteUnmute()
    {
        if (PlayerPrefs.GetInt("MusicMute") == 0)
        {
            PlayerPrefs.SetInt("MusicMute", 1);
        }
        else if (PlayerPrefs.GetInt("MusicMute") == 1)
        {
            PlayerPrefs.SetInt("MusicMute", 0);
        }
    }
    public void SounduteUnmute()
    {
        if (PlayerPrefs.GetInt("SoundMute") == 0)
        {
            PlayerPrefs.SetInt("SoundMute", 1);
        }
        else if (PlayerPrefs.GetInt("SoundMute") == 1)
        {
            PlayerPrefs.SetInt("SoundMute", 0);
        }
    }


    void CheckMusic()
    {
        if (PlayerPrefs.GetInt("MusicMute") == 0)
        {
            //MusicManager.Instance.audioSource[0].volume = 1;
            MusicmuteButton.GetComponent<Image>().sprite = On;
        }
        else
        {
            //MusicManager.Instance.audioSource[0].volume = 0;
            MusicmuteButton.GetComponent<Image>().sprite = Off;
        }
    }
    void CheckSound()
    {
        if (PlayerPrefs.GetInt("SoundMute") == 0)
        {
            // MusicManager.Instance.audioSource[1].volume = 1;
            SoundmuteButton.GetComponent<Image>().sprite = On;
        }
        else
        {
            // MusicManager.Instance.audioSource[1].volume = 0;
            SoundmuteButton.GetComponent<Image>().sprite = Off;
        }
    }

    public void Home()
    {
        LevelMgr.LoadNextLv(1);
    }
}
