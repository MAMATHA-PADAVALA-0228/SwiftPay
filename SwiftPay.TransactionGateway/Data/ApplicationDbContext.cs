using Microsoft.EntityFrameworkCore;
using SwiftPay.TransactionGateway.Models;

namespace SwiftPay.TransactionGateway.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        public DbSet<Payment> Payments { get; set; }
    
    }
}
