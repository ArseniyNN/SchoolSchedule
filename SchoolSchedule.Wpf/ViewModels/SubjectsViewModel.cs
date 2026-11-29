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
    public partial class SubjectsViewModel : ObservableObject
    {
        private readonly SubjectService _subjectService;
        private readonly IDialogService _dialogService;
        public SubjectsViewModel(SubjectService subjectService, IDialogService dialogService)
        {
            _subjectService = subjectService;
            _dialogService = dialogService;
        }
        [ObservableProperty]
        private SubjectDto? _selectedSubject ;
        [ObservableProperty]
        private ObservableCollection<SubjectDto> _subjects = new();
        [RelayCommand]
        public async Task LoadSubjectsAsync()
        {
            var subjects = await _subjectService.GetAllSubjectsAsync();
            Subjects.Clear();
            foreach( SubjectDto subject in subjects)
            {
                Subjects.Add(subject);
            }
        }
        [RelayCommand]
        public async Task DeleteSubjectAsync()
        {
            if(SelectedSubject != null)
            {
                await _subjectService.DeleteSubjectAsync(SelectedSubject.Id);
                await LoadSubjectsAsync();
            }
        }
        [RelayCommand]
        public async Task AddSubjectAsync()
        {
            var vm = new SubjectEditViewModel();
            if(_dialogService.ShowDialog(vm) == true)
            {
                SubjectDto subj = new() { Name = vm.Name, RequiredRoomType = vm.RequredRoomType };
                await _subjectService.AddSubjectAsync(subj);
                await LoadSubjectsAsync();
            }
        }
        [RelayCommand]
        public async Task UpdateSubjectAsync()
        {
            if(SelectedSubject != null)
            {
                var vm = new SubjectEditViewModel(SelectedSubject.RequiredRoomType, SelectedSubject.Name);
                if(_dialogService.ShowDialog(vm) == true)
                {
                    SubjectDto subj = new() { Id = SelectedSubject.Id, RequiredRoomType = vm.RequredRoomType, Name = vm.Name };
                    await _subjectService.UpdateSubjectAsync(subj);
                    await LoadSubjectsAsync();
                }
            }
        }
    }
}
