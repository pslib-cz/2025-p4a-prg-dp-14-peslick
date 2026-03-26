using Ukolnik;
using Ukolnik.Interfaces;
using Ukolnik.UI.Classic;
using Ukolnik.UI.Modern;

string zvolenyStyl = "Modern"; // nebo "Classic"

IUIFactory tovarna;

if (zvolenyStyl == "Modern")
{
    tovarna = new ModernUIFactory();
}
else
{
    tovarna = new ClassicUIFactory();
}

CreateTaskScreen obrazovka = new CreateTaskScreen(tovarna);

obrazovka.Zobrazit();
obrazovka.UlozitUkol();

Console.WriteLine("\nStiskněte jakoukoli klávesu pro ukončení...");
Console.ReadKey();