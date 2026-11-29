using SchoolSchedule.Core.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolSchedule.Wpf.Models
{
    public class SubjectDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public RoomType RequiredRoomType { get; set; }
        public string RequiredRoomTypeString => RequiredRoomType switch
        {
            RoomType.Regular => "Обычный кабинет",
            RoomType.PhysicsLab =>"Кабинет физики",
            RoomType.ChemistryLab => "Кабинет Химии",
            RoomType.ComputerLab => "Компьютерный кабинет",
            RoomType.Gym => "Спорт зал",
            _ => "Кабинет"
        };
    }
}
