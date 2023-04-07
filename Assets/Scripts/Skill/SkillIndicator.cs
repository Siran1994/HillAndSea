using UnityEngine;

public class SkillIndicator : MonoBehaviour
{
    private float readyTime=30; 
    private float oriSpeed; 
    private float radius = 10;
    public bool isInSkillArea;
    private BossAI targetAI;
    public GameObject nearObj = null;
    private Projector projector;

    private void Start()
    {       
        nearObj = PlayerCtrl.Instance.transform.gameObject;
        projector =transform.GetChild(0).GetComponent<Projector>();
    }
    private void OnEnable()
    {       
        Ray ray = new Ray(transform.position,Vector3.down);
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, 2, 1 << LayerMask.NameToLayer("Terrain")))
        {
            transform.up= hit.normal;
        }
    }
    public void ShowSkillArea(Vector3 pos,float dis,float time,BossAI bossAI)
    {
        targetAI = bossAI;
        gameObject.SetActive(true);
        transform.position = pos;      
        transform.localScale=new Vector3(dis,transform.localScale.y,dis);
        projector.orthographicSize = dis * .6f;       
    }    
    public Vector3 GetSkillPos()
    {
        Vector3 pos = Vector3.zero;
        Ray ray = new Ray(nearObj.transform.position, Vector3.down);
        RaycastHit raycastHit;
        if (Physics.Raycast(ray, out raycastHit, 10, 1 << LayerMask.NameToLayer("Terrain")))
        {
            pos = raycastHit.point+new Vector3(0,.2f,0);
           
        }
        return pos;
    }

    private void Update()
    {
        Debug.DrawLine(nearObj.transform.position, Vector3.down, Color.green);
        Debug.DrawRay(nearObj.transform.position, Vector3.down, Color.green);
    }
    public void CheckDamage(int value)
    {
        gameObject.SetActive(false);
        Collider[] colliders = Physics.OverlapSphere(transform.position, radius,1 << LayerMask.NameToLayer("Player"));       
        if (colliders.Length > 0)
        {               
            for (int i = 0; i < colliders.Length; i++)
            {
                switch (targetAI.enemyType)
                {
                    case EnemyType.巨蝎:
                        oriSpeed = PlayerCtrl.Instance._speed;
                        PlayerCtrl.Instance._speed /= 4;
                        Invoke("ResurmSpeed", 3f);
                        targetAI.ang = 0;
                        targetAI.SetBossState(AIState.Chase);
                        var damage = HUDText.Instance.DamageCounter
                             ((int)targetAI.currentEnemyInfo.atkValue,
                             LevelMgr.Instance.playerTable.def,
                             ArmorType.水,
                             LevelMgr.Instance.playerTable.armorType,
                             false,
                             1.5f,
                             0);
                        PlayerCtrl.Instance.UpdatePlayerHp(damage);
                        if (colliders[0].GetComponentInChildren<PlayerModelCtrl>().buffGo == null)
                            DataManager.Instance.buffTable.SetBuff(BuffType.中毒, colliders[0].GetComponentInChildren<PlayerModelCtrl>());
                        break;
                    case EnemyType.血猿:
                        var damage1 = HUDText.Instance.DamageCounter
                            ((int)targetAI.currentEnemyInfo.atkValue,
                            LevelMgr.Instance.playerTable.def,
                            ArmorType.土,
                            LevelMgr.Instance.playerTable.armorType,
                            false,
                            1.5f,
                            0);
                        PlayerCtrl.Instance.UpdatePlayerHp(damage1);
                        if (colliders[0].GetComponentInChildren<PlayerModelCtrl>().buffGo == null)
                            DataManager.Instance.buffTable.SetBuff(BuffType.眩晕, colliders[0].GetComponentInChildren<PlayerModelCtrl>());
                        break;
                    case EnemyType.火龙:
                        var damage2 = HUDText.Instance.DamageCounter
                            ((int)targetAI.currentEnemyInfo.atkValue,
                            LevelMgr.Instance.playerTable.def,
                            ArmorType.火,
                            LevelMgr.Instance.playerTable.armorType,
                            false,
                            1.5f,
                            0);
                        PlayerCtrl.Instance.UpdatePlayerHp(damage2);
                        if (colliders[0].GetComponentInChildren<PlayerModelCtrl>().buffGo == null)
                            DataManager.Instance.buffTable.SetBuff(BuffType.烧灼, colliders[0].GetComponentInChildren<PlayerModelCtrl>());
                        break;
                }
            }            
        }
        else
        {
            Debug.Log("不在技能范围");
            if (targetAI.enemyType == EnemyType.巨蝎) targetAI.SetBossState(AIState.Move);
        }
        if (targetAI.enemyType == EnemyType.火龙) targetAI.SetBossState(AIState.FlyIdle);
        if (targetAI.enemyType == EnemyType.血猿) targetAI.SetBossState(AIState.Chase);

    }

    private void ResurmSpeed()
    {        
        PlayerCtrl.Instance._speed = oriSpeed;
    }
}
