using System.Drawing;

public static class GameSceneAct
{
    public static void RunAction(PlayerAction playerAction, Game game)
    {
        switch (playerAction)
        {
            case PlayerAction.NewGame:
                game.player = SelectCreatePlayer();
                break;

            case PlayerAction.Save:
                SelectSave(game);
                break;

            case PlayerAction.Load:
                SelectLoad(game);
                break;

            case PlayerAction.ShowPlayerInfo:
                ShowInfoScene(game);
                break;

            case PlayerAction.ShowInventory:
                InventoryScene(game);
                break;

            case PlayerAction.Equip:
                EquipScene(game);
                break;

            case PlayerAction.Training:
                break;
            
            case PlayerAction.SelectPlace:
                SelectPlaceScene(game);
                break;
            
            case PlayerAction.Town:
                TownScene(game);
                break;
            
            case PlayerAction.Inn:
                InnScene(game);
                break;
            
            case PlayerAction.Shop:
                ShopScene(game);
                break;
            
            case PlayerAction.Rest:
                RestScene(game);
                break;
            
            case PlayerAction.TownPatrol:
                break;
            
            case PlayerAction.Dungeon:
                break;
            
            case PlayerAction.RandomExplore:
                RandomExploreScene(game);
                break;
            
            // 그냥 넘어가기 (함수 끝나서 이전으로 돌아가게 됨)
            case PlayerAction.None:
            case PlayerAction.PrevScene:
                break;
        }
        
    }

    // 위 함수와 역할은 같지만,
    // Encounter 처럼 플레이어 선택이 아니지만 발생하는 것들을 뿌려줄 수 있음.
    public static void RunAction(GameScene gameScene, Game game)
    {
        switch (gameScene)
        {
            case GameScene.Encounter:
                EncounterScene(game);
                break;
        }
    }
    
        
    static void CommonSceneRoutine(GameScene scene, Game game, Action action)
    {
        while (true)
        {
            Console.Clear();
        
            // Scene 마다 해야하는 동작이 담김
            action.Invoke();
        
            PlayerAction selectedPlayerAction =  Act.InputAction(scene);

            if (selectedPlayerAction == PlayerAction.PrevScene)
                break;
            
            RunAction(selectedPlayerAction, game);
        }
    }
    
    // 랜덤 모험 Scene
    static void RandomExploreScene(Game game)
    {
        if (game.player.stamina < 5)
        {
            Console.Clear();
            Print.ColorText("너무 힘들어서 갈 수가 없다.", ConsoleColor.Red, true);
            Console.Write("현재 스테미나 : ");
            Print.ColorText($"{game.player.stamina}", ConsoleColor.Yellow);
            Act.EnterKeyInput();
            return;
        }

        Console.Clear();
        Console.Write("스태미나가 ");
        Print.ColorText("5",ConsoleColor.Yellow);
        Console.Write(" 감소합니다.");
        game.player.AddStamina(-5);
        
        Act.EnterKeyInput();
        
        Dictionary<string, List<List<string>>> exploreString = TextData.BaseTable.randomExplore;
        
        Random rnd = new Random();
        int textSequenceIdx = rnd.Next(exploreString["Intro"].Count);
        
        // 랜덤 모험 스크립트 재생
        OutputDioalogueSequence(exploreString["Intro"][textSequenceIdx]);
        int result = rnd.Next(100);

        // 돈 줍기
        if (result >= 80)
        {
            textSequenceIdx = rnd.Next(exploreString["Gold"].Count);
            OutputDioalogueSequence(exploreString["Gold"][textSequenceIdx]);
            
            Console.Clear();
            int gold = rnd.Next(20, 101);
            Print.ColorText(gold.ToString(),ConsoleColor.Yellow);
            Console.WriteLine("골드를 주웠다.");
            
            game.player.AddGold(gold);
            
            Act.EnterKeyInput();
        }
        //친구 만나기
        else if (result >= 30)
        {
            List<List<string>> encounterString = TextData.BaseTable.encounter;
            textSequenceIdx = rnd.Next(encounterString.Count);
            OutputDioalogueSequence(encounterString[textSequenceIdx]);
            RunAction(GameScene.Encounter, game);
        }
        // 아무 일도 없기
        else
        {
            textSequenceIdx = rnd.Next(exploreString["Fail"].Count);
            OutputDioalogueSequence(exploreString["Fail"][textSequenceIdx]);
            
            Console.Clear();
            Console.WriteLine("터덜터덜 돌아왔다.");
            
            Act.EnterKeyInput();
        }
        
        
        Console.Clear();
    }

    // 친구(몬스터) 조우 Scene
    static void EncounterScene(Game game)
    {
        Friend encounterFriend = FriendList.MakeFriend(game.player.level);
        
        Console.Clear();
        Print.ColorText(encounterFriend.name,ConsoleColor.Red);
        Console.Write("(이)가 나타났다!");
        Act.EnterKeyInput();

        while (true)
        {
            Console.Clear();
            Print.ColorText($"👁️{encounterFriend.name}",ConsoleColor.Red);
            Console.Write("(이)가 당신을 주시하고 있다.");
            // Scene 마다 해야하는 동작이 담김
        
            PlayerAction selectedPlayerAction =  Act.InputAction(GameScene.Encounter);

            
        }

    }
    

    
    // PlayerAction 을 반환하는  
    static PlayerAction CommonSceneRoutine(GameScene scene, Action action)
    {
        PlayerAction selectedPlayerAction = PlayerAction.None;
        while (selectedPlayerAction == PlayerAction.None)
        {
            Console.Clear();
        
            // Scene 마다 해야하는 동작이 담김
            action.Invoke();
        
            selectedPlayerAction =  Act.InputAction(scene);
        }
        return selectedPlayerAction;
    }
    
    // 정보 확인 Scene
    static void ShowInfoScene(Game game)
    {  
        CommonSceneRoutine(GameScene.PlayerInfo,game,
            ()=> {
                game.player.ShowInfo();
            });
       
    }

    // RunAction 을 타고 들어온 인벤토리 Scene 
    static void InventoryScene(Game game)
    {
        CommonSceneRoutine(GameScene.Inventory,game,
            ()=> {
                game.player.ShowInventory();
            });
       
    }

    // 장비 Scene
    static void EquipScene(Game game)
    {
        // 장비할 수 있는 템만 보이는 걸로 함수 나누기
        int inputKey = -1;
        do
        {
            Player player = game.player;

            Print.ItemListWithEquipment(player);
            Print.EquipInput();

            inputKey = Act.GetInputKeyWithEnter();

            if (inputKey == 0)
                break;

            if (inputKey > player.inventory.Count || inputKey < 1)
            {
                Print.WrongNumKey(player.inventory.Count);
            }
            else
            {
                // 장비 번호 잘 눌렀을 때
                bool isEquip = player.Equip(player.inventory[inputKey - 1]);

                Console.Clear();
                if (isEquip)
                {
                    Print.Equip(player.inventory[inputKey - 1].name, true);
                }
                else
                {
                    Print.Equip(player.inventory[inputKey - 1].name, false);
                }
            }
        } while (true);
    }

    // 이동 Scene
    static void SelectPlaceScene(Game game)
    {
        CommonSceneRoutine(GameScene.SelectPlace,game,
            ()=> {
                // 행동 선택만 하는 Scene이라 뭐 없음..
            });
      }
    
    // 마을 Scene
    static void TownScene(Game game)
    {
        CommonSceneRoutine(GameScene.Town,game,
            ()=> {
                Print.Town();
            });
    }

    // 여관 Scene
    static void InnScene(Game game)
    {
        Random rnd = new Random();
        int scriptIdx = 0;
        
        var innDialogue = TextData.NpcTable.inn;
        
        // 나중에 다른 마을이 있다면 마을 이름으로 NPC 뽑아오면 됨.. 지금은 Town만 있을거니 상관 없음.
        // 상점같이 마을마다 있을 장소들은 비슷비슷하게 쓸 수 있음
        var innNpcName = TextData.NpcTable.npcName["Town"]["Inn"];
        
        while (true)
        {
            PlayerAction playerAction = CommonSceneRoutine(GameScene.Inn,
                ()=>
                {
                    scriptIdx = rnd.Next(innDialogue[innNpcName]["Enter"].Count);
                    Print.OutputDialogue(innNpcName,innDialogue[innNpcName]["Enter"][scriptIdx],100);
                });
        
            if(playerAction == PlayerAction.PrevScene)
                return;

            switch (playerAction)
            {
                case PlayerAction.Rest:
                    RunAction(playerAction, game);
                    break;
                case PlayerAction.Talk:
                    OutputRandomDialogueOnce(innNpcName,innDialogue[innNpcName]["Talk"]);
                    break;
            }
            
        }
       
        
    }
    
    static void RestScene(Game game)
    {
        // Rest 눌렀을 경우, 체크
        Console.Clear();
        var innDialogue = TextData.NpcTable.inn;
        var innNpcName = TextData.NpcTable.npcName["Town"]["Inn"];
        
        if (game.player.gold >= 100)
        {
            game.player.Rest();
            game.player.AddGold(-100);
            OutputRandomDialogueOnce(innNpcName,innDialogue[innNpcName]["Buy"]);
            
            Console.Clear();
            Console.WriteLine("100골드를 지불했다.");
            Console.WriteLine($"남은 골드 : {game.player.gold}");
            Act.EnterKeyInput();
            
            Console.Clear();
            Print.ColorText("스태미나가 모두 회복 되었다.",ConsoleColor.Yellow,true);
            Act.EnterKeyInput();
            
        }
        else
        {
            OutputRandomDialogueOnce(innNpcName,innDialogue[innNpcName]["FailBuying"]);
        }
    }
    
    // 상점 Scene
    static void ShopScene(Game game)
    {
        Console.Clear();
        Console.WriteLine("상점이 아직 공사중이다.");
        Act.EnterKeyInput();
    }
    
    
    
    // 대화 시퀀스
    public static void OutputDioalogueSequence(List<string> dialogues)
    {
        for (int i = 0; i < dialogues.Count; ++i)
        {
            Console.Clear();
            Print.OutputDialogue(dialogues[i]);
            Act.EnterKeyInput();
        }
    }
    
    // 대화 시퀀스
    public static void OutputScriptSequence(string name, List<string> dialogues)
    {
        for (int i = 0; i < dialogues.Count; ++i)
        {
            Console.Clear();
            Print.OutputDialogue(name, dialogues[i]);
            Act.EnterKeyInput();
        }
    }

    public static void OutputRandomDialogueOnce(List<string> dialogues)
    {
        Random rnd = new Random();
        Console.Clear();
        Print.OutputDialogue(dialogues[rnd.Next(dialogues.Count)]);
        Act.EnterKeyInput();
    }
    
    static void OutputRandomDialogueOnce(string name, List<string> dialogues)
    {
        Random rnd = new Random();
        Console.Clear();
        Print.OutputDialogue(name, dialogues[rnd.Next(dialogues.Count)]);
        Act.EnterKeyInput();
    }
    
    
    // 저장
    static void SelectSave(Game game)
    {
        game.SaveGame();
        Print.ColorText("\n저장완료💾", ConsoleColor.Green, true);
        Act.EnterKeyInput();
        Console.Clear();
    }

    // 불러오기
    static void SelectLoad(Game game)
    {
        game.LoadGame();
        Print.ColorText($"\n돌아와서 기뻐! {game.player.name}!", ConsoleColor.Green, true);
        Act.EnterKeyInput();
        Console.Clear();
    }
    
    // 캐릭터 생성
    public static Player SelectCreatePlayer()
    {
        Console.Clear();

        Dictionary<string, List<string>> createPlayer = TextData.BaseTable.createPlayer;
        
        
        OutputDioalogueSequence(createPlayer["Intro"]);
        
        Console.WriteLine();
        string name = "";
        while (true)
        {
            Console.Clear();
            Console.Write("이름 : ");
            name = Console.ReadLine();

            if (name.Length == 0)
            {
                Console.WriteLine(createPlayer["WrongName"][new Random().Next(createPlayer["WrongName"].Count)]);
                Act.EnterKeyInput();
            }
            else
            {
                break;
            }
        }

        Player player = new Player(name);
        Print.playerName = name; // 불러오기 할 때에도 해야함. 스크립트의 특정 문자를 이름으로 교체할 수 있음.


        OutputDioalogueSequence(createPlayer["AskJob"]);
        
        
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
                Console.WriteLine(TextData.BaseTable.createPlayerJobInfo[jobNameEng[inputKey - 1]]);

                Print.AbleInputMenu(new string[] { "✔️결정", "⬅️다시 선택" });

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
            }
            else
            {
                Print.WrongNumKey(jobName.Length);
            }
        }

        player.SetJob(selectJob);


        OutputDioalogueSequence( createPlayer["Farewell"]);
        

        Console.Clear();
        return player;
    }
  
}