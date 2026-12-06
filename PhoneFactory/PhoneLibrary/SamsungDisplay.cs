namespace PhoneLibrary;

public class SamsungDisplay : PhoneDisplay
{
    public override string Brand => "Samsung";
    public override string BackgroundColor => "#E2F1EB";
    public override string IconColor => "#217A70";
    public override int Columns => 3;
    public override string[] ShowHomeScreen() => new[] { "Повідомлення", "Дзвінки", "Налаштування", "Камера" };
}
