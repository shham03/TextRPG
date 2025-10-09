[Serializable]
public class EquipmentSlot
{
    private string _weaponId   = "";
    private string _armorId    = "";
    private string _helmetId   = "";
    private string _gloveId    = "";
    private string _shoesId    = "";
    private string _ringId     = "";
    private string _necklaceId = "";

    public string weaponId
    {
        get => _weaponId;
        private set => _weaponId = value;
    }

    public string armorId
    {
        get => _armorId;
        private set => _armorId = value;
    }

    public string helmetId
    {
        get => _helmetId;
        private set => _helmetId = value;
    }

    public string gloveId
    {
        get => _gloveId;
        private set => _gloveId = value;
    }

    public string shoesId
    {
        get => _shoesId;
        private set => _shoesId = value;
    }

    public string ringId
    {
        get => _ringId;
        private set => _ringId = value;
    }

    public string necklaceId
    {
        get => _necklaceId;
        private set => _necklaceId = value;
    }


    public bool Equip(Equipment item)
    {
        switch (item)
        {
            case Weapon i:
                return EquipToggle(ref _weaponId, item.id);

            case Armor i:
                return EquipToggle(ref _armorId, item.id);

            case Helmet i:
                return EquipToggle(ref _helmetId, item.id);
            case Glove i:
                return EquipToggle(ref _gloveId, item.id);

            case Shoes i:
                return EquipToggle(ref _shoesId, item.id);

            case Ring i:
                return EquipToggle(ref _ringId, item.id);

            case Necklace i:
                return EquipToggle(ref _necklaceId, item.id);
        }

        return false;
    }

    public void UnEquip(string id)
    {
        if (id == weaponId)
            weaponId = "";
        else if (id == armorId)
            armorId = "";
        else if (id == helmetId)
            helmetId = "";
        else if (id == gloveId)
            gloveId = "";
        else if (id == shoesId)
            shoesId = "";
        else if (id == ringId)
            ringId = "";
        else if (id == necklaceId)
            necklaceId = "";
    }

    bool EquipToggle(ref string slotId, string equipId)
    {
        if (slotId == equipId)
        {
            slotId = "";
            return false;
        }
        else
        {
            slotId = equipId;
            return true;
        }
    }


    public bool EquipCheck(string id)
    {
        if (weaponId == id)
            return true;
        else if (armorId == id)
            return true;
        else if (helmetId == id)
            return true;
        else if (gloveId == id)
            return true;
        else if (shoesId == id)
            return true;
        else if (ringId == id)
            return true;
        else if (necklaceId == id)
            return true;
        return false;
    }
    //
    // public int GetEquipAtk()
    // {
    //     int atk                   = 0;
    //     if (weapon != null) atk   += weapon.atk;
    //     if (armor != null) atk    += armor.atk;
    //     if (helmet != null) atk   += helmet.atk;
    //     if (glove != null) atk    += glove.atk;
    //     if (shoes != null) atk    += shoes.atk;
    //     if (ring != null) atk     += ring.atk;
    //     if (necklace != null) atk += necklace.atk;
    //     return atk;
    // }
    //
    // public int GetEquipDef()
    // {
    //     int def                   = 0;
    //     if (weapon != null) def   += weapon.def;
    //     if (armor != null) def    += armor.def;
    //     if (helmet != null) def   += helmet.def;
    //     if (glove != null) def    += glove.def;
    //     if (shoes != null) def    += shoes.def;
    //     if (ring != null) def     += ring.def;
    //     if (necklace != null) def += necklace.def;
    //     return def;
    // }
    //
    // public int GetEquipSpeed()
    // {
    //     int speed                   = 0;
    //     if (weapon != null) speed   += weapon.speed;
    //     if (armor != null) speed    += armor.speed;
    //     if (helmet != null) speed   += helmet.speed;
    //     if (glove != null) speed    += glove.speed;
    //     if (shoes != null) speed    += shoes.speed;
    //     if (ring != null) speed     += ring.speed;
    //     if (necklace != null) speed += necklace.speed;
    //     return speed;
    // }
    //
    // public float GetEquipFp()
    // {
    //     float fp                 = 0;
    //     if (weapon != null) fp   += weapon.fp;
    //     if (armor != null) fp    += armor.fp;
    //     if (helmet != null) fp   += helmet.fp;
    //     if (glove != null) fp    += glove.fp;
    //     if (shoes != null) fp    += shoes.fp;
    //     if (ring != null) fp     += ring.fp;
    //     if (necklace != null) fp += necklace.fp;
    //     return fp;
    // }
    //
    // public int GetEquipFriendlyAbility()
    // {
    //     int friendlyAbility = 0;
    //
    //     if (weapon != null) friendlyAbility   += weapon.friendlyAbility;
    //     if (armor != null) friendlyAbility    += armor.friendlyAbility;
    //     if (helmet != null) friendlyAbility   += helmet.friendlyAbility;
    //     if (glove != null) friendlyAbility    += glove.friendlyAbility;
    //     if (shoes != null) friendlyAbility    += shoes.friendlyAbility;
    //     if (ring != null) friendlyAbility     += ring.friendlyAbility;
    //     if (necklace != null) friendlyAbility += necklace.friendlyAbility;
    //     return friendlyAbility;
    // }
}