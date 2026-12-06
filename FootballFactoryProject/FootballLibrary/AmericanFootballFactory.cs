namespace FootballLibrary;
public class AmericanFootballFactory : FootballFactory
{
    public override Player CreatePlayer()
    {
        return new AmericanPlayer();
    }

    public override Ball CreateBall()
    {
        return new AmericanBall();
    }

    public override Field CreateField()
    {
        return new AmericanField();
    }
}
