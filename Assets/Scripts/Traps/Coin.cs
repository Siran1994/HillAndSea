using UnityEngine;
using UnityEngine.UI;

public class Coin : MonoBehaviour
{
    public Text CoinText;

    private void Start()
    {
        Messenger.AddListener("UpdateCoin", delegate
         {
             CoinText.text = PlayerTable.Instance.coin.ToString();
         });
    }

    private void OnEnable()
    {
        CoinText.text = PlayerTable.Instance.coin.ToString();       
    }

    private void OnDestroy()
    {
        Messenger.ClearAllDelegate();
    }
}
