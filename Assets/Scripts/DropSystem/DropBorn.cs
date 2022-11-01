using DG.Tweening;
using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

public class DropBorn : MonoBehaviour
{
    public float skillRate = 0.3f;
    BoxCollider boxCollider;
    private void Start()
    {
        DropItemOut(transform.position);//掉落系统
        TryGetComponent(out boxCollider);
    }

    #region 技能和Buff掉落
    public void DropItemOut(Vector3 pos)
    {
        if (DropManager.Instance.isEnableDropSystem)
            StartCoroutine(ItemDropOut(pos));
    }
    IEnumerator ItemDropOut(Vector3 pos)
    {
        float tmpRate = Random.Range(0, 100) * 0.01f;

        if (tmpRate <= skillRate)
            CreateItem(DropType.技能, DropManager.Instance.SkillItemPrefab, pos);
        else
            CreateItem(DropType.Buff, DropManager.Instance.BuffItemPrefab[Random.Range(0, DropManager.Instance.BuffItemPrefab.Length)], pos);
        yield return new WaitForSeconds(0.1f);
    }
    void CreateItem(DropType dropType, GameObject dropObj, Vector3 pos)
    {
        var go = Instantiate(
                        dropObj,
                        pos,
                        Quaternion.identity);
        go.GetComponent<Drop>().isJump = false;
        go.GetComponent<Drop>().dropType = dropType;
        if (dropType == DropType.技能)
            go.GetComponent<Drop>().CurrentSkillInfo = 
                DropManager.Instance.skillTable
                .skillInfos[Random.Range(17, 
                DropManager.Instance.skillTable.skillInfos.Length)];
        go.transform.localScale = Vector3.zero;
        go.transform.SetParent(transform);
        go.transform.DOScale(Vector3.one * 1.5f, 0.3f);       
        go.transform.localPosition = new Vector3(0.069f,0.38f,1.08f);
    }
    #endregion
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {           
            boxCollider.enabled = false;
            if (transform.childCount <= 0 && gameObject.activeInHierarchy)
            {
                TimeManager.DelayCallBack(GDModeData.Instance.AutoDropTime, delegate 
                {
                    DropItemOut(transform.position);//掉落系统
                    boxCollider.enabled = true;
                });
            }
        }
    }
}


