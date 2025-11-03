using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ASPCoreIdentityPractice.Models
{
    public class AuthoriseDbContext : IdentityDbContext
    {
        public AuthoriseDbContext(DbContextOptions options) : base(options)
        {

        }

        protected AuthoriseDbContext()
        {

        }
    }
}
