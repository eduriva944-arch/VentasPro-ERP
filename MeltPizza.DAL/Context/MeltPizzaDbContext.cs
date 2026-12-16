using System;
using System.Collections.Generic;
using MeltPizza.Entity;
using Microsoft.EntityFrameworkCore;

namespace MeltPizza.DAL.Context;

public partial class MeltPizzaDbContext : DbContext
{
    public MeltPizzaDbContext()
    {
    }

    public MeltPizzaDbContext(DbContextOptions<MeltPizzaDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Caja> Cajas { get; set; }

    public virtual DbSet<Cliente> Clientes { get; set; }

    public virtual DbSet<DetallePedido> DetallePedidos { get; set; }

    public virtual DbSet<Insumo> Insumos { get; set; }

    public virtual DbSet<LogAuditorium> LogAuditoria { get; set; }

    public virtual DbSet<MovimientoStock> MovimientoStocks { get; set; }

    public virtual DbSet<Pago> Pagos { get; set; }

    public virtual DbSet<Pedido> Pedidos { get; set; }

    public virtual DbSet<Plataforma> Plataformas { get; set; }

    public virtual DbSet<Producto> Productos { get; set; }

    public virtual DbSet<RecetaDetalle> RecetaDetalles { get; set; }

    public virtual DbSet<Rol> Rols { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Caja>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Caja__3214EC076A186F98");

            entity.ToTable("Caja");

            entity.Property(e => e.Estado)
                .HasMaxLength(20)
                .HasDefaultValue("Abierta");
            entity.Property(e => e.FechaApertura).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.MontoFinal).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.MontoInicial).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.UsuarioApertura).WithMany(p => p.CajaUsuarioAperturas)
                .HasForeignKey(d => d.UsuarioAperturaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Caja__UsuarioApe__02084FDA");

            entity.HasOne(d => d.UsuarioCierre).WithMany(p => p.CajaUsuarioCierres)
                .HasForeignKey(d => d.UsuarioCierreId)
                .HasConstraintName("FK__Caja__UsuarioCie__02FC7413");
        });

        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Cliente__3214EC075B885AA0");

            entity.ToTable("Cliente");

            entity.Property(e => e.Apellido).HasMaxLength(80);
            entity.Property(e => e.Email).HasMaxLength(120);
            entity.Property(e => e.Nombre).HasMaxLength(80);
            entity.Property(e => e.Telefono).HasMaxLength(30);
        });

        modelBuilder.Entity<DetallePedido>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__DetalleP__3214EC07A6025F31");

            entity.ToTable("DetallePedido");

            entity.Property(e => e.Cantidad).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Observaciones).HasMaxLength(200);
            entity.Property(e => e.PrecioUnitario).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Subtotal).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.Pedido).WithMany(p => p.DetallePedidos)
                .HasForeignKey(d => d.PedidoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__DetallePe__Pedid__693CA210");

            entity.HasOne(d => d.Producto).WithMany(p => p.DetallePedidos)
                .HasForeignKey(d => d.ProductoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__DetallePe__Produ__6A30C649");
        });

        modelBuilder.Entity<Insumo>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Insumo__3214EC07D1326800");

            entity.ToTable("Insumo");

            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.Nombre).HasMaxLength(100);
            entity.Property(e => e.PuntoPedido).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.StockActual).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.UnidadMedida).HasMaxLength(20);
        });

        modelBuilder.Entity<LogAuditorium>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__LogAudit__3214EC07ED5FCD27");

            entity.Property(e => e.Accion).HasMaxLength(50);
            entity.Property(e => e.Descripcion).HasMaxLength(250);
            entity.Property(e => e.Entidad).HasMaxLength(50);
            entity.Property(e => e.FechaHora).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.Usuario).WithMany(p => p.LogAuditoria)
                .HasForeignKey(d => d.UsuarioId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__LogAudito__Usuar__19DFD96B");
        });

        modelBuilder.Entity<MovimientoStock>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Movimien__3214EC0716C48897");

            entity.ToTable("MovimientoStock");

            entity.Property(e => e.Cantidad).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.FechaHora).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Motivo).HasMaxLength(200);
            entity.Property(e => e.TipoMovimiento).HasMaxLength(30);

            entity.HasOne(d => d.Insumo).WithMany(p => p.MovimientoStocks)
                .HasForeignKey(d => d.InsumoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Movimient__Insum__7A672E12");

            entity.HasOne(d => d.Pedido).WithMany(p => p.MovimientoStocks)
                .HasForeignKey(d => d.PedidoId)
                .HasConstraintName("FK__Movimient__Pedid__7C4F7684");

            entity.HasOne(d => d.Usuario).WithMany(p => p.MovimientoStocks)
                .HasForeignKey(d => d.UsuarioId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Movimient__Usuar__7B5B524B");
        });

        modelBuilder.Entity<Pago>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Pago__3214EC075CCB5882");

            entity.ToTable("Pago");

            entity.Property(e => e.Estado)
                .HasMaxLength(30)
                .HasDefaultValue("Pagado");
            entity.Property(e => e.FechaHora).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Importe).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.MedioPago).HasMaxLength(30);

            entity.HasOne(d => d.Caja).WithMany(p => p.Pagos)
                .HasForeignKey(d => d.CajaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Pago__CajaId__09A971A2");

            entity.HasOne(d => d.Pedido).WithMany(p => p.Pagos)
                .HasForeignKey(d => d.PedidoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Pago__PedidoId__08B54D69");
        });

        modelBuilder.Entity<Pedido>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Pedido__3214EC07C1C33ACC");

            entity.ToTable("Pedido");

            entity.HasIndex(e => e.NumeroComanda, "UQ__Pedido__6A06CE0491BF43C3").IsUnique();

            entity.Property(e => e.Canal).HasMaxLength(30);
            entity.Property(e => e.DireccionEntrega).HasMaxLength(200);
            entity.Property(e => e.Estado)
                .HasMaxLength(30)
                .HasDefaultValue("Pendiente");
            entity.Property(e => e.FechaHoraIngreso).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Modalidad).HasMaxLength(30);
            entity.Property(e => e.NumeroComanda).HasMaxLength(50);
            entity.Property(e => e.Total).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.Cliente).WithMany(p => p.Pedidos)
                .HasForeignKey(d => d.ClienteId)
                .HasConstraintName("FK__Pedido__ClienteI__6477ECF3");

            entity.HasOne(d => d.Plataforma).WithMany(p => p.Pedidos)
                .HasForeignKey(d => d.PlataformaId)
                .HasConstraintName("FK__Pedido__Platafor__66603565");

            entity.HasOne(d => d.UsuarioRegistro).WithMany(p => p.Pedidos)
                .HasForeignKey(d => d.UsuarioRegistroId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Pedido__UsuarioR__656C112C");
        });

        modelBuilder.Entity<Plataforma>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Platafor__3214EC0772D54489");

            entity.ToTable("Plataforma");

            entity.HasIndex(e => e.Nombre, "UQ__Platafor__75E3EFCF1A108098").IsUnique();

            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.Nombre).HasMaxLength(50);
        });

        modelBuilder.Entity<Producto>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Producto__3214EC0740F37A53");

            entity.ToTable("Producto");

            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.Categoria).HasMaxLength(50);
            entity.Property(e => e.Nombre).HasMaxLength(100);
            entity.Property(e => e.Precio).HasColumnType("decimal(10, 2)");
        });

        modelBuilder.Entity<RecetaDetalle>(entity =>
        {
            entity.HasKey(e => new { e.ProductoId, e.InsumoId }).HasName("PK__RecetaDe__D8201036C8C9F056");

            entity.ToTable("RecetaDetalle");

            entity.Property(e => e.CantidadRequerida).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.Insumo).WithMany(p => p.RecetaDetalles)
                .HasForeignKey(d => d.InsumoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__RecetaDet__Insum__59063A47");

            entity.HasOne(d => d.Producto).WithMany(p => p.RecetaDetalles)
                .HasForeignKey(d => d.ProductoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__RecetaDet__Produ__5812160E");
        });

        modelBuilder.Entity<Rol>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Rol__3214EC07068B6EC7");

            entity.ToTable("Rol");

            entity.HasIndex(e => e.Nombre, "UQ__Rol__75E3EFCFBA36C06B").IsUnique();

            entity.Property(e => e.Descripcion).HasMaxLength(200);
            entity.Property(e => e.Nombre).HasMaxLength(50);
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Usuario__3214EC07E4B8D52C");

            entity.ToTable("Usuario");

            entity.HasIndex(e => e.Email, "UQ__Usuario__A9D10534CE23E3A3").IsUnique();

            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.Apellido).HasMaxLength(80);
            entity.Property(e => e.Email).HasMaxLength(120);
            entity.Property(e => e.Nombre).HasMaxLength(80);
            entity.Property(e => e.PasswordHash).HasMaxLength(255);

            entity.HasOne(d => d.Rol).WithMany(p => p.Usuarios)
                .HasForeignKey(d => d.RolId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Usuario__RolId__4F7CD00D");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}

