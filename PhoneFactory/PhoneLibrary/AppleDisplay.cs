namespace PhoneLibrary;

public class AppleDisplay : PhoneDisplay
{
    public override string Brand => "Apple";
    public override string BackgroundColor => "#DCE8FC";
    public override string IconColor => "#2354AA";
    public override int Columns => 2;
    public override string[] ShowHomeScreen() => new[] { "Дзвінки", "Повідомлення", "Камера", "Налаштування" };
}
