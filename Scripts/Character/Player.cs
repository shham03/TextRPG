using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

[Serializable]
public class Player : Character
{
    
    [JsonConverter(typeof(StringEnumConverter))] // 이거 없으면 enum 이 숫자로 저장, 불러오기 되어서 적용이 안됨
    public Job job { get; set; }

    // inventory 따로 만들어야될 때가 되면... 그 때 해...
    // 예를들면 NPC Character 도 아이템 들고 다닐 수도 있잖아... 그 때 분리해...
    public List<Item> inventory { get; private set; }
    public List<Friend> friends { get; set; }

    // 호감도 상승치
    public int friendlyAbility {get; private set;}

   public Player(string _name) : base(_name)
    {
        job = Job.None;
        gold = 1000;

        inventory = new List<Item>();

        // 기본템 맞춰놓기
        inventory.Add(new Armor("앞치마", "예쁜 🪷꽃무늬 앞치마. 먼지가 묻는 건 누구든 싫다.", 2));
        inventory.Add(new Potion("츄르", "누구나 좋아하는 간식. 내가 먹을 수는 없다.", 10));
        inventory.Add(new Weapon("다용도 가위", "이걸 어떻게 쓰는지는 내 몫이다.", 5));

        fp = 20.0f;
        friendlyAbility = 10;
    }

    public void SetJob(int _job)
    {
        job = (Job)_job;
        // 직업별 스탯 추가하고 설정하기

        switch (job)
        {
            case Job.Trainer:
                fp = fp * 2.0f;
                break;
            
            case Job.Artist:
                friendlyAbility = friendlyAbility * 2;
                break;
            
            case Job.Doctor:
                break;
            
        }
        
    }

    public override void ShowInfo(bool isClear = true)
    {
        Print.CharacterShowInfo(this, isClear);
    }

    public override void ShowInfoInEncounter()
    {
        Print.PlayerInfoEncounter(this);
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
            if (_item == equipArmor)
            {
                equipArmor = null;
            }
            else
            {
                equipArmor = _item as Armor;
                return true;
            }
        }
        else if (_item is Weapon)
        {
            if (_item == equipWeapon)
            {
                equipWeapon = null;
            }
            else
            {
                equipWeapon = _item as Weapon;
                return true;
            }
        }

        return false;
    }
    
    public bool Patting(Friend target)
    {
        float avgFp = (fp + target.fp) / 2;
        
        switch (job)
        {
            case Job.Doctor:
                target.Heal(level * 10);
                Console.WriteLine($"닥터의 손길로 {target.name}의 체력이 회복 됩니다.");
                InputAct.EnterKeyInput();
                break;
        }
        
        float prob = (float)new Random().NextDouble();
        if (avgFp * 0.01f > prob)
        {
            target.Addlikeability(friendlyAbility);
            return true;
        }
        
        return false;
    }

    
}

public enum Job
{
    None,
    Trainer = 1,
    Artist,
    Breeder,
    Doctor,
}
