using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SchoolSchedule.Wpf.Models;
using SchoolSchedule.Wpf.Services;
using SchoolSchedule.Wpf.Views;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text;

namespace SchoolSchedule.Wpf.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly IDialogService _dialogService;
        private readonly ClassServices _classServices;
        private readonly TeacherService _teacherService;
        private readonly SubjectService _subjectService;
        private readonly RoomService _roomService;
        private readonly CurriculumItemService _curriculumItemService;
        private readonly TeacherSubjectService _teacherSubjectService;
        private readonly ScheduleGeneratorService _scheduleGeneratorService;
        private readonly ScheduleService _scheduleService;
        public MainViewModel(IDialogService dialogService, ClassServices classServices, TeacherService teacherService,
            SubjectService subjectService, RoomService roomService, CurriculumItemService curriculumItemService,
            ScheduleGeneratorService scheduleGeneratorService, TeacherSubjectService teacherSubjectService, ScheduleService scheduleService)
        {
            _classServices = classServices;
            _dialogService = dialogService;
            _teacherService = teacherService;
            _subjectService = subjectService;
            _roomService = roomService;
            _curriculumItemService = curriculumItemService;
            _scheduleGeneratorService = scheduleGeneratorService;
            _teacherSubjectService = teacherSubjectService;
            _scheduleService = scheduleService;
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
        [RelayCommand]
        public void NavigateToRooms()
        {
            CurrentViewModel = new RoomsViewModel(_roomService, _dialogService);
        }
        [RelayCommand]
        public void NavigateToCurrilicumItems()
        {
            CurrentViewModel = new CurrilicumItemsViewModel(_curriculumItemService, _dialogService ,_classServices , _subjectService);
        }
        [RelayCommand]
        public void NavigateToGenerate()
        {
            CurrentViewModel = new GenerateViewModel(_scheduleGeneratorService , _scheduleService);
        }
        [RelayCommand]
        public void NavigateToTeacherSubjects()
        {
            CurrentViewModel = new TeacherSubjectsViewModel(_teacherSubjectService , _dialogService, _teacherService,_subjectService);
        }
        [RelayCommand]
        public void NavigateToSchedules()
        {
            CurrentViewModel = new SchedulesViewModel(_scheduleService , _dialogService);
        }

    }
}

