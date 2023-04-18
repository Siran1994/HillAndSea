using UnityEngine;
public class BossDoor : MonoBehaviour
{
    public Animator animator;
    public GameObject Effect;   
    public SceneId SceneId;   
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
                case SceneId.始龙之地:
                case SceneId.九黎沼泽:
                case SceneId.大荒之地:
                case SceneId.劫烬火山:
                case SceneId.蓬莱仙岛:
                    title = "解锁新的世界";
                    desc = "是否要进入新的山海大陆?";                   
                    EnterBossScene(title, desc);                    
                    break;
                case SceneId.黄金沙漠:
                    title = "Boss挑战"; 
                    desc = "是否进入黄金沙漠挑战魔鏖巨蝎?";
                    EnterBossScene(title, desc);
                    break;
                case SceneId.旷野森林:
                    title = "Boss挑战"; 
                    desc = "是否进入旷野森林挑战齐天巨猿?";
                    EnterBossScene(title, desc);
                    break;
                case SceneId.炎热地狱:
                    title = "Boss挑战";
                    desc = "是否进入炎热地狱挑战炼狱魔龙?";
                    EnterBossScene(title, desc);
                    break;
                case SceneId.无尽大海:
                    title = "Boss挑战"; 
                    desc = "是否进入无尽大海挑战噬月巨鲲?";
                    EnterBossScene(title, desc);
                    break;
                case SceneId.青丘之山:
                    title = "Boss挑战"; 
                    desc = "是否进入青丘之山挑战涂山九尾?";
                    EnterBossScene(title, desc);
                    break;
                case SceneId.神魔战场:
                    title = "Boss挑战"; 
                    desc = "是否进入神魔战场挑战魔兵刑天?";
                    EnterBossScene(title, desc);
                    break;
                case SceneId.失落天宫:
                    title = "Boss挑战"; 
                    desc = "是否进入失落天宫挑战四方位神兽?";
                    EnterBossScene(title, desc);
                    break;
                case SceneId.云顶天宫:
                    title = "Boss挑战";
                    desc = "是否进入云顶天宫挑战不死菩提树?";
                    EnterBossScene(title, desc);
                    break;
            }            
        }           
    }
    void EnterBossScene(string title, string hint)//弹窗询问是否进入目标场景
    {
        TipManager.Instance.ShowPopup(title, hint, delegate
        {           
            ShowEffect();
            PlayerCtrl.Instance.canMove = false;
            TimeManager.Instance.DelayCallBack(2f, delegate
            {
                MusicManager.Instance.PlaySound(16);
                if (GameManager.Instance.isGodWarMode)
                {
                    Messenger.Broadcast("EnterGDMode", false);
                    GameManager.Instance.isGodWarMode = false;
                    GDModeUi.Instance.gameObject.SetActive(false);
                }
                LevelMgr.Instance.LoadScene(SceneId);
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
            TimeManager.Instance.DelayCallBack(2, delegate { Effect.SetActive(false); });
        }      
        MusicManager.Instance.PlaySound(25);
    }   
}  