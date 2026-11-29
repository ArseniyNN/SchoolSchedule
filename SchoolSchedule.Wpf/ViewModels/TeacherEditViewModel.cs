using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SchoolSchedule.Wpf.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolSchedule.Wpf.ViewModels
{
    public partial class TeacherEditViewModel :  ObservableObject , IDialogViewModel
    {
        [ObservableProperty]
        private string _name = string.Empty;
        [ObservableProperty]
        private int _maxHoursPerWeek = 0;
        public string? Title { get; set; }
        public event EventHandler<bool>? RequestClose;
        public TeacherEditViewModel(string? InitialName = null, int maxHoursPerWeek = 0)
        {
            if (!string.IsNullOrEmpty(InitialName))
            {
                Name = InitialName;
                MaxHoursPerWeek = maxHoursPerWeek;
                Title = "Изменение учителя";
            }
            else
            {
                Title = "Добавление учителя";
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
        public void Cancel()
        {
            RequestClose?.Invoke(this, true);
        }
    }
}
