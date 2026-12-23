using System;
using System.Collections.Generic;

namespace Labb4_Individuell_Projekt.Models;

public partial class Department
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Staff> Staff { get; set; } = new List<Staff>();
}
