
public static class Print
{
    public static string playerName = "";

    // 현재 가능한 행동 목록 출력
    public static void AbleInputMenu(List<InputAction> inputActions, bool clear = false)
    {
        if (clear)
            Console.Clear();   
        
        string ableActions = "| ";
        
        Console.WriteLine();
        Console.WriteLine("----------------------------------------");
        Console.WriteLine("행동을 선택해 주세요.");
        // 많아도 1~0까지만 쓸거야 너무 커지지만 마
        for (int i = 0; i < inputActions.Count; i++)
        {
            ableActions = ableActions + (i + 1).ToString() + "." + GetAbleActionString(inputActions[i]) + " | ";
        }

        Console.WriteLine(ableActions);
        Console.WriteLine("----------------------------------------");
        Console.WriteLine();
    }

    public static void AbleInputMenu(string[] inputActions, bool clear = false)
    {
        string ableActions = "| ";
        
        if (clear)
            Console.Clear();   
        Console.WriteLine();
        Console.WriteLine("----------------------------------------");
        for (int i = 0; i < inputActions.Length ; i++)
        {
            ableActions = ableActions + (i + 1).ToString() + ". " +inputActions[i] + " | ";
        }
        Console.WriteLine(ableActions);
        Console.WriteLine("----------------------------------------");
        Console.WriteLine();
    }
    
    
    // 그냥 아이템 리스트만 보여주는 거
    // 필요할 때가 있겠지...
    public static void ItemList(List<Item> itemList)
    {
        Console.Clear();

        if (itemList.Count == 0)
        {
            Console.WriteLine("가진 아이템이 없습니다.");
        }
        else
        {
            Console.WriteLine("[아이템 목록]");
            for (int i = 0; i < itemList.Count; i++)
            {
                string itemInfo =  $"({i+1}) " + itemList[i].name.PadRight(5) + "|".PadRight(5);
                itemInfo += itemList[i].GetViewingInfo().PadRight(5) + "|".PadLeft(5);
                itemInfo += " " + itemList[i].infoMsg;
                
                Console.WriteLine($"{itemInfo}");
                
            }
        }
    }
    
    // 장비된 아이템 보여주는 거
    public static void ItemListWithEquipment(Player player)
    {
        Console.Clear();

        if (player.inventory.Count == 0)
        {
            Console.WriteLine("가진 아이템이 없습니다.");
        }
        else
        {
            Console.WriteLine("[아이템 목록]");
            for (int i = 0; i < player.inventory.Count; i++)
            {
                string itemInfo =  $"({i+1}) " + player.inventory[i].name;

                if (player.inventory[i] == player.equippedArmor || player.inventory[i] == player.equippedWeapon)
                    itemInfo += "[E]".PadRight(5);
                
                itemInfo+= "|".PadRight(5);
                itemInfo += player.inventory[i].GetViewingInfo().PadRight(5) + "|".PadLeft(5);
                itemInfo += " " + player.inventory[i].infoMsg;
                
                Console.WriteLine($"{itemInfo}");
                
            }
        }
    }
    
    // 선택 불가능한 숫자 입력
    public static void WrongNumKey(int maxNum)
    {
        string wrongString = "";
        if (maxNum == 1)
        {
            wrongString += "1번을 입력해 주세요.";
        }
        else
        {
            wrongString += $"1~{maxNum}번을 입력해 주세요.";
        }
        
        Console.WriteLine($"\n{wrongString}" );
    }
    
    // 숫자키가 입력되지 않았을 경우
    public static void WrongKey()
    {   
        Console.Write("\n잘못 입력하였습니다.");
        ColorText("\n숫자 키",ConsoleColor.Red);
        Console.Write("를 입력해 주세요.\n");
    }
    
    
    // InputAction 의 프린트 이름
    public static string GetAbleActionString(InputAction inputAction)
    {
        switch (inputAction)
        {
            case  InputAction.ExitGame:
                return "🔌게임 종료";
            
            case InputAction.Load:
                return "🔖이어서...";
            
            case InputAction.NewGame:
                return "🎮새 게임";
            
            case InputAction.Save:
                return "💾저장";
            
            case InputAction.ShowPlayerInfo:
                return "🧑내 정보";
            
            case InputAction.ShowInventory:
                return "🎒인벤토리";
            
            case InputAction.PrevAction:
                return "⬅️이전으로";
            
            case InputAction.Attack:
                return "⚔️공격";
            
            case InputAction.Deffence:
                return "🛡️방어";
            
            case InputAction.Patting:
                return "🥹쓰담쓰담";
            
            case InputAction.Run:
                return "🏃도망";
            
            case InputAction.Equip:
                return "👕장비";
            
            default:
                return "";
        }
    }

    public static void EquipInput()
    {
        Console.WriteLine();
        Console.WriteLine("------------------------------");
        Console.WriteLine("장비 및 장비 해제 할 아이템 번호를 입력하고 Enter를 입력해 주세요.");
        Console.WriteLine("0.뒤로가기");
        Console.WriteLine("------------------------------");
    }

    public static void Equip(string equipment, bool isEquip=true)
    {
        if(isEquip == true)
            Console.WriteLine($"{equipment} 을(를) 장착했습니다.");
        else
            
            Console.WriteLine($"{equipment} 을(를) 해제했습니다.");    
    }
    
    /// <summary>
    /// 줄바꿈을 하지 않으니 필요 시 출력 문자 내 \n 먼저 입력 필요 
    /// </summary>
    /// <param name="lineBreak">출력 후 줄바꿈 할 건지. 기본 false</param>
    public static void ColorText(string text, ConsoleColor color,bool lineBreak=false)
    {
        Console.ForegroundColor = color;
        Console.Write(text);
        Console.ResetColor();

        if (lineBreak)
            Console.WriteLine();
    }

    public static void Title()
    {
        Console.Clear();
        Console.WriteLine("========================================");
        ColorText("    ⭐     🥰You with TextMon😘   ⭐           ", ConsoleColor.Yellow);
        Console.WriteLine("\n========================================");
    }

    public static void TextData(string text, bool clear = true)
    {
        if(clear)
            Console.Clear();

        // 플레이어 이름 들어가야 하는 부분이면 교체
        text = text.Replace("#", playerName);
        string[] splitText = text.Split(new char[] { '[', ']' });
        
        
        if(splitText.Length == 1)
            Console.WriteLine(text);
        else
        {
            switch (splitText[1])
            {
                case "g":
                    ColorText(splitText[2], ConsoleColor.DarkGray,true);
                    break;
                
            }
        }
    }

    public static void TextData(string text, string name, bool clear = true)
    {
        if(clear)
            Console.Clear();
        
        Console.WriteLine($"[{name}]");
        TextData(text,false);   // 이미 지웠으니까 내용만 넘겨줘
    }

    public static void EnterKeyInput()
    {
        Console.WriteLine();
        ColorText("> Enter", ConsoleColor.DarkGray,true);
    }

}