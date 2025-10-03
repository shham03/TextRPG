using Newtonsoft.Json;

[Serializable]
public class Character
{
    public string name { get; protected set; }
    public int atk { get; protected set; }
    public int def { get; protected set; }
    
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
    public Equipment equip;

    // 밑에 애들 위로 합쳐야함
    public Item equipWeapon;
    public Item equipArmor;


    public Character()
    {
        name = "";
        atk = 10;
        def = 5;
        
        hp = 100;
        maxHp = 100;
        
        stamina = 20;
        maxStamina = 20;

        fp = 20.0f;
        
        exp = 0;
    }

    public Character(string _name, int _atk = 10, int _def = 5, int _hp = 100, int _exp = 0, int _stamina = 20)
    {
        name = _name;
        atk = _atk;
        def = _def;
        
        hp = _hp;
        stamina = _stamina;
        maxHp = _hp;
        maxStamina = _stamina;
        
        exp = _exp;
    }


    public virtual void ShowInfo(bool isClear=true)
    {
        Print.ChatracterShowInfo(this, isClear);
    }

    public void AddGold(int _gold)
    {
        gold = (gold += _gold) < 0 ? 0 : gold;
    }

    public void AddStamina(int _stamina)
    {
        stamina = int.Clamp(stamina += _stamina,0,maxStamina); 
    }

    public void Rest()
    {
        stamina = maxStamina;
    }
    
}