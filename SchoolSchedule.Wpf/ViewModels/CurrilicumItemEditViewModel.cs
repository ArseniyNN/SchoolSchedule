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
    public partial class CurrilicumItemEditViewModel : ObservableObject , IDialogViewModel
    {
        [ObservableProperty]
        private int? _hoursPerWeek = null;
        [ObservableProperty]
        private SubjectDto? _selectedSubject;
        [ObservableProperty]
        private ClassDto? _selectedClass;
        public ObservableCollection<ClassDto> Classes { get; set; } = new();
        public ObservableCollection<SubjectDto> Subjects { get; set; } = new();
        public string? Title {  get; set; }
        public event EventHandler<bool>? RequestClose;
        public CurrilicumItemEditViewModel(List<ClassDto> classes , List<SubjectDto> subjects, int? initialHours = null,
            ClassDto? initialClass = null, SubjectDto? initialSubject = null)
        {
            Classes = new ObservableCollection<ClassDto>(classes);
            Subjects = new ObservableCollection<SubjectDto>(subjects);
            if(initialClass!= null && initialHours != null && initialSubject!= null)
            {
                Title = "Изменение элемента учебного плана";
                SelectedClass = initialClass;
                SelectedSubject = initialSubject;
                HoursPerWeek = initialHours.Value;
            }
            else
            {
                Title = "Добавление Элемента учебного плана";
            }
        }

        [RelayCommand]
        public void Ok()
        {
            if (HoursPerWeek.HasValue)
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
            RequestClose?.Invoke(this, false);
        }
    }
}
