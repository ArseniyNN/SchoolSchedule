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
    public partial class TeachersViewModel : ObservableObject
    {
        private readonly TeacherService _teacherService;
        private readonly IDialogService _dialogSevice;
        public TeachersViewModel(TeacherService teacherService, IDialogService dialogSevice)
        {
            _teacherService = teacherService;
            _dialogSevice = dialogSevice;
        }
        [ObservableProperty]
        private ObservableCollection<TeacherDto> _teachers = new();
        [ObservableProperty]
        private TeacherDto? _selectedTeacher;

        [RelayCommand]
        public async Task LoadTeachersAsync()
        {
            var teachers = await _teacherService.GetAllTeachersAsync();
            Teachers.Clear();
            foreach(var teacher in teachers)
            {
                Teachers.Add(teacher);
            }
        }
        [RelayCommand]
        public async Task DeleteTeacherAsync()
        {
            if(SelectedTeacher != null)
            {
                await _teacherService.DeleteTeacherAsync(SelectedTeacher.Id);
                await LoadTeachersAsync();
            }
        }
        [RelayCommand]
        public async Task AddTeacherAsync()
        {
            var vm = new TeacherEditViewModel();
            if(_dialogSevice.ShowDialog(vm) == true)
            {
                TeacherDto teacher = new() { Name = vm.Name , MaxHoursPerWeek = vm.MaxHoursPerWeek };
                await _teacherService.AddTeacherAsync(teacher);
                await LoadTeachersAsync();
            }
        }
        [RelayCommand]
        public async Task UpdateTeacherAsync()
        {
            if(SelectedTeacher != null)
            {
                var vm = new TeacherEditViewModel(SelectedTeacher.Name, SelectedTeacher.MaxHoursPerWeek);
                if (_dialogSevice.ShowDialog(vm) == true)
                {
                    TeacherDto teacher = new() { Id = SelectedTeacher.Id, Name = vm.Name, MaxHoursPerWeek = vm.MaxHoursPerWeek };
                    await _teacherService.UpdateTeacherAsync(teacher);
                    await LoadTeachersAsync();
                }
            }

        }
    }
}
