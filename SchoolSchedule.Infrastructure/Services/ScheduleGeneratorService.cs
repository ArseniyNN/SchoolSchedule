using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging.Abstractions;
using Npgsql.EntityFrameworkCore.PostgreSQL.Query.Expressions.Internal;
using SchoolSchedule.Core.Entities;
using SchoolSchedule.Core.Enums;
using SchoolSchedule.Core.Interfaces;
using SchoolSchedule.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace SchoolSchedule.Infrastructure.Services
{
    public class ScheduleGeneratorService : IScheduleGenerator
    {
        private readonly ICurriculumItemService _curriculumItemService;
        private readonly IRoomService _roomService;
        private readonly ITeacherService _teacherService;
        private readonly IClassService _classService;
        private readonly IRepository<Subject> _subjects;
        public ScheduleGeneratorService(IRoomService roomService, ITeacherService teacherService , 
            ICurriculumItemService curriculumItemService, IClassService classService , IRepository<Subject> subjects)
        {
            _teacherService = teacherService;
            _roomService = roomService;
            _curriculumItemService = curriculumItemService;
            _classService = classService;
            _subjects = subjects;
        }

        public async Task<IEnumerable<LessonSlot>> GenerateLessonSlotsAsync()
        {
            var currilicumItems = (await _curriculumItemService.GetAllCurrilicumItemsAsync()).ToList();
            var rooms = (await _roomService.GetAllRoomsAsync()).ToList();
            var teachers = (await _teacherService.GetAllTeacherAsync()).ToList();
            var classes = (await _classService.GetAllClassesAsync()).ToList();
            var subjectBase = (await _subjects.GetAllAsync()).ToList();
            List<LessonSlot> slots = new List<LessonSlot>();
            Dictionary<int, int> teacherHours = new Dictionary<int, int>();
            List<(int? CurriculumItemId, int ClassId, int SubjectId , int? GroupId ,string? SubGroupName)> classSubject = new();
            foreach(var currIt in currilicumItems)
            {
                
                for(int i = 0; i < currIt.HoursPerWeek; i++)
                {
                    classSubject.Add((currIt.Id ,currIt.ClassId , currIt.SubjectId ,currIt.GroupId,currIt.SubGroupName));
                }
            }
            var taskQueue = new Queue<(int? CurriculumItemId, int ClassId, int SubjectId ,int? GroupId,string? SubGroupName)>(classSubject);
            int count = 0;
            foreach(var teacher in teachers)
            {
                teacherHours.Add(teacher.Id, 0);
            }
            while (taskQueue.Count > 0)
            {
                if (count >= taskQueue.Count)
                {
                    var fail = taskQueue.Select(item =>
                    {
                        var classout = classes.FirstOrDefault(c => c.Id == item.ClassId)?.Name;
                        var subjectout = subjectBase.FirstOrDefault(s => s.Id == item.SubjectId)?.Name;
                        return $"{classout} - {subjectout}";
                    }
                    );
                    var message = string.Join(",", fail);
                    throw new InvalidOperationException($"Не удалось составить расписание и поместить данные классы с их уроками: {message}");
                }
                var temp = taskQueue.Dequeue();
                bool isPlaced = false;
                if (temp.GroupId == null)
                {
                foreach (var day in Enum.GetValues<LessonDay>())
                {
                    if (slots.Any(s => s.ClassId == temp.ClassId && s.SubjectId == temp.SubjectId && s.DayWeek == day))
                    {
                        continue;
                    }
                    for (int lessonNum = 1; lessonNum <= 7; lessonNum++)
                    {
                        bool isClassBusy = slots.Any(s => s.DayWeek == day && s.ClassId == temp.ClassId && s.LessonNumber == lessonNum);
                        if (isClassBusy == false)
                        {
                            foreach (var teacher in teachers)
                            {
                                if (teacherHours[teacher.Id] <= teacher.MaxHoursPerWeek)
                                {
                                    bool teacherTeach = await _teacherService.CanTeacherTeachSubjectAsync(teacher.Id, temp.SubjectId);
                                    bool teacherDay = slots.Any(t => t.DayWeek == day && t.TeacherId == teacher.Id && t.LessonNumber == lessonNum);
                                    if (teacherTeach == true && teacherDay == false)
                                    {
                                        var search = subjectBase.FirstOrDefault(s => s.Id == temp.SubjectId);
                                        var roomst = rooms.Where(r => r.Type == search?.RequiredRoomType);
                                        foreach (var room in roomst)
                                        {
                                            bool roomFree = slots.Any(r => r.RoomId == room.Id && r.DayWeek == day && r.LessonNumber == lessonNum);
                                            if (roomFree == false)
                                            {
                                                    var currItem = currilicumItems.FirstOrDefault(s => s.Id == temp.CurriculumItemId);
                                                slots.Add(new LessonSlot
                                                {
                                                    ClassId = temp.ClassId,
                                                    SubjectId = temp.SubjectId,
                                                    TeacherId = teacher.Id,
                                                    RoomId = room.Id,
                                                    LessonNumber = lessonNum,
                                                    DayWeek = day,
                                                    GroupId = temp.GroupId,
                                                    SubGroupName = null,
                                                    Class = classes.FirstOrDefault(c=>c.Id==temp.ClassId),
                                                    Subject=subjectBase.FirstOrDefault(s=>s.Id==temp.SubjectId),
                                                    Teacher=teacher,
                                                    Room=room
                                                });
                                                count = 0;
                                                teacherHours[teacher.Id]++;
                                                isPlaced = true;
                                                break;
                                            }
                                        }
                                    }
                                }
                                if (isPlaced)
                                {
                                    break;
                                }
                            }
                        }
                        if (isPlaced)
                        {
                            break;
                        }
                    }
                    if (isPlaced)
                    {
                        break;
                    }
                }
                    if (isPlaced == false)
                    {
                        taskQueue.Enqueue(temp);
                        count++;
                    }
                }
                else
                {
                    var groupTask = new List<(int? CurriculumItemId, int ClassId, int SubjectId, int? GroupId, string? SubGroupName)>();
                    groupTask.Add(temp);
                    var taskList = taskQueue.ToList();
                    var otherSubGroups = new List<(int? CurriculumItemId, int ClassId, int SubjectId, int? GroupId, string? SubGroupName)>();
                    foreach (var item in taskList)
                    {
                        if (item.GroupId == temp.GroupId && item.SubGroupName != temp.SubGroupName && !otherSubGroups.Any(o => o.SubGroupName == item.SubGroupName))
                        {
                            otherSubGroups.Add(item);
                        }
                    }
                    groupTask.AddRange(otherSubGroups);

                    var remainingList = new List<(int? CurriculumItemId, int ClassId, int SubjectId, int? GroupId, string? SubGroupName)>();
                    var removedSubGroupIds = otherSubGroups.Select(o => o.CurriculumItemId).ToHashSet();
                    foreach (var item in taskList)
                    {
                        if (removedSubGroupIds.Contains(item.CurriculumItemId))
                        {
                            removedSubGroupIds.Remove(item.CurriculumItemId);
                            continue;
                        }
                        remainingList.Add(item);
                    }
                    taskQueue = new Queue<(int? CurriculumItemId, int ClassId, int SubjectId, int? GroupId, string? SubGroupName)>(remainingList);
                    foreach (var day in Enum.GetValues<LessonDay>())
                    {
                        if (slots.Any(s => s.ClassId == temp.ClassId && s.SubjectId == temp.SubjectId && s.DayWeek == day))
                        {
                            continue;
                        }
                        for (int lessonNum = 1; lessonNum <= 7; lessonNum++)
                        {
                            bool isClassBusy = slots.Any(s => s.DayWeek == day && s.ClassId == temp.ClassId && s.LessonNumber == lessonNum);
                            if (isClassBusy == false)
                            {
                                List<LessonSlot> tempStore = new();
                                bool allGroupPlaced = true;
                                HashSet<int> usedTeacher = new();
                                HashSet<int> usedRoom = new();
                                foreach(var task in groupTask)
                                {
                                    bool itemPlaced = false;
                                    foreach (var teacher in teachers)
                                    {
                                        if (usedTeacher.Contains(teacher.Id)) {continue; }

                                        if (teacherHours[teacher.Id] > teacher.MaxHoursPerWeek) { continue; }
                                            bool teacherTeach = await _teacherService.CanTeacherTeachSubjectAsync(teacher.Id, task.SubjectId);
                                            bool teacherDay = slots.Any(t => t.DayWeek == day && t.TeacherId == teacher.Id && t.LessonNumber == lessonNum);
                                            if(teacherTeach && !teacherDay)
                                            {
                                                var search = subjectBase.FirstOrDefault(s => s.Id == task.SubjectId);
                                                var roomst = rooms.Where(r => r.Type == search?.RequiredRoomType);
                                                foreach (var room in roomst)
                                                {
                                                if (usedRoom.Contains(room.Id)) {  continue; }
                                                    bool roomFree = slots.Any(r => r.RoomId == room.Id && r.DayWeek == day && r.LessonNumber == lessonNum);
                                                    if (roomFree == false)
                                                    {
                                                        var currItem = currilicumItems.FirstOrDefault(s => s.Id == task.CurriculumItemId);
                                                        tempStore.Add(new LessonSlot
                                                        {
                                                            ClassId = task.ClassId,
                                                            SubjectId = task.SubjectId,
                                                            TeacherId = teacher.Id,
                                                            RoomId = room.Id,
                                                            LessonNumber = lessonNum,
                                                            DayWeek = day,
                                                            GroupId = task.GroupId,
                                                            SubGroupName = task.SubGroupName ?? currItem?.SubGroupName,
                                                            Class = classes.FirstOrDefault(c => c.Id == task.ClassId),
                                                            Subject = subjectBase.FirstOrDefault(s => s.Id == task.SubjectId),
                                                            Teacher = teacher,
                                                            Room = room
                                                        });
                                                    usedTeacher.Add(teacher.Id);
                                                    usedRoom.Add(room.Id);
                                                        itemPlaced = true;
                                                        break;
                                                    }
                                                }
                                            }
                                            if(itemPlaced)
                                            {
                                            break;
                                            }
                                    }
                                    if (!itemPlaced)
                                    {
                                        allGroupPlaced = false;
                                        break;
                                    }
                                }
                                if (allGroupPlaced)
                                {
                                    slots.AddRange(tempStore);
                                    foreach(var slot in tempStore)
                                    {
                                        teacherHours[slot.TeacherId]++;
                                    }
                                    isPlaced = true;
                                    break;
                                }
                            }
                            if (isPlaced) { break; }
                        }
                        if (isPlaced) { break; }
                    }
                    if (isPlaced == false)
                    {
                        foreach (var tsk in groupTask)
                        {
                            taskQueue.Enqueue(tsk);
                        }
                        count++;
                    }
                }
            }
            return slots;
        }
    }
}
