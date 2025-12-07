using Fyp_core_backend.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace Fyp_core_backend.Data

{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions options) : base(options) { }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<WorkflowProcessItem> WorkflowProcessItems { get; set; }
        public DbSet<KeyMapping> KeyMappings { get; set; }
        public DbSet<User> Users { get; set; }
    }
}
