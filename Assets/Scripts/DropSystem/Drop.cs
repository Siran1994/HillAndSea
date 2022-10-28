using DG.Tweening;
using UnityEngine;

public class Drop : MonoBehaviour
{
    public DropType dropType;
    public GameObject go;
    public SpriteRenderer DropIcon;
    private float _a = 0.0f;
    private float _b = 0.0f;
    public float jumpDuration = 3f; //弹起的时间
    public float height = 50; //弹起的高度
    private float _curTime = 0.0f;
    public int count = 3; //弹起的次数
    private Vector3 _homePos = Vector3.zero;
    private Vector3 _tempPos = Vector3.zero;

    void Start()
    {
        _homePos = go.transform.position;
        CalculateAAndB();
    }

    private void CalculateAAndB()
    {
        _a = -4 * height / Mathf.Pow(jumpDuration, 2);
        _b = _a * (-1) * jumpDuration;
    }    
    void FixedUpdate()
    {
        if (gameObject)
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
        if (DropIcon)
            DropIcon.transform.rotation = Camera.main.transform.rotation;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("碰到玩家!!!!");
            var go = Instantiate(DropManager.Instance.DropEffect);
            go.transform.localPosition = transform.localPosition;
            Destroy(go, 2f);
            switch (dropType)
            {
                case DropType.蛋:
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
                    if (DropManager.Instance.CurrentSkillInfo.skillPrefab != null)
                    {
                        GameManager.Instance.ShowMissonTips("恭喜获得技能<color=#FFCD85>" + DropManager.Instance.CurrentSkillInfo.skillName + "</color>!");
                        transform.DOScale(Vector3.zero, 0.3f).OnComplete(delegate
                        {
                            Destroy(gameObject);
                            Messenger.Broadcast("ChangeSkill", DropManager.Instance.CurrentSkillInfo.skillPrefab);
                            PlayerTable.Instance.skillCD = DropManager.Instance.CurrentSkillInfo.skillCd;
                        });
                    }
                    break;
                case DropType.Buff:
                    transform.DOScale(Vector3.zero, 0.3f).OnComplete(delegate
                    {                       
                        switch (DropManager.Instance.CurrentSprite.name)
                        {
                            case "HP":
                                Debug.Log("当前是: 加血");                                
                                PlayerCtrl.Instance.HUDRoot.NewText("+ " + GDModeData.Instance.addHp, PlayerCtrl.Instance.transform, Color.green, 40, 20f, 0.5f, 0f, bl_Guidance.Recover);
                                if (PlayerTable.Instance.hp < PlayerTable.Instance.maxHp)
                                {
                                    PlayerTable.Instance.hp += GDModeData.Instance.addHp;
                                    if (PlayerTable.Instance.hp > PlayerTable.Instance.maxHp)
                                        PlayerTable.Instance.hp = PlayerTable.Instance.maxHp;
                                    Messenger.Broadcast("UpdatePlayerHp"); //更新玩家信息
                                }
                                break;
                            case "DEF":
                                Debug.Log("当前是: 加防");
                                GameManager.Instance.ShowMissonTips(GDModeData.Instance.BuffTime + "s内获得<color=blue>" + GDModeData.Instance.addDef + "</color>点防御加成!");
                                PlayerTable.Instance.def += GDModeData.Instance.addDef;
                                TimeManager.DelayCallBack(GDModeData.Instance.BuffTime, delegate { PlayerTable.Instance.def -= GDModeData.Instance.addDef; });
                                break;
                            case "ATK":
                                Debug.Log("当前是: 加攻");
                                GameManager.Instance.ShowMissonTips(GDModeData.Instance.BuffTime + "s内获得<color=red>" + GDModeData.Instance.addAtk + "</color>点攻击加成!");
                                PlayerTable.Instance.atkValue += GDModeData.Instance.addAtk;
                                TimeManager.DelayCallBack(GDModeData.Instance.BuffTime, delegate { PlayerTable.Instance.atkValue -= GDModeData.Instance.addAtk; });
                                break;
                            case "SPEED":
                                Debug.Log("当前是: 加速");
                                //GameManager.Instance.ShowMissonTips("15s内获得<color=#00ff00>" + "20%" + "</color>的速度加成!");
                               // PlayerCtrl.Instance.RunSpeed *= 1.2f;
                                //TimeManager.DelayCallBack(15f, delegate { PlayerCtrl.Instance.RunSpeed /= 1.2f; });
                                break;
                        }
                        Destroy(gameObject);
                    });
                    break;                
            }
        }
    }
}
