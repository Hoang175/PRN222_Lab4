using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class Adv02Dto
    {
        public string TenGiangVien { get; set; }
        public string TenKhoaHoc { get; set; }
        public int SoLuongSinhVien { get; set; }
    }

    // THÊM MỚI CHO ADV04
    public class Adv04Dto
    {
        public string TenGiangVien { get; set; }
        public string TenKhoaHoc { get; set; }
    }



    public class Adv07Dto
    {
        public string TenGiangVien { get; set; }
        public List<DAO.Models.Course> Top3Courses { get; set; }
    }

    public class Adv08Dto
    {
        public string TenGiangVien { get; set; }
        public int TongSoKhoaHoc { get; set; }
    }

    public class Adv09Dto
    {
        public int Count { get; set; }
        public List<DAO.Models.Instructor> GiangViens { get; set; }
    }
}
