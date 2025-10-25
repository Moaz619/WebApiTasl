using System.ComponentModel.DataAnnotations;
using WebApiTasl.Context;

namespace WebApiTasl.Models
{
    
    public class UniqueDeptName:ValidationAttribute
    {
        StdApiDbContext Context{ get; set; }
        public UniqueDeptName()
        {
            Context = new StdApiDbContext();
        }
        public override bool IsValid(object? value)
        {
            if(value == null) return false;
            if(value is string deptName)
            {
                var exist = Context.Departments.FirstOrDefault(d => d.Name.ToLower() == deptName.ToLower());
                if(exist == null) return true;
                else return false;
            }
            return false;
            //return base.IsValid(value);
        }
    }
}
