namespace FootballLibrary;

public class SoccerFactory : FootballFactory
{
    public override Player CreatePlayer()
    {
        return new SoccerPlayer();
    }

    public override Ball CreateBall()
    {
        return new SoccerBall();
    }

    public override Field CreateField()
    {
        return new SoccerField();
    }
}
