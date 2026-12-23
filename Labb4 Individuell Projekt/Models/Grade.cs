using System;
using System.Collections.Generic;

namespace Labb4_Individuell_Projekt.Models;

public partial class Grade
{
    public int Id { get; set; }

    public DateOnly GradeDate { get; set; }

    public int EnrollmentId { get; set; }

    public int GradeScoreId { get; set; }

    public int StaffId { get; set; }

    public virtual Enrollment Enrollment { get; set; } = null!;

    public virtual GradeScore GradeScore { get; set; } = null!;

    public virtual Staff Staff { get; set; } = null!;
}
