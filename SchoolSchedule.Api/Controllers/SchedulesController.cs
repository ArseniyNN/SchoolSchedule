using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolSchedule.Core.Interfaces;
using SchoolSchedule.Core.Entities;

namespace SchoolSchedule.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SchedulesController : ControllerBase
    {
        private readonly IScheduleService _scheduleService;
        public SchedulesController(IScheduleService scheduleService)
        {
            _scheduleService = scheduleService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var schedules = await _scheduleService.GetAllSchedulesAsync();
            return Ok(schedules);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var schedule = await _scheduleService.GetScheduleByIdAsync(id);
            if(schedule == null)
            {
                return NotFound();
            }
            else
            {
                var result = new
                {
                    schedule.Id,
                    schedule.Name,
                    schedule.CreatedAt,
                    LessonSlots = schedule.LessonSlots?.Select(slot => new
                    {
                        slot.Id,
                        slot.GroupId,
                        slot.SubGroupName,
                        slot.ClassId,
                        CLassName = slot.Class?.Name ?? "",
                        slot.SubjectId,
                        SubjectName = slot.Subject?.Name ?? "",
                        slot.TeacherId,
                        TeacherName = slot.Teacher?.Name ?? "",
                        slot.RoomId,
                        RoomNumber = slot.Room?.Number ?? 0,
                        slot.LessonNumber,
                        slot.DayWeek
                    }).ToList()
                };
                return Ok(result);
            }
        }
        [HttpPost]
        public async Task<IActionResult> Add(Schedule scheduleDto)
        {
            if(scheduleDto == null)
            {
                return BadRequest();
            }
            else
            {
                var schedule = new Schedule
                {
                    Name = scheduleDto.Name,
                    CreatedAt = DateTime.UtcNow,
                    LessonSlots = scheduleDto.LessonSlots?.Select(dto => new LessonSlot
                    {
                        ClassId = dto.ClassId,
                        SubjectId = dto.SubjectId,
                        TeacherId = dto.TeacherId,
                        RoomId = dto.RoomId,
                        LessonNumber = dto.LessonNumber,
                        DayWeek = dto.DayWeek,
                        GroupId = dto.GroupId,
                        SubGroupName = dto.SubGroupName
                    }).ToList()
                };
                await _scheduleService.AddScheduleAsync(schedule);
                return Ok();
            }
        }
        [HttpPut]
        public async Task<IActionResult> Update(Schedule schedule)
        {
            if(schedule != null)
            {
                await _scheduleService.UpdateScheduleAsync(schedule);
                return Ok();
            }
            else
            {
                return BadRequest();
            }
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
            {
                return BadRequest();
            }
            else
            {
                await _scheduleService.DeleteScheduleAsync(id);
                return NoContent();
            }
        }
    }
}
