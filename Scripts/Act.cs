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
    public static PlayerAction InputAction(GameScene gameScene)
    {
        PlayerAction playerAction = PlayerAction.None;

        do
        {
            // 현재 가능한 행동들
            List<PlayerAction> ableActions = GetAbleInputMenu(gameScene);
            Print.AbleInputMenu(ableActions);
            
            // 키 받기
            int inputKeyNum = GetInputKey();

            // 선택할 수 있는 키 확인
            if (inputKeyNum > ableActions.Count || inputKeyNum < 1)
            {
                Print.WrongNumKey(ableActions.Count);
                continue;
            }
            
            playerAction = ableActions[inputKeyNum - 1];
            
            
        } while (playerAction == PlayerAction.None);

        return playerAction;
    }

    
    
    public static List<PlayerAction> GetAbleInputMenu(GameScene nowScene)
    {   
        List<PlayerAction> ableInput = new List<PlayerAction>();
        switch (nowScene)
        {
            case GameScene.Title:
                ableInput.Add(PlayerAction.NewGame);
                ableInput.Add(PlayerAction.Load);
                break;
            
            case GameScene.Base:
                ableInput.Add(PlayerAction.ShowPlayerInfo);
                ableInput.Add(PlayerAction.ShowInventory);
                ableInput.Add(PlayerAction.SelectPlace);
                ableInput.Add(PlayerAction.Training);
                ableInput.Add(PlayerAction.Save);
                break;
            
            case GameScene.Inventory:
                ableInput.Add(PlayerAction.PrevScene);
                ableInput.Add(PlayerAction.Equip);
                
                break;
            case GameScene.PlayerInfo:
                ableInput.Add(PlayerAction.PrevScene);
                break;
            
            case GameScene.Encounter:
                ableInput.Add(PlayerAction.Attack);
                ableInput.Add(PlayerAction.Deffence);
                ableInput.Add(PlayerAction.Patting);
                ableInput.Add(PlayerAction.Run);
                break;
            
            case GameScene.SelectPlace:
                ableInput.Add(PlayerAction.Town);
                ableInput.Add(PlayerAction.RandomExplore);
                ableInput.Add(PlayerAction.Dungeon);
                ableInput.Add(PlayerAction.PrevScene);
                break; 
            
            case GameScene.Town:
                ableInput.Add(PlayerAction.TownPatrol);
                ableInput.Add(PlayerAction.Shop);
                ableInput.Add(PlayerAction.Inn);
                ableInput.Add(PlayerAction.PrevScene);
                break;
            
        }
        return ableInput;
    }


    public static void EnterKeyInput()
    {
        Print.EnterKeyInput();
        Console.ReadLine();
    }

    public static void OutputScriptSequence(List<string> scriptSequence)
    {
        for (int i = 0; i < scriptSequence.Count; ++i)
        {
            Console.Clear();
            Print.OutputScript(scriptSequence[i]);
            EnterKeyInput();
        }
    }
    
    
}

// 플레이어가 선택할 수 있는 행동들
public enum PlayerAction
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
    Dungeon,
    RandomExplore,  // 랜덤 모험
    
    // 마을에 있는 것들
    TownPatrol,
    Shop,
    Inn,
    
    
    None,
}


// GameScene 들
public enum GameScene
{
    Title,
    Base, // 게임 시작 후 최상위 상황
    PlayerInfo,
    Inventory,
    
    Encounter,
    
    SelectPlace,
    RandomExplore,
    Town,   
    TownPatrol,
    Training,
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