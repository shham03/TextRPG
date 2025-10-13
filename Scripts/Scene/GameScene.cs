public static class GameScene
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

            case PlayerAction.Sort:
                InventorySort(game);
                break;

            case PlayerAction.Equip:
                EquipScene(game);
                break;

            case PlayerAction.Training:
                TrainingScene(game);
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
                TownPatrolScene(game);
                break;

            case PlayerAction.SelectDungeon:
                SelectDungeonScene(game);
                break;

            case PlayerAction.RandomExplore:
                RandomExploreScene(game);
                break;

            case PlayerAction.Recover:
                RecoverScene(game);
                break;
        }
    }


    static void CommonSceneRoutine(GameSceneType sceneType, Game game, Action action)
    {
        while (true)
        {
            Console.Clear();

            // Scene 마다 해야하는 동작이 담김
            action.Invoke();

            PlayerAction selectedPlayerAction = InputAct.InputAction(sceneType);

            if (selectedPlayerAction == PlayerAction.PrevScene)
                break;

            RunAction(selectedPlayerAction, game);
        }
    }

    // 랜덤 모험 Scene (나만의 길)
    static void RandomExploreScene(Game game)
    {
        int lossStamina = DefaultSettings.randomExploreStamina;

        if (game.player.stamina < lossStamina)
        {
            Print.WriteLine("너무 힘들어서 갈 수가 없다.");
            Print.ColorText("현재 스테미나 : @", game.player.stamina.ToString(), ConsoleColor.Yellow, false);
            InputAct.EnterKeyInput();
            return;
        }

        Print.ColorText("스테미나가 @ 감소합니다.", lossStamina.ToString(), ConsoleColor.Yellow);
        game.player.AddStamina(-lossStamina);
        InputAct.EnterKeyInput();

        Dictionary<string, List<List<string>>> exploreDialogue = TextData.BaseTable.randomExplore;
        Random                                 rnd             = new Random();

        int textSequenceIdx = rnd.Next(exploreDialogue["Intro"].Count);

        // 랜덤 모험 스크립트 재생
        OutputDioalogueSequence(exploreDialogue["Intro"][textSequenceIdx]);
        int result = rnd.Next(100);


        // 마을순찰과 비슷한 내용이라 확률 조절 쉽게 if 문 제거해서 해당 방식으로 변경
        List<RandomAction> randomActions = new List<RandomAction>()
        {
            new()
            {
                // 골드 얻는 이벤트
                name = "Gold",
                action = () =>
                {
                    textSequenceIdx = rnd.Next(exploreDialogue["Gold"].Count);
                    OutputDioalogueSequence(exploreDialogue["Gold"][textSequenceIdx]);

                    int gold = rnd.Next(20, 101);
                    Print.ColorText("@골드를 주웠다.", gold.ToString(), ConsoleColor.Yellow, true);

                    game.player.AddGold(gold);

                    InputAct.EnterKeyInput();
                },
                rate = 20
            },
            new()
            {
                // 몬스터 조우 이벤트
                name = "Encounter",
                action = () =>
                {
                    List<List<string>> encounterString = TextData.BaseTable.encounterIntro;
                    textSequenceIdx = rnd.Next(encounterString.Count);
                    OutputDioalogueSequence(encounterString[textSequenceIdx]);

                    EncounterScene(game);
                },
                rate = 50
            },
            new()
            {
                // 아무 일 없는 이벤트
                name = "Nothing",
                action = () =>
                {
                    textSequenceIdx = rnd.Next(exploreDialogue["Fail"].Count);
                    OutputDioalogueSequence(exploreDialogue["Fail"][textSequenceIdx]);

                    Print.WriteLine("터덜터덜 돌아왔다.");
                    InputAct.EnterKeyInput();
                },
                rate = 30
            }
        };

        // 확률 확인해서 실행
        Util.InvokeRateRandomRAction(randomActions);
    }

    // 랜덤모험이랑 비슷함
    static void TownPatrolScene(Game game)
    {
        int lossStamina = DefaultSettings.townPatrolStamina;

        if (game.player.stamina < lossStamina)
        {
            Print.WriteLine("너무 힘들어서 갈 수가 없다.", true, ConsoleColor.Red);
            Print.ColorText("현재 스테미나 : @", game.player.stamina.ToString(), ConsoleColor.Yellow, false);
            InputAct.EnterKeyInput();
            return;
        }

        Print.ColorText("스테미나가 @ 감소합니다.", lossStamina.ToString(), ConsoleColor.Yellow);
        game.player.AddStamina(-lossStamina);
        InputAct.EnterKeyInput();

        var    townPatrolDialogue = TextData.BaseTable.townPatrol;
        Random rnd                = new Random();

        int textSequenceIdx = rnd.Next(townPatrolDialogue["Intro"].Count);
        // 마을 순찰 스크립트 재생
        Print.OutputRandomDialogueOnce(townPatrolDialogue["Intro"][textSequenceIdx]);
        InputAct.EnterKeyInput();

        List<RandomAction> randomActions = new List<RandomAction>()
        {
            new()
            {
                name = "Gold", action = () =>
                {
                    textSequenceIdx = rnd.Next(townPatrolDialogue["Gold"].Count);
                    OutputDioalogueSequence(townPatrolDialogue["Gold"][textSequenceIdx]);

                    int gold = rnd.Next(50, 200);
                    Print.ColorText("@골드를 주머니에 넣었다.", gold.ToString(), ConsoleColor.Yellow, true);
                    InputAct.EnterKeyInput();

                    game.player.AddGold(gold);
                },
                rate = 20
            },
            new()
            {
                name = "LossGold", action = () =>
                {
                    textSequenceIdx = rnd.Next(townPatrolDialogue["LossGold"].Count);
                    OutputDioalogueSequence(townPatrolDialogue["LossGold"][textSequenceIdx]);

                    int gold = rnd.Next(10, 200);
                    gold = gold > game.player.gold ? game.player.gold : gold;

                    if (gold == 0)
                    {
                        Print.WriteLine("더 이상 잃을 돈도 없다...");
                    }
                    else
                    {
                        Print.ColorText("@골드를 잃었다.", gold.ToString(), ConsoleColor.DarkYellow, true);
                    }

                    InputAct.EnterKeyInput();
                    game.player.AddGold(-gold);
                },
                rate = 20
            },
            new()
            {
                name = "Nothing", action = () =>
                {
                    textSequenceIdx = rnd.Next(townPatrolDialogue["Nothing"].Count);
                    OutputDioalogueSequence(townPatrolDialogue["Nothing"][textSequenceIdx]);
                },
                rate = 50
            },
        };

        // 브리더 직업은 친구 만나기 이벤트 추가
        if (game.player.job == Job.Breeder)
        {
            randomActions.Add(
                new()
                {
                    name = "Friend",
                    action = () =>
                    {
                        textSequenceIdx = rnd.Next(townPatrolDialogue["Friend"].Count);
                        OutputDioalogueSequence(townPatrolDialogue["Friend"][textSequenceIdx]);

                        Friend friend         = FriendList.MakeFriend(game.player.level);
                        var    friendDialogue = TextData.BaseTable.friend["Befriend"];
                        string text           = "@" + Util.RandomPick(friendDialogue);
                        Print.ColorText(text, friend.name, ConsoleColor.Green);
                        InputAct.EnterKeyInput();

                        game.player.AddFriend(friend, false);
                    },
                    rate = 30 // 합 100이 아니라... 실제 비율이 아님 상대 비율 됐음...
                });
        }

        Util.InvokeRateRandomRAction(randomActions);
    }


    // 친구(몬스터) 조우 Scene
    public static Friend EncounterScene(Game game, bool isDungeon = false, DungeonType dungeonType = DungeonType.Easy)
    {
        Friend encounterFriend = FriendList.MakeFriend(game.player.level,
            isDungeon, dungeonType);

        Print.ColorText("@(이)가 나타났다!", encounterFriend.name, ConsoleColor.Red, !isDungeon);
        InputAct.EnterKeyInput();

        var friendDialogue = TextData.BaseTable.friend;

        Encounter encounter = new Encounter(game, encounterFriend);

        while (true)
        {
            string encounterFriendState = "IdleDefault";
            if (encounterFriend.likeability >= 90)
            {
                encounterFriendState = "IdleFriendly";
            }
            else if (encounterFriend.hp < (encounterFriend.maxHp * 0.2f))
            {
                encounterFriendState = "IdleWeak";
            }
            else if (encounterFriend.likeability < 50 && game.player.hp < game.player.maxHp * 0.2f)
            {
                encounterFriendState = "IdleStrong";
            }

            string freindIdleText =
                friendDialogue[encounterFriendState][new Random().Next(friendDialogue[encounterFriendState].Count)];
            Print.ColorText("@" + freindIdleText, encounterFriend.name, ConsoleColor.Red);

            encounterFriend.ShowInfoInEncounter();
            game.player.ShowInfoInEncounter(isDungeon);

            // player 행동 선택
            PlayerAction selectedPlayerAction = InputAct.InputAction(GameSceneType.Encounter);

            if (selectedPlayerAction == PlayerAction.Run)
            {
                if (isDungeon == false)
                {
                    Print.WriteLine("당신은 헐레벌떡 도망쳤다.");
                    InputAct.EnterKeyInput();
                    break;
                }
                else
                {
                    Print.WriteLine("던전에는 도망칠 곳이 없다!");
                    InputAct.EnterKeyInput();
                    continue;
                }
            }
            else if (selectedPlayerAction == PlayerAction.Recover)
            {
                RunAction(PlayerAction.Recover, game);
                continue;
            }

            if (isDungeon)
            {
                encounter.InteractionDungeon(selectedPlayerAction);
            }
            else
            {
                encounter.Interaction(selectedPlayerAction);
            }

            if (game.player.isDead())
            {
                Print.ColorText("[@](은)는 눈앞이 깜깜해졌다!", game.player.name, ConsoleColor.Red);
                InputAct.EnterKeyInput();

                // 던전이 아닐 때 죽으면 내 친구, 내 골드, 경험치 잃기
                if (isDungeon == false)
                {
                    game.player.Dead();
                }

                return null;
            }

            if (isDungeon == false)
            {
                if (encounterFriend.isDead())
                {
                    Print.OutputRandomDialogueOnceSubject(encounterFriend.name, friendDialogue["Die"]);
                    InputAct.EnterKeyInput();

                    game.player.KillFriend(encounterFriend);
                    break;
                }
                else if (encounterFriend.isFriend())
                {
                    Print.OutputRandomDialogueOnceSubject(encounterFriend.name, friendDialogue["Befriend"], ConsoleColor.Green);
                    InputAct.EnterKeyInput();

                    // 친구 넣기
                    game.player.AddFriend(encounterFriend);
                    break;
                }
            }
            else
            {
                if (encounterFriend.isDead() || encounterFriend.isFriend())
                    return encounterFriend;
            }
        }

        return null;
    }


    // PlayerAction 을 반환하는  
    static PlayerAction CommonSceneRoutine(GameSceneType sceneType, Action action)
    {
        PlayerAction selectedPlayerAction = PlayerAction.None;
        while (selectedPlayerAction == PlayerAction.None)
        {
            Console.Clear();

            // Scene 마다 해야하는 동작이 담김
            action.Invoke();

            selectedPlayerAction = InputAct.InputAction(sceneType);
        }

        return selectedPlayerAction;
    }

    // 정보 확인 Scene
    static void ShowInfoScene(Game game)
    {
        game.player.ShowInfo();
        InputAct.EnterKeyInput();
        // CommonSceneRoutine(GameSceneType.PlayerInfo, game,
        //     () => {  });
    }

    // RunAction 을 타고 들어온 인벤토리 Scene 
    static void InventoryScene(Game game)
    {
        CommonSceneRoutine(GameSceneType.Inventory, game,
            () => { game.player.ShowInventory(); });
    }

    static void InventorySort(Game game)
    {
        string sortType = game.player.inventory.Sort();
        // 어떤 정렬인지 알려주고 싶으면 내용 추가
    }

    // 장비 Scene
    static void EquipScene(Game game)
    {
        int    inputKey = 0;
        Player player   = game.player;

        List<Equipment> equipments = player.inventory.GetList<Equipment>();

        do
        {
            Print.InventoryEquipment(equipments, player);
            Print.InputEnterNumber("장비 및 장비 해제 할 아이템 번호를 입력하고 Enter를 입력해 주세요.");

            inputKey = InputAct.GetInputKeyWithEnter();

            if (inputKey == 0)
                break;

            if (inputKey > equipments.Count || inputKey < 1)
            {
                Print.WrongNumKey(equipments.Count);
            }
            else
            {
                // 장비 번호 잘 눌렀을 때
                bool isEquip = player.Equip(equipments[inputKey - 1]);

                Console.Clear();
                if (isEquip)
                {
                    Print.Equip(equipments[inputKey - 1].name, true);
                }
                else
                {
                    Print.Equip(equipments[inputKey - 1].name, false);
                }

                InputAct.EnterKeyInput();
            }
        } while (true);
    }

    // 이동 Scene
    static void SelectPlaceScene(Game game)
    {
        CommonSceneRoutine(GameSceneType.SelectPlace, game,
            () => { Print.SelectPlace(); });
    }

    // 마을 Scene
    static void TownScene(Game game)
    {
        CommonSceneRoutine(GameSceneType.Town, game,
            () => { Print.Town(); });
    }

    // 여관 Scene
    static void InnScene(Game game)
    {
        Random rnd       = new Random();
        int    scriptIdx = 0;

        var innDialogue = TextData.NpcTable.inn;

        // 나중에 다른 마을이 있다면 마을 이름으로 NPC 뽑아오면 됨.. 지금은 Town만 있을거니 상관 없음.
        // 상점같이 마을마다 있을 장소들은 비슷비슷하게 쓸 수 있음
        var innNpcName = TextData.NpcTable.npcName["Town"]["Inn"];

        while (true)
        {
            PlayerAction playerAction = CommonSceneRoutine(GameSceneType.Inn,
                () =>
                {
                    scriptIdx = rnd.Next(innDialogue[innNpcName]["Enter"].Count);
                    Print.OutputDialogue(innNpcName, innDialogue[innNpcName]["Enter"][scriptIdx], 100);
                });

            if (playerAction == PlayerAction.PrevScene)
                return;

            switch (playerAction)
            {
                case PlayerAction.Rest:
                    RunAction(playerAction, game);
                    break;
                case PlayerAction.Talk:
                    Print.OutputRandomDialogueOnce(innNpcName, innDialogue[innNpcName]["Talk"]);
                    InputAct.EnterKeyInput();
                    break;
            }
        }
    }

    static void RecoverScene(Game game)
    {
        int    inputKey = 0;
        Player player   = game.player;

        do
        {
            List<Potion> potions = player.inventory.GetList<Potion>();
            List<Item>   items   = potions.Cast<Item>().ToList();

            Print.ItemList(items, player, false);
            Print.WriteLine($"포션은 {player.name} 먼저 사용 후, 남은 양은 친구들에게 사용됩니다.",false,ConsoleColor.DarkGray);
            Print.InputEnterNumber("사용할 아이템 번호를 입력하고 Enter를 입력해 주세요.");

            inputKey = InputAct.GetInputKeyWithEnter();

            if (inputKey == 0)
                break;

            if (inputKey > items.Count || inputKey < 1)
            {
                Print.WrongNumKey(items.Count);
            }
            else
            {
                // 포션 번호 잘 눌렀을 때
                player.UsePotion(potions[inputKey - 1]);
                //
                // Print.ColorText($"{player.name}의 HP가 @ 회복 되었습니다.", potions[inputKey - 1].amount.ToString(),
                //     ConsoleColor.Green, false);
                // Print.WriteLine($"현재 HP : {player.hp}/{player.maxHp}", false);
                //
                // InputAct.EnterKeyInput();
            }
        } while (true);
    }

    static void RestScene(Game game)
    {
        // Rest 눌렀을 경우, 체크
        Console.Clear();
        var innDialogue = TextData.NpcTable.inn;
        var innNpcName  = TextData.NpcTable.npcName["Town"]["Inn"];
        //
        // if (game.player.hp >= game.player.maxHp && game.player.stamina >= game.player.maxStamina)
        // {
        //     Print.WriteLine("쉴 필요가 없다.");
        //     InputAct.EnterKeyInput();
        //     return;
        // }

        int lossGold = 100;
        
        
        if (game.player.gold >= lossGold)
        {
            game.player.Rest();

            game.player.AddGold(-lossGold);
            Print.OutputRandomDialogueOnce(innNpcName, innDialogue[innNpcName]["Buy"]);
            InputAct.EnterKeyInput();


            Print.ColorText("@골드를 지불했다.", lossGold.ToString(), ConsoleColor.DarkYellow, true, true);
            Print.ColorText("남은 골드 : @", game.player.gold.ToString(), ConsoleColor.Yellow, false);
            InputAct.EnterKeyInput();

            Print.ColorText("@가 모두 회복 되었다.", "스테미나", ConsoleColor.Yellow);
            InputAct.EnterKeyInput();
            Print.ColorText("@이 모두 회복 되었다.", "체력", ConsoleColor.Green);
            InputAct.EnterKeyInput();

            if (game.player.friends.Count > 0)
            {
                Print.WriteLine("친구들도 모두 기운을 차렸다.");
                InputAct.EnterKeyInput();
            }
        }
        else
        {
            if (game.player.stamina < DefaultSettings.townPatrolStamina)
            {
                Print.WriteLine("여관에 묵을 돈도");
                InputAct.EnterKeyInput();
                Print.WriteLine("더 이상 행동을 할 힘도");
                InputAct.EnterKeyInput();
                Print.WriteLine("없다...");
                InputAct.EnterKeyInput();
                Print.WriteLine("노숙을 했다...", true,ConsoleColor.Red);
                InputAct.EnterKeyInput();

                game.player.AddStamina(10);
            }
            else
            {
                Print.OutputRandomDialogueOnce(innNpcName, innDialogue[innNpcName]["FailBuying"]);
                InputAct.EnterKeyInput();
            }
        }
    }


    static void TrainingScene(Game game)
    {
        int trainingStamina = 10;

        int inputKey = 0;

        var friendDialogue = TextData.BaseTable.friend;

        List<Friend> friends = game.player.friends;
        friends.Sort((a, b) => b.level.CompareTo(a.level));

        while (true)
        {
            Print.FriendList(game.player);
            Print.InputEnterNumber("훈련할 친구의 번호를 입력하고 Enter를 입력해 주세요.");

            inputKey = InputAct.GetInputKeyWithEnter();
            if (inputKey == 0)
                break;

            if (inputKey <= friends.Count && inputKey >= 1)
            {
                float successRate = (float)new Random().NextDouble();

                if (game.player.job == Job.Trainer)
                {
                    successRate *= 1.5f;
                }


                if (friends[inputKey - 1].stamina < trainingStamina)
                {
                    Print.ColorText("@(은)는 힘들어서 훈련할 수 없다.", friends[inputKey - 1].name, ConsoleColor.DarkRed);
                    InputAct.EnterKeyInput();
                    continue;
                }

                friends[inputKey - 1].AddStamina(-trainingStamina);

                string dialogue = "";
                if (successRate < 0.25f)
                {
                    // 실패
                    dialogue = Util.RandomPick(friendDialogue["TrainingFail"]);
                    Print.ColorText("@" + dialogue, friends[inputKey - 1].name, ConsoleColor.DarkRed);
                    InputAct.EnterKeyInput();
                }
                else if (successRate < 0.85f)
                {
                    // 성공
                    dialogue = Util.RandomPick(friendDialogue["TrainingSuccess"]);
                    Print.ColorText("@" + dialogue, friends[inputKey - 1].name, ConsoleColor.Green);
                    InputAct.EnterKeyInput();

                    if (friends[inputKey - 1].AddExp(5))
                    {
                        Print.LevelUp(friends[inputKey - 1].name, friends[inputKey - 1].level);
                        InputAct.EnterKeyInput();
                    }
                }
                else
                {
                    // 대성공
                    dialogue = Util.RandomPick(friendDialogue["TrainingGreat"]);
                    Print.ColorText("@" + dialogue, friends[inputKey - 1].name, ConsoleColor.Yellow);
                    InputAct.EnterKeyInput();

                    if (friends[inputKey - 1].AddExp(10))
                    {
                        Print.LevelUp(friends[inputKey - 1].name, friends[inputKey - 1].level);
                        InputAct.EnterKeyInput();
                    }
                }
            }

            if (inputKey == 0)
                break;
        }
    }

    static void SelectDungeonScene(Game game)
    {
        int inputKey = 0;

        while (true)
        {
            PlayerAction playerAction = CommonSceneRoutine(GameSceneType.SelectDungeon,
                () =>
                {
                    Print.SelectDungeon(game.player);
                });

            if (playerAction == PlayerAction.PrevScene)
                return;

            if (game.player.stamina < DefaultSettings.dungeonStamina)
            {
                Print.WriteLine("\n스테미나가 부족합니다.",false);
                Print.WriteLine($"필요 스테미나 : {DefaultSettings.dungeonStamina} | 현재 스테미나 : {game.player.stamina}",false);
                InputAct.EnterKeyInput();
                continue;
            }
            
            Dungeon dungeon = null;
            switch (playerAction)
            {
                case PlayerAction.DungeonEasy:
                    if (game.player.GetTotalDef() < DefaultSettings.dungeonEasyDefLimit)
                    {
                        Print.WriteLine("\n방어력이 낮아 입장할 수 없습니다.",false);
                        InputAct.EnterKeyInput();
                        continue;
                    }
                    dungeon = new Dungeon(DungeonType.Easy);
                    break;
                case PlayerAction.DungeonNormal:
                    if (game.player.GetTotalDef() < DefaultSettings.dungeonNormalLimit)
                    {
                        Print.WriteLine("\n방어력이 낮아 입장할 수 없습니다.",false);
                        InputAct.EnterKeyInput();
                        continue;
                    }
                    dungeon = new Dungeon(DungeonType.Normal);
                    break;
                case PlayerAction.DungeonHard:
                    if (game.player.GetTotalDef() < DefaultSettings.dungeonHardLimit)
                    {
                        Print.WriteLine("\n방어력이 낮아 입장할 수 없습니다.",false);
                        InputAct.EnterKeyInput();
                        continue;
                    }
                    dungeon = new Dungeon(DungeonType.Hard);
                    break;
            }


            if (dungeon != null)
            {
                game.player.AddStamina(-DefaultSettings.dungeonStamina);
                dungeon.DungeonScene(game);
            }
        }
    }

    // 상점 Scene
    static void ShopScene(Game game)
    {
        Random rnd       = new Random();
        int    scriptIdx = 0;

        var shopDialogue = TextData.NpcTable.shop;
        var shopNpcName  = TextData.NpcTable.npcName["Town"]["Shop"];

        while (true)
        {
            PlayerAction playerAction = CommonSceneRoutine(GameSceneType.Shop,
                () =>
                {
                    scriptIdx = rnd.Next(shopDialogue[shopNpcName]["Enter"].Count);
                    Print.OutputDialogue(shopNpcName, shopDialogue[shopNpcName]["Enter"][scriptIdx], 100);
                });

            if (playerAction == PlayerAction.PrevScene)
                return;

            switch (playerAction)
            {
                case PlayerAction.Buy:
                    game.shop.InteractionBuyMode(game);
                    break;

                case PlayerAction.Sell:
                    game.shop.InteractionSellMode(game);
                    break;

                case PlayerAction.Talk:
                    Print.OutputRandomDialogueOnce(shopNpcName, shopDialogue[shopNpcName]["Talk"]);
                    InputAct.EnterKeyInput();
                    break;
            }
        }
    }


    // 대화 시퀀스
    public static void OutputDioalogueSequence(List<string> dialogues)
    {
        for (int i = 0; i < dialogues.Count; ++i)
        {
            Print.OutputDialogue(dialogues[i]);
            InputAct.EnterKeyInput();
        }
    }

    // 대화 시퀀스
    public static void OutputScriptSequence(string name, List<string> dialogues)
    {
        for (int i = 0; i < dialogues.Count; ++i)
        {
            Print.OutputDialogue(name, dialogues[i]);
            InputAct.EnterKeyInput();
        }
    }


    // 저장
    static void SelectSave(Game game)
    {
        game.SaveGame();
        Print.WriteLine("\n저장완료", false, ConsoleColor.Green);
        InputAct.EnterKeyInput();
        Console.Clear();
    }

    // 불러오기
    static void SelectLoad(Game game)
    {
        if (game.LoadGame())
        {
            Print.WriteLine($"\n돌아와서 기뻐! {game.player.name}!", false, ConsoleColor.Green);
            InputAct.EnterKeyInput();
            Console.Clear();
        }
        else
        {
            Print.WriteLine("새 게임을 시작합니다.");
            InputAct.EnterKeyInput();

            RunAction(PlayerAction.NewGame, game);
        }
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
                InputAct.EnterKeyInput();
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
            string[] jobName    = { "트레이너", "아티스트", "브리더", "닥터" };
            string[] jobNameEng = { "Trainer", "Artist", "Breeder", "Doctor" };

            Print.WriteLine("> 원하는 직업의 번호를 입력해 주세요.", true, ConsoleColor.DarkGray);
            Print.AbleInputMenu(jobName);

            int inputKey = InputAct.GetInputKey();
            selectJob = inputKey;

            if (inputKey >= 1 && inputKey <= 4)
            {
                Print.WriteLine(jobName[inputKey - 1], true, ConsoleColor.Yellow);
                Console.WriteLine(TextData.BaseTable.createPlayerJobInfo[jobNameEng[inputKey - 1]]);

                Print.AbleInputMenu(new string[] { "결정", "다시 선택" });

                while (true)
                {
                    inputKey = InputAct.GetInputKey();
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

        OutputDioalogueSequence(createPlayer["Farewell"]);


        Console.Clear();
        return player;
    }
}