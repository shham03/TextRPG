// player 가 하는 action 제어 class

public static class Act
{
    public static int GetInputKey()
    {
        // 키 받기
        int inputKeyNum = -1;

        while (inputKeyNum <= -1)
        {
            ConsoleKey inputKey= Console.ReadKey().Key;
            string inputKeyString = inputKey.ToString().Remove(0, 1); // D 빼기   // 이러면 펑션키들도 될것같은디... 

            // 키 확인
            if (int.TryParse(inputKeyString, out inputKeyNum))
            {
                break;
            }
            PrintWrongKey();
            
        }
        return inputKeyNum;
    }

    public static int GetInputKeyWithEnter()
    {
        int inputKeyNum = 0;

        while (inputKeyNum <= 0)
        {
            string inputKey = Console.ReadLine();
            
            if (int.TryParse(inputKey, out inputKeyNum))
            {
                break;
            }
        }
        return inputKeyNum;
    }
    public static InputAction SelectBasicAction(GameState gameState)
    {
        InputAction action = InputAction.None;

        do
        {
            // 현재 가능한 행동들
            List<InputAction> ableActions = GetAbleInputMenu(gameState);
            PrintAbleInputMenu(ableActions);
            
            // 키 받기
            int inputKeyNum = GetInputKey();

            // 선택할 수 있는 키 확인
            if (inputKeyNum > ableActions.Count || inputKeyNum < 1)
            {
                PrintWrongNumKey(ableActions.Count);
                continue;
            }
            
            action = ableActions[inputKeyNum - 1];
            
            
        } while (action == InputAction.None);

        return action;
    }

    public static int SelectEquipmentItem(Player player)
    {
        // 장비할 수 있는 템만 보이는 걸로 함수 나누기
        int inputKey = -1;
        do
        {
            PrintItemListWithEquipment(player);
            
            Console.WriteLine("------------------------------");
            Console.WriteLine("장비 및 장비 해제 할 아이템 번호를 입력하고 Enter를 입력해 주세요.");
            Console.WriteLine("0.뒤로가기");
            Console.WriteLine("------------------------------");
            
            inputKey = GetInputKeyWithEnter();

            if (inputKey == 0)
                break;
            
            if (inputKey > player.items.Count || inputKey < 1)
            {
                PrintWrongNumKey(player.items.Count);
            }
            else
            {
               // 장비 번호 잘 눌렀을 때
               bool isEquip = player.Equip(player.items[inputKey - 1]);

               Console.Clear();
               if (isEquip)
               {
                   Console.WriteLine($"{player.items[inputKey - 1].name} 을(를) 장착했습니다.");    
               }
               else
               {
                   Console.WriteLine($"{player.items[inputKey - 1].name} 을(를) 해제했습니다.");    
               }
               
            }

        } while (true);
        
        return inputKey;
    }
    
    
    // 프린트만 하는 클래스도 분리하기
    public static void PrintAbleInputMenu(List<InputAction> inputActions, bool clear = false)
    {
        string ableActions = "| ";
        
        Console.WriteLine("------------------------------");
        Console.WriteLine("행동을 선택해 주세요.");
        // 많아도 1~0까지만 쓸거야 너무 커지지만 마
        for (int i = 0; i < inputActions.Count; i++)
        {
            ableActions = ableActions + (i + 1).ToString() + "." + GetAbleActionString(inputActions[i]) + " | ";
        }

        if (clear)
            Console.Clear();   
        Console.WriteLine(ableActions);
        Console.WriteLine("------------------------------");
    }
    
    // 그냥 아이템 리스트만 보여주는 거
    public static void PrintItemList(List<Item> itemList)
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
    public static void PrintItemListWithEquipment(Player player)
    {
        Console.Clear();

        if (player.items.Count == 0)
        {
            Console.WriteLine("가진 아이템이 없습니다.");
        }
        else
        {
            Console.WriteLine("[아이템 목록]");
            for (int i = 0; i < player.items.Count; i++)
            {
                string itemInfo =  $"({i+1}) " + player.items[i].name;

                if (player.items[i] == player.equippedArmor || player.items[i] == player.equippedWeapon)
                    itemInfo += "[E]".PadRight(5);
                
                itemInfo+= "|".PadRight(5);
                itemInfo += player.items[i].GetViewingInfo().PadRight(5) + "|".PadLeft(5);
                itemInfo += " " + player.items[i].infoMsg;
                
                Console.WriteLine($"{itemInfo}");
                
            }
        }
    }
    
    public static List<InputAction> GetAbleInputMenu(GameState nowState)
    {   
        List<InputAction> ableInput = new List<InputAction>();
        switch (nowState)
        {
            case GameState.None:
                ableInput.Add(InputAction.ShowPlayerInfo);
                ableInput.Add(InputAction.ShowInventory);
                break;
            
            case GameState.Inventory:
                ableInput.Add(InputAction.PrevAction);
                ableInput.Add(InputAction.Equip);
                
                break;
            case GameState.PlayerInfo:
                ableInput.Add(InputAction.PrevAction);
                break;
            
            case GameState.Encounter:
                ableInput.Add(InputAction.Attack);
                ableInput.Add(InputAction.Deffence);
                ableInput.Add(InputAction.Patting);
                //ableInput.Add(InputAction.ShowInventory);
                ableInput.Add(InputAction.Run);
                break;
        }
        
        return ableInput;
    }
    
    public static string GetAbleActionString(InputAction inputAction)
    {
        switch (inputAction)
        {
            case  InputAction.ExitGame:
                return "게임 종료";
            
            case InputAction.ShowPlayerInfo:
                return "내 정보";
            
            case InputAction.ShowInventory:
                return "인벤토리";
            
            case InputAction.PrevAction:
                return "이전으로";
            
            case InputAction.Attack:
                return "공격";
            
            case InputAction.Deffence:
                return "방어";
            
            case InputAction.Patting:
                return "쓰담쓰담";
            
            case InputAction.Run:
                return "도망";
            
            case InputAction.Equip:
                return "장비";
            
            default:
                return "";
        }
    }

    public static void PrintWrongNumKey(int maxNum)
    {
        string wrongString = "잘못 입력하였습니다.";
        if (maxNum == 1)
        {
            wrongString += "1번을 입력해 주세요.";
        }
        else
        {
            wrongString += $" 1~{maxNum}번을 입력해 주세요.";
        }
        
        Console.WriteLine($"\n{wrongString}" );
    }

    public static void PrintWrongKey()
    {
        Console.WriteLine("숫자 키를 입력해 주세요.");
    }
    
}

public enum InputAction
{
    ExitGame = 0,
    ShowPlayerInfo,
    ShowInventory,
    PrevAction,
    Attack,
    Deffence,
    Patting,    // 몬스터 쓰담쓰담 
    Run, 
    Equip,
    SelectPlace,
    None,
}

// FSM (finite state machine) 까지 하면 과할까,,,?
public enum GameState
{
    None=0, // 최상위 상황
    PlayerInfo,
    Inventory,
    Equip,
    Encounter,
    
    
}