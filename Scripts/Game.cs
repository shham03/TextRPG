using System.Runtime.Serialization.Formatters.Binary;
using System.Text.Encodings.Web;

// 상속된 class 들의 정보도 같이 저장하기 위해서 Newtonsoft 라이브러리 필요
using Newtonsoft.Json;


public class Game
{
    public Player player;
    
    // 현재 게임 상태
    public GameScene nowGameScene = GameScene.Base;
    
    // 이전으로 돌아갈 수 있는 행동을 했을 때만 넣도록 해
    // 현재 필요성이 없어서 지워야할 듯
    Stack<GameScene> prevGameState = new Stack<GameScene>();    
    
    GameState gameState;
    
    public Game()
    {
        
        // 텍스트데이터 로드
        TextData.LoadTextData();
        
        gameState = new GameState();
        nowGameScene = GameScene.Title;
        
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
            switch (nowGameScene)
            {
                case GameScene.Title:
                    Print.Title();
                    break;
                
                case GameScene.Base:
                    break;
                
                case GameScene.Inventory:
                    player.ShowInventory();
                    break;
                
                case GameScene.PlayerInfo:
                    player.ShowInfo();
                    break;
                
            }
            
            // 입력
            InputAction action = Act.SelectBasicAction(nowGameScene);

            
            switch (action)
            {
                case InputAction.NewGame:
                    player = GameSceneAct.CreateCustomPlayer();
                    nowGameScene = GameScene.Base;
                    break;
                
                case InputAction.ShowPlayerInfo:
                    prevGameState.Push(nowGameScene);
                    nowGameScene = GameScene.PlayerInfo;
                    break;
                
                case InputAction.ShowInventory:
                    prevGameState.Push(nowGameScene);
                    nowGameScene = GameScene.Inventory;
                    break;
                
                case InputAction.Equip:
                    prevGameState.Push(nowGameScene);
                    GameSceneAct.SelectEquipScene(player);
                    nowGameScene = prevGameState.Pop();
                    break;
                
                case InputAction.PrevAction:
                    nowGameScene = prevGameState.Pop();
                    Console.Clear();
                    break;
                
                case InputAction.Load:
                    LoadGame();
                    Print.ColorText($"\n돌아와서 기뻐! {player.name}!", ConsoleColor.Green, true);
                    Act.EnterKeyInput();
                    nowGameScene = GameScene.Base;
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
    // public Player CreateCustomPlayer()
    // {
    //     Console.Clear();
    //     
    //     
    //     for (int i = 0; i < textData.createPlayer["Intro"].Count; ++i)
    //     {
    //         Console.Clear();
    //         Print.TextData(textData.createPlayer["Intro"][i]);
    //         Act.EnterKeyInput();
    //     }
    //
    //     Console.WriteLine();
    //     string name = ""; 
    //     while (true)
    //     {
    //         Console.Clear();
    //         Console.Write("이름 : ");
    //         name = Console.ReadLine();
    //         
    //         if (name.Length == 0)
    //         {
    //             Console.WriteLine("뭐라고...? 잘 안들려. \n다시 알려줘.");
    //             Act.EnterKeyInput();
    //         }
    //         else
    //         {
    //             break;
    //         }
    //     }
    //     
    //     player = new Player(name);
    //     Print.playerName = name;    // 불러오기 할 때에도 해야함. 스크립트의 특정 문자를 이름으로 교체할 수 있음.
    //     
    //     
    //     for (int i = 0; i < textData.createPlayer["AskJob"].Count; ++i)
    //     {
    //         Console.Clear();
    //         Print.TextData(textData.createPlayer["AskJob"][i]);
    //         Act.EnterKeyInput();
    //     }
    //
    //     int selectJob = 0;
    //     while (true)
    //     {
    //         Console.Clear();
    //         string[] jobName = { "🚴‍♂️트레이너", "🖌️아티스트", "🐯브리더", "🩺닥터" };
    //         string[] jobNameEng = { "Trainer", "Artist", "Breeder", "Doctor" };
    //         
    //         Print.ColorText("> 원하는 직업의 번호를 입력해 주세요.", ConsoleColor.DarkGray);
    //         Print.AbleInputMenu(jobName);
    //         
    //         int inputKey = Act.GetInputKey();
    //         selectJob = inputKey;
    //         
    //         if (inputKey >= 1 && inputKey <= 4)
    //         {
    //             Console.Clear();
    //             
    //             Print.ColorText(jobName[inputKey - 1], ConsoleColor.Yellow, true);
    //             Console.WriteLine(textData.createPlayerJobInfo[jobNameEng[inputKey - 1]]);
    //             
    //             Print.AbleInputMenu(new string[] {"결정", "다시 선택"});
    //
    //             while (true)
    //             {   
    //                 inputKey = Act.GetInputKey();
    //                 if (inputKey == 1 || inputKey == 2)
    //                 {
    //                     break;
    //                 }
    //                 Print.WrongNumKey(2);
    //             }
    //
    //             if (inputKey == 1)
    //             {
    //                 break;
    //             }
    //             else if (inputKey == 2)
    //             {
    //                 continue;
    //             }
    //             
    //         }
    //         else
    //         {
    //             Print.WrongNumKey(jobName.Length);
    //             continue;
    //         }
    //         
    //     }
    //     
    //     player.SetJob(selectJob);
    //     
    //     
    //     for (int i = 0; i < textData.createPlayer["Farewell"].Count; ++i)
    //     {
    //         Console.Clear();
    //         Print.TextData(textData.createPlayer["Farewell"][i]);
    //         Act.EnterKeyInput();
    //     }
    //     
    //     Console.Clear();
    //     return player;
    // }




    
    
}