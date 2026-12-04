using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolSchedule.Core.Entities;
using SchoolSchedule.Core.Interfaces;
using SchoolSchedule.Infrastructure.Services;

namespace SchoolSchedule.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TeacherSubjectsController : ControllerBase
    {
        private readonly ITeacherSubjectService _teacherSubjectService;
        public TeacherSubjectsController( ITeacherSubjectService subjectService)
        {
            _teacherSubjectService = subjectService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var teSub = await _teacherSubjectService.GetAllTeacherSubjectsAsync();
            var result = teSub.Select(ts => new
            {
                Id = ts.Id,
                TeacherId = ts.TeacherId,
                TeacherName = ts.Teacher?.Name ?? "",
                SubjectId = ts.SubjectId,
                SubjectName = ts.Subject?.Name ?? ""
            });
            return Ok(result);
        }
        [HttpGet("{Id}")]
        public async Task<IActionResult> GetById(int Id)
        {
            var teacherSubj = await _teacherSubjectService.GetTeacherSubjectByIdAsync(Id);
            if(teacherSubj != null)
            {
                return Ok(teacherSubj);
            }
            else
            {
                return NotFound();
            }

        }
        [HttpPost]
        public async Task<IActionResult> Add(TeacherSubject teacherSubject)
        {
            if(teacherSubject == null)
            {
                return BadRequest();
            }
            else
            {
                await _teacherSubjectService.AddTeacherSubjectAsync(teacherSubject);
                return Ok();
            }
        }
        [HttpPut]
        public async Task<IActionResult> Update(TeacherSubject teacherSubject)
        {
            if( teacherSubject == null)
            {
                return BadRequest();
            }
            else
            {
                await _teacherSubjectService.UpdateTeacherSubjectAsync (teacherSubject);
                return Ok();
            }
        }
        [HttpDelete("{Id}")]
        public async Task<IActionResult> Delete(int Id)
        {
            if(Id <= 0)
            {
                return BadRequest();
            }
            else
            {
                await _teacherSubjectService.DeleteTeacherSubjectAsync(Id);
                return Ok();
            }
        }
    }
}
