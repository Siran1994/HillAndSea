using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
public class UiManager : MonoBehaviour
{
    public static UiManager Instance;

    public MainPanel mainPanel;//Öò¼ÈÈ»Ã»
    public DrawPanel drawPanel; //³é½±½çÃæ 
    public HatchEgg hatchEgg;

    public GameObject LuckyGetPanel; //ÖÐµ°½çÃæ
    public Button StartHatchBtn;
    public Image LuckyGetEggImg;   

    public AudioSource audioSource;
    public Transform ModelNode;//Íæ¼ÒÄ£ÐÍ¹Òµã    
    int targetIndex = 0;
    Sprite EggSprite;

    public GameObject UpdateBoard;//¸üÐÂ¹«¸æ

    private void Awake()
    {
        Instance = this;
    }
    private void Start()
    {
        //Ê×Ò³¿ªÊ¼°´Å¥
        mainPanel.StartBgBtn.onClick.AddListener(delegate
        {
            ADManager._instance.onEvent("clickStart");

            MusicManager.Instance.audioSource[0].Pause();
            MusicManager.Instance.PlaySound(0);
            if (PlayerPrefs.GetInt("isHaveRole", 0) == 0) //Ã»ÓÐ´æµµ¼ÇÂ¼
            {
                ADManager._instance.onEvent("enterSelectionInterface");
                drawPanel.gameObject.SetActive(true);//³éµ°½çÃæ
            }
            else             //´æÔÚ½ÇÉ«               
            {
                mainPanel.StartGameBtn.gameObject.SetActive(true);
                ShowPlayerModel();//Õ¹Ê¾½ÇÉ«
                hatchEgg.ShowOrNot(false);
                DestroyImmediate(LuckyGetPanel);
                DestroyImmediate(drawPanel.gameObject);
                DestroyImmediate(hatchEgg.EggPoint.gameObject);
            }
        });
        //¿ªÊ¼·õ»¯
        StartHatchBtn.onClick.AddListener(delegate
        {
            ADManager._instance.onEvent("clickStartHatch");
            MusicManager.Instance.PlaySound(12);
            LuckyGetPanel.SetActive(false);
            drawPanel.gameObject.SetActive(false);           
            HatchEgg();
        });
        //½øÈëÓÎÏ·
        mainPanel.StartGameBtn.onClick.AddListener(delegate
        {
            ADManager._instance.onEvent("ClickStartGame");
            MusicManager.Instance.PlaySound(11);

            LevelMgr.Instance.LoadScene(LevelMgr.Instance.EnterTargetScene(), delegate
            {
                if (LevelMgr.Instance.GameManagerGo == null)
                    LevelMgr.Instance.GameManagerGo = Instantiate(LevelMgr.Instance.manager).gameObject;
                else
                    LevelMgr.Instance.GameManagerGo.SetActive(true);
            });
        });
        //¸üÐÂ¹«¸æ
        if (PlayerPrefs.GetInt(DataManager.Instance.BoardKey, 0) == 0)
            UpdateBoard.SetActive(true);
        else
        {
            DestroyImmediate(UpdateBoard);
            UpdateBoard = null;
        }
    }

    public void DrawEgg(int index, Sprite taget)//³éµ°
    {
        MusicManager.Instance.PlaySound(13);
        LuckyGetPanel.transform.localScale = Vector3.zero;
        LuckyGetPanel.SetActive(true);
        LuckyGetPanel.transform.DOScale(Vector3.one, 0.5f);
        LuckyGetEggImg.sprite = taget;
        targetIndex = index;
    }

    void HatchEgg()//·õµ°
    {
        PlayHatchSound(true);//·õ»¯ÒôÐ§
        hatchEgg.Eggs[targetIndex].transform//·õµ°¶¯»­
            .DOShakeScale(1, 2, 20, 90)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1);
        hatchEgg.HatchEffect.SetActive(true);//·õ»¯ÌØÐ§

        mainPanel.ShowHatchProgress(delegate
        {
            PlayHatchSound(false);
            hatchEgg.ShowOrNot(false);
            hatchEgg.HatchEffect.SetActive(false);
            ShowPlayerModel(true);
            PlayerPrefs.SetInt("isHaveRole", 1);
        });          
    }   
    void ShowPlayerModel(bool IsPlayScaleAni = false)
    {
        if (PlayerPrefs.GetInt("isHaveRole", 0) == 0)
        {
            LevelMgr.Instance.playerTable.stateType = StateType.Ó×ÊÞ;
            LevelMgr.Instance.playerTable.InitPlayerData(LevelMgr.Instance.playerTable.stateType, Random.Range(0, LevelMgr.Instance.playerTable.Y_Pool.Monsters.Length));
        }         
        var PlayerModel = Instantiate(LevelMgr.Instance.playerTable.prefab, ModelNode);
        PlayerModel.name = LevelMgr.Instance.playerTable.monsterId.ToString();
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
                        mainPanel.StartGameBtn.gameObject.SetActive(true);
                    });
                });

            PlayerModel.transform.localScale = Vector3.zero;
            SetModelSizeAndPos(PlayerModel);
        }
        else
        {
            if (meshRenderer.sharedMaterial.shader.name != "Standard" && LevelMgr.Instance.playerTable.monsterId != MonsterId.½ðÎÚ)
                meshRenderer.sharedMaterial.shader = Shader.Find("Standard");
            SetModelSizeAndPos(PlayerModel);
        }
    }     
    void PlayHatchSound(bool isPlay)
    {
        if (PlayerPrefs.GetInt("SoundMute", 0) == 0)
            audioSource.volume = 0.5f;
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
    private void SetModelSizeAndPos(GameObject PlayerModel)
    {
        switch (LevelMgr.Instance.playerTable.monsterId)
        {
            case MonsterId.×¦ÍÜ:
                PlayerModel.transform.DOScale(Vector3.one * 20f, 0.5f);
                PlayerModel.transform.localPosition = new Vector3(1.25f, 0f, 1.34f);
                break;
            case MonsterId.êÈÂ¹:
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
            case MonsterId.É½Ð·:
                PlayerModel.transform.DOScale(Vector3.one * 4f, 0.5f);
                PlayerModel.transform.localPosition = new Vector3(0f, -1f, 0);
                break;
            case MonsterId.÷è÷ë:
                PlayerModel.transform.DOScale(Vector3.one * 5f, 0.5f);
                PlayerModel.transform.localPosition = new Vector3(2f, 0f, 0f);
                break;
            case MonsterId.ä¾Ïó:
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
            case MonsterId.Ñ×Áú:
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
            case MonsterId.¾ÅÎ²ºü:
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
