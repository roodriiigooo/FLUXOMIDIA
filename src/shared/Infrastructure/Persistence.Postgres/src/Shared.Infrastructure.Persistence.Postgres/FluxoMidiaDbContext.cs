using Billing.Domain; // ADICIONADO
using MediaAsset.Domain;
using Microsoft.EntityFrameworkCore;
using ProcessingJob.Domain;

namespace Shared.Infrastructure.Persistence.Postgres;

public class FluxoMidiaDbContext : DbContext
{
    public FluxoMidiaDbContext(DbContextOptions<FluxoMidiaDbContext> options) : base(options) { }

    public DbSet<MediaAsset.Domain.MediaAsset> MediaAssets { get; set; }
    public DbSet<ProcessingJob.Domain.ProcessingJob> ProcessingJobs { get; set; }

    // NOVOS DBSETS
    public DbSet<Voucher> Vouchers { get; set; }
    public DbSet<VoucherOption> VoucherOptions { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ProcessingJob.Domain.ProcessingJob>(builder =>
        {
            builder.OwnsMany(job => job.Tasks, tasksBuilder =>
            {
                tasksBuilder.ToJson();
            });
            builder.Property(p => p.DesiredDistributionChannels).HasColumnType("jsonb");
            builder.Property(p => p.Version).IsRowVersion();
        });

        // NOVA CONFIGURAÇÃO PARA VOUCHER
        modelBuilder.Entity<Voucher>(builder =>
        {
            builder.HasKey(v => v.Id);
            builder.HasIndex(v => v.Code).IsUnique(); // Garante que os códigos de voucher sejam únicos
            builder.Property(v => v.Code).IsRequired();
            builder.Property(v => v.Amount).IsRequired();
        });

        // NOVA CONFIGURAÇÃO PARA VOUCHEROPTION
        modelBuilder.Entity<VoucherOption>(builder =>
        {
            builder.HasKey(vo => vo.Id);
            builder.Property(vo => vo.Price).HasColumnType("decimal(18,2)"); // Configura para dinheiro
        });

        base.OnModelCreating(modelBuilder);
    }
}