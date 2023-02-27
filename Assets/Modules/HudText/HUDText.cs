using UnityEngine;
using DG.Tweening;
public enum AniType
{
    Recover,
    Damage,
    Down,
}

public class HUDText : MonoBehaviour
{
    public static HUDText Instance;

    public Canvas ParnetCanvas;
  
    public GameObject[] TextPrefabs;
    
    public float FadeTime = .6f;

    private void Awake()
    {
        Instance = this;
    }
   
    public void Add(string content, Vector3 worldpos, Color color, AniType aniType, int index = 0)
    {
        //实例化出伤害漂浮文字, 这里最优的方法是使用对象池来控制
        //建议使用poolmanager插件,当然你可以自己写
        //本案例简单使用Instantiate方法,比较消耗性能
        GameObject text = Instantiate(TextPrefabs[index]) as GameObject;
        RectTransform floatingTextT = text.transform as RectTransform;
        floatingTextT.SetParent(ParnetCanvas.transform, false);
        //floatingTextT.localScale = Vector3.one;
        FloatingText floatingText = floatingTextT.GetComponent<FloatingText>();
        //floatingText.aniType = aniType;
        floatingText.text = content;
        floatingText.color = color;
        //UGUI处理坐标转换
        Vector2 pos;
        //先转化物体坐标为屏幕坐标
        Vector3 screenpos = Camera.main.WorldToScreenPoint(worldpos + Vector3.up * 3);
        //然后通过RectTransformUtility.ScreenPointToLocalPointInRectangle转化为UGUI真实坐标
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(ParnetCanvas.transform as RectTransform, screenpos, ParnetCanvas.worldCamera, out pos))
        {
            //设置漂浮文字坐标
            floatingTextT.localPosition = pos;
            //leanTween用法请查看相关帮助,其实还是比较简单的
            //向上漂浮
            switch (aniType)
            {
                case AniType.Recover:
                    floatingTextT.transform
                .DOLocalMoveY(floatingTextT.localPosition.y + 100f, FadeTime)
                .SetEase(Ease.InOutQuad)
                .OnComplete(delegate
                {
                    Destroy(text);
                });
                    break;
                case AniType.Damage:
                    floatingTextT.transform
                .DOLocalMoveY(floatingTextT.localPosition.y + 100f, FadeTime)               
                .SetEase(Ease.InOutQuad)
                .OnComplete(delegate
                {
                    Destroy(text);
                });
                    break;
                case AniType.Down:
                    floatingTextT.transform
                .DOLocalMoveY(floatingTextT.localPosition.y - 100f, FadeTime)
                .SetEase(Ease.InOutQuad)
                .OnComplete(delegate
                {
                    Destroy(text);
                });
                    break;
            }
            
        }
    }

    public void Add(string content, Vector3 worldpos, AniType aniType, int index = 0)
    {
        //实例化出伤害漂浮文字, 这里最优的方法是使用对象池来控制
        //建议使用poolmanager插件,当然你可以自己写
        //本案例简单使用Instantiate方法,比较消耗性能
        GameObject text = Instantiate(TextPrefabs[index]) as GameObject;
        RectTransform floatingTextT = text.transform as RectTransform;
        floatingTextT.SetParent(ParnetCanvas.transform, false);
        //floatingTextT.localScale = Vector3.one;
        FloatingText floatingText = floatingTextT.GetComponent<FloatingText>();
        //floatingText.aniType = aniType;
        floatingText.text = content;       
        //UGUI处理坐标转换
        Vector2 pos;
        //先转化物体坐标为屏幕坐标
        Vector3 screenpos = Camera.main.WorldToScreenPoint(worldpos + Vector3.up * 3);
        //然后通过RectTransformUtility.ScreenPointToLocalPointInRectangle转化为UGUI真实坐标
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(ParnetCanvas.transform as RectTransform, screenpos, ParnetCanvas.worldCamera, out pos))
        {
            //设置漂浮文字坐标
            floatingTextT.localPosition = pos;
            //leanTween用法请查看相关帮助,其实还是比较简单的
            //向上漂浮
            switch (aniType)
            {
                case AniType.Recover:
                    floatingTextT.transform
                .DOLocalMoveY(floatingTextT.localPosition.y + 100f, FadeTime)
                .SetEase(Ease.InOutQuad)
                .OnComplete(delegate
                {
                    Destroy(text);
                });
                    break;
                case AniType.Damage:
                    floatingTextT.transform
                .DOLocalMoveY(floatingTextT.localPosition.y + 100f, FadeTime)
                .SetEase(Ease.InOutQuad)
                .OnComplete(delegate
                {
                    Destroy(text);
                });
                    break;
                case AniType.Down:
                    floatingTextT.transform
                .DOLocalMoveY(floatingTextT.localPosition.y - 100f, FadeTime)
                .SetEase(Ease.InOutQuad)
                .OnComplete(delegate
                {
                    Destroy(text);
                });
                    break;
            }

        }
    }
}