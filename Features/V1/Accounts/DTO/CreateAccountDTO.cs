namespace BankingAPP.Features.V1.Accounts.DTO
{
    public class CreateAccountDTO
    {
        public string AccountNumber { get; set; }
        public decimal CheckingBalance { get; set; }
        public decimal SavingsBalance { get; set; }
        public decimal Debt { get; set; }
        public Guid UserId { get; set; }
    }
}
