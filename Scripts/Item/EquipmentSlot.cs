[Serializable]
public class EquipmentSlot
{
    // 타입별 equip, ref 참조전달 사용 시 필요해서 내부용 필드 추가 
    // + Guid 만 들고 있는 방식으로 바꿀 수 있음...
    private Equipment _weapon;
    private Equipment _armor;
    private Equipment _helmet;
    private Equipment _glove;
    private Equipment _shoes;
    private Equipment _ring;
    private Equipment _necklace;

    
    private string weaponId; 

    public Equipment weapon
    {
        get => _weapon;
        private set => _weapon = value;
    }

    public Equipment armor
    {
        get => _armor;
        private set => _armor = value;
    }

    public Equipment helmet
    {
        get => _helmet;
        private set => _helmet = value;
    }

    public Equipment glove
    {
        get => _glove;
        private set => _glove = value;
    }

    public Equipment shoes
    {
        get => _shoes;
        private set => _shoes = value;
    }

    // 그만 늘려! 왼, 오 나누는 건 언젠간 해봐 
    public Equipment ring
    {
        get => _ring;
        private set => _ring = value;
    }

    public Equipment necklace
    {
        get => _necklace;
        private set => _necklace = value;
    }


    public bool Equip(Equipment item)
    {
        switch (item)
        {
            case Weapon i:
                return EquipToggle(ref _weapon, i);

            case Armor i:
                return EquipToggle(ref _armor, i);

            case Helmet i:
                return EquipToggle(ref _helmet, i);

            case Glove i:
                return EquipToggle(ref _glove, i);

            case Shoes i:
                return EquipToggle(ref _shoes, i);

            case Ring i:
                return EquipToggle(ref _ring, i);

            case Necklace i:
                return EquipToggle(ref _necklace, i);
        }

        return false;
    }

    bool EquipToggle(ref Equipment slot, Item item)
    {
        if (slot == item)
        {
            slot = null;
            return false;
        }
        else
        {
            slot = item as Equipment;
            return true;
        }
    }

    public bool EquipCheck(Item item)
    {
        if (weapon == item)
            return true;
        else if (armor == item)
            return true;
        else if (helmet == item)
            return true;
        else if (glove == item)
            return true;
        else if (shoes == item)
            return true;
        else if (ring == item)
            return true;
        else if (necklace == item)
            return true;
        return false;
    }

    public int GetEquipAtk()
    {
        int atk                   = 0;
        if (weapon != null) atk   += weapon.atk;
        if (armor != null) atk    += armor.atk;
        if (helmet != null) atk   += helmet.atk;
        if (glove != null) atk    += glove.atk;
        if (shoes != null) atk    += shoes.atk;
        if (ring != null) atk     += ring.atk;
        if (necklace != null) atk += necklace.atk;
        return atk;
    }

    public int GetEquipDef()
    {
        int def                   = 0;
        if (weapon != null) def   += weapon.def;
        if (armor != null) def    += armor.def;
        if (helmet != null) def   += helmet.def;
        if (glove != null) def    += glove.def;
        if (shoes != null) def    += shoes.def;
        if (ring != null) def     += ring.def;
        if (necklace != null) def += necklace.def;
        return def;
    }

    public int GetEquipSpeed()
    {
        int speed                   = 0;
        if (weapon != null) speed   += weapon.speed;
        if (armor != null) speed    += armor.speed;
        if (helmet != null) speed   += helmet.speed;
        if (glove != null) speed    += glove.speed;
        if (shoes != null) speed    += shoes.speed;
        if (ring != null) speed     += ring.speed;
        if (necklace != null) speed += necklace.speed;
        return speed;
    }

    public float GetEquipFp()
    {
        float fp                 = 0;
        if (weapon != null) fp   += weapon.fp;
        if (armor != null) fp    += armor.fp;
        if (helmet != null) fp   += helmet.fp;
        if (glove != null) fp    += glove.fp;
        if (shoes != null) fp    += shoes.fp;
        if (ring != null) fp     += ring.fp;
        if (necklace != null) fp += necklace.fp;
        return fp;
    }

    public int GetEquipFriendlyAbility()
    {
        int friendlyAbility = 0;

        if (weapon != null) friendlyAbility   += weapon.friendlyAbility;
        if (armor != null) friendlyAbility    += armor.friendlyAbility;
        if (helmet != null) friendlyAbility   += helmet.friendlyAbility;
        if (glove != null) friendlyAbility    += glove.friendlyAbility;
        if (shoes != null) friendlyAbility    += shoes.friendlyAbility;
        if (ring != null) friendlyAbility     += ring.friendlyAbility;
        if (necklace != null) friendlyAbility += necklace.friendlyAbility;
        return friendlyAbility;
    }
}