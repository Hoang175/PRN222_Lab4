using System;
using System.Collections.Generic;

namespace DAO.Models;

public partial class Schedule
{
    public int IdSchedule { get; set; }

    public DateOnly? NgayHoc { get; set; }

    public TimeOnly? GioBatDau { get; set; }

    public TimeOnly? GioKetThuc { get; set; }

    public int? IdCourse { get; set; }

    public virtual Course? IdCourseNavigation { get; set; }
}
