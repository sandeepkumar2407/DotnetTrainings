using System.ComponentModel.DataAnnotations;

namespace ASPComplexDataDBFirst.Models
{
    public class EmpDeptDTO
    {
        [Key]
        public int Eid { get; set; }
        public string Name { get; set; }

        public string Dname { get; set; } 

    }
}
