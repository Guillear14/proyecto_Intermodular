using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace proyectoDefinitivo.Modelos;

[Table("servicio")]
public partial class Servicio
{
    [Key]
    [Column("id_servicio")]
    public int IdServicio { get; set; }

    [Column("nombre_servicio")]
    [StringLength(100)]
    public string? NombreServicio { get; set; }

    [Column("precio")]
    [Precision(6)]
    public decimal? Precio { get; set; }

    [Column("duracion", TypeName = "time")]
    public TimeSpan? Duracion { get; set; }

    [ForeignKey("IdServicio")]
    [InverseProperty("IdServicios")]
    public virtual ICollection<Cita> IdCita { get; set; } = new List<Cita>();

    [ForeignKey("IdServicio")]
    [InverseProperty("IdServicios")]
    public virtual ICollection<Profesional> IdProfesionals { get; set; } = new List<Profesional>();
}
