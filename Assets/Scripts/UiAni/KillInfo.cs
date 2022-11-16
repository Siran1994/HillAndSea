using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class KillInfo : MonoBehaviour
{
    public Image[] images;
    public Text[] texts;

    public void Disapear()
    {
        transform.DOLocalMoveX(-1400, 2f)
            .OnStart(delegate 
            {
                for (int i = 0; i < images.Length; i++)
                {
                    images[i].DOFade(0, .05f);
                }
                for (int i = 0; i < texts.Length; i++)
                {
                    texts[i].DOFade(0, .05f);
                }
            })
            .OnComplete(delegate 
            {
                Destroy(gameObject);
            });      
    }
}
