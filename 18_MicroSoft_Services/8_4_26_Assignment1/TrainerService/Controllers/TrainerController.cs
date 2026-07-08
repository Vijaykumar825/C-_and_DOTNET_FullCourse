using TrainerService.Models;
using TrainerService.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace TrainerService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TrainerController : ControllerBase
    {
        private readonly ITrainerRepository _repository;

        public TrainerController(ITrainerRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Trainer>>> GetTrainers()
        {
            return Ok(await _repository.GetAllTrainersAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Trainer>> GetTrainer(int id)
        {
            var trainer = await _repository.GetTrainerByIdAsync(id);
            if (trainer == null) return NotFound();
            return trainer;
        }

        [HttpPost]
        public async Task<ActionResult<Trainer>> PostTrainer(Trainer trainer)
        {
            await _repository.AddTrainerAsync(trainer);
            return CreatedAtAction(nameof(GetTrainer), new { id = trainer.TrainerId }, trainer);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutTrainer(int id, Trainer trainer)
        {
            if (id != trainer.TrainerId) return BadRequest();
            await _repository.UpdateTrainerAsync(trainer);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTrainer(int id)
        {
            var trainer = await _repository.GetTrainerByIdAsync(id);
            if (trainer == null) return NotFound();
            await _repository.DeleteTrainerAsync(id);
            return NoContent();
        }
    }
}
