
public class GameState
{
    EGameState _gameState;

    public GameState()
    {
        // 타이틀부터 시작
        _gameState = EGameState.Title;
    }
    
    
    public virtual void EnterState()
    {
        
    }

    public virtual void LeaveState()
    {
        
    }

    public virtual void PrintState()
    {
        
    }
    public virtual void UpdateState()
    {
        
    }
    
}