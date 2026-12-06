namespace FootballLibrary;
public abstract class Field
{
    public abstract string GetInfo();
}

public class SoccerField : Field
{
    public override string GetInfo()
    {
        return "Поле: прямокутне, з двома воротами.";
    }
}

public class AmericanField : Field
{
    public override string GetInfo()
    {
        return "Поле: прямокутне, з ярдовою розміткою.";
    }
}

public class AustralianField : Field
{
    public override string GetInfo()
    {
        return "Поле: овальне, з чотирма стійками на кожному кінці.";
    }
}
