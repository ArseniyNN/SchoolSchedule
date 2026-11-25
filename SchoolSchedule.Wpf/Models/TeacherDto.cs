using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolSchedule.Wpf.Models
{
    public class TeacherDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public int MaxHoursPerWeek { get; set; }
    }
}
