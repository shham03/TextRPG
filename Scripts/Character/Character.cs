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

    // 호감 성공률 (호감율)
    public float fp { get; protected set; } // friendly probability~
    
    // 호감도 상승치
    public int friendlyAbility {get; protected set;}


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

    public virtual void ShowInfoInEncounter(bool isDungeon = false)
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
            while (exp >= requireExp)
            {
                exp -= requireExp;
                LevelUp();
                requireExp = level * 10;
            }

            return true;
        }
    }

    protected virtual void LevelUp()
    {
        level += 1;
        
        atk = DefaultSettings.defaultAtk + (int)(level * 0.2f);
        def = DefaultSettings.defaultDef + (int)(level * 0.2f);

        maxHp = DefaultSettings.defaultMaxHp + ((level-1));
        hp    = maxHp;

        speed = DefaultSettings.defaultSpeed + (level - 1);

        maxStamina = DefaultSettings.defaultMaxStamina + (level - 1);
        stamina    = maxStamina;
    }

    public void AddStamina(int _stamina)
    {
        stamina = int.Clamp(stamina += _stamina, 0, maxStamina);
    }

    public virtual void Rest()
    {
        hp      = maxHp;
        stamina = maxStamina;
    }

    public void Damage(int dmg)
    {
        hp = (hp -= dmg) < 0 ? 0 : hp;
    }

    public virtual void Heal(int heal)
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

    public virtual void UsePotion(Potion potion)
    {
        
    }

    // 내공격력 - 상대 방어력 만큼 데미지
    public int Attack(Character target, bool isDefence = false, bool isCareless = false)
    {
        int totalAtk = atk + GetEquipAtk();
        int  targetDef = target.def + target.GetEquipDef();
        
        int dmg = totalAtk - (isDefence ? targetDef * 2 : targetDef);
        dmg = isCareless ? (int)(dmg * 1.2f) : dmg;
        if (dmg < 0) dmg = 0;

        target.Damage(dmg);

        return dmg;
    }

    // 다른 방어력 사용
    public int Attack(Character target, int totalDef, bool isDefence = false, bool isCareless = false)
    {
        int totalAtk  = atk + GetEquipAtk();
        int targetDef = totalDef;
        
        int dmg = totalAtk - (isDefence ? targetDef * 2 : targetDef);
        dmg = isCareless ? (int)(dmg * 1.2f) : dmg;
        if (dmg < 0) dmg = 0;

        target.Damage(dmg);

        return dmg;
    }

    public virtual int AllOutAttack(Character target, bool isDefence = false, bool isCareless = false)
    {
        return 0;
    }

    public int GetEquipAtk()
    {
        List<Equipment> equips = inventory.GetList<Equipment>();
        int equipAtk = 0;
        
        equipAtk += equipSlot.weaponId !="" ? equips.SingleOrDefault(i => i.id == equipSlot.weaponId).atk : 0;
        equipAtk += equipSlot.armorId !="" ?  equips.SingleOrDefault(i => i.id == equipSlot.armorId).atk : 0;
        equipAtk += equipSlot.helmetId !=""? equips.SingleOrDefault(i => i.id == equipSlot.helmetId).atk : 0;
        equipAtk += equipSlot.gloveId !=""? equips.SingleOrDefault(i => i.id == equipSlot.gloveId).atk : 0;
        equipAtk += equipSlot.shoesId !=""? equips.SingleOrDefault(i => i.id == equipSlot.shoesId).atk : 0;
        equipAtk += equipSlot.ringId != ""? equips.SingleOrDefault(i => i.id == equipSlot.ringId).atk : 0;
        equipAtk += equipSlot.necklaceId != ""? equips.SingleOrDefault(i => i.id == equipSlot.necklaceId).atk : 0;
        
        return equipAtk;
    }

    public int GetEquipDef()
    {
        List<Equipment> equips   = inventory.GetList<Equipment>();
        int             equipDef = 0;
        
        equipDef += equipSlot.weaponId !="" ? equips.SingleOrDefault(i => i.id == equipSlot.weaponId).def : 0;
        equipDef += equipSlot.armorId !="" ?  equips.SingleOrDefault(i => i.id == equipSlot.armorId).def : 0;
        equipDef += equipSlot.helmetId !=""? equips.SingleOrDefault(i => i.id == equipSlot.helmetId).def : 0;
        equipDef += equipSlot.gloveId !=""? equips.SingleOrDefault(i => i.id == equipSlot.gloveId).def : 0;
        equipDef += equipSlot.shoesId !=""? equips.SingleOrDefault(i => i.id == equipSlot.shoesId).def : 0;
        equipDef += equipSlot.ringId != ""? equips.SingleOrDefault(i => i.id == equipSlot.ringId).def : 0;
        equipDef += equipSlot.necklaceId != ""? equips.SingleOrDefault(i => i.id == equipSlot.necklaceId).def : 0;
        return equipDef;
    }

    public int GetEquipSpeed()
    {
        List<Equipment> equips   = inventory.GetList<Equipment>();
        int             equipSpeed = 0;
        
        equipSpeed += equipSlot.weaponId !="" ? equips.SingleOrDefault(i => i.id == equipSlot.weaponId).speed : 0;
        equipSpeed += equipSlot.armorId !="" ?  equips.SingleOrDefault(i => i.id == equipSlot.armorId).speed : 0;
        equipSpeed += equipSlot.helmetId !=""? equips.SingleOrDefault(i => i.id == equipSlot.helmetId).speed : 0;
        equipSpeed += equipSlot.gloveId !=""? equips.SingleOrDefault(i => i.id == equipSlot.gloveId).speed : 0;
        equipSpeed += equipSlot.shoesId !=""? equips.SingleOrDefault(i => i.id == equipSlot.shoesId).speed : 0;
        equipSpeed += equipSlot.ringId != ""? equips.SingleOrDefault(i => i.id == equipSlot.ringId).speed : 0;
        equipSpeed += equipSlot.necklaceId != ""? equips.SingleOrDefault(i => i.id == equipSlot.necklaceId).speed : 0;
        return equipSpeed;
    }

    public float GetEquipFp()
    {
        List<Equipment> equips   = inventory.GetList<Equipment>();
        float             equipFp = 0;
        
        equipFp += equipSlot.weaponId !="" ? equips.SingleOrDefault(i => i.id == equipSlot.weaponId).fp : 0;
        equipFp += equipSlot.armorId !="" ?  equips.SingleOrDefault(i => i.id == equipSlot.armorId).fp : 0;
        equipFp += equipSlot.helmetId !=""? equips.SingleOrDefault(i => i.id == equipSlot.helmetId).fp : 0;
        equipFp += equipSlot.gloveId !=""? equips.SingleOrDefault(i => i.id == equipSlot.gloveId).fp : 0;
        equipFp += equipSlot.shoesId !=""? equips.SingleOrDefault(i => i.id == equipSlot.shoesId).fp : 0;
        equipFp += equipSlot.ringId != ""? equips.SingleOrDefault(i => i.id == equipSlot.ringId).fp : 0;
        equipFp += equipSlot.necklaceId != ""? equips.SingleOrDefault(i => i.id == equipSlot.necklaceId).fp : 0;
        
        return equipFp;
    }
    
    public int GetEquipFriendlyAbility()
    {
        List<Equipment> equips               = inventory.GetList<Equipment>();
        int             equipFriendlyAbility = 0;
        
        equipFriendlyAbility += equipSlot.weaponId !="" ? equips.SingleOrDefault(i => i.id == equipSlot.weaponId).friendlyAbility : 0;
        equipFriendlyAbility += equipSlot.armorId !="" ?  equips.SingleOrDefault(i => i.id == equipSlot.armorId).friendlyAbility : 0;
        equipFriendlyAbility += equipSlot.helmetId !=""? equips.SingleOrDefault(i => i.id == equipSlot.helmetId).friendlyAbility : 0;
        equipFriendlyAbility += equipSlot.gloveId !=""? equips.SingleOrDefault(i => i.id == equipSlot.gloveId).friendlyAbility : 0;
        equipFriendlyAbility += equipSlot.shoesId !=""? equips.SingleOrDefault(i => i.id == equipSlot.shoesId).friendlyAbility : 0;
        equipFriendlyAbility += equipSlot.ringId != ""? equips.SingleOrDefault(i => i.id == equipSlot.ringId).friendlyAbility : 0;
        equipFriendlyAbility += equipSlot.necklaceId != ""? equips.SingleOrDefault(i => i.id == equipSlot.necklaceId).friendlyAbility : 0;
        
        return equipFriendlyAbility;
    }
    
    

    
}