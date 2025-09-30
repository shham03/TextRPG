using System;

public class GameTable
{
    static void Main(string[] args)
    {
        // 게임 생성
        Game game = new Game();
        
        // 캐릭터 생성
        game.CreateCommonPlayer();
        
        // 타이틀 출력
        game.Title();
        
        // 넘어오면 시작
        game.Run();
        
        // 창 바로 꺼지지 말아라
        Console.ReadKey();
        ///
        /// 
    }


}