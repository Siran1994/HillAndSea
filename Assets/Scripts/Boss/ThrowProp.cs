using Tangzx.ABSystem;
using UnityEngine;
public enum SkillType 
{
    Fire,
    Poisonous,
    Stone,
}

public class ThrowProp : MonoBehaviour
{
    public int speed;
    public SkillType skillType;
    private bool move;
    private Vector3 targetPos;
    private SkillIndicator indicator;
    void FixedUpdate()
    {
        if (move)
        {
            transform.position = Vector3.MoveTowards(transform.position,targetPos,Time.deltaTime*speed);
            if (transform.position == targetPos)
            {
                GameObject effect;              
                if (skillType == SkillType.Fire)
                {
                    AssetBundleManager.Instance.CreatePrefab("Effects.FireExplosionDirectionalHR", (GameObject go) =>
                    {
                        effect = go;
                        go.transform.localEulerAngles = new Vector3(-90, 0, 0);
                        go.transform.position = targetPos;
                        GroundFire();
                    });
                }
                else if(skillType==SkillType.Poisonous)
                {
                    AssetBundleManager.Instance.CreatePrefab("Effects.PoisonousFog", (GameObject go) =>
                    {
                        effect = go;
                        go.transform.localEulerAngles = new Vector3(-90, 0, 0);
                        go.transform.position = targetPos;                     
                    });
                }
                else if(skillType==SkillType.Stone)
                {
                    AssetBundleManager.Instance.CreatePrefab("Effects.Smoke", (GameObject go) =>
                    {
                        effect = go;
                        go.transform.localEulerAngles = new Vector3(-90, 0, 0);
                        go.transform.position = new Vector3(targetPos.x, targetPos.y + 1, targetPos.z);
                    });                   
                }
                move = false;
                indicator.CheckDamage(1);                
            }
        }
    }
    private void GroundFire()
    {
        AssetBundleManager.Instance.CreatePrefab("Effects.FireFieldHR", (GameObject go) =>
        {           
            go.transform.localEulerAngles = new Vector3(-90, 0, 0);
            go.transform.position = targetPos;
        });
    }
    public void ShotBall(SkillIndicator skillIndicator)
    {
        indicator = skillIndicator;
        transform.parent= null;
        move = true;
        targetPos = skillIndicator.transform.position;
    }

    private void Start()
    {
        Destroy(gameObject, 5);
    }
}
