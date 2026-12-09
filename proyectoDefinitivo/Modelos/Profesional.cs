using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace proyectoDefinitivo.Modelos;

[Table("profesional")]
[Index("IdUsuario", Name = "id_usuario")]
public partial class Profesional
{
    [Key]
    [Column("id_profesional")]
    public int IdProfesional { get; set; }

    [Column("id_usuario")]
    public int IdUsuario { get; set; }

    [Column("nombre_empresa")]
    [StringLength(100)]
    public string? NombreEmpresa { get; set; }

    [Column("nombre")]
    [StringLength(50)]
    public string? Nombre { get; set; }

    [Column("apellido1")]
    [StringLength(50)]
    public string? Apellido1 { get; set; }

    [Column("apellido2")]
    [StringLength(50)]
    public string? Apellido2 { get; set; }

    [Column("notas", TypeName = "text")]
    public string? Notas { get; set; }

    [InverseProperty("IdProfesionalNavigation")]
    public virtual ICollection<Cita> Cita { get; set; } = new List<Cita>();

    [InverseProperty("IdProfesionalNavigation")]
    public virtual ICollection<Fichaje> Fichajes { get; set; } = new List<Fichaje>();

    [ForeignKey("IdUsuario")]
    [InverseProperty("Profesionals")]
    public virtual Usuario IdUsuarioNavigation { get; set; } = null!;

    [ForeignKey("IdProfesional")]
    [InverseProperty("IdProfesionals")]
    public virtual ICollection<Servicio> IdServicios { get; set; } = new List<Servicio>();
}
