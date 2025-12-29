using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class Service
{
    public int ServiceId { get; set; }

    public int ProviderId { get; set; }

    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public decimal Cost { get; set; }

    public string Location { get; set; } = null!;

    public bool? Available { get; set; }

    public DateTime? CreatedAt { get; set; }

    public int CategoryId { get; set; }

    public DateOnly? ExpirationDate { get; set; }

    public TimeOnly? StartTime { get; set; }

    public TimeOnly? EndTime { get; set; }

    public DateOnly StartDate { get; set; }

    public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();

    public virtual Category Category { get; set; } = null!;

    public virtual User Provider { get; set; } = null!;
}
