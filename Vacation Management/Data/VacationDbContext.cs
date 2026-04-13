using Microsoft.EntityFrameworkCore;
using Vacation_Management.Models;

namespace Vacation_Management.Data
{
    public class VacationDbContext: DbContext
    {
        public VacationDbContext(DbContextOptions<VacationDbContext> options) : base(options)
        {

        }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<VacationType> VacationTypes { get; set; }
        public DbSet<RequestVacation> RequestVacations { get; set; }
        public DbSet<VacationPlan> VacationPlans { get; set; }
    }
}
