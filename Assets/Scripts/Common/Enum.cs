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
    猪刚鬣, //18
    鸡蛇兽,//19   
    豪蚣, //20
    白鵺,//21
    举父, //22
    恐蚁, //23
    红巨甲虫,//24
    麒麟, //25
    恐鸟,//26
    当康,//27 
    山蟹, //28
    翼虎,//29   
    猾褢, //30
    讙,//31  
    狡, //32    
    朱厌,//33
    厉诡, //34 
    颙蟹, //36
    猛犸,  //37  
    精卫,//38
    合枳, //39
    蛊雕, //40   
    鳍牛, //43
    金乌,  //45 

    //--------------------神魔战场-----------
    傲靥,//41
    鏖魔,//50
    不化骨,//
    奎木狼,//62
    白泽,//63
    混沌, //35
    怒熊, //47
    相柳, //57
    穷奇,//59

    //--------------------天宫-----------
    白虎,//51
    玄武,//53
    朱雀, //54
    青龙, //55
    烛龙,
    鼉神,//61
    金刚琉璃,//64
    增长天王,//65
    年兽,
    旱魃,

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

