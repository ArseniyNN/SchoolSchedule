using SchoolSchedule.Wpf.ViewModels;
using SchoolSchedule.Wpf.Views;
using System.Windows;
using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolSchedule.Wpf.Services
{
    public class DialogService : IDialogService
    {
        private readonly Dictionary<Type, Type> _types = new()
       {
                {typeof(ClassEditViewModel),typeof(ClassEditXaml) },
            { typeof(TeacherEditViewModel),typeof(TeacherEditXaml) },
            {typeof(SubjectEditViewModel),typeof(SubjectEditXaml) },
            {typeof(RoomEditViewModel), typeof(RoomEditXaml) },
            {typeof(CurrilicumItemEditViewModel) ,typeof(CurrilicumItemEditXaml) },
            {typeof(CurrilicumGroupEditViewModel),typeof(CurrilicumGroupEditXaml) },
            {typeof(TeacherSubjectEditViewModel), typeof(SubjectTeacherEditXaml) },
            {typeof(ScheduleEditViewModel), typeof(ScheduleEditXaml) }
       };
        public bool ShowDialog(object viewModel)
        {
            var viewModelType = viewModel.GetType();
            if(!_types.TryGetValue(viewModelType, out var windowType))
            {
                throw new InvalidOperationException($"Не найдено окно VM типа {viewModelType.Name}");
            }
            var window =(Window)Activator.CreateInstance(windowType ,viewModel);
            window.Owner = Application.Current.MainWindow;
            if(viewModel is IDialogViewModel dialogVm)
            {
                dialogVm.RequestClose += (sender, result) =>
                {
                    window.DialogResult = result;
                    window.Close();
                };
            }
            bool? dialogResult = window.ShowDialog();
            return dialogResult == true;
        }
    }
}
