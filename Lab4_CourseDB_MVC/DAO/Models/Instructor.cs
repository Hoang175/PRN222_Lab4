using System;
using System.Collections.Generic;

namespace DAO.Models;

public partial class Instructor
{
    public int IdInstructor { get; set; }

    public string? TenGiangVien { get; set; }

    public string? Email { get; set; }

    public string? SoDienThoai { get; set; }

    public string? ChuyenMon { get; set; }

    public int? NamKinhNghiem { get; set; }

    public virtual ICollection<Subject> Subjects { get; set; } = new List<Subject>();
}
