using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolSchedule.Wpf.Models
{
    public class CurriculumItemDto
    {
        public int Id { get; set; }
        public int ClassId { get; set; }
        public string ClassName { get; set; } = "";
        public int SubjectId { get; set; }
        public string SubjectName { get; set; } = "";
        public int? GroupId { get; set; }
        public string DisplayGroupId => GroupId == null ? "Нету" : $"{GroupId}";
        public string? SubGroupName { get; set; }
        public string DisplayGroupName => SubGroupName == null ? "Не принадлежит " : SubGroupName;
        public int HoursPerWeek { get; set; }
    }
}
