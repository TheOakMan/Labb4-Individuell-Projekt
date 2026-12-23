using System;
using System.Collections.Generic;

namespace Labb4_Individuell_Projekt.Models;

public partial class Enrollment
{
    public int Id { get; set; }

    public bool IsOngoing { get; set; }

    public int CourseId { get; set; }

    public int StudentId { get; set; }

    public virtual Course Course { get; set; } = null!;

    public virtual ICollection<Grade> Grades { get; set; } = new List<Grade>();

    public virtual Student Student { get; set; } = null!;
}
