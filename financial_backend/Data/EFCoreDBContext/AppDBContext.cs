// garmentsiq/Data/AppDBContext.cs
using garmentsiq.Controllers;
using garmentsiq.IdentityModels;
using garmentsiq.Models;
using Microsoft.EntityFrameworkCore;

namespace garmentsiq.Data
{
    public class AppDBContext : DbContext
    {
        public AppDBContext(DbContextOptions<AppDBContext> options) : base(options) { }

           public DbSet<MachineComplain> MachineComplain { get; set; }
        public DbSet<Machine> Machine { get; set; }
        public DbSet<Operator> Operator { get; set; }
        public DbSet<RepairInfo> RepairInfo { get; set; }
        public DbSet<SpareParts> SpareParts { get; set; }
        public DbSet<Technician> Technician { get; set; }
        public DbSet<Unit> Unit { get; set; }
        //public DbSet<User> User { get; set; }
        public DbSet<Zone> Zone { get; set; }
        public DbSet<UserEditDto> Userinfo { get; set; }
      
    }
}