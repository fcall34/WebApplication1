using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class Appointment
{
    public int AppointmentId { get; set; }

    public DateOnly AppointmentDate { get; set; }

    public int AppointmentStatus { get; set; }

    public int ProviderId { get; set; }

    public int ClientId { get; set; }

    public int ServiceId { get; set; }

    public TimeOnly AppointmentTime { get; set; }

    public bool? IsComplete { get; set; }

    public virtual User Client { get; set; } = null!;

    public virtual User Provider { get; set; } = null!;

    public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();

    public virtual Service Service { get; set; } = null!;
}
