using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ukolnik.Interfaces;

namespace Ukolnik
{
    public class CreateTaskScreen
    {
        private readonly ITextBox _taskName;
        private readonly ICheckbox _isUrgent;
        private readonly IButton _btnSave;
        private readonly IButton _btnCancel;
        private readonly IDialog _confirmDialog;

        public CreateTaskScreen(IUIFactory factory)
        {
            _taskName = factory.CreateTextBox();
            _isUrgent = factory.CreateCheckbox();
            _btnSave = factory.CreateButton();
            _btnCancel = factory.CreateButton();
            _confirmDialog = factory.CreateDialog();
        }

        public void Zobrazit()
        {
            Console.WriteLine("Vytvořit úkol");
            _taskName.Render();
            _isUrgent.Render();
            _btnSave.Render();
            _btnCancel.Render();
        }

        public void UlozitUkol()
        {
            _confirmDialog.Show("Úkol uložen.");
        }
    }
}
