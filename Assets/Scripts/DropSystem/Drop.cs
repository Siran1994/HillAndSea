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
        TimeManager.Instance.DelayCallBack(1.5f, delegate { boxCollider.enabled = true; });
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
                                DataManager.Instance.eggTable.SetEggCount("ÈÛÑÒµ°", 1);
                                GameManager.Instance.ShowMissonTips("¹§Ï²»ñµÃ<t=1,3> <color=#ffffff>ÈÛÑÒµ°x1</color>!");
                                break;
                            case "ÐþÚ¤µ°":
                                DataManager.Instance.eggTable.SetEggCount("ÐþÚ¤µ°", 1);
                                GameManager.Instance.ShowMissonTips("¹§Ï²»ñµÃ<t=1,4> <color=#3073cf>ÐþÚ¤µ°x1</color>!");
                                break;
                            case "ÁÛ¼×µ°":
                                DataManager.Instance.eggTable.SetEggCount("ÁÛ¼×µ°", 1);
                                GameManager.Instance.ShowMissonTips("¹§Ï²»ñµÃ<t=1,5> <color=#be30cf>ÁÛ¼×µ°x1</color>!");
                                break;
                            case "»ðÁúµ°":
                                DataManager.Instance.eggTable.SetEggCount("»ðÁúµ°", 1);
                                GameManager.Instance.ShowMissonTips("¹§Ï²»ñµÃ<t=1,6> <color=#e3a31b>»ðÁúµ°x1</color>!");
                                break;
                            case "±ÌÑ×µ°":
                                DataManager.Instance.eggTable.SetEggCount("±ÌÑ×µ°", 1);
                                GameManager.Instance.ShowMissonTips("¹§Ï²»ñµÃ<t=1,7> <color=#e3a31b>±ÌÑ×µ°x1</color>!");
                                break;
                            case "½á¾§µ°":
                                DataManager.Instance.eggTable.SetEggCount("½á¾§µ°", 1);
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
                            DataManager.Instance.playerTable.skillCD = CurrentSkillInfo.skillCd;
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
                                HUDText.Instance.Add("<color=#53c45b>ÑªÁ¿+" + DataManager.Instance.gDModeData.addHp + "</color>", PlayerCtrl.Instance.transform.position, Color.white, AniType.Recover, 1);
                                if (DataManager.Instance.gDModeData.Hp < DataManager.Instance.gDModeData.MaxHp)
                                {
                                    DataManager.Instance.gDModeData.Hp += DataManager.Instance.gDModeData.addHp;
                                    if (DataManager.Instance.gDModeData.Hp > DataManager.Instance.gDModeData.MaxHp)
                                        DataManager.Instance.gDModeData.Hp = DataManager.Instance.gDModeData.MaxHp;
                                    Messenger.Broadcast("UpdatePlayerHp"); //¸üÐÂÍæ¼ÒÐÅÏ¢
                                }                                                              
                                break;
                            case "Def(Clone)":
                                Messenger.Broadcast("ShowPropUp", 2);
                                MusicManager.Instance.PlaySound(31);
                                HUDText.Instance.Add("<color=#f1b83e>·ÀÓù+" + DataManager.Instance.gDModeData.addDef + "</color>", PlayerCtrl.Instance.transform.position, Color.white, AniType.Recover, 1);                               
                                DataManager.Instance.gDModeData.Def += DataManager.Instance.gDModeData.addDef;                              
                                break;
                            case "Atk(Clone)":
                                Messenger.Broadcast("ShowPropUp", 0);
                                MusicManager.Instance.PlaySound(31);
                                HUDText.Instance.Add("<color=#f1783e>¹¥»÷+" + DataManager.Instance.gDModeData.addAtk + "</color>", PlayerCtrl.Instance.transform.position, Color.white, AniType.Recover, 1);                               
                                DataManager.Instance.gDModeData.Atk += DataManager.Instance.gDModeData.addAtk;                               
                                break;
                            case "Heart(Clone)":
                                Messenger.Broadcast("ShowPropUp", 1);
                                MusicManager.Instance.PlaySound(31);
                                HUDText.Instance.Add("<color=green>ÑªÁ¿ÉÏÏÞ+" + DataManager.Instance.gDModeData.addMaxHp + "</color>", PlayerCtrl.Instance.transform.position, Color.white, AniType.Recover, 1);  
                                DataManager.Instance.gDModeData.MaxHp += DataManager.Instance.gDModeData.addMaxHp;
                                if (DataManager.Instance.gDModeData.Hp < DataManager.Instance.gDModeData.MaxHp)
                                {
                                    DataManager.Instance.gDModeData.Hp += DataManager.Instance.gDModeData.addMaxHp;
                                    if (DataManager.Instance.gDModeData.Hp > DataManager.Instance.gDModeData.MaxHp)
                                        DataManager.Instance.gDModeData.Hp = DataManager.Instance.gDModeData.MaxHp;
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
