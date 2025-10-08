[Serializable]
public class Equipment : Item
{
    public int atk   { get; set; }
    public int def { get; set; }
    
    public int speed { get; set; }
    
    public int friendlyAbility { get; set; }
    
    public float fp { get; set; }

    
    public Equipment(string _name, string _infoMsg , int _price)
    {
        name    = _name;
        infoMsg = _infoMsg;
        price = _price;
    }
}

[Serializable]
public class Weapon : Equipment
{
    public Weapon(string _name, string _infoMsg, int _price, int _atk) : base(_name, _infoMsg, _price)
    {
        atk = _atk;
    }

    public override string GetViewingInfo(bool isShop = false)
    {
        return "공격력 +" + atk.ToString();
    }
}


[Serializable]
public class Armor : Equipment
{
    public Armor(string _name, string _infoMsg, int _price,  int _def) : base(_name, _infoMsg, _price)
    {
        def = _def;
    }

    public override string GetViewingInfo(bool isShop = false)
    {
        return "방어력 +" + def.ToString();
    }
}

public class Helmet : Equipment
{
    public Helmet(string _name, string _infoMsg, int _price, int _def) : base(_name, _infoMsg, _price)
    {
        def = _def;
    }

    public override string GetViewingInfo(bool isShop = false)
    {
        return "방어력 +" + def.ToString();
    }
}

public class Glove : Equipment
{
    public Glove(string _name, string _infoMsg, int _price, int _def) : base(_name, _infoMsg, _price)
    {
        def = _def;
    }

    public override string GetViewingInfo(bool isShop = false)
    {
        return "방어력 +" + def.ToString();
    }
}

public class Shoes : Equipment
{
    public Shoes(string _name, string _infoMsg, int _price, int _speed) : base(_name, _infoMsg, _price)
    {
        speed = _speed;
    }

    public override string GetViewingInfo(bool isShop = false)
    {
        return "스피드 +" + speed.ToString();
    }
}

public class Ring : Equipment
{
    public Ring(string _name, string _infoMsg, int _price, int _friendlyAbility) : base(_name, _infoMsg, _price)
    {
        friendlyAbility = _friendlyAbility;
    }

    public override string GetViewingInfo(bool isShop = false)
    {
        return "친화도 +" + friendlyAbility.ToString();
    }
}

public class Necklace : Equipment
{
    public Necklace(string _name, string _infoMsg, int _price, float _fp) : base(_name, _infoMsg, _price)
    {
        fp = _fp;
    }

    public override string GetViewingInfo(bool isShop = false)
    {
        return "친화율 +" + fp.ToString() +"%";
    }
}
