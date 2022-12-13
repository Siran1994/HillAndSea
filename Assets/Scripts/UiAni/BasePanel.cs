using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class BasePanel : MonoBehaviour
{
    protected Image Bg;      //背景图
  

    private Transform canvasTransform;  

    
    public Transform CanvasTransform
    {
        get
        {
            if (canvasTransform == null)
            {
                canvasTransform = GameObject.Find("Canvas").transform;
            }
            return canvasTransform;
        }
    }    

    //默认每个面板都有关闭按钮，没有返回NULL
    protected Button closeBtn;
    public Button CloseBtn
    {
        get
        {
            closeBtn = null;
            var tmp = this.transform.Find("CloseBtn");
            if (tmp != null)
            {
                closeBtn = tmp.GetComponent<Button>();
            }
            return closeBtn;
        }
    }

    //添加CanvasGroup用于管控各个面板的显示
    protected CanvasGroup _canvasGroup;
    public CanvasGroup _CanvasGroup
    {
        get
        {
            if (_canvasGroup == null)
            {
                _canvasGroup = gameObject.AddComponent<CanvasGroup>();
            }
            _canvasGroup = GetComponent<CanvasGroup>();
            return _canvasGroup;
        }
    }
    /// <summary>
    /// 界面被显示出来
    /// </summary>
    public virtual void OnEnter()
    {
        transform.SetParent(CanvasTransform);
        transform.localPosition = Vector3.zero;//位于屏幕中央
        _CanvasGroup.alpha = 1;//透明度设为1
        _CanvasGroup.blocksRaycasts = true;//接受射线检测

        gameObject.SetActive(true);
        transform.localScale = Vector3.zero;
        transform.DOScale(1, 0.2f);
        transform.localPosition = new Vector3(1000, 0, 0);
        transform.DOLocalMove(Vector3.zero, 0.2f);

    }

    /// <summary>
    /// 界面暂停
    /// </summary>
    public virtual void OnPause()
    {
        _CanvasGroup.alpha = 0;//透明度设为0
        _CanvasGroup.blocksRaycasts = false;//不接受射线检测

    }

    /// <summary>
    /// 界面恢复
    /// </summary>
    public virtual void OnResume()
    {
        gameObject.SetActive(true);
        transform.localScale = Vector3.zero;
        transform.DOScale(1, 0.2f);
        transform.localPosition = new Vector3(1000, 0, 0);
        transform.DOLocalMove(Vector3.zero, 0.2f);
    }

    /// <summary>
    /// 界面不显示,退出这个界面，界面被关闭
    /// </summary>
    public virtual void OnExit()
    {
        _CanvasGroup.alpha = 0;//透明度设为0
        _CanvasGroup.blocksRaycasts = false;//不接受射线检测
        transform.DOScale(0, 0.3f);
        transform.DOLocalMoveX(1000, 0.3f).OnComplete(() => gameObject.SetActive(false));
    }

}
