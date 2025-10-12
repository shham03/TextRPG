using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

[Serializable]
public class Player : Character
{
    [JsonConverter(typeof(StringEnumConverter))] // 이거 없으면 enum 이 숫자로 저장, 불러오기 되어서 적용이 안됨
    public Job job { get; set; }

    public List<Friend> friends { get; private set; }


    public Player(string _name) : base(_name)
    {
        job  = Job.None;
        gold = 1000;

        friends = new List<Friend>();

        inventory.AddItem(ItemList.NewArmor(0));
        inventory.AddItem(ItemList.NewWeapon(0));

        fp              = DefaultSettings.defaultFp;
        friendlyAbility = DefaultSettings.defaultFriendlyAbility;
        ;
    }

    public void SetJob(int _job)
    {
        job = (Job)_job;
        // 직업별 스탯 추가하고 설정하기

        switch (job)
        {
            case Job.Artist:
                fp              = fp * 2.0f;
                friendlyAbility = friendlyAbility * 2;

                break;
        }
    }

    public override void ShowInfo(bool isClear = true)
    {
        Print.CharacterShowInfo(this, isClear);
    }

    public override void ShowInfoInEncounter(bool isDungeon = false)
    {
        if (isDungeon)
        {
            Print.PlayerInfoDungeon(this);
        }
        else
        {
            Print.PlayerInfoEncounter(this);
        }
    }

    public void ShowInventory()
    {
        Print.ItemList(inventory.items, this);
    }

    // 진짜 inventory 만들어야겠다... 이대로 쓰고 싶지 않아...
    public bool Equip(Item _item)
    {
        return equipSlot.Equip(_item as Equipment);
    }

    public void Unequip(string itemId)
    {
        equipSlot.UnEquip(itemId);
    }

    public int GetEquipFriendlyAbility()
    {
        return 0;
    }

    // 쓰다듬기
    public bool Patting(Friend target)
    {
        float avgFp = (fp + GetEquipFriendlyAbility() + target.fp) / 2;
        // hp 적을수록 친화율 높아짐
        avgFp += ((float)(target.maxHp - target.hp) / 2);


        float prob = (float)new Random().NextDouble();
        if (avgFp * 0.01f > prob)
        {
            target.Addlikeability(friendlyAbility + GetEquipFriendlyAbility());
            return true;
        }

        return false;
    }

    public void AddFriend(Friend friend, bool encounter = true)
    {
        friends.Add(friend);

        int friendGold = friend.gold;

        if (encounter)
        {
            Print.ColorText("@(이)가  ", friend.name, ConsoleColor.Green, true, false);
            Print.ColorText("@골드를 건넸다.", friendGold.ToString(), ConsoleColor.Yellow, false, true);
            InputAct.EnterKeyInput();
            AddGold(friendGold);
        }

        friend.AddGold(-friendGold);

        int friendExp = friend.exp;
        if (encounter)
        {
            Print.ColorText("경험치 @을(를) 얻었다.", friendExp.ToString(), ConsoleColor.Green);
            InputAct.EnterKeyInput();

            if (AddExp(friendExp))
            {
                Print.ColorText("레벨 @(이)가 되었다.", level.ToString(), ConsoleColor.Green);
                InputAct.EnterKeyInput();
            }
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
        Print.ColorText("@(이)가 떨어뜨린 ", friend.name, ConsoleColor.Red, true, false);
        Print.ColorText("@골드를 주웠다.", friend.gold.ToString(), ConsoleColor.Yellow, false, true);
        InputAct.EnterKeyInput();

        AddGold(friend.gold);

        Console.Clear();
        Print.ColorText("경험치 @을(를) 얻었다.", friend.exp.ToString(), ConsoleColor.Green);
        InputAct.EnterKeyInput();

        if (AddExp(friend.exp))
        {
            Print.LevelUp(name, level);
            InputAct.EnterKeyInput();
        }
    }

    public override void Dead()
    {
        if (friends.Count > 0)
        {
            Friend lossFriend = Util.RandomPick(friends);
            Print.ColorText("@(이)가 떠났다.", lossFriend.name, ConsoleColor.Red);
            friends.Remove(lossFriend);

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
            Print.ColorText("경험치 @를 잃었다.", lossExp.ToString(), ConsoleColor.Red);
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
        hp = maxHp / 2;
    }

    protected override void LevelUp()
    {
        base.LevelUp();

        fp              = (DefaultSettings.defaultFp + (level * 0.2f)) * (job == Job.Trainer ? 2.0f : 1.0f);
        friendlyAbility = (DefaultSettings.defaultFriendlyAbility + (int)(level * 0.2f)) * (job == Job.Artist ? 2 : 1);
        ;

        // levelUp 시 실행될 event (상점 물품 업데이트)
        PlayerEvent.levelUp.Invoke(level);
    }

    public override void Heal(int heal)
    {
        hp = (hp += heal) > maxHp ? maxHp : hp;
    }

    public override void Rest()
    {
        base.Rest();

        for (int i = 0; i < friends.Count; ++i)
        {
            friends[i].Rest();
        }
    }

    public override int AllOutAttack(Character target, bool isDefence = false, bool isCareless = false)
    {
        int totalAtk  = GetTotalAtk();
        int targetDef = target.def + target.GetEquipDef();
        
        
        int dmg = totalAtk - (isDefence ? targetDef * 2 : targetDef);
        dmg = isCareless ? (int)(dmg * 1.2f) : dmg;
        if (dmg < 0) dmg = 0;

        target.Damage(dmg);
        
        return dmg;
    }

    public int GetTotalLevel()
    {
        int totalLevel = level;
        totalLevel += friends.Sum(f => f.level);
        return totalLevel;
    }

    public int GetAverageLevel()
    {
        int level = GetTotalLevel() / (friends.Count + 1);
        return level;
    }

    public int GetTotalHp()
    {
        int totalHp = hp;
        totalHp += friends.Sum(f => f.hp);
        return totalHp;
    }

    public int GetTotalMaxHp()
    {
        int totalMaxHp = maxHp;
        totalMaxHp += friends.Sum(f => f.maxHp);
        return totalMaxHp;
    }

    public int GetTotalAtk()
    {
        int totalAtk = atk + GetEquipAtk();
        totalAtk += friends.Sum((f) =>
        {
            if(f.hp > 0)
                return f.atk;
            else
                return 0;
            
        });

        return totalAtk;
    }

    public int GetTotalDef()
    {
        int totalDef = def + GetEquipDef();
        totalDef += friends.Sum((f) =>
        {
            if (f.hp > 0)
                return f.def;
            else
                return 0;
        });
        return totalDef;
    }

    public Character GetTarget()
    {
        List<Character> targets = new List<Character>(); //friends.Cast<Character>().ToList();
        
        targets.Add(this);

        for (int i = 0; i < friends.Count; ++i)
        {
            if(friends[i].hp>0)
                targets.Add(friends[i]);
        }
        
        return Util.RandomPick(targets);
    }

    public int GetAliveFriendsCount()
    {
        int count = 0;
        for (int i = 0; i < friends.Count; ++i)
        {
            if (friends[i].hp > 0)
                count += 1;
        }

        return count;
    }

    public override void UsePotion(Potion potion)
    {
        int remainAmount = potion.amount;

        if (job == Job.Doctor)
        {
            if (new Random().NextDouble() >= 0.5f)
            {
                remainAmount =(int)(remainAmount * 1.5f);
                Print.WriteLine("닥터의 힘으로 회복량이 1.5배 증가하였습니다");
                InputAct.EnterKeyInput();
            }
        }

        int nowHealAmount = this.maxHp - this.hp > remainAmount ? remainAmount : this.maxHp - this.hp;

        if (hp < maxHp)
        {
            this.Heal(nowHealAmount);
            Print.ColorText($"{name}의 HP가 @ 회복 되었습니다.", nowHealAmount.ToString(), ConsoleColor.Green, false);
            Print.WriteLine($"{name}의 현재 HP : {hp}/{maxHp}", false);
            remainAmount -= nowHealAmount;
            InputAct.EnterKeyInput();    
        }

        if (remainAmount > 0)
        {
            for (int i = 0; i < friends.Count; ++i)
            {
                if (remainAmount <= 0)
                    break;
                else
                {
                    nowHealAmount = friends[i].maxHp - friends[i].hp > remainAmount
                        ? remainAmount : remainAmount - (friends[i].maxHp - friends[i].hp);
                    friends[i].Heal(nowHealAmount);
                    remainAmount -= nowHealAmount;
                }
            }
        }
        
        inventory.UsePotion(potion);
    }
}

public static class PlayerEvent
{
    public static Action<int> levelUp;
}

public enum Job
{
    None,
    Trainer = 1,
    Artist,
    Breeder,
    Doctor,
}