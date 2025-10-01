using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

[Serializable]
public class Player : Character
{
    // 플레이어 정보
    public int level { get; private set; }
    
    [JsonConverter(typeof(StringEnumConverter))]    // 이거 없으면 enum 이 숫자로 저장, 불러오기 되어서 적용이 안됨
    public Job job { get; set; }
    
    // inventory 따로 만들어야될 때가 되면... 그 때 해...
    // 예를들면 NPC Character 도 아이템 들고 다닐 수도 있잖아... 그 때 분리해...
    public List<Item> inventory { get; private set; }
    
    // 장비도 클래스나 구조체나 필요한 형식으로 만들어 두기
    public Weapon equippedWeapon;
    public Armor equippedArmor;
    
    public Player() : base()
    {
        level = 1;
        job = Job.None;
        gold = 1000;
        
        inventory = new List<Item>();
    }

    public Player(string _name, int _atk = 10, int _def = 5, int _hp = 100)
        : base(_name, _atk, _def, _hp)
    {
        level = 1;
        job = Job.None;
        gold = 1000;
        
        inventory = new List<Item>();
        
        // 기본템 맞춰놓기
        inventory.Add(new Armor("앞치마", "예쁜 🪷꽃무늬 앞치마. 먼지가 묻는 건 누구든 싫다.",2));
        inventory.Add(new Potion("츄르", "누구나 좋아하는 간식. 내가 먹을 수는 없다.",10));
        inventory.Add(new Weapon("다용도 가위", "이걸 어떻게 쓰는지는 내 몫이다.",5));
    }

    public void SetJob(int _job)
    {
        job = (Job)_job;
        // 직업별 스탯 추가하고 설정하기
    }

    public override void ShowInfo()
    {
        Console.Clear();

        Console.WriteLine( "\n========================================");
        Console.WriteLine();
        Console.WriteLine($"이름 : {name}");
        Console.WriteLine($"레벨 : {level}");
        Console.WriteLine($"직업 : {job.ToString()}");
        Console.WriteLine( "----------------------------------------");
        Console.WriteLine($"체력 : {hp}");
        Console.Write($"공격력 : {atk}");
        if(equippedWeapon != null)
            Console.Write($" + ({equippedWeapon.atk})");
        Console.Write($"\n방어력 : {def}");
        if(equippedArmor != null)
            Console.Write($" + ({equippedArmor.def})");
        Console.WriteLine( "\n========================================");
        
    }

    public void ShowInventory()
    {
        Print.ItemListWithEquipment(this);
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
    Trainer=1,
    Artist,
    Breeder,
    Doctor,
}

public enum ActMode
{
    ChangeJob,
    
}
