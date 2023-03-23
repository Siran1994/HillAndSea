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

    public static bool isBigHit()//是否暴击
    {
        if (Random.Range(0, 100) <= PropData.addCritRate * 100)
            return true;
        else
            return false;
    }

    public int DamageCounter(int I_atk, int P_def, ArmorType I_armorType, ArmorType P_armorType, bool isBigHit = false, float damRate = 1, float otherDamRate = 0)
    {
        float damage = 0;
        if (I_atk - P_def <= I_atk * 0.15f)
            damage = I_atk * 0.15f * damRate * (1 + otherDamRate) * GetDamageRate(I_armorType, P_armorType) * Random.Range(0.85f, 1.15f);
        else
            damage = (I_atk - P_def) * damRate * (1 + otherDamRate) * GetDamageRate(I_armorType, P_armorType) * Random.Range(0.85f, 1.15f);
        if (isBigHit)
            damage *= PropData.addCritDam;
        return (int)damage;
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
    public float GetDamageRate(ArmorType self, ArmorType target)//属性相克
    {
        float damage = 1;
        switch (self)
        {
            case ArmorType.金:
                if (target == ArmorType.金 || target == ArmorType.水 || target == ArmorType.土)
                    damage = 1;
                else if (target == ArmorType.木)
                    damage = 1.25f;
                else
                    damage = 0.75f;
                break;
            case ArmorType.木:
                if (target == ArmorType.木 || target == ArmorType.水 || target == ArmorType.火)
                    damage = 1;
                else if (target == ArmorType.土)
                    damage = 1.25f;
                else
                    damage = 0.75f;
                break;
            case ArmorType.水:
                if (target == ArmorType.水 || target == ArmorType.金 || target == ArmorType.木)
                    damage = 1;
                else if (target == ArmorType.火)
                    damage = 1.25f;
                else
                    damage = 0.75f;
                break;
            case ArmorType.火:
                if (target == ArmorType.火 || target == ArmorType.木 || target == ArmorType.土)
                    damage = 1;
                else if (target == ArmorType.金)
                    damage = 1.25f;
                else
                    damage = 0.75f;
                break;
            case ArmorType.土:
                if (target == ArmorType.土 || target == ArmorType.金 || target == ArmorType.火)
                    damage = 1;
                else if (target == ArmorType.水)
                    damage = 1.25f;
                else
                    damage = 0.75f;
                break;
            case ArmorType.普攻:
                damage = 1;
                break;
        }
        return damage;
    }
}