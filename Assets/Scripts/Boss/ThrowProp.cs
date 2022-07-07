using System.Collections;
using System.Collections.Generic;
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
              //  AssetsManager.instance.RecycleEffect(transform.name, gameObject);
                if (skillType == SkillType.Fire)
                {
                    effect = Instantiate(Resources.Load<GameObject>("Effect/FireExplosionDirectionalHR"));                    
                    effect.transform.localEulerAngles = new Vector3(-90, 0, 0);
                    effect.transform.position = targetPos;
                    GroundFire();
                }
                else if(skillType==SkillType.Poisonous)
                {
                    effect = Instantiate(Resources.Load<GameObject>("Effect/PoisonousFog"));
                   // effect = AssetsManager.instance.GetEffect("PoisonousFog");
                    effect.transform.localEulerAngles = new Vector3(-90, 0, 0);
                    effect.transform.position = targetPos;
                }
                else if(skillType==SkillType.Stone)
                {
                    effect = Instantiate(Resources.Load<GameObject>("Effect/Smoke"));
                    //effect = AssetsManager.instance.GetEffect("Smoke");
                    effect.transform.position =new Vector3(targetPos.x,targetPos.y+1,targetPos.z);
                }
                move = false;
                indicator.CheckDamage(1);                
            }
        }
    }
    private void GroundFire()
    {
        GameObject groundFire = Instantiate(Resources.Load<GameObject>("Effect/FireFieldHR"));
       // GameObject groundFire= AssetsManager.instance.GetEffect("FireFieldHR");
        groundFire.transform.localEulerAngles = new Vector3(-90,0,0);
        groundFire.transform.position = targetPos;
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
