using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace proyectoDefinitivo.Modelos;

[Table("citas")]
[Index("IdCliente", Name = "id_cliente")]
[Index("IdProfesional", Name = "id_profesional")]
public partial class Cita
{
    [Key]
    [Column("id_cita")]
    public int IdCita { get; set; }

    [Column("fecha", TypeName = "date")]
    public DateTime? Fecha { get; set; }

    [Column("hora_inicio", TypeName = "time")]
    public TimeSpan? HoraInicio { get; set; }

    [Column("hora_fin", TypeName = "time")]
    public TimeSpan? HoraFin { get; set; }

    [Column("estado", TypeName = "enum('pendiente','realizada','anulada')")]
    public string? Estado { get; set; }

    [Column("id_profesional")]
    public int IdProfesional { get; set; }

    [Column("id_cliente")]
    public int IdCliente { get; set; }

    [ForeignKey("IdCliente")]
    [InverseProperty("Cita")]
    public virtual Cliente IdClienteNavigation { get; set; } = null!;

    [ForeignKey("IdProfesional")]
    [InverseProperty("Cita")]
    public virtual Profesional IdProfesionalNavigation { get; set; } = null!;

    [InverseProperty("IdCitaNavigation")]
    public virtual ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();

    [ForeignKey("IdCita")]
    [InverseProperty("IdCita")]
    public virtual ICollection<Servicio> IdServicios { get; set; } = new List<Servicio>();
}
