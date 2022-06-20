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
        Messenger.Broadcast("UpdateEnemyInfo", false);
    }

    #region 相机震动

    void CallBack()
    {
        Camera.main.DOShakePosition(0.5f, 0.3f).SetEase(Ease.OutBack);
        CameraShake();
    }

    public void CameraShake()
    {
        HitPause();
        TakeShake();
    }
    public void HitPause(int duration = 1)
    {
        StartCoroutine(Pause(duration));
    }
    IEnumerator Pause(int duration = 1)
    {
        float pauseTime = duration / 60f;
        Time.timeScale = 0;
        yield return new WaitForSecondsRealtime(pauseTime);
        Time.timeScale = 1;
    }
    bool isShake = false;

    public void TakeShake(float duration = 0.25f, float strength = 0.25f)
    {
        StartCoroutine(Shake(duration, strength));
    }
    IEnumerator Shake(float duration = 0.3f, float strength = 0.1f)
    {
        isShake = true;
        Transform camera = Camera.main.transform;
        Vector3 startPos = camera.position;
        while (duration > 0)
        {
            camera.position = UnityEngine.Random.insideUnitSphere * strength + startPos;
            duration -= Time.deltaTime;
            yield return null;
        }
        camera.position = startPos;
        isShake = false;
    }
    #endregion
}

