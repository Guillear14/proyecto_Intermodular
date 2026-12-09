using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace proyectoDefinitivo.Modelos;

public partial class ProyectoContext : DbContext
{
    public ProyectoContext()
    {
    }

    public ProyectoContext(DbContextOptions<ProyectoContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Cita> Citas { get; set; }

    public virtual DbSet<Cliente> Clientes { get; set; }

    public virtual DbSet<Fichaje> Fichajes { get; set; }

    public virtual DbSet<Permiso> Permisos { get; set; }

    public virtual DbSet<Profesional> Profesionals { get; set; }

    public virtual DbSet<Rol> Rols { get; set; }

    public virtual DbSet<Servicio> Servicios { get; set; }

    public virtual DbSet<Ticket> Tickets { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseMySQL("server=127.0.0.1;port=3306;database=proyecto;user=root;password=mysql");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Cita>(entity =>
        {
            entity.HasKey(e => e.IdCita).HasName("PRIMARY");

            entity.Property(e => e.Estado).HasDefaultValueSql("'pendiente'");

            entity.HasOne(d => d.IdClienteNavigation).WithMany(p => p.Cita)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("citas_ibfk_2");

            entity.HasOne(d => d.IdProfesionalNavigation).WithMany(p => p.Cita)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("citas_ibfk_1");

            entity.HasMany(d => d.IdServicios).WithMany(p => p.IdCita)
                .UsingEntity<Dictionary<string, object>>(
                    "CitaTieneServicio",
                    r => r.HasOne<Servicio>().WithMany()
                        .HasForeignKey("IdServicio")
                        .HasConstraintName("cita_tiene_servicio_ibfk_2"),
                    l => l.HasOne<Cita>().WithMany()
                        .HasForeignKey("IdCita")
                        .HasConstraintName("cita_tiene_servicio_ibfk_1"),
                    j =>
                    {
                        j.HasKey("IdCita", "IdServicio").HasName("PRIMARY");
                        j.ToTable("cita_tiene_servicio");
                        j.HasIndex(new[] { "IdServicio" }, "id_servicio");
                        j.IndexerProperty<int>("IdCita").HasColumnName("id_cita");
                        j.IndexerProperty<int>("IdServicio").HasColumnName("id_servicio");
                    });
        });

        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.HasKey(e => e.IdCliente).HasName("PRIMARY");

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.Clientes).HasConstraintName("cliente_ibfk_1");
        });

        modelBuilder.Entity<Fichaje>(entity =>
        {
            entity.HasKey(e => e.IdFichaje).HasName("PRIMARY");

            entity.HasOne(d => d.IdProfesionalNavigation).WithMany(p => p.Fichajes).HasConstraintName("fichajes_ibfk_1");
        });

        modelBuilder.Entity<Permiso>(entity =>
        {
            entity.HasKey(e => e.IdPermiso).HasName("PRIMARY");
        });

        modelBuilder.Entity<Profesional>(entity =>
        {
            entity.HasKey(e => e.IdProfesional).HasName("PRIMARY");

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.Profesionals).HasConstraintName("profesional_ibfk_1");

            entity.HasMany(d => d.IdServicios).WithMany(p => p.IdProfesionals)
                .UsingEntity<Dictionary<string, object>>(
                    "ProfesionalTieneServicio",
                    r => r.HasOne<Servicio>().WithMany()
                        .HasForeignKey("IdServicio")
                        .HasConstraintName("profesional_tiene_servicio_ibfk_2"),
                    l => l.HasOne<Profesional>().WithMany()
                        .HasForeignKey("IdProfesional")
                        .HasConstraintName("profesional_tiene_servicio_ibfk_1"),
                    j =>
                    {
                        j.HasKey("IdProfesional", "IdServicio").HasName("PRIMARY");
                        j.ToTable("profesional_tiene_servicio");
                        j.HasIndex(new[] { "IdServicio" }, "id_servicio");
                        j.IndexerProperty<int>("IdProfesional").HasColumnName("id_profesional");
                        j.IndexerProperty<int>("IdServicio").HasColumnName("id_servicio");
                    });
        });

        modelBuilder.Entity<Rol>(entity =>
        {
            entity.HasKey(e => e.IdRol).HasName("PRIMARY");

            entity.HasMany(d => d.IdPermisos).WithMany(p => p.IdRols)
                .UsingEntity<Dictionary<string, object>>(
                    "PermisosHasRol",
                    r => r.HasOne<Permiso>().WithMany()
                        .HasForeignKey("IdPermiso")
                        .HasConstraintName("permisos_has_rol_ibfk_2"),
                    l => l.HasOne<Rol>().WithMany()
                        .HasForeignKey("IdRol")
                        .HasConstraintName("permisos_has_rol_ibfk_1"),
                    j =>
                    {
                        j.HasKey("IdRol", "IdPermiso").HasName("PRIMARY");
                        j.ToTable("permisos_has_rol");
                        j.HasIndex(new[] { "IdPermiso" }, "id_permiso");
                        j.IndexerProperty<int>("IdRol").HasColumnName("id_rol");
                        j.IndexerProperty<int>("IdPermiso").HasColumnName("id_permiso");
                    });
        });

        modelBuilder.Entity<Servicio>(entity =>
        {
            entity.HasKey(e => e.IdServicio).HasName("PRIMARY");
        });

        modelBuilder.Entity<Ticket>(entity =>
        {
            entity.HasKey(e => e.IdTicket).HasName("PRIMARY");

            entity.HasOne(d => d.IdCitaNavigation).WithMany(p => p.Tickets).HasConstraintName("ticket_ibfk_1");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.IdUsuario).HasName("PRIMARY");

            entity.HasOne(d => d.IdRolNavigation).WithMany(p => p.Usuarios)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("usuario_ibfk_1");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
