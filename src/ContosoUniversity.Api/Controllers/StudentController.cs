using Azure;
using ContosoUniversity.Application.DTOs;
using ContosoUniversity.Application.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ContosoUniversity.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly IStudentService _studentService;
        public StudentController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            return Ok(await _studentService.GetAllAsync());
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            return Ok(await _studentService.GetByIdAsync(id));
        }

        [HttpPost]
        public async Task<IActionResult> AddAsync(StudentDto student)
        {
            var result = await _studentService.AddAsync(student);
            return CreatedAtAction(nameof(GetByIdAsync), new { id = result.Id }, result);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateAsync(int id, StudentDto student)
        {
            await _studentService.UpdateAsync(id, student);
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            await _studentService.DeleteAsync(id);
            return NoContent();
        }
    }
}
