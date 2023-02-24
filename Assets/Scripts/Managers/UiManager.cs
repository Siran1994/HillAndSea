using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using Tangzx.ABSystem;

public class UiManager : MonoBehaviour
{
    public static UiManager Instance;   
    public Button SettingBtn;

    public GameObject StartPanel; //¿ªÊ¼½çÃæ
    public Button StartBtn;
    public RotaryTablePanel DrawPanel; //³é½±½çÃæ  

    public GameObject LuckyGetPanel; //ÖÐµ°½çÃæ
    public Image LuckyGetEggImg;
    public Sprite[] EggSprites;
    public Button StartHatchBtn;   

    public GameObject HatchPanel; //·õµ°½çÃæ
    public Text tips;
    public Image HatchProgress;
    public Button StartGameBtn;
    public Transform ModelNode;  
   
    private void Init()
    {
        StartPanel.SetActive(true);      
        DrawPanel.gameObject.SetActive(false);      
        LuckyGetPanel.SetActive(false);
        HatchPanel.SetActive(false);        
    }

    private void Awake()
    {
        Instance = this;
    }
    private void Start()
    {
        HatchProgress.fillAmount = 0;
        tips.text = "µ±Ç°·õ»¯½ø¶È:0%";      

        ADManager._instance.onEvent("enterGame");
        if (PlayerPrefs.GetInt("GameOver", 0) == 1)
        {
            StartPanel.SetActive(false);
            MusicManager.Instance.audioSource[0].Pause();
            MusicManager.Instance.PlaySound(0);
            if (PlayerPrefs.GetInt("isHaveRole", 0) == 0) //Ã»ÓÐ´æµµ¼ÇÂ¼
                DrawPanel.gameObject.SetActive(true);
            else
            {
                StartGameBtn.gameObject.SetActive(true);
                ShowPlayerModel();
                DrawPanel.hatchEgg.ShowOrNot(false);
            }
        }
        else
        {
            Init();
        }
        SettingBtn.onClick.AddListener(delegate {
            //ADManager._instance.showInsertDelay(0.8f, 4);
            MusicManager.Instance.PlaySound(12);
            LevelMgr.Instance.settingPanel.gameObject.SetActive(true);
        });

        StartBtn.onClick.AddListener(delegate
        {
             ADManager._instance.onEvent("clickStart");

            if (PlayerPrefs.GetInt("firstTimeEnterGame") == 1)
            {
                //ADManager._instance.showInsertDelay(0.8f, 1);
            }
            else
            {
                PlayerPrefs.SetInt("firstTimeEnterGame", 1);
            }

            MusicManager.Instance.audioSource[0].Pause();
            MusicManager.Instance.PlaySound(0);
            if (PlayerPrefs.GetInt("isHaveRole", 0) == 0) //Ã»ÓÐ´æµµ¼ÇÂ¼
            {
                ADManager._instance.onEvent("enterSelectionInterface");
                DrawPanel.gameObject.SetActive(true);
            }
            else
            {
                DrawPanel.hatchEgg.HatchEffect.SetActive(false);
                StartGameBtn.gameObject.SetActive(true);
                ShowPlayerModel();
                DrawPanel.hatchEgg.ShowOrNot(false);
            }           
        });

        StartHatchBtn.onClick.AddListener(delegate
        {
            ADManager._instance.onEvent("clickStartHatch");
            MusicManager.Instance.PlaySound(12);           
            StartGameBtn.gameObject.SetActive(false);
            LuckyGetPanel.SetActive(false);
            DrawPanel.gameObject.SetActive(false);           
            HatchPanel.SetActive(true);
            MusicManager.Instance.PlayMusic(5, 0);
            HatchEgg();
            PlayerPrefs.SetInt("GameOver", 0);
        });      

        StartGameBtn.onClick.AddListener(delegate
        {
            ADManager._instance.onEvent("ClickStartGame");
            MusicManager.Instance.PlaySound(11);
            LevelMgr.Instance.LoadScene(2);                     
        });
      
        if (PlayerPrefs.GetInt(DataManager.Instance.otherSetting.BoardKey, 0) == 0)
        {
            AssetBundleManager.Instance.CreatePrefab("Panel.UpdateBoard", (GameObject go) =>
            {
                go.transform.SetParent(transform);
                go.transform.localPosition = Vector3.zero;
                go.GetComponent<Image>().rectTransform.sizeDelta = Vector2.zero;
            });
        }
    }

    DOTweenAnimation EggAni;

    void HatchEgg()
    {
        PlayHatchSound(true);        
        EggAni = DrawPanel.hatchEgg.Eggs[PlayerPrefs.GetInt("EggId")].GetComponent<DOTweenAnimation>();
        EggAni.DOPlay();
        DrawPanel.hatchEgg.HatchEffect.SetActive(true);
       
        HatchProgress.DOFillAmount(1, DataManager.Instance.otherSetting.HatchTime)
            .OnUpdate(delegate 
            {
                tips.text = "µ±Ç°·õ»¯½ø¶È:" + (int)(HatchProgress.fillAmount * 100) + " %";
            })
            .OnComplete(delegate 
            {
                PlayHatchSound(false);
                MusicManager.Instance.PlaySound(9);              
                HatchProgress.fillAmount = 1;
                HatchProgress.transform.parent.gameObject.SetActive(false);
                DrawPanel.hatchEgg.ShowOrNot(false);
                DrawPanel.hatchEgg.HatchEffect.SetActive(false);
                ShowPlayerModel(true);                

                TimeManager.Instance.DelayCallBack(1f, delegate
                {
                    HatchProgress.fillAmount = 0;
                });
                PlayerPrefs.SetInt("isHaveRole", 1);
            });
    }   

    void ShowPlayerModel(bool IsPlayScaleAni = false)
    {
        if (PlayerPrefs.GetInt("isHaveRole", 0) == 0)
        {
            DataManager.Instance.playerTable.stateType = StateType.Ó×ÊÞ;
            DataManager.Instance.playerTable.InitPlayerData(DataManager.Instance.playerTable.stateType, Random.Range(0, DataManager.Instance.playerTable.Y_Pool.Monsters.Length));
        }
        AssetBundleManager.Instance.CreatePrefab("Player." + DataManager.Instance.playerTable.monsterId.ToString(), (GameObject go) =>
        {
            GameObject PlayerModel = go;
            PlayerModel.transform.SetParent(ModelNode);
            PlayerModel.transform.localRotation = Quaternion.Euler(0,0,0);
            PlayerModel.transform.localPosition = Vector3.zero;
            PlayerModel.name = DataManager.Instance.playerTable.monsterName;
            var meshRenderer = PlayerModel.GetComponentInChildren<SkinnedMeshRenderer>();
            if (IsPlayScaleAni)
            {
                Shader shader = Shader.Find("Custom/InnerGloss");
                var PlayerMaterial = meshRenderer.sharedMaterial;
                var oldShader = PlayerMaterial.shader;
                PlayerMaterial.shader = shader;
                float v = 5;
                DOTween.To(() => v, x => v = x, 0, 2.5f)
                    .OnUpdate(delegate
                    {
                        PlayerMaterial.SetFloat("_FresnelBright", v);
                    })
                    .OnComplete(delegate
                    {
                        PlayerMaterial.shader = oldShader;
                        TimeManager.Instance.DelayCallBack(0.1f, delegate
                        {
                            StartGameBtn.gameObject.SetActive(true);
                        });
                    });
                PlayerModel.transform.localScale = Vector3.zero;

                SetModelSizeAndPos(PlayerModel);
            }
            else
                SetModelSizeAndPos(PlayerModel);
        });
    }

    public AudioSource audioSource;   
    public void PlayHatchSound(bool isPlay)
    {
        if (PlayerPrefs.GetInt("SoundMute", 0) == 0)
            audioSource.volume = DataManager.Instance.otherSetting.SoundVolume;
        else
            audioSource.volume = 0;
        if (PlayerPrefs.GetInt("SoundMute", 0) == 1)
            return;

        audioSource.enabled = isPlay;
        if (isPlay)
            audioSource.Play();
        else
            audioSource.Stop();
    }

    private void OnDestroy()
    {
        Messenger.ClearAllDelegate();
    }

    private void SetModelSizeAndPos(GameObject PlayerModel)
    {
        switch (DataManager.Instance.playerTable.monsterId)
        {
            case MonsterId.×¦ÍÜ:
                PlayerModel.transform.DOScale(Vector3.one * 20f, 0.5f);
                PlayerModel.transform.localPosition = new Vector3(1.25f, 0f, 1.34f);
                break;
            case MonsterId.ÏÉÑò:
                PlayerModel.transform.DOScale(Vector3.one * 5f, 0.5f);
                PlayerModel.transform.localPosition = new Vector3(2f, 0f, 0f);
                break;
            case MonsterId.Öí¸Õ÷à:
                PlayerModel.transform.DOScale(Vector3.one * 4f, 0.5f);
                PlayerModel.transform.localPosition = new Vector3(1.06f, 0f, 0.67f);
                break;               
            case MonsterId.°×ùw:
                PlayerModel.transform.DOScale(Vector3.one * 4f, 0.5f);
                PlayerModel.transform.localPosition = new Vector3(1.31f, 0f, 2f);
                break;               
            case MonsterId.ó¦Ð·:
                PlayerModel.transform.DOScale(Vector3.one * 4f, 0.5f);
                PlayerModel.transform.localPosition = new Vector3(0f, -1f, 0);
                break;
            case MonsterId.÷è÷ë:
                PlayerModel.transform.DOScale(Vector3.one * 5f, 0.5f);
                PlayerModel.transform.localPosition = new Vector3(2f, 0f, 0f);
                break;
            case MonsterId.¾Þ¼×³æ:
            case MonsterId.¼¦ÉßÊÞ:
            case MonsterId.¿ÖÒÏ:                
            case MonsterId.ºÀò¼:               
            case MonsterId.À÷¹î:                
            case MonsterId.¹Æµñ:               
            case MonsterId.ºÏè×:                             
            case MonsterId.½ðÎÚ:
                PlayerModel.transform.DOScale(Vector3.one * 4f, 0.5f);
                break;
            case MonsterId.¾Ù¸¸:
            case MonsterId.Å­ÐÜ:
            case MonsterId.»«Ñ‘:
            case MonsterId.°×»¢:             
            case MonsterId.ÐþÎä:               
            case MonsterId.ÖòÁú:              
            case MonsterId.ÇàÁú:               
            case MonsterId.ÖìÈ¸:
                PlayerModel.transform.DOScale(Vector3.one * 3f, 0.5f);
                break;              
            case MonsterId.¾ÞÐ«:               
            case MonsterId.°×Ô³:               
            case MonsterId.»ðÁú:
                PlayerModel.transform.DOScale(Vector3.one * 2f, 0.5f);
                PlayerModel.transform.localPosition = new Vector3(0, 0f, 0f);
                break;
            case MonsterId.¾Þöï:
                PlayerModel.transform.DOScale(Vector3.one * 4, 0.5f);
                PlayerModel.transform.localPosition = new Vector3(0, 4f, 0f);
                break;
            case MonsterId.¾«ÎÀ:
                PlayerModel.transform.DOScale(Vector3.one * 4, 0.5f);
                PlayerModel.transform.localPosition = new Vector3(0, -4f, -2f);
                break;             
            case MonsterId.¼Ä¾ÓÐ·:              
            case MonsterId.µ±¿µ:
                PlayerModel.transform.DOScale(Vector3.one * 10f, 0.5f);
                PlayerModel.transform.localPosition = new Vector3(0, 0f, 0f);
                break;
            case MonsterId.÷¢Å£:
            case MonsterId.½Æ:
            case MonsterId.ïJÐ·:
            case MonsterId.Òí»¢:              
            case MonsterId.×’:              
            case MonsterId.ÅÌð­:              
            case MonsterId.»ìãç:
                PlayerModel.transform.DOScale(Vector3.one * 4, 0.5f);
                break;
            case MonsterId.¾ÅÎ²:
                PlayerModel.transform.DOScale(Vector3.one, 0.5f);
                break;                       
            case MonsterId.ÏàÁø:
                PlayerModel.transform.DOScale(Vector3.one * 2f, 0.5f);
                break;                         
            case MonsterId.ÐÌÌì:
                PlayerModel.transform.DOScale(Vector3.one * .8f, 0.5f);
                break;
            case MonsterId.°ÁØÌ:
            case MonsterId.ÖìÑá:
            case MonsterId.¿üÄ¾ÀÇ:               
            case MonsterId.üƒÉñ:                
            case MonsterId.ÇîÆæ:              
            case MonsterId.ÄêÊÞ:
                PlayerModel.transform.DOScale(Vector3.one * 2.5f, 0.5f);
                break;
            case MonsterId.²»»¯¹Ç:
                PlayerModel.transform.DOScale(Vector3.one * 1.5f, 0.5f);
                break;           
        }
    }
}
