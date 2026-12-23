using System;
using System.Collections.Generic;

namespace Labb4_Individuell_Projekt.Models;

public partial class Staff
{
    public int Id { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string SocialSecurityNumber { get; set; } = null!;

    public DateOnly DateOfEmployment { get; set; }

    public decimal Salary { get; set; }

    public int StaffRoleId { get; set; }

    public int DepartmentId { get; set; }

    public virtual ICollection<Class> Classes { get; set; } = new List<Class>();

    public virtual Department Department { get; set; } = null!;

    public virtual ICollection<Grade> Grades { get; set; } = new List<Grade>();

    public virtual StaffRole StaffRole { get; set; } = null!;
}
