using UnityEngine;

public class TipPanel : MonoBehaviour
{
    public GameObject[] Tips ;
    int _index = 0;    
    public void ShowTip(int index)
    {
        _index = index;
        gameObject.SetActive(true);        
        if (PlayerPrefs.GetInt(index.ToString(), 0) == 0)
        {
            Tips[index].SetActive(true);
        }
        else
        {
            Tips[index].SetActive(false);
            gameObject.SetActive(false);
        }
        
    }

    public void ClosePanel()
    {
        MusicManager.Instance.PlaySound(12);
        PlayerPrefs.SetInt(_index.ToString(), 1);
       
    }

}
