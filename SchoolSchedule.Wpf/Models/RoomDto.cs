using SchoolSchedule.Core.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolSchedule.Wpf.Models
{
    public class RoomDto
    {
        public int Id { get; set; }
        public int Numder { get; set; }
        public RoomType Type { get; set; }

    }
}
