using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class RoleDesc : MonoBehaviour
{
    [Header("进阶怪物介绍")]   
    public Text classname;
    public Text classInfo;
    public Text classdesc;
    public GameObject[] Stars;

    public void ShowClassInfo(string name, string classinfo, string desc)//展示进阶后的怪物说明
    {
        gameObject.transform.localScale = Vector3.zero;
        gameObject.transform.DOScale(Vector3.one * 1.2f, 0.8f).SetEase(Ease.Linear);
        gameObject.transform.DOLocalMoveX(-300, 0.8f);
        classname.text = name;
        classInfo.text = classinfo;
        classdesc.text = desc;
        SetStar(LevelMgr.Instance.playerTable.stateType, Stars);
        TimeManager.Instance.DelayCallBack(5f, delegate
        {
            gameObject.transform.DOScale(Vector3.zero, 0.5f).SetEase(Ease.Linear).OnComplete(delegate
            {
                Destroy(gameObject);
            });
        });
    }

    public static void SetStar(StateType stateType, GameObject[] starList)
    {
        switch (stateType)
        {
            case StateType.幼兽:
                ShowStar(starList, 1);
                break;
            case StateType.猛兽:
                ShowStar(starList, 2);
                break;
            case StateType.荒兽:
                ShowStar(starList, 3);
                break;
            case StateType.幻兽:
                ShowStar(starList, 4);
                break;
            case StateType.神兽:
                ShowStar(starList, 5);
                break;
            case StateType.真灵:
                ShowStar(starList, 6);
                break;
        }
    }

    public static void ShowStar(GameObject[] starList, int count)
    {
        for (int i = 0; i < starList.Length; i++)
        {
            starList[i].SetActive(false);
        }
        switch (count)
        {
            case 1:
                starList[0].SetActive(true);
                break;
            case 2:
                for (int i = 0; i < starList.Length - 4; i++)
                    starList[i].SetActive(true);
                break;
            case 3:
                for (int i = 0; i < starList.Length - 3; i++)
                    starList[i].SetActive(true);
                break;
            case 4:
                for (int i = 0; i < starList.Length - 2; i++)
                    starList[i].SetActive(true);
                break;
            case 5:
                for (int i = 0; i < starList.Length - 1; i++)
                    starList[i].SetActive(true);
                break;
            case 6:
                for (int i = 0; i < starList.Length; i++)
                    starList[i].SetActive(true);
                break;
        }
    }
}
