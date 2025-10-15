
using LAB05.DAL.Models;
using System.Collections.Generic;
using System.Linq;

namespace Lab05.BUS.Services
{
    public class MajorService
    {
        public List<Major> GetAllByFaculty(int facultyID)
        {
            StudentContextDB context = new StudentContextDB();
            return context.Major.Where(p => p.FacultyID == facultyID).ToList();
        }
    }
}