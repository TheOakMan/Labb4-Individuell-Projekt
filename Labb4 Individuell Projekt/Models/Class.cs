using System;
using System.Collections.Generic;

namespace Labb4_Individuell_Projekt.Models;

public partial class Class
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int StaffId { get; set; }

    public virtual Staff Staff { get; set; } = null!;

    public virtual ICollection<Student> Students { get; set; } = new List<Student>();
}
