using System.Text.Encodings.Web;

// 상속된 class 들의 정보도 같이 저장하기 위해서 Newtonsoft 라이브러리 필요
using Newtonsoft.Json;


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
    
    void SaveGame()
    {
        SaveData saveData = new SaveData();

        var options = new JsonSerializerSettings
        {
            Formatting = Formatting.Indented,
            TypeNameHandling = TypeNameHandling.Auto,
            StringEscapeHandling = StringEscapeHandling.Default
        };

        // save slot 까지 만들 필요는 없겠지? 필요하면 언젠가 해봐
        string json = JsonConvert.SerializeObject(player, options);
        File.WriteAllText("save.json", json);
        
    }

    void LoadGame()
    {
        string json = File.ReadAllText("save.json");
        
        var options = new JsonSerializerSettings
        {
            Formatting = Formatting.Indented,
            TypeNameHandling = TypeNameHandling.Auto,
            StringEscapeHandling = StringEscapeHandling.Default
        };
        
        player = JsonConvert.DeserializeObject<Player>(json, options);
    }
    
    public void Run()
    {
        // enum class 로 바꾸기 작업 필요
        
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
                    CreateCustomPlayer();
                    nowEGameState = EGameState.None;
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
                
                case InputAction.Load:
                    LoadGame();
                    Print.ColorText($"\n돌아와서 기뻐! {player.name}!", ConsoleColor.Green, true);
                    Act.EnterKeyInput();
                    nowEGameState = EGameState.None;
                    Console.Clear();
                    break;
                
                case InputAction.Save:
                    SaveGame();
                    Print.ColorText("\n저장완료💾", ConsoleColor.Green, true);
                    Act.EnterKeyInput();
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
            Act.EnterKeyInput();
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
                Act.EnterKeyInput();
            }
            else
            {
                break;
            }
        }
        
        player = new Player(name);
        Print.playerName = name;    // 불러오기 할 때에도 해야함. 스크립트의 특정 문자를 이름으로 교체할 수 있음.
        
        
        for (int i = 0; i < textData.createPlayer["AskJob"].Count; ++i)
        {
            Console.Clear();
            Print.TextData(textData.createPlayer["AskJob"][i]);
            Act.EnterKeyInput();
        }

        int selectJob = 0;
        while (true)
        {
            Console.Clear();
            string[] jobName = { "🚴‍♂️트레이너", "🖌️아티스트", "🐯브리더", "🩺닥터" };
            string[] jobNameEng = { "Trainer", "Artist", "Breeder", "Doctor" };
            
            Print.ColorText("> 원하는 직업의 번호를 입력해 주세요.", ConsoleColor.DarkGray);
            Print.AbleInputMenu(jobName);
            
            int inputKey = Act.GetInputKey();
            selectJob = inputKey;
            
            if (inputKey >= 1 && inputKey <= 4)
            {
                Console.Clear();
                
                Print.ColorText(jobName[inputKey - 1], ConsoleColor.Yellow, true);
                Console.WriteLine(textData.createPlayerJobInfo[jobNameEng[inputKey - 1]]);
                
                Print.AbleInputMenu(new string[] {"결정", "다시 선택"});

                while (true)
                {   
                    inputKey = Act.GetInputKey();
                    if (inputKey == 1 || inputKey == 2)
                    {
                        break;
                    }
                    Print.WrongNumKey(2);
                }

                if (inputKey == 1)
                {
                    break;
                }
                else if (inputKey == 2)
                {
                    continue;
                }
                
            }
            else
            {
                Print.WrongNumKey(jobName.Length);
                continue;
            }
            
        }
        
        player.SetJob(selectJob);
        
        
        for (int i = 0; i < textData.createPlayer["Farewell"].Count; ++i)
        {
            Console.Clear();
            Print.TextData(textData.createPlayer["Farewell"][i]);
            Act.EnterKeyInput();
        }
        
        Console.Clear();
        return player;
    }




    
    
}