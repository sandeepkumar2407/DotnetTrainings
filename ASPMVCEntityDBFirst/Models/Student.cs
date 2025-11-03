using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace ASPMVCEntityDBFirst.Models;

public partial class Student
{
    public int Sid { get; set; }

    [DisplayName("Student Name")]
    [Required(ErrorMessage ="Fill student name")]
    //[StringLength(10)] takes maximum of 10 chars
    public string? Sname { get; set; }

    [Required]
    [Range(0,100)]
    public byte? Marks { get; set; }
}
