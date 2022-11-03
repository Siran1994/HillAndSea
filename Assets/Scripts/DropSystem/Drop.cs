using DG.Tweening;
using UnityEngine;

public class Drop : MonoBehaviour
{
    public DropType dropType;
    public GameObject go;    
    private float _a = 0.0f;
    private float _b = 0.0f;
    public float jumpDuration = 3f; //弹起的时间
    public float height = 50; //弹起的高度
    private float _curTime = 0.0f;
    public int count = 3; //弹起的次数
    private Vector3 _homePos = Vector3.zero;
    private Vector3 _tempPos = Vector3.zero;
    public SkillInfo CurrentSkillInfo;
    public bool isJump = true;
    void Start()
    {
        if (isJump)
        {
            _homePos = go.transform.position;
            CalculateAAndB();
        }        
    }

    private void CalculateAAndB()
    {
        _a = -4 * height / Mathf.Pow(jumpDuration, 2);
        _b = _a * (-1) * jumpDuration;
    }    
    void FixedUpdate()
    {
        if (gameObject && isJump)
        {
            if (_curTime < jumpDuration)
            {
                _curTime += Time.deltaTime;
                _tempPos = _homePos + (_a * Mathf.Pow(_curTime, 2) + _b * _curTime) * Vector3.up;
                go.transform.position = _tempPos;
            }
            else if (count > 0)
            {
                count = count - 1;
                _curTime = 0;
                height = 0.5f * height;
                jumpDuration = 0.5f * jumpDuration;
                CalculateAAndB();
            }
        }        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameObject go = null;
            if (gameObject.name != "Hp(Clone)")
                go = Instantiate(DropManager.Instance.DropEffect);
            else
                go = Instantiate(DropManager.Instance.HpEffect);
            go.transform.SetParent(PlayerCtrl.Instance.ModelNode);
            go.transform.localPosition = Vector3.zero;
            go.transform.localScale = Vector3.one * 10;
            Destroy(go, 2f);
            switch (dropType)
            {
                case DropType.蛋:
                    MusicManager.Instance.PlaySound(31);
                    transform.DOScale(Vector3.zero, 0.3f).OnComplete(delegate
                    {
                        switch (gameObject.name)
                        {
                            case "熔岩蛋(Clone)":
                                Debug.Log(gameObject.name);
                                break;
                            case "玄冥蛋(Clone)":
                                Debug.Log(gameObject.name);
                                break;
                            case "麟甲蛋(Clone)":
                                Debug.Log(gameObject.name);
                                break;
                            case "火龙蛋(Clone)":
                                Debug.Log(gameObject.name);
                                break;
                        }
                        Destroy(gameObject);
                    });
                    break;
                case DropType.技能:
                    MusicManager.Instance.PlaySound(32);
                    if (CurrentSkillInfo.skillPrefab != null)
                    {
                        GameManager.Instance.ShowMissonTips("恭喜获得技能<color=#FFCD85>" + CurrentSkillInfo.skillName + "</color>!");
                        transform.DOScale(Vector3.zero, 0.3f).OnComplete(delegate
                        {
                            GameManager.Instance.isGetDropSkill = true;
                            Messenger.Broadcast("ChangeSkill", CurrentSkillInfo.skillPrefab);
                            PlayerTable.Instance.skillCD = CurrentSkillInfo.skillCd;
                            Destroy(gameObject);                            
                        });
                    }
                    break;
                case DropType.Buff:
                    transform.DOScale(Vector3.zero, 0.3f).OnComplete(delegate
                    {                       
                        switch (gameObject.name)
                        {
                            case "Hp(Clone)":
                                MusicManager.Instance.PlaySound(30);
                                GameManager.Instance.ShowMissonTips("获得<color=blue>" + GDModeData.Instance.addHp + "</color>点血量恢复!");
                                PlayerCtrl.Instance.HUDRoot.NewText("+ " + GDModeData.Instance.addHp, PlayerCtrl.Instance.transform, Color.green, 40, 20f, 0.5f, 0f, bl_Guidance.Recover);
                                if (PlayerTable.Instance.hp < PlayerTable.Instance.maxHp)
                                {
                                    PlayerTable.Instance.hp += GDModeData.Instance.addHp;
                                    if (PlayerTable.Instance.hp > PlayerTable.Instance.maxHp)
                                        PlayerTable.Instance.hp = PlayerTable.Instance.maxHp;
                                    Messenger.Broadcast("UpdatePlayerHp"); //更新玩家信息
                                }                                                              
                                break;
                            case "Def(Clone)":
                                MusicManager.Instance.PlaySound(31);
                                GameManager.Instance.ShowMissonTips(GDModeData.Instance.BuffTime + "s内获得<color=blue>" + GDModeData.Instance.addDef + "</color>点防御加成!");
                                PlayerTable.Instance.def += GDModeData.Instance.addDef;
                                TimeManager.DelayCallBack(GDModeData.Instance.BuffTime, delegate { PlayerTable.Instance.def -= GDModeData.Instance.addDef; });
                                break;
                            case "Atk(Clone)":
                                MusicManager.Instance.PlaySound(31);
                                GameManager.Instance.ShowMissonTips(GDModeData.Instance.BuffTime + "s内获得<color=red>" + GDModeData.Instance.addAtk + "</color>点攻击加成!");
                                PlayerTable.Instance.atkValue += GDModeData.Instance.addAtk;
                                TimeManager.DelayCallBack(GDModeData.Instance.BuffTime, delegate { PlayerTable.Instance.atkValue -= GDModeData.Instance.addAtk; });
                                break;                            
                        }
                        Destroy(gameObject);
                    });
                    break;                
            }
        }
    }
}
