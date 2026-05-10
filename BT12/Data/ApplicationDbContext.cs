using InventoryManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Supplier> NhàCungCấp { get; set; }
        public DbSet<DeviceType> LoạiThiếtBị { get; set; }
        public DbSet<Device> ThiếtBị { get; set; }
        public DbSet<ImportSlip> PhiếuNhập { get; set; }
        public DbSet<ImportSlipDetail> ChiTiếtPhiếuNhập { get; set; }
        public DbSet<ExportSlip> PhiếuXuất { get; set; }
        public DbSet<ExportSlipDetail> ChiTiếtPhiếuXuất { get; set; }
    }
}