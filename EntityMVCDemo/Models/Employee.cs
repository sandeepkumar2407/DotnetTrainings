using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EntityMVCDemo.Models;

public partial class Employee
{
    public int EmpId { get; set; }

    [Required(ErrorMessage = "Fill Employee name")]
    [RegularExpression("[A-Za-z]{0,10}",ErrorMessage ="Alphabets Only")]
    public string? EmployeeName { get; set; }

    [Range(1,200000)]
    public int Salary { get; set; }

    public string? Department { get; set; }
}
