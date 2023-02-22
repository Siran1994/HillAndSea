using DG.Tweening;
using Tangzx.ABSystem;
using UnityEngine;

public class Drop : MonoBehaviour
{
    public DropType dropType;
    public GameObject go;    
    private float _a = 0.0f;
    private float _b = 0.0f;
    public float jumpDuration = 3f; //µ¯ÆðµÄÊ±¼ä
    public float height = 50; //µ¯ÆðµÄ¸ß¶È
    private float _curTime = 0.0f;
    public int count = 3; //µ¯ÆðµÄ´ÎÊý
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
            if (gameObject.name != "DropItem.Hp")
            {                
                AssetBundleManager.Instance.CreatePrefab("Effects.WhiteOrbConsume", (GameObject go) =>
                {                   
                    go.transform.SetParent(PlayerCtrl.Instance.ModelNode);
                    go.transform.localPosition = Vector3.zero;
                    go.transform.localScale = Vector3.one * 10;
                    Destroy(go, 2f);
                });
            }
            else
            {
                AssetBundleManager.Instance.CreatePrefab("Effects.HpEffect", (GameObject go) =>
                {
                    go.transform.SetParent(PlayerCtrl.Instance.ModelNode);
                    go.transform.localPosition = Vector3.zero;
                    go.transform.localScale = Vector3.one * 10;
                    Destroy(go, 2f);
                });               
            }
            switch (dropType)
            {
                case DropType.µ°:
                    MusicManager.Instance.PlaySound(31);
                    transform.DOScale(Vector3.zero, 0.3f).OnComplete(delegate
                    {
                        switch (gameObject.name)
                        {
                            case "ÈÛÑÒµ°":
                                EggTable.Instance.SetEggCount("ÈÛÑÒµ°", 1);
                                GameManager.Instance.ShowMissonTips("¹§Ï²»ñµÃ<t=1,3> <color=#ffffff>ÈÛÑÒµ°x1</color>!");
                                break;
                            case "ÐþÚ¤µ°":
                                EggTable.Instance.SetEggCount("ÐþÚ¤µ°", 1);
                                GameManager.Instance.ShowMissonTips("¹§Ï²»ñµÃ<t=1,4> <color=#3073cf>ÐþÚ¤µ°x1</color>!");
                                break;
                            case "ÁÛ¼×µ°":
                                EggTable.Instance.SetEggCount("ÁÛ¼×µ°", 1);
                                GameManager.Instance.ShowMissonTips("¹§Ï²»ñµÃ<t=1,5> <color=#be30cf>ÁÛ¼×µ°x1</color>!");
                                break;
                            case "»ðÁúµ°":
                                EggTable.Instance.SetEggCount("»ðÁúµ°", 1);
                                GameManager.Instance.ShowMissonTips("¹§Ï²»ñµÃ<t=1,6> <color=#e3a31b>»ðÁúµ°x1</color>!");
                                break;
                            case "±ÌÑ×µ°":
                                EggTable.Instance.SetEggCount("±ÌÑ×µ°", 1);
                                GameManager.Instance.ShowMissonTips("¹§Ï²»ñµÃ<t=1,7> <color=#e3a31b>±ÌÑ×µ°x1</color>!");
                                break;
                            case "½á¾§µ°":
                                EggTable.Instance.SetEggCount("½á¾§µ°", 1);
                                GameManager.Instance.ShowMissonTips("¹§Ï²»ñµÃ<t=1,8> <color=#e3a31b>½á¾§µ°x1</color>!");
                                break;
                        }
                        Destroy(gameObject);
                    });
                    break;
                case DropType.¼¼ÄÜ:
                    MusicManager.Instance.PlaySound(32);
                    if (CurrentSkillInfo.prefabName != null)
                    {
                        HUDText.Instance.Add("»ñµÃ<color=#286fe5>" + CurrentSkillInfo.skillName + "</color>", PlayerCtrl.Instance.transform.position, Color.white, AniType.Recover,1);
                        transform.DOScale(Vector3.zero, 0.3f).OnComplete(delegate
                        {
                            GameManager.Instance.isGetDropSkill = true;
                            Messenger.Broadcast("ChangeSkill", CurrentSkillInfo.prefabName);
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
                                HUDText.Instance.Add("<color=#53c45b>ÑªÁ¿+" + GDModeData.Instance.addHp + "</color>", PlayerCtrl.Instance.transform.position, Color.white, AniType.Recover, 1);
                                if (GDModeData.Instance.Hp < GDModeData.Instance.MaxHp)
                                {
                                    GDModeData.Instance.Hp += GDModeData.Instance.addHp;
                                    if (GDModeData.Instance.Hp > GDModeData.Instance.MaxHp)
                                        GDModeData.Instance.Hp = GDModeData.Instance.MaxHp;
                                    Messenger.Broadcast("UpdatePlayerHp"); //¸üÐÂÍæ¼ÒÐÅÏ¢
                                }                                                              
                                break;
                            case "Def(Clone)":
                                Messenger.Broadcast("ShowPropUp", 2);
                                MusicManager.Instance.PlaySound(31);
                                HUDText.Instance.Add("<color=#f1b83e>·ÀÓù+" + GDModeData.Instance.addDef + "</color>", PlayerCtrl.Instance.transform.position, Color.white, AniType.Recover, 1);                               
                                GDModeData.Instance.Def += GDModeData.Instance.addDef;                              
                                break;
                            case "Atk(Clone)":
                                Messenger.Broadcast("ShowPropUp", 0);
                                MusicManager.Instance.PlaySound(31);
                                HUDText.Instance.Add("<color=#f1783e>¹¥»÷+" + GDModeData.Instance.addAtk + "</color>", PlayerCtrl.Instance.transform.position, Color.white, AniType.Recover, 1);                               
                                GDModeData.Instance.Atk += GDModeData.Instance.addAtk;                               
                                break;
                            case "Heart(Clone)":
                                Messenger.Broadcast("ShowPropUp", 1);
                                MusicManager.Instance.PlaySound(31);
                                HUDText.Instance.Add("<color=green>ÑªÁ¿ÉÏÏÞ+" + GDModeData.Instance.addMaxHp + "</color>", PlayerCtrl.Instance.transform.position, Color.white, AniType.Recover, 1);  
                                GDModeData.Instance.MaxHp += GDModeData.Instance.addMaxHp;
                                if (GDModeData.Instance.Hp < GDModeData.Instance.MaxHp)
                                {
                                    GDModeData.Instance.Hp += GDModeData.Instance.addMaxHp;
                                    if (GDModeData.Instance.Hp > GDModeData.Instance.MaxHp)
                                        GDModeData.Instance.Hp = GDModeData.Instance.MaxHp;
                                    Messenger.Broadcast("UpdatePlayerHp"); //¸üÐÂÍæ¼ÒÐÅÏ¢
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
