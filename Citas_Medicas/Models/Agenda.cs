using System;
using System.Collections.Generic;

namespace Citas_Medicas.Models;

public partial class Agenda
{
    public int IdAgenda { get; set; }

    public int IdDoctor { get; set; }

    public string? DiaSemana { get; set; }

    public TimeOnly? Horario { get; set; }

    public virtual ICollection<Cita> Citas { get; set; } = new List<Cita>();

    public virtual Doctor IdDoctorNavigation { get; set; } = null!;
}
