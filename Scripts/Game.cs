using TextRPG.Scripts;

public class Game
{
    public Player player;
    
    // 현재 게임 상태
    public EGameState nowEGameState = EGameState.None;
    
    // 이전으로 돌아갈 수 있는 행동을 했을 때만 넣도록 해
    Stack<EGameState> prevGameState = new Stack<EGameState>();    
    
    GameState gameState;
    
    TextData textData;

    public Game()
    {
        textData = new TextData();
        textData.LoadTextData();
        
        gameState = new GameState();
        nowEGameState = EGameState.Title;
        
    }
    
    public void Run()
    {
        
        while (true)
        {
            // 게임 상태에 따른 화면
            switch (nowEGameState)
            {
                case EGameState.Title:
                    Print.Title();
                    break;
                
                case EGameState.None:
                    break;
                
                case EGameState.Inventory:
                    player.ShowInventory();
                    break;
                
                case EGameState.PlayerInfo:
                    player.ShowInfo();
                    break;
                
                case EGameState.Equip:
                    break;
            }
            
            // 입력
            InputAction action = Act.SelectBasicAction(nowEGameState);

            
            switch (action)
            {
                case InputAction.NewGame:
                    prevGameState.Push(EGameState.Title);
                    CreateCustomPlayer();
                    break;
                
                case InputAction.ShowPlayerInfo:
                    prevGameState.Push(nowEGameState);
                    nowEGameState = EGameState.PlayerInfo;
                    break;
                
                case InputAction.ShowInventory:
                    prevGameState.Push(nowEGameState);
                    nowEGameState = EGameState.Inventory;
                    break;
                
                case InputAction.Equip:
                    prevGameState.Push(nowEGameState);
                    nowEGameState = EGameState.Equip;
                    
                    // 장비 모드로 들어가
                    // 일단 0이면 pop 해도 되는데 그냥 함수 끝나면 pop 해도 되는 구조인 상태...
                    Act.SelectEquipmentItem(player);
                    
                    nowEGameState = prevGameState.Pop();
                    break;
                
                case InputAction.PrevAction:
                    nowEGameState = prevGameState.Pop();
                    Console.Clear();
                    break;
             
            }

        }
    }
    
    
    public Player CreateCommonPlayer()
    {
        player = new Player("수라");
        return player;
    }
    
    // 튜토리얼, 이름짓기.. 이런 건... 이럴 수 밖에...
    public Player CreateCustomPlayer()
    {
        Console.Clear();
        
        
        for (int i = 0; i < textData.createPlayer["Intro"].Count; ++i)
        {
            Console.Clear();
            Print.TextData(textData.createPlayer["Intro"][i]);
            Act.AnyKeyInput();
        }

        Console.WriteLine();
        string name = ""; 
        while (true)
        {
            Console.Clear();
            Console.Write("이름 : ");
            name = Console.ReadLine();
            
            if (name.Length == 0)
            {
                Console.WriteLine("뭐라고...? 잘 안들려. \n다시 알려줘.");
                Act.AnyKeyInput();
            }
            else
            {
                break;
            }
        }
        
        player = new Player(name);
        Print.playerName = name;    // 불러오기 할 때에도 해야함. 스크립트의 특정 문자를 이름으로 교체할 수 있음.
        
        
        Console.Clear();
        
        for (int i = 0; i < textData.createPlayer["AskJob"].Count; ++i)
        {
            Console.Clear();
            Print.TextData(textData.createPlayer["AskJob"][i]);
            Act.AnyKeyInput();
        }

        
        while (true)
        {
            Console.Clear();
            
            Console.WriteLine("| 1. 🚴‍♂️트레이너 | 2. 🖌️아티스트 | 3. 🐯브리더 | 4. 🩺닥터 |");
            
            
            ConsoleKeyInfo keyInfo = Console.ReadKey();
            if (keyInfo.Key == ConsoleKey.D1)
            {
                player.SetJob(Job.Trainer);
                break;
            }
            else if (keyInfo.Key == ConsoleKey.D2)
            {
                player.SetJob(Job.Artist);
                break;
            }
            else if (keyInfo.Key == ConsoleKey.D3)
            {
                player.SetJob(Job.Breeder);
                break;
            }
            else if (keyInfo.Key == ConsoleKey.D4)
            {
                player.SetJob(Job.Doctor);
                break;
            } 
            else
            {
                Console.Clear();
                Console.WriteLine("올바른 번호를 입력하세요.");
            }
            
            
        }
        
        return player;
    }
}