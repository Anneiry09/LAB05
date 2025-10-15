
using LAB05.DAL.Models;
using System.Collections.Generic;
using System.Linq;

namespace Lab05.BUS.Services
{
    public class FacultyService
    {
        public List<Faculty> GetAll()
        {
            StudentContextDB context = new StudentContextDB();
            return context.Faculty.ToList();
        }
    }
}