[Serializable]
public class Item
{
    public string name    { get; set; }
    public string infoMsg { get; set; }

    public int count { get; set; }
    public int price { get; set; }

    // 저장데이터 로드 후 장비템과 템창에 있는 아이템이 같은 아이템이 아니게 되어 필요해졌음...
    public string id { get; private set; }

    public Item()
    {
        name    = "";
        infoMsg = "";
        price   = 100;
        id      = Guid.NewGuid().ToString();
        count   = 1;
    }

    public Item(string _name, string _infoMsg, int _price)
    {
        name    = _name;
        infoMsg = _infoMsg;
        price   = _price;
        id      = Guid.NewGuid().ToString();
        count   = 1;
    }

    public virtual string GetViewingInfo(bool isShop = false)
    {
        return "";
    }


    public virtual void AddCount()
    {
        count += 1;
    }

    public virtual int Use(Character character)
    {
        return count;
    }
}


[Serializable]
public class Potion : Item
{
    //  어떤 포션인지, 양은 얼마나 되는지...
    public int amount { get; set; }

    public Potion(string _name, string _infoMsg, int _price, int _amount) : base(_name, _infoMsg, _price)
    {
        amount = _amount;
    }

    public override void AddCount()
    {
        count += 1;
    }

    public override int Use(Character character)
    {
        if (count > 0)
        {
            character.Heal(amount);
            count -= 1;
        }

        return count;
    }

    public override string GetViewingInfo(bool isShop = false)
    {
        string info = "회복 +" + amount.ToString();

        if (isShop == false)
        {
            if (count > 0)
                info += $"({count}개)";
        }

        return info;
    }
}