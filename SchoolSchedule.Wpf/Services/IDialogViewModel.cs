using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolSchedule.Wpf.Services
{
    public interface IDialogViewModel
    {
        event EventHandler<bool>? RequestClose;
    }
}
