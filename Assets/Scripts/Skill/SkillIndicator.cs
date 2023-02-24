using System.Collections;
using UnityEngine;

public class SkillIndicator : MonoBehaviour
{
    private float readyTime=30;
    private float oriRadius;
    private float oriSpeed;
    private Material material;
    private float radius = 10;
    public bool isInSkillArea;
    private BossAI targetAI;
    public GameObject nearObj = null;
    private Projector projector;

    private void Start()
    {
        material = transform.GetChild(0).GetComponent<MeshRenderer>().material;
        oriRadius = transform.GetComponent<MeshFilter>().mesh.bounds.size.x/2;
        nearObj = GameObject.FindGameObjectWithTag("Player").gameObject;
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
        radius = oriRadius*dis;
        transform.localScale=new Vector3(dis,transform.localScale.y,dis);
        projector.orthographicSize = dis * .6f;
        StopCoroutine("StartTimer");
        StartCoroutine("StartTimer");
    }
    private IEnumerator StartTimer()
    {
        int index = 0;
        material.color = new Color(material.color.r, material.color.g, material.color.b, 0.1f);
        projector.material = material;
        while (index <readyTime)
        {
            yield return new WaitForSeconds(0.1f);
            ++index;
            material.color=new Color(material.color.r, material.color.g, material.color.b, material.color.a+0.02f);
            projector.material = material;
        }        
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
    //private void Update()
    //{
    //    Debug.DrawLine(nearObj.transform.position, Vector3.down, Color.green);
    //    Debug.DrawRay(nearObj.transform.position, Vector3.down, Color.green);
    //}
    public void CheckDamage(int value)
    {
        if (gameObject != null)
            gameObject.SetActive(false);

        Collider[] colliders = Physics.OverlapSphere(transform.position, radius,1 << LayerMask.NameToLayer("Player"));       
        if (colliders.Length > 0)
        {
            nearObj = GameObject.FindGameObjectWithTag("Player").gameObject;          
            for (int i = 0; i < colliders.Length; i++)
            {
                int damage = 0;
                if (targetAI.currentEnemyInfo.atkValue < DataManager.Instance.playerTable.def)
                    damage = (int)(targetAI.currentEnemyInfo.atkValue * Random.Range(0.85f, 1.15f));
                else
                    damage = (int)((targetAI.currentEnemyInfo.atkValue - DataManager.Instance.playerTable.def) * 1.5f * Random.Range(0.85f, 1.15f));
                PlayerCtrl.Instance.UpdatePlayerHp(damage);
            }
            if (targetAI.enemyType == EnemyType.巨蝎)
            {
                oriSpeed = PlayerCtrl.Instance._speed;
                PlayerCtrl.Instance._speed /= 4;
                Invoke("ResurmSpeed", 3f);               
                targetAI.ang = 0;
                targetAI.SetBossState(AIState.Chase);
                return;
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
