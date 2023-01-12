using UnityEngine;

public class BossDoor : MonoBehaviour
{
    public Animator animator;
    public GameObject Effect;   
    public BossSceneId SceneId;   
    private void Start()
    {
        Messenger.AddListener("EnterGDScene", delegate
        {           
            EnterBossScene(BossSceneId.刑天);  
            
        });
        Messenger.AddListener("EnterSkyScene", delegate
        {            
            EnterBossScene(BossSceneId.天宫);
            GameManager.Instance.btnGroups.GDSceneBtn.gameObject.SetActive(false);
            GameManager.Instance.btnGroups.SkySceneBtn.gameObject.SetActive(false);
        });
    }    
    private void OnTriggerEnter(Collider other)//传送门
    {       
        if (other.CompareTag("Player"))
        {
            PlayerCtrl.Instance.isGod = true;
            MusicManager.Instance.PlaySound(15);           
            string title = "";
            string desc = "";            
            switch (SceneId)
            {
                case BossSceneId.大世界:
                    title = "返回山海大陆";
                    desc = "是否要返回山海大陆?";                   
                    EnterBossScene(title, desc, 0);
                    GameManager.Instance.btnGroups.ReturnBigWorld();
                    break;
                case BossSceneId.巨蝎:
                    title = "Boss挑战"; 
                    desc = "是否进入黄金沙漠挑战魔鏖巨蝎?";
                    EnterBossScene(title, desc);
                    break;
                case BossSceneId.白猿:
                    title = "Boss挑战"; 
                    desc = "是否进入旷野森林挑战齐天巨猿?";
                    EnterBossScene(title, desc);
                    break;
                case BossSceneId.火龙:
                    title = "Boss挑战";
                    desc = "是否进入炎热地狱挑战炼狱魔龙?";
                    EnterBossScene(title, desc);
                    break;
                case BossSceneId.巨鲲:
                    title = "Boss挑战"; 
                    desc = "是否进入无尽大海挑战噬月巨鲲?";
                    EnterBossScene(title, desc);
                    break;
                case BossSceneId.九尾狐:
                    title = "Boss挑战"; 
                    desc = "是否进入青丘之山挑战涂山九尾?";
                    EnterBossScene(title, desc);
                    break;
                case BossSceneId.刑天:
                    title = "Boss挑战"; 
                    desc = "是否进入神魔战场挑战魔兵刑天?";
                    EnterBossScene(title, desc);
                    break;
                case BossSceneId.天宫:
                    title = "Boss挑战"; 
                    desc = "是否进入失落天宫挑战四方位神兽?";
                    EnterBossScene(title, desc);
                    break;
                case BossSceneId.人参果树精:
                    title = "Boss挑战";
                    desc = "是否进入云顶天宫挑战不死菩提树?";
                    EnterBossScene(title, desc);
                    break;
            }            
        }           
    }
    //临时需求
    void EnterBossScene(BossSceneId bossSceneId, int isInBossRoom = 1)//弹窗询问是否进入目标场景
    {
        PlayerPrefs.SetInt("InBossRoom", isInBossRoom);
        ShowEffect();
        PlayerCtrl.Instance.canMove = false;
        TimeManager.DelayCallBack(2f, delegate
        {
            MusicManager.Instance.PlaySound(16);
            SceneCtrl.Instance.EnterBossRoom(bossSceneId);
        });
    }

    void EnterBossScene(string title, string hint, int isInBossRoom = 1)//弹窗询问是否进入目标场景
    {
        GameManager.Instance._Popup.ShowPopup(title, hint, delegate
        {
            PlayerPrefs.SetInt("InBossRoom", isInBossRoom);
            ShowEffect();
            PlayerCtrl.Instance.canMove = false;
            TimeManager.DelayCallBack(2f, delegate
            {
                MusicManager.Instance.PlaySound(16);
                if (GameManager.Instance.isGodWarMode)
                {
                    Messenger.Broadcast("EnterGDMode", false);
                    GameManager.Instance.isGodWarMode = false;
                    GDModeUi.Instance.gameObject.SetActive(false);
                }
                SceneCtrl.Instance.EnterBossRoom(SceneId);
            });
        }, false, true);
    }    
    private void OnTriggerExit(Collider other)
    {        
        if (other.CompareTag("Player"))
            PlayerCtrl.Instance.isGod = false;
    }
    void ShowEffect()//传送门特效
    {
        if (animator)
            animator.CrossFade("Chuansng", 0, 0, 0);
        if (Effect)
        {
            Effect.SetActive(true);
            TimeManager.DelayCallBack(2, delegate { Effect.SetActive(false); });
        }      
        MusicManager.Instance.PlaySound(25);
    }   
}  