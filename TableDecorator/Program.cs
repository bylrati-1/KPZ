using System.Text;

namespace TableDecoratorApp;

static class Program
{
    [STAThread]
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        ApplicationConfiguration.Initialize();
        Application.Run(new TableForm());
    }
}
