using Newtonsoft.Json;

[Serializable]
public class Character
{
    public string name { get; set; }
    public int atk { get; set; }
    public int def { get; set; }
    
    public int maxHp { get; set; }
    public int maxStamina { get; set; }
    public int hp { get; set; } //현재 체력, max 체력 필요할 것 같아. 전투 들어가면 그 때 생각하자~
    public int stamina { get; set; }
    public int exp { get; set; }

    public int fp { get; set; } // friendly point~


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
        stamina = 20;
        maxHp = 100;
        maxStamina = 20;
        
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
        gold += _gold;
    }

    public void AddStamina(int _stamina)
    {
       stamina += _stamina; 
    }
    
}