using UnityEngine;

public static class Variable
{
    public const float mapWidth = 600;
    public const float mapHeight = 600;
    public const int weaponMaxAtkValue = 100; //武器最大攻击值
    public const int equipmentMaxDesValue = 100;//护具最大防御值
    public const int weaponMaxHp = 300;//武器耐久
    public const int equipmentMaxHp = 300;//装备最大耐久
    public const int mysteryBoxPrice = 300; //盲盒开启价格
    public const int mysteryBoxFreeTime = 900;//盲盒免费倒计时时间

    public const int mainWeaponIndex = 0;//装备栏主武器下标
    public const int viceWeaponIndex = 2;//装备栏副武器下标
    public const int consumableIndex = 4;//装备消耗品下标
    public const int resurgenceCoin = 300;//复活价格
}

public class SmallMap : MonoBehaviour
{
    public RectTransform map_img;
    public RectTransform player_img;
    public Transform center;
    private Transform player;
    public RectTransform mapZooImg;



    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").gameObject.transform;
    }

    // Update is called once per frame
    void Update()
    {
        UpdateMapPlayerPos();
    }

    /// <summary>
    /// 更新地图玩家位置信息
    /// </summary>
    private void UpdateMapPlayerPos()
    {
        map_img.localPosition = new Vector3(-player.position.x *(map_img.rect.width / Variable.mapWidth) , -player.position.z * (map_img.rect.height / Variable.mapHeight), 0 );
        player_img.localEulerAngles = new Vector3(0, 0, -player.transform.localEulerAngles.y);

    }

    public void ShowMap()
    {
        ADManager._instance.showInsertDelay(0.8f, 13);
        MusicManager.Instance.PlaySound(12);
        mapZooImg.transform.GetChild(0).Find("playerPos").GetComponent<RectTransform>().anchoredPosition= new Vector3(player.position.x * (mapZooImg.GetChild(0).GetComponent<RectTransform>().rect.width / Variable.mapWidth), player.position.z * (mapZooImg.GetChild(0).GetComponent<RectTransform>().rect.height / Variable.mapHeight), 0);
        mapZooImg.transform.GetChild(0).Find("playerPos").localEulerAngles = new Vector3(0, 0, -player.transform.localEulerAngles.y);

       // if (DataManager.instance.saveModuleData.guideStep < 13) GuidanceMananger.instance.tipsText.transform.parent.gameObject.SetActive(false);
    }   

}
