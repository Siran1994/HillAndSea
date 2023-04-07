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
            MusicManager.Instance.PlaySound(37);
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
        yield return new WaitForSeconds(2f);
        StartCoroutine(PlayDrawCardAni(false));
        yield return new WaitForSeconds(2f);
        StartCoroutine(PlayDrawCardAni(false));
        yield return new WaitForSeconds(2f);
        StartCoroutine(PlayDrawCardAni(true));
    }

    IEnumerator PlayDrawCardAni(bool isOver)
    {
        //新手引导部分
        if (PlayerPrefs.GetInt("EnterUserGuide", 0) == 0)
        {
            CheckType(QualityType.神话);
            CameraShake.myCameraShake.ShakeCamera(0.3f, 0.1f);
            yield return new WaitForSeconds(0.5f);
            Destroy(Lootbox);
            Lootbox = Instantiate(IconPrefabs[1], transform.position, transform.rotation);
            CardAni(delegate
            {
                Messenger.Broadcast("ShowClipsReward", 2, isOver);
                if (isOver)
                    Destroy(Lootbox);
            });
        }
        else
        {
            CheckType(DataManager.Instance.eggTable.eggInfos[HatchSystem.Instance.EggIndex].qualityType);
            CameraShake.myCameraShake.ShakeCamera(0.3f, 0.1f);
            yield return new WaitForSeconds(0.5f);
            Destroy(Lootbox);
            Lootbox = Instantiate(IconPrefabs[1], transform.position, transform.rotation);
            CardAni(delegate
            {
                Messenger.Broadcast("ShowClipsReward", HatchSystem.Instance.EggIndex, isOver);
                if (isOver)
                    Destroy(Lootbox);
            });
        }           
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
        //新手引导部分
        if (PlayerPrefs.GetInt("EnterUserGuide", 0) == 0)
        {
            EggMates[0].mainTexture = EggOver[3];
            EggMates[1].mainTexture = EggBroken[3];
        }
        else
        {
            EggMates[0].mainTexture = EggOver[HatchSystem.Instance.EggIndex];
            EggMates[1].mainTexture = EggBroken[HatchSystem.Instance.EggIndex];           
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
        MusicManager.Instance.PlaySound(36);
    }
}