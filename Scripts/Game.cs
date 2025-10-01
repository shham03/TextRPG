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
    
    public Player CreateCustomPlayer()
    {
        Console.Clear();


        for (int i = 0; i < textData.createPlayer.Count; ++i)
        {
            Console.Write(textData.createPlayer[i]);
            
        }
        
        Console.WriteLine("안녕하세요?");
        
        
        Console.WriteLine("이름이 어떻게 되나요? : ");
        string name = Console.ReadLine();

        player = new Player(name);

        Console.Clear();

        Console.WriteLine($"안녕하세요! {player.name}! 당신의 직업은 무엇인가요?");
        
        while (true)
        {
            Console.WriteLine("1. 트레이너 2. 아티스트 3. 브리더 4. 닥터");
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