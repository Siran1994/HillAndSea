using System.Collections;
using UnityEngine;
using DG.Tweening;
using System;

public class EggOpen : MonoBehaviour
{
    public bool isOpened;
	public GameObject[] IconPrefabs;
	public GameObject[] EffectPrefabs;
	public GameObject[] DesFxObjs;
	public GameObject[] DesIconObjs;
	private GameObject Lootbox;
    public Texture[] EggOver;
    public Texture[] EggBroken;

    public Material[] EggMates;
    public Transform Card;
    public SpriteRenderer spriteRenderer;

    void CardAni(Action callback)//抽卡动画
    {
        spriteRenderer.DOFade(1, 0);
        Card.localPosition = new Vector3(0, 1.45f, 0);
        Card.localRotation = Quaternion.identity;
        Card.gameObject.SetActive(true);

        Card.DOLocalMoveY(3.5f, 0.5f);
        Card.DOLocalRotate(new Vector3(0, 0, 60), 0.5f);
        spriteRenderer.DOFade(0.5f, 0.5f);
        Card.DOScale(Vector3.one * 0.3f, 0.5f).OnComplete(delegate
        {
            Card.gameObject.SetActive(false);
            callback();
        });
    }
    void Start()
    {
        Messenger.AddListener("ResetEgg", delegate { ResetVfx(); });
    }
    IEnumerator PlayFx()//播放特效
    {
        isOpened = true;
        yield return new WaitForSeconds(0.3f);
        StartCoroutine(PlayDrawCardAni(false));       
        yield return new WaitForSeconds(1.5f);
        StartCoroutine(PlayDrawCardAni(false));
        yield return new WaitForSeconds(1.5f);
        StartCoroutine(PlayDrawCardAni(false));
        yield return new WaitForSeconds(1.5f);
        StartCoroutine(PlayDrawCardAni(true));
    }

    IEnumerator PlayDrawCardAni(bool isOver)
    {
        CheckType(EggTable.Instance.eggInfos[HatchSystem.Instance.EggSelectPanel.CurrentIndex].qualityType);
        CameraShake.myCameraShake.ShakeCamera(0.3f, 0.1f);
        yield return new WaitForSeconds(0.5f);
        Destroy(Lootbox);
        Lootbox = Instantiate(IconPrefabs[1], transform.position, transform.rotation);
        CardAni(delegate
        {
            Messenger.Broadcast("ShowClipsReward", HatchSystem.Instance.EggSelectPanel.CurrentIndex, isOver);
            if (isOver)
                Destroy(Lootbox);
        });
    }

    IEnumerator PlayIcon()
    {
		DesIconObjs = GameObject.FindGameObjectsWithTag("Icon");

		foreach(GameObject DesIconObj in DesIconObjs)
			Destroy(DesIconObj.gameObject);		
		yield return new WaitForSeconds(0.1f);
		Lootbox = Instantiate (IconPrefabs [1], transform.position, transform.rotation);
	}	

	public void SetupVfx ()//设置品质特效
    {		
        switch (HatchSystem.Instance.EggSelectPanel.CurrentIndex)
        {
            case 0:             
                EggMates[0].mainTexture = EggOver[0];
                EggMates[1].mainTexture = EggBroken[0];
                break;
            case 1:               
                EggMates[0].mainTexture = EggOver[1];
                EggMates[1].mainTexture = EggBroken[1];
                break;
            case 2:              
                EggMates[0].mainTexture = EggOver[2];
                EggMates[1].mainTexture = EggBroken[2];
                break;
            case 3:              
                EggMates[0].mainTexture = EggOver[3];
                EggMates[1].mainTexture = EggBroken[3];
                break;
        }
        Lootbox = Instantiate(IconPrefabs[0], transform.position+new Vector3(0,0,0.06f), transform.rotation);
    }

    private void OnEnable()
    {       
        SetupVfx();
        isOpened = false;
        if (isOpened == false)
            StartCoroutine(PlayFx());
    }

    public void ResetVfx ()//特效重置
    {
		DesFxObjs = GameObject.FindGameObjectsWithTag("Effects");
	
		foreach(GameObject DesFxObj in DesFxObjs)
				Destroy(DesFxObj.gameObject);
		isOpened = false;

		DesIconObjs = GameObject.FindGameObjectsWithTag("Icon");
	
		foreach(GameObject DesIconObj in DesIconObjs)
			Destroy(DesIconObj.gameObject);
		//StartCoroutine(PlayIcon());
	}

    void CheckType(QualityType qualityType)
    {
        switch (qualityType)
        {
            case QualityType.普通:
                Destroy(Instantiate(EffectPrefabs[0], transform.position, transform.rotation), 2);
                break;
            case QualityType.稀有:
                Destroy(Instantiate(EffectPrefabs[1], transform.position, transform.rotation), 2);
                break;          
            case QualityType.史诗:
                Destroy(Instantiate(EffectPrefabs[2], transform.position, transform.rotation), 2);
                break;
            case QualityType.神话:
                Destroy(Instantiate(EffectPrefabs[3], transform.position, transform.rotation), 2);
                break;
        }
    }
}