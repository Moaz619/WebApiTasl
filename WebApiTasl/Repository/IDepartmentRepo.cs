using WebApiTasl.Models;

namespace WebApiTasl.Repository
{
    public interface IDepartmentRepo
    {
        public List<Department> GetAll();
        public Department GetDetails(int id);
        public void Insert(Department department);
        public void Update(Department department);
        public void Delete(int id);
    }
}
