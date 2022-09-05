using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SettingPanel : MonoBehaviour
{
    public Sprite On;
    public Sprite Off;
    public Button MusicmuteButton;
    public Button SoundmuteButton;
    public Button VibratorButton;
    public Button CloseBtn;
    public Button TranslateBtn;
    public Button HomeBtn;
    public Button SaveSettingBtn;

    public Toggle Low, High;
    public Slider Sensitive, Distance,Hight,View;
    // �Զ������
    public Button BackHomeBtn;
    public GameObject HomePanel;
    

    private void Awake()
    {
        InitData();
    }
    private void Start()
    {
        CloseBtn.onClick.AddListener(delegate { MusicManager.Instance.PlaySound(12); });
        TranslateBtn.onClick.AddListener(delegate 
        {
            gameObject.SetActive(false);
            MusicManager.Instance.PlaySound(12);
            GameManager.Instance.ShowLoadingPanel();
            SceneCtrl.Instance.BigScene.SetActive(true);
            SceneCtrl.Instance.DesertScene.SetActive(false);
            SceneCtrl.Instance.ForestScene.SetActive(false);
            SceneCtrl.Instance.VolcanoScene.SetActive(false);
            SceneCtrl.Instance.SeaScene.SetActive(false);
            PlayerCtrl.Instance.canMove = true;

            if (PlayerTable.Instance.lv >= 10 && PlayerPrefs.GetInt("ScoIsDead", 0) == 0)
                SceneCtrl.Instance.DesertSceneDoor.SetActive(true);
            if (PlayerTable.Instance.lv >= 20 && PlayerPrefs.GetInt("ApeIsDead", 0) == 0)
                SceneCtrl.Instance.ForestSceneDoor.SetActive(true);
            if (PlayerTable.Instance.lv >= 30 && PlayerPrefs.GetInt("DarIsDead", 0) == 0)
                SceneCtrl.Instance.VolcanoSceneDoor.SetActive(true);
            if (PlayerTable.Instance.lv >= 40 && PlayerPrefs.GetInt("KunIsDead", 0) == 0)
                SceneCtrl.Instance.SeaSceneDoor.SetActive(true);

            PlayerCtrl.Instance.transform.parent.position= SceneCtrl.Instance.GetBornPoint(PlayerTable.Instance.lv).position;

            TimeManager.DelayCallBack(1f, delegate
            {
                SceneCtrl.Instance.skybox.material = SceneCtrl.Instance.skyboxMate[0];
                PlayerCtrl.Instance.transform.localPosition = Vector3.zero;
                PlayerCtrl.Instance.transform.localRotation = SceneCtrl.Instance.GetBornPoint(PlayerTable.Instance.lv).rotation;
            });

        });
        ResumeButton.onClick.AddListener(delegate { MusicManager.Instance.PlaySound(12); });
        BackHomeBtn.onClick.AddListener(delegate {
            MusicManager.Instance.PlaySound(12);
            LevelMgr.LoadNextLv(1);
        });
        HomeBtn.onClick.AddListener(delegate
        {
            gameObject.SetActive(false);
            MusicManager.Instance.PlaySound(12);
            LevelMgr.LoadNextLv(1);
        });
        SaveSettingBtn.onClick.AddListener(delegate
        {
            gameObject.SetActive(false);
            MusicManager.Instance.PlaySound(12);           
            PlayerPrefs.SetFloat("Sensitive", Sensitive.value);
            PlayerPrefs.SetFloat("Distance", Distance.value);
            PlayerPrefs.SetFloat("Hight", Hight.value);
            PlayerPrefs.SetFloat("View", View.value);

            if (SceneManager.GetActiveScene().buildIndex != 1)
            {
                UICanvasControllerInput.Instance.Sensitivity = PlayerPrefs.GetFloat("Sensitive", 2);
                CameraCtrl.Instance.Follow.CameraDistance = PlayerPrefs.GetFloat("Distance", PlayerTable.Instance.cameraDis);
                CameraCtrl.Instance.Follow.ShoulderOffset.y = PlayerPrefs.GetFloat("Hight", PlayerTable.Instance.cameraHight);
                CameraCtrl.Instance.VirtualCamera.m_Lens.FarClipPlane = PlayerPrefs.GetFloat("View", 80);
                GameManager.Instance.ShowMissonTips("�����ѱ���!");
            }
           
        });
        Low.onValueChanged.AddListener((bool isOn) =>
        {
            if (isOn)
            {
                PlayerPrefs.SetInt("Quality", 0);              
                QualitySettings.SetQualityLevel(1, true);
                ResolutionRatio(1);
                Application.targetFrameRate = 60;
            }
        });

        High.onValueChanged.AddListener((bool isOn) =>
        {
            if (isOn)
            {
                PlayerPrefs.SetInt("Quality", 1);               
                QualitySettings.SetQualityLevel(0, true);
                ResolutionRatio(2);
                Application.targetFrameRate = 30;
            }
        });

        Sensitive.onValueChanged.AddListener((float value) =>
        {            
        });
        Distance.onValueChanged.AddListener((float value) =>
        {           
        });
        Hight.onValueChanged.AddListener((float value) =>
        { 
        });
        View.onValueChanged.AddListener((float value) =>
        {            
        });
    }

    void InitData()
    {
        if (PlayerPrefs.GetInt("Quality", 1) == 0)
        {
            Low.isOn = true;            
            QualitySettings.SetQualityLevel(1, true);
            ResolutionRatio(1);
            Application.targetFrameRate = 60;
        }
        else
        {
            High.isOn = true;          
            QualitySettings.SetQualityLevel(0, true);
            ResolutionRatio(2);
            Application.targetFrameRate = 30;
        }           
        Sensitive.value = PlayerPrefs.GetFloat("Sensitive", 2);
        Distance.value = PlayerPrefs.GetFloat("Distance", PlayerTable.Instance.cameraDis);
        Hight.value = PlayerPrefs.GetFloat("Hight", PlayerTable.Instance.cameraHight);
        View.value = PlayerPrefs.GetFloat("View", 80);
    }
    private void OnEnable()
    {
        InitData();
        ADManager._instance.showInsertDelay(0.8f, 9);
        transform.localScale = Vector3.one * 0.1f;
        transform.DOScale(Vector3.one, 0.3f);                
    }

    void FixedUpdate()
    {
        CheckMusic();
        CheckSound();
       // CheckVibratorMute();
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

    }
        
        //LevelMgr.LoadNextLv(1);
    public void ResolutionRatio(int value)
    {       
        switch (value)
        {          
            case 1:
                Screen.SetResolution(1280, 720, true);
                break;
            case 2:
                Screen.SetResolution(2400, 1080, true);
                break;           
        }
    }
}
