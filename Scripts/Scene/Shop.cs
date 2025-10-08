[Serializable]
public class Shop
{
    public List<Item> items        { get; private set; }
    
    private List<Type> typeOrder = new()
    {
        typeof(Potion),typeof(Weapon), typeof(Armor), typeof(Helmet), typeof(Glove), typeof(Shoes), typeof(Ring), typeof(Necklace)
    };
    
    public void Init()
    {
        items = new List<Item>();
        items.Add(ItemList.NewPotion(0));
        items.Add(ItemList.NewArmor(1));
        items.Add(ItemList.NewWeapon(1));
        items.Add(ItemList.NewHelmet(0));
        items.Add(ItemList.NewGloves(0));
        items.Add(ItemList.NewShoes(0));
        items.Add(ItemList.NewRing(0));
        items.Add(ItemList.NewNecklace(0));
    }

    public void InteractionBuyMode(Game game)
    {
        int    inputKey = -1;
        Player player   = game.player;
        
        var shopDialogue = TextData.NpcTable.shop;
        var shopNpcName  = TextData.NpcTable.npcName["Town"]["Shop"];
        
        while (true)
        {
            Console.Clear();

            Print.ShopItemList(items, true);
            Print.ColorText("내 골드 : @", player.gold.ToString(), ConsoleColor.Yellow,false);
            Print.InputEnterNumber("구매할 아이템의 번호를 입력하고 Enter를 입력해 주세요.");

            inputKey = InputAct.GetInputKeyWithEnter();

            if (inputKey == 0)
                break;

            if (inputKey <= items.Count && inputKey >= 1)
            {
                if (items[inputKey - 1].price <= player.gold)
                {
                    Print.OutputRandomDialogueOnce(shopNpcName,shopDialogue[shopNpcName]["Buy"]);
                    InputAct.EnterKeyInput();
                    
                    player.inventory.AddItem(items[inputKey - 1]);
                    player.AddGold(-items[inputKey - 1].price);
                    Print.ColorText("@(를)을 구매했습니다.", items[inputKey - 1].name, ConsoleColor.Cyan);
                    InputAct.EnterKeyInput();
                    
                    // 포션은 계속 팔아
                    if(items[inputKey-1] is Potion == false)
                        items.Remove(items[inputKey - 1]);
                }
                else
                {
                    Print.OutputDialogue(shopNpcName,Util.RandomPick(shopDialogue[shopNpcName]["FailBuying"]),
                        items[inputKey - 1].price);
                    InputAct.EnterKeyInput();
                    Print.ColorText("현재 골드 : @", player.gold.ToString(), ConsoleColor.DarkRed, false);
                    InputAct.EnterKeyInput();
                }
            }
            else
            {
                Print.WrongNumKey(items.Count);
            }
        }
    }

    public void InteractionSellMode(Game game)
    {
        int    inputKey = -1;
        Player player   = game.player;
        
        var shopDialogue = TextData.NpcTable.shop;
        var shopNpcName  = TextData.NpcTable.npcName["Town"]["Shop"];

        while (true)
        {
            Console.Clear();
            
            List<Item> playerItems = player.inventory.items;
            
            Print.ShopItemList(playerItems, false);
            Print.ColorText("내 골드 : @", player.gold.ToString(), ConsoleColor.Yellow,false);
            Print.InputEnterNumber("판매할 아이템의 번호를 입력하고 Enter를 입력해 주세요.");

            inputKey = InputAct.GetInputKeyWithEnter();

            if (inputKey == 0)
                break;
            
            if (inputKey <= playerItems.Count && inputKey >= 1)
            {
                Print.OutputRandomDialogueOnce(shopNpcName,shopDialogue[shopNpcName]["Sell"]);
                InputAct.EnterKeyInput();
                    
                Print.ColorText("@(를)을 판매했습니다.", playerItems[inputKey - 1].name, ConsoleColor.DarkCyan);
                InputAct.EnterKeyInput();
               
                player.AddGold((int)(playerItems[inputKey - 1].price * 0.85f));
            
                if(playerItems[inputKey - 1] is Potion == false)
                    items.Add(playerItems[inputKey - 1]);
                
                player.Unequip(playerItems[inputKey - 1].id);
                playerItems.Remove(playerItems[inputKey - 1]);
            }
            else
            {
                Print.WrongNumKey(playerItems.Count);
            }
        }
    }

    public void UpdateShop(int playerLevel)
    {
        // Print.WriteLine("상점업데이트 테스트");
        // InputAct.EnterKeyInput();

        // items.Add(ItemList.NewPotion(0));
        // items.Add(ItemList.NewArmor(1));
        // items.Add(ItemList.NewWeapon(1));
        // items.Add(ItemList.NewHelmet(0));
        // items.Add(ItemList.NewGloves(0));
        // items.Add(ItemList.NewShoes(0));
        // items.Add(ItemList.NewRing(0));
        // items.Add(ItemList.NewNecklace(0));

        if (playerLevel == 3)
        {
            items.Add(ItemList.NewPotion(1));
            items.Add(ItemList.NewHelmet(1));
            items.Add(ItemList.NewGloves(1));
            items.Add(ItemList.NewShoes(1));
            items.Add(ItemList.NewRing(1));
            items.Add(ItemList.NewNecklace(1));
        }
        else if (playerLevel == 5)
        {
            items.Add(ItemList.NewPotion(2));
            items.Add(ItemList.NewArmor(2));
            items.Add(ItemList.NewWeapon(2));
            items.Add(ItemList.NewHelmet(2));
            items.Add(ItemList.NewGloves(2));
            items.Add(ItemList.NewShoes(2));
            items.Add(ItemList.NewRing(2));
            items.Add(ItemList.NewNecklace(2));
            
        }
        else if (playerLevel == 10)
        {
            items.Add(ItemList.NewPotion(3));
            items.Add(ItemList.NewArmor(3));
            items.Add(ItemList.NewWeapon(3));
            items.Add(ItemList.NewHelmet(3));
            items.Add(ItemList.NewGloves(3));
            items.Add(ItemList.NewShoes(3));
            items.Add(ItemList.NewRing(3));
            items.Add(ItemList.NewNecklace(3));
        }
        else if (playerLevel == 15)
        {
            items.Add(ItemList.NewPotion(4));
            items.Add(ItemList.NewArmor(4));
            items.Add(ItemList.NewHelmet(4));
            items.Add(ItemList.NewGloves(4));
            items.Add(ItemList.NewShoes(4));
         
        }
        else if (playerLevel == 20)
        {
            items.Add(ItemList.NewWeapon(4));
            items.Add(ItemList.NewRing(4));
            items.Add(ItemList.NewNecklace(4));
        }
        
        items.Sort((a, b) =>
        {
            int aType = typeOrder.IndexOf(a.GetType());
            int bType = typeOrder.IndexOf(b.GetType());
            return bType.CompareTo(aType);
        });
        
        items.Sort();
    }
    
    
}