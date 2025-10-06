[Serializable]
public class Item
{
    public string name { get; set; }
    public string infoMsg { get; set; }
    
    public int price { get; set; }

    public Item()
    {
        name    = "";
        infoMsg = "";
        price   = 100;
    }

    public Item(string _name, string _infoMsg, int _price)
    {
        name = _name;
        infoMsg = _infoMsg;
        price = _price;
    }

    public virtual string GetViewingInfo()
    {
        return "";
    }
}



[Serializable]
public class Potion : Item
{
    //  어떤 포션인지, 양은 얼마나 되는지...
    public int amount { get; set; }

    public Potion(string _name, string _infoMsg, int _price, int _amount) : base(_name, _infoMsg,_price)
    {
        amount = _amount;
    }

    public override string GetViewingInfo()
    {
        return "회복 +" + amount.ToString();
    }
}