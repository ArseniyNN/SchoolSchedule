using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolSchedule.Core.Interfaces;
using SchoolSchedule.Core.Entities;
namespace SchoolSchedule.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CurrilicumItemsController : ControllerBase
    {
        private readonly ICurriculumItemService _curriculumItemService;
        public CurrilicumItemsController(ICurriculumItemService curriculumItemService)
        {
            _curriculumItemService = curriculumItemService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var currilicumItems = await _curriculumItemService.GetAllCurrilicumItemsAsync();
            var result = currilicumItems.Select(item => new
            {
                item.Id,
                item.ClassId,
                ClassName=item.Class?.Name ?? "не указан",
                item.SubjectId,
                SubjectName = item.Subject?.Name ?? "не указан" ,
                item.GroupId,
                item.SubGroupName,
                item.HoursPerWeek
            });
            return Ok(result);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var curriculumItem = await _curriculumItemService.GetCurrilicumItemByIdAsync(id);
            if (curriculumItem != null)
            {
                return Ok(curriculumItem);
            }
            else
            {
                return NotFound();
            }
        }
        [HttpPost]
        public async Task<IActionResult> Add(CurriculumItem currilicumItem)
        {
            if (currilicumItem == null)
            {
                return BadRequest();
            }
            else
            {
                await _curriculumItemService.AddCurriculumItemAsync(currilicumItem);
                return Ok();
            }
        }
        [HttpPost("batch")]
        public async Task<IActionResult> AddGroupAsync(List<CurriculumItem> curriculumItems)
        {
            if(curriculumItems == null || !curriculumItems.Any())
            {
                return BadRequest();
            }
            else
            {
                int key = Random.Shared.Next(1000, 9999);
                foreach (var curr in curriculumItems)
                {
                    curr.GroupId = key;
                    await _curriculumItemService.AddCurriculumItemAsync(curr);
                }
                return Ok();
            }
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            if(id <= 0)
            {
                return BadRequest();
            }
            else
            {
                await _curriculumItemService.DeleteCurriculumItemAsync(id);
                return NoContent();
            }
        }
        [HttpPut]
        public async Task<IActionResult> Update(CurriculumItem curriculumItem)
        {
            if(curriculumItem == null)
            {
                return BadRequest();
            }
            else
            {
                await _curriculumItemService.UpdateCurriculumItemAsync(curriculumItem);
                return NoContent();
            }
        }
    }
}
