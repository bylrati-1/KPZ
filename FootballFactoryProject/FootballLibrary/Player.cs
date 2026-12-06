namespace FootballLibrary;

public abstract class Player
{
    public abstract string GetInfo();
}

public class SoccerPlayer : Player
{
    public override string GetInfo()
    {
        return "Гравець: польовий футболіст; бутси та щитки.";
    }
}

public class AmericanPlayer : Player
{
    public override string GetInfo()
    {
        return "Гравець: квотербек; шолом та захисне спорядження.";
    }
}

public class AustralianPlayer : Player
{
    public override string GetInfo()
    {
        return "Гравець: футболіст австралійських правил; спортивна форма та бутси.";
    }
}
