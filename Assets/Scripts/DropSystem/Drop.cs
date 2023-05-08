using DG.Tweening;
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
            GameObject go = null;
            go = Instantiate(DropManager.Instance.DropEffect);
            go.transform.SetParent(PlayerCtrl.Instance.ModelNode);
            go.transform.localPosition = Vector3.zero;
            go.transform.localScale = Vector3.one * 10;
            Destroy(go, 2f);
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
                                TipManager.Instance.ShowMissonTips("¹§Ï²»ñµÃ<t=1,3> <color=#ffffff>ÈÛÑÒµ°x1</color>!");
                                break;
                            case "ÐþÚ¤µ°":
                                DataManager.Instance.eggTable.SetEggCount("ÐþÚ¤µ°", 1);
                                TipManager.Instance.ShowMissonTips("¹§Ï²»ñµÃ<t=1,4> <color=#3073cf>ÐþÚ¤µ°x1</color>!");
                                break;
                            case "ÁÛ¼×µ°":
                                DataManager.Instance.eggTable.SetEggCount("ÁÛ¼×µ°", 1);
                                TipManager.Instance.ShowMissonTips("¹§Ï²»ñµÃ<t=1,5> <color=#be30cf>ÁÛ¼×µ°x1</color>!");
                                break;
                            case "»ðÁúµ°":
                                DataManager.Instance.eggTable.SetEggCount("»ðÁúµ°", 1);
                                TipManager.Instance.ShowMissonTips("¹§Ï²»ñµÃ<t=1,6> <color=#e3a31b>»ðÁúµ°x1</color>!");
                                break;
                            case "±ÌÑ×µ°":
                                DataManager.Instance.eggTable.SetEggCount("±ÌÑ×µ°", 1);
                                TipManager.Instance.ShowMissonTips("¹§Ï²»ñµÃ<t=1,7> <color=#e3a31b>±ÌÑ×µ°x1</color>!");
                                break;
                            case "½á¾§µ°":
                                DataManager.Instance.eggTable.SetEggCount("½á¾§µ°", 1);
                                TipManager.Instance.ShowMissonTips("¹§Ï²»ñµÃ<t=1,8> <color=#e3a31b>½á¾§µ°x1</color>!");
                                break;
                        }
                        Destroy(gameObject);
                    });
                    break;                      
            }
        }
    }
}