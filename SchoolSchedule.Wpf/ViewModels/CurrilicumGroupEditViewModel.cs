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
    public partial class CurrilicumGroupEditViewModel : ObservableObject , IDialogViewModel
    {
        [ObservableProperty]
        private int? _hoursPerWeek = null;
        [ObservableProperty]
        private ObservableCollection<SubGroupRowViewModel> _subGroups = new();
        public List<int> GroupCounts { get; } = new() { 2, 3, 4 };
        [ObservableProperty]
        private ClassDto? _selectedClass;
        public ObservableCollection<ClassDto> Classes { get; set; } = new();
        public ObservableCollection<SubjectDto> Subjects { get; set; } = new();
        [ObservableProperty]
        private int _selectedGroupCount = 2;
        public string? Title { get; set; }
        public event EventHandler<bool>? RequestClose;
        public CurrilicumGroupEditViewModel(List<ClassDto> classes, List<SubjectDto> subjects)
        {
            Classes = new ObservableCollection<ClassDto>(classes);
            Subjects = new ObservableCollection<SubjectDto>(subjects);
            Title = "Добавления мультипрофиля";
            UpdateSubGroups(2);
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
        [RelayCommand]
        partial void OnSelectedGroupCountChanged(int value)
        {
            UpdateSubGroups(value);
        }
        public void UpdateSubGroups(int value)
        {
            SubGroups.Clear();
            for(int i = 0; i< value; i++)
            {
                SubGroupRowViewModel sub = new() { SubGroupName = $"Группа {i+1}" };
                SubGroups.Add(sub);
            }
        }
    }
    public partial class SubGroupRowViewModel : ObservableObject
    {
        [ObservableProperty]
        private string _subGroupName = "";
        [ObservableProperty]
        private SubjectDto? _selectedSubject;
    }
}

