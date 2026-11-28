using BankingAPP.Features.V1.Users.DTO;

namespace BankingAPP.Features.V1.Accounts.DTO
{
    public class GetAccountDTO
    {
        public Guid Id { get; set; }
        public string AccountNumber { get; set; }
        public decimal CheckingBalance { get; set; }
        public decimal SavingsBalance { get; set; }
        public decimal Debt { get; set; }
        public GetUserDTO User { get; set; }
    }
}
