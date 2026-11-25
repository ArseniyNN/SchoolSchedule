using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SchoolSchedule.Core.Entities;
using SchoolSchedule.Wpf.Models;
using SchoolSchedule.Wpf.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace SchoolSchedule.Wpf.ViewModels
{
    public partial class ClassesViewModel : ObservableObject
    {
        private readonly ClassServices _classServices;
        private readonly IDialogService _dialogService;
        public ClassesViewModel(ClassServices classServices, IDialogService dialogService)
        {
            _dialogService = dialogService;
            _classServices = classServices;
        }
        [ObservableProperty]
        private ObservableObject? _currentViewModel;
        [ObservableProperty]
        private ObservableCollection<ClassDto> _classes = new();
        [ObservableProperty]
        private ClassDto? _selectedClass;
        [RelayCommand]
        public async Task LoadClassesAsync()
        {
            var classesServ = await _classServices.GetClassesAsync();
            Classes.Clear();
            foreach (var newclasse in classesServ)
            {
                Classes.Add(newclasse);
            }
        }
        [RelayCommand]
        public async Task DeleteClassAsync()
        {
            if (SelectedClass != null)
            {
                await _classServices.DeleteClassAsync(SelectedClass.Id);
                await LoadClassesAsync();
            }
        }
        [RelayCommand]
        public async Task AddClassAsync()
        {
            var vm = new ClassEditViewModel();
            if (_dialogService.ShowDialog(vm) == true)
            {
                ClassDto classe = new() { Name = vm.Name };
                await _classServices.AddClassAsync(classe);
                await LoadClassesAsync();
            }
        }
        [RelayCommand]
        public async Task UpdateClassAsync()
        {
            if (SelectedClass != null)
            {
                var vm = new ClassEditViewModel(SelectedClass.Name);
                if (_dialogService.ShowDialog(vm) == true)
                {
                    ClassDto classe = new() { Id = SelectedClass.Id, Name = vm.Name };
                    await _classServices.UpdateClassAsync(classe);
                    await LoadClassesAsync();
                }
            }
        }
    }
}

