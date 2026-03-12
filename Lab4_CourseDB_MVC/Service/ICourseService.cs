using DAO.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public interface ICourseService
    {
        List<Course> GetAdv01();
        List<Adv02Dto> GetAdv02();
        List<Course> GetAdv03();

        //===
        List<Adv04Dto> GetAdv04();
        List<Course> GetAdv05();
        List<Course> GetAdv06();


        List<Adv07Dto> GetAdv07();
        List<Adv08Dto> GetAdv08();
        Adv09Dto GetAdv09();
    }
}
