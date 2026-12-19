
namespace Infrastructure.Fiscal;

using Domain.Fiscal;
using Microsoft.EntityFrameworkCore;

internal sealed class FiscalDbContext(DbContextOptions<FiscalDbContext> options) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Estatus>().ToTable("estatus", "fiscal").HasKey(e => e.Codigo);
        modelBuilder.Entity<TipoContribuyente>().ToTable("tipo_contribuyente", "fiscal").HasKey(t => t.Codigo);
        modelBuilder.Entity<TipoDocumento>().ToTable("tipo_documento", "fiscal").HasKey(t => t.Codigo);
        modelBuilder.Entity<ParametroImpuesto>().ToTable("parametro_impuesto", "fiscal")
            .HasKey(p => new { p.Impuesto, p.VigenteDesde });

        modelBuilder.Entity<Contribuyente>(entity =>
        {
            entity.HasKey(c => c.RncCedula);
            entity.ToView("v_contribuyente", "fiscal");
            entity.Property(c => c.RncCedula).HasColumnName("rncCedula");
            entity.Property(c => c.Nombre).HasColumnName("nombre");
            entity.Property(c => c.Tipo).HasColumnName("tipo");
            entity.Property(c => c.Estatus).HasColumnName("estatus");
            entity.Property(c => c.TipoDocumento).HasColumnName("tipoDocumento");
        });
        modelBuilder.Entity<Comprobante>(entity =>
        {
            entity.HasKey(c => new { c.RncCedula, c.Ncf });
            entity.ToView("v_comprobante", "fiscal");
            entity.Property(c => c.RncCedula).HasColumnName("rncCedula");
            entity.Property(c => c.Ncf).HasColumnName("NCF");
            entity.Property(c => c.Monto).HasColumnName("monto");
            entity.Property(c => c.FechaEmision).HasColumnName("fechaEmision");
            entity.Property(c => c.TasaItbis).HasColumnName("tasaItbis");
        });
    }
}
