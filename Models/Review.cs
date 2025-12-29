using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class Review
{
    public int ReviewId { get; set; }

    public int AppointmentId { get; set; }

    public int ReviewerId { get; set; }

    public int RevieweeId { get; set; }

    public string ReviewTarget { get; set; } = null!;

    public int? Rating { get; set; }

    public string? Comment { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual Appointment Appointment { get; set; } = null!;
}
