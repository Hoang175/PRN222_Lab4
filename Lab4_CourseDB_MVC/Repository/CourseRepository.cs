using DAO.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository
{
    public class CourseRepository : ICourseRepository
    {
        private readonly CourseDbContext _context;

        public CourseRepository(CourseDbContext context)
        {
            _context = context;
        }

        public IQueryable<Course> GetAllCourses()
        {
            // Include Subject để biết thuộc môn học nào
            return _context.Courses.Include(c => c.IdSubjectNavigation);
        }

        public IQueryable<Instructor> GetAllInstructors()
        {
            // Include lồng nhau: Giảng viên -> Môn học -> Khóa học
            return _context.Instructors
                .Include(i => i.Subjects)
                    .ThenInclude(s => s.Courses);
        }
    }
}
