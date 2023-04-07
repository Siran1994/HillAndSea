using DG.Tweening;
using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

public class DropBorn : MonoBehaviour
{
    public float skillRate = 0.3f;
    public float HpBuffRate = 0.35f;
    public float DefBuffRate = 0.15f;
    public float AtkBuffRate = 0.25f;
    public float HeartBuffRate = 0.25f;
    BoxCollider boxCollider;
    private void Start()
    {      
        TryGetComponent(out boxCollider);
        DropItemOut(transform.position);//掉落系统        
    }

    #region 技能和Buff掉落
    public void DropItemOut(Vector3 pos)
    {
        if (DropManager.Instance.isEnableDropSystem && gameObject.activeInHierarchy)
            StartCoroutine(ItemDropOut(pos));
    }
    IEnumerator ItemDropOut(Vector3 pos)
    {
        float tmpRate = Random.Range(0, 100) * 0.01f;

        if (tmpRate <= skillRate)
            CreateItem(DropType.技能, DropManager.Instance.SkillItemPrefab, pos);
        else
        {
            float buffRate = Random.Range(0, 100) * 0.01f;
            if (buffRate > 0 && buffRate <= 0.36f)
                CreateItem(DropType.Buff, DropManager.Instance.BuffItemPrefab[0], pos);
            else if (buffRate > 0.36 && buffRate <= 0.58f)
                CreateItem(DropType.Buff, DropManager.Instance.BuffItemPrefab[1], pos);
            else if (buffRate > 0.58 && buffRate <= 0.8f)
                CreateItem(DropType.Buff, DropManager.Instance.BuffItemPrefab[2], pos);
            else
                CreateItem(DropType.Buff, DropManager.Instance.BuffItemPrefab[3], pos);
        }            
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
                .skillInfos[Random.Range(23, 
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
                TimeManager.Instance.DelayCallBack(DataManager.Instance.gDModeData.AutoDropTime, delegate 
                {
                    DropItemOut(transform.position);//掉落系统
                    boxCollider.enabled = true;
                });
            }
        }
    }
}