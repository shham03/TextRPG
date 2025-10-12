// 몬스터는 없다 모두 친구다 :-)

[Serializable]
public class Friend : Character
{
    // 호감도
    public int likeability { get; protected set; }

    public int defaultAtk { get;  protected set; }
    public int defaultDef { get; protected set; }

    public Friend() : base()
    {
    }

    public Friend(string _name, int _level) : base(_name)
    {
        name  = _name;
        level = new Random().Next(_level - 5 < 1 ? 1 : _level - 5, level + 5);

        // 스탯 설정 // 일단 모두 레벨에 맞게 설정
        exp = level * new Random().Next(2, 3);

        maxHp = hp = level * 10;

        atk        = defaultAtk = (int)(DefaultSettings.defaultAtk*0.5f) + (int)(level * 0.2f);
        def        = defaultDef = 1 + (int)(level * 0.2f);
        speed      = level * 5;
        maxStamina = stamina = DefaultSettings.defaultMaxStamina;

        gold = level * 10;

        fp          = new Random().Next(100 / level, 100);
        likeability = new Random().Next(100);
    }

    public Friend(string _name, int _level, DungeonType dungeonType) : base(_name)
    {
        // 스탯 설정 // 일단 모두 레벨에 맞게 설정
        Random rnd = new Random();

        level = rnd.Next(_level - 3 < 1 ? 1 : _level - 3, _level + 3);
        exp   = level * rnd.Next(2, 3);
        
        maxHp = hp = level * 10;

        atk        = defaultAtk = DefaultSettings.defaultAtk + (int)(level * 0.2f);
        def        = defaultDef = DefaultSettings.defaultDef + (int)((level * 0.2f) * rnd.Next(1, 5));
        speed      = level * 5;
        maxStamina = stamina = DefaultSettings.defaultMaxStamina;

        gold = level * 10;

        fp          = rnd.Next(100 / level, 100);
        likeability = rnd.Next(100);

        switch (dungeonType)
        {
            case DungeonType.Easy:
                exp  = exp * 2;
                atk  = defaultAtk = defaultAtk * 2;
                def  = defaultDef = defaultDef * 2;
                gold = gold * 2;

                fp = fp * 0.9f;
                break;
            case DungeonType.Normal:
                exp  = exp * 3;
                atk  = defaultAtk = defaultAtk * 4;
                def  = defaultDef = defaultDef * 4;
                gold = (int)(gold * 2.5f);
                fp   = fp * 0.8f;
                break;
            case DungeonType.Hard:
                exp  = exp * 5;
                atk  = defaultAtk = defaultAtk * 7;
                def  = defaultDef = defaultDef * 10;
                gold = gold * 3;
                exp  = exp * 2;
                fp   = fp * 0.6f;
                break;
        }
    }


    public FriendAction GetAction()
    {
        // 나중에는 어떤 성향이냐에 따라 비율이 달라질 수 있게도 할 수 있어
        Random rnd    = new Random();
        int    actNum = rnd.Next(3);

        return (FriendAction)actNum;
    }

    public void Addlikeability(int _likeability)
    {
        likeability = (likeability += _likeability) > 100 ? 100 : likeability;
    }

    public bool isFriend()
    {
        if (likeability >= 100)
        {
            return true;
        }

        return false;
    }

    public override void Heal(int heal)
    {
        if (hp <= 0 && heal > 0)
        {
            Print.ColorText("쓰러졌던 @(이)가 기운을 차립니다.",name,ConsoleColor.Green);
            InputAct.EnterKeyInput();
        }
        
        hp = (hp += heal) > maxHp ? maxHp : hp;
        
        Print.ColorText($"{name}의 HP가 @ 회복 되었습니다.", heal.ToString(), ConsoleColor.Green, false);
        Print.WriteLine($"현재 HP : {hp}/{maxHp}", false);
        InputAct.EnterKeyInput();
    }

    protected override void LevelUp()
    {
        level += 1;

        atk   =  defaultAtk + (int)(level * 0.2f);
        def   =  defaultDef + (int)(level * 0.2f);
        speed += 1;

        hp         = (maxHp += 5);
        maxStamina = DefaultSettings.defaultMaxStamina + (level - 1);
        stamina    = maxStamina;
    }

    public override void ShowInfo(bool isClear = true)
    {
        Print.CharacterShowInfo(this, isClear);
    }

    public override void ShowInfoInEncounter(bool isDungeon = false)
    {
        Print.FriendInfoEncounter(this);
    }
    
}


public enum FriendAction
{
    Idle,
    Attack,
    Defence,
}