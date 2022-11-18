using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class UiManager : MonoBehaviour
{
    public static UiManager Instance;   
    public Button SettingBtn;

    public GameObject StartPanel; //¿ªÊ¼½çÃæ
    public Button StartBtn;
    public RotaryTablePanel DrawPanel; //³é½±½çÃæ
    public GameObject SelectPanel; //Ñ¡µ°½çÃæ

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
        SelectPanel.SetActive(false);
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
            {
                if (PlayerPrefs.GetInt("isFirstGame", 0) == 0)
                    DrawPanel.gameObject.SetActive(true);
                else
                    SelectPanel.SetActive(true);
            }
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
            ADManager._instance.showInsertDelay(0.8f, 4);
            MusicManager.Instance.PlaySound(12);
            LevelMgr.Instance.settingPanel.gameObject.SetActive(true);
        });

        StartBtn.onClick.AddListener(delegate
        {
             ADManager._instance.onEvent("clickStart");

            if (PlayerPrefs.GetInt("firstTimeEnterGame") == 1)
            {
                ADManager._instance.showInsertDelay(0.8f, 1);
            }
            else
            {
                PlayerPrefs.SetInt("firstTimeEnterGame", 1);
            }

            MusicManager.Instance.audioSource[0].Pause();
            MusicManager.Instance.PlaySound(0);
            if (PlayerPrefs.GetInt("isHaveRole", 0) == 0) //Ã»ÓÐ´æµµ¼ÇÂ¼
            {
                if (PlayerPrefs.GetInt("isFirstGame", 0) == 0)
                {
                    ADManager._instance.onEvent("enterSelectionInterface");
                    DrawPanel.gameObject.SetActive(true);
                }
                else
                    SelectPanel.SetActive(true);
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
            SelectPanel.SetActive(false);
            HatchPanel.SetActive(true);
            MusicManager.Instance.PlayMusic(5, 0);
            HatchEgg();
            PlayerPrefs.SetInt("GameOver", 0);
        });      

        StartGameBtn.onClick.AddListener(delegate
        {
             ADManager._instance.onEvent("ClickStartGame");
            MusicManager.Instance.PlaySound(11);
            LevelMgr.Instance.loadingPanel.ShowLoadingPanel(delegate { LevelMgr.Instance.LoadNextLv(2); });            
        });        
    }

    DOTweenAnimation EggAni;

    void HatchEgg()
    {
        PlayHatchSound(true);        
        EggAni = DrawPanel.hatchEgg.Eggs[PlayerPrefs.GetInt("EggId")].GetComponent<DOTweenAnimation>();
        EggAni.DOPlay();
        DrawPanel.hatchEgg.HatchEffect.SetActive(true);
       
        HatchProgress.DOFillAmount(1, OtherSetting.Instance.HatchTime)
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

                TimeManager.DelayCallBack(1f, delegate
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
            PlayerTable.Instance.stateType = StateType.Ó×ÊÞ;
            PlayerTable.Instance.InitPlayerData(PlayerTable.Instance.stateType, Random.Range(0, PlayerTable.Instance.Y_Pool.Monsters.Length));
        }         
        var PlayerModel = Instantiate(PlayerTable.Instance.prefab, ModelNode);
        if (PlayerModel.name.Equals("¾Þöï(Clone)"))
            PlayerModel.transform.localPosition = new Vector3(0, 4f, 0f);            
        else if (PlayerModel.name.Equals("×¦ÍÜ(Clone)"))
            PlayerModel.transform.localPosition = new Vector3(1.25f, 0f, 1.34f);
        else if (PlayerModel.name.Equals("Öí¸Õ÷à(Clone)"))
            PlayerModel.transform.localPosition = new Vector3(1.06f, 0f, 0.67f);
        else if (PlayerModel.name.Equals("°×ùw(Clone)")|| PlayerModel.name.Equals("¾ÞÐ«(Clone)"))
            PlayerModel.transform.localPosition = new Vector3(0, 0f, 0f);
        else if (PlayerModel.name == "¼Ä¾ÓÐ·(Clone)"|| PlayerModel.name == "µ±¿µ(Clone)")
            PlayerModel.transform.localPosition = new Vector3(0, 0f, 0f);
        else if (PlayerModel.name.Equals("¾«ÎÀ(Clone)"))
            PlayerModel.transform.localPosition = new Vector3(0, -4f, -2f);
        else
            PlayerModel.transform.localPosition = new Vector3(0, 0,-2f);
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
                    TimeManager.DelayCallBack(0.1f, delegate
                    {
                        StartGameBtn.gameObject.SetActive(true);
                    });
                });
            PlayerModel.transform.localScale = Vector3.zero;
            if (PlayerModel.name == "×¦ÍÜ(Clone)")
                PlayerModel.transform.DOScale(Vector3.one * 20f, 0.5f);
            else if (PlayerModel.name == "¼Ä¾ÓÐ·(Clone)")
                PlayerModel.transform.DOScale(Vector3.one * 10f, 0.5f);
            else if (PlayerModel.name == "¾ÅÎ²(Clone)")
                PlayerModel.transform.DOScale(Vector3.one, 0.5f);
            else if (PlayerModel.name == "»ðÁú(Clone)" || PlayerModel.name == "°×Ô³(Clone)"|| PlayerModel.name == "¾ÞÐ«(Clone)")
                PlayerModel.transform.DOScale(Vector3.one * 2f, 0.5f);
            else if (PlayerModel.name == "µ±¿µ(Clone)")
                PlayerModel.transform.DOScale(Vector3.one * 10f, 0.5f);
            else if (PlayerModel.name == "ÐÌÌì(Clone)")
                PlayerModel.transform.DOScale(Vector3.one*.8f, 0.5f);
            else
                PlayerModel.transform.DOScale(Vector3.one * 4f, 0.5f);
        }
        else
        {
            if (PlayerModel.name == "×¦ÍÜ(Clone)")
                PlayerModel.transform.localScale = Vector3.one * 20f;
            else if (PlayerModel.name == "¼Ä¾ÓÐ·(Clone)")
                PlayerModel.transform.DOScale(Vector3.one * 10f, 0.5f);
            else if (PlayerModel.name == "¾ÅÎ²(Clone)")
                PlayerModel.transform.DOScale(Vector3.one, 0.5f);
            else if (PlayerModel.name == "»ðÁú(Clone)" || PlayerModel.name == "°×Ô³(Clone)" || PlayerModel.name == "¾ÞÐ«(Clone)")
                PlayerModel.transform.DOScale(Vector3.one * 2f, 0.5f);
            else if (PlayerModel.name == "µ±¿µ(Clone)")
                PlayerModel.transform.DOScale(Vector3.one * 10f, 0.5f);
            else if (PlayerModel.name == "ÐÌÌì(Clone)")
                PlayerModel.transform.DOScale(Vector3.one * .8f, 0.5f);
            else
                PlayerModel.transform.localScale = Vector3.one * 4f;
        }       
    }

    public AudioSource audioSource;   
    public void PlayHatchSound(bool isPlay)
    {
        if (PlayerPrefs.GetInt("SoundMute", 0) == 0)
            audioSource.volume = OtherSetting.Instance.SoundVolume;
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
}
