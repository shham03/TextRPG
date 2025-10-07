
public class EncounterFriend
{
    public void Interaction(Game game, Friend friend, PlayerAction action)
    {
        // friend 의 행동 결정
        FriendAction friendAction = friend.GetAction();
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
                        >= friend.speed +  friend.GetEquipSpeed())
                    {
                        first = game.player;
                        second = friend;
                    }
                    else
                    {
                        first =friend;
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
                    dmg = game.player.Attack(friend, true);
                    Print.OutputRandomDialogueOnceSubject(friend.name, friendDialogue["Defence"]);
                    InputAct.EnterKeyInput();
                    Print.Damage(game.player,friend,dmg);
                }
                else
                {
                    dmg = game.player.Attack(friend);
                    Print.Damage(game.player,friend,dmg);
                }
                break;
                
            case PlayerAction.Defence:
                if (friendAction == FriendAction.Attack)
                {
                    Print.OutputRandomDialogueOnceSubject(friend.name, friendDialogue["Attack"]);
                    InputAct.EnterKeyInput();
                    
                    dmg = friend.Attack(game.player, true);
                    Print.Damage(friend,game.player,dmg);
                    
                }
                else if (friendAction == FriendAction.Defence)
                {
                    Print.WriteLine($"{game.player.name}(이)와 {friend.name}(이)는 웅크리고 있다.");
                }
                else
                {
                    Print.WriteLine($"{friend.name}(이)는 {game.player.name}(이)를 멀뚱멀뚱 바라본다.");
                }
                break;
                
            case PlayerAction.Patting:
                if (friendAction == FriendAction.Attack)
                {
                    dmg = friend.Attack(game.player,false,true);
                    Print.WriteLine($"{game.player.name}(이)는 방심했다!");
                    InputAct.EnterKeyInput();
                    
                    Print.Damage(friend,game.player,dmg);
                }
                else
                {
                    bool pattingResult = game.player.Patting(friend);

                    if (pattingResult)
                    {
                        Print.OutputRandomDialogueOnceSubject(friend.name, friendDialogue["Patting"],ConsoleColor.Green);
                    }
                    else
                    {
                        Print.OutputRandomDialogueOnceSubject(friend.name, friendDialogue["PattingFail"]);
                    }
                }
                break;
                
        }
        InputAct.EnterKeyInput();
    }
    
    
}
