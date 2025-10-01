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
            Print.WrongKey();
            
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
    public static InputAction SelectBasicAction(EGameState eGameState)
    {
        InputAction action = InputAction.None;

        do
        {
            // 현재 가능한 행동들
            List<InputAction> ableActions = GetAbleInputMenu(eGameState);
            Print.AbleInputMenu(ableActions);
            
            // 키 받기
            int inputKeyNum = GetInputKey();

            // 선택할 수 있는 키 확인
            if (inputKeyNum > ableActions.Count || inputKeyNum < 1)
            {
                Print.WrongNumKey(ableActions.Count);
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
            Print.ItemListWithEquipment(player);
            Print.EquipInput();
      
            inputKey = GetInputKeyWithEnter();

            if (inputKey == 0)
                break;
            
            if (inputKey > player.inventory.Count || inputKey < 1)
            {
                Print.WrongNumKey(player.inventory.Count);
            }
            else
            {
               // 장비 번호 잘 눌렀을 때
               bool isEquip = player.Equip(player.inventory[inputKey - 1]);

               Console.Clear();
               if (isEquip)
               {
                   Print.Equip(player.inventory[inputKey - 1].name,true);
               }
               else
               {
                   Print.Equip(player.inventory[inputKey - 1].name,false);
               }
               
            }

        } while (true);
        
        return inputKey;
    }
    
    
    public static List<InputAction> GetAbleInputMenu(EGameState nowState)
    {   
        List<InputAction> ableInput = new List<InputAction>();
        switch (nowState)
        {
            case EGameState.Title:
                ableInput.Add(InputAction.NewGame);
                ableInput.Add(InputAction.Load);
                break;
            
            case EGameState.None:
                ableInput.Add(InputAction.ShowPlayerInfo);
                ableInput.Add(InputAction.ShowInventory);
                ableInput.Add(InputAction.Save);
                break;
            
            case EGameState.Inventory:
                ableInput.Add(InputAction.PrevAction);
                ableInput.Add(InputAction.Equip);
                
                break;
            case EGameState.PlayerInfo:
                ableInput.Add(InputAction.PrevAction);
                break;
            
            case EGameState.Encounter:
                ableInput.Add(InputAction.Attack);
                ableInput.Add(InputAction.Deffence);
                ableInput.Add(InputAction.Patting);
                ableInput.Add(InputAction.Run);
                break;
        }
        return ableInput;
    }


    public static void EnterKeyInput()
    {
        Print.EnterKeyInput();
        Console.ReadLine();
    }

    
    
}

public enum InputAction
{
    ExitGame = 0,
    NewGame = 1,
    Save,
    Load,
    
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
public enum EGameState
{
    Title,
    SelectLoad, // 캐릭터 만들거나 불러오기
    
    None, // 게임 시작 후 최상위 상황
    PlayerInfo,
    Inventory,
    Equip,
    Encounter,
    
    
    
}