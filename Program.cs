using System;

public class GameTable
{
    static void Main(string[] args)
    {
        Console.SetBufferSize(300, 300);
        Console.SetWindowSize(300, 300);
        
        // 게임 생성
        Game game = new Game();
        // 시작
        game.Run();
        
        // 창 바로 꺼지지 말아라
        Console.ReadKey();
    }
    
}