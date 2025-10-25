using Microsoft.EntityFrameworkCore;
using WebApiTasl.Context;
using WebApiTasl.Models;

namespace WebApiTasl.Repository
{
    public class StudentRepository:IStudentRepo
    {
        private readonly StdApiDbContext _context;
        public StudentRepository(StdApiDbContext context)
        {
            _context = context;
        }

        public List<Student> GetAll()
        {
            return _context.Students.ToList();
        }

        public Student GetDetails(int id)
        {
            return _context.Students.Include(c => c.Department).FirstOrDefault(c => c.Id == id);
        }

        public void Insert(Student Student)
        {
            _context.Students.Add(Student);
            _context.SaveChanges();
        }

        public void Update(Student Student)
        {
            _context.Students.Update(Student);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var Student = _context.Students.Find(id);
            if (Student != null)
            {
                _context.Students.Remove(Student);
                _context.SaveChanges();
            }
        }
    }
}
