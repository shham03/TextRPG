[Serializable]
public class Equipment : Item
{
    public int atk { get; set; }
    public int def { get; set; }
    
    public int speed { get; set; }
    
    public int friendlyAbility { get; set; }
    
    public float fp { get; set; }

    
    public Equipment(string _name, string _infoMsg)
    {
        name    = _name;
        infoMsg = _infoMsg;
    }
}

[Serializable]
public class Weapon : Equipment
{
    public Weapon(string _name, string _infoMsg, int _atk) : base(_name, _infoMsg)
    {
        atk = _atk;
    }

    public override string GetViewingInfo()
    {
        return "공격력 +" + atk.ToString();
    }
}


[Serializable]
public class Armor : Equipment
{
    public Armor(string _name, string _infoMsg, int _def) : base(_name, _infoMsg)
    {
        def = _def;
    }

    public override string GetViewingInfo()
    {
        return "방어력 +" + def.ToString();
    }
}

public class Helmet : Equipment
{
    public Helmet(string _name, string _infoMsg, int _def) : base(_name, _infoMsg)
    {
        def = _def;
    }

    public override string GetViewingInfo()
    {
        return "방어력 +" + def.ToString();
    }
}

public class Glove : Equipment
{
    public Glove(string _name, string _infoMsg, int _def) : base(_name, _infoMsg)
    {
        def = _def;
    }

    public override string GetViewingInfo()
    {
        return "방어력 +" + def.ToString();
    }
}

public class Shoes : Equipment
{
    public Shoes(string _name, string _infoMsg, int _speed) : base(_name, _infoMsg)
    {
        speed = _speed;
    }

    public override string GetViewingInfo()
    {
        return "스피드 +" + speed.ToString();
    }
}

public class Ring : Equipment
{
    public Ring(string _name, string _infoMsg, int _friendlyAbility) : base(_name, _infoMsg)
    {
        friendlyAbility = _friendlyAbility;
    }

    public override string GetViewingInfo()
    {
        return "친화도 +" + friendlyAbility.ToString();
    }
}

public class Necklace : Equipment
{
    public Necklace(string _name, string _infoMsg, float _fp) : base(_name, _infoMsg)
    {
        fp = _fp;
    }

    public override string GetViewingInfo()
    {
        return "친화율 +" + fp.ToString() +"%";
    }
}
