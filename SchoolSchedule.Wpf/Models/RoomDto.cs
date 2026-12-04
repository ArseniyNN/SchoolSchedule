using SchoolSchedule.Core.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolSchedule.Wpf.Models
{
    public class RoomDto
    {
        public int Id { get; set; }
        public int Number { get; set; }
        public RoomType Type { get; set; }
        public string RequiredType => Type switch
        {
            RoomType.Regular => "Обычный кабинет",
            RoomType.PhysicsLab => "Кабинет физики",
            RoomType.ChemistryLab => "Кабинет Химии",
            RoomType.ComputerLab => "Компьютерный кабинет",
            RoomType.Gym => "Спорт зал",
            _ => "Кабинет"
        };

    }
}
