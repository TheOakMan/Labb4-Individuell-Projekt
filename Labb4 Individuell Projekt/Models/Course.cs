using System;
using System.Collections.Generic;

namespace Labb4_Individuell_Projekt.Models;

public partial class Course
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public bool IsActive { get; set; }

    public virtual ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}
