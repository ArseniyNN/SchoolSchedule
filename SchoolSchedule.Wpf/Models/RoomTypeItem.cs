using SchoolSchedule.Core.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolSchedule.Wpf.Models
{
    public class RoomTypeItem
    {
        public RoomType Type { get; set; }
        public string DisplayName {  get; set; } = string.Empty;
    }
}
