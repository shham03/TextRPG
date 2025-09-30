public class Character
{
    public string name;
    
    public int atk;
    public int def;
    public int hp;      //현재 체력, max 체력 필요할 것 같아

    public int gold;    // 플레이어면 골드, 몬스터면 전리품골드, NPC면 소지골드 등...

    // 캐릭터 장비
    public Item equipWeapon;
    public Item equipArmor;
    
    public Character()
    {
        name = "";
        atk = 10;
        def = 5;
        hp = 100;
        
    }

    public Character(string _name, int _atk=10, int _def=5, int _hp=100)
    {
        this.name = _name;
        this.atk = _atk;
        this.def = _def;
        this.hp = _hp;
    }


    // 이것도 print 만 하는 애한테 넣어놓기
    public virtual void ShowInfo()
    {
        
        Console.Clear();
        Console.WriteLine($"========{name} 의 정보========");
        Console.WriteLine($"이름 : {name}");
        Console.WriteLine($"체력 : {hp}");
        Console.WriteLine($"공격력 : {atk}");
        Console.WriteLine($"방어력 : {def}");
        Console.WriteLine( "==============================");
    }

}