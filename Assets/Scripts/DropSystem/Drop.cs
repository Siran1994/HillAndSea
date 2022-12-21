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
    BoxCollider boxCollider;
    void Start()
    {
        if (isJump)
        {
            _homePos = go.transform.position;
            CalculateAAndB();
        }
        TryGetComponent(out boxCollider);
        boxCollider.enabled = false;
        TimeManager.DelayCallBack(1.5f, delegate { boxCollider.enabled = true; });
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
            boxCollider.enabled = false;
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
                                EggTable.Instance.SetEggCount("熔岩蛋", 1);
                                GameManager.Instance.ShowMissonTips("恭喜获得<t=1,4> <color=#ffffff>熔岩蛋x1</color>!");
                                break;
                            case "玄冥蛋(Clone)":
                                EggTable.Instance.SetEggCount("玄冥蛋", 1);
                                GameManager.Instance.ShowMissonTips("恭喜获得<t=1,5> <color=#3073cf>玄冥蛋x1</color>!", 1);
                                break;
                            case "鳞甲蛋(Clone)":
                                EggTable.Instance.SetEggCount("鳞甲蛋", 1);
                                GameManager.Instance.ShowMissonTips("恭喜获得<t=1,6> <color=#be30cf>鳞甲蛋x1</color>!", 2);
                                break;
                            case "火龙蛋(Clone)":
                                EggTable.Instance.SetEggCount("火龙蛋", 1);
                                GameManager.Instance.ShowMissonTips("恭喜获得<t=1,7> <color=#e3a31b>火龙蛋x1</color>!", 3);
                                break;
                        }
                        Destroy(gameObject);
                    });
                    break;
                case DropType.技能:
                    MusicManager.Instance.PlaySound(32);
                    if (CurrentSkillInfo.skillPrefab != null)
                    {
                        HUDText.Instance.Add("获得<color=#286fe5>" + CurrentSkillInfo.skillName + "</color>", PlayerCtrl.Instance.transform.position, Color.white, AniType.Recover,1);
                        transform.DOScale(Vector3.zero, 0.3f).OnComplete(delegate
                        {
                            GameManager.Instance.isGetDropSkill = true;
                            Messenger.Broadcast("ChangeSkill", CurrentSkillInfo.skillPrefab);
                            PlayerTable.Instance.skillCD = CurrentSkillInfo.skillCd;
                            Destroy(gameObject);                            
                        });
                        return;
                    }
                    break;
                case DropType.Buff:
                    transform.DOScale(Vector3.zero, 0.3f).OnComplete(delegate
                    {                       
                        switch (gameObject.name)
                        {
                            case "Hp(Clone)":                              
                                MusicManager.Instance.PlaySound(30);
                                HUDText.Instance.Add("<color=#53c45b>血量+" + GDModeData.Instance.addHp + "</color>", PlayerCtrl.Instance.transform.position, Color.white, AniType.Recover, 1);
                                if (GDModeData.Instance.Hp < GDModeData.Instance.MaxHp)
                                {
                                    GDModeData.Instance.Hp += GDModeData.Instance.addHp;
                                    if (GDModeData.Instance.Hp > GDModeData.Instance.MaxHp)
                                        GDModeData.Instance.Hp = GDModeData.Instance.MaxHp;
                                    Messenger.Broadcast("UpdatePlayerHp"); //更新玩家信息
                                }                                                              
                                break;
                            case "Def(Clone)":
                                Messenger.Broadcast("ShowPropUp", 2);
                                MusicManager.Instance.PlaySound(31);
                                HUDText.Instance.Add("<color=#f1b83e>防御+" + GDModeData.Instance.addDef + "</color>", PlayerCtrl.Instance.transform.position, Color.white, AniType.Recover, 1);                               
                                GDModeData.Instance.Def += GDModeData.Instance.addDef;                              
                                break;
                            case "Atk(Clone)":
                                Messenger.Broadcast("ShowPropUp", 0);
                                MusicManager.Instance.PlaySound(31);
                                HUDText.Instance.Add("<color=#f1783e>攻击+" + GDModeData.Instance.addAtk + "</color>", PlayerCtrl.Instance.transform.position, Color.white, AniType.Recover, 1);                               
                                GDModeData.Instance.Atk += GDModeData.Instance.addAtk;                               
                                break;
                            case "Heart(Clone)":
                                Messenger.Broadcast("ShowPropUp", 1);
                                MusicManager.Instance.PlaySound(31);
                                HUDText.Instance.Add("<color=green>血量上限+" + GDModeData.Instance.addMaxHp + "</color>", PlayerCtrl.Instance.transform.position, Color.white, AniType.Recover, 1);  
                                GDModeData.Instance.MaxHp += GDModeData.Instance.addMaxHp;
                                if (GDModeData.Instance.Hp < GDModeData.Instance.MaxHp)
                                {
                                    GDModeData.Instance.Hp += GDModeData.Instance.addMaxHp;
                                    if (GDModeData.Instance.Hp > GDModeData.Instance.MaxHp)
                                        GDModeData.Instance.Hp = GDModeData.Instance.MaxHp;
                                    Messenger.Broadcast("UpdatePlayerHp"); //更新玩家信息
                                }
                                break;
                        }
                        Destroy(gameObject);
                    });
                    break;                
            }
        }
    }
}
