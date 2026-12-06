namespace PhoneLibrary;

public class AppleFactory : PhoneFactory
{
    public override PhoneDisplay CreateDisplay()
    {
        return new AppleDisplay();
    }
}
