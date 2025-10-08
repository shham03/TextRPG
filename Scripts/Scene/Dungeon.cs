using System.Numerics;

public class Dungeon
{
    public DungeonRoomState[][] dungeonRooms { get; private set; }

    // 플레이어 위치 튜플 써보기
    public Vector2 playerPos;

    public int remainMoveCount { get; private set; }

    private int minGold;
    private int maxGold;

    public Dungeon()
    {
    }

    public Dungeon(DungeonType type)
    {
        playerPos = new(0, 0);

        int dungeonRoomLength = 3;
        minGold = 10;
        maxGold = 50;

        if (type == DungeonType.Normal)
        {
            dungeonRoomLength = 5;
            maxGold           = 100;
        }
        else if (type == DungeonType.Hard)
        {
            dungeonRoomLength = 8;
            minGold           = 100;
            maxGold           = 200;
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
        int gold = 0;
        int exp  = 0;

        List<Friend> friends = new List<Friend>();

        Random rnd = new Random();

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

            remainMoveCount -= 1;
            
            Console.Clear();
            Print.Dungeon(this);



            if (remainMoveCount == 0)
            {
                if (dungeonRooms[(int)playerPos.X][(int)playerPos.Y] != DungeonRoomState.Exit)
                {
                    
                    Print.WriteLine("클리어 실패!",false);
                    InputAct.EnterKeyInput();
                    // 공략 실패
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
                Friend encounterFriend = GameScene.EncounterScene(game, true);
                
                dungeonRooms[(int)playerPos.X][(int)playerPos.Y] = DungeonRoomState.Empty;

                if (encounterFriend == null)
                {
                    playerPos = new Vector2(0, 0);
                }
                else
                {
                    // 무찌른 던전 friends에 넣어놓기
                    friends.Add(encounterFriend);
                }
            }
            else if (dungeonRooms[(int)playerPos.X][(int)playerPos.Y] == DungeonRoomState.Exit)
            {
                Print.WriteLine("던전을 클리어!",false);
                InputAct.EnterKeyInput();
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