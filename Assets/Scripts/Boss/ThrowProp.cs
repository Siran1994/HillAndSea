using UnityEngine;
public enum BossSkill 
{
    Fire,
    Poisonous,
    Stone,
}

public class ThrowProp : MonoBehaviour
{
    public int speed;
    public BossSkill skillType;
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
                if (skillType == BossSkill.Fire)
                {
                    effect = Instantiate(DataManager.Instance.effectTable.GetEffect(11));                    
                    effect.transform.localEulerAngles = new Vector3(-90, 0, 0);
                    effect.transform.position = targetPos;
                    GroundFire();
                }
                else if(skillType==BossSkill.Poisonous)
                {
                    effect = Instantiate(DataManager.Instance.effectTable.GetEffect(13));                   
                    effect.transform.localEulerAngles = new Vector3(-90, 0, 0);
                    effect.transform.position = targetPos;
                }
                else if(skillType==BossSkill.Stone)
                {
                    effect = Instantiate(DataManager.Instance.effectTable.GetEffect(10));                    
                    effect.transform.position =new Vector3(targetPos.x,targetPos.y+1,targetPos.z);
                }
                move = false;
                indicator.CheckDamage(1);                
            }
        }
    }
    private void GroundFire()
    {
        GameObject groundFire = Instantiate(DataManager.Instance.effectTable.GetEffect(12));      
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
