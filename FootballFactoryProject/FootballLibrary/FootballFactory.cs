namespace FootballLibrary;

public abstract class FootballFactory
{
    public abstract Player CreatePlayer();
    public abstract Ball CreateBall();
    public abstract Field CreateField();
}
