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
    public static void ItemList(List<Item> itemList)
    {
        Console.Clear();

        if (itemList.Count == 0)
        {
            Console.WriteLine("가진 아이템이 없습니다.");
        }
        else
        {
            Console.WriteLine("[아이템 목록]");
            for (int i = 0; i < itemList.Count; i++)
            {
                string itemInfo = $"({i + 1}) " + itemList[i].name.PadRight(5) + "|".PadRight(5);
                itemInfo += itemList[i].GetViewingInfo().PadRight(5) + "|".PadLeft(5);
                itemInfo += " " + itemList[i].infoMsg;

                Console.WriteLine($"{itemInfo}");
            }
        }
    }

    // 장비된 아이템 보여주는 거
    public static void ItemListWithEquipment(Player player)
    {
        Console.Clear();

        if (player.inventory.Count == 0)
        {
            Console.WriteLine("가진 아이템이 없습니다.");
        }
        else
        {
            ColorText("[아이템 목록]", ConsoleColor.Yellow, true);
            for (int i = 0; i < player.inventory.Count; i++)
            {
                string itemInfo = $"({i + 1}) ";

                string nextInfo = "";

                if (player.inventory[i] == player.equippedArmor || player.inventory[i] == player.equippedWeapon)
                    nextInfo += "[E]";

                itemInfo += PaddingRight(nextInfo + player.inventory[i].name, 16);
                itemInfo += "| ";

                itemInfo += PaddingRight(player.inventory[i].GetViewingInfo(), 16);
                itemInfo += "| " + player.inventory[i].infoMsg;

                Console.WriteLine($"{itemInfo}");
            }

            SingleLine();
            Console.WriteLine($"소지 골드 : {player.gold}");
        }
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
        string wrongString = "";
        if (maxNum == 1)
        {
            wrongString += "1번을 입력해 주세요.";
        }
        else
        {
            wrongString += $"1~{maxNum}번을 입력해 주세요.";
        }

        Console.WriteLine($"\n{wrongString}");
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
        Console.WriteLine();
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
    public static void EquipInput()
    {
        Console.WriteLine();
        SingleLine();
        Console.WriteLine("장비 및 장비 해제 할 아이템 번호를 입력하고 Enter를 입력해 주세요.");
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
    public static void ColorText(string text, ConsoleColor color, bool lineBreak = false)
    {
        Console.ForegroundColor = color;
        Console.Write(text);
        Console.ResetColor();

        if (lineBreak)
            Console.WriteLine();
    }

    // 타이틀 출력
    public static void Title()
    {
        Console.Clear();

        ColorText("                _                                  ", ConsoleColor.DarkGray, true);
        ColorText("              (`  ).                   _           ", ConsoleColor.DarkGray, true);
        ColorText("             (     ).              .:(`  )`.       ", ConsoleColor.DarkGray, true);
        ColorText(")           _(       '`.          :(   .    )      ", ConsoleColor.DarkGray, true);
        ColorText("        .=(`(      .     )     .--  `.  (    ) )      ", ConsoleColor.DarkGray, true);
        ColorText("       ((    (..__.:'-'   .+(   )   ` _`  ) )       ", ConsoleColor.DarkGray, true);
        ColorText("          ⭐   🥰Friends!Friends!😘   ⭐         ", ConsoleColor.Yellow, true);
        ColorText("`.     `(       ) )       (   .  )     (   )  ._   ", ConsoleColor.DarkGray, true);
        ColorText("  )      ` __.:'   )     (   (   ))     `-'.-(`  ) ", ConsoleColor.DarkGray, true);
        ColorText(")  )  ( )       --'       `- __.'         :(      )) ", ConsoleColor.DarkGray, true);
    }

    public static void BaseScene()
    {
        Console.Clear();
        Console.WriteLine("          /\\");
        Console.WriteLine("         /**\\");
        Console.WriteLine("        /****\\   /\\");
        Console.WriteLine("       /      \\ /**\\");
        Console.WriteLine("      /  /\\    /    \\        /\\    /\\  /\\      /\\");
        Console.WriteLine("     /  /  \\  /      \\      /  \\/\\/  \\/  \\  /\\/  \\/\\");
        Console.WriteLine("    /  /    \\/ /\\     \\    /    \\ \\  /    \\/ /   /  \\");
        Console.WriteLine("   /  /      \\/  \\/\\   \\  /      \\    /   /    \\");
        Console.WriteLine("__/__/_______/___/__\\___\\____________________________");
    }

    // TextData 의 스크립트 출력
    public static void OutputDialogue(string text, int? gold = null, bool clear = true)
    {
        if (clear)
            Console.Clear();

        // 플레이어 이름 들어가야 하는 부분이면 교체
        text = text.Replace("#", playerName);
        
        // 상점 주인들은 골드를 출력해야할 때가 있음.
        text = gold.HasValue ? text.Replace("@", gold.Value.ToString()) : text;
        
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


    public static void ChatracterShowInfo(Character character, bool isClear = true)
    {
        if (isClear)
            Console.Clear();

        if (character as Player != null)
        {
            PlayerShowInfo(character as Player);
            return;
        }

        doubleLine();
        Console.WriteLine($"이름 : {character.name}");
        Console.WriteLine($"체력 : {character.hp} / {character.maxHp}");
        Console.WriteLine($"공격력 : {character.atk}");
        Console.WriteLine($"방어력 : {character.def}");
        doubleLine();
    }

    static void PlayerShowInfo(Player player)
    {
        doubleLine();
        Console.WriteLine($"이름 : {player.name}");
        Console.WriteLine($"레벨 : {player.level}");
        Console.WriteLine($"직업 : {player.job.ToString()}");
        SingleLine();
        Console.WriteLine($"체력 : {player.hp} / {player.maxHp} ");
        Console.WriteLine($"스테미나 : {player.stamina} / {player.maxStamina}");
        Console.WriteLine($"친화력 : {player.fp}%");
        Console.Write($"공격력 : {player.atk}");
        if (player.equippedWeapon != null)
            Console.Write($" + ({player.equippedWeapon.atk})");
        Console.Write($"\n방어력 : {player.def}");
        if (player.equippedArmor != null)
            Console.Write($" + ({player.equippedArmor.def})");
        Console.WriteLine();
        doubleLine();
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

    static void SingleLine()
    {
        Console.WriteLine("-------------------------------------------------------------");
    }

    static void doubleLine()
    {
        Console.WriteLine("============================================================");
    }
}