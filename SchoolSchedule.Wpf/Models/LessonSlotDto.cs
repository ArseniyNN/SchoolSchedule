using System;
using System.Collections.Generic;
using System.Text;
using SchoolSchedule.Core.Enums;

namespace SchoolSchedule.Wpf.Models
{
    public class LessonSlotDto
    {
        public int Id { get; set; }
        public int? GroupId { get; set; }
        public string? SubGroupName { get; set; }
        public int? ScheduleId { get; set; }
        public int ClassId { get; set; }
        public int SubjectId { get; set; }
        public int TeacherId { get; set; }
        public int RoomId { get; set; }
        public int LessonNumber { get; set; }
        public LessonDay DayWeek { get; set; }
    }
}
