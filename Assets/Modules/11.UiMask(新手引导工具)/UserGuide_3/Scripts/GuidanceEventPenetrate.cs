using UnityEngine;
using UnityEngine.UI;

/*****************************************
	 文件:   GuideencEvent.cs
	 作者:   Siran
	 日期:   2021/7/19 11:36:25
	 功能:   Nothing
 *****************************************/
[HelpURL("https://github.com/Siran1994")]
public class GuidanceEventPenetrate : MonoBehaviour,ICanvasRaycastFilter
{
    private Image _targetImage;

    public void SetTargetImage(Image target)
    {
        _targetImage = target;
    }
    public bool IsRaycastLocationValid(Vector2 sp, Camera eventCamera)
    {
        if (_targetImage == null)
            return true;
        return !RectTransformUtility.RectangleContainsScreenPoint(_targetImage.rectTransform, sp, eventCamera);
    }    
}
