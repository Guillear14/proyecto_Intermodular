using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace proyectoDefinitivo.Modelos;

[Table("cliente")]
[Index("IdUsuario", Name = "id_usuario")]
public partial class Cliente
{
    [Key]
    [Column("id_cliente")]
    public int IdCliente { get; set; }

    [Column("id_usuario")]
    public int IdUsuario { get; set; }

    [Column("nombre")]
    [StringLength(50)]
    public string? Nombre { get; set; }

    [Column("apellido1")]
    [StringLength(50)]
    public string? Apellido1 { get; set; }

    [Column("apellido2")]
    [StringLength(50)]
    public string? Apellido2 { get; set; }

    [Column("telefono")]
    [StringLength(15)]
    public string? Telefono { get; set; }

    [Column("notas", TypeName = "text")]
    public string? Notas { get; set; }

    [InverseProperty("IdClienteNavigation")]
    public virtual ICollection<Cita> Cita { get; set; } = new List<Cita>();

    [ForeignKey("IdUsuario")]
    [InverseProperty("Clientes")]
    public virtual Usuario IdUsuarioNavigation { get; set; } = null!;
}
