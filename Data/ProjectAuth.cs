using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BankingAPP.Data
{
    public class ProjectAuth : IdentityDbContext<IdentityUser>
    {
        public ProjectAuth(DbContextOptions<ProjectAuth> options) : base(options)
        {

        }
    }
}
