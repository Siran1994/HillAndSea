
using UnityEngine;

public class HatchEgg : MonoBehaviour
{
    public Transform EggPoint;
    void Start()
    {
        var EggID = PlayerPrefs.GetInt("EggId", 0);
        GameObject egg = Instantiate(EggTable.Instance.GetEggInfo((EggType)EggID).prefab, EggPoint);
        egg.transform.localScale = Vector3.one * 20;
    }    
}
