using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SchoolSchedule.Core.Enums;
using SchoolSchedule.Wpf.Models;
using SchoolSchedule.Wpf.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolSchedule.Wpf.ViewModels
{
    public partial class SubjectEditViewModel : ObservableObject , IDialogViewModel
    {
        public List<RoomTypeItem> RoomTypes { get; } = new()
        {
            new RoomTypeItem { Type = RoomType.Regular , DisplayName = "Обычный кабинет"},
            new RoomTypeItem { Type = RoomType.ComputerLab , DisplayName ="Компьютерный кабинет" },
            new RoomTypeItem { Type = RoomType.ChemistryLab , DisplayName ="Кабинет химии" },
            new RoomTypeItem { Type = RoomType.PhysicsLab , DisplayName ="Кабинет физики" },
            new RoomTypeItem { Type = RoomType.Gym , DisplayName ="Спортивный зал" }
        };
        [ObservableProperty]
        private string _name = string.Empty;
        [ObservableProperty]
        private RoomType _requredRoomType = RoomType.Regular;
        public string? Title {  get; set; }
        public event EventHandler<bool>? RequestClose;

        public SubjectEditViewModel(RoomType roomType = RoomType.Regular , string? initialName = null)
        {
            if(!string.IsNullOrEmpty(initialName))
            {
                Title = "Измение предмета";
                Name = initialName;
                RequredRoomType = roomType;
            }
            else
            {
                Title = "Добавление предмета";
            }
        }
        [RelayCommand]
        public void Ok()
        {
            if (!string.IsNullOrWhiteSpace(Name))
            {
                Name =Name.Trim();
                RequestClose?.Invoke(this, true);
            }
            else
            {
                return;
            }
        }
        public void Cancel()
        {
            RequestClose?.Invoke(this, false);
        }
    }
}
