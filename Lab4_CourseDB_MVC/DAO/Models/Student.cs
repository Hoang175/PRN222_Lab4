using System;
using System.Collections.Generic;

namespace DAO.Models;

public partial class Student
{
    public int IdStudent { get; set; }

    public string? TenSinhVien { get; set; }

    public string? Email { get; set; }

    public DateOnly? NgaySinh { get; set; }

    public string? SoDienThoai { get; set; }

    public virtual ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}
