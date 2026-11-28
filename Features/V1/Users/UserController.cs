using BankingAPP.Data;
using BankingAPP.Features.V1.Users.DTO;
using Mapster;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BankingAPP.Features.V1.Users
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly ProjectDB _db;
        public UserController(ProjectDB db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var user = await _db.Users
                .AsNoTracking()
                .ToListAsync();
            return Ok(user.Adapt<IEnumerable<GetUserDTO>>());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var user = await _db.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);
            if (user == null)
            {
                return NotFound();
            }
            return Ok(user.Adapt<GetUserDTO>());
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateUserDTO dto)
        {
            var user = dto.Adapt<User>();
            await _db.AddAsync(user);
            await _db.SaveChangesAsync();
            var results = user.Adapt<GetUserDTO>();
            return CreatedAtAction(nameof(GetById), new { id = user.Id }, results);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(Guid id, PutUserDTO dto)
        {
            var user = await _db.Users.FirstOrDefaultAsync(x => x.Id == id);
            if (user == null)
            {
                return NotFound();
            }
            dto.Adapt(user);
            await _db.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var user = await _db.Users.FirstOrDefaultAsync(x => x.Id == id);
            if (user == null)
            {
                return NotFound();
            }
            _db.Remove(user);
            await _db.SaveChangesAsync();
            return NoContent();
        }


    }

}
