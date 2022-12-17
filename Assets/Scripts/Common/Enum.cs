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
    巨蝎 = 0,//10
    血猿,//20
    火龙,//30 
    巨鲲,//40
    九尾,//50
    刑天,//60  

    鸡,  //1
    爪蛙, //3  
    寄居蟹,//4
    花蟹,  //5
    巨甲虫, //7    
    牛,  //9
    盘瓠,//10

    豺狼, // 11  
    豪蚣, //12
    仙羊, //13
    鸡蛇兽,//14
    猪刚鬣, //15

    白鵺,//16
    举父, //17
    恐蚁, //18
    红巨甲虫,//19
    麒麟, //20

    当康,//22 
    山蟹, //23
    翼虎,//24   
    讙,//25   
    狡, //26
    厉诡, //27  
    猾褢, //28
    朱厌,//29
    混沌, //30

    蛊雕, //32
    合枳, //33
    颙蟹, //34  
    猛犸,  //36  
    精卫,//37
    鳍牛, //38
    白虎,//39
    玄武,//40

    金乌,  //41  
    怒熊, //42
    朱雀, //43
    青龙, //45  
    相柳, //48
    人参果树精,//60
    小树精,//60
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
    恐蚁,//9
    豪蚣,//10

    厉诡,    
    蛊雕,   
    合枳,//13
    怒熊,  //14
    金乌,//15
    白虎,//16
    玄武,//17

    烛龙,  
    青龙,   
    朱雀,
    颙蟹, //21 
    巨蝎,
    白猿,
    火龙,
    巨鲲,
    猛犸,
    精卫,
    鳍牛,
    寄居蟹,
    当康,
    狡,
    翼虎,
    白泽,
    讙,
    盘瓠,   
    混沌,
    九尾,
    猾褢,
    相柳,
    朱厌,
    刑天,   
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

