
public class Encounter
{
    private Game   game;
    private Friend encounterFriend;
    public Encounter() { }

    public Encounter(Game _game, Friend _encounterFriend)
    {
        game = _game;
        encounterFriend = _encounterFriend;
    }
    
    public void Interaction(PlayerAction action)
    {
        // friend 의 행동 결정
        FriendAction friendAction = encounterFriend.GetAction();
        var friendDialogue = TextData.BaseTable.friend;
        
        int dmg = 0;
        
        
        switch (action)
        {
            case PlayerAction.Attack:
                if (friendAction == FriendAction.Attack)
                {
                    Character first;
                    Character second;
                    if (game.player.speed + game.player.GetEquipSpeed()
                        >= encounterFriend.speed +  encounterFriend.GetEquipSpeed())
                    {
                        first = game.player;
                        second = encounterFriend;
                    }
                    else
                    {
                        first =encounterFriend;
                        second= game.player;
                    }
                    
                    Print.WriteLine($"{first.name}의 선공!");
                    InputAct.EnterKeyInput();
                    
                    
                    dmg = first.Attack(second);
                    Print.Damage(first,second,dmg);
                    InputAct.EnterKeyInput();
                    
                    if (second.isDead() == false)
                    {   
                        Console.Clear();
                        Print.WriteLine($"{first.name}의 차례!");
                        
                        dmg = second.Attack(first);
                        Print.Damage(second,first,dmg);
                    }
                    else
                    {
                        return;
                    }
                    
                }
                else if (friendAction == FriendAction.Defence)
                {
                    dmg = game.player.Attack(encounterFriend, true);
                    Print.OutputRandomDialogueOnceSubject(encounterFriend.name, friendDialogue["Defence"]);
                    InputAct.EnterKeyInput();
                    Print.Damage(game.player,encounterFriend,dmg);
                }
                else
                {
                    dmg = game.player.Attack(encounterFriend);
                    Print.Damage(game.player,encounterFriend,dmg);
                }
                break;
                
            case PlayerAction.Defence:
                if (friendAction == FriendAction.Attack)
                {
                    Print.OutputRandomDialogueOnceSubject(encounterFriend.name, friendDialogue["Attack"]);
                    InputAct.EnterKeyInput();
                    
                    dmg = encounterFriend.Attack(game.player, true);
                    Print.Damage(encounterFriend,game.player,dmg);
                    
                }
                else if (friendAction == FriendAction.Defence)
                {
                    Print.WriteLine($"{game.player.name}(이)와 {encounterFriend.name}(이)는 웅크리고 있다.");
                }
                else
                {
                    Print.WriteLine($"{encounterFriend.name}(이)는 {game.player.name}(이)를 멀뚱멀뚱 바라본다.");
                }
                break;
                
            case PlayerAction.Patting:
                if (friendAction == FriendAction.Attack)
                {
                    dmg = encounterFriend.Attack(game.player,false,true);
                    Print.WriteLine($"{game.player.name}(이)는 방심했다!");
                    InputAct.EnterKeyInput();
                    
                    Print.Damage(encounterFriend,game.player,dmg);
                }
                else
                {
                    bool pattingResult = game.player.Patting(encounterFriend);

                    if (pattingResult)
                    {
                        Print.OutputRandomDialogueOnceSubject(encounterFriend.name, friendDialogue["Patting"],ConsoleColor.Green);
                    }
                    else
                    {
                        Print.OutputRandomDialogueOnceSubject(encounterFriend.name, friendDialogue["PattingFail"]);
                    }
                }
                break;
                
        }
        
        InputAct.EnterKeyInput();
    }

    public void InteractionDungeon(PlayerAction action)
    {
                // friend 의 행동 결정
        FriendAction eFriendAction = encounterFriend.GetAction();
        var friendDialogue = TextData.BaseTable.friend;
        
        int dmg = 0;
        
        
        switch (action)
        {
            case PlayerAction.Attack:
                if (eFriendAction == FriendAction.Attack)
                {
                    Action<bool> playerAttack = (isFirst) =>
                    {
                        if (isFirst)
                            Print.WriteLine($"{game.player.name}의 선공!");
                        else
                            Print.WriteLine($"{game.player.name}의 차례!");
                        InputAct.EnterKeyInput();
                        
                        dmg = game.player.AllOutAttack(encounterFriend);
                        
                        Print.Damage($"{game.player.name}(과)와 친구들",encounterFriend.name,dmg);
                        InputAct.EnterKeyInput();
                    };
                    
                    Action<bool> eFriendAttack=(isFirst)=>
                    {
                        if (isFirst)
                            Print.WriteLine($"{encounterFriend.name}의 선공!");
                        else
                            Print.WriteLine($"{encounterFriend.name}의 차례!");
                        
                        Character nowTarget = game.player.GetTarget();
                        dmg = encounterFriend.Attack(nowTarget);
                        
                        Print.Damage(encounterFriend,nowTarget,dmg);
                        InputAct.EnterKeyInput();
                        
                        if (nowTarget is Friend)
                        {
                            if (nowTarget.hp <= 0)
                            {
                                Print.ColorText("@(이)가 쓰러졌다!",nowTarget.name,ConsoleColor.DarkRed);
                                InputAct.EnterKeyInput();
                            }
                        }
                    };
                    
                    
                    
                    if (game.player.speed + game.player.GetEquipSpeed()
                        >= encounterFriend.speed +  encounterFriend.GetEquipSpeed())
                    {
                        playerAttack.Invoke(true);
                        if(encounterFriend.isDead() ==false)
                            eFriendAttack.Invoke(false);
                    }
                    else
                    {
                        eFriendAttack.Invoke(true);
                        
                        if(game.player.isDead()==false)
                            playerAttack.Invoke(false);
                    }
                    
                }
                else if (eFriendAction == FriendAction.Defence)
                {
                    dmg = game.player.AllOutAttack(encounterFriend, true);
                    
                    Print.OutputRandomDialogueOnceSubject(encounterFriend.name, friendDialogue["Defence"]);
                    InputAct.EnterKeyInput();
                    
                    Print.Damage($"{game.player.name}(과)와 친구들",encounterFriend.name,dmg);
                    InputAct.EnterKeyInput();
                }
                else
                {
                    dmg = game.player.AllOutAttack(encounterFriend);
                    
                    Print.Damage($"{game.player.name}(과)와 친구들",encounterFriend.name,dmg);
                    InputAct.EnterKeyInput();
                }
                break;
                
            case PlayerAction.Defence:
                if (eFriendAction == FriendAction.Attack)
                {
                    Print.OutputRandomDialogueOnceSubject(encounterFriend.name, friendDialogue["Attack"]);
                    InputAct.EnterKeyInput();
                    
                    Character nowTarget = game.player.GetTarget();
                    dmg = encounterFriend.Attack(nowTarget, game.player.GetTotalDef(), true);
                    Print.Damage(encounterFriend,nowTarget,dmg);
                    InputAct.EnterKeyInput();
                    
                    if (nowTarget is Friend)
                    {
                        if (nowTarget.hp <= 0)
                        {
                            Print.ColorText("@(이)가 쓰러졌다!",nowTarget.name,ConsoleColor.DarkRed);
                            InputAct.EnterKeyInput();
                        }
                    }
                }
                else if (eFriendAction == FriendAction.Defence)
                {
                    Print.WriteLine($"모두가 몸을 웅크리고 있다.");
                    Print.WriteLine($"아무도 무기를 휘두르지 않았다.",false);
                    InputAct.EnterKeyInput();
                }
                else
                {
                    Print.WriteLine($"{encounterFriend.name}(이)는 웅크린 {game.player.name}(을)를 멀뚱멀뚱 바라본다.");
                    InputAct.EnterKeyInput();
                }
                break;
                
            case PlayerAction.Patting:
                if (eFriendAction == FriendAction.Attack)
                {
                    Character nowTarget = game.player.GetTarget();
                    
                    Print.WriteLine($"{nowTarget.name}(이)는 방심했다!");
                    InputAct.EnterKeyInput();
                   
                    dmg = encounterFriend.Attack(nowTarget,false,true);
                    
                    Print.Damage(encounterFriend,nowTarget,dmg);
                    InputAct.EnterKeyInput();
                }
                else
                {
                    bool pattingResult = game.player.Patting(encounterFriend);

                    if (pattingResult)
                    {
                        Print.OutputRandomDialogueOnceSubject(encounterFriend.name, friendDialogue["Patting"],ConsoleColor.Green);
                    }
                    else
                    {
                        Print.OutputRandomDialogueOnceSubject(encounterFriend.name, friendDialogue["PattingFail"]);
                    }
                    InputAct.EnterKeyInput();
                }
                break;
                
        }
        
    }

  
    
}
