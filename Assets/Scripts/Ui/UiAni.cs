using UnityEngine;
using DG.Tweening;

public class UiAni : MonoBehaviour
{
    private void OnEnable()
    {
        transform.localScale = Vector3.one * 0.1f;
        transform.DOScale(Vector3.one, 0.3f);
    }


    public void CloseUserGuide()
    {
         ADManager._instance.onEvent("closeIntroduce");
        PlayerCtrl.Instance.isGod = false;
    }

    public void CloseBtn()
    {
        ADManager._instance.onEvent("closeIntroduce");
        PlayerCtrl.Instance.isGod = false;
    }

    public void CloseSkillPanelBtn()
    {
        Messenger.Broadcast("ShowSkillTip");
    }
}
