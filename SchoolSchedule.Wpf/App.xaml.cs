using System.Configuration;
using System.Data;
using System.Net.Http;
using System.Security.Cryptography.X509Certificates;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using SchoolSchedule.Wpf.Services;
using SchoolSchedule.Wpf.ViewModels;
using SchoolSchedule.Wpf.Views;

namespace SchoolSchedule.Wpf
{
    public partial class App : Application
    {
        public static IServiceProvider CurrentServiceProvider { get; private set; } = null!;
        protected override void OnStartup(StartupEventArgs e)
        {
            
            base.OnStartup(e);
            var services = new ServiceCollection();
            services.AddTransient(sp => new HttpClient { BaseAddress = new Uri("https://localhost:7035") });
            services.AddTransient<MainWindow>();
            services.AddTransient<ClassServices>();
            services.AddTransient<CurriculumItemService>();
            services.AddTransient<RoomService>();
            services.AddTransient<ScheduleGeneratorService>();
            services.AddTransient<ScheduleService>();
            services.AddTransient<TeacherService>();
            services.AddTransient<SubjectService>();
            services.AddTransient<TeacherSubjectService>();
            services.AddTransient<MainViewModel>();
            services.AddTransient<IDialogService,DialogService>();
            CurrentServiceProvider = services.BuildServiceProvider();
            var MainWindow = CurrentServiceProvider.GetRequiredService<MainWindow>();
            MainWindow.Show();
            
        }
    }

}
