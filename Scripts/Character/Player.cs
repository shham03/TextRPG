using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using TextRPG.Scripts.Util;

[Serializable]
public class Player : Character
{
    
    [JsonConverter(typeof(StringEnumConverter))] // 이거 없으면 enum 이 숫자로 저장, 불러오기 되어서 적용이 안됨
    public Job job { get; set; }

    // inventory 따로 만들어야될 때가 되면... 그 때 해...
    // 예를들면 NPC Character 도 아이템 들고 다닐 수도 있잖아... 그 때 분리해...
    public List<Item> inventory { get; private set; }
    public List<Friend> friends { get; private set; }

    // 호감도 상승치
    public int friendlyAbility {get; private set;}

   public Player(string _name) : base(_name)
    {
        job = Job.None;
        gold = 1000;

        inventory = new List<Item>();
        friends = new List<Friend>();

        // 기본템 맞춰놓기
        inventory.Add(new Armor("앞치마", "예쁜 🪷꽃무늬 앞치마. 먼지가 묻는 건 누구든 싫다.", 2));
        inventory.Add(new Potion("츄르", "누구나 좋아하는 간식. 내가 먹을 수는 없다.", 10));
        inventory.Add(new Weapon("다용도 가위", "이걸 어떻게 쓰는지는 내 몫이다.", 5));

        fp = DefaultSettings.defaultFp;
        friendlyAbility = DefaultSettings.defaultFriendlyAbility;;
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
        avgFp += ((float)(target.maxHp - target.hp) / 2);
        
    
        float prob = (float)new Random().NextDouble();
        if (avgFp * 0.01f > prob)
        {
            target.Addlikeability(friendlyAbility);
            return true;
        }
        
        return false;
    }

    public void AddFriend(Friend friend)
    {
        friends.Add(friend);
        int friendGold = friend.gold;
        
        Print.ColorText("@(이)가  ",friend.name, ConsoleColor.Green,true,false);
        Print.ColorText("@골드를 건넸다.",friendGold.ToString(), ConsoleColor.Yellow, false, true);
        InputAct.EnterKeyInput();
        
        AddGold(friendGold);
        friend.AddGold(-friendGold);
        
        int friendExp = friend.exp;
        Print.ColorText("경험치 @을(를) 얻었다.",friendExp.ToString(),ConsoleColor.Green);
        InputAct.EnterKeyInput();
        
        if (AddExp(friendExp))
        {
            Print.ColorText("레벨 @(이)가 되었다.", level.ToString(), ConsoleColor.Green);
            InputAct.EnterKeyInput();
        }
        friend.AddExp(-friendExp);
        
        switch (job)
        {
            case Job.Doctor:
                friend.MaxHeal();
                Print.WriteLine($"닥터의 손길로 {friend.name}의 체력이 회복 됩니다.");
                InputAct.EnterKeyInput();
                break;
        }
    }

    public void KillFriend(Friend friend)
    {
        Print.ColorText("@(이)가 떨어뜨린 ",friend.name, ConsoleColor.Red,true,false);
        Print.ColorText("@골드를 주웠다.",friend.gold.ToString(), ConsoleColor.Yellow, false, true);
        InputAct.EnterKeyInput();
        
        AddGold(friend.gold);
        
        Console.Clear();
        Print.ColorText("경험치 @을(를) 얻었다.",friend.exp.ToString(),ConsoleColor.Green);
        InputAct.EnterKeyInput();
        
        if (AddExp(friend.exp))
        {
            Print.ColorText("레벨 @(이)가 되었다.", level.ToString(), ConsoleColor.Green);
            InputAct.EnterKeyInput();
        }
        
    }

    public override void Dead()
    {
        if (friends.Count > 0)
        {
            Friend lossFriend = Util.RandomPick(friends);
            Print.ColorText("@(이)가 떠났다.", lossFriend.name, ConsoleColor.Red);
            
            InputAct.EnterKeyInput();
        }

        if (friends.Count > 0)
        {
            Print.ColorText("@(이)가 당신을 안전한 곳으로 데리고 왔다.", Util.RandomPick(friends).name, ConsoleColor.Green);
           
        }
        else
        {
            Print.WriteLine("행인이 당신을 당신을 안전한 곳으로 데리고 왔다.");
        }
        
        InputAct.EnterKeyInput();


        int lossExp = (int)(exp * 0.2f);
        exp = exp - lossExp;
        if (lossExp > 0)
        {
            Print.ColorText("경험치 @를 잃었다.",lossExp.ToString(), ConsoleColor.Red);
            InputAct.EnterKeyInput();
        }
        
        int lossGold = (int)(gold * 0.2f);
        gold = gold - lossGold;
        if (lossGold > 0)
        {
            Print.ColorText("@골드를 잃었다.", lossGold.ToString(), ConsoleColor.Red);
            InputAct.EnterKeyInput();
        }
        
        // 체력 회복
        hp = maxHp;
        
    }

    protected override void SetLevelupStat()
    {
        base.SetLevelupStat();

        fp = (DefaultSettings.defaultFp + (level*0.2f)) * (job == Job.Trainer ? 2.0f : 1.0f);
        friendlyAbility = (DefaultSettings.defaultFriendlyAbility + (int)(level * 0.2f)) * (job == Job.Artist ? 2 : 1);;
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
