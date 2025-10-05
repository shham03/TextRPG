[Serializable]
public class Item
{
    public string name { get; set; }
    public string infoMsg { get; set; }

    public Item()
    {
        name = "";
        infoMsg = "";
    }

    public Item(string _name, string _infoMsg)
    {
        name = _name;
        infoMsg = _infoMsg;
    }

    public virtual string GetViewingInfo()
    {
        return "";
    }
}

[Serializable]
public class Weapon : Equipment
{
    public int atk { get; set; }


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
public class Equipment : Item
{
    public Equipment(string _name, string _infoMsg)
    {
        name = _name;
        infoMsg = _infoMsg;
    }
}

[Serializable]
public class Armor : Equipment
{
    public int def { get; set; }

    public Armor(string _name, string _infoMsg, int _def) : base(_name, _infoMsg)
    {
        def = _def;
    }

    public override string GetViewingInfo()
    {
        return "방어력 +" + def.ToString();
    }
}

[Serializable]
public class Potion : Equipment
{
    //  어떤 포션인지, 양은 얼마나 되는지...
    public int amount { get; set; }

    public Potion(string _name, string _infoMsg, int _amount) : base(_name, _infoMsg)
    {
        amount = _amount;
    }

    public override string GetViewingInfo()
    {
        return "회복 +" + amount.ToString();
    }
}