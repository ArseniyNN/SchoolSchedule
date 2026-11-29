using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace SchoolSchedule.Wpf.ViewModels
{
    public partial class SubjectEditXaml : Window
    {
        public SubjectEditXaml(SubjectEditViewModel viewModel)
        {
            DataContext = viewModel;
            InitializeComponent();
        }
    }
}
