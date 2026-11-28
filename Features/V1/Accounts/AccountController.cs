using BankingAPP.Data;
using BankingAPP.Features.V1.Accounts.DTO;
using Mapster;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BankingAPP.Features.V1.Accounts
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly ProjectDB _db;
        public AccountController(ProjectDB db)
        {
            _db = db;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var account = await _db.Account
                .AsNoTracking()
                .Include(x => x.User)
                .FirstOrDefaultAsync(x => x.Id == id);
            if (account == null)
            {
                return NotFound();
            }
            return Ok(account.Adapt<GetAccountDTO>());
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateAccountDTO dto)
        {
            var account = dto.Adapt<Account>();
            await _db.AddAsync(account);
            await _db.SaveChangesAsync();
            var results = account.Adapt<GetAccountDTO>();
            return CreatedAtAction(nameof(GetById), new { id = account.Id }, results);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(Guid id, PutAccountDTO dto)
        {
            var account = await _db.Account.FirstOrDefaultAsync(x => x.Id == id);
            if (account == null)
            {
                return NotFound();
            }
            dto.Adapt(account);
            await _db.SaveChangesAsync();
            return NoContent();
        }

        [HttpPut("{accountNumber}/pay")]
        public async Task<IActionResult> Pay(string accountNumber, PayCreditCardDTO dto)
        {
            var account = await _db.Account.FirstOrDefaultAsync(x => x.AccountNumber == accountNumber);
            if (account == null)
            {
                return NotFound();
            }
            if (dto.Amount > account.SavingsBalance)
            {
                return BadRequest("Insufficiant Funds");
            }
            if (dto.Amount > account.Debt)
            {
                return BadRequest("Payment exceeds current debt.");
            }
            account.SavingsBalance -= dto.Amount;
            account.Debt -= dto.Amount;
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
