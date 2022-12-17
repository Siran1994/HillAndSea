using UnityEngine;

public class TreeBaby : MonoBehaviour
{
    public GameObject[] skins;

    public int ChangeSkin()
    {
        int index = Random.Range(0, skins.Length);

        for (int i = 0; i < skins.Length; i++)
        {
            if (i==index)
                skins[i].SetActive(true);
            else
                skins[i].SetActive(false);
        }
        return index;
    }

}
