using Microsoft.EntityFrameworkCore;

namespace BankingAPP.Data
{
    public class ProjectDB : DbContext
    {
        public ProjectDB(DbContextOptions<ProjectDB> options) : base(options)
        {

        }
    }
}
