namespace PhoneLibrary;

public abstract class PhoneDisplay
{
    public abstract string Brand { get; }
    public abstract string BackgroundColor { get; }
    public abstract string IconColor { get; }
    public abstract int Columns { get; }

    public abstract string[] ShowHomeScreen();

    public string Call() => $"{Brand}: виконано команду дзвінка.";
    public string SendMessage() => $"{Brand}: відкрито повідомлення.";
    public string OpenCamera() => $"{Brand}: відкрито камеру.";
    public string OpenSettings() => $"{Brand}: відкрито налаштування.";
}
