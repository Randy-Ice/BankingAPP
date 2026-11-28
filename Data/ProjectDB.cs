using BankingAPP.Features.V1.Accounts;
using BankingAPP.Features.V1.Users;
using Microsoft.EntityFrameworkCore;

namespace BankingAPP.Data
{
    public class ProjectDB : DbContext
    {
        public ProjectDB(DbContextOptions<ProjectDB> options) : base(options)
        {

        }
        public DbSet<User> Users { get; set; }
        public DbSet<Account> Account { get; set; }
    }
}
