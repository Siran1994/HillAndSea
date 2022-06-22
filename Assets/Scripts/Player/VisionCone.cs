using System.Collections;
using UnityEngine;
using DG.Tweening;
/*****************************************
	 �ļ�:   VisionCone.cs
	 ����:   Siran
	 ����:   2021/8/27 17:14:35
	 ����:   ��Ұ���
 *****************************************/
public class VisionCone : MonoBehaviour
{
    [Header("Vision")]
    public float vision_angle = 30f;
    public float vision_range = 5f;
    public float vision_near_range = 3f;
    public LayerMask obstacle_mask = ~(0);

    [Header("Optimization")]
    public int precision = 60;
    public float refresh_rate = 0f;

    private float timer = 0f;

    private void Update()
    {
        timer += Time.deltaTime;
        if (timer > refresh_rate)
        {
            timer = 0f;
            UpdateMainLevel(vision_range);           
        }
    }
   
    bool isHit = false;
    private void UpdateMainLevel(float range)
    {
        int minmax = Mathf.RoundToInt(vision_angle / 2f);
        float step_jump = Mathf.Clamp(vision_angle / precision, 0.01f, minmax);
        for (float i = -minmax; i <= minmax; i += step_jump)
        {
            float angle = (float)(i + 180f) * Mathf.Deg2Rad;
            Vector3 dir = new Vector3(Mathf.Cos(angle) * range, 0f, Mathf.Sin(angle) * range);

            RaycastHit hit;
            Vector3 pos_world = transform.TransformPoint(Vector3.zero);
            Vector3 dir_world = transform.TransformDirection(dir.normalized);
            bool ishit = Physics.Raycast(new Ray(pos_world, dir_world), out hit, range, obstacle_mask.value);
            if (ishit)
            {
                dir = dir.normalized * hit.distance;
                if (hit.collider.CompareTag("Enemy") && isHit == false)
                {
                    isHit = true;
                    Invoke("CloseHpPanel", 5);
                    enemyAi = hit.collider.GetComponent<EnemyAi>();
                    enemyAi.hpPanel.SetActive(true);

                    Messenger.Broadcast("ShowEnemyInfo", enemyAi.aiName, enemyAi.hp, enemyAi.enemyIcon);
                }
                Debug.DrawRay(pos_world, dir_world * (ishit ? hit.distance : range), Color.green);
            }
        }
    }

    EnemyAi enemyAi;
    void CloseHpPanel()
    {
        isHit = false;
        enemyAi.hpPanel.SetActive(false);
        Messenger.Broadcast("HideEnemyInfo", false);
    }

    
}

