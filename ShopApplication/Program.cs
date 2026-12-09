using System.Text;
using ShopApplication.Menus;
using ShopApplication.UI;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

using var audio = ConsoleUi.Interactive ? new ShopAudio() : null;
ConsoleUi.Audio = audio;

if (ConsoleUi.Interactive)
    MenuScreen.Welcome();

try
{
    MainMenu.Run();
}
finally
{
    if (ConsoleUi.Interactive)
        Console.ResetColor();
}