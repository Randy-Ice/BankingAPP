using BankingAPP.Features.V1.Users;

namespace BankingAPP.Features.V1.Accounts
{
    public class Account
    {
        public Guid Id { get; set; }
        public string AccountNumber { get; set; }
        public decimal CheckingBalance { get; set; }
        public decimal SavingsBalance { get; set; }
        public decimal Debt { get; set; }
        //associations
        public Guid UserId { get; set; }
        public User User { get; set; }
    }
}
