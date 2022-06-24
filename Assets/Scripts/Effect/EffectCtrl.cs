using UnityEngine;
using System.Collections;

public class EffectCtrl : MonoBehaviour {

    public EffectType effectType;
	public float lifeTime;
    public bool isGroundFire;
    public bool isDizzy;
    private Vector3 oriScale;
	private WaitForSeconds wait;

    private void Awake()
    {
        wait = new WaitForSeconds(lifeTime);
        if(isGroundFire)oriScale = transform.localScale;  
    }
    private void OnEnable()
    {
		StartCoroutine(Recycle());
        if (isGroundFire) transform.localScale = oriScale;
        if (isDizzy) transform.localScale = new Vector3(1, 1, 1);
    }
	IEnumerator Recycle()
    {
		yield return wait;
        if (!isGroundFire)
            // EffectTable.Instance.RecycleEffect(effectType, gameObject);
            Destroy(this.gameObject, 2f);
        else
            StartCoroutine(GroundFire());
    }
    IEnumerator GroundFire()
    {
        float timer = 0;
        while (timer < 2)
        {
            yield return new WaitForSeconds(0.1f);
            timer+=0.1f;
            transform.localScale=new Vector3(transform.localScale.x*0.9f,transform.localScale.y*0.9f,transform.localScale.z*0.9f);
        }
        Destroy(this.gameObject, 2f);
       // EffectTable.Instance.RecycleEffect(effectType, gameObject);
    }
	
}
