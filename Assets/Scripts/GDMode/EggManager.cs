using UnityEngine;

public class EggManager : MonoBehaviour
{
    public Egg[] Eggs;

    private void OnEnable()
    {
        for (int i = 0; i < Eggs.Length; i++)
        {
            Eggs[i].gameObject.SetActive(true);
            Eggs[i].gameObject.layer = 11;
            Eggs[i].animator.Play("Egg");
        }
    }
}
