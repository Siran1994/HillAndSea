using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using DG.Tweening;

public class CircleListTest : MonoBehaviour
{

    //列表实例
    public CircleList CircleListInstance;
    //item对象
    public RectTransform Item;
    //Sprite列表，用于初始化item
    public SkillTable skillTable; 
  
	
	void Start ()
    {
        StartCoroutine(InitSkillItems());
    }


    IEnumerator InitSkillItems()
    {        
        for (int i = 0; i < skillTable.skillInfos.Length; i++)
        {
            var itemInstance = Instantiate(Item);
            itemInstance.SetActive(true);
            var skillItem = itemInstance.GetComponent<SkillItem>();
            skillItem.skillName.text = skillTable.skillInfos[i].skillName;
            skillItem.skillIcon.sprite = skillTable.skillInfos[i].skillIcon;
            skillItem.skillLv.text = PlayerTable.Instance.lv.ToString();
            skillItem.skillDesc.text = skillTable.skillInfos[i].skillDesc;
            if (true)
            {

            }
            CircleListInstance.AddItem(itemInstance);
            yield return new WaitForSeconds(0.05f);            
        }
    }


    private void OnEnable()
    {
        transform.localScale = Vector3.one * 0.1f;
        transform.DOScale(Vector3.one, 0.3f);
    }

    public void ClosePanel()
    {
        transform.DOScale(Vector3.zero, 0.3f).OnComplete(delegate { gameObject.SetActive(false); });
        PlayerCtrl.Instance.isGod = false;
    }  
}
