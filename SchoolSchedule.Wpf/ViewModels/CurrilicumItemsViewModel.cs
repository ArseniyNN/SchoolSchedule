using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SchoolSchedule.Wpf.Models;
using SchoolSchedule.Wpf.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using System.Security.Policy;
using System.Text;

namespace SchoolSchedule.Wpf.ViewModels
{
    public partial class CurrilicumItemsViewModel : ObservableObject
    {
        private readonly CurriculumItemService _currilicumItemService;
        private readonly IDialogService _dialogService;
        private readonly ClassServices _classServices;
        private readonly SubjectService _subjectService;
        public CurrilicumItemsViewModel (CurriculumItemService currilicumItemService, IDialogService dialogService,
            ClassServices classServices, SubjectService subjectService)
        {
            _currilicumItemService = currilicumItemService;
            _dialogService = dialogService;
            _classServices = classServices;
            _subjectService = subjectService;
        }
        [ObservableProperty]
        private ObservableCollection<CurriculumItemDto> _currilicumItems = new();
        [ObservableProperty]
        private CurriculumItemDto? _selectedCurrilicumItem;
        [RelayCommand]
        public async Task LoadCurrilicumItemsAsync()
        {
            var currilicumItems = await _currilicumItemService.GetAllCurriculumItemAsync();
            CurrilicumItems.Clear();
            foreach(CurriculumItemDto curriculm in currilicumItems)
            {
                CurrilicumItems.Add(curriculm);
            }
        }
        [RelayCommand]
        public async Task DeleteCurrilicumItemAsync()
        {
            if(SelectedCurrilicumItem != null)
            {
                await _currilicumItemService.DeleteCurriculumItemAsync(SelectedCurrilicumItem.Id);
                await LoadCurrilicumItemsAsync();
            }
        }
        [RelayCommand]
        public async Task AddCurrilicumGroupAsync()
        {
            var classes = await _classServices.GetClassesAsync();
            var subjects = await _subjectService.GetAllSubjectsAsync();
            var vm = new CurrilicumGroupEditViewModel(classes,subjects);
            if(_dialogService.ShowDialog(vm) == true)
            {
                List <CurriculumItemDto> curr = new();
                foreach(var item in vm.SubGroups)
                {
                    CurriculumItemDto currilicumItem = new CurriculumItemDto() { ClassId = vm.SelectedClass.Id, HoursPerWeek = vm.HoursPerWeek ?? 0 ,
                    SubGroupName = item.SubGroupName ,SubjectId = item.SelectedSubject.Id};
                    curr.Add(currilicumItem);
                }
                await _currilicumItemService.AddGroupCurrilicumItemsAsync(curr);
                await LoadCurrilicumItemsAsync();
            }
        }
        [RelayCommand]
        public async Task AddCurrilicumItemAsync()
        {
            var classes = await _classServices.GetClassesAsync();
            var subjects = await _subjectService.GetAllSubjectsAsync();
            var vm = new CurrilicumItemEditViewModel(classes, subjects);
            if(_dialogService.ShowDialog(vm) == true)
            {
                CurriculumItemDto newItem = new() { HoursPerWeek = vm.HoursPerWeek ?? 0, ClassId = vm.SelectedClass.Id, SubjectId = vm.SelectedSubject.Id };
                await _currilicumItemService.AddCurriculumItemAsync(newItem);
                await LoadCurrilicumItemsAsync();
            }
        }
        [RelayCommand]
        public async Task UpdateCurrilicumItemAsync()
        {
            if(SelectedCurrilicumItem != null)
            {
                var classes = await _classServices.GetClassesAsync();
                var subjects = await _subjectService.GetAllSubjectsAsync();
                var currClass = classes.FirstOrDefault(c=>c.Id == SelectedCurrilicumItem.ClassId);
                var currSubj = subjects.FirstOrDefault(s => s.Id == SelectedCurrilicumItem.SubjectId);
                var vm = new CurrilicumItemEditViewModel(classes, subjects,SelectedCurrilicumItem.HoursPerWeek,currClass ,currSubj);
                if(_dialogService.ShowDialog(vm) == true)
                {
                    if(vm.SelectedClass!=null && vm.SelectedSubject != null)
                    {
                        CurriculumItemDto updateCurrIt = new() { Id = SelectedCurrilicumItem.Id, HoursPerWeek = vm.HoursPerWeek ?? 0,
                            ClassId = vm.SelectedClass.Id, SubjectId = vm.SelectedSubject.Id };
                        await _currilicumItemService.UpdateCurriculumItemAsync(updateCurrIt);
                        await LoadCurrilicumItemsAsync();
                    }
                }
            }
        }
    }
}
