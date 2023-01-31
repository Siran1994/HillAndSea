using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using System.Collections;

public class UnLockedTips : MonoBehaviour
{
    public Image bg;
    public Image Icon;
    public Text title;
    public Text content;
    public Sprite[] Icons;
    public void ShowUnLockedTips(string _title, string _content, int index = 0)
    {
        title.text = _title;
        content.text = _content;
        Icon.sprite = Icons[index];
        Init();
        StartCoroutine(ShowUnLockTip());      
    }

    IEnumerator ShowUnLockTip()
    {
        yield return new WaitForSeconds(5);
        bg.DOFade(1, 2f);
        Icon.DOFade(1, 2f);
        title.DOFade(1, 2f);
        content.DOFade(1, 2f);
        yield return new WaitForSeconds(3);
        bg.DOFade(0, 3f);
        Icon.DOFade(0, 3f);
        title.DOFade(0, 3f);
        content.DOFade(0, 3f);
        yield return new WaitForSeconds(3.1f);
        gameObject.SetActive(false);
    }

    private void Init()
    {
        bg.DOFade(0, 0);
        Icon.DOFade(0, 0);
        title.DOFade(0, 0);
        content.DOFade(0, 0);
        gameObject.SetActive(true);
    }
}
