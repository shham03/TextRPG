using TextRPG.Scripts;

[Serializable]
public class Character
{
    public string name { get; set; }
    public int atk { get; set; }
    public int def { get; set; }
    public int hp { get; set; } //현재 체력, max 체력 필요할 것 같아. 전투 들어가면 그 때 생각하자~
    public int stamina { get; set; }
    public int exp { get; set; }

    public int fp { get; set; } // friendly point~


    // 플레이어면 골드, 몬스터면 전리품골드, NPC면 소지골드 등...
    public int gold;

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
        exp = 0;
    }

    public Character(string _name, int _atk = 10, int _def = 5, int _hp = 100, int _exp = 0, int _stamina = 20)
    {
        this.name = _name;
        this.atk = _atk;
        this.def = _def;
        this.hp = _hp;
        this.stamina = _stamina;
        this.exp = _exp;
    }


    public virtual void ShowInfo(bool isClear=true)
    {
        Print.ChatracterShowInfo(this, isClear);
    }
}