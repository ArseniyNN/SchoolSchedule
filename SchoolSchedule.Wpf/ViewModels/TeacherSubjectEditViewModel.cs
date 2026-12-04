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
    public partial class TeacherSubjectEditViewModel :ObservableObject , IDialogViewModel
    {
        [ObservableProperty]
        private SubjectDto? _selectedSubject;
        [ObservableProperty]
        private TeacherDto? _selectedTeacher;
        public ObservableCollection<TeacherDto> Teachers { get; set; } = new();
        public ObservableCollection<SubjectDto> Subjects { get; set; } = new();
        public string? Title { get; set; }
        public event EventHandler<bool>? RequestClose;
        public TeacherSubjectEditViewModel(List<SubjectDto> subjects , List<TeacherDto> teachers , 
            SubjectDto? initialSubject = null , TeacherDto? initialTeacher = null)
        {
            Teachers = new ObservableCollection<TeacherDto>(teachers);
            Subjects = new ObservableCollection<SubjectDto>(subjects);
            if(initialSubject != null &&  initialTeacher != null)
            {
                SelectedSubject = initialSubject;
                SelectedTeacher = initialTeacher;
                Title = "Изменение занятости";
            }
            else
            {
                Title = "Добавление занятости";
            }
        }
        [RelayCommand]
        public void Ok()
        {
            if(SelectedTeacher != null && SelectedSubject != null)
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
            RequestClose?.Invoke(this, true);
        }
    }
}
