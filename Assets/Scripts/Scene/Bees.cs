using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class Bees : MonoBehaviour
{
    public NavMeshAgent navMeshAgent;
    public GameObject player;
    public SphereCollider boxCollider;
    public float speed = 5f;
    public int Atk = 500;


    public void Awake()
    {
        TryGetComponent(out navMeshAgent);
        player = PlayerCtrl.Instance.transform.gameObject;
        player.GetComponent<NavMeshObstacle>().enabled = false;
        Destroy(gameObject, 10f);
        boxCollider.enabled = false;
    }


    private void Start()
    {       
        if (navMeshAgent.isOnNavMesh)
        {
            transform.position = player.transform.position + Vector3.back * 1.5f;
            navMeshAgent.SetDestination(player.transform.position);
            navMeshAgent.speed = speed;
            navMeshAgent.stoppingDistance = 0;
            StartCoroutine(MultDamage());
        }
    }    
    private void LateUpdate()
    {
        if (navMeshAgent.isOnNavMesh && player != null)
            navMeshAgent.SetDestination(player.transform.position);
    }
    private void OnDestroy()
    {
        player.GetComponent<NavMeshObstacle>().enabled = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && PlayerCtrl.Instance.isGod == false)
        {
            GameObject effct = Instantiate(DataManager.Instance.effectTable.GetEffect(0),
                          new Vector3(transform.position.x, transform.position.y + 1.0f, transform.position.z) + transform.forward,
                          Quaternion.identity);

            var damage = HUDText.Instance.DamageCounter
                        (Atk,
                        LevelMgr.Instance.playerTable.def,
                        ArmorType.Ë®,
                        LevelMgr.Instance.playerTable.armorType,
                        false,
                        1.5f,
                        0);
            PlayerCtrl.Instance.UpdatePlayerHp(damage);

           // if (other.GetComponentInChildren<PlayerModelCtrl>().buffGo == null)
               // DataManager.Instance.buffTable.SetBuff(BuffType.ÖÐ¶¾, other.GetComponentInChildren<PlayerModelCtrl>());
        }
    }
    bool isTrue = false;
    IEnumerator MultDamage()
    {
        if (gameObject.activeInHierarchy)
        {
            yield return new WaitForSeconds(3f);
            isTrue = !isTrue;
            boxCollider.enabled = isTrue;
            StartCoroutine(MultDamage());
        }
        else
            StopCoroutine(MultDamage());
    }
}
