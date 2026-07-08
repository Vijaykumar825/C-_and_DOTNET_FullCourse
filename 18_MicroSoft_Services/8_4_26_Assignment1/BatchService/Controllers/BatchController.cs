using BatchService.Models;
using BatchService.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace BatchService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class BatchController : ControllerBase
    {
        private readonly IBatchRepository _repository;

        public BatchController(IBatchRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Batch>>> GetBatches()
        {
            return Ok(await _repository.GetAllBatchesAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Batch>> GetBatch(int id)
        {
            var batch = await _repository.GetBatchByIdAsync(id);
            if (batch == null) return NotFound();
            return batch;
        }

        [HttpPost]
        public async Task<ActionResult<Batch>> PostBatch(Batch batch)
        {
            await _repository.AddBatchAsync(batch);
            return CreatedAtAction(nameof(GetBatch), new { id = batch.BatchId }, batch);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutBatch(int id, Batch batch)
        {
            if (id != batch.BatchId) return BadRequest();
            await _repository.UpdateBatchAsync(batch);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBatch(int id)
        {
            var batch = await _repository.GetBatchByIdAsync(id);
            if (batch == null) return NotFound();
            await _repository.DeleteBatchAsync(id);
            return NoContent();
        }
    }
}
