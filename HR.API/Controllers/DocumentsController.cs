using HR.Core.Models;
using HR.Data.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace HR.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DocumentsController : ControllerBase
    {
        private readonly IRepository<Document> _repo;
        public DocumentsController(IRepository<Document> repo) => _repo = repo;

        [HttpGet] public async Task<IActionResult> GetAll() => Ok(await _repo.GetAllAsync());
        [HttpPost] public async Task<IActionResult> Create(Document d) { await _repo.AddAsync(d); await _repo.SaveChangesAsync(); return Ok(d); }
    }
}