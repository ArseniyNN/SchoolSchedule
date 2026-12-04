using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolSchedule.Wpf.Models
{
    public class TeacherSubjectDto
    {
        public int Id { get; set; }
        public int TeacherId { get; set; }
        public string TeacherName { get; set; } = "";
        public int SubjectId { get; set; }
        public string SubjectName { get; set; } = "";
    }
}
