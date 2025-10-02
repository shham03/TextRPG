using System.Runtime.Serialization.Formatters.Binary;
using System.Text.Encodings.Web;

// 상속된 class 들의 정보도 같이 저장하기 위해서 Newtonsoft 라이브러리 필요
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;


public class Game
{
    public Player player;
    
    // 현재 게임 상태
    public GameScene nowGameScene = GameScene.Base;
    
    // 이전으로 돌아갈 수 있는 행동을 했을 때만 넣도록 해
    // 현재 필요성이 없어서 지워야할 듯
    //Stack<GameScene> prevGameScene = new Stack<GameScene>();    
    
    GameState gameState;
    
    public Game()
    {
        // 텍스트데이터 로드
        TextData.LoadTextData();
        
        gameState = new GameState();
        nowGameScene = GameScene.Title;
        
    }
    
    public void SaveGame()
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

    public void LoadGame()
    {
        string json = File.ReadAllText("save.json");
        
        var options = new JsonSerializerSettings
        {
            Formatting = Formatting.Indented,
            TypeNameHandling = TypeNameHandling.Auto,
            StringEscapeHandling = StringEscapeHandling.Default,
            
            // private, protected 변수들도 역질렬화 가능 옵션
            ContractResolver = new DefaultContractResolver
            {
                DefaultMembersSearchFlags = System.Reflection.BindingFlags.Public 
                                            | System.Reflection.BindingFlags.NonPublic 
                                            | System.Reflection.BindingFlags.Instance
            }
        };
        
        player = JsonConvert.DeserializeObject<Player>(json, options);
    }
    
    public void Run()
    {
        // 타이틀부터 시작
        Print.Title();
        nowGameScene = GameScene.Title;
        
        while (true)
        {
            // 현재 가능한 입력
            PlayerAction playerAction = Act.InputAction(nowGameScene);
            
            // 재귀함수 Scene 이동
            // 이전으로 다 돌아오게 되면 반복문 돌아서 제일 첫 화면으로 돌아옴
            GameSceneAct.RunAction(playerAction, this);

            nowGameScene = GameScene.Base;
            Print.BaseScene();
        }
    }
    
    
    
    
    
    public Player CreateCommonPlayer()
    {
        player = new Player("수라");
        return player;
    }
   
    
    
}