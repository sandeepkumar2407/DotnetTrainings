using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ASPCoreMVCAuthIdentity.Models
{
    public class IdentityContext:IdentityDbContext
    {
        public IdentityContext(DbContextOptions options) : base(options)
        {

        }
        protected IdentityContext()
        {

        }
    }
}
