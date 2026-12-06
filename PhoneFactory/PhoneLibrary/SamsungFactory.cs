namespace PhoneLibrary;

public class SamsungFactory : PhoneFactory
{
    public override PhoneDisplay CreateDisplay()
    {
        return new SamsungDisplay();
    }
}
