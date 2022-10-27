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
            switch (dropType)
            {

                case DropType.蛋:
                    transform.DOScale(Vector3.zero, 0.5f).OnComplete(delegate
                    {
                        Destroy(gameObject);
                    });
                    break;
                case DropType.技能:
                    if (DropManager.Instance.CurrentSkillInfo.skillPrefab != null)
                    {
                        transform.DOScale(Vector3.zero, 0.5f).OnComplete(delegate
                         {
                             Destroy(gameObject);
                             Messenger.Broadcast("ChangeSkill", DropManager.Instance.CurrentSkillInfo.skillPrefab);
                             PlayerTable.Instance.skillCD = DropManager.Instance.CurrentSkillInfo.skillCd;
                         });                       
                    }
                    break;
                case DropType.Buff:
                    transform.DOScale(Vector3.zero, 0.5f).OnComplete(delegate
                    {
                        Destroy(gameObject);
                    });
                    break;                
            }
        }
    }
}
