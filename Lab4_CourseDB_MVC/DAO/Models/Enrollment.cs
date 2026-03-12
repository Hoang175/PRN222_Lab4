using System;
using System.Collections.Generic;

namespace DAO.Models;

public partial class Enrollment
{
    public int IdEnrollment { get; set; }

    public int? StudentId { get; set; }

    public int? CourseId { get; set; }

    public virtual Course? Course { get; set; }

    public virtual Student? Student { get; set; }
}
