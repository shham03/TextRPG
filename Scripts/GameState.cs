
public class GameState
{
    GameScene _gameScene;

    public GameState()
    {
        _gameScene = GameScene.Title;
    }
    
    
    public virtual void EnterState()
    {
        
    }

    public virtual void LeaveState()
    {
        
    }

    public virtual void UpdateState()
    {
        
    }
    
}