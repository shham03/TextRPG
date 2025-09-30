public class Game
{
    public Player player;
    
    // 현재 게임 상태
    public GameState nowGameState = GameState.None;
    
    // 이전으로 돌아갈 수 있는 행동을 했을 때만 넣도록 해
    Stack<GameState> prevGameState = new Stack<GameState>();    
    
    public void Run()
    {
        while (true)
        {
            // 게임 상태에 따른 화면
            switch (nowGameState)
            {
                case GameState.None:
                    break;
                case GameState.Inventory:
                    player.ShowInventory();
                    break;
                case GameState.PlayerInfo:
                    player.ShowInfo();
                    break;
                case GameState.Equip:
                    break;
            }
            
            // 입력
            InputAction action = Act.SelectBasicAction(nowGameState);

            // 아직 필요없어 위치도 여긴 아닐 듯
            // if (action == 0)
            // {   
            //     Console.Clear();
            //     Console.WriteLine("게임 종료");
            //     break;
            // }
            
            switch (action)
            {
                case InputAction.ShowPlayerInfo:
                    prevGameState.Push(nowGameState);
                    nowGameState = GameState.PlayerInfo;
                    break;
                
                case InputAction.ShowInventory:
                    prevGameState.Push(nowGameState);
                    nowGameState = GameState.Inventory;
                    break;
                
                case InputAction.Equip:
                    prevGameState.Push(nowGameState);
                    nowGameState = GameState.Equip;
                    
                    // 장비 모드로 들어가
                    // 일단 0이면 pop 해도 되는데 그냥 함수 끝나면 pop 해도 되는 구조인 상태...
                    Act.SelectEquipmentItem(player);
                    
                    nowGameState = prevGameState.Pop();
                    break;
                
                case InputAction.PrevAction:
                    nowGameState = prevGameState.Pop();
                    Console.Clear();
                    break;
             
            }

        }
    }
    
    public void Title()
    {
        do
        {
            Console.Clear();
            Console.WriteLine("========================================");
            Print.ColorText("    ★     🥰You with TextMon😘   ☆   ",ConsoleColor.Yellow);
            Console.WriteLine("========================================");
            Console.WriteLine(" Enter 를 눌러 시작합니다. ");
            
        } while (Console.ReadKey().Key != ConsoleKey.Enter);

        Console.Clear();
    }
    
    
    public Player CreateCommonPlayer()
    {
        player = new Player("수라");
        return player;
    }
    
    public Player CreateCustomPlayer()
    {
        Console.Write("당신의 이름은? : ");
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