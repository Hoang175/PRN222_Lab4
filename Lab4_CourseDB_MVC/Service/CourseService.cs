using DAO.Models;
using Repository;

namespace Service
{
    public class CourseService : ICourseService
    {
        private readonly ICourseRepository _repository;

        public CourseService(ICourseRepository repository)
        {
            _repository = repository;
        }

        // ADV01: Khóa học CÙNG môn học có CÙNG số lượng sinh viên
        public List<Course> GetAdv01()
        {
            // Rút kinh nghiệm từ lab trước, ta dùng AsEnumerable() trước khi GroupBy
            return _repository.GetAllCourses().AsEnumerable()
                .GroupBy(c => new { c.IdSubject, c.SoLuongSinhVien })
                .Where(g => g.Count() > 1)
                .SelectMany(g => g)
                .ToList();
        }

        // ADV02: Khóa học có số lượng sinh viên nhiều nhất theo TỪNG giảng viên
        public List<Adv02Dto> GetAdv02()
        {
            return _repository.GetAllInstructors().AsEnumerable()
                .Select(i => {
                    // Lấy tất cả khóa học của giảng viên này
                    var allCourses = i.Subjects.SelectMany(s => s.Courses).ToList();
                    // Tìm khóa học có sinh viên đông nhất
                    var topCourse = allCourses.OrderByDescending(c => c.SoLuongSinhVien).FirstOrDefault();

                    return new Adv02Dto
                    {
                        TenGiangVien = i.TenGiangVien,
                        TenKhoaHoc = topCourse != null ? topCourse.TenKhoaHoc : "Không có khóa học",
                        SoLuongSinhVien = topCourse != null ? (int)topCourse.SoLuongSinhVien : 0
                    };
                }).ToList();
        }

        // ADV03: Top 5 khóa học đông sinh viên nhất (Ngoại trừ bắt đầu bằng "Web")
        public List<Course> GetAdv03()
        {
            return _repository.GetAllCourses()
                // ToLower() để không phân biệt hoa thường
                .Where(c => !c.TenKhoaHoc.ToLower().StartsWith("web"))
                .OrderByDescending(c => c.SoLuongSinhVien)
                .Take(5)
                .ToList();
        }



        // ADV04: Top 2 giảng viên có khóa học có số lượng sinh viên nhiều nhất (kèm tên khóa học)
        public List<Adv04Dto> GetAdv04()
        {
            return _repository.GetAllInstructors().AsEnumerable()
                .Select(i => new {
                    GiangVien = i.TenGiangVien,
                    // Lấy khóa học đông sinh viên nhất của giảng viên này
                    TopKhoaHoc = i.Subjects.SelectMany(s => s.Courses)
                                  .OrderByDescending(c => c.SoLuongSinhVien)
                                  .FirstOrDefault()
                })
                // Lọc bỏ những giảng viên không có khóa học nào
                .Where(x => x.TopKhoaHoc != null)
                // Sắp xếp các giảng viên dựa trên số lượng sinh viên của khóa học top đó
                .OrderByDescending(x => x.TopKhoaHoc.SoLuongSinhVien)
                .Take(2)
                .Select(x => new Adv04Dto
                {
                    TenGiangVien = x.GiangVien,
                    TenKhoaHoc = x.TopKhoaHoc.TenKhoaHoc
                })
                .ToList();
        }

        // ADV05: Lọc khóa học theo cấp độ môn học (sắp xếp theo Level)
        public List<Course> GetAdv05()
        {
            return _repository.GetAllCourses()
                // Sắp xếp theo cấp độ môn học để dễ nhìn trên View
                .OrderBy(c => c.IdSubjectNavigation.CapDo)
                .ThenBy(c => c.TenKhoaHoc)
                .ToList();
        }

        // ADV06: Lọc khóa học có tên dài > 10 ký tự, không bắt đầu bằng “Java”, sắp xếp theo tên tăng dần, sau đó theo số lượng giảm dần.
        public List<Course> GetAdv06()
        {
            return _repository.GetAllCourses().AsEnumerable()
                .Where(c => c.TenKhoaHoc.Length > 10 &&
                           !c.TenKhoaHoc.StartsWith("Java", StringComparison.OrdinalIgnoreCase))
                .OrderBy(c => c.TenKhoaHoc)
                .ThenByDescending(c => c.SoLuongSinhVien)
                .ToList();
        }


        /// ===
        /// 
        // ADV07: Top 3 khóa học có số lượng sinh viên nhiều nhất của từng giảng viên
        public List<Adv07Dto> GetAdv07()
        {
            return _repository.GetAllInstructors().AsEnumerable()
                .Select(i => new Adv07Dto
                {
                    TenGiangVien = i.TenGiangVien,
                    // Gộp tất cả khóa học từ các môn học của GV này -> Sắp xếp giảm dần -> Lấy top 3
                    Top3Courses = i.Subjects.SelectMany(s => s.Courses)
                                            .OrderByDescending(c => c.SoLuongSinhVien)
                                            .Take(3).ToList()
                }).ToList();
        }

        // ADV08: Đưa ra thông tin tổng số khóa học của mỗi giảng viên
        public List<Adv08Dto> GetAdv08()
        {
            return _repository.GetAllInstructors().AsEnumerable()
                .Select(i => new Adv08Dto
                {
                    TenGiangVien = i.TenGiangVien,
                    // Đếm tổng số lượng khóa học
                    TongSoKhoaHoc = i.Subjects.SelectMany(s => s.Courses).Count()
                }).ToList();
        }

        // ADV09: Tổng số giảng viên có ít nhất 1 khóa học sinh viên > 20 (Lấy ra Count và Danh sách)
        public Adv09Dto GetAdv09()
        {
            var targetInstructors = _repository.GetAllInstructors().AsEnumerable()
                // Dùng Any() để kiểm tra: Chỉ cần CÓ ÍT NHẤT 1 khóa học > 20 SV là lấy giảng viên đó
                .Where(i => i.Subjects.SelectMany(s => s.Courses).Any(c => c.SoLuongSinhVien > 20))
                .ToList();

            return new Adv09Dto
            {
                Count = targetInstructors.Count, // Tương đương $count
                GiangViens = targetInstructors
            };
        }
    }
}
