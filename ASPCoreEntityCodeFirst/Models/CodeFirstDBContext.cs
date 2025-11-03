using Microsoft.EntityFrameworkCore;

namespace ASPCoreEntityCodeFirst.Models
{
    public class CodeFirstDBContext:DbContext
    {
        public CodeFirstDBContext(DbContextOptions<CodeFirstDBContext> options) : base(options) { }

        public DbSet<Student> Students { get; set; }
    }
}
