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
    }


    private void Start()
    {
        Vector3 point;
        if (RandomPoint(transform.position, 2f, out point))
        {
            if (navMeshAgent.Warp(point))
            {
                transform.localPosition = point;
                navMeshAgent.enabled = true;
            }              
        }
        if (navMeshAgent.isOnNavMesh)
        {
            navMeshAgent.SetDestination(player.transform.position);
            navMeshAgent.speed = speed;
            navMeshAgent.stoppingDistance = 0;
            StartCoroutine(MultDamage());
        }
    }

    bool RandomPoint(Vector3 center, float range, out Vector3 result)
    {
        Vector3 randomPoint = center + Random.insideUnitSphere * range;
        NavMeshHit hit;
        if (NavMesh.SamplePosition(randomPoint, out hit, 1.0f, NavMesh.AllAreas))
        {
            result = hit.position;
            return true;
        }
        result = Vector3.zero;
        return RandomPoint(center, range, out result);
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

            if (other.GetComponentInChildren<PlayerModelCtrl>().buffGo == null)
                DataManager.Instance.buffTable.SetBuff(BuffType.ÖÐ¶¾, other.GetComponentInChildren<PlayerModelCtrl>());
        }
    }
    bool isTrue = false;
    IEnumerator MultDamage()
    {
        if (gameObject.activeInHierarchy)
        {
            yield return new WaitForSeconds(2f);
            isTrue = !isTrue;
            boxCollider.enabled = isTrue;
            StartCoroutine(MultDamage());
        }
        else
            StopCoroutine(MultDamage());
    }
}
