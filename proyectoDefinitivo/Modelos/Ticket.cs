using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace proyectoDefinitivo.Modelos;

[Table("ticket")]
[Index("IdCita", Name = "id_cita")]
public partial class Ticket
{
    [Key]
    [Column("id_ticket")]
    public int IdTicket { get; set; }

    [Column("id_cita")]
    public int IdCita { get; set; }

    [Column("fecha_emision", TypeName = "datetime")]
    public DateTime FechaEmision { get; set; }

    [Column("precio_servicios")]
    [Precision(8)]
    public decimal PrecioServicios { get; set; }

    [Column("iva")]
    [Precision(4)]
    public decimal Iva { get; set; }

    [Column("total")]
    [Precision(8)]
    public decimal Total { get; set; }

    [Column("metodo_pago")]
    [StringLength(50)]
    public string MetodoPago { get; set; } = null!;

    [ForeignKey("IdCita")]
    [InverseProperty("Tickets")]
    public virtual Cita IdCitaNavigation { get; set; } = null!;
}
