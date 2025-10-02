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
    public static InputAction InputAction(GameScene gameScene)
    {
        InputAction action = global::InputAction.None;

        do
        {
            // 현재 가능한 행동들
            List<InputAction> ableActions = GetAbleInputMenu(gameScene);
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
            
            
        } while (action == global::InputAction.None);

        return action;
    }

    
    
    public static List<InputAction> GetAbleInputMenu(GameScene nowScene)
    {   
        List<InputAction> ableInput = new List<InputAction>();
        switch (nowScene)
        {
            case GameScene.Title:
                ableInput.Add(global::InputAction.NewGame);
                ableInput.Add(global::InputAction.Load);
                break;
            
            case GameScene.Base:
                ableInput.Add(global::InputAction.ShowPlayerInfo);
                ableInput.Add(global::InputAction.ShowInventory);
                ableInput.Add(global::InputAction.SelectPlace);
                ableInput.Add(global::InputAction.Training);
                ableInput.Add(global::InputAction.Save);
                break;
            
            case GameScene.Inventory:
                ableInput.Add(global::InputAction.PrevScene);
                ableInput.Add(global::InputAction.Equip);
                
                break;
            case GameScene.PlayerInfo:
                ableInput.Add(global::InputAction.PrevScene);
                break;
            
            case GameScene.Encounter:
                ableInput.Add(global::InputAction.Attack);
                ableInput.Add(global::InputAction.Deffence);
                ableInput.Add(global::InputAction.Patting);
                ableInput.Add(global::InputAction.Run);
                break;
            
            case GameScene.SelectPlace:
                ableInput.Add(global::InputAction.Town);
                ableInput.Add(global::InputAction.RandomExplore);
                ableInput.Add(global::InputAction.TownPatrol);
                ableInput.Add(global::InputAction.Dungeon);
                ableInput.Add(global::InputAction.PrevScene);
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
    
    PrevScene,
    
    Attack,
    Deffence,
    Patting,    // 몬스터 쓰담쓰담 
    Run, 
    Equip,
    
    Training,
    
    SelectPlace,    // 이동
    Town,
    TownPatrol,
    Dungeon,
    RandomExplore,  // 랜덤 모험
    
    
    None,
}

// FSM (finite state machine) 까지 하면 과할까,,,?
public enum GameScene
{
    Title,
    Base, // 게임 시작 후 최상위 상황
    PlayerInfo,
    Inventory,
    
    Encounter,
    
    SelectPlace,
    RandomExplore,
    Town,   // 마을을 찾아 떠나기
    TownPatrol,
    Trainning,
    Dungeon,
    
}

public enum InventoryScene
{
    Equip,
    Sort,
}

public enum SortType
{
    Atk,
    Def,
    Abc,
    Type,
}

public enum TownScene
{
    Talking,
    Shop,
}