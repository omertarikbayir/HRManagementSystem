using HR.Core.Models;
using HR.Data.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace HR.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LeavesController : ControllerBase
    {
        private readonly IRepository<Leave> _repo;
        public LeavesController(IRepository<Leave> repo) => _repo = repo;

        [HttpGet] public async Task<IActionResult> GetAll() => Ok(await _repo.GetAllAsync());
        [HttpGet("{id}")] public async Task<IActionResult> Get(int id) => await _repo.GetByIdAsync(id) is { } l ? Ok(l) : NotFound();
        [HttpPost] public async Task<IActionResult> Create(Leave l) { await _repo.AddAsync(l); await _repo.SaveChangesAsync(); return CreatedAtAction(nameof(Get), new { id = l.Id }, l); }
        [HttpPut("{id}")] public async Task<IActionResult> Update(int id, Leave l) { if (id != l.Id) return BadRequest(); _repo.Update(l); await _repo.SaveChangesAsync(); return NoContent(); }
        [HttpDelete("{id}")] public async Task<IActionResult> Delete(int id) { var e = await _repo.GetByIdAsync(id); if (e == null) return NotFound(); _repo.Delete(e); await _repo.SaveChangesAsync(); return NoContent(); }
    }
}