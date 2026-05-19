using HR.Core.Models;
using HR.Data.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace HR.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SalariesController : ControllerBase
    {
        private readonly IRepository<Salary> _repo;
        public SalariesController(IRepository<Salary> repo) => _repo = repo;

        [HttpGet] public async Task<IActionResult> GetAll() => Ok(await _repo.GetAllAsync());
        [HttpPost] public async Task<IActionResult> Create(Salary s) { await _repo.AddAsync(s); await _repo.SaveChangesAsync(); return CreatedAtAction(nameof(Get), new { id = s.Id }, s); }
        [HttpGet("{id}")] public async Task<IActionResult> Get(int id) => await _repo.GetByIdAsync(id) is { } s ? Ok(s) : NotFound();
    }
}