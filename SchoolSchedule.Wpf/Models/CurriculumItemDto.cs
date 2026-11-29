using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolSchedule.Wpf.Models
{
    public class CurriculumItemDto
    {
        public int Id { get; set; }
        public int ClassId { get; set; }
        public int SudjectId { get; set; }
        public int? GroupId { get; set; }
        public string? SubGroupName { get; set; }
        public int HousPerWeek { get; set; }
    }
}
