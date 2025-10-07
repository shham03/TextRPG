// 몬스터는 없다 모두 친구다 :-)

[Serializable]
public class Friend : Character
{
    // 호감도
    public int likeability { get; protected set; }

    public Friend() : base()
    {
    }

    public Friend(string _name, int _level) : base(_name)
    {
        name  = _name;
        level = new Random().Next(_level - 5 < 1 ? 1 : _level - 5, level + 5);

        // 스탯 설정 // 일단 모두 레벨에 맞게 설정
        exp = level * new Random().Next(2, 5);

        maxHp = hp = level * 10;

        atk        = DefaultSettings.defaultAtk + (int)(level * 0.2f);
        def        = 1 + (int)(level * 0.2f);
        speed      = level * 5;
        maxStamina = stamina = DefaultSettings.defaultMaxStamina;

        gold = level * 10;

        fp          = new Random().Next(100 / level, 100);
        likeability = new Random().Next(100);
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

    protected override void LevelUp()
    {
        level += 1;

        atk   =  DefaultSettings.defaultAtk + (int)(level * 0.2f);
        def   =  1 + (int)(level * 0.2f);
        speed += 1;

        hp         = (maxHp += 5);
        maxStamina = DefaultSettings.defaultMaxStamina + (level - 1);
        stamina    = maxStamina;
    }

    public override void ShowInfo(bool isClear = true)
    {
        Print.CharacterShowInfo(this, isClear);
    }

    public override void ShowInfoInEncounter()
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