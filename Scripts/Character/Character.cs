using Newtonsoft.Json;
public static class CharacterStat
{
    public const int defaultAtk = 10;
    public const int defaultDef = 5;
    public const int defaultMaxHp = 50;
    public const int defaultMaxStamina = 20;
    public const int defaultSpeed = 10;
    public const float defaultFp = 20.0f;
    public const int defaultFriendlyAbility = 10;
}

[Serializable]
public class Character
{
    public string name { get; protected set; }
    public int atk { get; protected set; }
    public int def { get; protected set; }
    
    public int speed { get; protected set; }
    
    public int maxHp { get; protected set; }
    public int hp { get; protected set; } //현재 체력, max 체력 필요할 것 같아. 전투 들어가면 그 때 생각하자~
    
    public int maxStamina { get; protected set; }
    public int stamina { get; protected set; }
    
    public int level { get; protected set; }
    public int exp { get; protected set; }

    public float fp { get; protected set; } // friendly probability~


    // 플레이어면 골드, 몬스터면 전리품골드, NPC면 소지골드 등...
     public int gold { get; protected set; }

    // 캐릭터 장비
    public Equipment equip { get; protected set; }

    // 밑에 애들 위로 합쳐야함
    public Weapon equipWeapon;
    public Armor equipArmor;


    public Character()
    {
    }

    public Character(string _name)
    {
        name = _name;
        
        level = 1;
        atk = CharacterStat.defaultAtk;
        def = CharacterStat.defaultDef;

        speed = CharacterStat.defaultSpeed;
        
        maxHp = hp = CharacterStat.defaultMaxHp;
        maxStamina = stamina = CharacterStat.defaultMaxStamina;
        
        exp = 0;
    }


    public virtual void ShowInfo(bool isClear=true)
    {
        Print.CharacterShowInfo(this, isClear);
    }

    public virtual void ShowInfoInEncounter()
    {
        Print.CharacterShowInfo(this, true);
    }

    public void AddGold(int _gold)
    {
        gold = (gold += _gold) < 0 ? 0 : gold;
    }

    public bool AddExp(int _exp)
    {
        exp += _exp;

        int requireExp = level * 10;
        
        if(exp < requireExp)
            return false;
        else
        {
            while (exp>requireExp)
            {
                exp -= requireExp;
                level++;
                requireExp =  level * 10;

            }
            SetLevelupStat();
            return true;
        }
    }

    void SetLevelupStat()
    {
        atk = CharacterStat.defaultAtk + (int)(level * 0.2f);
        def =  CharacterStat.defaultDef + (int)(level * 0.2f);
        
        maxHp = CharacterStat.defaultMaxHp + (level * 5);
        hp = maxHp;
        
        speed = CharacterStat.defaultSpeed + (level - 1);
        
        maxStamina = CharacterStat.defaultMaxStamina + (level-1);
        stamina = maxStamina;
    }

    public void AddStamina(int _stamina)
    {
        stamina = int.Clamp(stamina += _stamina,0,maxStamina); 
    }

    public void Rest()
    {
        hp = maxHp;
        stamina = maxStamina;
    }
    
    public void Damage(int dmg)
    {
        hp = (hp -= dmg) < 0 ? 0 : hp;
    }

    public void Heal(int heal)
    {
        hp = (hp += heal) > maxHp ? maxHp : hp;
    }

    public bool isDead()
    {
        if (hp <= 0)
            return true;
        return false;
    }

    public virtual void Dead()
    {
        
    }
    
    // 내공격력 - 상대 방어력 만큼 데미지
    public int Attack(Character target, bool isDefence = false, bool isCareless = false)
    {
        int dmg = atk - (isDefence ? target.def * 2 : target.def);
        dmg = isCareless ? (int)(target.def * 1.5f) : dmg;
        dmg = int.Clamp(dmg, 0, dmg);
        
        target.Damage(dmg);
        
        return dmg;
    }
    
}
