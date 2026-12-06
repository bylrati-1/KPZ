namespace FootballLibrary;
public class AustralianFootballFactory : FootballFactory
{
    public override Player CreatePlayer()
    {
        return new AustralianPlayer();
    }

    public override Ball CreateBall()
    {
        return new AustralianBall();
    }

    public override Field CreateField()
    {
        return new AustralianField();
    }
}
