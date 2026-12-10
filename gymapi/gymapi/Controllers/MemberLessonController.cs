using gymapi.Models;
using gymapi.Models.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace gymapi.Controllers
{
    [Route("memberlesson")]
    [ApiController]
    public class MemberLessonController : ControllerBase
    {
        private readonly GymdbContext _context;

        public MemberLessonController(GymdbContext context)
        {
            _context = context;
        }

        [HttpPost("assignLesson")]
        public async Task<IActionResult> AssignLesson([FromBody] AssignLessonDto assignLessonDto)
        {
            try
            {
                var member = await _context.Members
                    .Include(m => m.Lessons)
                    .FirstOrDefaultAsync(m => m.Id == assignLessonDto.MemberId);

                var lesson = await _context.Lessons.FindAsync(assignLessonDto.LessonId);

                if (member is null || lesson is null)
                {
                    return StatusCode(404, new { message = "Hibás azonosító." });
                }

                if (member.Lessons.Any(l => l.Id == assignLessonDto.LessonId))
                {
                    return StatusCode(409, new { message = "Már létező összerendelés." });
                }

                member.Lessons.Add(lesson);
                await _context.SaveChangesAsync();

                return StatusCode(201, new { message = "Sikeres összerendelés.", result = new { MemberId = member.Id, LessonId = lesson.Id } });
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { message = "Sikertelen összerendelés.", result = ex.Message });
            }
        }

        [HttpDelete("deleteLesson")]
        public async Task<IActionResult> DeleteLesson([FromBody] DeleteLessonAssignDto deleteDto)
        {
            try
            {
                var member = await _context.Members
                    .Include(m => m.Lessons)
                    .FirstOrDefaultAsync(m => m.Id == deleteDto.MemberId);

                if (member is null)
                {
                    return StatusCode(404, new { message = "Hibás azonosító." });
                }

                var lesson = member.Lessons.FirstOrDefault(l => l.Id == deleteDto.LessonId);

                if (lesson is null)
                {
                    // check if lesson exists at all
                    var lessonExists = await _context.Lessons.AnyAsync(l => l.Id == deleteDto.LessonId);
                    if (!lessonExists)
                    {
                        return StatusCode(404, new { message = "Hibás azonosító." });
                    }
                    return StatusCode(409, new { message = "Nem létező összerendelés." });
                }

                member.Lessons.Remove(lesson);
                await _context.SaveChangesAsync();

                return StatusCode(200, new { message = "Sikeres törlés.", result = new { MemberId = deleteDto.MemberId, LessonId = deleteDto.LessonId } });
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { message = "Sikertelen törlés.", result = ex.Message });
            }
        }

        [HttpGet("allMembersAllLessons")]
        public async Task<IActionResult> AllMembersAllLessons()
        {
            try
            {
                var members = await _context.Members
                    .Include(m => m.Lessons)
                    .ToListAsync();

                return StatusCode(200, new { message = "Sikeres lekérdezés.", result = members });
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { message = "Hiba a lekérdezés során.", result = ex.Message });
            }
        }

        [HttpGet("memberAndLessons")]
        public async Task<IActionResult> MemberAndLessons([FromQuery] Guid id)
        {
            try
            {
                var member = await _context.Members
                    .Include(m => m.Lessons)
                    .FirstOrDefaultAsync(m => m.Id == id);

                if (member is null)
                {
                    return StatusCode(404, new { message = "Nincs ilyen tag." });
                }

                return StatusCode(200, new { message = "Sikeres lekérdezés.", result = member });
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { message = "Hiba a lekérdezés során.", result = ex.Message });
            }
        }
    }
}
