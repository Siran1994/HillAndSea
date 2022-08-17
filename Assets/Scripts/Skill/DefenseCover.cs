using UnityEngine;

public class DefenseCover : MonoBehaviour
{
    public GameObject defCover;
    public void Start()
    {
        Messenger.AddListener("Skill3", (Vector3 pos) =>
        {
            SetFree(true);
            transform.position = pos+ new Vector3(Random.Range(-3f, 3), 0, Random.Range(-3, 3));
        });
    }

    public void SetFree(bool isSetFree)
    {
        defCover.SetActive(isSetFree);
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerCtrl.Instance.isGod = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerCtrl.Instance.isGod = false;
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerCtrl.Instance.isGod = true;
        }
    }
}




