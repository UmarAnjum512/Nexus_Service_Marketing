using Microsoft.EntityFrameworkCore;
using Nexus_Service_Marketing.Models;

namespace Nexus_Service_Marketing.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext (DbContextOptions Options) : base(Options) 
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<RetailShop> RetailShops { get; set; }
        public DbSet<Vendor> Vendors { get; set; }
        public DbSet<Equipment> Equipments { get; set; }
        public DbSet<Plan> Plans { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Bill> Bills { get; set; }
        public DbSet<EquipmentIssue> EquipmentIssues { get; set; }

        public DbSet<FeasibilityCheck> Feasibilities { get; set; }
        public DbSet<Connection> Connections { get; set; }
        public DbSet<Contact> Contacts { get; set; }




       

    }

}
