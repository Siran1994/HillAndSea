using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class FloatingText : MonoBehaviour
{
    public Text _label;   
    void Start()
    {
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