using System.ComponentModel.DataAnnotations;

namespace ASPCoreEntityCodeFirst.Models
{
    public class Student
    {
        [Key]
        public int Id { get; set; }
        public string? Name { get; set; }
        public byte Marks { get; set; }

        public string? Email { get; set; }
    }
}
