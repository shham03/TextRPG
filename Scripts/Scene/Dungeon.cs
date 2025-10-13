using System.Numerics;

public class Dungeon
{
    DungeonType dungeonType=DungeonType.Easy;
    public DungeonRoomState[][] dungeonRooms { get; private set; }

    // 플레이어 위치 튜플 써보기
    public Vector2 playerPos;

    public int remainMoveCount { get; private set; }

    private int minGold;
    private int maxGold;


    public int gold { get; private set; }
    public int exp  { get; private set; }

    public List<Friend> friends { get; private set; }

    public Dungeon()
    {
    }

    public Dungeon(DungeonType type)
    {
        dungeonType = type;
        playerPos = new(0, 0);

        int dungeonRoomLength = 3;
        minGold = 10;
        maxGold = 30;

        if (type == DungeonType.Normal)
        {
            dungeonRoomLength = 5;
            maxGold           = 50;
        }
        else if (type == DungeonType.Hard)
        {
            dungeonRoomLength = 8;
            minGold           = 50;
            maxGold           = 100;
        }

        int eventCount = dungeonRoomLength - 1;
        remainMoveCount = (dungeonRoomLength - 1) * 4;

        dungeonRooms = new DungeonRoomState[dungeonRoomLength][];
        for (int i = 0; i < dungeonRooms.Length; i++)
            dungeonRooms[i] = new DungeonRoomState[dungeonRoomLength];

        dungeonRooms[0][0]                                         = DungeonRoomState.Start;
        dungeonRooms[dungeonRoomLength - 1][dungeonRoomLength - 1] = DungeonRoomState.Exit;


        Random rnd         = new Random();
        int    placedEvent = 0;
        for (int i = 0; i < dungeonRoomLength; i++)
        {
            for (int j = 0; j < dungeonRoomLength; j++)
            {
                if ((i == 0 && j == 0) || (i == dungeonRoomLength - 1 && j == dungeonRoomLength - 1))
                    continue;

                if (placedEvent < eventCount)
                {
                    dungeonRooms[i][j] =  (rnd.Next(2) == 0) ? DungeonRoomState.Gold : DungeonRoomState.Encounter;
                    placedEvent        += 1;
                }
            }

            if (placedEvent == eventCount)
                break;
        }

        int roomLength = dungeonRoomLength * dungeonRoomLength - 1;
        for (int i = 1; i < roomLength; ++i)
        {
            int row = i / dungeonRoomLength;
            int col = i % dungeonRoomLength;

            int randomPos = rnd.Next(i, roomLength - 1);
            int randomRow = randomPos / dungeonRoomLength;
            int randomCol = randomPos % dungeonRoomLength;

            (dungeonRooms[randomRow][randomCol], dungeonRooms[row][col])
                = (dungeonRooms[row][col], dungeonRooms[randomRow][randomCol]);
        }
    }

    public void DungeonScene(Game game)
    {
        Random rnd = new Random();

        gold    = 0;
        exp     = 0;
        friends = new List<Friend>();
        
        Vector2 prePlayerPos = playerPos;

        while (true)
        {
            Console.Clear();
            Print.Dungeon(this);

            ConsoleKey direction = InputAct.InputArrow();

            switch (direction)
            {
                case ConsoleKey.UpArrow:
                    playerPos.X = playerPos.X - 1 < 0 ? playerPos.X : playerPos.X - 1;
                    break;
                case ConsoleKey.DownArrow:
                    playerPos.X = playerPos.X + 1 >= dungeonRooms.Length ? playerPos.X : playerPos.X + 1;
                    break;
                case ConsoleKey.LeftArrow:
                    playerPos.Y = playerPos.Y - 1 < 0 ? playerPos.Y : playerPos.Y - 1;
                    break;
                case ConsoleKey.RightArrow:
                    playerPos.Y = playerPos.Y + 1 >= dungeonRooms.Length ? playerPos.Y : playerPos.Y + 1;
                    break;
            }
            
            if(prePlayerPos ==  playerPos)
                continue;
            else
                remainMoveCount -= 1;

            prePlayerPos = playerPos;
            
            Console.Clear();
            Print.Dungeon(this);
            
            if (remainMoveCount == 0)
            {
                if (dungeonRooms[(int)playerPos.X][(int)playerPos.Y] != DungeonRoomState.Exit)
                {
                    Print.WriteLine("더 이상 이동할 수 없습니다.", false, ConsoleColor.Red);
                    InputAct.EnterKeyInput();
                    // 공략 실패
                    
                    Print.DungeonFail();
                    Print.WriteLine("모아둔 골드, 경험치를 잃습니다.",false);
                    Print.WriteLine("던전에서 만난 친구들이 떠납니다.",false);
                    InputAct.EnterKeyInput();
                    
                    break;
                }
            }


            if (dungeonRooms[(int)playerPos.X][(int)playerPos.Y] == DungeonRoomState.Gold)
            {
                int addedGold = rnd.Next(minGold, maxGold);
                Print.ColorText("@골드를 찾았다!", addedGold.ToString(), ConsoleColor.Yellow, false);
                InputAct.EnterKeyInput();

                gold += addedGold;

                dungeonRooms[(int)playerPos.X][(int)playerPos.Y] = DungeonRoomState.Empty;
            }
            else if (dungeonRooms[(int)playerPos.X][(int)playerPos.Y] == DungeonRoomState.Encounter)
            {
                Friend encounterFriend = GameScene.EncounterScene(game, true, dungeonType);

                dungeonRooms[(int)playerPos.X][(int)playerPos.Y] = DungeonRoomState.Empty;

                if (encounterFriend == null)
                {
                    if (friends.Count > 0)
                    {
                        Print.ColorText("@(이)가 당신을 안전한 곳으로 데리고 왔다.", Util.RandomPick(friends).name, ConsoleColor.Green);
                    }
                    else
                    {
                        Print.WriteLine("힘겹게 몸을 이끌어 안전한 곳으로 대피했다.");
                    }

                    game.player.Heal(game.player.maxHp / 2);
                    playerPos = new Vector2(0, 0);
                    InputAct.EnterKeyInput();

                    Print.WriteLine("대피하며 모아둔 골드, 경험치를 잃었다.");
                    gold = 0;
                    exp  = 0;
                    InputAct.EnterKeyInput();

                    if (friends.Count > 0)
                    {
                        Print.WriteLine("던전에서 만난 친구들이 떠났다.");
                        friends.Clear();
                        InputAct.EnterKeyInput();
                    }
                }
                else
                {
                    // 무찌른 던전 friends에 넣어놓기
                    exp += encounterFriend.exp;
                    encounterFriend.AddExp(-encounterFriend.exp);

                    gold += encounterFriend.gold;
                    encounterFriend.AddGold(-encounterFriend.gold);

                    if (encounterFriend.isFriend())
                    {
                        friends.Add(encounterFriend);
                        Print.ColorText("@(은)는 우리의 던전을 나갈 때까지 함께하기로 했다.",encounterFriend.name, ConsoleColor.Green);
                        InputAct.EnterKeyInput();

                    }
                    else
                    {
                        Print.ColorText("@(은)는 가루가 되어 사라졌다.",encounterFriend.name, ConsoleColor.DarkRed);
                        InputAct.EnterKeyInput();
                    }
                    
                    Print.WriteLine($"{encounterFriend.name}의 골드와 경험치를 모아두었다.");
                    InputAct.EnterKeyInput();
                }
            }
            else if (dungeonRooms[(int)playerPos.X][(int)playerPos.Y] == DungeonRoomState.Exit)
            {
                // 모아놓은 골드, 경험치 2배로 받기 / 모두 친구 되기
                Print.DungeonClear();
                
                Print.WriteLine("모아둔 골드와 경험치를 2배로 얻습니다.",false);
                Print.WriteLine($"골드 : {gold*2} | 경험치 : {exp*2}",false);
                
                InputAct.EnterKeyInput();
                
                game.player.AddGold(gold * 2);

                if (game.player.AddExp(exp * 2))
                {
                    Print.LevelUp(game.player.name, game.player.level);
                    InputAct.EnterKeyInput();
                }

                for (int i = 0; i < friends.Count; ++i)
                {
                    game.player.AddFriend(friends[i],false);
                    Print.ColorText("@가 친구가 되었습니다.", friends[i].name, ConsoleColor.Green);
                    InputAct.EnterKeyInput();
                }
                break;
            }
        }
    }
}

public enum DungeonType
{
    Easy,
    Normal,
    Hard,
}

public enum DungeonRoomState
{
    Empty,
    Start,
    Gold,
    Encounter,
    Exit,
}