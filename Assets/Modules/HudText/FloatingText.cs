using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class FloatingText : MonoBehaviour
{
    public Text _label;
   // public AniType aniType;
    void Start()
    {
        //switch (aniType)
        //{
        //    case AniType.Recover:
        //       // _label.DOFade(0, 0.3f).SetDelay(0.3f);
        //        _label.transform.DOScale(transform.localScale * 1.65f, 0.3f).SetLoops(1, LoopType.Yoyo);
        //        break;
        //    case AniType.Damage:
        //      //  _label.DOFade(0, 0.3f).SetDelay(0.3f);
        //        _label.transform.DOScale(transform.localScale * 1.65f, 0.3f).SetLoops(1, LoopType.Yoyo);
        //        break;
        //    case AniType.Down:
        //        //  _label.DOFade(0, 0.3f).SetDelay(0.3f);
        //        _label.transform.DOScale(transform.localScale * 1.65f, 0.3f).SetLoops(1, LoopType.Yoyo);
        //        break;
        //}

        // _label.DOFade(0, 0.3f).SetDelay(0.3f);
        _label.transform.DOScale(transform.localScale * 1.65f, 0.3f).SetLoops(1, LoopType.Yoyo);
    }
    
    public string text
    {
        get { return _label.text; }
        set { _label.text = value; }
    }  
    
    public Color color
    {
        set { _label.color = value; }
        get { return _label.color; }
    }
}