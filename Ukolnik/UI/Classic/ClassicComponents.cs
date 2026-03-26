using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ukolnik.Interfaces;

namespace Ukolnik.UI.Classic
{
    public class ClassicButton : IButton { public void Render() => Console.WriteLine("[Classic Button] Tlačítko."); }
    public class ClassicTextBox : ITextBox { public void Render() => Console.WriteLine("[Classic TextBox] Textové pole."); }
    public class ClassicCheckbox : ICheckbox { public void Render() => Console.WriteLine("[Classic Checkbox] Checkbox."); }
    public class ClassicDialog : IDialog { public void Show(string m) => Console.WriteLine($"[Classic Dialog] Potvrzovací dialog: {m}"); }
}
