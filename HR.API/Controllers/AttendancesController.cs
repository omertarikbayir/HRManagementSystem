using HR.Core.Models;
using HR.Data.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace HR.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AttendancesController : ControllerBase
    {
        private readonly IRepository<Attendance> _repo;
        public AttendancesController(IRepository<Attendance> repo) => _repo = repo;

        [HttpGet] public async Task<IActionResult> GetAll() => Ok(await _repo.GetAllAsync());
        [HttpGet("{id}")] public async Task<IActionResult> Get(int id) => await _repo.GetByIdAsync(id) is { } a ? Ok(a) : NotFound();
        [HttpPost] public async Task<IActionResult> Create(Attendance a) { await _repo.AddAsync(a); await _repo.SaveChangesAsync(); return CreatedAtAction(nameof(Get), new { id = a.Id }, a); }
    }
}