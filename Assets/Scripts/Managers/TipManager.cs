using DG.Tweening;
using System;
using UnityEngine;
using UnityEngine.UI;

public class TipManager : MonoBehaviour
{
    public static TipManager Instance; 

    [Header("解锁提示")]
    public GameObject UnLockedTips;

    [Header("战斗力提示")]
    public GameObject PowerUpTips;

    [Header("战斗力提示")]
    public GameObject RoleDesc;

    [Header("场景物品交互")]
    public GameObject ItemPanel;

    [Header("巨龙和神蛋降临")]
    public GameObject WarningImg;

    [Header("二级弹窗公用界面")]
    public GameObject Popup;
    
    [Header("所有的画布")]
    public CanvasGroup[] canvasGroups;
    private void Awake()
    {
        Instance = this;
    }

    //展示副本解锁提示
    public void ShowUnLockedTips(string _title, string _content, int _index = 0, Action action = null)
    {
        var go = Instantiate(UnLockedTips, canvasGroups[1].transform);
        var tip = go.GetComponent<UnLockedTips>();
        tip.ShowUnLockedTips(_title, _content, _index, action);
    }
    //战力提升展示
    public void ShowPowerChange(int ori, int tar)
    {
        var go = Instantiate(PowerUpTips, canvasGroups[1].transform);
        var tip = go.GetComponent<PowerUpTips>();
        tip.ShowPowerChange(ori, tar);
    }
    //巨龙和神蛋降临提示框
    public void ShowWarningImg(Sprite sprite,Action action)
    {
        var go = Instantiate(WarningImg, canvasGroups[2].transform);
        var tip = go.GetComponent<Image>();
        TimeManager.Instance.DelayCallBack(3, delegate
        {
            tip.sprite = sprite;
            tip.DOFade(1, 1)
            .OnComplete(delegate
            {
                MusicManager.Instance.PlaySound(20);
                tip.DOFade(0, 0.7f)
                .OnComplete(delegate
                {
                    tip.DOFade(1, 0.7f)
                   .OnComplete(delegate
                   {
                       MusicManager.Instance.PlaySound(20);
                       tip.DOFade(0, 0.7f).OnComplete(delegate
                       {
                           tip.DOFade(1, 0.7f)
                           .OnComplete(delegate
                           {
                               MusicManager.Instance.PlaySound(20);
                               tip.DOFade(0, 1).OnComplete(delegate
                               {
                                   action();
                                   Destroy(go);
                               });
                           });
                       });
                   });
                });
            });
        });
    }

    //展示进阶后的怪物说明
    public void ShowClassInfo(string name, string classinfo, string desc)
    {
        var go = Instantiate(RoleDesc, canvasGroups[1].transform);
        var tip = go.GetComponent<RoleDesc>();
        tip.ShowClassInfo(name, classinfo, desc);
    }
    //展示二级弹窗
    public void ShowPopup(string title, string tips, Action callBack, bool isVideo = true, bool hasCloseBtn = true)
    {
        var go = Instantiate(Popup, canvasGroups[2].transform);
        var tip = go.GetComponent<Popup>();
        tip.ShowPopup(title, tips, callBack, isVideo, hasCloseBtn);
    }
    //展示副本互动弹窗
    GameObject tmp = null;
    public void ShowItemPanel(bool isShow, Item tmpItem)
    {
        if (isShow && tmp == null)
        {
            var go = Instantiate(ItemPanel, canvasGroups[2].transform);
            var tip = go.GetComponent<ItemPanel>();
            tip.ShowItemPanel(isShow, tmpItem);
            tmp = go;
        }
        else
        {
            if (tmp)
            {
                Destroy(tmp);
                tmp = null;
            }           
        }       
    }

    #region 提示模块  
    float i = -1.5f;
    public void ShowMissonTips(string tips, int type = -1)//提示信息
    {
        i += 1.5f;
        TimeManager.Instance.DelayCallBack(i, delegate
        {
            var go = Instantiate(DataManager.Instance.effectTable.GetEffect(15), canvasGroups[1].transform);
            go.GetComponentInChildren<EmojiText.EmojiText>().text = tips;
            switch (type)
            {
                case 0://金币
                    MusicManager.Instance.PlaySound(8);
                    break;
                case 1://经验
                    MusicManager.Instance.PlaySound(6);
                    break;
                default://其他
                    MusicManager.Instance.PlaySound(5);
                    break;
            }
            go.transform.localPosition = new Vector3(0, 130, 0);
            go.transform.DOLocalMoveY(250f, 1f)
                 .SetEase(Ease.InOutQuad)
                 .OnComplete(delegate
                 {
                     go.GetComponent<Image>().DOFade(0, 0.5f);
                     go.GetComponentInChildren<Text>().DOFade(0, 0.5f)
                     .OnComplete(delegate { Destroy(go); i = 0f; });
                 });
        });
    }
    #endregion
   

    #region 画布处理
    public void SetCanvasAlpha(int alpha)
    {
        for (int i = 0; i < canvasGroups.Length; i++)
        {
            if (i != 1)
            {
                canvasGroups[i].alpha = alpha;
            }
        }
    }
    #endregion 
}
