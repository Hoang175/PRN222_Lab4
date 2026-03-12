using System;
using System.Collections.Generic;

namespace DAO.Models;

public partial class Subject
{
    public int IdSubject { get; set; }

    public string? TenMonHoc { get; set; }

    public string? MoTa { get; set; }

    public string? CapDo { get; set; }

    public int? IdInstructor { get; set; }

    public virtual ICollection<Course> Courses { get; set; } = new List<Course>();

    public virtual Instructor? IdInstructorNavigation { get; set; }
}
