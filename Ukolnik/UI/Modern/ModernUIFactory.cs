using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ukolnik.Interfaces;

namespace Ukolnik.UI.Modern
{
    public class ModernUIFactory : IUIFactory
    {
        public IButton CreateButton() => new ModernButton();
        public ITextBox CreateTextBox() => new ModernTextBox();
        public ICheckbox CreateCheckbox() => new ModernCheckbox();
        public IDialog CreateDialog() => new ModernDialog();
    }
}
