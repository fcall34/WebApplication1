using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class Category
{
    public int CategoryId { get; set; }

    public string CategoryDescription { get; set; } = null!;

    public virtual ICollection<Service> Services { get; set; } = new List<Service>();
}
