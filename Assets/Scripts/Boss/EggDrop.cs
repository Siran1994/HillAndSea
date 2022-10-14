using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using Random = UnityEngine.Random;

public class EggDrop : MonoBehaviour
{
    public List<EggDropInfo> eggDropList = new List<EggDropInfo>();

    private void Start()
    {
        Messenger.AddListener("EggDropOut", (Vector3 pos) =>
        {
            if (gameObject.activeInHierarchy)
                EggDropOut(pos);
        });
    }

    public void EggDropOut(Vector3 pos)
    {
        StartCoroutine(DropOut(pos));
    }

    IEnumerator DropOut(Vector3 pos)
    {
        for (int i = 0; i < eggDropList.Count; i++)
        {
            float tmpRate = Random.Range(0, 100) * 0.01f;
            Debug.Log("当前概率是: " + tmpRate);
            if (tmpRate <= eggDropList[i].rate)
                CreateEgg(eggDropList[i].eggType, pos);
            yield return new WaitForSeconds(0.1f);
        }
    }

    void CreateEgg(EggType eggType, Vector3 pos)
    {
        var go = Instantiate(
                        EggTable.Instance.GetEggInfo(eggType).prefab,
                        pos,
                        Quaternion.identity);
        go.transform.localScale = Vector3.zero;
        go.transform.DOScale(Vector3.one * 5, 0.5f);
        go.transform.position = pos + new Vector3(Random.Range(-2f, 2f), 1f, Random.Range(-2f, 2f));
    }    
}

[Serializable]
public class EggDropInfo
{
    public EggType eggType;
    public float rate;//概率
}
