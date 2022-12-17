using UnityEngine;
public class SkyScene : MonoBehaviour
{
    public GameObject[] Fourinages;
    public GameObject TreeBossSceneDoor;
   
    void Start()
    {
        for (int i = 0; i < Fourinages.Length; i++)
            Fourinages[i].SetActive(false);
        TreeBossSceneDoor.SetActive(false);
        Messenger.AddListener("FourinagesDie", (int index) =>
        {
            Fourinages[index].SetActive(true);
            for (int i = 0; i < Fourinages.Length; i++)
            {
                if (Fourinages[i].activeInHierarchy==false)
                    TreeBossSceneDoor.SetActive(false);
                else
                    TreeBossSceneDoor.SetActive(true);
            }
        });
    }    
}
