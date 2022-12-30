using UnityEngine;

public class PlayerEnter : MonoBehaviour
{
    public GameObject EnemyBorn;
    public GameObject Stone;

    private void Start()
    {
        EnemyBorn.gameObject.SetActive(false);
        Stone.SetActive(true);
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            EnemyBorn.gameObject.SetActive(true);
            Stone.SetActive(false);
        }
    }

    private void OnEnable()
    {
        EnemyBorn.gameObject.SetActive(false);
        Stone.SetActive(true);
    }
}
