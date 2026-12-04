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
    public partial class RoomEditViewModel : ObservableObject , IDialogViewModel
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
        private int? _number = null;
        [ObservableProperty]
        private RoomType _requredRoomType = RoomType.Regular;
        public string? Title { get; set; }
        public event EventHandler<bool>? RequestClose;
        public RoomEditViewModel(RoomType roomTypeRequired = RoomType.Regular,int? initialNum = null)
        {
            if (initialNum.HasValue)
            {
                Title = "Изменение кабинета";
                Number = initialNum.Value;
                RequredRoomType = roomTypeRequired;

            }
            else
            {
                Title = "Добавление кабинета";
            }
        }
        [RelayCommand]
        public void Ok()
        {
            if(Number.HasValue)
            {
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
