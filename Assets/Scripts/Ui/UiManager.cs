using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class UiManager : MonoBehaviour
{
    public static UiManager Instance;

    public GameObject StartPanel;//开始界面
    public Button StartBtn;
    public RotaryTablePanel DrawPanel;//抽奖界面
    public GameObject SelectPanel;//选蛋界面

    public GameObject LuckyGetPanel;//中蛋界面
    public Image LuckyGetEggImg;
    public Sprite[] EggSprites;
    public Button StartHatchBtn;
    //public Button ReDrawBtn;

    public GameObject HatchPanel;//孵蛋界面
    public MyButton HatchBtn;
    public Transform HatchBtnTrans;
    public Text tips;
    public Image HatchProgress;
    public Button StartGameBtn;
    public Transform ModelNode;


    public GameObject LoadingPanel;
    public Image Progress;

    private void Init()
    {
        StartPanel.SetActive(true);
        DrawPanel.gameObject.SetActive(false);
        SelectPanel.SetActive(false);
        LuckyGetPanel.SetActive(false);
        HatchPanel.SetActive(false);
        LoadingPanel.SetActive(false);

        HatchProgress.fillAmount = 0;
        tips.text = "当前孵化进度:0%";
        Progress.fillAmount = 0;
    }


    private void Awake()
    {
        Instance = this;
    }
    private void Start()
    {
        Init();

        StartBtn.onClick.AddListener(delegate
        {
            if (PlayerPrefs.GetInt("isHaveRole", 0) == 0)//没有存档记录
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
        });

        StartHatchBtn.onClick.AddListener(delegate
        {
            Debug.Log("点击开始孵化");
            StartGameBtn.gameObject.SetActive(false);
            LuckyGetPanel.SetActive(false);
            DrawPanel.gameObject.SetActive(false);
            SelectPanel.SetActive(false);
            HatchPanel.SetActive(true);

        });
        //ReDrawBtn.onClick.AddListener(delegate
        //{
        //    Debug.Log("点击重新抽取");
        //    LuckyGetPanel.SetActive(false);
        //});

        StartGameBtn.onClick.AddListener(delegate
        {
            LoadingPanel.SetActive(true);
            Progress.DOFillAmount(1, UnityEngine.Random.Range(1, 2.5f)).OnComplete(delegate
            {
                LevelMgr.LoadNextLv(2);
            });
        });        
    }
    
    private void Update()
    {
        if (HatchBtn.IsDown)
        {
            Debug.Log("按下");
            DrawPanel.hatchEgg.HatchEffect.SetActive(true);
            HatchProgress.fillAmount += Time.deltaTime * 0.1f;

            HatchBtnTrans.DOScale(Vector3.one * 0.8f, 0.1f).SetEase(Ease.Linear);
            tips.text = "当前孵化进度:"+ (int)(HatchProgress.fillAmount*100) + "%";

            if (HatchProgress.fillAmount >= 1)
            {
                HatchBtn.IsDown = false;
                HatchBtn.gameObject.SetActive(false);
                HatchProgress.fillAmount = 1;
                HatchProgress.transform.parent.gameObject.SetActive(false);
                DrawPanel.hatchEgg.ShowOrNot(false);              

                PlayerPrefs.SetInt("isHaveRole", 1);
              //  PlayerTable.Instance.InitPlayerData(StateType.猛兽);

                ShowPlayerModel(true);

                TimeManager.DelayCallBack(1f, delegate
                 {
                     HatchProgress.fillAmount = 0;
                 });               
            }
        }
        else
            DrawPanel.hatchEgg.HatchEffect.SetActive(false);
    }

    void ShowPlayerModel(bool IsPlayScaleAni = false)
    {
        var MonsterID = PlayerPrefs.GetInt("MonsterID", 0);
        var PlayerModel = Instantiate(PlayerTable.Instance.GetPlayerInfo((PlayerType)MonsterID).prefab, ModelNode);
        PlayerModel.transform.localPosition = new Vector3(0, 0, -2f);
        var meshRenderer = PlayerModel.GetComponentInChildren<SkinnedMeshRenderer>();
        if (IsPlayScaleAni)
        {
            Shader shader = Shader.Find("Custom/InnerGloss");
            var PlayerMaterial = meshRenderer.sharedMaterial;
            var oldShader = PlayerMaterial.shader;
            Debug.Log(oldShader);
            PlayerMaterial.shader = shader;
            float v = 5;
            DOTween.To(() => v, x => v = x, 0, 5f)
                .OnUpdate(delegate
                {
                    PlayerMaterial.SetFloat("_FresnelBright", v);
                })
                .OnComplete(delegate
                {
                    PlayerMaterial.shader = oldShader;
                    StartGameBtn.gameObject.SetActive(true);
                });
            PlayerModel.transform.localScale = Vector3.zero * 0.3f;
            PlayerModel.transform.DOScale(Vector3.one * 4.5f, 0.5f);
        }
        else
        {
            PlayerModel.transform.localScale = Vector3.one * 4.5f;
        }
       
    }
}
