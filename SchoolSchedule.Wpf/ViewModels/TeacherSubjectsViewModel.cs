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
    public partial class TeacherSubjectsViewModel : ObservableObject
    {
        private readonly TeacherService _teacherService;
        private readonly SubjectService _subjectService;
        private readonly TeacherSubjectService _teacherSubjectService;
        private readonly IDialogService _dialogService;
        public TeacherSubjectsViewModel(TeacherSubjectService teacherSubjectService, IDialogService dialogService,
            TeacherService teacherService, SubjectService subjectService)
        {
            _teacherSubjectService = teacherSubjectService;
            _dialogService = dialogService;
            _teacherService = teacherService;
            _subjectService = subjectService;
        }
        [ObservableProperty]
        ObservableCollection<TeacherSubjectDto> _teacherSubjects = new();
        [ObservableProperty]
        TeacherSubjectDto? _selectedTeacherSubject;
        [RelayCommand]
        public async Task LoadTeacherSubjectsAsync()
        {
            var teacherSubjects = await _teacherSubjectService.GetAllTeacherSubjectsAsync();
            TeacherSubjects.Clear();
            foreach(var teacherSubject in teacherSubjects)
            {
                TeacherSubjects.Add(teacherSubject);
            }
        }
        [RelayCommand]
        public async Task DeleteTeacherSubjectAsync()
        {
            if(SelectedTeacherSubject != null)
            {
                await _teacherSubjectService.DeleteTeacherSubjectAsync(SelectedTeacherSubject.Id);
                await LoadTeacherSubjectsAsync();
            }

        }
        [RelayCommand]
        public async Task AddTeacherSubjectAsync()
        {
            var teachers = await _teacherService.GetAllTeachersAsync();
            var subjects = await _subjectService.GetAllSubjectsAsync();
            var vm = new TeacherSubjectEditViewModel(subjects, teachers);
            if(_dialogService.ShowDialog(vm)== true)
            {
                TeacherSubjectDto teacherSubject = new() { TeacherId = vm.SelectedTeacher.Id, SubjectId = vm.SelectedSubject.Id};
                await _teacherSubjectService.AddTeacherSubjectAsync(teacherSubject);
                await LoadTeacherSubjectsAsync();
            }
        }
        [RelayCommand]
        public async Task UpdateTeacherSubjectAsync()
        {
            if(SelectedTeacherSubject != null)
            {
                var teachers = await _teacherService.GetAllTeachersAsync();
                var subjects = await _subjectService.GetAllSubjectsAsync();
                var currTeacher = teachers.FirstOrDefault(c => c.Id == SelectedTeacherSubject.TeacherId);
                var currSubj = subjects.FirstOrDefault(s => s.Id == SelectedTeacherSubject.SubjectId);
                var vm = new TeacherSubjectEditViewModel(subjects, teachers, currSubj, currTeacher);
                if (_dialogService.ShowDialog(vm) == true)
                {
                    TeacherSubjectDto teacherSubject = new() { Id = SelectedTeacherSubject.Id,
                        TeacherId = vm.SelectedTeacher.Id, SubjectId = vm.SelectedSubject.Id };
                    await _teacherSubjectService.UpdateTeacherSubjectAsync(teacherSubject);
                    await LoadTeacherSubjectsAsync();
                }
            }
        }

    }

}
