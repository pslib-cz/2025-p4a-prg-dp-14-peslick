using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ukolnik.Interfaces;

namespace Ukolnik.UI.Modern
{
    public class ModernButton : IButton { public void Render() => Console.WriteLine("[Modern Button] Tlačítko."); }
    public class ModernTextBox : ITextBox { public void Render() => Console.WriteLine("[Modern TextBox] Textové pole."); }
    public class ModernCheckbox : ICheckbox { public void Render() => Console.WriteLine("[Modern Checkbox] Checkbox."); }
    public class ModernDialog : IDialog { public void Show(string m) => Console.WriteLine($"[Modern Dialog] Potvrzovací dialog: {m}"); }
}
