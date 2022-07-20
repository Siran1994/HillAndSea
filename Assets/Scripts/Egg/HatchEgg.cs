using UnityEngine;

public class HatchEgg : MonoBehaviour
{
    public Transform EggPoint;

    public GameObject[] Eggs;

    public GameObject HatchEffect;

    public Skybox skybox;  
    void Start()
    {
        var EggID = PlayerPrefs.GetInt("EggId", 0);       
    }

    float v = 73f;
    private void FixedUpdate()
    {
        v += Time.fixedDeltaTime;
        if (v >= 360)
            v = 0;
        skybox.material.SetFloat("_Rotation", v);
    }

    public void ShowEgg(int index)
    {
        for (int i = 0; i < Eggs.Length; i++)
        {
            if (i == index)
            {
                Eggs[i].SetActive(true);               
            }                
            else
                Eggs[i].SetActive(false);
        }
    }

    public void ShowOrNot(bool isShow)
    {
        for (int i = 0; i < Eggs.Length; i++)
        {
            Eggs[i].SetActive(isShow);
        }
    }
}
