using System.Drawing;
using System.Numerics;
using System.Reflection.Metadata;

public static class Print
{
    public static string playerName = "";

    // 현재 가능한 행동 목록 출력
    public static void AbleInputMenu(List<PlayerAction> inputActions, bool clear = false)
    {
        if (clear)
            Console.Clear();

        string ableActions = "| ";

        Console.WriteLine();
        SingleLine();
        ColorText("> Select", ConsoleColor.DarkGray, true);
        // 많아도 1~0까지만 쓸거야 너무 커지지만 마
        for (int i = 0; i < inputActions.Count; i++)
        {
            ableActions = ableActions + (i + 1).ToString() + "." + GetAbleActionName(inputActions[i]) + " | ";
        }

        Console.WriteLine(ableActions);
        SingleLine();
    }

    public static void AbleInputMenu(string[] inputActions, bool clear = false)
    {
        string ableActions = "| ";

        if (clear)
            Console.Clear();
        Console.WriteLine();
        SingleLine();
        for (int i = 0; i < inputActions.Length; i++)
        {
            ableActions = ableActions + (i + 1).ToString() + ". " + inputActions[i] + " | ";
        }

        Console.WriteLine(ableActions);
        SingleLine();
        Console.WriteLine();
    }


    // 그냥 아이템 리스트만 보여주는 거
    // 필요할 때가 있겠지...
    public static void ShopItemList(List<Item> itemList, bool buyMode = false)
    {
        Console.Clear();
        DoubleLine();
        if (itemList.Count == 0)
        {
            Console.WriteLine("아이템이 없습니다.");
        }
        else
        {
            for (int i = 0; i < itemList.Count; i++)
            {
                string itemInfo = PaddingRight($"({i + 1})", 5);

                int price = itemList[i].price;

                if (buyMode == false)
                    price = (int)(price * 0.85);
                itemInfo += PaddingRight(price + "골드", 10);
                itemInfo += "| ";

                itemInfo += PaddingRight(itemList[i].name, 22);
                itemInfo += "| ";

                itemInfo += PaddingRight(itemList[i].GetViewingInfo(true), 16);
                itemInfo += "| " + itemList[i].infoMsg;

                Console.WriteLine($"{itemInfo}");
            }
        }

        DoubleLine();
    }

    // 장비된 아이템 보여주는 거
    public static void ItemList(List<Item> items, Player player, bool showGold= true)
    {
        Console.Clear();

        if (items.Count == 0)
        {
            Console.WriteLine("가진 아이템이 없습니다.");
        }
        else
        {
            ColorText("[아이템 목록]", ConsoleColor.Yellow, true);
            for (int i = 0; i < items.Count; i++)
            {
                string itemInfo = PaddingRight($"({i + 1})", 5);

                string nextInfo = "";

                bool equipped = false;
                if (player.equipSlot.EquipCheck(items[i].id))
                {
                    nextInfo += "[E]";
                    equipped =  true;
                }

                itemInfo += PaddingRight(nextInfo + items[i].name, 24);
                itemInfo += "| ";

                itemInfo += PaddingRight(items[i].GetViewingInfo(), 16);
                itemInfo += "| " + items[i].infoMsg;

                if (equipped)
                {
                    ColorText(itemInfo, ConsoleColor.Cyan, true);
                }
                else
                {
                    Console.WriteLine($"{itemInfo}");
                }
            }

            if (showGold)
            {
                SingleLine();
                Console.WriteLine($"소지 골드 : {player.gold}");    
            }
            
        }
    }

    public static void InventoryEquipment(List<Equipment> equipments, Player player)
    {
        Console.Clear();

        if (equipments.Count == 0)
        {
            Console.WriteLine("가진 장비가 없습니다.");
        }
        else
        {
            ColorText("[장비 목록]", ConsoleColor.Yellow, true);
            for (int i = 0; i < equipments.Count; i++)
            {
                string itemInfo = PaddingRight($"({i + 1})", 5);

                string nextInfo = "";

                bool equipped = false;
                if (player.equipSlot.EquipCheck(equipments[i].id))
                {
                    nextInfo += "[E]";
                    equipped =  true;
                }

                itemInfo += PaddingRight(nextInfo + equipments[i].name, 24);
                itemInfo += "| ";

                itemInfo += PaddingRight(equipments[i].GetViewingInfo(), 16);
                itemInfo += "| " + equipments[i].infoMsg;

                if (equipped)
                {
                    ColorText(itemInfo, ConsoleColor.Cyan, true);
                }
                else
                {
                    Console.WriteLine($"{itemInfo}");
                }
            }
        }
    }

    public static void LevelUp(string name, int level)
    {
        Console.Clear();
        ColorText(name, ConsoleColor.Green, false);
        Console.Write("(은)는 레벨 ");
        ColorText(level.ToString(), ConsoleColor.Green, false);
        Console.Write("(이)가 되었다.");
        Console.WriteLine();
    }

    public static void FriendList(Player player)
    {
        Console.Clear();

        DoubleLine();
        Console.WriteLine("[친구 목록]");

        if (player.friends.Count <= 0)
        {
            Console.WriteLine("친구가 없습니다.");
        }
        else
        {
            for (int i = 0; i < player.friends.Count; i++)
            {
                string characterInfo = PaddingRight($"({i + 1})", 5);

                Friend friend = player.friends[i];
                characterInfo += (PaddingRight(friend.name, 24) + "| ");
                characterInfo += (PaddingRight($"레벨 {friend.level}({friend.exp}/{friend.level * 10})", 14) + "| ");
                characterInfo += (PaddingRight($"체력 {friend.hp}/{friend.maxHp}", 12) + "| ");
                characterInfo += (PaddingRight($"스테미나 {friend.stamina}/{friend.maxStamina}", 16) + "| ");
                string nextInfo = $"공격력 {friend.atk}";
                if (friend.GetEquipAtk() > 0)
                    nextInfo += $"+({friend.GetEquipAtk()})";
                characterInfo += (PaddingRight(nextInfo, 14) + "| ");

                nextInfo = $"방어력 {friend.def}";
                if (friend.GetEquipDef() > 0)
                    nextInfo += $"+({friend.GetEquipDef()})";
                characterInfo += PaddingRight(nextInfo, 14);

                Console.WriteLine(characterInfo);
            }
        }

        DoubleLine();
    }

    // 예쁜 패딩 하기
    /// <summary>
    /// 
    /// </summary>
    /// <param name="length"> 해당항목 전체 길이 </param>
    static string PaddingRight(string text, int length)
    {
        int width = 0;
        // strin
        foreach (char c in text)
        {
            // 한글 유니코드 확인
            if (c >= 0xAC00 && c <= 0xD7A3)
            {
                width += 2;
            }
            else if (Char.GetUnicodeCategory(c) == System.Globalization.UnicodeCategory.OtherSymbol) //이모지
            {
                width += 2;
            }
            else
            {
                width += 1;
            }
        }

        int padding = length - width;
        if (padding > 0)
        {
            return text + new string(' ', padding);
        }


        return text;
    }

    // 선택 불가능한 숫자 입력
    public static void WrongNumKey(int maxNum)
    {
        //Console.SetCursorPosition(0, Console.CursorTop - 1);

        Console.WriteLine();
        if (maxNum == 1)
        {
            ColorText("1", ConsoleColor.Red);
        }
        else
        {
            ColorText($"1~{maxNum}", ConsoleColor.Red);
        }

        Console.Write("번을 입력해 주세요.\n");
    }

    // 숫자키가 입력되지 않았을 경우
    public static void WrongKey()
    {
        Console.Write("\n잘못 입력하였습니다.");
        ColorText("\n숫자 키", ConsoleColor.Red);
        Console.Write("를 입력해 주세요.\n");
    }

    // Enter 키 입력 문구 출력
    public static void EnterKeyInput()
    {
        //Console.WriteLine();
        ColorText("> Enter", ConsoleColor.DarkGray, true);
    }


    // InputAction 의 프린트 이름
    public static string GetAbleActionName(PlayerAction playerAction)
    {
        // 액션 이름 가져오기
        string actionName;
        if (TextData.BaseTable.actionName.TryGetValue(playerAction.ToString(), out actionName))
        {
            return actionName;
        }

        return "";
    }

    // 장비 번호 입력 문구 출력
    public static void InputEnterNumber(string info)
    {
        Console.WriteLine();
        SingleLine();
        Console.WriteLine(info);
        Console.WriteLine("0.뒤로가기");
        SingleLine();
    }

    // 장비 알림 문구 출력
    public static void Equip(string equipment, bool isEquip = true)
    {
        if (isEquip == true)
            Console.WriteLine($"{equipment} 을(를) 장착했습니다.");
        else

            Console.WriteLine($"{equipment} 을(를) 해제했습니다.");
    }

    // 글자 색 변경
    /// <summary>
    /// 줄바꿈을 하지 않으니 필요 시 출력 문자 내 \n 먼저 입력 필요 
    /// </summary>
    /// <param name="lineBreak">출력 후 줄바꿈 할 건지. 기본 false</param>
    static void ColorText(string text, ConsoleColor color, bool lineBreak = false)
    {
        Console.ForegroundColor = color;
        Console.Write(text);
        Console.ResetColor();

        if (lineBreak)
            Console.WriteLine();
    }

    public static void ColorText(string text, string colorText, ConsoleColor color, bool isClear = true,
        bool                            lineBreak = true)
    {
        string[] split = text.Split('@');

        if (split.Length < 2)
            return;

        if (isClear)
            Console.Clear();

        Console.Write(split[0]);
        ColorText(colorText, color);
        Console.Write(split[1]);

        if (lineBreak)
            Console.WriteLine();
    }

    public static void SelectPlace()
    {
        Console.WriteLine(@".-'\");
        Console.WriteLine(@"   .-'  `/\");
        Console.WriteLine(@".-'      `/\");
        Console.WriteLine(@"\         `/\");
        Console.WriteLine(@" \         `/\");
        Console.WriteLine(@"  \    _-   `/\       _.--.");
        Console.WriteLine(@"   \    _-   `/`-..--\     )");
        Console.WriteLine(@"    \    _-   `,','  /    ,')");
        Console.WriteLine(@"     `-_   -   ` -- ~   ,','");
        Console.WriteLine(@"      `-              ,','");
        Console.WriteLine(@"       \,--.    ____==-~");
        Console.WriteLine(@"        \   \_-~\");
        Console.WriteLine(@"         `_-~_.-'");
        Console.WriteLine(@"          \-~");
    }

    // 타이틀 출력
    public static void Title()
    {
        Console.Clear();
        Console.WriteLine();
        Console.WriteLine(" _______        __                 __         __ ");
        Console.WriteLine("|    ___|.----.|__|.-----.-----.--|  |.-----.|  |");
        Console.WriteLine("|    ___||   _||  ||  -__|     |  _  ||__ --||__|");
        Console.WriteLine("|___|    |__|  |__||_____|__|__|_____||_____||__|");
        Console.WriteLine("  ___        __                 __ _______ __    ");
        Console.WriteLine(".'  _|.----.|__|.-----.-----.--|  |     __|  |   ");
        Console.WriteLine("|   _||   _||  ||  -__|     |  _  |__     |__|   ");
        Console.WriteLine("|__|  |__|  |__||_____|__|__|_____|_______|__|   ");
        Console.WriteLine("                                                 ");

    }

    public static void BaseScene()
    {
        Console.Clear();
        Console.WriteLine(@"
                                 _
                       .-.      / \        _
           ^^         /   \    /^./\__   _/ \
         _        .--'\/\_ \__/.      \ /    \  ^^  ___
        / \_    _/ ^      \/  __  :'   /\/\  /\  __/   \
       /    \  /    .'   _/  /  \   ^ /    \/  \/ .`'\_/\
      /\/\  /\/ :' __  ^/  ^/    `--./.'  ^  `-.\ _    _:\ _
     /    \/  \  _/  \-' __/.' ^ _   \_   .'\   _/ \ .  __/ \
   /\  .-   `. \/     \ / -.   _/ \ -. `_/   \ /    `._/  ^  \
  /  `-.__ ^   / .-'.--'    . /    `--./ .-'  `-.  `-. `.  -  `.
@/        `.  / /      `-.   /  .-'   / .   .'   \    \  \  .-  \%
@(88%@)@%% @)&@&(88&@.-_=_-=_-=_-=_-=_.8@% &@&&8(8%@%8)(8@%8 8%@)%
@88:::&(&8&&8::JGS:&`.~-_~~-~~_~-~_~-~~=.'@(&%::::%@8&8)::&#@8::::
`::::::8%@@%:::::@%&8:`.=~~-.~~-.~~=..~'8::::::::&@8:::::&8::::::'
 `::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::'");

    }

    // TextData 의 스크립트 출력
    public static void OutputDialogue(string text, int? num = null, bool clear = true)
    {
        if (clear)
            Console.Clear();

        // 플레이어 이름 들어가야 하는 부분이면 교체
        text = text.Replace("#", playerName);

        // 골드나 데미지같은 숫자 출력 필요 시
        text = num.HasValue ? text.Replace("@", num.Value.ToString()) : text;

        string[] splitText = text.Split(new char[] { '[', ']' });


        if (splitText.Length == 1)
            Console.WriteLine(text);
        else
        {
            switch (splitText[1])
            {
                case "d":
                    ColorText(splitText[2], ConsoleColor.DarkGray, true);
                    break;

                case "y":
                    ColorText(splitText[2], ConsoleColor.Yellow, true);
                    break;

                case "r":
                    ColorText(splitText[2], ConsoleColor.Red, true);
                    break;
            }
        }
    }

    public static void OutputDialogue(string name, string text, int? gold = null, bool clear = true)
    {
        if (clear)
            Console.Clear();

        Console.Write("[");
        ColorText(name, ConsoleColor.Blue);
        Console.Write("]\n");
        OutputDialogue(text, gold, false); // 이미 지웠으니까 내용만 넘겨줘
    }


    public static void CharacterShowInfo(Character character, bool isClear = true)
    {
        if (isClear)
            Console.Clear();

        if (character as Player != null)
        {
            PlayerShowInfo(character as Player);
            return;
        }

        DoubleLine();
        Console.WriteLine(PaddingRight("이름", 10) + $": [{character.name}]");
        Console.WriteLine(PaddingRight("체력", 10) + $": {character.hp} / {character.maxHp}");
        Console.WriteLine(PaddingRight("공격력", 10) + $": {character.atk}");
        Console.WriteLine(PaddingRight("방어력", 10) + $": {character.def}");
        DoubleLine();
    }

    static void PlayerShowInfo(Player player)
    {
        DoubleLine();

        Console.WriteLine(PaddingRight("이름", 10) + $": [{player.name}]");
        Console.WriteLine(PaddingRight("레벨", 10) + $": {player.level} ({player.exp} / {player.level * 10})");

        Console.WriteLine(PaddingRight("직업", 10) + $": {player.job.ToString()}");
        SingleLine();
        Console.WriteLine(PaddingRight("체력", 10) + $": {player.hp} / {player.maxHp}");
        Console.WriteLine(PaddingRight("스테미나", 10) + $": {player.stamina} / {player.maxStamina}");

        Console.Write(PaddingRight("친화율", 10) + $": {player.fp:F2}%");
        if (player.GetEquipFp() > 0)
            Console.Write($" + ({player.GetEquipFp()}%)");

        Console.WriteLine();
        Console.Write(PaddingRight("친화력", 10) + $": {player.friendlyAbility}");
        if (player.GetEquipFriendlyAbility() > 0)
            Console.Write($" + ({player.GetEquipFriendlyAbility()})");

        Console.WriteLine();
        Console.Write(PaddingRight("공격력", 10) + $": {player.atk}");
        if (player.GetEquipAtk() > 0)
            Console.Write($" + ({player.GetEquipAtk()})");

        Console.WriteLine();
        Console.Write(PaddingRight("방어력", 10) + $": {player.def}");
        if (player.GetEquipDef() > 0)
            Console.Write($" + ({player.GetEquipDef()})");

        Console.WriteLine();
        Console.WriteLine(PaddingRight("속도", 10) + $": {player.speed}");
        if (player.GetEquipSpeed() > 0)
        {
            Console.Write($" + ({player.GetEquipSpeed()})");
            Console.WriteLine();
        }

        DoubleLine();
    }

    public static void PlayerInfoEncounter(Player player)
    {
        Console.WriteLine($"[{player.name}]");
        Console.WriteLine(PaddingRight("체력", 10) + $": {player.hp} / {player.maxHp}");
        Console.Write(PaddingRight("공격력", 10) + $": {player.atk}");
        if (player.GetEquipAtk() > 0)
            Console.Write($" + ({player.GetEquipAtk()})");
        Console.WriteLine();
        Console.Write(PaddingRight("방어력", 10) + $": {player.def}");
        if (player.GetEquipDef() > 0)
            Console.Write($" + ({player.GetEquipDef()})");
        
        Console.WriteLine();
        Console.Write(PaddingRight("친화율", 10) + $": {player.fp:F2}%");
        if (player.GetEquipFp() > 0)
            Console.Write($" + ({player.GetEquipFp()}%)");

        Console.WriteLine();
        Console.Write(PaddingRight("친화력", 10) + $": {player.friendlyAbility}");
        if (player.GetEquipFriendlyAbility() > 0)
            Console.Write($" + ({player.GetEquipFriendlyAbility()})");
    }

    public static void PlayerInfoDungeon(Player player)
    {
        Console.WriteLine($"[{player.name}와 친구들]");
        Console.Write(PaddingRight("총 체력", 10) + $": {player.GetTotalHp()}/{player.GetTotalMaxHp()}");
        WriteLine($" ({player.name}의 체력 : {player.hp}/{player.maxHp})",false,ConsoleColor.DarkGray);
        Console.WriteLine(PaddingRight("총 공격력", 10) + $": {player.GetTotalAtk()}");
        Console.WriteLine(PaddingRight("총 방어력", 10) + $": {player.GetTotalDef()}");
        
        Console.Write(PaddingRight("친화율", 10) + $": {player.fp:F2}%");
        if (player.GetEquipFp() > 0)
            Console.Write($" + ({player.GetEquipFp()}%)");

        Console.WriteLine();
        Console.Write(PaddingRight("친화력", 10) + $": {player.friendlyAbility}");
        if (player.GetEquipFriendlyAbility() > 0)
            Console.Write($" + ({player.GetEquipFriendlyAbility()})");
        
        Console.WriteLine();
        Console.WriteLine($"남은 친구들 : {player.GetAliveFriendsCount()}/{player.friends.Count}");
        DoubleLine();
    }

    public static void FriendInfoEncounter(Friend friend)
    {
        DoubleLine();
        Console.WriteLine($"[Lv.{friend.level} | {friend.name}]");
        Console.WriteLine(PaddingRight("체력", 10) + $": {friend.hp} / {friend.maxHp}");
        Console.WriteLine(PaddingRight("공격력", 10) + $": {friend.atk}");
        Console.WriteLine(PaddingRight("방어력", 10) + $": {friend.def}");
        Console.WriteLine(PaddingRight("친화율", 10) + $": {friend.fp:F2}%");
        Console.WriteLine(PaddingRight("호감도", 10) + $": {friend.likeability}");
        DoubleLine();
    }

    public static void TotalStat(Player player)
    {
        ColorText("[총 전투력] @", $" {player.name}(과)와 친구들의 전투력의 합", ConsoleColor.DarkGray, false);
        Console.WriteLine(
            $"던전 레벨 척도: {player.GetAverageLevel()} | 총 공격력 : {player.GetTotalAtk()} | 총 방어력 : {player.GetTotalDef()}");
    }

    public static void Damage(Character attacker, Character defender, int damage)
    {
        ColorText("@(이)가", attacker.name, ConsoleColor.DarkRed, true, false);
        ColorText("@에게", defender.name, ConsoleColor.DarkRed, false, false);
        ColorText("@의 데미지!", damage.ToString(), ConsoleColor.Red, false);
    }
    
    public static void Damage(string attacker, string defender, int damage)
    {
        ColorText("@(이)가", attacker, ConsoleColor.DarkRed, true, false);
        ColorText("@에게", defender, ConsoleColor.DarkRed, false, false);
        ColorText("@의 데미지!", damage.ToString(), ConsoleColor.Red, false);
    }

    
    public static void WriteLine(string text, bool isClear = true, ConsoleColor color = ConsoleColor.White)
    {
        if (isClear)
            Console.Clear();

        if (color == ConsoleColor.White)
            Console.WriteLine(text);
        else
        {
            ColorText(text, color, true);
        }
    }

    public static void Dungeon(Dungeon dungeon)
    {
        DoubleLine();
        for (int i = 0; i < dungeon.dungeonRooms.Length; ++i)
        {
            for (int j = 0; j < dungeon.dungeonRooms[i].Length; ++j)
            {
                if (new Vector2(i, j) == dungeon.playerPos)
                {
                    ColorText("● ", ConsoleColor.Cyan, false);
                    continue;
                }
                
                if (i == 0 && j == 0)
                {
                    Console.Write("○ ");
                    continue;
                }

                if (i == dungeon.dungeonRooms[i].Length - 1 && j == dungeon.dungeonRooms[i].Length - 1)
                {
                    Console.Write("◎ ");
                    continue;
                }

                if (dungeon.dungeonRooms[i][j] != DungeonRoomState.Empty)
                {
                    Console.Write("● ");
                }
                else
                {
                    Console.Write("○ ");
                }
            }
            Console.WriteLine();
        }
        SingleLine();
        Console.WriteLine($"남은 이동 횟수 : {dungeon.remainMoveCount}");
        Console.WriteLine($"누적 골드 : {dungeon.gold} | 누적 경험치 : {dungeon.exp} | 모인 친구 : {dungeon.friends.Count}");
        WriteLine("> 방향키로 이동할 수 있습니다. | ◎ : 출구", false,ConsoleColor.DarkGray);
        DoubleLine();
    }

public static void SelectDungeon(Player player)
    {
        Console.WriteLine();
        Console.WriteLine("           ,    ,    /\\   /\\             /(   )\\");
        Console.WriteLine("          /( /\\ )\\  _\\ \\_/ /_            \\ \\_/ /   , /\\ ,");
        Console.WriteLine("          |\\_||_/| < \\_   _/ >           /_   _\\  /| || |\\");
        Console.WriteLine("          \\______/  \\|0   0|/           | \\> </ | |\\_||_/|");
        Console.WriteLine("            _\\/_   _(_  ^  _)_          (_  ^  _)  \\____/");
        Console.WriteLine("           ( () ) /`\\|V\"\"\"V|/`\\       /`\\|IIIII|/`\\ _\\/_");
        Console.WriteLine("             {}   \\  \\_____/  /       \\  \\_____/  /  ()");
        Console.WriteLine("             ()   /\\   )=(   /\\       /\\   )=(   /\\  ()");
        Console.WriteLine("             {}  /  \\_/\\=/\\_/  \\     /  `-.\\=/.-'  \\ ()");
        Console.WriteLine();
        
        DoubleLine();
        ColorText("@ 던전에서 나타나는 친구들은 던전 밖 친구들과 달리 강력합니다.","[주의]",ConsoleColor.Red,false);
        Console.WriteLine($"[총 방어력 입장 제한] 쉬움 : {DefaultSettings.dungeonEasyDefLimit}▲ | 보통 : {DefaultSettings.dungeonNormalLimit}▲ | 어려움 : {DefaultSettings.dungeonHardLimit}▲");
        SingleLine();
        TotalStat(player);
        DoubleLine();
    }

    public static void Town()
    {
        // 퍼온 아스키 아트 > < 
        Console.WriteLine("                                    +              #####");
        Console.WriteLine("                                   / \\");
        Console.WriteLine(" _____        _____     __________/ o \\/\\_________      _________");
        Console.WriteLine("|o o o|_______|    |___|               | | # # #  |____|o o o o  | /\\");
        Console.WriteLine("|o o o|  * * *|: ::|. .|               |o| # # #  |. . |o o o o  |//\\\\");
        Console.WriteLine("|o o o|* * *  |::  |. .| []  []  []  []|o| # # #  |. . |o o o o  |((|))");
        Console.WriteLine("|o o o|**  ** |:  :|. .| []  []  []    |o| # # #  |. . |o o o o  |((|))");
        Console.WriteLine("|_[]__|__[]___|_||_|__<|____________;;_|_|___/\\___|_.|_|____[]___| |");
    }

    public static void DungeonClear()
    {
        Console.Clear();
        Console.WriteLine(@"________                                            ");
        Console.WriteLine(@"\______ \  __ __  ____    ____   ____  ____   ____  ");
        Console.WriteLine(@" |    |  \|  |  \/    \  / ___\_/ __ \/  _ \ /    \ ");
        Console.WriteLine(@" |    `   \  |  /   |  \/ /_/  >  ___(  <_> )   |  \");
        Console.WriteLine(@"/_______  /____/|___|  /\___  / \___  >____/|___|  /");
        Console.WriteLine(@"        \/           \//_____/      \/           \/ ");
        Console.WriteLine(@"_________ .____     ___________   _____ __________  ");
        Console.WriteLine(@"\_   ___ \|    |    \_   _____/  /  _  \\______   \ ");
        Console.WriteLine(@"/    \  \/|    |     |    __)_  /  /_\  \|       _/ ");
        Console.WriteLine(@"\     \___|    |___  |        \/    |    \    |   \ ");
        Console.WriteLine(@" \______  /_______ \/_______  /\____|__  /____|_  / ");
        Console.WriteLine(@"        \/        \/        \/         \/       \/  ");
    }

    public static void DungeonFail()
    {
        Console.Clear();
        Console.WriteLine(@"            ('-.                        ");
        Console.WriteLine(@"           ( OO ).-.                    ");
        Console.WriteLine(@"   ,------./ . --. /  ,-.-')  ,--.      ");
        Console.WriteLine(@"('-| _.---'| \-.  \   |  |OO) |  |.-')  ");
        Console.WriteLine(@"(OO|(_\  .-'-'  |  |  |  |  \ |  | OO ) ");
        Console.WriteLine(@"/  |  '--.\| |_.'  |  |  |(_/ |  |`-' | ");
        Console.WriteLine(@"\_)|  .--' |  .-.  | ,|  |_.'(|  '---.' ");
        Console.WriteLine(@"  \|  |_)  |  | |  |(_|  |    |      |  ");
        Console.WriteLine(@"   `--'    `--' `--'  `--'    `------'  ");
    }

    static void SingleLine()
    {
        Console.WriteLine(
            "--------------------------------------------------------------------------------------------");
    }

    static void DoubleLine()
    {
        Console.WriteLine(
            "============================================================================================");
    }

    public static void OutputRandomDialogueOnce(List<string> dialogues)
    {
        Random rnd = new Random();
        Print.OutputDialogue(dialogues[rnd.Next(dialogues.Count)]);
    }

    public static void OutputRandomDialogueOnce(string name, List<string> dialogues)
    {
        Random rnd = new Random();
        Print.OutputDialogue(name, dialogues[rnd.Next(dialogues.Count)]);
    }

    public static void OutputRandomDialogueOnceSubject(string subject, List<string> dialogues,
        ConsoleColor                                          color = ConsoleColor.DarkRed)
    {
        Console.Clear();

        Random rnd = new Random();

        ColorText(subject, color);
        Console.Write(dialogues[rnd.Next(dialogues.Count)]);
        Console.WriteLine();
    }
}