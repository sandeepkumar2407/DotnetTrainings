using System.ComponentModel.DataAnnotations;

namespace ASPComplexDataDBFirst.Models
{
    public class EmpMgrDTO
    {
        [Key]
        public int id { get; set; }
        public string? Ename { get; set; }

        public string? Mname { get; set; }
    }
}
