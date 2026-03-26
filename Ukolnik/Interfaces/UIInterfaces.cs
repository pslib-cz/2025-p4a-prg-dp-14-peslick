using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ukolnik.Interfaces
{
    public interface IButton { void Render(); }
    public interface ITextBox { void Render(); }
    public interface ICheckbox { void Render(); }
    public interface IDialog { void Show(string message); }

    public interface IUIFactory
    {
        IButton CreateButton();
        ITextBox CreateTextBox();
        ICheckbox CreateCheckbox();
        IDialog CreateDialog();
    }
}
