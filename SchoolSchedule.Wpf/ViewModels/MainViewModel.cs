using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SchoolSchedule.Wpf.Models;
using SchoolSchedule.Wpf.Services;
using SchoolSchedule.Wpf.Views;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace SchoolSchedule.Wpf.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly IDialogService _dialogService;
        private readonly ClassServices _classServices;
        private readonly TeacherService _teacherService;
        private readonly SubjectService _subjectService;
        public MainViewModel(IDialogService dialogService, ClassServices classServices, TeacherService teacherService, SubjectService subjectService)
        {
            _classServices = classServices;
            _dialogService = dialogService;
            _teacherService = teacherService;
            _subjectService = subjectService;
        }
        [ObservableProperty]
        private ObservableObject? _currentViewModel;
        [RelayCommand]
        public void NavigateToClasses()
        {
            CurrentViewModel = new ClassesViewModel(_classServices ,_dialogService);
        }
        [RelayCommand]
        public void NavigateToTeachers()
        {
            CurrentViewModel = new TeachersViewModel(_teacherService, _dialogService);
        }
        [RelayCommand]
        public void NavigateToSubjects()
        {
            CurrentViewModel = new SubjectsViewModel(_subjectService, _dialogService);
        }
    }
}
