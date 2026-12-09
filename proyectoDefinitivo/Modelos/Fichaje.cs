using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace proyectoDefinitivo.Modelos;

[Table("fichajes")]
[Index("IdProfesional", Name = "id_profesional")]
public partial class Fichaje
{
    [Key]
    [Column("id_fichaje")]
    public int IdFichaje { get; set; }

    [Column("hora_entrada", TypeName = "datetime")]
    public DateTime HoraEntrada { get; set; }

    [Column("hora_salida", TypeName = "datetime")]
    public DateTime? HoraSalida { get; set; }

    [Column("id_profesional")]
    public int IdProfesional { get; set; }

    [ForeignKey("IdProfesional")]
    [InverseProperty("Fichajes")]
    public virtual Profesional IdProfesionalNavigation { get; set; } = null!;
}
