namespace PhoneLibrary;

public abstract class PhoneFactory
{
    public abstract PhoneDisplay CreateDisplay();

    public (PhoneDisplay Display, string[] Icons) BuildHomeScreen()
    {
        PhoneDisplay display = CreateDisplay();
        return (display, display.ShowHomeScreen());
    }
}
