using System;
using System.Collections.Generic;

namespace DAO.Models;

public partial class Course
{
    public int Id { get; set; }

    public string? TenKhoaHoc { get; set; }

    public decimal? HocPhi { get; set; }

    public int? ThoiLuong { get; set; }

    public int? SoLuongSinhVien { get; set; }

    public int? IdSubject { get; set; }

    public virtual ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();

    public virtual Subject? IdSubjectNavigation { get; set; }

    public virtual ICollection<Schedule> Schedules { get; set; } = new List<Schedule>();
}
