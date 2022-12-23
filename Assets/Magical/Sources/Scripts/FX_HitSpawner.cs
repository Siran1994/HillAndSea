using UnityEngine;
using System.Collections;

namespace MagicalFX
{
	public class FX_HitSpawner : MonoBehaviour
	{
		public GameObject FXSpawn;
        public GameObject FXSpawn1;	
		public float LifeTime = 0;
        public float Force = 300;
        void Start()
        {
            Rigidbody rig = GetComponent<Rigidbody>();
            if (rig)
            {
                rig.AddForce(this.transform.forward * Force);
            }
        }
        private void OnEnable()
        {
            gameObject.SetActive(true);
        }

        void Spawn ()
		{
			if (FXSpawn != null) {
				Quaternion rotate = this.transform.rotation;
			
				GameObject fx = Instantiate (FXSpawn, this.transform.position, rotate);
                GameObject fx1 = Instantiate(FXSpawn1, this.transform.position, rotate);
                if (LifeTime > 0)
                {
                    Destroy(fx, LifeTime);
                    Destroy(fx1, LifeTime);
                    gameObject.SetActive(false);
                }					
			}			
		}	
		void OnTriggerEnter (Collider other)
		{
			Spawn ();
		}
	
		void OnCollisionEnter (Collision collision)
		{
			Spawn ();
		}
	}
}