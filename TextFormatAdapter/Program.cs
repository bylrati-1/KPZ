namespace TextFormatAdapter;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new ConverterForm(new TextConverter()));
    }
}
