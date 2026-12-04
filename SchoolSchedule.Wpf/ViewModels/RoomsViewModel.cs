using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SchoolSchedule.Core.Interfaces;
using SchoolSchedule.Wpf.Models;
using SchoolSchedule.Wpf.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace SchoolSchedule.Wpf.ViewModels
{
    public partial class RoomsViewModel : ObservableObject
    {
        private readonly RoomService _roomService;
        private readonly IDialogService _dialogService;
        public RoomsViewModel(RoomService roomService, IDialogService dialogService)
        {
            _roomService = roomService;
            _dialogService = dialogService;
        }
        [ObservableProperty]
        private RoomDto? _roomSelected;
        [ObservableProperty]
        private ObservableCollection<RoomDto> _rooms = new();
        [RelayCommand]
        public async Task LoadRoomsAsync()
        {
            var rooms = await _roomService.GetAllRoomsAsync();
            Rooms.Clear();
            foreach(RoomDto room in rooms)
            {
                Rooms.Add(room);
            }
        }
        [RelayCommand]
        public async Task DeleteRoomAsync()
        {
            if(RoomSelected != null)
            {
                await _roomService.DeleteRoomById(RoomSelected.Id);
                await LoadRoomsAsync();
            }
        }
        [RelayCommand]
        public async Task AddRoomAsync()
        {
            var vm = new RoomEditViewModel();
            if(_dialogService.ShowDialog(vm) == true)
            {
                RoomDto room = new() { Number = vm.Number ?? 0, Type = vm.RequredRoomType};
                await _roomService.AddRoomAsync(room);
                await LoadRoomsAsync();
            }
        }
        [RelayCommand]
        public async Task UpdateRoomAsync()
        {
            if(RoomSelected != null)
            {
                var vm = new RoomEditViewModel(RoomSelected.Type , RoomSelected.Number);
                if(_dialogService.ShowDialog(vm)  == true)
                {
                    RoomDto room = new() { Id = RoomSelected.Id, Number = vm.Number ?? 0, Type = vm.RequredRoomType };
                    await _roomService.UpdateRoomAsync(room);
                    await LoadRoomsAsync();
                }
            }
        }
    }
}
