using UnityEngine;
using System.Collections;

namespace MagicalFX
{
	public class FX_HitSpawner : MonoBehaviour
	{
		//public GameObject FXSpawn;
        public GameObject FXSpawn1;	
		public float LifeTime = 0;
        public float Force = 300;
        public bool isPlayer = true;
        void Start()
        {
            Rigidbody rig = GetComponent<Rigidbody>();
            if (rig)
            {
                rig.AddForce(PlayerCtrl.Instance.transform.forward * Force);
            }
        }
        private void OnEnable()
        {
            transform.localPosition = new Vector3(0, 4, 4);
            gameObject.SetActive(true);
        }

        private void OnDisable()
        {
            Spawn();
        }
        void Spawn ()
		{
			if (FXSpawn1 != null) {
				Quaternion rotate = this.transform.rotation;
			
				GameObject fx = Instantiate (FXSpawn1, this.transform.position, rotate);
                GetComponent<SkillDamage>().SkillDamageCheck(1);
               // GameObject fx1 = Instantiate(FXSpawn1, this.transform.position, rotate);
                if (LifeTime > 0)
                {
                    Destroy(fx, LifeTime);
                    //Destroy(fx1, LifeTime);
                    gameObject.SetActive(false);
                }					
			}			
		}
        void OnTriggerEnter(Collider other)
        {
            if (isPlayer)
            {
                if (other.CompareTag("Enemy") || other.CompareTag("Boss") || other.CompareTag("Hand") || other.CompareTag("Prop"))
                {                    
                    Spawn();
                }
            }
            else
            {
                if (other.CompareTag("Player"))
                {
                    Spawn();
                }
            }
        }

        void OnCollisionEnter(Collision collision)
        {
            if (isPlayer)
            {
                if (collision.gameObject.CompareTag("Enemy") || collision.gameObject.CompareTag("Boss")|| collision.gameObject.CompareTag("Hand")|| collision.gameObject.CompareTag("Prop"))
                {
                    Spawn();
                }
            }
            else
            {
                if (collision.gameObject.CompareTag("Player"))
                {
                    Spawn();
                }
            }
        }
    }
}