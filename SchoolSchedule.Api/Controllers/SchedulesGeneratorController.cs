using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolSchedule.Core.Interfaces;

namespace SchoolSchedule.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SchedulesGeneratorController : ControllerBase
    {
        private readonly IScheduleGenerator _scheduleGenerator;
        public SchedulesGeneratorController (IScheduleGenerator scheduleGenerator)
        {
            _scheduleGenerator = scheduleGenerator;
        }
        [HttpGet("generate")]
        public async Task<IActionResult> Generate()
        {
            try
            {

                var schedule = await _scheduleGenerator.GenerateLessonSlotsAsync();
                var result = schedule.Select(slot => new
                {
                    slot.Id,
                    slot.GroupId,
                    slot.SubGroupName,
                    slot.ClassId,
                    ClassName = slot.Class?.Name ?? "",
                    slot.SubjectId,
                    SubjectName = slot.Subject?.Name ?? "",
                    slot.TeacherId,
                    TeacherName = slot.Teacher?.Name ?? "",
                    slot.RoomId,
                    RoomNumber = slot.Room?.Number ?? 0,
                    slot.LessonNumber,
                    slot.DayWeek
                });
                return Ok(result);
            }
            catch(InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
