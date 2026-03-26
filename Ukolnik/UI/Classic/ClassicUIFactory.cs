using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ukolnik.Interfaces;

namespace Ukolnik.UI.Classic
{
    public class ClassicUIFactory : IUIFactory
    {
        public IButton CreateButton() => new ClassicButton();
        public ITextBox CreateTextBox() => new ClassicTextBox();
        public ICheckbox CreateCheckbox() => new ClassicCheckbox();
        public IDialog CreateDialog() => new ClassicDialog();
    }
}
