public enum AIState
{
    Idle,//站立   
    Patrol,//巡逻
    ReadyToChase,//准备追击
    Chase,//追击
    ChaseOver,//追击结束
    Attack,//攻击
    Escape,//逃离
    ReadyToEscape,//准备逃离    
    EscapeOver,
    Hurt,//受伤
    Die,//死亡
    Dizzy,//眩晕
    FlyIdle,
    TakeOff,//下降
    Land,//着陆
    Move,//移动
    Skill,//技能
    Trudge,//暴走
}
public enum DisUnit
{
    CM,
    M
}
public enum EnemyAtkType
{
    DoNo,
    ActiveAtk,
    PassiveAtk
}
public enum EnemyType
{
    //--------------------Boss-----------
    巨蝎 = 0,//10
    血猿,//20
    火龙,//30 
    巨鲲,//40
    九尾,//50
    刑天,//60  
    人参果树精,//70
    小树精,//60

    //--------------------大世界怪物-----------
    鸡,  //1
    爪蛙, //3  
    寄居蟹,//5
    花蟹,  //7
    巨甲虫, //9    
    牛,  //11
    盘瓠,//13   
    仙羊, //15
    豺狼, // 17 
    猪刚鬣, //19
    鸡蛇兽,//21   
    豪蚣, //23
    白鵺,//25
    举父, //27
    恐蚁, //29
    红巨甲虫,//31
    麒麟, //33
    恐鸟,//35
    当康,//37 
    山蟹, //39
    翼虎,//41  
    猛犸,  //43  
    精卫,//45  
    狡, //47  
    讙,//49  
    颙蟹, //51
    厉诡, //53 
    合枳, //55
    蛊雕, //57   
    鳍牛, //59
    金乌,  //60

    //--------------------神魔战场-----------
    朱厌,//60
    猾褢, //60
    混沌, //60
    傲靥,//60
    怒熊, //60
    相柳, //60
    鏖魔,//60 
    奎木狼,//60
    白泽,//60  
    穷奇,//60  

    //--------------------天宫-----------    
    烛龙,//61
    鼉神,//62
    金刚琉璃,//63
    增长天王,//64  
    白虎,//65
    玄武,//66
    朱雀, //67
    青龙, //68
    年兽,//69
    旱魃,//70
    不化骨,//70

}
public enum EffectType
{
    Blood,//出血
    HatchEgg,//孵蛋
    LvUp,//升级
    BigUping,//进阶中
    BigUpOver,//进阶完成
}

public enum MonsterId
{   
    爪蛙,
    仙羊,
    猪刚鬣,
    巨甲虫,
    鸡蛇兽,

    白鵺,
    举父,
    螃蟹,
    麒麟,
    恐蚁,
    豪蚣,

    厉诡,  
    蛊雕, 
    合枳,
    怒熊, 
    金乌,
    白虎,
    玄武,

    烛龙, 
    青龙,  
    朱雀,
    颙蟹, 
    巨蝎,
    白猿,
    火龙,
    巨鲲,
  
    精卫,
    鳍牛,
    寄居蟹,
    当康,
    狡,
    翼虎,
  
    讙,
    盘瓠,   
    混沌,
    九尾,
    猾褢,
    相柳,
    朱厌,
    刑天,
    傲靥,
    奎木狼,
    鼉神,
    穷奇,
    年兽,
    不化骨,   
}

public enum StateType
{
    幼兽,
    猛兽,
    荒兽,
    幻兽,
    神兽,
    真灵
}

public enum ItemType
{
    血龙果,
    雪莲,   
}
public enum QualityType
{
    普通,
    稀有,
    史诗,
    神话
}

public enum EggType
{
    熔岩蛋,
    玄冥蛋,
    鳞甲蛋,
    火龙蛋,  
    碧炎蛋,
    结晶蛋
}
public enum DropType
{
    蛋,
    技能,
    Buff,
}
public enum BossSceneId
{
    大世界,
    巨蝎,
    白猿,
    火龙,
    巨鲲,
    九尾狐,
    刑天,
    天宫,
    人参果树精
}

public enum TaskItemType
{   
    金币,
    经验,  
    异兽蛋,
    异兽碎片,
    攻击丹,
    防御丹,
    治愈丹,
    金灵珠,
    木灵珠,
    水灵珠,
    火灵珠,
    土灵珠,
    None
}

public enum TaskPosType
{
    None,
    星落崖,
    巨蝎传送门,
    苣澥海岸,
    白猿传送门,
    壶口平原,
    炎龙传送门,
    泙源港,
    巨鲲传送门,
    汜水原,
    九尾狐传送门,
    卧龙崖,
    刑天传送门,
    失落天宫传送门,
    四神兽领地,
    不死菩提树传送门
}
public enum ArmorType
{
    金,
    木,
    水,
    火,
    土,
    普攻
}
