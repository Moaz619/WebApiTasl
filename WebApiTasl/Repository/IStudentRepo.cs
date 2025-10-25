using WebApiTasl.Models;

namespace WebApiTasl.Repository
{
    public interface IStudentRepo
    {
        public List<Student> GetAll();
        public Student GetDetails(int id);
        public void Insert(Student student);
        public void Update(Student student);
        public void Delete(int id);
    }
}
