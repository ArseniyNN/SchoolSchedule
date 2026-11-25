using SchoolSchedule.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolSchedule.Wpf.Models
{
    public class ScheduleDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public DateTime Created { get; set; }
        public ICollection<LessonSlot>? LessonSlots { get; set; }
    }
}
