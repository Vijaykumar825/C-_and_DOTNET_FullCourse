using EnrollmentService.Models;
using EnrollmentService.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace EnrollmentService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class EnrollmentController : ControllerBase
    {
        private readonly IEnrollmentRepository _repository;
        private readonly HttpClient _httpClient;

        public EnrollmentController(IEnrollmentRepository repository, HttpClient httpClient)
        {
            _repository = repository;
            _httpClient = httpClient;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Enrollment>>> GetEnrollments()
        {
            return Ok(await _repository.GetAllEnrollmentsAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Enrollment>> GetEnrollment(int id)
        {
            var enrollment = await _repository.GetEnrollmentByIdAsync(id);
            if (enrollment == null) return NotFound();
            return enrollment;
        }

        [HttpPost]
        public async Task<ActionResult<Enrollment>> PostEnrollment(Enrollment enrollment)
        {
            // Inter-service Communication: Validate Student and Batch
            var token = Request.Headers["Authorization"].ToString();

            // Validate Student
            var studentRequest = new HttpRequestMessage(HttpMethod.Get, $"http://localhost:5002/api/Student/{enrollment.StudentId}");
            if (!string.IsNullOrEmpty(token))
            {
                studentRequest.Headers.Add("Authorization", token);
            }
            var studentResponse = await _httpClient.SendAsync(studentRequest);
            if (!studentResponse.IsSuccessStatusCode)
            {
                return BadRequest("Invalid StudentId. Student not found in StudentService.");
            }

            // Validate Batch
            var batchRequest = new HttpRequestMessage(HttpMethod.Get, $"http://localhost:5003/api/Batch/{enrollment.BatchId}");
            if (!string.IsNullOrEmpty(token))
            {
                batchRequest.Headers.Add("Authorization", token);
            }
            var batchResponse = await _httpClient.SendAsync(batchRequest);
            if (!batchResponse.IsSuccessStatusCode)
            {
                return BadRequest("Invalid BatchId. Batch not found in BatchService.");
            }

            await _repository.AddEnrollmentAsync(enrollment);
            return CreatedAtAction(nameof(GetEnrollment), new { id = enrollment.EnrollmentId }, enrollment);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutEnrollment(int id, Enrollment enrollment)
        {
            if (id != enrollment.EnrollmentId) return BadRequest();
            await _repository.UpdateEnrollmentAsync(enrollment);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEnrollment(int id)
        {
            var enrollment = await _repository.GetEnrollmentByIdAsync(id);
            if (enrollment == null) return NotFound();
            await _repository.DeleteEnrollmentAsync(id);
            return NoContent();
        }
    }
}
