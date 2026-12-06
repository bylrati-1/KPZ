namespace PhoneLibrary;

public class XiaomiFactory : PhoneFactory
{
    public override PhoneDisplay CreateDisplay()
    {
        return new XiaomiDisplay();
    }
}
