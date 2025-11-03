using Microsoft.EntityFrameworkCore;

namespace ASPEnitiyCoreCodeFirstEmp.Models
{
    public class EmployeeDBContext:DbContext
    {
        public EmployeeDBContext(DbContextOptions<EmployeeDBContext> options) : base(options) { }

        public DbSet<Employee> Employees { get; set; }
    }
}
