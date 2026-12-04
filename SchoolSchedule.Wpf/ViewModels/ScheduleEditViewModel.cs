using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SchoolSchedule.Wpf.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolSchedule.Wpf.ViewModels
{
    public partial class ScheduleEditViewModel : ObservableObject , IDialogViewModel
    {
        [ObservableProperty]
        private string _name = string.Empty;
        public string? Title { get; set; }
        public event EventHandler<bool>? RequestClose;
        public ScheduleEditViewModel(string? initialName = null)
        {
            if (!string.IsNullOrEmpty(initialName)){
                Title = "Редактирование расписания";
                Name = initialName;
            }
        }
        [RelayCommand]
        public void Ok()
        {
            if (!string.IsNullOrWhiteSpace(Name))
            {
                Name = Name.Trim();
                RequestClose?.Invoke(this, true);
            }
            else
            {
                return;
            }
        }
        [RelayCommand]
        public void Cancel()
        {
            RequestClose?.Invoke(this, false);
        }
        
    }
}
