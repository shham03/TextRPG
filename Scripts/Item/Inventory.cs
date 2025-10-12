[Serializable]
public class Inventory
{
    public List<Item> items { get; private set; }

    private SortType nextSortType;
    public Inventory()
    {
        items = new List<Item>();
    }

    public void AddItem(Item item)
    {
        if (item is Potion == true)
        {
            Item myItem = items.Find(i => i.name == item.name);
            
            if (myItem == null)
            {
                Potion potion    = item as Potion;
                Potion newPotion = new Potion(potion.name, potion.infoMsg, potion.price, potion.amount);
                newPotion.AddCount();
                items.Add(newPotion);
            }
            else
            {
                Potion potion    = myItem as Potion;
                potion.AddCount();
            }
        }
        else
        {
            items.Add(item);
        }
    }

    public void UsePotion(Character character, Item item)
    {
        if (item.Use() == 0)
        {
            RemoveItem(item);
        }
    }

    public void RemoveItem(Item item)
    {
        items.Remove(item);
    }

    public void RemoveItem(int index)
    {
        items.RemoveAt(index);
    }

    public void UsePotion(Potion potion)
    {
        if (potion.Use() == 0)
        {
            RemoveItem(potion);
        }
    }

    public List<T> GetList<T>() where T : Item
    {
        List<T> list = new List<T>();
        for (int i = 0; i < items.Count; i++)
        {
            if(items[i] is T)
                list.Add(items[i] as T);
        }

        return list;
    }
    
    // 타입 정렬 순서
    private List<Type> typeOrder = new()
    {
        typeof(Weapon), typeof(Armor), typeof(Helmet), typeof(Glove), typeof(Shoes), typeof(Ring), typeof(Necklace)
    };
    
    // List Sort 사용 정렬
    public string Sort()
    {
        switch (nextSortType)
        {
            case SortType.Atk:
                items.Sort((a, b) =>
                {
                    int aAtk = a is Equipment equipA ? equipA.atk : 0;
                    int bAtk = b is Equipment equipB ? equipB.atk : 0;
                    return bAtk.CompareTo(aAtk);
                });
                nextSortType = SortType.Def;
                return "공격력 순";
            
            case SortType.Def:
                items.Sort((a, b) =>
                {
                    int aDef = a is Equipment equipA ? equipA.def : 0;
                    int bDef = b is Equipment equipB ? equipB.def : 0;
                    return bDef.CompareTo(aDef);
                });
                nextSortType = SortType.Speed;
                return "방어력 순";
            
            case SortType.Speed:
                items.Sort((a, b) =>
                {
                    int aSpeed = a is Equipment equipA ? equipA.speed : 0;
                    int bSpeed = b is Equipment equipB ? equipB.speed : 0;
                    return bSpeed.CompareTo(aSpeed);
                });
                nextSortType = SortType.Equipment;
                return "속도 순";
            
            case SortType.Equipment:
                items.Sort((a, b) =>
                {
                    int aType = typeOrder.IndexOf(a.GetType());
                    int bType = typeOrder.IndexOf(b.GetType());
                    return bType.CompareTo(aType);
                });
                nextSortType = SortType.Abc;
                return "타입 순";
            
            case SortType.Abc:
                items.Sort((a, b) =>
                {
                    return a.name.CompareTo(b.name);
                });
                nextSortType = SortType.Atk;
                return "가나다 순";
        }

        return "";
    }

    enum SortType
    {
        Atk,
        Def,
        Speed,
        Equipment,
        Abc,
    }
}