// 상속된 class 들의 정보도 같이 저장하기 위해서 Newtonsoft 라이브러리 필요

using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

[Serializable]
public class GameData
{
    public Player player { get; set; }
    public Shop   shop   { get; set; }

}

public class Game
{
    GameData gameData;

    public Player player
    {
        get => gameData.player;
        set => gameData.player = value;
    }
    
    public Shop shop
    {
        get => gameData.shop;
        set => gameData.shop = value;
    }

    // 현재 게임 Scene 
    public GameSceneType NowGameSceneType = GameSceneType.Base;


    public Game()
    {
        gameData = new GameData();
        shop     = new Shop();
        shop.Init();
        
        NowGameSceneType = GameSceneType.Title;

        // 텍스트데이터 로드
        TextData.LoadTextData();


        PlayerEvent.levelUp += (level) =>
        {
            shop.UpdateShop(level);
        };
    }

    public void SaveGame()
    {
        SaveData saveData = new SaveData();

        var options = new JsonSerializerSettings
        {
            Formatting           = Formatting.Indented,
            TypeNameHandling     = TypeNameHandling.Auto,
            StringEscapeHandling = StringEscapeHandling.Default
        };

        // save slot 까지 만들 필요는 없겠지? 필요하면 언젠가 해봐
        string json = JsonConvert.SerializeObject(gameData, options);
        File.WriteAllText("save.json", json);
    }

    public bool LoadGame()
    {
        try
        {
            string json = File.ReadAllText("save.json");
            var options = new JsonSerializerSettings
            {
                Formatting           = Formatting.Indented,
                TypeNameHandling     = TypeNameHandling.Auto,
                StringEscapeHandling = StringEscapeHandling.Default,

                // private, protected 변수들도 역질렬화 가능 옵션
                // JsonProperty 다 붙이거나 GetSerializableMemebers override 하거나 하는 방법도 있다고 함.
                ContractResolver = new DefaultContractResolver
                {
                    DefaultMembersSearchFlags = System.Reflection.BindingFlags.Public
                                                | System.Reflection.BindingFlags.NonPublic
                                                | System.Reflection.BindingFlags.Instance
                }
            };

            gameData = JsonConvert.DeserializeObject<GameData>(json, options);
            
            return true;
        }
        catch
        {
            Console.WriteLine();
            Print.WriteLine("저장 데이터가 없습니다.", ConsoleColor.DarkRed, false);
            InputAct.EnterKeyInput();
            return false;
        }
        

     
        

      
    }

    public void Run()
    {
        // 타이틀부터 시작
        Print.Title();
        NowGameSceneType = GameSceneType.Title;

        while (true)
        {
            // 현재 가능한 입력
            PlayerAction playerAction = InputAct.InputAction(NowGameSceneType);

            // 재귀함수 Scene 이동
            // 이전으로 다 돌아오게 되면 반복문 돌아서 제일 첫 화면으로 돌아옴
            GameScene.RunAction(playerAction, this);

            NowGameSceneType = GameSceneType.Base;
            Print.BaseScene();
        }
    }


    public Player CreateCommonPlayer()
    {
        player = new Player("수라");
        return player;
    }
}