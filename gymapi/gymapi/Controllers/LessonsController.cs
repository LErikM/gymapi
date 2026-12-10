using gymapi.Models;
using gymapi.Models.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace gymapi.Controllers
{
    [Route("lessons")]
    [ApiController]
    public class LessonsController : ControllerBase
    {
        private readonly GymdbContext _context;

        public LessonsController(GymdbContext context)
        {
            _context = context;
        }

        [HttpPost("newLesson")]
        public async Task<IActionResult> NewLesson([FromBody] NewLessonDto newLessonDto)
        {
            try
            {
                var lesson = new Lesson
                {
                    Id = Guid.NewGuid(),
                    Name = newLessonDto.Name,
                    Trainer = newLessonDto.Trainer,
                    DurationMinutes = newLessonDto.DurationMinutes,
                    Level = newLessonDto.Level,
                    RegTime = DateTime.Now
                };

                await _context.Lessons.AddAsync(lesson);
                await _context.SaveChangesAsync();

                return StatusCode(201, new { message = "Sikeres hozzáadás.", result = lesson });
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { message = "Sikertelen hozzáadás.", result = ex.Message });
            }
        }

        [HttpGet("allLesson")]
        public async Task<IActionResult> AllLesson()
        {
            try
            {
                var lessons = await _context.Lessons.ToListAsync();

                if (lessons.Count == 0)
                {
                    return StatusCode(404, new { message = "Üres a tábla.", result = lessons });
                }

                return StatusCode(200, new { message = "Sikeres lekérdezés.", result = lessons });
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { message = "Hiba a lekérdezés során.", result = ex.Message });
            }
        }

        [HttpGet("byId")]
        public async Task<IActionResult> ById([FromQuery] Guid id)
        {
            try
            {
                var lesson = await _context.Lessons.SingleOrDefaultAsync(l => l.Id == id);

                if (lesson is null)
                {
                    return StatusCode(404, new { message = "Nincs ilyen Id.", result = lesson });
                }

                return StatusCode(200, new { message = "Sikeres lekérdezés.", result = lesson });
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { message = "Hiba a lekérdezés során.", result = ex.Message });
            }
        }

        [HttpPut("update")]
        public async Task<IActionResult> Update([FromQuery] Guid id, [FromBody] UpdateLessonDto updateLessonDto)
        {
            try
            {
                var lesson = await _context.Lessons.FirstOrDefaultAsync(l => l.Id == id);

                if (lesson is null)
                {
                    return StatusCode(404, new { message = "Nincs ilyen Id.", result = lesson });
                }

                lesson.Name = updateLessonDto.Name;
                lesson.Trainer = updateLessonDto.Trainer;
                lesson.DurationMinutes = updateLessonDto.DurationMinutes;
                lesson.Level = updateLessonDto.Level;

                _context.Lessons.Update(lesson);
                await _context.SaveChangesAsync();

                return StatusCode(200, new { message = "Sikeres frissítés.", result = lesson });
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { message = "Sikertelen frissítés.", result = ex.Message });
            }
        }

        [HttpDelete("deleteLesson")]
        public async Task<IActionResult> DeleteLesson([FromQuery] Guid id)
        {
            try
            {
                var lesson = await _context.Lessons.FindAsync(id);

                if (lesson is null)
                {
                    return StatusCode(404, new { message = "Nincs ilyen Id." });
                }

                _context.Lessons.Remove(lesson);
                await _context.SaveChangesAsync();

                return StatusCode(200, new { message = "Sikeres törlés.", result = lesson });
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { message = "Sikertelen törlés.", result = ex.Message });
            }
        }
    }
}
