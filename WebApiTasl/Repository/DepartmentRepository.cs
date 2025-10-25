using Microsoft.EntityFrameworkCore.Metadata.Internal;
using WebApiTasl.Context;
using WebApiTasl.Models;

namespace WebApiTasl.Repository
{
    public class DepartmentRepository:IDepartmentRepo
    {
        private readonly StdApiDbContext _context;
        public DepartmentRepository(StdApiDbContext context)
        {
            _context = context;
        }

        public List<Department> GetAll()
        {
            return _context.Departments.ToList();
        }

        public Department GetDetails(int id)
        {
            return _context.Departments.Find(id);
        }


        public void Insert(Department Department)
        {
            _context.Departments.Add(Department);
            _context.SaveChanges();
        }

        public void Update(Department Department)
        {
            _context.Departments.Update(Department);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var Department = _context.Departments.Find(id);
            if (Department != null)
            {
                _context.Departments.Remove(Department);
                _context.SaveChanges();
            }
        }
    }
}
