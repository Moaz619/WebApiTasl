using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApiTasl.Models
{
    [Table("Department")]
    public class Department
    {
        [Key]
        public int Id { get; set; }
        [MaxLength(20)]
        [UniqueDeptName]
        public string Name { get; set; }
        [MaxLength(30)]
        public string? Manager { get; set; }
        public string? Location { get; set; }
    }
}
