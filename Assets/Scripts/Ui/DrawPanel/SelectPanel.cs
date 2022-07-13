using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class SelectPanel : MonoBehaviour
{
    public GameObject[] SelectUis;
    public HatchEgg hatchEgg;
    public Button ConfirmBtn;

    private void Start()
    {
        ConfirmBtn.onClick.AddListener(delegate
        {
            MusicManager.Instance.PlaySound(14);
            UiManager.Instance.LuckyGetPanel.transform.localScale = Vector3.zero;
            UiManager.Instance.LuckyGetPanel.SetActive(true);
            UiManager.Instance.LuckyGetPanel.transform.DOScale(Vector3.one, 0.5f);

            var index = PlayerPrefs.GetInt("EggId", 0);
            UiManager.Instance.LuckyGetEggImg.sprite = UiManager.Instance.EggSprites[index];          
           // hatchEgg.Eggs[index].transform.DOLocalMoveY(hatchEgg.Eggs[index].transform.localPosition.y + 0.3f, 1f).SetEase(Ease.Linear).SetLoops(-1, LoopType.Yoyo);
        });
    }

    public void OnClick(int index)
    {
        MusicManager.Instance.PlaySound(14);
        for (int i = 0; i < SelectUis.Length; i++)
        {
            if (i == index)
                SelectUis[i].gameObject.SetActive(true);
            else
                SelectUis[i].gameObject.SetActive(false);
        }
        PlayerPrefs.SetInt("EggId", index);
        Debug.Log("当前选择的蛋是" + index);
        hatchEgg.ShowEgg(index);
    }
}
