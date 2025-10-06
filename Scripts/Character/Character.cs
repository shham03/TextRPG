using Newtonsoft.Json;

[Serializable]
public class Character
{
    public string name
    {
        get;
        protected set;
    }

    public int atk { get;  protected set; }
    public int def { get; protected set; }

    public int speed { get; protected set; }

    public int maxHp { get; protected set; }
    public int hp    { get; protected set; } //현재 체력, max 체력 필요할 것 같아. 전투 들어가면 그 때 생각하자~

    public int maxStamina { get; protected set; }
    public int stamina    { get; protected set; }

    public int level { get; protected set; }
    public int exp   { get; protected set; }

    public float fp { get; protected set; } // friendly probability~


    // 플레이어면 골드, 몬스터면 전리품골드, NPC면 소지골드 등...
    public int gold { get; protected set; }

    // 캐릭터 장비
    public EquipmentSlot equipSlot { get; protected set; }

    public Inventory inventory { get; protected set; }

    // 밑에 애들 위로 합쳐야함


    public Character()
    {
    }

    public Character(string _name)
    {
        name = _name;

        level = 1;
        atk   = DefaultSettings.defaultAtk;
        def   = DefaultSettings.defaultDef;

        speed = DefaultSettings.defaultSpeed;

        maxHp      = hp      = DefaultSettings.defaultMaxHp;
        maxStamina = stamina = DefaultSettings.defaultMaxStamina;

        exp = 0;
        
        inventory = new Inventory();
        equipSlot = new EquipmentSlot();
    }


    public virtual void ShowInfo(bool isClear = true)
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

        if (exp < requireExp)
            return false;
        else
        {
            while (exp > requireExp)
            {
                exp -= requireExp;
                level++;
                requireExp = level * 10;
            }

            LevelUp();
            return true;
        }
    }

    protected virtual void LevelUp()
    {
        atk = DefaultSettings.defaultAtk + (int)(level * 0.2f);
        def = DefaultSettings.defaultDef + (int)(level * 0.2f);

        maxHp = DefaultSettings.defaultMaxHp + (level * 5);
        hp    = maxHp;

        speed = DefaultSettings.defaultSpeed + (level - 1);

        maxStamina = DefaultSettings.defaultMaxStamina + (level - 1);
        stamina    = maxStamina;
    }

    public void AddStamina(int _stamina)
    {
        stamina = int.Clamp(stamina += _stamina, 0, maxStamina);
    }

    public void Rest()
    {
        hp      = maxHp;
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

    public void MaxHeal()
    {
        hp = maxHp;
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
        int totalAtk = atk + GetEquipAtk();
        int  targetDef = target.def + target.GetEquipDef();
        
        int dmg = totalAtk - (isDefence ? targetDef * 2 : targetDef);
        dmg = isCareless ? (int)(targetDef * 1.5f) : dmg;
        dmg = int.Clamp(dmg, 0, dmg);

        target.Damage(dmg);

        return dmg;
    }

    public int GetEquipAtk()
    {
        List<Equipment> equips = inventory.GetList<Equipment>();
        
        Equipment weapon = equips.SingleOrDefault(i => i.guid == equipSlot.weaponId);
        //Equipment 
        
        return 0;
    }

    public int GetEquipDef()
    {
        return 0;
    }

    public int GetEquipSpeed()
    {
        return 0;
    }

    public float GetEquipFp()
    {
        return 0;
    }

    
}