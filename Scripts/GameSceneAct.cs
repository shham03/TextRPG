public static class GameSceneAct
{
    public static void RunAction(PlayerAction playerAction, Game game)
    {
        PlayerAction nextPlayerAction = PlayerAction.None;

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

            case PlayerAction.Attack:
                break;
            case PlayerAction.Deffence:
                break;
            case PlayerAction.Patting:
                break;
            case PlayerAction.Run:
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
            
            case PlayerAction.TownPatrol:
                break;
            
            case PlayerAction.Dungeon:
                break;
            
            case PlayerAction.RandomExplore:
                RandomExploreScene(game);
                break;
            
            case PlayerAction.ExitGame:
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
                EncounterScene();
                break;
        }
    }
    
    // 랜덤 모험 Scene
    static void RandomExploreScene(Game game)
    {
        if (game.player.stamina < 5)
        {
            Print.ColorText("\n너무 힘들어서 갈 수가 없다.", ConsoleColor.Red, true);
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
        
        Dictionary<string, List<List<string>>> exploreString = TextData.Table.randomExplore;
        
        Random rnd = new Random();
        int textSequenceIdx = rnd.Next(exploreString["Intro"].Count);
        
        // 랜덤 모험 스크립트 재생
        Act.OutputScriptSequence(exploreString["Intro"][textSequenceIdx]);
        int result = rnd.Next(100);

        // 돈 줍기
        if (result < 20)
        {
            textSequenceIdx = rnd.Next(exploreString["Gold"].Count);
            Act.OutputScriptSequence(exploreString["Gold"][textSequenceIdx]);
            
            Console.Clear();
            int gold = rnd.Next(20, 101);
            Print.ColorText(gold.ToString(),ConsoleColor.Yellow);
            Console.WriteLine("골드를 주웠다.");
            
            game.player.AddGold(gold);
            game.player.AddStamina(-5);
            
            Act.EnterKeyInput();
        }
        //친구 만나기
        else if (result < 70)
        {
            List<List<string>> encounterString = TextData.Table.encounter;
            textSequenceIdx = rnd.Next(encounterString.Count);
            Act.OutputScriptSequence(encounterString[textSequenceIdx]);
            RunAction(GameScene.Encounter, game);
        }
        // 아무 일도 없기
        else if (result < 100)
        {
            textSequenceIdx = rnd.Next(exploreString["Fail"].Count);
            Act.OutputScriptSequence(exploreString["Fail"][textSequenceIdx]);
            
            Console.Clear();
            Console.WriteLine("터덜터덜 돌아왔다.");
            
            Act.EnterKeyInput();
        }
        
        
        Console.Clear();
    }

    // 친구(몬스터) 조우 Scene
    static void EncounterScene()
    {
        Console.Clear();
        Console.WriteLine("아직 아무도 만날 수 없음");
        Act.EnterKeyInput();
    }

    
    // 정보 확인 Scene
    static void ShowInfoScene(Game game)
    {
        PlayerAction selectedPlayerAction = PlayerAction.None;

        while (selectedPlayerAction == PlayerAction.None)
        {
            Console.Clear();
            game.player.ShowInfo();

            selectedPlayerAction = Act.InputAction(GameScene.PlayerInfo);
        }

        RunAction(selectedPlayerAction, game);
    }
    
    // 인벤토리 Scene
    static void InventoryScene(Game game)
    {
        PlayerAction selectedPlayerAction = PlayerAction.None;

        while (true)
        {
            Console.Clear();
            game.player.ShowInventory();

            selectedPlayerAction = Act.InputAction(GameScene.Inventory);

            if (selectedPlayerAction == PlayerAction.PrevScene)
                break;

            RunAction(selectedPlayerAction, game);
        }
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
        PlayerAction selectedPlayerAction = PlayerAction.None;

        while (selectedPlayerAction != PlayerAction.PrevScene)
        {
            Console.Clear();
            selectedPlayerAction = Act.InputAction(GameScene.SelectPlace);
            RunAction(selectedPlayerAction, game);
        }
    }
    
    // 마을 Scene
    // 이동 Scene 처럼 스택선택들인데 이것도 재귀로 만들어두면 좋을까?
    // 근데 이미 RunAction이 재귀형태라 이게 디버깅이 더 쉬울 것 같음. 
    static void TownScene(Game game)
    {
        PlayerAction selectedPlayerAction = PlayerAction.None;

        while (selectedPlayerAction != PlayerAction.PrevScene)
        {
            Console.Clear();
            Print.Town();
            selectedPlayerAction = Act.InputAction(GameScene.Town);
            RunAction(selectedPlayerAction, game);
        }
    }

    static void InnScene(Game game)
    {
        
    }
    
    static void ShopScene(Game game)
    {
        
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

        Dictionary<string, List<string>> createPlayer = TextData.Table.createPlayer;
        
        
        Act.OutputScriptSequence(createPlayer["Intro"]);
        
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

        Player player = new Player(name);
        Print.playerName = name; // 불러오기 할 때에도 해야함. 스크립트의 특정 문자를 이름으로 교체할 수 있음.


        for (int i = 0; i < createPlayer["AskJob"].Count; ++i)
        {
            Console.Clear();
            Print.OutputScript(createPlayer["AskJob"][i]);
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
                Console.WriteLine(TextData.Table.createPlayerJobInfo[jobNameEng[inputKey - 1]]);

                Print.AbleInputMenu(new string[] { "결정", "다시 선택" });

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


        for (int i = 0; i < createPlayer["Farewell"].Count; ++i)
        {
            Console.Clear();
            Print.OutputScript(createPlayer["Farewell"][i]);
            Act.EnterKeyInput();
        }

        Console.Clear();
        return player;
    }
}