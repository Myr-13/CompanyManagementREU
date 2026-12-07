using System.Text;

namespace CEConsole;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        var app = new Menu();
        app.Run();
    }
}
