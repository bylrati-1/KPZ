namespace PhoneLibrary;

public class XiaomiDisplay : PhoneDisplay
{
    public override string Brand => "Xiaomi";
    public override string BackgroundColor => "#FFF0DC";
    public override string IconColor => "#D85811";
    public override int Columns => 2;
    public override string[] ShowHomeScreen() => new[] { "Камера", "Налаштування", "Дзвінки", "Повідомлення" };
}
