using System;
using System.Collections.Generic;

namespace Labb4_Individuell_Projekt.Models;

public partial class GradeScore
{
    public int Id { get; set; }

    public decimal Points { get; set; }

    public string Letter { get; set; } = null!;

    public virtual ICollection<Grade> Grades { get; set; } = new List<Grade>();
}
