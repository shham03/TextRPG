
public class Player : Character
{
    // 플레이어 정보
    public int level { get; private set; }
    public Job job { get; private set; }
    
    // inventory 따로 만들어야될 때가 되면... 그 때 해...
    // 예를들면 NPC Character 도 아이템 들고 다닐 수도 있잖아... 그 때 분리해...
    public List<Item> items { get; private set; }
    
    // 장비도 클래스나 구조체나 필요한 형식으로 만들어 두기
    public Weapon equippedWeapon;
    public Armor equippedArmor;
    
    public Player() : base()
    {
        level = 1;
        job = Job.None;
        gold = 1000;
        
        items = new List<Item>();
    }

    public Player(string _name, int _atk = 10, int _def = 5, int _hp = 100)
        : base(_name, _atk, _def, _hp)
    {
        level = 1;
        job = Job.None;
        gold = 1000;
        
        items = new List<Item>();
        
        // 기본템 맞춰놓기
        items.Add(new Armor("무쇠갑옷", "무쇠로 만들어진 튼튼한 갑옷",5));
        items.Add(new Weapon("낡은 검", "쉽게 볼 수 있는 낡은 검 입니다.",2));
        items.Add(new Weapon("연습용 창", "검보다는 그대로 창이 다루기 쉽죠.",3));
    }

    public void SetJob(Job _job)
    {
        job = _job;
        // 직업별 스탯 추가하고 설정하기
    }

    public override void ShowInfo()
    {
        Console.Clear();
        Console.WriteLine($"========{name} 의 정보========");
        Console.WriteLine($"이름 : {name}");
        Console.WriteLine($"레벨 : {level}");
        Console.WriteLine($"직업 : {job.ToString()}");
        Console.WriteLine( "==============================");
        Console.WriteLine($"체력 : {hp}");
        Console.Write($"공격력 : {atk}");
        if(equippedWeapon != null)
            Console.Write($" + ({equippedWeapon.atk})");
        Console.Write($"\n방어력 : {def}");
        if(equippedArmor != null)
            Console.Write($" + ({equippedArmor.def})");
        Console.WriteLine( "\n==============================");
        
    }

    public void ShowInventory()
    {
        Act.PrintItemListWithEquipment(this);
    }

    // 진짜 inventory 만들어야겠다... 이대로 쓰고 싶지 않아...
    public bool Equip(Item _item)
    {
        if (_item is Armor)
        {
            if (_item == equippedArmor)
            {
                equippedArmor = null;
            }
            else
            {
                equippedArmor = _item as Armor;
                return true;
            }
        }
        else if (_item is Weapon)
        {
            if (_item == equippedWeapon)
            {
                equippedWeapon = null;
            }
            else
            {
                equippedWeapon = _item as Weapon;
                return true;
            }
        }
        
        return false;
    }
}

public enum Job
{
    None,
    Trainer,
    Artist,
    Breeder,
    Doctor,
}

public enum ActMode
{
    ChangeJob,
    
}
