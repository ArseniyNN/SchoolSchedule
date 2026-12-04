using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SchoolSchedule.Wpf.Models;
using SchoolSchedule.Wpf.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace SchoolSchedule.Wpf.ViewModels
{
    public partial class SchedulesViewModel : ObservableObject
    {
        private readonly ScheduleService _scheduleService;
        private readonly IDialogService _dialogService;
        public SchedulesViewModel(ScheduleService scheduleService , IDialogService dialogService)
        {
            _dialogService = dialogService;
            _scheduleService = scheduleService;
        }

        [ObservableProperty]
        private ObservableCollection<ScheduleDto> _schedules = new();
        [ObservableProperty]
        private ScheduleDto? _selectedSchedule;
        [ObservableProperty]
        private ObservableCollection<LessonSlotDto> _lessons = new();
        [RelayCommand]
        public async Task LoadSchedulesAsync()
        {
            var schedules = await _scheduleService.GetAllSchedulesAsync();
            Schedules.Clear();
            foreach(var schedule in schedules)
            {
                Schedules.Add(schedule);
            }
        }

        [RelayCommand]
        public async Task DeleteScheduleAsync()
        {
            if(SelectedSchedule != null)
            {
                await _scheduleService.DeleteScheduleAsync(SelectedSchedule.Id);
                await LoadSchedulesAsync();
            }
        }
        [RelayCommand]
        public async Task UpdateScheduleAsync()
        {
            if(SelectedSchedule != null)
            {
                var vm = new ScheduleEditViewModel() { Name = SelectedSchedule.Name };
                if(_dialogService.ShowDialog(vm) == true)
                {
                    var schedule = new ScheduleDto() {Id= SelectedSchedule.Id,Name = vm.Name};
                    await _scheduleService.UpdateScheduleAsync(schedule);
                    await LoadSchedulesAsync();
                }
            }
        }
        [RelayCommand]
        public async Task OpenScheduleAsync()
        {
            if(SelectedSchedule != null)
            {
                var fullSchedule = await _scheduleService.GetScheduleByIdAsync(SelectedSchedule.Id);
                if(fullSchedule.LessonSlots != null)
                {
                    Lessons.Clear();
                    foreach (var schedule in fullSchedule.LessonSlots)
                    {
                        Lessons.Add(schedule);
                    }
                }
            }
        }
    }
}
