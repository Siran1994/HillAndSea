using UnityEngine;

public class JuKun : MonoBehaviour
{
    public BossAI bossAI;

    private void Start()
    {
        bossAI.navMeshAgent.enabled = false;
    }

    private void LateUpdate()
    {
        Debug.Log(Vector3.Distance(bossAI.player.transform.position, transform.position));
        if (Vector3.Distance(bossAI.player.transform.position, transform.position) <= 90)
        {
            bossAI.anim.enabled = true;
        }
    }

}
