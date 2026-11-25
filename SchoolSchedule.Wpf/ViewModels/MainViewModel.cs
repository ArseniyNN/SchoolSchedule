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
        public MainViewModel(IDialogService dialogService, ClassServices classServices)
        {
            _classServices = classServices;
            _dialogService = dialogService;
        }
        [ObservableProperty]
        private ObservableObject? _currentViewModel;
        [RelayCommand]
        public void NavigateToClasses()
        {
            CurrentViewModel = new ClassesViewModel(_classServices ,_dialogService);
        }
    }
}
