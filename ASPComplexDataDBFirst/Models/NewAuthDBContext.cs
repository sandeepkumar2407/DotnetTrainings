using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ASPComplexDataDBFirst.Models
{
    public class NewAuthDBContext : IdentityDbContext

    {
        public NewAuthDBContext(DbContextOptions options) : base(options)
        {

        }

        protected NewAuthDBContext()
        {
             
        }
    }
}
