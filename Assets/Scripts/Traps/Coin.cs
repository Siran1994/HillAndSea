using UnityEngine;
using UnityEngine.UI;

public class Coin : MonoBehaviour
{
    public Text CoinText;    

    private void OnEnable()
    {
        CoinText.text = DataManager.Instance.playerTable.coin.ToString();
    }
}
