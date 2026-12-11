using Microsoft.EntityFrameworkCore;
using EmployeeManagerApp.Models;

namespace EmployeeManagerApp.Data
{
    public class ApplicationDBContext : DbContext
    {
        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options) : base(options) { }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Equipment> Equipments { get; set; }
    }
}