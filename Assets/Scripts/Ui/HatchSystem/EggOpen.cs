using System.Collections;
using UnityEngine;
using UnityEngine.UI;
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
    public Sprite[] EggOver;
    public Sprite[] EggBroken;

    public Material[] EggMates;
    public Button Open;
    public Transform Card;
    public SpriteRenderer spriteRenderer;

    void CardAni(Action callback)
    {
        Card.localPosition = new Vector3(0, 1.36f, 0);
        Card.localRotation = Quaternion.identity;
        Card.gameObject.SetActive(true);

        Card.DOLocalMoveY(2.6f,0.5f);
        Card.DOLocalRotate(new Vector3(0, 0, 60), 0.5f);
        spriteRenderer.DOFade(0.3f, 0.5f);
        Card.DOScale(Vector3.one * 0.3f, 0.5f).OnComplete(delegate
        {
            Card.gameObject.SetActive(false);
            callback();
        });
    }

	void Start ()
    {			
		SetupVfx ();
		isOpened = false;

        Open.onClick.AddListener(delegate 
        {
            if (!isOpened)
            {
                StartCoroutine(PlayFx());
            }
        });
    }
	
	IEnumerator PlayFx()//播放特效
    {
        isOpened = true;
        yield return new WaitForSeconds(0.2f);        
        Instantiate(EffectPrefabs[0], transform.position, transform.rotation);
        CameraShake.myCameraShake.ShakeCamera(0.3f, 0.1f);       
        yield return new WaitForSeconds(0.2f);
        Destroy(Lootbox);
        Lootbox = Instantiate(IconPrefabs[1], transform.position, transform.rotation);
        CardAni(delegate 
        {

        });
    }

	IEnumerator PlayIcon()
    {
		DesIconObjs = GameObject.FindGameObjectsWithTag("Icon");

		foreach(GameObject DesIconObj in DesIconObjs)
			Destroy(DesIconObj.gameObject);		
		yield return new WaitForSeconds(0.1f);
		Lootbox = Instantiate (IconPrefabs [1], this.transform.position, this.transform.rotation);
	}	

	public void SetupVfx ()
    {
		Lootbox = Instantiate (IconPrefabs [0], this.transform.position, this.transform.rotation);
	}
	

	public void ResetVfx ()
    {
		DesFxObjs = GameObject.FindGameObjectsWithTag("Effects");
	
		foreach(GameObject DesFxObj in DesFxObjs)
				Destroy(DesFxObj.gameObject);
		isOpened = false;

		DesIconObjs = GameObject.FindGameObjectsWithTag("Icon");
	
		foreach(GameObject DesIconObj in DesIconObjs)
			Destroy(DesIconObj.gameObject);
		StartCoroutine(PlayIcon());
	}
}