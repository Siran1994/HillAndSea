using DG.Tweening;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.UI;

public class BossRewardPanel : MonoBehaviour
{
    //»ù´¡½±ÀøÒ»
    public Image Item1;
    public Text Item1Name;
    public Text CoinTxt;

    //»ù´¡½±Àø¶þ
    public Image Item2;
    public Text Item2Name;
    public Text ExpTxt;

    //¶îÍâ½±ÀøÒ»
    public Image Item3;
    public Text Item3Name;
    public Text AddCoinTxt;

    public Button GetBtn;
    public Button CancelBtn;

    [ShowAssetPreview(16, 16)]
    public Sprite[] RewardItemIcon;
    public EnemyType currentEnemyType;
    void Start()
    {
        GetBtn.onClick.AddListener(delegate
        {
            switch (currentEnemyType)
            {
                case EnemyType.¾ÞÐ«:
                    EggTable.Instance.SetEggCount("»ðÁúµ°", 1);
                    EggTable.Instance.SetEggCount(Item3Name.text, 1);
                    break;
                case EnemyType.ÑªÔ³:                   
                case EnemyType.»ðÁú:                   
                case EnemyType.¾Þöï:                   
                case EnemyType.¾ÅÎ²:
                    EggTable.Instance.SetEggCount(Item1Name.text, 1);
                    EggTable.Instance.SetEggCount(Item2Name.text, 1);
                    EggTable.Instance.SetEggCount(Item3Name.text, 1);
                    break;
                case EnemyType.ÐÌÌì:
                    EggTable.Instance.SetClipCount("ÐÌÌì", 20);
                    EggTable.Instance.SetEggCount(Item2Name.text, 1);
                    break;
                case EnemyType.ÈË²Î¹ûÊ÷¾«:
                    EggTable.Instance.SetClipCount("²»»¯¹Ç",20);
                    EggTable.Instance.SetEggCount(Item2Name.text, 1);
                    break;               
            }
            //½ð±Ò
            int _coin = 0;
            _coin += int.Parse(CoinTxt.text);
            //¶îÍâ½±Àø½ð±Ò
            _coin += int.Parse(AddCoinTxt.text);
            Messenger.Broadcast("UpdateCoin", _coin);
            //¾­Ñéµ¤
            Messenger.Broadcast("UpdatePlayerExp", int.Parse(ExpTxt.text));
            ClosePanel();
        });

        CancelBtn.onClick.AddListener(delegate
        {
            switch (currentEnemyType)
            {
                case EnemyType.¾ÞÐ«:
                    EggTable.Instance.SetEggCount("»ðÁúµ°", 1);
                    break;
                case EnemyType.ÑªÔ³:
                case EnemyType.»ðÁú:
                case EnemyType.¾Þöï:
                case EnemyType.¾ÅÎ²:
                    EggTable.Instance.SetEggCount(Item1Name.text, 1);
                    EggTable.Instance.SetEggCount(Item2Name.text, 1);                    
                    break;
                case EnemyType.ÐÌÌì:
                    EggTable.Instance.SetClipCount("ÐÌÌì", 10);
                    EggTable.Instance.SetEggCount(Item2Name.text, 1);
                    break;
                case EnemyType.ÈË²Î¹ûÊ÷¾«:
                    EggTable.Instance.SetClipCount("²»»¯¹Ç", 10);
                    EggTable.Instance.SetEggCount(Item2Name.text, 1);
                    break;
            }
            //½ð±Ò                    
            Messenger.Broadcast("UpdateCoin", int.Parse(CoinTxt.text));
            //¾­Ñéµ¤
            Messenger.Broadcast("UpdatePlayerExp", int.Parse(ExpTxt.text));
            ClosePanel();
            ClosePanel();
        });
    }

    private void OnEnable()
    {
        PlayerCtrl.Instance.isGod = true;
        transform.localScale = Vector3.one * 0.1f;
        transform.DOScale(Vector3.one, 0.3f);
    }   
    void ClosePanel()
    {
        MusicManager.Instance.PlaySound(12);
        transform.DOScale(Vector3.zero, 0.3f).OnComplete(delegate { gameObject.SetActive(false); });
        PlayerCtrl.Instance.isGod = false;
    }

    public void ShowRewardPanel(EnemyType enemyType)
    {
        gameObject.SetActive(true);
        currentEnemyType = enemyType;
        switch (enemyType)
        {
            case EnemyType.¾ÞÐ«:
                Item1.sprite = RewardItemIcon[3];
                Item1Name.text = "É°ÎÆµ°";
                CoinTxt.text = "1000";
                NumFlyAni(0, 1000, CoinTxt);

                Item2.gameObject.SetActive(false);
                ExpTxt.text = "1500";
                NumFlyAni(0, 1500, ExpTxt);

                Item3.sprite = RewardItemIcon[0];
                Item3Name.text = "ÈÛÑÒµ°";
                AddCoinTxt.text = "6000";
                NumFlyAni(0, 6000, AddCoinTxt);

                //´ò°ÜBossÈÎÎñ
                TaskSystem.Instance.CheckTask(1004, 3);
                break;
            case EnemyType.ÑªÔ³:
                Item1.sprite = RewardItemIcon[0];
                Item1Name.text = "ÈÛÑÒµ°";
                CoinTxt.text = "2500";
                NumFlyAni(0, 2500, CoinTxt);

                Item2.gameObject.SetActive(true);
                Item2.sprite = RewardItemIcon[0];
                Item2Name.text = "ÈÛÑÒµ°";
                ExpTxt.text = "5000";
                NumFlyAni(0, 5000, ExpTxt);

                Item3.sprite = RewardItemIcon[1];
                Item3Name.text = "ÐþÚ¤µ°";
                AddCoinTxt.text = "10000";
                NumFlyAni(0, 10000, AddCoinTxt);

                //´ò°ÜBossÈÎÎñ
                TaskSystem.Instance.CheckTask(1008, 7);
                break;
            case EnemyType.»ðÁú:
                Item1.sprite = RewardItemIcon[1];
                Item1Name.text = "ÐþÚ¤µ°";
                CoinTxt.text = "4000";
                NumFlyAni(0, 4000, CoinTxt);

                Item2.gameObject.SetActive(true);
                Item2.sprite = RewardItemIcon[2];
                Item2Name.text = "ÁÛ¼×µ°";
                ExpTxt.text = "10000";
                NumFlyAni(0, 10000, ExpTxt);

                Item3.sprite = RewardItemIcon[3];
                Item3Name.text = "»ðÁúµ°";
                AddCoinTxt.text = "15000";
                NumFlyAni(0, 15000, AddCoinTxt);

                //´ò°ÜBossÈÎÎñ
                TaskSystem.Instance.CheckTask(1011, 10);
                break;
            case EnemyType.¾Þöï:
                Item1.sprite = RewardItemIcon[3];
                Item1Name.text = "»ðÁúµ°";
                CoinTxt.text = "6000";
                NumFlyAni(0, 6000, CoinTxt);

                Item2.gameObject.SetActive(true);
                Item2.sprite = RewardItemIcon[2];
                Item2Name.text = "ÁÛ¼×µ°";
                ExpTxt.text = "20000";
                NumFlyAni(0, 20000, ExpTxt);

                Item3.sprite = RewardItemIcon[3];
                Item3Name.text = "»ðÁúµ°";
                AddCoinTxt.text = "20000";
                NumFlyAni(0, 20000, AddCoinTxt);

                //´ò°ÜBossÈÎÎñ
                TaskSystem.Instance.CheckTask(1014, 13);
                break;
            case EnemyType.¾ÅÎ²:
                Item1.sprite = RewardItemIcon[2];
                Item1Name.text = "ÁÛ¼×µ°";
                CoinTxt.text = "8000";
                NumFlyAni(0, 8000, CoinTxt);

                Item2.gameObject.SetActive(true);
                Item2.sprite = RewardItemIcon[3];
                Item2Name.text = "»ðÁúµ°";
                ExpTxt.text = "40000";
                NumFlyAni(0, 40000, ExpTxt);

                Item3.sprite = RewardItemIcon[4];
                Item3Name.text = "±ÌÑ×µ°";
                AddCoinTxt.text = "30000";
                NumFlyAni(0, 30000, AddCoinTxt);

                //´ò°ÜBossÈÎÎñ
                TaskSystem.Instance.CheckTask(1017, 16);
                break;
            case EnemyType.ÐÌÌì:
                Item1.sprite = RewardItemIcon[6];
                Item1Name.text = "ÐÌÌìËéÆ¬x10";
                CoinTxt.text = "10000";
                NumFlyAni(0, 10000, CoinTxt);

                Item2.gameObject.SetActive(true);
                Item2.sprite = RewardItemIcon[4];
                Item2Name.text = "±ÌÑ×µ°";
                ExpTxt.text = "60000";
                NumFlyAni(0, 60000, ExpTxt);

                Item3.sprite = RewardItemIcon[6];
                Item3Name.text = "ÐÌÌìËéÆ¬x10";
                AddCoinTxt.text = "35000";
                NumFlyAni(0, 35000, AddCoinTxt);

                //´ò°ÜBossÈÎÎñ
                TaskSystem.Instance.CheckTask(1019, 18);
                break;
            case EnemyType.ÈË²Î¹ûÊ÷¾«:
                Item1.sprite = RewardItemIcon[7];
                Item1Name.text = "²»»¯¹ÇËéÆ¬x10";
                CoinTxt.text = "10000";
                NumFlyAni(0, 10000, CoinTxt);

                Item2.gameObject.SetActive(true);
                Item2.sprite = RewardItemIcon[5];
                Item2Name.text = "½á¾§µ°";
                ExpTxt.text = "60000";
                NumFlyAni(0, 60000, ExpTxt);

                Item3.sprite = RewardItemIcon[7];
                Item3Name.text = "²»»¯¹ÇËéÆ¬x10";
                AddCoinTxt.text = "45000";
                NumFlyAni(0, 45000, AddCoinTxt);

                //´ò°ÜBossÈÎÎñ
                TaskSystem.Instance.CheckTask(1022, 21);
                break;           
        }
    }

    void NumFlyAni(int ori, int tar, Text text)
    {
        DOTween.To(() => ori, x => ori = x, tar, 1.5f)
           .OnUpdate(delegate
           {
               text.text = ori.ToString();
           })
           .OnComplete(delegate
           {
               text.text = tar.ToString();              
           });
    }    
}
