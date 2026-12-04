using Microsoft.EntityFrameworkCore;
using SchoolSchedule.Core.Entities;
using SchoolSchedule.Core.Interfaces;
using SchoolSchedule.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolSchedule.Infrastructure.Services
{
    public class ScheduleService : IScheduleService
    {
        private readonly IRepository<Schedule> _repository;
        private readonly AppDbContext _shedules;
        public ScheduleService(IRepository<Schedule> repository , AppDbContext shedules)
        {
            _shedules = shedules;
            _repository = repository;
        }

        public async Task<IEnumerable<Schedule>> GetAllSchedulesAsync()
        {
            var schedule = await _repository.GetAllAsync();
            return schedule;
        }

        public async Task<Schedule?> GetScheduleByIdAsync(int scheduleId)
        {
            if (scheduleId > 0)
            {
                var schedule = await _shedules.Schedules.Include(s =>s.LessonSlots).ThenInclude(ls => ls.Class).Include(s =>s.LessonSlots)
                    .ThenInclude(ls =>ls.Subject).Include(s=>s.LessonSlots).ThenInclude(ls =>ls.Teacher).Include(s=>s.LessonSlots).
                    ThenInclude(ls=>ls.Room).FirstOrDefaultAsync(sh => sh.Id == scheduleId);
                return schedule;
            }
            else
            {
                return null;
            }
        }
        public async Task DeleteScheduleAsync(int scheduleId)
        {
            if(scheduleId >= 0)
            {
                await _repository.DeleteAsync(scheduleId);
            }
        }
        public async Task AddScheduleAsync(Schedule schedule)
        {
            if( schedule != null)
            {
                schedule.CreatedAt = DateTime.SpecifyKind(DateTime.UtcNow ,DateTimeKind.Utc);
                await _repository.AddAsync(schedule);
            }
        }
        public async Task UpdateScheduleAsync(Schedule schedule)
        {
            if(schedule != null)
            {
                await _repository.UpdateAsync(schedule);
            }
        }

    }
}
