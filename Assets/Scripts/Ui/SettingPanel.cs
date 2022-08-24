using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class SettingPanel : MonoBehaviour
{
    public Sprite On;
    public Sprite Off;
    public Button MusicmuteButton;
    public Button SoundmuteButton;
    public Button VibratorButton;
    public Button ResumeButton;

    public Button TurnBtn;

    // 自定义变量
    public Button BackHomeBtn;
    public GameObject HomePanel;

    private void Start()
    {
        ResumeButton.onClick.AddListener(delegate { MusicManager.Instance.PlaySound(12); });
        BackHomeBtn.onClick.AddListener(delegate {
            MusicManager.Instance.PlaySound(12);
            LevelMgr.LoadNextLv(1);
        });
    }
    private void OnEnable()
    {
        ADManager._instance.showInsertDelay(0.8f, 9);

        transform.localScale = Vector3.one * 0.1f;
        transform.DOScale(Vector3.one, 0.3f);

        if (PlayerPrefs.GetInt("GameOver", 0) == 2)
        {
            if (TurnBtn)
            {
                TurnBtn.gameObject.SetActive(true);
                TurnBtn.onClick.AddListener(delegate
                {                    
                    MusicManager.Instance.PlaySound(12);
                    gameObject.SetActive(false);
                    GameManager.Instance.Turn();                   
                });
            }
        }
        else
        {
            TurnBtn.gameObject.SetActive(false);
        }
    }    

    void FixedUpdate()
    {
        CheckMusic();
        CheckSound();
        CheckVibratorMute();
    }
    public void MusicMuteUnmute()
    {
        MusicManager.Instance.PlaySound(12);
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
        MusicManager.Instance.PlaySound(12);
        if (PlayerPrefs.GetInt("SoundMute") == 0)
        {
            PlayerPrefs.SetInt("SoundMute", 1);
        }
        else if (PlayerPrefs.GetInt("SoundMute") == 1)
        {
            PlayerPrefs.SetInt("SoundMute", 0);
        }
    }

    public void VibratorUnmute()
    {
        MusicManager.Instance.PlaySound(12);
        if (PlayerPrefs.GetInt("VibratorMute") == 0)
        {
            PlayerPrefs.SetInt("VibratorMute", 1);
        }
        else if (PlayerPrefs.GetInt("VibratorMute") == 1)
        {
            PlayerPrefs.SetInt("VibratorMute", 0);
        }
    }

    void CheckMusic()
    {
        if (PlayerPrefs.GetInt("MusicMute") == 0)
        {
            MusicManager.Instance.audioSource[0].volume = 1;
            MusicmuteButton.GetComponent<Image>().sprite = On;
        }
        else
        {
            MusicManager.Instance.audioSource[0].volume = 0;
            MusicmuteButton.GetComponent<Image>().sprite = Off;
        }
    }
    void CheckSound()
    {
        if (PlayerPrefs.GetInt("SoundMute") == 0)
        {
             MusicManager.Instance.audioSource[1].volume = 1;
            SoundmuteButton.GetComponent<Image>().sprite = On;
        }
        else
        {
             MusicManager.Instance.audioSource[1].volume = 0;
            SoundmuteButton.GetComponent<Image>().sprite = Off;
        }
    }
    void CheckVibratorMute()
    {
        if (PlayerPrefs.GetInt("VibratorMute", 0) == 0)
            VibratorButton.GetComponent<Image>().sprite = Off;
        else
            VibratorButton.GetComponent<Image>().sprite = On;
    }

    public void Home()
    {
        MusicManager.Instance.PlaySound(12);
        HomePanel.SetActive(true);
        ADManager._instance.showInsertDelay(0.8f, 10);
        
        //LevelMgr.LoadNextLv(1);
    }

  
}
