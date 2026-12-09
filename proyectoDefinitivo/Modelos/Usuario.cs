using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace proyectoDefinitivo.Modelos;

[Table("usuario")]
[Index("Email", Name = "email", IsUnique = true)]
[Index("IdRol", Name = "id_rol")]
[Index("NomUsuario", Name = "nom_usuario", IsUnique = true)]
public partial class Usuario
{
    [Key]
    [Column("id_usuario")]
    public int IdUsuario { get; set; }

    [Column("nom_usuario")]
    [StringLength(50)]
    public string NomUsuario { get; set; } = null!;

    [Column("password")]
    [StringLength(255)]
    public string Password { get; set; } = null!;

    [Column("tipo_usuario", TypeName = "enum('profesional','cliente')")]
    public string TipoUsuario { get; set; } = null!;

    [Column("email")]
    [StringLength(100)]
    public string Email { get; set; } = null!;

    [Column("id_rol")]
    public int IdRol { get; set; }

    [InverseProperty("IdUsuarioNavigation")]
    public virtual ICollection<Cliente> Clientes { get; set; } = new List<Cliente>();

    [ForeignKey("IdRol")]
    [InverseProperty("Usuarios")]
    public virtual Rol IdRolNavigation { get; set; } = null!;

    [InverseProperty("IdUsuarioNavigation")]
    public virtual ICollection<Profesional> Profesionals { get; set; } = new List<Profesional>();
}
