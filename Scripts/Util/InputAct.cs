// player 가 하는 action 제어 class

public static class InputAct
{
    // 숫자 키 Input 확인
    public static int GetInputKey()
    {
        // 키 받기
        int inputKeyNum = -1;

        while (inputKeyNum <= -1)
        {
            ConsoleKey inputKey       = Console.ReadKey().Key;
            string     inputKeyString = inputKey.ToString().Remove(0, 1); // D 빼기   // 이러면 펑션키들도 될것같은디... 

            // 키 확인
            if (int.TryParse(inputKeyString, out inputKeyNum))
            {
                break;
            }

            Print.WrongKey();
        }

        return inputKeyNum;
    }

    // 숫자 입력 Enter 받기 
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

    // 플레이어가 선택한 Action으로 Input 받기
    public static PlayerAction InputAction(GameSceneType gameSceneType)
    {
        PlayerAction playerAction = PlayerAction.None;
        
        do
        {
            // 현재 가능한 행동들
            List<PlayerAction> ableActions = GetAbleInputMenu(gameSceneType);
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

    public static ConsoleKey InputArrow()
    {
        while (true)
        {
            ConsoleKey inputKey = Console.ReadKey().Key;
            
            if (inputKey == ConsoleKey.UpArrow ||
                inputKey == ConsoleKey.DownArrow ||
                inputKey == ConsoleKey.LeftArrow ||
                inputKey == ConsoleKey.RightArrow)
                return inputKey;
        }   
        
    }

    // 현재 가능한 input menu list
    static List<PlayerAction> GetAbleInputMenu(GameSceneType nowSceneType)
    {
        List<PlayerAction> ableInput = new List<PlayerAction>();
        switch (nowSceneType)
        {
            case GameSceneType.Title:
                ableInput.Add(PlayerAction.NewGame);
                ableInput.Add(PlayerAction.Load);
                break;

            case GameSceneType.Base:
                ableInput.Add(PlayerAction.SelectPlace);
                ableInput.Add(PlayerAction.Training);
                ableInput.Add(PlayerAction.ShowPlayerInfo);
                ableInput.Add(PlayerAction.ShowInventory);
                ableInput.Add(PlayerAction.Save);
                break;

            case GameSceneType.Inventory:
                ableInput.Add(PlayerAction.PrevScene);
                ableInput.Add(PlayerAction.Equip);
                ableInput.Add(PlayerAction.Sort);
                break;

            case GameSceneType.Training:
                ableInput.Add(PlayerAction.PrevScene);
                break;
                
            case GameSceneType.PlayerInfo:
                ableInput.Add(PlayerAction.PrevScene);
                break;

            case GameSceneType.Encounter:
                ableInput.Add(PlayerAction.Attack);
                ableInput.Add(PlayerAction.Defence);
                ableInput.Add(PlayerAction.Patting);
                ableInput.Add(PlayerAction.Recover);
                ableInput.Add(PlayerAction.Run);
                break;

            case GameSceneType.SelectPlace:
                ableInput.Add(PlayerAction.PrevScene);
                ableInput.Add(PlayerAction.Town);
                ableInput.Add(PlayerAction.RandomExplore);
                ableInput.Add(PlayerAction.SelectDungeon);
                break;
            
            case GameSceneType.SelectDungeon:
                ableInput.Add(PlayerAction.PrevScene);
                ableInput.Add(PlayerAction.DungeonEasy);
                ableInput.Add(PlayerAction.DungeonNormal);
                ableInput.Add(PlayerAction.DungeonHard);
                break;

            case GameSceneType.Town:
                ableInput.Add(PlayerAction.PrevScene);
                ableInput.Add(PlayerAction.TownPatrol);
                ableInput.Add(PlayerAction.Shop);
                ableInput.Add(PlayerAction.Inn);
                break;

            case GameSceneType.Inn:
                ableInput.Add(PlayerAction.PrevScene);
                ableInput.Add(PlayerAction.Rest);
                ableInput.Add(PlayerAction.Talk);
                break;

            case GameSceneType.Shop:
                ableInput.Add(PlayerAction.PrevScene);
                ableInput.Add(PlayerAction.Buy);
                ableInput.Add(PlayerAction.Sell);
                ableInput.Add(PlayerAction.Talk);
                break;
        }

        return ableInput;
    }

    // 그냥 enter / 대화 등에 사용
    public static void EnterKeyInput()
    {
        Print.EnterKeyInput();
        Console.ReadLine();
    }
}

// 플레이어가 선택할 수 있는 행동들
public enum PlayerAction
{
    ExitGame = 0,
    NewGame  = 1,
    Save,
    Load,

    ShowPlayerInfo,
    ShowInventory,

    PrevScene,

    Attack,
    Defence,
    Patting, // 몬스터 쓰담쓰담
    Recover,
    Run,

    Equip,
    Sort,

    Training,

    SelectPlace, // 이동
    Town,
    RandomExplore, // 랜덤 모험

    SelectDungeon,
    DungeonEasy,
    DungeonHard,
    DungeonNormal,
    
    // 마을에 있는 것들
    TownPatrol,
    Shop,
    Inn,

    // 여관 행동
    Rest,

    Buy,
    Sell,

    Talk,

    None,
}


// GameScene 들
public enum GameSceneType
{
    Title,
    Base, // 게임 시작 후 최상위 상황
    PlayerInfo,
    Inventory,
    FriendList,

    Encounter,
    DungeonEncounter,

    SelectPlace,
    RandomExplore,

    Town,
    TownPatrol,
    Inn,
    Shop,

    Training,
    SelectDungeon,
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