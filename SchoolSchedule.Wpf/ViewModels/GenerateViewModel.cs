using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SchoolSchedule.Core.Entities;
using SchoolSchedule.Wpf.Models;
using SchoolSchedule.Wpf.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows;

namespace SchoolSchedule.Wpf.ViewModels
{
    public partial class GenerateViewModel : ObservableObject
    {
        private readonly ScheduleGeneratorService _generatorService;
        private readonly ScheduleService _scheduleService;
        public GenerateViewModel(ScheduleGeneratorService scheduleGeneratorService, ScheduleService scheduleService)
        {
            _generatorService = scheduleGeneratorService;
            _scheduleService = scheduleService;
        }
        [ObservableProperty]
        private ObservableCollection<LessonSlotDto> _lessonSlotsS = new();
        [ObservableProperty]
        private string _newName = string.Empty;
        [RelayCommand]
        public async Task GenerateSchedule()
        {
            try
            {
                var slots = await _generatorService.GetScheduleGenerateAsync();
                LessonSlotsS.Clear();
                foreach (var slot in slots)
                {
                    LessonSlotsS.Add(slot);
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message,
                    "Ошибка генерации",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                );
            }
        }
        [RelayCommand]
        public async Task AddSchedule()
        {
            if(LessonSlotsS != null && NewName != null)
            {
                var slots = LessonSlotsS.Select(dto => new LessonSlotDto
                {
                    ClassId = dto.ClassId,
                    SubjectId = dto.SubjectId,
                    TeacherId = dto.TeacherId,
                    RoomId = dto.RoomId,
                    DayWeek = dto.DayWeek,
                    GroupId = dto.GroupId,
                    SubGroupName = dto.SubGroupName,
                    LessonNumber = dto.LessonNumber
                }).ToList();
                ScheduleDto schedule = new() { Name = NewName ,LessonSlots = slots};
                await _scheduleService.AddScheduleAsync(schedule);
            }
        }
    }
}
