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
    Color color;
    private void Awake()
    {
        Instance = this;
    }

    public void Add(string content, Vector3 worldpos, AniType aniType, int index = 0, ArmorType armorType = ArmorType.普攻)
    {        
        GameObject text = Instantiate(TextPrefabs[index]) as GameObject;
        RectTransform floatingTextT = text.transform as RectTransform;
        floatingTextT.SetParent(ParnetCanvas.transform, false);
        //floatingTextT.localScale = Vector3.one;
        FloatingText floatingText = floatingTextT.GetComponent<FloatingText>();
        floatingText.color = GetColorByArmorType(armorType);
        floatingText.text = content;         
        Vector2 pos;       
        Vector3 screenpos = Camera.main.WorldToScreenPoint(worldpos + Vector3.up * 3);        
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(ParnetCanvas.transform as RectTransform, screenpos, ParnetCanvas.worldCamera, out pos))
        {           
            floatingTextT.localPosition = pos;           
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
    public Color GetColorByArmorType(ArmorType armorType)//五行字体颜色转换
    {
        switch (armorType)
        {
            case ArmorType.金:
                ColorUtility.TryParseHtmlString("#ffdb51", out color);
                break;
            case ArmorType.木:
                ColorUtility.TryParseHtmlString("#2bda22", out color);
                break;
            case ArmorType.水:
                ColorUtility.TryParseHtmlString("#34c9fe", out color);
                break;
            case ArmorType.火:
                ColorUtility.TryParseHtmlString("#e74924", out color);
                break;
            case ArmorType.土:
                ColorUtility.TryParseHtmlString("#9d6400", out color);
                break;
            case ArmorType.普攻:
                ColorUtility.TryParseHtmlString("#ffffff", out color);
                break;
        }
        return color;
    }
}