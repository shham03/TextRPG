
public static class GameSceneAct
{
    
    public static void RunAction(InputAction action, Game game)
    {
        InputAction nextAction = InputAction.None;
        
        switch (action)
        {
            case InputAction.ExitGame:
                break;
            
            case InputAction.NewGame:
                game.player = SelectCreatePlayer();
                break;
            
            case InputAction.Save:
                SelectSave(game);
                break;
            
            case InputAction.Load:
                SelectLoad(game);
                break;
            
            case InputAction.ShowPlayerInfo:
                ShowInfo(game);
                break;
            
            case InputAction.ShowInventory:
                ShowInventory(game);
                break;
            
            case InputAction.Attack:
                break;
            case InputAction.Deffence:
                break;
            case InputAction.Patting:
                break;
            case InputAction.Run:
                break;
            
            case InputAction.Equip:
                SelectEquip(game);
                break;
            
            case InputAction.Training:
                break;
            case InputAction.SelectPlace:
                SelectPlaceScene(game);
                break;
            case InputAction.Town:
                break;
            case InputAction.TownPatrol:
                break;
            case InputAction.Dungeon:
                break;
            case InputAction.RandomExplore:
                break;
            
            // 그냥 넘어가기 (함수 끝나서 이전으로 돌아가게 됨)
            case InputAction.None:
            case InputAction.PrevScene:
                break;
        }
    }

    static void ShowInfo(Game game)
    {
        InputAction selectedAction = InputAction.None;
        
        while (selectedAction == InputAction.None)
        {
            Console.Clear();
            game.player.ShowInfo();
            
            selectedAction = Act.InputAction(GameScene.PlayerInfo);
        }
        
        RunAction(selectedAction, game);
    }

    static void ShowInventory(Game game)
    {
        InputAction selectedAction = InputAction.None;
        
        while (true)
        {
            Console.Clear();
            game.player.ShowInventory();
            
            selectedAction = Act.InputAction(GameScene.Inventory);
            
            if (selectedAction == InputAction.PrevScene)
                break;
            
            RunAction(selectedAction, game);
        }
        
    }
    
    static void SelectEquip(Game game)
    {
        // 장비할 수 있는 템만 보이는 걸로 함수 나누기
        int inputKey = -1;
        do
        {
            Player player =  game.player;
            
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
                    Print.Equip(player.inventory[inputKey - 1].name,true);
                }
                else
                {
                    Print.Equip(player.inventory[inputKey - 1].name,false);
                }
               
            }

        } while (true);
        

    }

    static void SelectPlaceScene(Game game)
    {
        Console.Clear();
        InputAction selectedAction = InputAction.None;
        
        while (InputAction.None == selectedAction)
        {
            selectedAction = Act.InputAction(GameScene.SelectPlace);
        }
        
        RunAction(selectedAction, game);
        
    }

    static void SelectSave(Game game)
    {
        game.SaveGame();
        Print.ColorText("\n저장완료💾", ConsoleColor.Green, true);
        Act.EnterKeyInput();
        Console.Clear();
    }

    static void SelectLoad(Game game)
    {
        game.LoadGame();
        Print.ColorText($"\n돌아와서 기뻐! {game.player.name}!", ConsoleColor.Green, true);
        Act.EnterKeyInput();
        Console.Clear();
    }
    
    public static Player SelectCreatePlayer()
    {
        Console.Clear();
        
        Dictionary<string,List<string>> createPlayer = TextData.Table.createPlayer;
        
        for (int i = 0; i < createPlayer["Intro"].Count; ++i)
        {
            Console.Clear();
            Print.OutputScript(createPlayer["Intro"][i]);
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
        
        Player player = new Player(name);
        Print.playerName = name;    // 불러오기 할 때에도 해야함. 스크립트의 특정 문자를 이름으로 교체할 수 있음.
        
        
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