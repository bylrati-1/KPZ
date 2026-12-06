namespace FootballLibrary;
public abstract class Ball
{
    public abstract string GetInfo();
}

public class SoccerBall : Ball
{
    public override string GetInfo()
    {
        return "М’яч: круглий футбольний м’яч.";
    }
}

public class AmericanBall : Ball
{
    public override string GetInfo()
    {
        return "М’яч: видовжений овальний м’яч.";
    }
}

public class AustralianBall : Ball
{
    public override string GetInfo()
    {
        return "М’яч: овальний м’яч для австралійського футболу.";
    }
}
