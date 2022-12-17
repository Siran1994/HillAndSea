using UnityEngine;

public class ParticleCheck : MonoBehaviour
{
    private void OnParticleCollision(GameObject other)
    {
        Debug.Log(11111111);
        Debug.Log(other.name);
        Debug.Log(other.transform.localPosition);
    }

    
}
